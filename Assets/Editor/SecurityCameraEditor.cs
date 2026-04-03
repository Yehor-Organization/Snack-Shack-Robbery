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

        // Only proceed if essential references exist
        if (cam.FOV == null || cam.fovMaterial == null || cam.cameraLense == null)
            return;

        // Delete old cone(s) safely
        for (int i = cam.FOV.transform.childCount - 1; i >= 0; i--)
        {
            GameObject child = cam.FOV.transform.GetChild(i).gameObject;
            if (child.name.Contains("FOV_Cone"))
                DestroyImmediate(child);
        }

        // Call the private GenerateMesh() method via reflection
        if (generateMeshMethod != null)
            generateMeshMethod.Invoke(cam, null);
    }
}