using UnityEditor;
using UnityEngine;
[ExecuteAlways]
public class SecurityCamera : MonoBehaviour
{
    [Header("Camera Setup")]
    [SerializeField] private GameObject cameraBody;
    [SerializeField] public GameObject cameraLense;
    [SerializeField] public GameObject FOV;
    [SerializeField] private float rotationSpeed = 15f;
    [SerializeField] private float maxRotationAngle = 80f;
    [SerializeField] private bool rotates = false;

    [Header("Detection")]
    [SerializeField] private float fov = 20f;
    [SerializeField] private float originRadius = 0.08f;
    [SerializeField] private float detectionRange = 20f;
    [SerializeField] private LayerMask detectionLayer;
    [SerializeField] private bool isDetecting = false;
    [SerializeField] private AlertSystem alertSystem;
    [SerializeField] private int detectionFrameThreshold = 3;

    [Header("FOV Visualization")]
    [SerializeField] private bool showFOV = true;
    [SerializeField] private MeshFilter fovMeshFilter;
    [SerializeField] private MeshRenderer fovMeshRenderer;
    [SerializeField] public Material fovMaterial;
    [SerializeField] private int fovSegments = 60;

    private int rotationDirection = 1;
    private Mesh fovMesh;
    private Color currentFovColor;

    private int detectFrameCount = 0;
    private int loseFrameCount = 0;

    private Vector3 LensPosition => cameraLense ? cameraLense.transform.position : transform.position;
    private Vector3 LensForward => cameraLense ? cameraLense.transform.forward : transform.forward;

    private static readonly int BaseColorID = Shader.PropertyToID("_BaseColor");
    private MaterialPropertyBlock propBlock;

    private void Awake()
    {
        if (alertSystem == null)
            alertSystem = FindFirstObjectByType<AlertSystem>();

        if (detectionLayer == LayerMask.GetMask("Nothing"))
            detectionLayer = LayerMask.GetMask("Player");
    }

    private void Start()
    {
        propBlock = new MaterialPropertyBlock();
        currentFovColor = new Color(0f, 1f, 0f, 0.2f);

        if (showFOV)
            GenerateMesh();
    }



    private void OnDestroy()
    {
        if (fovMesh != null)
        {
            // Use DestroyImmediate in the Editor, and Destroy in Play Mode
            if (Application.isPlaying)
            {
                Destroy(fovMesh);
            }
            else
            {
                DestroyImmediate(fovMesh);
            }
        }
    }

    private void GenerateMesh()
    {
        if (FOV == null) FOV = this.gameObject;

        // 1. Find or Create the GameObject
        Transform existing = FOV.transform.Find("FOV_Cone");
        GameObject fovObj;

        if (existing == null)
        {
            fovObj = new GameObject("FOV_Cone");
            fovObj.transform.SetParent(FOV.transform);
            fovObj.transform.localPosition = Vector3.zero;
            fovObj.transform.localRotation = Quaternion.identity;
        }
        else
        {
            fovObj = existing.gameObject;
        }

        // 2. Assign components safely using the "Get or Add" pattern
        fovMeshFilter = fovObj.GetComponent<MeshFilter>();
        if (fovMeshFilter == null) fovMeshFilter = fovObj.AddComponent<MeshFilter>();

        fovMeshRenderer = fovObj.GetComponent<MeshRenderer>();
        if (fovMeshRenderer == null) fovMeshRenderer = fovObj.AddComponent<MeshRenderer>();

        // 3. Setup Renderer properties ONLY if fovMeshRenderer is definitely not null
        if (fovMeshRenderer != null)
        {
            fovMeshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            fovMeshRenderer.receiveShadows = false;

            // Use sharedMaterial in Editor to avoid creating material instances constantly
            if (fovMaterial != null)
                fovMeshRenderer.sharedMaterial = fovMaterial;
        }

        // 4. Handle the Mesh asset itself
        if (fovMesh == null)
        {
            fovMesh = new Mesh();
            fovMesh.name = "SecurityCamera_FOVMesh";
            fovMesh.MarkDynamic();
        }

        // Ensure the filter is actually pointing to our mesh
        if (fovMeshFilter != null)
        {
            fovMeshFilter.mesh = fovMesh;
        }

        UpdateFOVMeshData();
    }
    private void Update()
    {
        if (rotates && Application.isPlaying) CameraAnimation();

        // Only run detection in Play Mode or if you specifically want it in Editor
        if (Application.isPlaying) Detect();

        if (showFOV)
        {
            // Check if the object was destroyed or if the reference is lost
            if (fovMeshFilter == null || FOV.transform.Find("FOV_Cone") == null)
            {
                GenerateMesh();
            }
            UpdateFOVMeshData();
        }
        else
        {
            // Cleanup when disabled
            Transform existing = FOV.transform.Find("FOV_Cone");
            if (existing != null)
            {
                if (Application.isPlaying) Destroy(existing.gameObject);
                else DestroyImmediate(existing.gameObject);
            }

            // Explicitly clear references
            fovMeshFilter = null;
            fovMeshRenderer = null;
            // Don't destroy fovMesh here, keep it in memory or handle in OnDestroy
        }
    }

    private void UpdateFOVMeshData()
    {
        if (fovMesh == null || cameraLense == null || fovMeshFilter == null) return;

        // Sync the FOV_Cone object to the Lens position/rotation
        fovMeshFilter.transform.position = cameraLense.transform.position;
        fovMeshFilter.transform.rotation = cameraLense.transform.rotation;

        int segments = Mathf.Max(3, fovSegments);
        float halfFovRad = (fov / 2f) * Mathf.Deg2Rad;
        float farRadius = Mathf.Tan(halfFovRad) * detectionRange;

        int vertCount = (segments * 2) + 2;
        Vector3[] vertices = new Vector3[vertCount];

        int originCenterIdx = vertCount - 2;
        int farCenterIdx = vertCount - 1;

        // LOCAL coordinates relative to the fovMeshFilter transform
        vertices[originCenterIdx] = Vector3.zero;
        vertices[farCenterIdx] = Vector3.forward * detectionRange;

        for (int i = 0; i < segments; i++)
        {
            float angle = (i / (float)segments) * Mathf.PI * 2f;
            float cos = Mathf.Cos(angle);
            float sin = Mathf.Sin(angle);

            // Calculate ring points in local space
            Vector3 dir = new Vector3(cos, sin, 0);

            // Near ring (around the lens)
            vertices[i] = dir * originRadius;

            // Far ring (at detection range)
            vertices[segments + i] = (Vector3.forward * detectionRange) + (dir * farRadius);
        }

        // Triangle generation logic
        int[] triangles = new int[segments * 12];
        int t = 0;
        for (int i = 0; i < segments; i++)
        {
            int next = (i + 1) % segments;

            // Side faces
            triangles[t++] = i;
            triangles[t++] = next;
            triangles[t++] = segments + i;

            triangles[t++] = next;
            triangles[t++] = segments + next;
            triangles[t++] = segments + i;

            // Near cap (origin)
            triangles[t++] = originCenterIdx;
            triangles[t++] = i;
            triangles[t++] = next;

            // Far cap
            triangles[t++] = farCenterIdx;
            triangles[t++] = segments + next;
            triangles[t++] = segments + i;
        }

        fovMesh.Clear(); // Clear before re-assigning to avoid vertex count mismatches
        fovMesh.vertices = vertices;
        fovMesh.triangles = triangles;
        fovMesh.RecalculateNormals();
        fovMesh.RecalculateBounds();

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            EditorUtility.SetDirty(fovMeshFilter);
        }
#endif 
        // Color/PropertyBlock Update
        UpdateMaterialProperties();
    }

    private void UpdateMaterialProperties()
    {
        if (fovMeshRenderer == null) return;
        if (propBlock == null) propBlock = new MaterialPropertyBlock();

        Color targetColor = isDetecting
            ? new Color(1f, 0f, 0f, 0.2f)
            : new Color(0f, 1f, 0f, 0.2f);

        // Only use Lerp if Application.isPlaying is true
        if (Application.isPlaying)
            currentFovColor = Color.Lerp(currentFovColor, targetColor, Time.deltaTime * 10f);
        else
            currentFovColor = targetColor;

        fovMeshRenderer.GetPropertyBlock(propBlock);
        propBlock.SetColor(BaseColorID, currentFovColor);
        fovMeshRenderer.SetPropertyBlock(propBlock);
    }

    private Vector3 GetRayOrigin(float horizontalOffset, float verticalOffset)
    {
        return LensPosition
            + cameraLense.transform.right * horizontalOffset * originRadius
            + cameraLense.transform.up * verticalOffset * originRadius;
    }

    private bool IsInFOV(Vector3 targetPosition, Vector3 origin)
    {
        float angle = Vector3.Angle(LensForward, (targetPosition - origin).normalized);
        return angle <= fov / 2f;
    }

    private bool HasLineOfSight(Vector3 targetPosition, Vector3 origin)
    {
        float dist = Vector3.Distance(origin, targetPosition);
        return !Physics.Raycast(origin, (targetPosition - origin).normalized, dist, ~detectionLayer);
    }

    void Detect()
    {
        bool currentlyDetecting = false;

        Collider[] hits = Physics.OverlapSphere(LensPosition, detectionRange, detectionLayer);

        foreach (Collider hit in hits)
        {
            for (int k = 0; k < 5; k++)
            {
                Vector3 rayOrigin = GetRayOrigin(Random.Range(-1f, 1f), Random.Range(-1f, 1f));

                if (IsInFOV(hit.bounds.center, rayOrigin) &&
                    HasLineOfSight(hit.bounds.center, rayOrigin))
                {
                    currentlyDetecting = true;
                    break;
                }
            }

            if (currentlyDetecting) break;
        }

        if (currentlyDetecting)
        {
            detectFrameCount++;
            loseFrameCount = 0;

            if (detectFrameCount >= detectionFrameThreshold && !isDetecting)
            {
                isDetecting = true;
                alertSystem?.ReportDetection(this);
            }
        }
        else
        {
            loseFrameCount++;
            detectFrameCount = 0;

            if (loseFrameCount >= detectionFrameThreshold && isDetecting)
            {
                isDetecting = false;
                alertSystem?.ReportNoDetection(this);
            }
        }
    }

    void CameraAnimation()
    {
        float currentY = cameraBody.transform.localEulerAngles.y;
        if (currentY > 180) currentY -= 360;

        if (currentY >= maxRotationAngle) rotationDirection = -1;
        else if (currentY <= -maxRotationAngle) rotationDirection = 1;

        cameraBody.transform.Rotate(Vector3.up * rotationSpeed * rotationDirection * Time.deltaTime);
    }
}