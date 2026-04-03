using UnityEngine;
using UnityEditor;
using System.Reflection;

[CustomEditor(typeof(SecurityCamera))]
public class SecurityCameraEditor : Editor
{
    private MethodInfo generateMeshMethod;

    private void OnEnable()
    {
        SecurityCamera cam = (SecurityCamera)target;
        if (cam == null) return;

        // Get private method via reflection
        generateMeshMethod = typeof(SecurityCamera).GetMethod("GenerateMesh",
            BindingFlags.Instance | BindingFlags.NonPublic);

        // Use delayed call to ensure all references are assigned before regenerating
        EditorApplication.delayCall += () => SafeRegenerateFOV(cam);
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        SecurityCamera cam = (SecurityCamera)target;
        if (cam == null) return;

        if (GUILayout.Button("Regenerate FOV Cone"))
        {
            SafeRegenerateFOV(cam);
        }
    }

    private void SafeRegenerateFOV(SecurityCamera cam)
    {
        if (cam == null) return;

        // Register Undo so the creation/destruction doesn't break the scene state
        Undo.RecordObject(cam, "Regenerate FOV");

        // Invoke GenerateMesh
        if (generateMeshMethod != null)
            generateMeshMethod.Invoke(cam, null);

        // Force the scene to repaint so the mesh shows up instantly
        EditorUtility.SetDirty(cam);
        SceneView.RepaintAll();
    }
}