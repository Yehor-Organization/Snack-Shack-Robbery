using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 50;
    public float lookSpeed = 1;
    public float maxSpeed = 10f;
    public float stopDamping = 0.9f;

    public GameObject cam;

    private Rigidbody rb;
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
    }

    private void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void OnLook(InputValue lookValue)
    {
        Vector2 lookVector = lookValue.Get<Vector2>();
        lookX = lookVector.x;
        lookY = lookVector.y;
    }

    void Update()
    {
        // Rotate player body left/right (yaw)
        transform.Rotate(0, lookX * lookSpeed, 0);

        // Rotate camera up/down (pitch), clamped
        currentPitch -= lookY * lookSpeed;
        currentPitch = Mathf.Clamp(currentPitch, -80f, 80f);
        cam.transform.localEulerAngles = new Vector3(currentPitch, 0, 0);
    }

    void FixedUpdate()
    {
        Vector3 movement = transform.right * movementX + transform.forward * movementY;
        rb.AddForce(movement * speed);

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