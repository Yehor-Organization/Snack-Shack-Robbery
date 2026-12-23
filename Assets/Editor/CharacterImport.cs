using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Sets up characters made by ArtSource/Blender/characters.py. They are modelled with hanging arms so armpits
/// stay clean, so the T-pose Unity needs for humanoid animation is worked out here and saved with the model.
/// </summary>
public static class CharacterImport
{
    private const string MaterialPath = "Assets/Models/Characters/Character.mat";
    private const string PalettePath = "Assets/Models/Characters/CharacterPalette.png";

    public static Avatar Setup(string modelPath)
    {
        var importer = (ModelImporter)AssetImporter.GetAtPath(modelPath);
        importer.importAnimation = false;
        importer.importCameras = false;
        importer.importLights = false;
        importer.animationType = ModelImporterAnimationType.Generic;
        importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
        importer.SaveAndReimport();

        Material material = GetMaterial();
        foreach (var embedded in AssetDatabase.LoadAllAssetsAtPath(modelPath).OfType<Material>())
            importer.AddRemap(new AssetImporter.SourceAssetIdentifier(embedded), material);

        GameObject model = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(modelPath));
        try
        {
            Transform[] all = model.GetComponentsInChildren<Transform>();
            Raise(all, "Left", Vector3.left);
            Raise(all, "Right", Vector3.right);

            var human = new List<HumanBone>();
            foreach (string bone in HumanTrait.BoneName)
            {
                if (all.All(t => t.name != bone)) continue;
                human.Add(new HumanBone { boneName = bone, humanName = bone, limit = new HumanLimit { useDefaultValues = true } });
            }

            HumanDescription description = importer.humanDescription;
            description.human = human.ToArray();
            description.skeleton = all.Select(t => new SkeletonBone
            {
                name = t.name, position = t.localPosition, rotation = t.localRotation, scale = t.localScale
            }).ToArray();
            description.upperArmTwist = description.lowerArmTwist = 0.5f;
            description.upperLegTwist = description.lowerLegTwist = 0.5f;
            description.armStretch = description.legStretch = 0.05f;

            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.humanDescription = description;
        }
        finally
        {
            Object.DestroyImmediate(model);
        }
        importer.SaveAndReimport();
        return AssetDatabase.LoadAllAssetsAtPath(modelPath).OfType<Avatar>().FirstOrDefault();
    }

    /// <summary>Colour variants of the shoppers: the same model with another palette.</summary>
    public static Material[] Looks()
    {
        Material first = GetMaterial();
        var looks = new List<Material> { first };
        foreach (string look in new[] { "B", "C", "D", "E", "F" })
        {
            string path = MaterialPath.Replace(".mat", look + ".mat");
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(first);
                AssetDatabase.CreateAsset(material, path);
            }
            material.SetTexture("_BaseMap", Palette(PalettePath.Replace(".png", look + ".png")));
            looks.Add(material);
        }
        return looks.ToArray();
    }

    /// <summary>Makes a prefab that behaves like the guard but wears another model.</summary>
    public static GameObject MakePrefab(string model, string prefabName, float scale, Material[] looks)
    {
        string modelPath = "Assets/Models/Characters/" + model + ".fbx";
        Avatar avatar = Setup(modelPath);
        var guard = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/GameObjects/Guard.prefab");
        var made = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(modelPath));
        made.name = prefabName;
        made.transform.localScale = Vector3.one * scale;
        foreach (Transform t in made.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = guard.layer;

        foreach (Component source in guard.GetComponents<Component>())
        {
            if (source is Transform || source is LODGroup) continue;
            Component target = made.GetComponent(source.GetType());
            if (target == null) target = made.AddComponent(source.GetType());
            EditorUtility.CopySerialized(source, target);
        }
        made.GetComponent<Animator>().avatar = avatar;

        var levels = made.GetComponent<LODGroup>();
        LOD[] lods = levels.GetLODs();
        float[] heights = { 0.45f, 0.15f, 0.01f };
        for (int i = 0; i < lods.Length; i++) lods[i].screenRelativeTransitionHeight = heights[i];
        levels.SetLODs(lods);

        var npc = new SerializedObject(made.GetComponent<NPC>());
        SerializedProperty list = npc.FindProperty("looks");
        list.arraySize = looks.Length;
        for (int i = 0; i < looks.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = looks[i];
        npc.ApplyModifiedPropertiesWithoutUndo();

        GameObject saved = PrefabUtility.SaveAsPrefabAsset(made, "Assets/Prefabs/GameObjects/" + prefabName + ".prefab");
        Object.DestroyImmediate(made);
        return saved;
    }

    private static void Raise(Transform[] all, string side, Vector3 outward)
    {
        string[] chain = { "UpperArm", "LowerArm", "Hand" };
        for (int i = 0; i < chain.Length - 1; i++)
        {
            Transform bone = all.First(t => t.name == side + chain[i]);
            Transform next = all.First(t => t.name == side + chain[i + 1]);
            bone.rotation = Quaternion.FromToRotation(next.position - bone.position, outward) * bone.rotation;
        }
    }

    private static Material GetMaterial()
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        if (material != null) return material;

        material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        material.SetTexture("_BaseMap", Palette(PalettePath));
        material.SetFloat("_Smoothness", 0.15f);
        AssetDatabase.CreateAsset(material, MaterialPath);
        return material;
    }

    private static Texture2D Palette(string path)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
}
