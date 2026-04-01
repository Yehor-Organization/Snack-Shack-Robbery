#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using System.Linq;

[CreateAssetMenu(fileName = "New Item", menuName = "SnackShackRobbery/Item")]
public class Item : ScriptableObject
{
    //Just to see in editor
    [SerializeField] private int itemID;
    public int ItemID { get; private set; } = -1;
    public string ItemName;
    public Sprite Icon;
    public int MaxAmountStacked;
    public GameObject Prefab;


#if UNITY_EDITOR
    private void OnValidate()
    {
        // If ItemID is 0 (default), assign a unique one
        if (ItemID == -1)
        {
            ItemID = GenerateUniqueID();
            EditorUtility.SetDirty(this); // mark asset as dirty so it saves
        }
        itemID = ItemID;

    }
    private int GenerateUniqueID()
    {
        // Find all items in the project
        string[] guids = AssetDatabase.FindAssets("t:Item");
        int maxID = -1; // start from -1 to allow 0 as valid ID

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Item existingItem = AssetDatabase.LoadAssetAtPath<Item>(path);
            if (existingItem != null && existingItem != this)
            {
                // Ignore uninitialized items (-1)
                if (existingItem.ItemID > maxID)
                    maxID = existingItem.ItemID;
            }
        }

        return maxID + 1; // next unique ID
    }
#endif
}