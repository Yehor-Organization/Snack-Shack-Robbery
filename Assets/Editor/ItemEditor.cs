using UnityEditor;
using UnityEngine;
using System;
using System.Reflection;
using Object = UnityEngine.Object;

[CustomEditor(typeof(Item))]
public class Itemditor : Editor
{
    private Item item => target as Item;

    private string lastFileName;
    private string lastItemName;

    public override void OnInspectorGUI()
    {
        // Draw the default inspector
        DrawDefaultInspector();

        // Handle name syncing
        SyncName();
    }

    private void SyncName()
    {
        string path = AssetDatabase.GetAssetPath(item);
        if (string.IsNullOrEmpty(path)) return;

        string currentFileName = System.IO.Path.GetFileNameWithoutExtension(path);

        if (currentFileName != lastFileName)
        {
            item.ItemName = currentFileName;
        }
        else if (item.ItemName != lastItemName && !string.IsNullOrEmpty(item.ItemName))
        {
            AssetDatabase.RenameAsset(path, item.ItemName);
        }

        item.name = item.ItemName;

        lastFileName = currentFileName;
        lastItemName = item.ItemName;
    }

    public override Texture2D RenderStaticPreview(string assetPath, Object[] subAssets, int width, int height)
    {
        if (item.Icon != null)
        {
            Type t = GetType("UnityEditor.SpriteUtility");
            if (t != null)
            {
                MethodInfo method = t.GetMethod("RenderStaticPreview", new[] { typeof(Sprite), typeof(Color), typeof(int), typeof(int) });
                if (method != null)
                {
                    object ret = method.Invoke("RenderStaticPreview", new object[] { item.Icon, Color.white, width, height });
                    if (ret is Texture2D)
                        return ret as Texture2D;
                }
            }
        }
        return base.RenderStaticPreview(assetPath, subAssets, width, height);
    }

    private static Type GetType(string typeName)
    {
        var type = Type.GetType(typeName);
        if (type != null)
            return type;

        var currentAssembly = Assembly.GetExecutingAssembly();
        var referencedAssemblies = currentAssembly.GetReferencedAssemblies();
        foreach (var assemblyName in referencedAssemblies)
        {
            var assembly = Assembly.Load(assemblyName);
            if (assembly != null)
            {
                type = assembly.GetType(typeName);
                if (type != null)
                    return type;
            }
        }
        return null;
    }
}