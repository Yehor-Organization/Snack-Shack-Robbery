#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using System.Linq;

[CreateAssetMenu(fileName = "New Item", menuName = "SnackShackRobbery/Item")]
public class Item : ScriptableObject
{
    //Just to see in editor
    [SerializeField, ReadOnly] private int itemID;
    public int ItemID => itemID;
    public string ItemName;
    public Sprite Icon;
    public int MaxAmountStacked;
    public GameObject Prefab;
    [Tooltip("Room each one gets on a shelf, in metres.")]
    public float ShelfSpacing = 0.5f;
    [Tooltip("Turn that makes the front of the pack face the shopper.")]
    public float ShelfTurn = 0f;


#if UNITY_EDITOR
    private void OnValidate()
    {
        // Import workers only read assets; giving out IDs is the editor's job.
        if (AssetDatabase.IsAssetImportWorkerProcess()) return;
        if (itemID < 0 || IsDuplicateID(itemID))
        {
            itemID = GenerateUniqueID();
            EditorUtility.SetDirty(this);
        }
    }
    private int GenerateUniqueID()
    {
        string[] guids = AssetDatabase.FindAssets("t:Item");

        var usedIDs = guids
            .Select(guid => AssetDatabase.LoadAssetAtPath<Item>(AssetDatabase.GUIDToAssetPath(guid)))
            .Where(item => item != null && item != this)
            .Select(item => item.ItemID)
            .ToHashSet();

        int newID = 0;
        while (usedIDs.Contains(newID))
            newID++;

        return newID;
    }

    private bool IsDuplicateID(int id)
    {
        string[] guids = AssetDatabase.FindAssets("t:Item");

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Item existingItem = AssetDatabase.LoadAssetAtPath<Item>(path);

            if (existingItem != null && existingItem != this)
            {
                if (existingItem.ItemID == id)
                    return true;
            }
        }

        return false;
    }
#endif
}