using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteAlways]
public class Inventory : MonoBehaviour
{
    public int InventorySize = 5;
    public GameObject InventoryUI;
    public GameObject InventorySlotPrefab;
    private GameObject[] inventorySlots;

    private InventorySlot selectedSlot;

    public bool AddItem(Item item) {
        foreach (var slotO in inventorySlots)
        {
            InventorySlot slot = slotO.GetComponent<InventorySlot>();

            if (slot.AddItem(item))
            {
                return true;
            }
        }
        return false;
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

        inventorySlots = new GameObject[InventorySize];
        for (int i = 0; i < InventorySize; i++)
        {
            inventorySlots[i] = Instantiate(InventorySlotPrefab, InventoryUI.transform);
            inventorySlots[i].name = $"Slot_{i}";
            inventorySlots[i].GetComponent<InventorySlot>().OnSlotPressed += HandleSlotPressed;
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