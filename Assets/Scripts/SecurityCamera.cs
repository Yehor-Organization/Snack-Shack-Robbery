using UnityEngine;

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
            Destroy(fovMesh);
    }

    private void GenerateMesh()
    {
        if (cameraLense == null || fovMaterial == null) return;

        if (fovMeshFilter == null || fovMeshRenderer == null)
        {
            GameObject fovObj = new GameObject("FOV_Cone");
            fovObj.transform.SetParent(FOV.transform);
            fovObj.transform.localPosition = Vector3.zero;
            fovObj.transform.localRotation = Quaternion.identity;

            fovMeshFilter = fovObj.AddComponent<MeshFilter>();
            fovMeshRenderer = fovObj.AddComponent<MeshRenderer>();

            fovMeshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            fovMeshRenderer.receiveShadows = false;
            fovMeshRenderer.material = fovMaterial;
        }

        if (fovMesh == null)
        {
            fovMesh = new Mesh();
            fovMesh.name = "SecurityCamera_FOVMesh";
            fovMeshFilter.mesh = fovMesh;
        }

        UpdateFOVMeshData();
    }

    private void Update()
    {
        if (rotates) CameraAnimation();

        Detect();

        if (showFOV)
            UpdateFOVMeshData();
    }

    private void UpdateFOVMeshData()
    {
        if (fovMesh == null || cameraLense == null) return;

        int segments = Mathf.Max(3, fovSegments);
        float halfFovRad = (fov / 2f) * Mathf.Deg2Rad;

        Vector3 forward = LensForward;
        Vector3 right = cameraLense.transform.right;
        Vector3 up = cameraLense.transform.up;

        float farRadius = Mathf.Tan(halfFovRad) * detectionRange;
        Vector3 farCenter = LensPosition + forward * detectionRange;

        int vertCount = (segments * 2) + 2;
        Vector3[] vertices = new Vector3[vertCount];
        int originCenterIdx = vertCount - 2;
        int farCenterIdx = vertCount - 1;

        vertices[originCenterIdx] = Vector3.zero;
        vertices[farCenterIdx] = Vector3.forward * detectionRange;

        for (int i = 0; i < segments; i++)
        {
            float angle = (i / (float)segments) * Mathf.PI * 2f;
            float cos = Mathf.Cos(angle);
            float sin = Mathf.Sin(angle);

            Vector3 dir = (Vector3.right * cos + Vector3.up * sin);

            vertices[i] = dir * originRadius;
            vertices[segments + i] = (Vector3.forward * detectionRange) + dir * farRadius;
        }

        int[] triangles = new int[segments * 12];
        int t = 0;

        for (int i = 0; i < segments; i++)
        {
            int next = (i + 1) % segments;

            triangles[t++] = i;
            triangles[t++] = next;
            triangles[t++] = segments + i;

            triangles[t++] = next;
            triangles[t++] = segments + next;
            triangles[t++] = segments + i;

            triangles[t++] = originCenterIdx;
            triangles[t++] = i;
            triangles[t++] = next;

            triangles[t++] = farCenterIdx;
            triangles[t++] = segments + next;
            triangles[t++] = segments + i;
        }

        fovMesh.vertices = vertices;
        fovMesh.triangles = triangles;
        fovMesh.RecalculateNormals();
        fovMesh.RecalculateBounds();

        if (propBlock == null) propBlock = new MaterialPropertyBlock();

        Color targetColor = isDetecting
            ? new Color(1f, 0f, 0f, 0.2f)
            : new Color(0f, 1f, 0f, 0.2f);

        currentFovColor = Color.Lerp(currentFovColor, targetColor, Time.deltaTime * 10f);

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