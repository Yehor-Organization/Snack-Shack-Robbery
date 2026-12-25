using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.UI;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class PlayerController : MonoBehaviour
{
#if UNITY_ANDROID || UNITY_IOS
    public static bool IsTouch => true;
#else
    public static bool IsTouch => false;
#endif

    public static PlayerController Instance { get; private set; }

    [SerializeField] private float walkAcceleration = 30;
    [SerializeField] private float sprintAcceleration = 50;
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float sprintSpeed = 6f;
    [SerializeField] private float lookSpeed = .3f;
    [SerializeField] private float stopDamping = 0.9f;
    [SerializeField] private float interactRange = 3f;

    [Header("Crouching")]
    [SerializeField] private float crouchSpeed = 1.5f;
    [SerializeField, Range(0.3f, 1f)] private float crouchHeight = 0.55f;

    [Tooltip("A finger that moved further than this, in pixels, is a drag and not a tap.")]
    [SerializeField] private float maxTapMovement = 30f;

    [SerializeField] private Joystick joystick;
    [SerializeField] private GameObject joystickUI;
    [SerializeField] private GameObject cam;
    [SerializeField] private GameObject crosshair;
    [SerializeField] private Inventory inventory;
    [SerializeField] private Toggle sprintToggle;
    [SerializeField] private Toggle placeToggle;

    private Rigidbody rb;
    private float maxSpeed;
    private float acceleration;
    private float movementX;
    private float movementY;
    private float lookX;
    private float lookY;
    private float currentPitch = 0f;
    private HashSet<int> uiTouchFingerIds = new HashSet<int>();

    private CapsuleCollider body;
    private Camera playerCamera;
    private Transform grabber;
    /// <summary>A guard has hold of the player, and it is over in a moment.</summary>
    public bool IsGrabbed => grabber != null;
    private float standingHeight;
    private Vector3 standingCenter;
    private float standingCameraY;
    private float suspiciousUntil;
    private bool sprintHeld;
    private InputAction crouchAction;

    public bool IsCrouching { get; private set; }
    /// <summary>Set by the on-screen crouch button.</summary>
    public bool CrouchToggled { get; set; }
    /// <summary>True for a moment after doing something a thief would do.</summary>
    public bool IsSuspicious => Time.time < suspiciousUntil;
    public Vector3 ChestPosition => body.bounds.center;
    public Vector3 MoveDirection => transform.right * movementX + transform.forward * movementY;
    public bool IsSprinting => sprintHeld && !IsCrouching && IsMoving;
    /// <summary>How far away the footsteps can be heard, in metres.</summary>
    public float Noise => IsSprinting ? 11f * Gear.NoiseScale : 0f;
    public bool IsMoving => movementX != 0f || movementY != 0f;
    public Camera Camera => playerCamera;
    /// <summary>In the maize, in a bush, between the coats...</summary>
    public bool IsHidden { get; private set; }
    /// <summary>Where the eyes are when standing up.</summary>
    public Vector3 EyePosition => transform.TransformPoint(standingEye);
    private Vector3 standingEye;

    public void ResetEye()
    {
        currentPitch = 0f;
        cam.transform.localPosition = standingEye;
        eyeHeight = standingCameraY;
        cam.transform.localRotation = Quaternion.identity;
    }

    public bool IsRiding => seat != null;
    private Transform seat;
    public float InteractRange => interactRange;

    void Awake()
    {
        Instance = this;
        rb = GetComponent<Rigidbody>();
        body = GetComponentInChildren<CapsuleCollider>();
        playerCamera = cam.GetComponent<Camera>();
        crouchAction = GetComponent<PlayerInput>().actions.FindAction("Player/Crouch");
        standingHeight = body.height;
        standingCenter = body.center;
        standingEye = cam.transform.localPosition;
        standingCameraY = eyeHeight = standingEye.y;
        standingView = playerCamera.fieldOfView;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        EnhancedTouchSupport.Enable();

        acceleration = walkAcceleration;
        maxSpeed = walkSpeed;

        joystickUI.SetActive(IsTouch);
        crosshair.SetActive(!IsTouch);
        sprintToggle.gameObject.SetActive(IsTouch);
        placeToggle.gameObject.SetActive(IsTouch);
    }

    void Update()
    {
        if (!GameManager.IsPlaying)
        {
            movementX = 0f;
            movementY = 0f;
            lookX = 0f;
            lookY = 0f;
            return;
        }

        if (grabber != null)
        {
            FaceGrabber();
            return;
        }
        IsHidden = seat == null && HideZone.Hides(transform.position, IsCrouching);

#if UNITY_ANDROID || UNITY_IOS
        sprintHeld = sprintToggle.isOn;
        HandleMobileTap();
#endif
        TrackLook();
        Look();
        TrackMovement();
        UpdateCrouch();
        UpdateSpeed();
        Footsteps();
    }

    private float strideLeft;

    private void Footsteps()
    {
        if (seat != null) return;
        strideLeft -= Vector3.ProjectOnPlane(rb.linearVelocity, Vector3.up).magnitude * Time.deltaTime;
        if (strideLeft > 0f) return;
        strideLeft = IsSprinting ? 2.0f : 1.45f;
        Sfx.Step(IsCrouching ? 0.05f : IsSprinting ? 0.42f * Gear.NoiseScale : 0.16f);
    }

    void FixedUpdate()
    {
        Move();
    }

    /// <summary>Someone has hold of the player: no more walking, and the view swings round to them.</summary>
    public void GrabbedBy(Transform who)
    {
        grabber = who;
        movementX = movementY = lookX = lookY = 0f;
    }

    private void FaceGrabber()
    {
        Vector3 toFace = grabber.position + Vector3.up * 1.5f - cam.transform.position;
        Quaternion yaw = Quaternion.LookRotation(Vector3.ProjectOnPlane(toFace, Vector3.up));
        float ease = 1f - Mathf.Exp(-14f * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, yaw, ease);

        float pitch = -Mathf.Atan2(toFace.y, new Vector2(toFace.x, toFace.z).magnitude) * Mathf.Rad2Deg;
        currentPitch = Mathf.Lerp(currentPitch, pitch, ease);
        cam.transform.localEulerAngles = new Vector3(currentPitch, 0f, 0f);
    }

    /// <summary>Sits the player on the getaway vehicle. They can still look around.</summary>
    public void RideOn(Transform on)
    {
        seat = on;
        movementX = movementY = 0f;
        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;
        body.enabled = false;
        transform.rotation = Quaternion.Euler(0f, on.eulerAngles.y, 0f);
        currentPitch = 0f;
        float height = cam.transform.localPosition.y;
        transform.position = on.position + Vector3.down * height;
        transform.SetParent(on, true);
    }

    public void MarkSuspicious(float seconds)
    {
        suspiciousUntil = Mathf.Max(suspiciousUntil, Time.time + seconds);
    }

    private void UpdateCrouch()
    {
        bool wantsCrouch = CrouchToggled || (crouchAction != null && crouchAction.IsPressed());

        // Stay down while something is overhead.
        if (IsCrouching && !wantsCrouch)
        {
            Vector3 feet = transform.position + Vector3.up * 0.5f;
            wantsCrouch = Physics.SphereCast(feet, 0.3f, Vector3.up, out _, 1.2f, Vision.BlockingMask, QueryTriggerInteraction.Ignore);
        }
        IsCrouching = wantsCrouch;

        float scale = IsCrouching ? crouchHeight : 1f;
        body.height = standingHeight * scale;
        // Keep the feet on the floor while the capsule shrinks.
        body.center = standingCenter + Vector3.down * (standingHeight * (1f - scale) * 0.5f);

        eyeHeight = Mathf.MoveTowards(eyeHeight, standingCameraY * scale, 5f * Time.deltaTime);
        // Two dips and one sway for every pair of steps.
        float speed = seat != null ? 0f : Vector3.ProjectOnPlane(rb.linearVelocity, Vector3.up).magnitude;
        stride += speed * Time.deltaTime * (IsSprinting ? 1.6f : 2.2f);
        float bob = Atmosphere.On ? Mathf.Clamp01(speed / 3f) * (IsCrouching ? 0.5f : IsSprinting ? 1.6f : 1f) : 0f;
        cam.transform.localPosition = new Vector3(standingEye.x + Mathf.Sin(stride) * 0.014f * bob, eyeHeight - Mathf.Abs(Mathf.Cos(stride)) * 0.022f * bob, standingEye.z);
        tilt = Mathf.Lerp(tilt, Atmosphere.On ? -movementX * (IsSprinting ? 1.3f : 0.6f) : 0f, 1f - Mathf.Exp(-7f * Time.deltaTime));
        playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, standingView + (Atmosphere.On && IsSprinting && speed > 2f ? 7f : 0f), 1f - Mathf.Exp(-6f * Time.deltaTime));
    }

    private float eyeHeight, stride, tilt, standingView;

    private void UpdateSpeed()
    {
        bool sprinting = sprintHeld && !IsCrouching;
        maxSpeed = IsCrouching ? crouchSpeed : sprinting ? sprintSpeed * Gear.SprintScale : walkSpeed;
        acceleration = sprinting ? sprintAcceleration : walkAcceleration;
    }

    private void HandleMobileTap()
    {
        // Runs before TrackLook, which forgets fingers once they lift.
        foreach (Touch touch in Touch.activeTouches)
        {
            if (touch.phase != TouchPhase.Ended) continue;

            int id = touch.finger.index;
            if (uiTouchFingerIds.Contains(id) || id == joystick.fingerId) continue;
            if ((touch.screenPosition - touch.startScreenPosition).magnitude > maxTapMovement) continue;

            Ray ray = playerCamera.ScreenPointToRay(touch.screenPosition);
            if (placeToggle.isOn) TryTake(ray);
            else TryPlace(ray);
        }
    }

    /// <summary>True when the crosshair is on a product close enough to take.</summary>
    public bool IsAimingAtItem => FindItem(new Ray(cam.transform.position, cam.transform.forward)) != null;

    private ItemInstance FindItem(Ray ray)
    {
        if (!Physics.Raycast(ray, out RaycastHit hit, interactRange, Vision.InteractMask)) return null;

        ItemInstance itemInstance = hit.collider.GetComponentInParent<ItemInstance>();
        return itemInstance != null && itemInstance.item != null ? itemInstance : null;
    }

    private void TryTake(Ray ray)
    {
        if (!GameManager.IsPlaying || inventory.IsHiding) return;

        ItemInstance itemInstance = FindItem(ray);
        if (itemInstance == null) return;

        if (inventory.AddItem(itemInstance.item, itemInstance.transform.position))
        {
            Effects.Sparkle(itemInstance.transform.position + Vector3.up * 0.12f, Effects.Gold);
            Destroy(itemInstance.gameObject);
            Sfx.Pickup();
        }
        else
        {
            GameHUD.Instance?.Toast("Your hand is full.");
        }
    }

    private void TryPlace(Ray ray)
    {
        if (!GameManager.IsPlaying || inventory.IsHiding) return;
        if (!Physics.Raycast(ray, out RaycastHit hit, interactRange, Vision.InteractMask)) return;
        if (hit.collider.GetComponentInParent<NPC>() != null) return;

        Item itemToPlace = inventory.RemoveItem();
        if (itemToPlace == null || itemToPlace.Prefab == null) return;

        // Align with the surface and the way the player is facing.
        Vector3 forward = Vector3.ProjectOnPlane(transform.forward, hit.normal);
        if (forward.sqrMagnitude < 0.001f) forward = Vector3.ProjectOnPlane(Vector3.up, hit.normal);

        GameObject obj = Instantiate(itemToPlace.Prefab, hit.point, Quaternion.LookRotation(forward, hit.normal));
        ItemInstance instance = obj.GetComponent<ItemInstance>();
        if (instance == null) instance = obj.AddComponent<ItemInstance>();
        instance.item = itemToPlace;
    }

    private void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    private void OnTake(InputValue iV)
    {
        // On touch screens a tap is handled by HandleMobileTap.
        if (!IsTouch) TryTake(new Ray(cam.transform.position, cam.transform.forward));
    }

    private void OnPlace(InputValue iV)
    {
        if (!IsTouch) TryPlace(new Ray(cam.transform.position, cam.transform.forward));
    }

    private void OnSprint(InputValue value)
    {
        sprintHeld = value.Get<float>() > 0.5f;
    }

    void TrackMovement()
    {
#if UNITY_ANDROID || UNITY_IOS
        movementX = joystick.Horizontal;
        movementY = joystick.Vertical;
#endif
    }

    void Move()
    {
        if (seat != null) return;
        Vector3 movement = transform.right * movementX + transform.forward * movementY;
        rb.AddForce(movement * acceleration);

        Vector3 velocity = rb.linearVelocity;
        if (velocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = velocity.normalized * maxSpeed;
        }

        // Velocity damping when no input
        if (movementX == 0 && movementY == 0)
        {
            rb.linearVelocity *= stopDamping;
        }
    }


    bool IsTouchOverUI(Touch touch)
    {
        PointerEventData data = new PointerEventData(EventSystem.current);
        data.position = touch.screenPosition;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(data, results);

        return results.Count > 0;
    }

    void TrackLook()
    {
#if UNITY_ANDROID || UNITY_IOS

        foreach (Touch t in Touch.activeTouches)
        {
            int id = t.finger.index;

            // Cleanup when touch ends or is canceled
            if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
            {
                uiTouchFingerIds.Remove(id);

                continue; // no further processing for ended touches
            }

            // Record if this touch began over UI
            if (t.phase == TouchPhase.Began)
            {
                if (EventSystem.current != null && IsTouchOverUI(t))
                {
                    uiTouchFingerIds.Add(id);
                }
            }

            // Ignore fingers that started on UI
            if (uiTouchFingerIds.Contains(id))
                continue;

            // Skip joystick finger
            if (id == joystick.fingerId)
                continue;

            // Camera movement
            if (t.phase == TouchPhase.Moved)
            {
                lookX = t.delta.x;
                lookY = t.delta.y;
            }
        }

#else
        if (Mouse.current == null) return;
        Vector2 delta = Mouse.current.delta.ReadValue();
        lookX = delta.x;
        lookY = delta.y;
#endif
    }

    void Look()
    {
        // Rotate player body left/right (yaw)
        transform.Rotate(0, lookX * lookSpeed, 0);
        lookX = 0;
        // Rotate camera up/down (pitch), clamped
        currentPitch -= lookY * lookSpeed;
        lookY = 0;
        currentPitch = Mathf.Clamp(currentPitch, -80f, 80f);
        cam.transform.localEulerAngles = new Vector3(currentPitch, 0, tilt) + Effects.ShakeNow;
    }

}