using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    public int InventorySize = 2;
    public int HandsInvCount = 1;

    [SerializeField] private GameObject MainInv;
    [SerializeField] private GameObject HandsInv;
    [SerializeField] private GameObject InventorySlotPrefab;
    [SerializeField] private Button swapButton;
    [SerializeField] private GameObject Hand;
    [SerializeField] private Sprite handIcon;

    [Tooltip("Uses the Hand and ScrollWheel actions of its UI map.")]
    [SerializeField] private InputActionAsset inputActions;

    [Header("Hiding items")]
    [SerializeField] private float pocketTime = 0.6f;
    [SerializeField] private float bagTime = 1.6f;
    [Tooltip("How long you still look guilty after hiding something.")]
    [SerializeField] private float suspiciousTime = 1.2f;


    private InventorySlot[] inventorySlots;
    private InventorySlot[] handSlots;
    private int pocketCount;
    private Coroutine hiding;
    private InputActionAsset ownActions;

    public bool IsHiding => hiding != null;
    public Item HandItem => handSlots[0].Item;
    public int HiddenItems => inventorySlots.Sum(slot => slot.Amount);
    public int TotalItems => HiddenItems + handSlots[0].Amount;

    public InventorySlot SelectedSlot {get; private set ;}


    void Awake()
    {
        swapButton.gameObject.SetActive(PlayerController.IsTouch);
        swapButton.onClick.AddListener(OnHand);
        BuildWholeInventory();
        HandleSlotPressed(inventorySlots[0]);

    }

    // A second PlayerInput would only get devices the player's own one left over,
    // so the inventory listens to its own copy of the actions instead.
    void OnEnable()
    {
        if (PlayerController.IsTouch || inputActions == null) return;

        ownActions = Instantiate(inputActions);
        InputAction hand = ownActions.FindAction("UI/Hand");
        InputAction scroll = ownActions.FindAction("UI/ScrollWheel");
        hand.performed += _ => OnHand();
        scroll.performed += context => OnScrollWheel(context.ReadValue<Vector2>().y);
        hand.Enable();
        scroll.Enable();
    }

    void OnDisable()
    {
        if (ownActions == null) return;
        ownActions.Disable();
        Destroy(ownActions);
    }

    /// <summary>Takes something in the hand. With from, it flies in from there.</summary>
    public bool AddItem(Item item, Vector3? from = null) {
        foreach (var slot in handSlots)
        {

            if (slot.AddItems(item))
            {
                AddToHand(item, from);
                return true;
            }
        }
        return false;
    }

    public Item RemoveItem()
    {
        var (item, amount) = handSlots[0].RemoveItems();
        RefreshHand();
        return item;
    }

    public int CountHidden(Item item)
    {
        return inventorySlots.Where(slot => slot.Item == item).Sum(slot => slot.Amount);
    }

    public Item RemoveRandomHidden()
    {
        // Mid-hide, the slots are about to change.
        if (IsHiding) return null;

        var filled = inventorySlots.Where(slot => slot.Item != null).ToList();
        if (filled.Count == 0) return null;
        return filled[UnityEngine.Random.Range(0, filled.Count)].RemoveItems().Item1;
    }

    /// <summary>Adds slower slots after the pockets, keeping everything already carried.</summary>
    public void AddBag(int extraSlots)
    {
        var slots = new List<InventorySlot>(inventorySlots);
        for (int i = 0; i < extraSlots; i++)
            slots.Add(CreateSlot(MainInv, slots.Count, null, true));
        inventorySlots = slots.ToArray();
        InventorySize = inventorySlots.Length;
    }

    private HeldItem held;

    void AddToHand(Item item, Vector3? from = null)
    {
        if (item != null && item.Prefab != null)
        {
            ClearHand();

            GameObject obj = Instantiate(item.Prefab, Hand.transform);
            obj.transform.localPosition = Vector3.zero;
            // Show the front of the pack to the thief.
            obj.transform.localRotation = Quaternion.Euler(0f, 180f + item.ShelfTurn, 0f);

            // The held item must not be hit by the ray that picks up and places items.
            foreach (var part in obj.GetComponentsInChildren<Transform>())
                part.gameObject.layer = Vision.IgnoreRaycastLayer;
            foreach (var itemCollider in obj.GetComponentsInChildren<Collider>())
                itemCollider.enabled = false;

            ItemInstance instance = obj.GetComponent<ItemInstance>();
            if (instance != null)
            {
                instance.item = item;
                instance.Freeze();
            }
            held = obj.AddComponent<HeldItem>();
            if (from != null) held.FlyFrom(from.Value);
        }
    }

    void RefreshHand()
    {
        if (handSlots[0].Item == null) ClearHand();
        else AddToHand(handSlots[0].Item);
    }

    void ClearHand()
    {
        foreach (Transform child in Hand.transform)
            Destroy(child.gameObject);
    }

    /// <summary>Hides the hand item, or takes the selected item out if the hand is empty.</summary>
    private void OnHand()
    {
        if (!GameManager.IsPlaying || IsHiding) return;

        Item handItem = handSlots[0].Item;
        if (handItem == null)
        {
            if (SelectedSlot != null) Swap(SelectedSlot);
            return;
        }

        InventorySlot target = FindSlotFor(handItem, handSlots[0].Amount) ?? SelectedSlot;
        if (target == null)
        {
            GameHUD.Instance?.Toast("No room. Select a slot to swap with.");
            return;
        }
        hiding = StartCoroutine(Hide(target));
    }

    // The selected slot first, then pockets, then the bag.
    private InventorySlot FindSlotFor(Item item, int amount)
    {
        if (SelectedSlot != null && SelectedSlot.CanAdd(item, amount)) return SelectedSlot;
        return inventorySlots.FirstOrDefault(slot => slot.CanAdd(item, amount));
    }

    private IEnumerator Hide(InventorySlot target)
    {
        float time = Array.IndexOf(inventorySlots, target) < pocketCount ? pocketTime : bagTime;
        time *= Gear.HideScale;
        Item item = handSlots[0].Item;
        int amount = handSlots[0].Amount;

        PlayerController.Instance?.MarkSuspicious(time + suspiciousTime);
        GameHUD.Instance?.ShowProgress("Hiding...", time);
        if (held != null) held.Stow(time);
        yield return new WaitForSeconds(time);
        hiding = null;

        // Placing the item or picking up another one cancels it.
        if (handSlots[0].Item != item || handSlots[0].Amount != amount) yield break;

        Swap(target);
        Sfx.Hide();
        target.Pop();
    }

    private void Swap(InventorySlot slot)
    {
        var hand = (item: handSlots[0].Item, amount: handSlots[0].Amount);

        if (hand.item != null && slot.CanAdd(hand.item, hand.amount))
        {
            handSlots[0].RemoveItems(hand.amount);
            slot.AddItems(hand.item, hand.amount);
        }
        else
        {
            var stored = (item: slot.Item, amount: slot.Amount);
            handSlots[0].RemoveItems(hand.amount);
            slot.RemoveItems(stored.amount);
            handSlots[0].AddItems(stored.item, stored.amount);
            slot.AddItems(hand.item, hand.amount);
        }

        RefreshHand();
    }

    private void OnScrollWheel(float scroll)
    {
        if (!GameManager.IsPlaying) return;

        // Scroll amounts differ between mice and platforms, so only the direction counts.
        int scrollValue = scroll > 0f ? 1 : scroll < 0f ? -1 : 0;
        if (scrollValue == 0)
        {
            return;
        }

        if (SelectedSlot == null)
        {
            HandleSlotPressed(inventorySlots[0]);
        }
        else
        {
            int index = Array.IndexOf(inventorySlots, SelectedSlot);
            int newIndex = index + scrollValue;
            if(newIndex > inventorySlots.Length - 1)
            {
                newIndex = 0;
            } else if(newIndex < 0){
                newIndex = inventorySlots.Length - 1;
            }

            HandleSlotPressed(inventorySlots[newIndex]);
        }


    }

    public void BuildWholeInventory()
    {
        if (Application.isPlaying) InventorySize += Gear.ExtraPockets;
        inventorySlots = RebuildSlots(MainInv, InventorySize, null);
        pocketCount = InventorySize;
        handSlots = RebuildSlots(HandsInv, HandsInvCount, handIcon, false);
    }



    InventorySlot[] RebuildSlots(GameObject root, int slotCount, Sprite icon, bool isSelectable = true)
    {
        if (this == null || root == null || InventorySlotPrefab == null)
            return null;

        for (int i = root.transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(root.transform.GetChild(i).gameObject);
        }

        InventorySlot[] newArray = new InventorySlot[slotCount];

        for (int i = 0; i < slotCount; i++)
        {
            newArray[i] = CreateSlot(root, i, icon, isSelectable);
        }

        return newArray;
    }

    InventorySlot CreateSlot(GameObject root, int index, Sprite icon, bool isSelectable)
    {
        InventorySlot slot = Instantiate(InventorySlotPrefab, root.transform).GetComponent<InventorySlot>();
        slot.gameObject.name = $"Slot_{index}";
        slot.OnSlotPressed += HandleSlotPressed;
        slot.IsSelectable = isSelectable;
        slot.SetIcon(icon);
        return slot;
    }

    private void HandleSlotPressed(InventorySlot slot)
    {
    
        if (!slot.IsSelectable)
        {
            return;
        }

        if (SelectedSlot != null)
        {
            SelectedSlot.Select(false);
        }

        if (SelectedSlot != slot)
        {
            SelectedSlot = slot;
            SelectedSlot.Select(true);
        }
        else
        {
            SelectedSlot = null;
        }
    }
}