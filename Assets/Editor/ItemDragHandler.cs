using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class ItemDragHandler
{
    static ItemDragHandler()
    {
        SceneView.duringSceneGui += OnSceneGUI;
    }

    private static void OnSceneGUI(SceneView sceneView)
    {
        Event e = Event.current;

        // Only care about drag events
        if (e.type != EventType.DragUpdated && e.type != EventType.DragPerform)
            return;

        // Check if dragging ScriptableObjects
        if (DragAndDrop.objectReferences.Length == 0)
            return;

        bool hasItem = false;

        foreach (var obj in DragAndDrop.objectReferences)
        {
            if (obj is Item)
            {
                hasItem = true;
                break;
            }
        }

        if (!hasItem)
            return;

        // Show copy cursor
        DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

        if (e.type == EventType.DragPerform)
        {
            DragAndDrop.AcceptDrag();

            foreach (var obj in DragAndDrop.objectReferences)
            {
                if (obj is Item item)
                {
                    SpawnItemInScene(item, sceneView);
                }
            }
        }

        e.Use();
    }

    private static void SpawnItemInScene(Item item, SceneView sceneView)
    {
        if (item.Prefab == null)
        {
            Debug.LogWarning($"Item '{item.name}' has no prefab assigned!");
            return;
        }

        Ray ray = HandleUtility.GUIPointToWorldRay(Event.current.mousePosition);
        Vector3 position;

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            position = hit.point; // 👈 where your mouse hits something
        }
        else
        {
            // fallback if nothing is hit (like empty space)
            position = ray.origin + ray.direction * 5f;
        }
        GameObject obj = (GameObject)PrefabUtility.InstantiatePrefab(item.Prefab);
        obj.transform.position = position;

        // ✅ Ensure ItemInstance exists
        ItemInstance instance = obj.GetComponent<ItemInstance>();

        if (instance == null)
        {
            instance = Undo.AddComponent<ItemInstance>(obj);
            instance.item = item;
        }


        Selection.activeGameObject = obj;
        Undo.RegisterCreatedObjectUndo(obj, "Spawn Item");
    }
}