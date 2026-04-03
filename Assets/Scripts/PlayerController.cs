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

    [SerializeField] private float walkAcceleration = 30;
    [SerializeField] private float sprintAcceleration = 50;
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float sprintSpeed = 6f;
    [SerializeField] private float lookSpeed = .3f;
    [SerializeField] private float stopDamping = 0.9f;
    [SerializeField] private float interactRange = 3f;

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
    private int lookFingerId = -1;
    private HashSet<int> uiTouchFingerIds = new HashSet<int>();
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
        crosshair.SetActive(true);
        sprintToggle.gameObject.SetActive(false);
        placeToggle.gameObject.SetActive(false);
#else
        crosshair.SetActive(false);
        sprintToggle.gameObject.SetActive(true);
        placeToggle.gameObject.SetActive(true);
#endif

    }

    void Update()
    {
  
#if UNITY_ANDROID || UNITY_IOS
        Spring(sprintToggle.isOn);
        HandleMobileTap();
#endif
        TrackLook();
        Look();
        TrackMovement();

    }

    void FixedUpdate()
    {
        Move();
    }


private void HandleMobileTap()
{
    if (Touch.activeTouches.Count == 0)
        return;

        foreach (Touch touch in Touch.activeTouches)
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            if (touch.finger.index == lookFingerId || touch.finger.index == joystick.fingerId)
            {
                break;
            }
            if (touch.phase == UnityEngine.InputSystem.TouchPhase.Ended)
            {
                Ray ray = cam.GetComponent<Camera>().ScreenPointToRay(touch.screenPosition);

                if (placeToggle.isOn)
                {
                    if (Physics.Raycast(ray, out RaycastHit hit, interactRange) && hit.collider != null)
                    {
                        ItemInstance itemInstance = hit.collider.GetComponentInParent<ItemInstance>();
                        if (itemInstance != null && itemInstance.item != null)
                        {
                            bool isFull = !inventory.AddItem(itemInstance.item);
                            if (!isFull)
                            {
                                Destroy(itemInstance.gameObject);
                                Debug.Log($"Picked up: {itemInstance.item.ItemName}");
                            }
                        }
                    }
                }
                else
                {
                    if (Physics.Raycast(ray, out RaycastHit hitPlace, interactRange))
                    {
                        Item itemToPlace = inventory.RemoveItem();

                        if (itemToPlace != null && itemToPlace.Prefab != null)
                        {
                            GameObject obj = Instantiate(itemToPlace.Prefab, hitPlace.point, Quaternion.identity);

                            // Align with surface and player rotation
                            obj.transform.up = hitPlace.normal;
                            Vector3 forwardOnPlane = Vector3.ProjectOnPlane(transform.forward, hitPlace.normal).normalized;
                            obj.transform.forward = forwardOnPlane;

                            ItemInstance instance = obj.GetComponent<ItemInstance>();
                            if (instance == null)
                            {
                                instance = obj.AddComponent<ItemInstance>();
                                instance.item = itemToPlace;
                            }

                            Debug.Log($"Placed item: {itemToPlace.ItemName}");
                        }
                    }
                    else
                    {
                        Debug.Log("No valid surface to place item.");
                    }
                }
            }
        }
}
    private void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    private void OnTake(InputValue iV)
    {

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactRange) && hit.collider != null)
        {
            ItemInstance itemInstance = hit.collider.GetComponentInParent<ItemInstance>();
            if (itemInstance != null)
            {
                Item item = itemInstance.item;

                if (item != null)
                {
                    bool isFull = !inventory.AddItem(item);
                    if (!isFull)
                    {
                        Destroy(hit.collider.gameObject);
                    }
                }
            }
        }
        else
        {
            Debug.Log("Nothing in range to destroy.");
        }

    }

    private void OnPlace(InputValue iV)
    {
        // Cast a ray from the camera forward
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
        {
            Item itemToPlace = inventory.RemoveItem();

            if (itemToPlace != null)
            {
                GameObject obj = Instantiate(itemToPlace.Prefab, hit.point, Quaternion.identity);

                // Align with surface and player rotation
                obj.transform.up = hit.normal;
                Vector3 forwardOnPlane = Vector3.ProjectOnPlane(transform.forward, hit.normal).normalized;
                obj.transform.forward = forwardOnPlane;

                ItemInstance instance = obj.GetComponent<ItemInstance>();
                if (instance == null)
                {
                    instance = obj.AddComponent<ItemInstance>();
                    instance.item = itemToPlace;
                }

                Debug.Log($"Placed item: {itemToPlace.ItemName}");
            }
        }
        else
        {
            Debug.Log("No valid surface to place item.");
        }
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

                if (id == lookFingerId)
                    lookFingerId = -1;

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
                lookFingerId = id;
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