using System.Linq;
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
        Streets(k, street);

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
        k.Put("rug", -1.0f, 0.1f, 0f, 0.012f, false, 1.15f);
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

        // A thief lives here: plans on the wall, loot in the corner, laundry on the floor
        k.Put("clue_board", -6.84f, 2.6f, 90f, 1.7f, false, 0.8f); k.Put("treasure_chest", -4.5f, 2.3f, -90f, 0.06f, true, 0.40f); k.Put("gnome_thief", -4.25f, 3.35f, 200f, 0f, true, 0.8f);
        k.Put("rug", -5.45f, 0.75f, 90f, 0.012f, false, 0.62f); k.Put("laundry_basket", -4.35f, -0.25f, 20f, 0f, true, 0.85f); k.Put("poster_yum", -6.88f, -0.65f, 90f, 0.09f, false, 0.85f); k.Put("star_lamp", -5.4f, -0.9f, 0f, 3.04f, false, 0.6f);
        k.Put("lights_string", -0.5f, -3.70f, 0f, 0f, false, 0.82f); k.Put("banana_plant", 1.75f, -3.35f, 40f, 0f, true, 0.45f); k.Put("plant", 6.45f, 1.9f, 0f, 0f, true, 0.9f);
        k.Put("poster_pizza", 6.90f, -2.2f, -90f, 0.09f, false, 0.85f); k.Put("poster_cone", -4.1f, 3.90f, 180f, 0.09f, false, 0.85f); k.Put("globe_floor", -3.3f, -1.05f, 30f, 0f, true, 0.7f); k.Put("pizza", 0.25f, 0.75f, 25f, 0.045f, false); k.Put("lucky_cat", 2.45f, -3.62f, 20f, 0.7f, false, 0.16f);
        k.Put("book_fort", 5.95f, 2.0f, 0f, 0f, true, 0.35f); k.Put("headphones", 6.35f, -0.75f, -60f, 0.80f, false); k.Put("cooler", 0.15f, -2.9f, 15f, 0f, true, 0.8f);

        GameObject cat = k.Put("kitty_ginger", 0.35f, -0.65f, 200f);
        Use(cat, HomeThing.EKind.Cat);
        // Easy to pet, but never in the way.
        BoxCollider fur = PlaceKit.Fit(cat);
        fur.isTrigger = true;
        fur.size += Vector3.one * 0.12f;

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

    /// <summary>A real crossroads five floors down: the apartment looks out over it to the south and the east.</summary>
    private static void Streets(PlaceKit k, float y)
    {
        const float wide = 9f, main = -27f, avenue = 26f;
        k.Ground(-260f, -260f, 260f, 260f, "charcoal", y - 0.05f);
        // Paved blocks between the streets
        foreach (Rect block in new[] { Rect.MinMaxRect(-200f, main + 6.5f, avenue - 6.5f, 150f), Rect.MinMaxRect(avenue + 6.5f, main + 6.5f, 200f, 150f), Rect.MinMaxRect(-200f, -200f, avenue - 6.5f, main - 6.5f), Rect.MinMaxRect(avenue + 6.5f, -200f, 200f, main - 6.5f) })
            k.Ground(block.xMin, block.yMin, block.xMax, block.yMax, "tile_b", y + 0.03f);
        void Lines(bool alongZ, float at, float from, float to)
        {
            for (float u = from; u < to; u += 4f)
                if (alongZ) k.Ground(at - 0.08f, u, at + 0.08f, u + 2f, "cream", y); else k.Ground(u, at - 0.08f, u + 2f, at + 0.08f, "cream", y);
        }
        Lines(false, main, -150f, avenue - 9f); Lines(false, main, avenue + 9f, 150f); Lines(true, avenue, -150f, main - 9f); Lines(true, avenue, main + 9f, 130f);
        k.Street(false, -110f, avenue - 5f, main, wide, y, false, 1.8f, avenue - 10f); k.Street(false, avenue + 5f, 120f, main, wide, y, false, 1.8f, avenue + 10f);
        k.Street(true, -110f, main - 5f, avenue, wide, y, false, 1.8f, main - 10f); k.Street(true, main + 5f, 110f, avenue, wide, y, false, 1.8f, main + 10f);

        string[] walls = { "tan", "red_dark", "steel", "cream", "maroon", "wall", "leather", "grey" };
        int seed = 0;
        void Row(float x0, float x1, float z0, float z1, bool alongZ, float low)
        {
            float at = alongZ ? z0 : x0, end = alongZ ? z1 : x1;
            while (at < end - 7f)
            {
                seed++;
                float width = Mathf.Min(end - at, 13f + seed * 5 % 4 * 3f), h = low + seed * 7 % 6 * 4.5f;
                if (alongZ) Tower(k, (x0 + x1) / 2f, at + width / 2f, x1 - x0, width - 0.4f, y, h, walls[seed * 3 % walls.Length], seed);
                else Tower(k, at + width / 2f, (z0 + z1) / 2f, width - 0.4f, z1 - z0, y, h, walls[seed * 3 % walls.Length], seed);
                at += width;
            }
        }
        // Opposite the living room, then taller rows behind
        Row(-120f, avenue - 8f, -49f, -36f, false, 13f); Row(-120f, avenue - 8f, -84f, -66f, false, 26f); Row(-130f, 140f, -126f, -106f, false, 34f);
        Row(avenue + 8f, 130f, -49f, -36f, false, 17f); Row(avenue + 8f, 130f, -84f, -66f, false, 28f);
        // Across the avenue
        Row(avenue + 8f, avenue + 21f, -17f, 100f, true, 14f); Row(avenue + 38f, avenue + 56f, -17f, 110f, true, 25f); Row(avenue + 74f, avenue + 94f, -17f, 120f, true, 34f);
        // Neighbours on this side of the avenue
        Row(-6f, 15f, 24f, 40f, false, 12f); Row(-6f, 15f, 48f, 64f, false, 20f); Row(-120f, -16f, -12f, 4f, false, 12f);

        for (int i = 0; i < 12; i++)
        {
            float x = -84f + i * 9f;
            if (i % 3 == 0) k.Put("streetlamp", x, main + 5.4f, 180f, y, false);
            else k.Put(i % 2 == 0 ? "tree" : "bush", x, main + (i % 2 == 0 ? 7.6f : 7.2f), i * 50f, y, false, 0.9f);
            if (i % 3 == 1) k.Put("streetlamp", x, main - 5.4f, 0f, y, false); else if (i % 3 == 2) k.Put("tree", x, main - 7.4f, i * 70f, y, false, 0.8f);
        }
        for (int i = 0; i < 10; i++)
        {
            float z = -14f + i * 9f;
            k.Put(i % 2 == 0 ? "streetlamp" : "tree", avenue + 5.6f + (i % 2) * 0.4f, z, -90f, y, false, i % 2 == 0 ? 1f : 0.8f);
            k.Put(i % 2 == 1 ? "streetlamp" : "tree", avenue - 5.6f - (1 - i % 2) * 0.6f, z, 90f, y, false, i % 2 == 1 ? 1f : 0.8f);
        }
        for (int i = 0; i < 6; i++) { k.Put("bench", -60f + i * 14f, main + 6.8f, 180f, y, false); k.Put("bin", -57.6f + i * 14f, main + 6.8f, 0f, y, false); }
        k.Put("fountain", 8f, 10f, 0f, y, false); k.Put("cafe_table_teal", 14f, -9f, 0f, y, false); k.Put("cafe_table", 16f, -5f, 30f, y, false); k.Put("food_truck", -14f, main + 8.4f, 90f, y, false); k.Put("mailbox", 17f, -18f, 180f, y, false); k.Put("dumpster", 17f, 20f, 90f, y, false);
        foreach (Vector2 c in new[] { new Vector2(-5.6f, 5.6f), new Vector2(5.6f, 5.6f), new Vector2(5.6f, -5.6f), new Vector2(-5.6f, -5.6f) }) k.Put("signal", avenue + c.x, main + c.y, c.x > 0 ? -90f : 90f, y, false);

        var people = new[] { "shopper_bun", "shopper_curly", "shopper_grandad", "shopper_hoodie", "shopper_long", "worker" }.Select(p => AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Characters/" + p + ".fbx")).ToArray();
        var looks = new[] { "CharacterB", "CharacterC", "CharacterD", "CharacterE", "CharacterF" }.Select(m => AssetDatabase.LoadAssetAtPath<Material>("Assets/Models/Characters/" + m + ".mat")).ToArray();
        // Each street has its own stream; the ones that would meet at the crossing stop short of it.
        void Flow(float x, float z, float turn, float from, float to, int cars, int walkers)
        {
            Traffic flow = k.Cars(0f, wide, from, to);
            flow.transform.SetPositionAndRotation(new Vector3(x, 0f, z), Quaternion.Euler(0f, turn, 0f));
            flow.Height = y; flow.Far = true; flow.CarsPerLane = cars; flow.Walkers = walkers; flow.Pace = 7f;
            flow.People = people; flow.Looks = looks; flow.Walk = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/People.controller");
        }
        Flow(0f, main, 0f, -105f, 115f, 7, 16);
        Flow(avenue, main, -90f, 9f, 130f, 4, 12);
    }

    /// <summary>A town house: shops below, windows with frames above, and things on the roof.</summary>
    private static void Tower(PlaceKit k, float x, float z, float sizeX, float sizeZ, float bottom, float height, string wall, int seed)
    {
        k.Box(new Vector3(x, bottom + height / 2, z), new Vector3(sizeX, height, sizeZ), wall);
        k.Box(new Vector3(x, bottom + height + 0.25f, z), new Vector3(sizeX + 0.7f, 0.5f, sizeZ + 0.7f), seed % 2 == 0 ? "charcoal" : "cream");
        k.Box(new Vector3(x, bottom + 3.7f, z), new Vector3(sizeX + 0.3f, 0.3f, sizeZ + 0.3f), "cream");
        // Roof: stair house, tank, air conditioning
        k.Box(new Vector3(x - sizeX * 0.2f, bottom + height + 1.6f, z), new Vector3(2.8f, 2.4f, 3.2f), wall);
        if (seed % 3 == 0) { k.Box(new Vector3(x + sizeX * 0.22f, bottom + height + 2.9f, z), new Vector3(2.4f, 2.6f, 2.4f), "wood_dark"); k.Box(new Vector3(x + sizeX * 0.22f, bottom + height + 4.35f, z), new Vector3(2.7f, 0.3f, 2.7f), "charcoal"); }
        else for (int i = 0; i < 3; i++) k.Box(new Vector3(x + sizeX * 0.1f + i * 1.8f, bottom + height + 0.95f, z - 1.5f + i), new Vector3(1.2f, 0.9f, 1.2f), "steel");

        string[] awnings = { "red", "teal", "mustard", "leaf", "navy" };
        // Only the sides that can be seen from the apartment: north and west
        foreach (bool north in new[] { true, false })
        {
            float wide = north ? sizeX : sizeZ, face = north ? sizeZ / 2f : sizeX / 2f;
            Vector3 u = north ? Vector3.right : Vector3.forward, n = north ? Vector3.forward : Vector3.left, foot = new Vector3(x, bottom, z);
            Vector3 Size(float su, float sy, float sn) => north ? new Vector3(su, sy, sn) : new Vector3(sn, sy, su);
            void Pane(float o, float high, float w, float h, float off, string color)
            {
                Vector3 c = foot + u * o + Vector3.up * high + n * (face + off), t = Vector3.up * h / 2f, r;
                r = Vector3.Cross(n, t).normalized * w / 2f;
                k.Face(color, c - r - t, c - r + t, c + r + t, c + r - t);
            }
            for (float o = -wide / 2f + 2f; o < wide / 2f - 1.2f; o += 3.6f)
            {
                int pick = Mathf.Abs(Mathf.RoundToInt(o * 3f) + seed);
                Pane(o, 1.55f, 3.0f, 2.5f, 0.03f, "cream"); Pane(o, 1.5f, 2.7f, 2.2f, 0.06f, pick % 3 == 0 ? "navy_dark" : "mustard");
                k.Box(foot + u * o + Vector3.up * 3.05f + n * (face + 0.6f), Size(3.1f, 0.14f, 1.2f), awnings[pick % awnings.Length]);
            }
            for (float up = 5.6f; up < height - 1.2f; up += 3.1f)
                for (float o = -wide / 2f + 1.5f; o < wide / 2f - 0.8f; o += 2.4f)
                {
                    int pick = Mathf.Abs(Mathf.RoundToInt(o * 7f + up * 11f) + seed * 5);
                    Pane(o, up, 1.45f, 1.85f, 0.03f, wall == "cream" || wall == "wall" ? "wood_dark" : "cream");
                    Pane(o, up, 1.2f, 1.6f, 0.06f, pick % 4 == 0 ? "mustard" : pick % 7 == 0 ? "glass" : "navy");
                    Pane(o, up, 0.07f, 1.6f, 0.09f, wall == "cream" || wall == "wall" ? "wood_dark" : "cream");
                    if (pick % 5 == 0) k.Box(foot + u * o + Vector3.up * (up - 1.0f) + n * (face + 0.22f), Size(1.5f, 0.22f, 0.36f), pick % 2 == 0 ? "leaf" : "red");
                }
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
