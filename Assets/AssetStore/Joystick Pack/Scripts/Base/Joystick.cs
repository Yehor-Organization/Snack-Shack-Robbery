using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Threading.Tasks;

public class Joystick : MonoBehaviour
{
    public float Horizontal => snapX ? SnapFloat(input.x, AxisOptions.Horizontal) : input.x;
    public float Vertical => snapY ? SnapFloat(input.y, AxisOptions.Vertical) : input.y;
    public Vector2 Direction => new Vector2(Horizontal, Vertical);
    public int? fingerId;

    public float HandleRange
    {
        get => handleRange;
        set => handleRange = Mathf.Abs(value);
    }

    public float DeadZone
    {
        get => deadZone;
        set => deadZone = Mathf.Abs(value);
    }

    public AxisOptions AxisOptions { get => axisOptions; set => axisOptions = value; }
    public bool SnapX { get => snapX; set => snapX = value; }
    public bool SnapY { get => snapY; set => snapY = value; }

    [SerializeField] private float handleRange = 1;
    [SerializeField] private float deadZone = 0;
    [SerializeField] private AxisOptions axisOptions = AxisOptions.Both;
    [SerializeField] private bool snapX = false;
    [SerializeField] private bool snapY = false;

    [SerializeField] protected RectTransform background = null;
    [SerializeField] private RectTransform handle = null;
    private RectTransform baseRect;

    private Canvas canvas;
    private Camera cam;

    private Vector2 input = Vector2.zero;

    // Double tap / sprint
    private float lastTapTime = 0f;
    private int tapCount = 0;
    [SerializeField] private float doubleTapTime = 0.3f;
    public bool isSprinting;

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();
        UnityEngine.InputSystem.EnhancedTouch.Touch.onFingerDown += OnFingerDown;
        UnityEngine.InputSystem.EnhancedTouch.Touch.onFingerMove += OnFingerMove;
        UnityEngine.InputSystem.EnhancedTouch.Touch.onFingerUp += OnFingerUp;
    }

    private void OnDisable()
    {
        UnityEngine.InputSystem.EnhancedTouch.Touch.onFingerDown -= OnFingerDown;
        UnityEngine.InputSystem.EnhancedTouch.Touch.onFingerMove -= OnFingerMove;
        UnityEngine.InputSystem.EnhancedTouch.Touch.onFingerUp -= OnFingerUp;
    }

    protected virtual void Start()
    {
        HandleRange = handleRange;
        DeadZone = deadZone;
        baseRect = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
            Debug.LogError("Joystick must be placed inside a canvas");

        Vector2 center = new Vector2(0.5f, 0.5f);
        background.pivot = center;
        handle.anchorMin = center;
        handle.anchorMax = center;
        handle.pivot = center;
        handle.anchoredPosition = Vector2.zero;
    }

    private void OnFingerDown(Finger finger)
    {
        Vector2 screenPos = finger.screenPosition;

        if (RectTransformUtility.RectangleContainsScreenPoint(background, screenPos, canvas.worldCamera))
        {
            fingerId = finger.index;

            // Double tap detection
            float time = Time.time;
            if (time - lastTapTime < doubleTapTime)
                tapCount++;
            else
                tapCount = 1;

            lastTapTime = time;
            if (tapCount > 1)
                isSprinting = true;

            UpdateInput(screenPos);
        }
    }

    private void OnFingerMove(Finger finger)
    {
        if (fingerId != finger.index) return;

        UpdateInput(finger.screenPosition);
    }

    private async void OnFingerUp(Finger finger)
    {
        if (fingerId != finger.index) return;
        await Task.Delay(1);
        fingerId = null;
        input = Vector2.zero;
        handle.anchoredPosition = Vector2.zero;
        isSprinting = false;
    }

private void UpdateInput(Vector2 screenPosition)
{
    cam = null;
    if (canvas.renderMode == RenderMode.ScreenSpaceCamera)
        cam = canvas.worldCamera;

    // Convert screen position to local position relative to background
    RectTransformUtility.ScreenPointToLocalPointInRectangle(
        background, screenPosition, cam, out Vector2 localPoint
    );

    Vector2 radius = new Vector2(background.rect.width, background.rect.height) / 2;

    // Clamp handle to maximum handle range
    Vector2 clampedPoint = localPoint;
    float handleRadius = HandleRange * radius.magnitude - (new Vector2(handle.rect.width, handle.rect.height)).magnitude / 2; // max distance handle can move
    if (clampedPoint.magnitude > handleRadius)
        clampedPoint = clampedPoint.normalized * handleRadius;

    // Set handle position
    handle.anchoredPosition = clampedPoint;

    // Calculate normalized input for movement logic
    input = new Vector2(localPoint.x / radius.x, localPoint.y / radius.y);
    FormatInput();
    HandleInput(input.magnitude, input.normalized, radius);
}

    protected virtual void HandleInput(float magnitude, Vector2 normalised, Vector2 radius)
    {
        if (magnitude > deadZone)
        {
            if (magnitude > 1) input = normalised;
        }
        else
        {
            input = Vector2.zero;
        }
    }

    private void FormatInput()
    {
        if (axisOptions == AxisOptions.Horizontal) input = new Vector2(input.x, 0f);
        else if (axisOptions == AxisOptions.Vertical) input = new Vector2(0f, input.y);
    }

    private float SnapFloat(float value, AxisOptions snapAxis)
    {
        if (value == 0) return 0;

        if (axisOptions == AxisOptions.Both)
        {
            float angle = Vector2.Angle(input, Vector2.up);
            if (snapAxis == AxisOptions.Horizontal)
            {
                if (angle < 22.5f || angle > 157.5f) return 0;
                return value > 0 ? 1 : -1;
            }
            else if (snapAxis == AxisOptions.Vertical)
            {
                if (angle > 67.5f && angle < 112.5f) return 0;
                return value > 0 ? 1 : -1;
            }
            return value;
        }
        else
        {
            return value > 0 ? 1 : -1;
        }
    }
}

public enum AxisOptions { Both, Horizontal, Vertical }