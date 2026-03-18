using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float walkAcceleration = 30;
    public float sprintAcceleration = 50;
    public float walkSpeed = 3f;
    public float sprintSpeed = 6f;
    public float lookSpeed = 1;
    public float stopDamping = 0.9f;

    public Joystick joystick;
    public GameObject joystickUI;
    public GameObject cam;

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

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        acceleration = walkAcceleration;
        maxSpeed = walkSpeed;
#if UNITY_STANDALONE_WIN
        joystickUI.SetActive(false);
#endif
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


    void OnLook(InputValue lookValue)
    {
        foreach (Touch touch in Input.touches)
        {
            if (EventSystem.current != null && touch.fingerId == joystick.fingerId)
                continue;
            Vector2 lookVector = lookValue.Get<Vector2>();
            lookX = lookVector.x;
            lookY = lookVector.y;
        }
    }

    void Update()
    {
#if !UNITY_STANDALONE_WIN
        movementX = joystick.Horizontal;
        movementY = joystick.Vertical;
#endif
    
            // Rotate player body left/right (yaw)
            transform.Rotate(0, lookX * lookSpeed, 0);
            lookX = 0;
            // Rotate camera up/down (pitch), clamped
            currentPitch -= lookY * lookSpeed;
            lookY = 0;
            currentPitch = Mathf.Clamp(currentPitch, -80f, 80f);
            cam.transform.localEulerAngles = new Vector3(currentPitch, 0, 0);
        
    }

    void FixedUpdate()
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
}