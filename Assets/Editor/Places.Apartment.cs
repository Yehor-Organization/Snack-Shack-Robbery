using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>The thief's apartment: the main menu, and the place to get ready for a job.</summary>
public static partial class Places
{
    public static void Apartment()
    {
        PlaceKit k = Begin("Menu", 0.5f, 1.0f, 4f);
        Sky("Menu", 20f, 200f, C(1f, 0.75f, 0.5f), 1.4f, C(0.52f, 0.50f, 0.56f), C(0.54f, 0.47f, 0.42f), C(0.36f, 0.29f, 0.25f), C(0.20f, 0.40f, 0.70f), C(0.70f, 0.65f, 0.65f), 0f, C(0.98f, 0.70f, 0.45f), 90f, 320f);

        // The city, five floors down
        const float street = -14f;
        k.Ground(-160f, -190f, 160f, 40f, "charcoal", street);
        for (int i = 0; i < 26; i++)
        {
            float x = -110f + i % 9 * 27f + i / 9 * 8f, z = -42f - i / 9 * 34f, h = 16f + i * 7 % 6 * 6f + i / 9 * 7f;
            string[] walls = { "tan", "red_dark", "steel", "cream", "maroon", "grey" };
            City(k, x, z, 15f + i * 5 % 4 * 2f, 13f, street, h, walls[i % walls.Length]);
        }
        for (int i = 0; i < 9; i++) k.Put("streetlamp", -40f + i * 10f, -22f, 180f, street, false);
        string[] cars = { "car_red", "car_taxi", "car_navy", "car_cream", "car_teal", "van" };
        for (int i = 0; i < 9; i++) k.Put(cars[i % 6], -36f + i * 9.4f, i % 2 == 0 ? -26f : -30f, i % 2 == 0 ? 90f : -90f, street, false);

        // One long room, with a bedroom corner behind half a wall
        k.Bounds(-7f, -4f, 7f, 4f);
        k.Wall(-7f, -4f, 7f, -4f, 3.1f, "red_dark", "wall", false, PlaceKit.Window(0.8f, 2.4f, 0.9f, 2.5f), PlaceKit.Window(3.8f, 9.2f, 0.45f, 2.7f), PlaceKit.Window(10f, 13f, 0.9f, 2.6f));
        k.Wall(7f, -4f, 7f, 4f, 3.1f, "red_dark", "wall", false, PlaceKit.Window(4.6f, 6.2f, 1.1f, 2.4f));
        k.Wall(7f, 4f, -7f, 4f, 3.1f, "red_dark", "cream", false);
        k.Wall(-7f, 4f, -7f, -4f, 3.1f, "red_dark", "wall", false);
        k.Wall(-3.9f, -0.7f, -3.9f, -4f, 3.1f, "wall", "wall", false);
        k.Tiles(-6.9f, -3.9f, 2.9f, 3.9f, 0.7f, "wood", "tan"); k.Tiles(2.9f, -3.9f, 6.9f, 3.9f, 0.5f, "tile_a", "teal");
        k.Slab(-7f, -4f, 7f, 4f, 3.1f, 0.15f, "wall");
        k.Box(new Vector3(-0.5f, 3.0f, 0f), new Vector3(12.8f, 0.18f, 0.22f), "wood_dark"); k.Box(new Vector3(2.9f, 3.0f, 0f), new Vector3(0.22f, 0.18f, 7.8f), "wood_dark");
        foreach (float z in new[] { -3.86f, 3.86f }) k.Box(new Vector3(0f, 0.07f, z), new Vector3(13.8f, 0.14f, 0.04f), "wood_dark");
        // Bricks showing through the plaster
        for (int i = 0; i < 15; i++) k.Box(new Vector3(-6.86f, 1.0f + i / 3 * 0.17f, -2.6f + i % 3 * 0.42f + i / 3 % 2 * 0.18f), new Vector3(0.03f, 0.13f, 0.36f), i % 4 == 0 ? "maroon" : "red_dark");
        // Curtains
        foreach (Vector2 c in new[] { new Vector2(-3.4f, 0f), new Vector2(2.4f, 0f) }) for (int i = 0; i < 4; i++) k.Box(new Vector3(c.x + i * 0.12f, 1.45f, -3.78f + i % 2 * 0.05f), new Vector3(0.13f, 2.6f, 0.06f), "mustard");
        k.Box(new Vector3(-0.5f, 2.80f, -3.76f), new Vector3(6.6f, 0.05f, 0.05f), "brass");

        // Living room
        k.Put("rug", -1.0f, 0.1f, 0f, 0f, false, 1.15f);
        k.Put("sofa", -1.2f, -1.55f, 0f);
        k.Put("coffee_table", -1.2f, 0.15f, 0f);
        k.Put("lamp_floor", 0.55f, -2.2f); k.Put("plant", -3.2f, -3.2f, 30f, 0f, true, 0.8f); k.Put("moving_boxes", -3.0f, 3.4f, 5f); k.Put("teddy", -0.55f, -1.7f, 15f, 0.50f, false);
        HomeThing tv = Use(k.Put("tv", -1.95f, 3.6f, 180f), HomeThing.EKind.Television);
        tv.Part = Screen(tv.transform);

        // The job board
        GameObject board = k.Put("cork_board", 0.85f, 3.87f, 180f, 1.72f);
        Use(board, HomeThing.EKind.Board);
        k.Lamp(0.85f, 3.0f, 2.6f, 1.9f, 5f, C(1f, 0.88f, 0.70f), false);
        GameObject shelf = k.Put("bookshelf", -3.62f, -2.35f, 90f);
        Use(shelf, HomeThing.EKind.Trophies);

        // Kitchen
        Use(k.Put("fridge_home", 2.95f, 3.55f, 180f), HomeThing.EKind.Fridge);
        Use(k.Put("kitchen", 5.1f, 3.6f, 180f), HomeThing.EKind.Stove);
        k.Counter(4.5f, 0.4f, 90f, 1.6f, 0.9f, 0.76f, "wood_dark", "wood", false);
        k.Put("chair", 3.7f, 0.1f, 95f); k.Put("chair_red", 5.35f, 0.7f, -80f); k.Put("pie", 4.4f, 0.0f, 0f, 0.76f, false); k.Put("soda", 4.7f, 0.65f, 0f, 0.76f, false); k.Put("honey", 4.25f, 0.8f, 0f, 0.76f, false);
        k.Lamp(5.1f, 2.7f, 2.4f, 2.4f, 5f, C(1f, 0.92f, 0.78f), false); k.Lamp(4.5f, 2.6f, 0.4f, 2.6f, 5f, C(1f, 0.85f, 0.6f), false);

        // Desk with the laptop, arcade and radio
        Use(k.Put("desk_home", 6.5f, -1.2f, -90f), HomeThing.EKind.Laptop); k.Put("office_chair", 5.6f, -1.3f, 70f);
        Use(k.Put("arcade", 6.4f, -3.1f, -60f), HomeThing.EKind.Arcade);
        k.Counter(2.9f, -3.55f, 0f, 1.5f, 0.5f, 0.7f, "wood", "wood_dark", false);
        Use(k.Put("radio", 2.75f, -3.5f, 10f, 0.7f), HomeThing.EKind.Radio); k.Put("flowers", 3.35f, -3.6f, 0f, 0.7f, false, 0.45f);

        // Bedroom corner and the front door
        Use(k.Put("bed", -5.75f, -2.75f, 0f), HomeThing.EKind.Bed);
        Use(k.Put("wardrobe", -6.55f, 1.0f, 90f), HomeThing.EKind.Wardrobe);
        k.Box(new Vector3(-5.2f, 1.05f, 3.84f), new Vector3(1.0f, 2.1f, 0.08f), "leaf_dark"); k.Box(new Vector3(-5.2f, 2.15f, 3.84f), new Vector3(1.2f, 0.1f, 0.12f), "wood_dark"); k.Box(new Vector3(-4.82f, 1.0f, 3.78f), new Vector3(0.08f, 0.08f, 0.08f), "brass"); k.Box(new Vector3(-5.2f, 0.02f, 3.3f), new Vector3(1.0f, 0.03f, 0.6f), "tan");
        k.Put("sneakers", -6.0f, 3.5f, 160f, 0f, false); k.Put("backpack", -6.5f, 3.4f, 120f, 0f, false); k.Put("board_wanted", -3.75f, -1.1f, 90f, 1.55f, false, 0.32f); k.Put("board_donut", -6.86f, -2.9f, 90f, 2.0f, false, 0.32f);
        k.Lamp(-5.4f, 2.7f, 0f, 2.4f, 5.5f, C(1f, 0.80f, 0.55f), false); k.Lamp(0.55f, 2.2f, -2.2f, 3.4f, 6f, C(1f, 0.78f, 0.50f), false);

        GameObject cat = k.Put("cat", 0.35f, -0.65f, 200f);
        Use(cat, HomeThing.EKind.Cat);

        k.Sky(new Rect(-30f, -30f, 60f, 60f), false, true, Weather.EKind.Sunny, Weather.EKind.Rain, Weather.EKind.Storm, Weather.EKind.Snow, Weather.EKind.Cloudy);
        k.Finish(Folder);

        // Moving things must not be baked into the walls.
        foreach (Transform part in cat.GetComponentsInChildren<Transform>()) GameObjectUtility.SetStaticEditorFlags(part.gameObject, 0);

        var home = new GameObject("Home").AddComponent<Home>();
        home.Sun = RenderSettings.sun;
        home.Board = board.transform;
        home.Trophies = shelf.transform;
        home.NotePaper = Paper();
        var view = new GameObject("Intro View").transform;
        view.SetParent(home.transform);
        view.position = new Vector3(0.55f, 1.18f, 0.75f);
        view.LookAt(new Vector3(-1.05f, 0.95f, -1.7f));
        home.IntroView = view;
        home.Thief = Thief(new Vector3(-1.45f, 0f, -1.35f));
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), "Assets/Scenes/Menu.unity");
    }

    private static HomeThing Use(GameObject made, HomeThing.EKind kind)
    {
        var thing = made.AddComponent<HomeThing>();
        thing.Kind = kind;
        return thing;
    }

    private static void City(PlaceKit k, float x, float z, float sizeX, float sizeZ, float bottom, float height, string wall)
    {
        k.Box(new Vector3(x, bottom + height / 2, z), new Vector3(sizeX, height, sizeZ), wall);
        k.Box(new Vector3(x, bottom + height + 0.3f, z), new Vector3(sizeX + 0.6f, 0.6f, sizeZ + 0.6f), "charcoal");
        k.Box(new Vector3(x + 2f, bottom + height + 1.6f, z), new Vector3(2.4f, 2.4f, 2.4f), "wood_dark");
        for (float y = 2.6f; y < height - 1.4f; y += 3.1f)
            for (float o = -sizeX / 2 + 1.5f; o < sizeX / 2 - 0.8f; o += 2.3f)
            {
                bool lit = Mathf.RoundToInt(o * 7f + y * 11f + x * 3f) % 4 == 0;
                k.Box(new Vector3(x + o, bottom + y, z + sizeZ / 2), new Vector3(1.4f, 1.7f, 0.06f), "white");
                k.Box(new Vector3(x + o, bottom + y, z + sizeZ / 2), new Vector3(1.2f, 1.5f, 0.10f), lit ? "mustard" : "navy");
            }
    }

    private static GameObject Screen(Transform tv)
    {
        const string path = "Assets/Models/Props/Screen.mat";
        var look = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (look == null)
        {
            look = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            look.SetColor("_BaseColor", new Color(0.35f, 0.75f, 1.15f));
            AssetDatabase.CreateAsset(look, path);
        }
        var screen = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Object.DestroyImmediate(screen.GetComponent<Collider>());
        screen.name = "Screen";
        screen.transform.SetParent(tv, false);
        screen.transform.localPosition = new Vector3(0f, 0.87f, 0.035f);
        screen.transform.localScale = new Vector3(1.10f, 0.60f, 0.02f);
        screen.GetComponent<MeshRenderer>().sharedMaterial = look;
        var shine = new GameObject("Shine").AddComponent<Light>();
        shine.transform.SetParent(screen.transform, false);
        shine.transform.position = tv.TransformPoint(new Vector3(0f, 0.9f, 0.7f));
        shine.color = new Color(0.45f, 0.75f, 1f);
        shine.intensity = 2.2f;
        shine.range = 4.5f;
        screen.SetActive(false);
        return screen;
    }

    private static Material Paper()
    {
        const string path = "Assets/Models/Props/Paper.mat";
        var paper = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (paper != null) return paper;
        paper = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        paper.SetFloat("_Smoothness", 0.05f);
        AssetDatabase.CreateAsset(paper, path);
        return paper;
    }

    private static GameObject Thief(Vector3 position)
    {
        var made = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Characters/thief.fbx"));
        made.name = "Thief";
        made.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 6f, 0f));
        var animator = made.GetComponent<Animator>();
        animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/Thief.controller");
        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        LODGroup levels = made.GetComponent<LODGroup>();
        if (levels != null) levels.ForceLOD(0);
        Transform hand = animator.GetBoneTransform(HumanBodyBones.LeftHand);
        var crisps = StoreDressing.Place("crisps", hand, hand.position, 0f);
        crisps.name = "Crisps";
        // Upright in the hand, which is posed only while the animation plays.
        AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Animations/SitEat.anim").SampleAnimation(made, 0f);
        crisps.transform.SetPositionAndRotation(hand.position + made.transform.rotation * new Vector3(0.03f, -0.10f, 0.09f), made.transform.rotation * Quaternion.Euler(12f, 10f, 0f));
        return made;
    }
}
