using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

/// <summary>
/// Puts the models from ArtSource/Blender/props.py into the prefabs and the store. The plain cubes stay as
/// invisible colliders, so gameplay is unchanged. Safe to run again after editing a model or the layout here.
/// </summary>
public static class StoreDressing
{
    private const string Props = "Assets/Models/Props/";
    private const string Prefabs = "Assets/Prefabs/GameObjects/";
    private const string RootName = "StoreModels";

    [MenuItem("Snack Shack/Rebuild Store Models")]
    public static void Run()
    {
        ImportModels();
        SetUpPrefabs();
        DressScene();
    }

    /// <summary>
    /// Everything that is not a person uses the World shader: it gets wet and snowed on, and plants and cloth move in
    /// the wind. Bend is how far the wind leans it, growing with height; flutter is how much the leaves stir, in metres.
    /// </summary>
    public static Material World(string name, float bend, float flutter, float tips = 0f, float push = 0f)
    {
        string path = Props + name + ".mat";
        var body = AssetDatabase.LoadAssetAtPath<Material>("Assets/Models/Characters/Character.mat");
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(AssetDatabase.LoadAssetAtPath<Shader>("Assets/Graphics/World.shader"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetTexture("_BaseMap", body.GetTexture("_BaseMap"));
        material.SetFloat("_Bend", bend);
        material.SetFloat("_Flutter", flutter);
        material.SetFloat("_Tips", tips);
        material.SetFloat("_Push", push);
        material.enableInstancing = true;
        EditorUtility.SetDirty(material);
        return material;
    }

    public static Material WorldFor(string model)
    {
        // What people wear looks like the rest of them.
        if (model == "hair_quiff" || model == "suit_space" || SnackShack.Shared.Catalog.Find(model) != null) return AssetDatabase.LoadAssetAtPath<Material>("Assets/Models/Characters/Character.mat");
        switch (model)
        {
            case "tree": case "pine": case "cherry_tree": case "cypress": case "tree_giant": case "dead_tree": return World("Trees", 0.020f, 0.030f);
            case "palm": case "banana_plant": case "spa_bamboo": case "dino_cycad": return World("Palms", 0.030f, 0.055f);
            case "bush": case "hedge": case "topiary": case "plant": case "jun_fern": case "pineapple_bush": return World("Bushes", 0.070f, 0.014f);
            case "corn": case "grass_tall": case "flowers": return World("Stalks", 0.110f, 0.014f, 0f, 1f);
            case "bunting": case "balloons": case "lights_string": return World("Cloth", 1.6f, 0.020f);
            default: return World("World", 0f, 0f);
        }
    }

    public static void ImportModels()
    {
        var body = AssetDatabase.LoadAssetAtPath<Material>("Assets/Models/Characters/Character.mat");
        body.enableInstancing = true;
        var glow = AssetDatabase.LoadAssetAtPath<Material>(Props + "Glow.mat");
        if (glow == null)
        {
            glow = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            glow.SetColor("_BaseColor", new Color(1.6f, 1.5f, 1.3f));
            AssetDatabase.CreateAsset(glow, Props + "Glow.mat");
        }
        var floor = AssetDatabase.LoadAssetAtPath<Material>(Props + "Floor.mat");
        if (floor == null)
        {
            floor = new Material(body);
            floor.SetFloat("_Smoothness", 0.55f);
            AssetDatabase.CreateAsset(floor, Props + "Floor.mat");
        }

        var changed = new List<string>();
        foreach (string guid in AssetDatabase.FindAssets("t:Model", new[] { "Assets/Models/Props" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var importer = (ModelImporter)AssetImporter.GetAtPath(path);
            Material look = path.EndsWith("/floor.fbx") ? floor : WorldFor(Path.GetFileNameWithoutExtension(path));
            // Models that are set up already are left alone, which saves minutes.
            var known = importer.GetExternalObjectMap();
            if (!importer.importAnimation && known.Count > 0 && known.Values.All(m => m == look || m == glow)) continue;
            importer.importAnimation = importer.importCameras = importer.importLights = false;
            importer.animationType = ModelImporterAnimationType.None;
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            // Materials that were replaced before are no longer in the model, only in this list.
            foreach (var old in known.Keys.Where(k => k.type == typeof(Material))) importer.AddRemap(old, old.name.StartsWith("Glow") ? glow : look);
            foreach (Material embedded in AssetDatabase.LoadAllAssetsAtPath(path).OfType<Material>())
            {
                bool shines = embedded.name.StartsWith("Glow");
                importer.AddRemap(new AssetImporter.SourceAssetIdentifier(embedded), shines ? glow : look);
            }
            AssetDatabase.WriteImportSettingsIfDirty(path);
            changed.Add(path);
        }
        // All together, so Unity can import several at once.
        AssetDatabase.StartAssetEditing();
        try { foreach (string path in changed) AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate); }
        finally { AssetDatabase.StopAssetEditing(); }
    }

    // ---------------------------------------------------------------- prefabs
    public static void SetUpPrefabs()
    {
        Product("Can", "can", new Vector3(0.14f, 0.28f, 0.14f));
        Product("Cereal", "cereal", new Vector3(0.10f, 0.50f, 0.40f));
        Product("ChocolateBar", "chocolate", new Vector3(0.10f, 0.03f, 0.30f));

        Edit("Camera", root =>
        {
            Transform body = root.transform.Find("Model/CameraBody"), arm = root.transform.Find("Model/CameraArm");
            Reskin(body, "camera_body", Quaternion.Euler(0f, 90f, 0f));
            Reskin(arm, "camera_arm", Quaternion.Euler(0f, 90f, 0f));
        });
        Edit("Light", root =>
        {
            Transform cube = root.transform.Find("Cube");
            Hide(cube);
            Transform old = root.transform.Find("Lamp");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var lamp = Place("lamp", root.transform, Vector3.zero, 90f);
            lamp.name = "Lamp";
            lamp.transform.localPosition = cube.localPosition;

            // One soft light per lamp. There used to be 17, far more than Unity can draw at once.
            Light[] lights = root.GetComponentsInChildren<Light>(true);
            for (int i = 1; i < lights.Length; i++) Object.DestroyImmediate(lights[i].gameObject);
            lights[0].transform.localPosition = cube.localPosition + Vector3.down * 1.6f;
            lights[0].type = LightType.Point;
            lights[0].range = 13f;
            lights[0].intensity = 9f;
            lights[0].color = new Color(1f, 0.96f, 0.88f);
            lights[0].shadows = LightShadows.None;
        });

        SaveAsPrefab("box", "DeliveryBox", box =>
        {
            box.AddComponent<BoxCollider>().size = Vector3.one * 0.8f;
            var obstacle = box.AddComponent<NavMeshObstacle>();
            obstacle.size = Vector3.one * 0.8f;
            obstacle.carving = true;
        });
        SaveAsPrefab("backpack", "Backpack", null);
        AssetDatabase.SaveAssets();
    }

    private static void SaveAsPrefab(string model, string name, System.Action<GameObject> extra)
    {
        var made = new GameObject(name);
        Place(model, made.transform, Vector3.zero, 0f);
        extra?.Invoke(made);
        PrefabUtility.SaveAsPrefabAsset(made, Prefabs + name + ".prefab");
        Object.DestroyImmediate(made);
    }

    public static void Edit(string prefab, System.Action<GameObject> change)
    {
        string path = Prefabs + prefab + ".prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        change(root);
        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
    }

    public static void Product(string prefab, string model, Vector3 size)
    {
        Edit(prefab, root =>
        {
            Transform part = root.transform.Find("Model");
            foreach (Transform child in part.Cast<Transform>().ToArray()) Object.DestroyImmediate(child.gameObject);
            Object.DestroyImmediate(part.GetComponent<MeshRenderer>());
            Object.DestroyImmediate(part.GetComponent<MeshFilter>());

            // Same collider as before, but on an unscaled object so the model keeps its shape.
            part.localScale = Vector3.one;
            var capsule = part.GetComponent<CapsuleCollider>();
            if (capsule != null) { capsule.radius = size.x * 0.5f; capsule.height = size.y; }
            var box = part.GetComponent<BoxCollider>();
            if (box != null) box.size = size;

            GameObject look = Place(model, part, Vector3.zero, 0f);
            look.transform.localPosition = Vector3.down * size.y * 0.5f;
            foreach (Transform t in look.GetComponentsInChildren<Transform>()) t.gameObject.layer = part.gameObject.layer;
        });
    }

    private static void Reskin(Transform part, string model, Quaternion turn)
    {
        foreach (var old in part.GetComponentsInChildren<MeshRenderer>())
            if (old.name != "FOV_Cone") old.enabled = false;
        Transform before = part.Find(model);
        if (before != null) Object.DestroyImmediate(before.gameObject);
        GameObject look = Place(model, part, Vector3.zero, 0f);
        look.name = model;
        look.transform.localPosition = Vector3.zero;
        look.transform.localRotation = turn;
    }

    private static void Hide(Transform part)
    {
        var shown = part.GetComponent<MeshRenderer>();
        if (shown != null) shown.enabled = false;
    }

    public static GameObject Place(string model, Transform parent, Vector3 position, float turn)
    {
        var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Props + model + ".fbx");
        var made = (GameObject)PrefabUtility.InstantiatePrefab(asset, parent);
        made.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, turn, 0f));
        var levels = made.GetComponent<LODGroup>();
        if (levels != null)
        {
            LOD[] lods = levels.GetLODs();
            bool big = levels.size > 3f;
            // Small goods keep their detail up to about 12 m away and never vanish inside the store.
            lods[0].screenRelativeTransitionHeight = big ? 0.25f : 0.02f;
            lods[lods.Length - 1].screenRelativeTransitionHeight = big ? 0.004f : 0.001f;
            levels.SetLODs(lods);
        }
        return made;
    }

    // ---------------------------------------------------------------- scene
    public static void DressScene()
    {
        Transform store = GameObject.Find("Store").transform;
        Transform old = store.Find(RootName);
        if (old != null) Object.DestroyImmediate(old.gameObject);
        Transform root = new GameObject(RootName).transform;
        root.SetParent(store, false);
        root.position = Vector3.zero;

        string[] colors = { "red", "teal", "mustard", "navy" };
        string[] posters = { "yum", "donut", "wanted", "cone", "camera", "pizza", "banana", "cup", "chili", "popcorn" };
        string[] stock = { "jars", "bags", "rolls", "crates", "cartons", "bottles" };
        int unit = 0;
        foreach (string group in new[] { "FrontAisles", "BackAsiles" })
            foreach (Transform aisle in store.Find(group))
            {
                foreach (Transform part in aisle) Hide(part);
                if (aisle.name == "Aisle (1)") continue;    // sits exactly on top of Aisle (2)
                bool front = group == "FrontAisles";
                float turn = aisle.eulerAngles.y - 180f, length = front ? 16f : 11f;
                Place((front ? "aisle16_" : "aisle11_") + colors[(unit + (front ? 0 : 1)) % 4], root, aisle.position, turn);

                // A different advert at each end, and mixed goods on the shelf nobody can reach.
                Vector3 along = Quaternion.Euler(0f, turn, 0f) * Vector3.left;
                Place("poster_" + posters[unit % 10], root, aisle.position, Quaternion.LookRotation(-along).eulerAngles.y);
                Place("poster_" + posters[(unit * 3 + 5) % 10], root, aisle.position + along * length * 1.12f, Quaternion.LookRotation(along).eulerAngles.y);
                int pieces = front ? 6 : 4;
                for (int i = 0; i < pieces; i++)
                {
                    float at = length * 0.06f + length * (i + 0.5f) / pieces;
                    Place("stock_" + stock[(unit * 5 + i * (1 + unit % 2 * 4)) % 6], root, aisle.position + along * at + Vector3.up * 2.795f, turn + (i % 2) * 180f);
                }
                unit++;
            }
        foreach (string group in new[] { "CashierStand", "StaffDoors" })
            foreach (var shown in store.Find(group).GetComponentsInChildren<MeshRenderer>()) shown.enabled = false;

        // Shell
        Material paint = Paint("Wall", new Color(0.94f, 0.91f, 0.84f));
        foreach (Transform wall in store.Find("Walls"))
        {
            var shown = wall.GetComponent<MeshRenderer>();
            shown.sharedMaterial = paint;
            shown.shadowCastingMode = ShadowCastingMode.Off;     // lets the main light in, like a skylight
        }
        NoShadow(Place("ceiling", root, new Vector3(19.64f, 8.985f, 40.54f), 90f));
        NoShadow(Place("floor", root, new Vector3(19.64f, 0.012f, 40.54f), 90f));
        Place("wall_front_a", root, new Vector3(13.14f, 0f, 11.04f), 0f);
        Place("wall_front_b", root, new Vector3(29.14f, 0f, 11.04f), 0f);
        Place("wall_back_a", root, new Vector3(14.14f, 0f, 70.04f), 180f);
        Place("wall_back_b", root, new Vector3(31.14f, 0f, 70.04f), 180f);
        Place("wall_long", root, new Vector3(5.14f, 0f, 40.54f), 90f);
        Place("wall_long", root, new Vector3(34.14f, 0f, 40.54f), -90f);
        Place("window_deals", root, new Vector3(9.0f, 3.9f, 10.54f), 180f);
        Place("window", root, new Vector3(14.5f, 3.9f, 10.54f), 180f);
        Place("window_snacks", root, new Vector3(30.6f, 3.9f, 10.54f), 180f);

        // Big boards on the walls, each one different
        Place("board_popcorn", root, new Vector3(5.16f, 4.3f, 18.0f), 90f);
        Place("board_camera", root, new Vector3(34.12f, 4.3f, 18.0f), -90f);
        Place("board_pizza", root, new Vector3(5.16f, 5.0f, 47.0f), 90f);
        Place("board_cone", root, new Vector3(34.12f, 5.0f, 47.0f), -90f);
        Place("board_donut", root, new Vector3(11.0f, 5.0f, 70.02f), 180f);
        Place("board_cup", root, new Vector3(17.5f, 5.0f, 70.02f), 180f);
        Place("board_wanted", root, new Vector3(31.3f, 4.6f, 70.02f), 180f);

        NoShadow(Place("street", root, new Vector3(22.64f, 0.055f, 10.04f), 180f));

        // Entrance and staff door
        Place("door_frame", root, new Vector3(22.64f, 0f, 10.54f), 180f);
        NoShadow(Place("storefront", root, new Vector3(22.64f, 7.0f, 9.86f), 180f));
        NoShadow(Place("awning", root, new Vector3(22.64f, 5.2f, 10.04f), 180f));
        Place("door", root, new Vector3(25.64f, 0f, 70.54f), 180f);
        Place("staff_sign", root, new Vector3(25.64f, 3.55f, 69.96f), 180f);

        // Checkout
        Place("counter", root, new Vector3(17.64f, 0f, 15.54f), 90f);
        Place("desk", root, new Vector3(16.14f, 0f, 19.54f), 0f);

        // Front of the store. These are solid, and shoppers walk around them.
        for (int i = 0; i < 4; i++) Solid(new[] { "fridge", "fridge_milk", "fridge_soda", "fridge_ice" }[i], root, new Vector3(5.66f, 0f, 13.2f + i * 2.5f), 90f, new Vector3(2.4f, 2.6f, 0.9f));
        for (int i = 0; i < 4; i++) Solid(new[] { "fridge_ice", "fridge_soda", "fridge", "fridge_milk" }[i], root, new Vector3(33.62f, 0f, 13.2f + i * 2.5f), -90f, new Vector3(2.4f, 2.6f, 0.9f));
        Solid("produce", root, new Vector3(10.6f, 0f, 15.0f), 90f, new Vector3(2.4f, 1.1f, 1.4f));
        Solid("produce_red", root, new Vector3(10.6f, 0f, 19.2f), 90f, new Vector3(2.4f, 1.1f, 1.4f));
        Solid("display", root, new Vector3(28.6f, 0f, 16.2f), 0f, new Vector3(1.8f, 1.6f, 1.2f));
        Solid("display_chips", root, new Vector3(28.6f, 0f, 20.6f), 0f, new Vector3(1.4f, 1.6f, 1.4f));
        for (int i = 0; i < 4; i++) Place("trolley", root, new Vector3(27.0f + i * 0.62f, 0f, 11.75f), 0f);
        Block(root, new Vector3(27.93f, 0.5f, 11.72f), new Vector3(2.5f, 1f, 1.1f));
        Solid("baskets", root, new Vector3(25.2f, 0f, 11.55f), 0f, new Vector3(0.5f, 0.8f, 0.36f));
        Solid("plant", root, new Vector3(20.4f, 0f, 11.55f), 0f, new Vector3(0.5f, 1.2f, 0.5f));
        Solid("plant", root, new Vector3(6.0f, 0f, 24.4f), 40f, new Vector3(0.5f, 1.2f, 0.5f));
        Solid("plant", root, new Vector3(29.1f, 0f, 69.4f), 110f, new Vector3(0.5f, 1.2f, 0.5f));

        // A numbered sign over every walkway
        for (int i = 0; i < 7; i++) Place("aisle_sign_" + (i + 1), root, new Vector3(7.64f + i * 4f, 4.75f, 27.5f), 180f);

        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.BatchingStatic);

        // Bag
        Transform bag = GameObject.Find("Bag").transform;
        Hide(bag);
        Transform before = bag.Find("Look");
        if (before != null) Object.DestroyImmediate(before.gameObject);
        GameObject tote = Place("bag", bag, bag.position + Vector3.down * 0.25f, 0f);
        tote.name = "Look";
        Vector3 s = bag.localScale;
        tote.transform.localScale = new Vector3(1f / s.x, 1f / s.y, 1f / s.z);

        // The player only needs a shadow: the camera sits inside the cylinder.
        GameObject.Find("Player").transform.Find("Cylinder").GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.ShadowsOnly;

        SetUpLight(root);
        EditorSceneManager.MarkSceneDirty(store.gameObject.scene);
    }

    private static void SetUpLight(Transform root)
    {
        Light sun = Object.FindObjectsByType<Light>().First(l => l.type == LightType.Directional);
        sun.transform.rotation = Quaternion.Euler(76f, 28f, 0f);
        sun.color = new Color(1f, 0.97f, 0.92f);
        sun.intensity = 1.15f;
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.42f;

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.78f, 0.77f, 0.75f);
        RenderSettings.ambientEquatorColor = new Color(0.80f, 0.78f, 0.74f);
        RenderSettings.ambientGroundColor = new Color(0.72f, 0.69f, 0.64f);

        var probe = new GameObject("Reflections").AddComponent<ReflectionProbe>();
        probe.transform.SetParent(root);
        probe.transform.position = new Vector3(19.64f, 4.5f, 40.54f);
        probe.size = new Vector3(29f, 9f, 59f);
        probe.boxProjection = true;
        probe.mode = ReflectionProbeMode.Realtime;
        probe.refreshMode = ReflectionProbeRefreshMode.OnAwake;
        probe.timeSlicingMode = ReflectionProbeTimeSlicingMode.IndividualFaces;
        probe.resolution = 128;
        probe.intensity = 0.7f;
    }

    private static Material Paint(string name, Color color)
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>(Props + name + ".mat");
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, Props + name + ".mat");
        }
        material.SetColor("_BaseColor", color);
        material.SetFloat("_Smoothness", 0.1f);
        return material;
    }

    public static void NoShadow(GameObject model)
    {
        foreach (var shown in model.GetComponentsInChildren<MeshRenderer>()) shown.shadowCastingMode = ShadowCastingMode.Off;
    }

    private static void Solid(string model, Transform root, Vector3 position, float turn, Vector3 size)
    {
        GameObject made = Place(model, root, position, turn);
        AddBlock(made, Vector3.up * size.y * 0.5f, size);
    }

    private static void Block(Transform root, Vector3 center, Vector3 size)
    {
        var made = new GameObject("Trolley Blocker");
        made.transform.SetParent(root);
        made.transform.position = center;
        AddBlock(made, Vector3.zero, size);
    }

    private static void AddBlock(GameObject made, Vector3 center, Vector3 size)
    {
        var box = made.AddComponent<BoxCollider>();
        box.center = center;
        box.size = size;
        var obstacle = made.AddComponent<NavMeshObstacle>();
        obstacle.center = center;
        obstacle.size = size;
        obstacle.carving = true;
    }
}
