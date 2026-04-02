using UnityEngine;
using UnityEngine.InputSystem;
using System;



#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteAlways]
public class Inventory : MonoBehaviour
{
    public int InventorySize = 2;
    public int HandsCount = 1;
    public GameObject Main;
    public GameObject Hands;
    public GameObject InventorySlotPrefab;
    private InventorySlot[] inventorySlots;
    private InventorySlot[] handSlots;

    public InventorySlot SelectedSlot {get; private set ;}

    public bool AddItem(Item item) {
        foreach (var slot in inventorySlots)
        {

            if (slot.AddItem(item))
            {
                return true;
            }
        }
        return false;
    }

    public Item RemoveItemFromSelectedSlot()
    {
        if (SelectedSlot != null)
        {
            return SelectedSlot.RemoveItem();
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

    void OnValidate()
    {
  

#if UNITY_EDITOR
        EditorApplication.delayCall += BuildWholeInventory;
#endif
    }

    private void BuildWholeInventory()
    {
        RebuildSlots(Main, inventorySlots, InventorySize);
        RebuildSlots(Hands, handSlots, HandsCount);
    }

    void Start()
    {
        BuildWholeInventory();
    }

    void RebuildSlots(GameObject root, InventorySlot[] invArray, int slotCount)
    {
        if (this == null || root == null || InventorySlotPrefab == null)
            return;

        for (int i = root.transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(root.transform.GetChild(i).gameObject);
        }

        invArray = new InventorySlot[slotCount];
        for (int i = 0; i < slotCount; i++)
        {
            invArray[i] = Instantiate(InventorySlotPrefab, root.transform).GetComponent<InventorySlot>();

            invArray[i].gameObject.name = $"Slot_{i}";
            invArray[i].OnSlotPressed += HandleSlotPressed;
        }
    }

    private void HandleSlotPressed(InventorySlot slot)
    {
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