using System;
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


    private InventorySlot[] inventorySlots;
    private InventorySlot[] handSlots;

    public InventorySlot SelectedSlot {get; private set ;}


    void Awake()
    {
#if UNITY_STANDALONE_WIN || UNITY_STANDALONE_OSX
        swapButton.gameObject.SetActive(false);
#else
        swapButton.gameObject.SetActive(true);
#endif
        swapButton.onClick.AddListener(OnHand);
        BuildWholeInventory();
        HandleSlotPressed(inventorySlots[0]);

    }

    public bool AddItem(Item item) {
        foreach (var slot in handSlots)
        {

            if (slot.AddItems(item))
            {
                AddToHand(item);
                return true;
            }
        }
        return false;
    }

    public Item RemoveItem()
    {
        if (handSlots[0] != null)
        {
            var (item, amount) = handSlots[0].RemoveItems();
            ClearHand();

            return item;
        }
        else
        {
            return null;
        }
    }

    void AddToHand(Item item)
    {
        if (item != null && item.Prefab != null)
        {
            GameObject obj = Instantiate(item.Prefab, Hand.transform);
            obj.transform.localPosition = Vector3.zero;
            Rigidbody rb = obj.GetComponentInChildren<Rigidbody>();

            if (rb != null)
            {
                rb.isKinematic = true;
                rb.useGravity = false;
            }

            ItemInstance instance = obj.GetComponent<ItemInstance>();
            if (instance != null)
                instance.item = item;
        }

       

    }

    void ClearHand()
    {
        if (Hand.transform.childCount > 0)
        {
            GameObject obj = Hand.transform.GetChild(0).gameObject;
            Destroy(obj);
        }
    }

    private void OnHand()
    {
        if (handSlots[0] != null && SelectedSlot != null)
        {

            var handItems = (item: handSlots[0].Item, amount: handSlots[0].Amount);
            var SelectedSlotItems = (item: SelectedSlot.Item, amount: SelectedSlot.Amount);

            handSlots[0].RemoveItems(handItems.amount);
            SelectedSlot.RemoveItems(SelectedSlotItems.amount);

            handSlots[0].AddItems(SelectedSlotItems.item, SelectedSlotItems.amount);
            SelectedSlot.AddItems(handItems.item, handItems.amount);

            ClearHand();
            AddToHand(SelectedSlotItems.item);

        }

    }



    private void OnScrollWheel(InputValue value)
    {
        int scrollValue = (int)value.Get<Vector2>().y;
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
        Debug.Log("BuildWholeInventory");
        inventorySlots = RebuildSlots(MainInv, InventorySize, null);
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
            newArray[i] = Instantiate(InventorySlotPrefab, root.transform)
                .GetComponent<InventorySlot>();

            newArray[i].gameObject.name = $"Slot_{i}";
            newArray[i].OnSlotPressed += HandleSlotPressed;
            newArray[i].IsSelectable = isSelectable;
            newArray[i].SetIcon(icon);
        }

        return newArray;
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