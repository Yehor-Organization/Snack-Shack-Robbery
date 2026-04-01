using UnityEngine;
using UnityEngine.InputSystem;
using System;
using UnityEditor.Rendering.LookDev;



#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteAlways]
public class Inventory : MonoBehaviour
{
    public int InventorySize = 5;
    public GameObject InventoryUI;
    public GameObject InventorySlotPrefab;
    private InventorySlot[] inventorySlots;

    private InventorySlot selectedSlot;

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

    private void OnScrollWheel(InputValue value)
    {
        int scrollValue = (int)value.Get<Vector2>().y;
        if (scrollValue == 0)
        {
            return;
        }

        if (selectedSlot == null)
        {
            HandleSlotPressed(inventorySlots[0]);
        }
        else
        {
            int index = Array.IndexOf(inventorySlots, selectedSlot);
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
        if (InventoryUI == null || InventorySlotPrefab == null)
            return;

#if UNITY_EDITOR
        EditorApplication.delayCall += RebuildSlots;
#endif
    }

    void Start()
    {
        RebuildSlots();
    }

    void RebuildSlots()
    {
        if (this == null || InventoryUI == null || InventorySlotPrefab == null)
            return;

        for (int i = InventoryUI.transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(InventoryUI.transform.GetChild(i).gameObject);
        }

        inventorySlots = new InventorySlot[InventorySize];
        for (int i = 0; i < InventorySize; i++)
        {
            inventorySlots[i] = Instantiate(InventorySlotPrefab, InventoryUI.transform).GetComponent<InventorySlot>();

            inventorySlots[i].gameObject.name = $"Slot_{i}";
            inventorySlots[i].OnSlotPressed += HandleSlotPressed;
        }
    }

    private void HandleSlotPressed(InventorySlot slot)
    {
        if (selectedSlot != null)
        {
            selectedSlot.Select(false);
        }

        if (selectedSlot != slot)
        {

            selectedSlot = slot;
            selectedSlot.Select(true);
        }
        else
        {
            selectedSlot = null;
        }
        
        
    }

}