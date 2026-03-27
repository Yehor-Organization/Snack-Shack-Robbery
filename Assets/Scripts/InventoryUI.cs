using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteAlways]
public class InventoryUI : MonoBehaviour
{
    public int InventorySize = 5;
    public GameObject Inventory;
    public GameObject InventorySlot;
    private GameObject[] inventorySlots;

    void OnValidate()
    {
        if (Inventory == null || InventorySlot == null)
            return;

#if UNITY_EDITOR
        EditorApplication.delayCall += RebuildSlots;
#endif
    }

    void RebuildSlots()
    {
        if (this == null || Inventory == null || InventorySlot == null)
            return;

        for (int i = Inventory.transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(Inventory.transform.GetChild(i).gameObject);
        }

        inventorySlots = new GameObject[InventorySize];
        for (int i = 0; i < InventorySize; i++)
        {
            inventorySlots[i] = Instantiate(InventorySlot, Inventory.transform);
            inventorySlots[i].name = $"Slot_{i}";
        }
    }
}