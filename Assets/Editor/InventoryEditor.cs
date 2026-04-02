#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Inventory))]
public class InventoryEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        Inventory inv = (Inventory)target;

        if (GUILayout.Button("Rebuild Inventory"))
        {
            inv.BuildWholeInventory();
        }
    }
}
#endif