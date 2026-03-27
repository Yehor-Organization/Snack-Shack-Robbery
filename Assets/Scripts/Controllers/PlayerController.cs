using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using static UnityEngine.Rendering.DebugUI;

public class PlayerController : MonoBehaviour
{
    public float walkAcceleration = 30;
    public float sprintAcceleration = 50;
    public float walkSpeed = 3f;
    public float sprintSpeed = 6f;
    public float touchLookSpeed = .5f;
    public float mouseLookSpeed = 1f;
    public float stopDamping = 0.9f;

    public Joystick joystick;
    public GameObject joystickUI;
    public GameObject cam;

    private float lookSpeed;
    private Rigidbody rb;
    private float maxSpeed;
    private float acceleration;
    private float movementX;
    private float movementY;
    private float lookX;
    private float lookY;
    private float currentPitch = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        EnhancedTouchSupport.Enable();

        acceleration = walkAcceleration;
        maxSpeed = walkSpeed;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
#if UNITY_STANDALONE_WIN || UNITY_STANDALONE_OSX
        joystickUI.SetActive(false);
        lookSpeed = mouseLookSpeed;
#else
        lookSpeed = touchLookSpeed;
#endif

    }

    void Update()
    {
        TrackMovement();
        TrackLook();
#if UNITY_ANDROID || UNITY_IOS
        Spring(joystick.isSprinting);
#endif
    }

    void FixedUpdate()
    {
        Move();
        Look();
    }

    private void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    private void OnSprint(InputValue value)
    {
        bool isSprinting = value.Get<float>() > 0.5f;
        Spring(isSprinting);
    }

    void Spring(bool isSprinting)
    {

        if (isSprinting)
        {
            maxSpeed = sprintSpeed;
            acceleration = sprintAcceleration;
        }
        else
        {
            maxSpeed = walkSpeed;
            acceleration = walkAcceleration;
        }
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

    void TrackLook()
    {
#if UNITY_ANDROID || UNITY_IOS
        Debug.Log("Move Fingerid: " + joystick.fingerId);

        foreach (UnityEngine.InputSystem.EnhancedTouch.Touch t in UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches)
        {
            if (t.finger.index != joystick.fingerId && t.phase == UnityEngine.InputSystem.TouchPhase.Moved)
            {
                Debug.Log("Look fingerid: " + t.finger.index);
                Vector2 delta = t.delta;
                lookX = delta.x;
                lookY = delta.y;
            }
        }
#else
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
        cam.transform.localEulerAngles = new Vector3(currentPitch, 0, 0);
    }

}