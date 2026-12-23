using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class ItemDragHandler
{
    static ItemDragHandler()
    {
        SceneView.duringSceneGui += OnSceneGUI;
        EditorApplication.hierarchyWindowItemByEntityIdOnGUI += OnHierarchyGUI; // 👈 NEW
    }

    // ------------------------
    // SCENE VIEW (your current)
    // ------------------------
    private static void OnSceneGUI(SceneView sceneView)
    {
        Event e = Event.current;

        if (e.type != EventType.DragUpdated && e.type != EventType.DragPerform)
            return;

        if (!HasItem()) return;

        DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

        if (e.type == EventType.DragPerform)
        {
            DragAndDrop.AcceptDrag();

            foreach (var obj in DragAndDrop.objectReferences)
            {
                if (obj is Item item)
                    SpawnItemInScene(item, null);
            }
        }

        e.Use();
    }

    // ------------------------
    // HIERARCHY (NEW)
    // ------------------------
    private static void OnHierarchyGUI(EntityId entityId, Rect rect)
    {
        Event e = Event.current;

        if (!rect.Contains(e.mousePosition))
            return;

        if (e.type != EventType.DragUpdated && e.type != EventType.DragPerform)
            return;

        if (!HasItem()) return;

        DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

        if (e.type == EventType.DragPerform)
        {
            DragAndDrop.AcceptDrag();

            GameObject parent = EditorUtility.EntityIdToObject(entityId) as GameObject;

            foreach (var obj in DragAndDrop.objectReferences)
            {
                if (obj is Item item)
                    SpawnItemAsChild(item, parent);
            }
        }

        e.Use();
    }

    private static bool HasItem()
    {
        foreach (var obj in DragAndDrop.objectReferences)
        {
            if (obj is Item)
                return true;
        }
        return false;
    }

    // ------------------------
    // SPAWN METHODS
    // ------------------------
    private static void SpawnItemInScene(Item item, GameObject parent)
    {
        if (item.Prefab == null)
        {
            Debug.LogWarning($"Item '{item.name}' has no prefab assigned!");
            return;
        }

        Ray ray = HandleUtility.GUIPointToWorldRay(Event.current.mousePosition);

        Vector3 position;
        if (Physics.Raycast(ray, out RaycastHit hit))
            position = hit.point;
        else
            position = ray.origin + ray.direction * 5f;

        GameObject obj = (GameObject)PrefabUtility.InstantiatePrefab(item.Prefab);
        obj.transform.position = position;

        if (parent != null)
            obj.transform.SetParent(parent.transform);

        SetupInstance(obj, item);
    }

    private static void SpawnItemAsChild(Item item, GameObject parent)
    {
        if (item.Prefab == null || parent == null) return;

        GameObject obj = (GameObject)PrefabUtility.InstantiatePrefab(item.Prefab);

        // Register FIRST so Undo captures everything after
        Undo.RegisterCreatedObjectUndo(obj, "Spawn Item");

        obj.transform.SetParent(parent.transform, worldPositionStays: false);
        obj.transform.localPosition = Vector3.zero;
        obj.transform.localRotation = Quaternion.identity;

        ItemInstance instance = obj.GetComponent<ItemInstance>();
        if (instance == null)
            instance = Undo.AddComponent<ItemInstance>(obj);

        instance.item = item;

        Selection.activeGameObject = obj;
    }

    private static void SetupInstance(GameObject obj, Item item)
    {
        ItemInstance instance = obj.GetComponent<ItemInstance>();

        if (instance == null)
        {
            instance = Undo.AddComponent<ItemInstance>(obj);
        }

        instance.item = item;

        Selection.activeGameObject = obj;
        Undo.RegisterCreatedObjectUndo(obj, "Spawn Item");
    }
}