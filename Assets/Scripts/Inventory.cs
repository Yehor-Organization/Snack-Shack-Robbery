using UnityEngine;
using UnityEngine.InputSystem;
using System;
using static UnityEditor.Progress;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    public int InventorySize = 2;
    public int HandsCount = 1;

    [SerializeField] private GameObject Main;
    [SerializeField] private GameObject Hands;
    [SerializeField] private GameObject InventorySlotPrefab;
    [SerializeField] private Button swapButton;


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

            if (slot.AddItem(item))
            {
                return true;
            }
        }
        return false;
    }

    private void OnHand()
    {
        Debug.Log("Hi");
        if (handSlots[0] != null && SelectedSlot != null)
        {
            Item handItem = handSlots[0].Item;
            Item selectedSlotItem = SelectedSlot.Item;

            if (handItem != null)
            {
                bool added = SelectedSlot.AddItem(handItem);
                if (added || handItem & selectedSlotItem) 
                {
                    handSlots[0].RemoveItem();
                }
            }

            if (selectedSlotItem != null)
            {
                bool added = handSlots[0].AddItem(selectedSlotItem);

                if (added)
                {
                    SelectedSlot.RemoveItem();
                }
            }


            if (selectedSlotItem != null && handItem != null)
            {
                SelectedSlot.RemoveItem();
                handSlots[0].RemoveItem();

                SelectedSlot.AddItem(handItem);
                handSlots[0].AddItem(selectedSlotItem);
            }


        }
    }

    public Item RemoveItemFromSelectedSlot()
    {
        if (handSlots[0] != null)
        {
            return handSlots[0].RemoveItem();
        }
        else
        {
            return null;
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
        inventorySlots = RebuildSlots(Main, InventorySize);
        handSlots = RebuildSlots(Hands, HandsCount);
    }



    InventorySlot[] RebuildSlots(GameObject root, int slotCount)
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
        }

        return newArray;
    }

private void HandleSlotPressed(InventorySlot slot)
{
    Debug.Log($"HandleSlotPressed called with slot");

    if (SelectedSlot != null)
    {
        Debug.Log($"Deselecting previously selected slot: {SelectedSlot.gameObject.name}");
        SelectedSlot.Select(false);
    }

    if (SelectedSlot != slot)
    {
        SelectedSlot = slot;
        SelectedSlot.Select(true);
        Debug.Log($"Selected new slot: {SelectedSlot.gameObject.name}");
    }
    else
    {
        SelectedSlot = null;
        Debug.Log("Clicked the same slot again, now deselected");
    }
}
}