using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Area))]
public class AreaEditor : Editor
{
    public override void OnInspectorGUI()
    {
        Area area = (Area)target;

        // Draw shape enum
        area.shape = (Area.AreaShape)EditorGUILayout.EnumPopup("Shape", area.shape);

        EditorGUILayout.Space();

        // Show only relevant field
        if (area.shape == Area.AreaShape.Sphere)
        {
            area.Radius = EditorGUILayout.FloatField("Radius", area.Radius);
        }
        else if (area.shape == Area.AreaShape.Cube)
        {
            area.CubeSize = EditorGUILayout.Vector3Field("Cube Size", area.CubeSize);
        }

        // Mark dirty so Unity saves changes
        if (GUI.changed)
        {
            EditorUtility.SetDirty(area);
        }
    }
}