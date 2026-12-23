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
    [Tooltip("How long the camera must watch something suspicious before the alarm goes off.")]
    [SerializeField] private float alarmDelay = 1f;
    [Tooltip("How fast the camera turns to follow the player it sees.")]
    [SerializeField] private float followSpeed = 45f;

    [Header("FOV Visualization")]
    [SerializeField] private bool showFOV = true;
    [SerializeField] public Material fovMaterial;
    [SerializeField] private float lightIntensity = 90f;
    [SerializeField] private float beamLength = 5f;

    private int rotationDirection = 1;
    private Transform view;
    private Light spot;
    private MeshRenderer beam;
    private Mesh beamMesh;
    private Color currentFovColor;

    private int detectFrameCount = 0;
    private int loseFrameCount = 0;

    private float suspiciousTimer = 0f;
    private float disabledTimer = 0f;
    private float startYaw;

    public bool IsDisabled => disabledTimer > 0f;

    private Vector3 LensPosition => cameraLense ? cameraLense.transform.position : transform.position;
    private Vector3 LensForward => cameraLense ? cameraLense.transform.forward : transform.forward;

    private static readonly int BaseColorID = Shader.PropertyToID("_BaseColor");
    private MaterialPropertyBlock propBlock;

    private void Awake()
    {
        if (alertSystem == null)
            alertSystem = FindAnyObjectByType<AlertSystem>();

        if (detectionLayer == LayerMask.GetMask("Nothing"))
            detectionLayer = LayerMask.GetMask("Player");
    }

    private void Start()
    {
        propBlock = new MaterialPropertyBlock();
        currentFovColor = new Color(0.35f, 1f, 0.45f);
        if (cameraBody != null) startYaw = LocalYaw;

        if (showFOV)
            GenerateMesh();
    }



    private void OnDestroy()
    {
        if (view != null) DestroyImmediate(view.gameObject);
        if (beamMesh != null) DestroyImmediate(beamMesh);
    }

    // What the camera sees is shown by a real spotlight, so it bends over shelves and stops at walls by itself,
    // and by a soft beam near the lens.
    private void GenerateMesh()
    {
        if (cameraLense == null) return;
        foreach (string old in new[] { "FOV_Cone", "View" })
        {
            Transform before = (FOV != null ? FOV.transform : transform).Find(old) ?? cameraLense.transform.Find(old);
            if (before != null) DestroyImmediate(before.gameObject);
        }

        var made = new GameObject("View") { hideFlags = HideFlags.DontSave };
        view = made.transform;
        view.SetPositionAndRotation(cameraLense.transform.position + cameraLense.transform.forward * 0.05f, cameraLense.transform.rotation);
        view.SetParent(FOV != null ? FOV.transform : transform, true);

        spot = made.AddComponent<Light>();
        spot.type = LightType.Spot;
        spot.range = detectionRange;
        spot.spotAngle = fov;
        spot.innerSpotAngle = fov * 0.9f;
        spot.intensity = lightIntensity;
        spot.shadows = LightShadows.Hard;
        spot.shadowNearPlane = 0.3f;

        if (beamMesh != null) DestroyImmediate(beamMesh);
        beamMesh = BuildBeam();
        made.AddComponent<MeshFilter>().sharedMesh = beamMesh;
        beam = made.AddComponent<MeshRenderer>();
        beam.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        beam.receiveShadows = false;
        beam.sharedMaterial = fovMaterial;
        ShowColor();
    }

    private Mesh BuildBeam()
    {
        const int sides = 40;
        float radius = Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad) * beamLength;
        var vertices = new Vector3[(sides + 1) * 2];
        var normals = new Vector3[vertices.Length];
        var uvs = new Vector2[vertices.Length];
        var triangles = new int[sides * 6];
        for (int i = 0; i <= sides; i++)
        {
            float a = i * 2f * Mathf.PI / sides;
            var side = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
            vertices[i * 2] = side * originRadius * 0.6f;
            vertices[i * 2 + 1] = side * (radius + originRadius * 0.6f) + Vector3.forward * beamLength;
            normals[i * 2] = normals[i * 2 + 1] = new Vector3(side.x * beamLength, side.y * beamLength, -radius).normalized;
            uvs[i * 2 + 1] = Vector2.up;
            if (i == sides) break;
            int t = i * 6, v = i * 2;
            triangles[t] = v; triangles[t + 1] = v + 2; triangles[t + 2] = v + 1;
            triangles[t + 3] = v + 1; triangles[t + 4] = v + 2; triangles[t + 5] = v + 3;
        }
        return new Mesh { name = "Camera Beam", hideFlags = HideFlags.DontSave, vertices = vertices, normals = normals, uv = uvs, triangles = triangles };
    }

    private void Update()
    {
        // Only run detection in Play Mode or if you specifically want it in Editor
        if (Application.isPlaying)
        {
            if (IsDisabled)
            {
                disabledTimer -= Time.deltaTime;
                if (view != null) view.gameObject.SetActive(!IsDisabled);
                return;
            }

            if (isDetecting) FollowPlayer();
            else if (rotates) CameraAnimation();
            else ReturnToStart();

            Detect();
            WatchForTheft();
        }

        if (showFOV)
        {
            if (view == null) GenerateMesh();
            ShowColor();
        }
        else if (view != null) DestroyImmediate(view.gameObject);
    }

    private void ShowColor()
    {
        if (spot == null) return;
        Color target = !isDetecting ? new Color(0.05f, 1f, 0.18f) : suspiciousTimer > 0f ? new Color(1f, 0.16f, 0.10f) : new Color(1f, 0.72f, 0.12f);
        currentFovColor = Application.isPlaying ? Color.Lerp(currentFovColor, target, Time.deltaTime * 8f) : target;
        spot.color = currentFovColor;

        if (propBlock == null) propBlock = new MaterialPropertyBlock();
        propBlock.SetColor(BaseColorID, currentFovColor);
        beam.SetPropertyBlock(propBlock);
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
        return !Physics.Raycast(origin, (targetPosition - origin).normalized, dist, ~detectionLayer & ~(1 << Vision.IgnoreRaycastLayer), QueryTriggerInteraction.Ignore);
    }

    void Detect()
    {
        bool currentlyDetecting = false;

        Collider[] hits = Physics.OverlapSphere(LensPosition, detectionRange, detectionLayer);

        foreach (Collider hit in hits)
        {
            if (PlayerController.Instance != null && PlayerController.Instance.IsHidden) break;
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

    // Being seen is fine. Being seen hiding things, or during an alarm, is not.
    private void WatchForTheft()
    {
        PlayerController player = PlayerController.Instance;
        AlertSystem alert = AlertSystem.Instance;
        if (player == null || alert == null) return;

        if (isDetecting && alert.PlayerWanted)
            alert.UpdateSighting(player.transform.position);

        if (isDetecting && player.IsSuspicious)
        {
            suspiciousTimer += Time.deltaTime;
            if (suspiciousTimer >= alarmDelay)
            {
                suspiciousTimer = 0f;
                alert.RaiseAlarm(player.transform.position, "A camera caught you stealing!");
            }
        }
        else
        {
            suspiciousTimer = 0f;
        }
    }

    /// <summary>Switches the camera off for a while. The guards notice.</summary>
    public void Disable(float seconds)
    {
        disabledTimer = seconds;
        isDetecting = false;
        detectFrameCount = 0;
        suspiciousTimer = 0f;
        if (view != null) view.gameObject.SetActive(false);
        if (alertSystem != null)
        {
            alertSystem.ReportNoDetection(this);
            alertSystem.RaiseSuspicion(transform.position);
        }
    }

    private float LocalYaw => Mathf.DeltaAngle(0f, cameraBody.transform.localEulerAngles.y);

    private void TurnBy(float angle)
    {
        // Around the mount, not the tilted head, so it looks equally far down on both sides.
        cameraBody.transform.Rotate(transform.up, angle, Space.World);
    }

    private void FollowPlayer()
    {
        PlayerController player = PlayerController.Instance;
        if (player == null) return;

        Vector3 toPlayer = Vector3.ProjectOnPlane(player.ChestPosition - LensPosition, Vector3.up);
        Vector3 facing = Vector3.ProjectOnPlane(LensForward, Vector3.up);
        float turn = Mathf.Clamp(Vector3.SignedAngle(facing, toPlayer, Vector3.up), -followSpeed * Time.deltaTime, followSpeed * Time.deltaTime);

        float yaw = LocalYaw;
        TurnBy(Mathf.Clamp(yaw + turn, -maxRotationAngle, maxRotationAngle) - yaw);
    }

    private void ReturnToStart()
    {
        float turn = Mathf.DeltaAngle(LocalYaw, startYaw);
        TurnBy(Mathf.Clamp(turn, -rotationSpeed * Time.deltaTime, rotationSpeed * Time.deltaTime));
    }

    void CameraAnimation()
    {
        float currentY = LocalYaw;

        if (currentY >= maxRotationAngle) rotationDirection = -1;
        else if (currentY <= -maxRotationAngle) rotationDirection = 1;

        TurnBy(rotationSpeed * rotationDirection * Time.deltaTime);
    }
}