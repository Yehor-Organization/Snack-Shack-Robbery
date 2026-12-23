using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- the beach
    public static void Beach()
    {
        PlaceKit k = Begin("Beach", 3f, -19.5f, 0f);
        Sky("Beach", 52f, 200f, C(1f, 0.95f, 0.82f), 1.55f, C(0.60f, 0.68f, 0.76f), C(0.60f, 0.58f, 0.50f), C(0.46f, 0.42f, 0.32f), C(0.10f, 0.44f, 0.82f), C(0.40f, 0.74f, 0.92f), 0f, C(0.80f, 0.92f, 0.95f), 60f, 158f);
        k.Ground(-160f, -160f, 160f, -10f, "grass"); k.Ground(-160f, -10f, 160f, 20f, "straw"); k.Ground(-160f, 17.8f, 160f, 20f, "tan", 0.012f);
        k.Ground(-160f, 20f, 160f, 165f, "teal", 0.03f);
        k.Bounds(-33f, -30f, 33f, 33f);
        k.Road(-160f, 160f, -26f);
        k.Ground(-31f, -21.5f, -7f, -11.4f, "grey", 0.012f); k.Ground(-17f, -22.6f, -12f, -21.5f, "grey", 0.013f); k.Ground(-20f, -11.4f, -16f, -9f, "tan", 0.013f);
        k.Path("tan", 3f, new Vector2(3f, -22.4f), new Vector2(3.4f, -15f), new Vector2(3f, -9.2f)); k.Path("tan", 2f, new Vector2(3.4f, -15f), new Vector2(12f, -11.6f), new Vector2(22f, -12f), new Vector2(22f, -9.2f));

        // The sea: only its colliders are laid out around the jetty and the boat
        k.Water(-36f, 20.2f, 18.8f, 36f, -0.3f); k.Water(24.4f, 20.2f, 36f, 36f, -0.3f); k.Water(21.8f, 20.2f, 24.4f, 22.7f, -0.3f); k.Water(18.8f, 30.2f, 24.4f, 36f, -0.3f);
        float Surf(float x, float far) => far + Mathf.Sin(x * 0.45f + far) * 0.35f + Mathf.Sin(x * 0.17f) * 0.4f;
        foreach (Vector2 w in new[] { new Vector2(19.8f, 0.5f), new Vector2(23.4f, 0.25f), new Vector2(29f, 0.3f) })
            for (float x = -66f; x < 66f; x += 2f)
                k.Face("white", new Vector3(x, 0.04f, Surf(x, w.x)), new Vector3(x, 0.04f, Surf(x, w.x) + w.y), new Vector3(x + 2f, 0.04f, Surf(x + 2f, w.x) + w.y), new Vector3(x + 2f, 0.04f, Surf(x + 2f, w.x)));
        for (int i = 0; i < 30; i++) { float x = -70f + i * 53f % 140f, z = 38f + i * 31f % 60f; k.Box(new Vector3(x, 0.05f, z), new Vector3(3f + i % 4, 0.04f, 0.22f), "white"); }
        for (int i = 0; i < 7; i++) k.Put("barrel_red", -30f + i * 8f, 35.5f, 0f, -0.45f, false);
        void Boat(float x, float z, float turn, string sail)
        {
            Quaternion q = Quaternion.Euler(0f, turn, 0f); Vector3 at = new Vector3(x, 0f, z);
            k.Box(at + Vector3.up * 0.5f, new Vector3(1.8f, 1f, 6f), "white", q); k.Box(at + Vector3.up * 5f, new Vector3(0.14f, 9f, 0.14f), "wood_dark", q);
            Vector3 top = at + Vector3.up * 9f, low = at + Vector3.up * 1.8f, back = low + q * Vector3.back * 3.4f;
            k.Face(sail, low, top, back); k.Face(sail, back, top, low);
        }
        Boat(-34f, 78f, 70f, "red"); Boat(48f, 96f, -60f, "cream"); Boat(-4f, 112f, 100f, "mustard");
        k.Put("dino", -12f, 45f, 150f, -1.3f, false);
        k.Hill(-70f, 128f, 24f, 11f, "leaf_dark"); k.Hill(66f, 134f, 30f, 8f, "leaf");
        k.Hill(-59f, 4f, 22f, 6f, "straw"); k.Hill(61f, 2f, 24f, 7f, "straw"); k.Hill(-74f, 16f, 26f, 11f, "leaf_dark");
        foreach (Vector4 t in new[] { new Vector4(-40f, 12f, 22f, 0f), new Vector4(-14f, 14f, 15f, 1f), new Vector4(18f, 18f, 27f, 2f), new Vector4(44f, 12f, 18f, 3f) }) k.Tower(t.x, -48f - t.w * 2f, t.y, 11f, t.z, new[] { "cream", "white", "shirt_blue", "tan" }[(int)t.w], new[] { "teal", "red", "white", "teal" }[(int)t.w], false);
        for (int i = 0; i < 6; i++) k.Hill(-100f + i * 40f, -112f, 36f, 14f + i % 3 * 5f, i % 2 == 0 ? "leaf_dark" : "grass");

        // Boardwalk of loose planks, with rails, lamps and benches
        for (int i = 0; i < 61; i++) k.Box(new Vector3(-32.6f + i * 1.088f, 0.022f, -6.3f), new Vector3(1.04f, 0.044f, 5.4f + i * 7 % 3 * 0.12f), i * 5 % 7 == 0 ? "wood_dark" : i % 3 == 0 ? "card" : "wood");
        k.NoGrass(-34f, -9.4f, 34f, -3.2f);
        k.Fence(-33f, -10.1f, -21f, -10.1f); k.Fence(-15f, -10.1f, 0f, -10.1f); k.Fence(6f, -10.1f, 19.5f, -10.1f); k.Fence(24.5f, -10.1f, 33f, -10.1f);
        foreach (float x in new[] { -28f, -9f, 7f, 17f }) k.Put("bench", x, -8.6f, 0f);
        foreach (float x in new[] { -24f, -5.4f, 10f, 26f }) k.Put("streetlamp", x, -9.2f, 0f);
        for (int i = 0; i < 5; i++) k.Put("lights_string", -18f + i * 10.5f, -9.4f, 0f, 0f, false);
        k.Put("bin", -10.6f, -8.7f); k.Put("bin", 18.6f, -8.7f); k.Put("vending", -17.2f, -3.2f, 180f);

        // The ice cream kiosk: a hatch to the boardwalk, a small shop, and a store room at the back
        k.Wall(-15f, -3f, -4f, -3f, 3.5f, "cream", "wall", true, PlaceKit.Door(1.2f, 5.2f, 2.4f), PlaceKit.Window(6.4f, 9.8f, 1f, 2.4f));
        k.Wall(-4f, -3f, -4f, 4.5f, 3.5f, "shirt_blue", "wall", true, PlaceKit.Door(1f, 2.6f, 2.4f), PlaceKit.Window(4f, 6.4f, 1.1f, 2.4f));
        k.Wall(-4f, 4.5f, -15f, 4.5f, 3.5f, "cream", "wall", true, PlaceKit.Door(7.9f, 9.5f, 2.4f));
        k.Wall(-15f, 4.5f, -15f, -3f, 3.5f, "shirt_blue", "wall", true, PlaceKit.Window(5f, 6.8f, 1.2f, 2.3f));
        k.Wall(-10f, 4.5f, -10f, 0.8f, 3.2f, "wall", "wall", false); k.Wall(-10f, 0.8f, -15f, 0.8f, 3.2f, "wall", "wall", false, PlaceKit.Door(1.2f, 2.8f, 2.3f));
        k.Room(-14.9f, -2.9f, -4.1f, 4.4f, 3.15f, 0.9f, "white", "shirt_blue", "wall", "red");
        k.Put("awning", -9.5f, -3.16f, 180f, 3.45f, false);
        k.Put("sign_beach", -11.4f, -2.8f, 180f, 4.35f, false); foreach (float x in new[] { -13.4f, -9.4f }) k.Box(new Vector3(x, 3.95f, -2.7f), new Vector3(0.12f, 1f, 0.12f), "charcoal");
        k.Put("icecream", -6.2f, 0.6f, 20f, 3.62f, false, 8.5f);
        k.Lamp(-6.8f, 3.1f, 0.6f, 4f, 8f, C(1f, 0.95f, 0.85f)); k.Lamp(-12.4f, 3.1f, -1f, 4f, 8f, C(1f, 0.95f, 0.85f));
        k.Counter(-11.8f, -3f, 180f, 3.8f, 0.9f, 1f, "red", "white", true, I("IceCream"), I("Soda"), I("IceCream"));
        k.Counter(-6.9f, 1f, 0f, 2.4f, 0.9f, 1f, "teal", "white", true, I("IceCream"), I("Soda"));
        k.Put("fridge_ice", -9.3f, 3.1f, 90f); k.Put("fridge_soda", -6.4f, 3.95f, 180f); k.Put("water_cooler", -14.6f, -1.8f, 90f);
        k.LowShelf(-14.2f, 2.8f, 90f, I("IceCream"), I("Soda"), I("Crisps")); k.Put("crate", -10.6f, 3.9f, 5f); k.Put("crate", -10.6f, 3f, -8f); k.Put("crate", -10.6f, 3.5f, 14f, 0.8f, false);
        k.Put("board_cone", -14.82f, -1.4f, 90f, 2f, false, 0.5f); k.Put("poster_cone", -4.22f, 3.9f, -90f, -0.6f, false, 0.9f); k.Put("board_cone", -8.6f, 4.68f, 0f, 2f, false, 0.8f); k.Put("surfboards", -5.4f, 4.95f, 0f);
        k.Put("ice_chest", -3.2f, 1.6f, 90f); k.Camera(-4.35f, 2.95f, 4.1f, 225f);

        // The beach bar: a ring of counters under a straw roof, open at two corners
        k.Counter(7.675f, 0f, 180f, 5.25f, 0.9f, 1.05f, "wood", "tan", true, I("Soda"), I("IceCream")); k.Counter(5.5f, 2.375f, -90f, 3.85f, 0.9f, 1.05f, "wood", "tan", true, I("Soda"), I("Crisps"));
        k.Counter(12.5f, 3.825f, 90f, 5.25f, 0.9f, 1.05f, "wood", "tan", true, I("IceCream"), I("Soda")); k.Counter(9.625f, 6f, 0f, 4.85f, 0.9f, 1.05f, "wood", "tan", true, I("Soda"), I("Crisps"));
        foreach (Vector2 p in new[] { new Vector2(5.2f, -0.3f), new Vector2(10.1f, -0.3f), new Vector2(12.8f, 1.4f), new Vector2(12.8f, 6.3f), new Vector2(7.4f, 6.3f), new Vector2(5.2f, 4.1f) }) k.Box(new Vector3(p.x, 1.45f, p.y), new Vector3(0.18f, 2.9f, 0.18f), "wood_dark", null, true);
        Vector3 tip = new Vector3(9f, 5.2f, 3f); Vector3[] eave = { new Vector3(4f, 2.7f, -1.5f), new Vector3(4f, 2.7f, 7.5f), new Vector3(14f, 2.7f, 7.5f), new Vector3(14f, 2.7f, -1.5f) };
        for (int i = 0; i < 4; i++)
        {
            Vector3 a = eave[i], b = eave[(i + 1) % 4]; k.Face(i % 2 == 0 ? "straw" : "tan", a, b, tip); k.Face("wood", b, a, tip);
            k.Box((a + b) / 2f - Vector3.up * 0.05f, new Vector3((b - a).magnitude, 0.22f, 0.12f), "straw", Quaternion.LookRotation(Vector3.Cross(b - a, Vector3.up)));
        }
        k.LowShelf(9f, 3f, 0f, I("Soda"), I("Can"), I("Crisps")); k.Lamp(9f, 3f, 3f, 5f, 8f, C(1f, 0.82f, 0.55f), false);
        k.Row("stool", 6.3f, -0.95f, 0f, 3, 1.5f, 0f); k.Row("stool", 13.4f, 2.6f, 0f, 3, 0f, 1.2f); k.Row("stool", 8.4f, 6.95f, 0f, 2, 2.4f, 0f);
        k.Put("cooler", 6.4f, 0.9f, 0f); k.Put("plant", 14.4f, 7.4f); k.Put("kitty_grey", 10.6f, 6f, 30f, 1.05f, false);

        // The surf shack, by the jetty
        k.Wall(21f, -3f, 31f, -3f, 3.2f, "teal", "wood", false, PlaceKit.Door(1f, 2.7f, 2.4f), PlaceKit.Window(4f, 9f, 1f, 2.4f)); k.Wall(31f, -3f, 31f, 5f, 3.2f, "teal", "wood", false, PlaceKit.Window(5f, 7f, 1.1f, 2.3f));
        k.Wall(31f, 5f, 21f, 5f, 3.2f, "teal", "wood", false, PlaceKit.Door(1.4f, 3.1f, 2.4f), PlaceKit.Window(5f, 7f, 1.3f, 2.4f)); k.Wall(21f, 5f, 21f, -3f, 3.2f, "teal", "wood", false, PlaceKit.Window(1.5f, 5.5f, 1f, 2.4f));
        k.Tiles(21.1f, -2.9f, 30.9f, 4.9f, 1f, "wood", "card"); k.Slab(21.1f, -2.9f, 30.9f, 4.9f, 3.05f, 0.1f, "cream"); k.Gable(21f, -3f, 31f, 5f, 3.3f, 1.8f, "mustard", "teal");
        k.Counter(28.8f, 0.2f, -90f, 3f, 0.9f, 1f, "wood", "mustard", false, I("IceCream"), I("Soda"), I("Sneakers")); k.LowShelf(24.2f, 1.6f, 90f, I("Sneakers"), I("Soda"), I("IceCream"));
        k.Coats(26.4f, 3.7f, 15f); k.Put("surfboards", 23f, 4.65f, 180f); k.Put("fridge_ice", 30.4f, 3f, -90f); k.Put("arcade", 21.55f, -0.3f, 90f); k.Put("board_cup", 30.82f, -1f, -90f, 2f, false, 0.6f); k.Put("backpack", 29f, 1.2f, -70f, 1.22f, false);
        k.Lamp(26f, 3f, 0.8f, 5f, 9f, C(1f, 0.9f, 0.72f)); k.Camera(20.7f, 2.85f, 5.3f, -25f);
        k.Put("board_cone", 26f, -3.17f, 180f, 3.9f, false, 0.8f); k.Put("surfboards", 28.4f, -3.45f, 180f); k.Put("surfboards", 24.6f, 5.5f, 0f); k.Put("canoe", 26.4f, 9.2f, 75f); k.Put("canoe", 27.2f, 11f, 82f); k.Put("canoe", 26.8f, 10.1f, 78f, 0.55f, false);

        // Changing huts in two staggered rows. Thieves are thin enough for the gaps between them.
        void Hut(float x, float z, float turn, string color, string trim, bool open)
        {
            Quaternion q = Quaternion.Euler(0f, turn, 0f); Vector3 P(float a, float b, float c) => new Vector3(x, 0f, z) + q * new Vector3(a, b, c);
            if (open)
            {
                foreach (int s in new[] { -1, 1 }) k.Box(P(s * 0.96f, 1.1f, 0f), new Vector3(0.08f, 2.2f, 2f), color, q, true);
                k.Box(P(0f, 1.1f, -0.96f), new Vector3(2f, 2.2f, 0.08f), color, q, true); k.Box(P(0f, 0.02f, 0f), new Vector3(1.9f, 0.04f, 1.9f), "wood", q);
                k.Box(P(-0.68f, 1.15f, 0.96f), new Vector3(0.45f, 1.9f, 0.05f), trim, q); k.Hide(x, z, 1.8f, 1.9f, true, turn);
            }
            else { k.Box(P(0f, 1.1f, 0f), new Vector3(2f, 2.2f, 2f), color, q, true); k.Box(P(0f, 1f, 1.02f), new Vector3(0.95f, 1.9f, 0.06f), trim, q); k.Box(P(0.34f, 1f, 1.07f), new Vector3(0.07f, 0.07f, 0.07f), "gold", q); k.Box(P(0f, 1.6f, 1.06f), new Vector3(0.3f, 0.3f, 0.03f), color, q); }
            foreach (int s in new[] { -1, 1 })
            {
                for (int i = 0; i < 4; i++) k.Box(P(s * 1.01f, 1.1f, -0.75f + i * 0.5f), new Vector3(0.03f, 2.2f, 0.22f), "white", q);
                k.Box(P(s * 0.6f, 2.5f, 0f), new Vector3(1.38f, 0.1f, 2.5f), trim, q * Quaternion.Euler(0f, 0f, -s * 27f)); k.Box(P(s * 0.9f, 1.1f, 1.01f), new Vector3(0.14f, 2.2f, 0.05f), "white", q);
                k.Face(color, P(-1f, 2.2f, s * 0.99f), P(0f, 2.72f, s * 0.99f), P(1f, 2.2f, s * 0.99f)); k.Face(color, P(1f, 2.2f, s * 0.99f), P(0f, 2.72f, s * 0.99f), P(-1f, 2.2f, s * 0.99f));
            }
        }
        string[] paint = { "red", "shirt_blue", "mustard", "teal", "orange", "cream", "leaf" };
        for (int i = 0; i < 4; i++) { Hut(-30.6f + i * 3.2f, 6.6f, 0f, paint[i], paint[(i + 3) % 7], i == 2); if (i < 3) k.Hide(-29f + i * 3.2f, 6.6f, 1.15f, 2f, false); }
        for (int i = 0; i < 4; i++) { Hut(-31.4f + i * 3.2f, 12.6f, 180f, paint[(i + 4) % 7], paint[(i + 1) % 7], i == 1); if (i % 2 == 0) k.Hide(-29.8f + i * 3.2f, 12.6f, 1.15f, 2f, false); }
        k.Put("bench", -25.4f, 9.6f, 0f); k.Put("bin", -19.4f, 9.8f); k.Put("surfboards", -26f, 4.9f, 180f);
        k.Put("portaloo", -31.8f, -1.6f, 90f); k.Put("portaloo", -31.8f, 0f, 90f); k.Put("clothes_rack", -20f, 2.4f, 30f, 0f, false); k.Hide(-20f, 2.4f, 1.5f, 1.5f, false, 30f);
        k.Put("table_farm", -26.6f, 0f, 20f); k.Put("umbrella_teal", -26.6f, 0f, 0f, 0f, false); k.Put("chair", -27.6f, 1.2f, 190f); k.Put("chair_red", -25.6f, -1.2f, 10f);

        // The beach itself: volleyball, loungers, windbreaks and lifeguards
        foreach (float z in new[] { 7.3f, 13.7f }) k.Box(new Vector3(-1f, 1.25f, z), new Vector3(0.12f, 2.5f, 0.12f), "wood_dark", null, true);
        for (int i = 0; i < 5; i++) k.Box(new Vector3(-1f, 1.5f + i * 0.23f, 10.5f), new Vector3(0.03f, i == 4 ? 0.08f : 0.03f, 6.4f), "white");
        for (int i = 0; i < 25; i++) k.Box(new Vector3(-1f, 1.96f, 7.4f + i * 0.258f), new Vector3(0.02f, 0.92f, 0.02f), "white");
        k.Collider(new Vector3(-1f, 1.2f, 10.5f), new Vector3(0.1f, 2.4f, 6.4f), Quaternion.identity, 2);
        foreach (float z in new[] { 7.7f, 13.3f }) k.Ground(-6f, z - 0.05f, 4f, z + 0.05f, "red", 0.016f);
        foreach (float x in new[] { -6f, 4f }) k.Ground(x - 0.05f, 7.7f, x + 0.05f, 13.3f, "red", 0.016f);
        foreach (float x in new[] { -13.5f, -11.7f, -8.2f, -6.4f, 4.4f, 6.2f, 10f, 11.8f }) k.Put("lounger", x, 16.2f, x * 7f % 9f);
        k.Put("beach_umbrella", -12.6f, 16.8f, 0f, 0f, false); k.Put("umbrella_teal", -7.3f, 16.8f, 20f, 0f, false); k.Put("beach_umbrella", 5.3f, 16.8f, 10f, 0f, false); k.Put("umbrella_teal", 10.9f, 16.8f, 0f, 0f, false);
        k.Stand("cooler", -9.95f, 16.4f, 0f, 0.47f, 0.62f, 0f, false, 1f, I("Soda")); k.Stand("cooler", 8.1f, 16.4f, 180f, 0.47f, 0.62f, 0f, false, 1f, I("Soda")); k.Stand("cooler", -16.2f, 8.6f, 60f, 0.47f, 0.62f, 0f, false, 1f, I("IceCream"));
        k.Put("lifeguard", -17.6f, 14.8f, 0f); k.Put("lifeguard", 15.6f, 14.6f, 0f);
        void Windbreak(float x, float z, float turn, string a, string b)
        {
            Quaternion q = Quaternion.Euler(0f, turn, 0f); Vector3 c = new Vector3(x, 0f, z);
            for (int i = 0; i < 6; i++) k.Box(c + q * new Vector3(-1.25f + i * 0.5f, 0.65f, -0.8f), new Vector3(0.5f, 1.2f, 0.05f), i % 2 == 0 ? a : b, q);
            foreach (int s in new[] { -1, 1 }) { for (int i = 0; i < 3; i++) k.Box(c + q * new Vector3(s * 1.5f, 0.65f, -0.55f + i * 0.5f), new Vector3(0.05f, 1.2f, 0.5f), i % 2 == 0 ? b : a, q); k.Box(c + q * new Vector3(s * 1.5f, 0.7f, -0.8f), new Vector3(0.08f, 1.4f, 0.08f), "wood", q); k.Collider(c + q * new Vector3(s * 1.5f, 0.65f, -0.05f), new Vector3(0.1f, 1.2f, 1.5f), q); }
            k.Collider(c + q * new Vector3(0f, 0.65f, -0.8f), new Vector3(3f, 1.2f, 0.1f), q); k.Box(c + Vector3.up * 0.015f + q * Vector3.forward * 0.1f, new Vector3(1.1f, 0.03f, 1.7f), a, q); k.Hide(x, z, 2.7f, 1.6f, false, turn);
        }
        Windbreak(-2.6f, 16.6f, 0f, "teal", "cream"); Windbreak(16.6f, 9.4f, 215f, "red", "cream"); Windbreak(-9.6f, 9.4f, 100f, "mustard", "white"); Windbreak(28.6f, 15.8f, -20f, "navy", "cream");
        foreach (Vector4 t in new[] { new Vector4(1.4f, 16f, 1f, 12f), new Vector4(-15f, 12f, 2f, 60f), new Vector4(-4.4f, 5.9f, 3f, 80f), new Vector4(25f, 17.2f, 0f, 30f) }) { string c = paint[(int)t.z]; k.Box(new Vector3(t.x, 0.015f, t.y), new Vector3(1f, 0.03f, 2f), c, Quaternion.Euler(0f, t.w, 0f)); k.Box(new Vector3(t.x, 0.02f, t.y), new Vector3(0.6f, 0.03f, 2.02f), "white", Quaternion.Euler(0f, t.w, 0f)); }
        // Somebody's proud sandcastle
        k.Box(new Vector3(1.2f, 0.18f, 18.6f), new Vector3(1.5f, 0.36f, 1.5f), "tan", null, true); k.Box(new Vector3(1.2f, 0.5f, 18.6f), new Vector3(0.7f, 0.5f, 0.7f), "tan"); k.Box(new Vector3(1.2f, 1f, 18.6f), new Vector3(0.02f, 0.5f, 0.02f), "wood"); k.Box(new Vector3(1.34f, 1.18f, 18.6f), new Vector3(0.26f, 0.16f, 0.02f), "red");
        foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) k.Box(new Vector3(1.2f + x * 0.62f, 0.35f, 18.6f + z * 0.62f), new Vector3(0.36f, 0.7f, 0.36f), "tan");

        // An ice cream stall for people too lazy to walk to the kiosk
        k.Put("tent_teal", 8.6f, 11.4f, 0f, 0f, false); foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) k.Collider(new Vector3(8.6f + x * 1.45f, 1.2f, 11.4f + z * 1.45f), new Vector3(0.12f, 2.4f, 0.12f), Quaternion.identity);
        k.Table("stall_counter", 8.6f, 12.4f, 0f, false, I("IceCream")); k.Table("stall_counter", 8.6f, 10.4f, 180f, false, I("IceCream"), I("Soda")); k.Put("bin", 11.4f, 11.8f);

        // Jetty
        for (int i = 0; i < 20; i++) k.Box(new Vector3(20.3f, 0.045f, 17.3f + i * 0.66f), new Vector3(2.7f + i % 2 * 0.1f, 0.05f, 0.6f), i % 4 == 0 ? "wood_dark" : "wood");
        for (int i = 0; i < 5; i++) foreach (int s in new[] { -1, 1 }) if (s < 0 || i != 3) { k.Box(new Vector3(20.3f + s * 1.32f, 0.45f, 17.4f + i * 3.1f), new Vector3(0.2f, 1.1f, 0.2f), "wood_dark", null, true); k.Box(new Vector3(20.3f + s * 1.32f, 1.03f, 17.4f + i * 3.1f), new Vector3(0.24f, 0.06f, 0.24f), "cream"); }
        k.Stand("cooler", 19.5f, 28.9f, 90f, 0.47f, 0.62f, 0f, false, 1f, I("Soda")); k.Put("tyres", 24.8f, 18.6f); k.Put("barrel_blue", 18.4f, 17.4f);

        // Car park and picnic green
        for (int i = 0; i < 8; i++) k.Ground(-30.8f + i * 3.2f, -16.4f, -30.68f + i * 3.2f, -11.6f, "cream", 0.02f);
        k.Put("car_cream", -29.2f, -13.9f, 180f); k.Put("van", -26f, -14.2f, 0f); k.Put("car_teal", -22.8f, -13.8f, 180f); k.Put("car_navy", -13.2f, -13.9f, 0f); k.Put("golf_cart", -10f, -13.2f, 175f); k.Put("car_taxi", -25f, -19.8f, 90f);
        k.Put("surfboards", -26f, -14.6f, 90f, 2.35f, false, 0.9f); k.Put("price_sign", -8.4f, -20f, 180f, 0f, true, 0.7f);
        k.Put("food_truck", 13.6f, -15.4f, 0f); k.Table("table_plain", 17.8f, -13.8f, -20f, true, I("Crisps"), I("Soda")); k.Put("picnic", 8.2f, -18f, 25f); k.Put("beach_umbrella", 8.2f, -18f, 0f, 0f, false); k.Put("picnic", 19.6f, -18.2f, -15f); k.Put("umbrella_teal", 19.6f, -18.2f, 0f, 0f, false);
        k.Put("giant_donut", 27.6f, -15.6f, -40f); k.Put("bench", 24.6f, -19.6f, 0f); k.Put("bicycle", 5.6f, -11.2f, 80f); k.Put("bicycle", 7.9f, -11.4f, 95f); k.Put("mailbox", 0.6f, -21.4f, 180f); k.Put("chicken", 11.4f, -12.2f, 130f, 0f, false);
        k.Bush(-0.6f, -14.6f, 80f); k.Bush(-5f, -11.6f, 0f); k.Bush(8.4f, -14f, 60f); k.Bush(23.6f, -14.8f, 90f); k.Bush(-4.6f, -18.6f, 20f); k.Bush(30.6f, -11.6f, 0f);
        foreach (Vector2 g in new[] { new Vector2(-18.4f, -1f), new Vector2(-0.8f, 1.4f), new Vector2(17.2f, 1.2f), new Vector2(17f, 5.4f), new Vector2(-23f, 0.8f), new Vector2(31f, 7.4f), new Vector2(0.6f, 4.4f) }) { k.Put("grass_tall", g.x, g.y, g.x * 40f, 0f, false, 1.35f); k.Hide(g.x, g.y, 2.4f, 1.8f, false); }

        foreach (Vector3 t in new[] { new Vector3(-0.6f, -1.6f, 1f), new Vector3(15.6f, -2f, 1.15f), new Vector3(18.6f, 3.4f, 1.3f), new Vector3(-21.4f, -1.8f, 1.2f), new Vector3(-29.6f, 3f, 1.1f), new Vector3(29.8f, 13f, 1.2f), new Vector3(-18f, 5.6f, 0.95f), new Vector3(-3f, -20.4f, 1.1f), new Vector3(10.8f, -20.2f, 1.2f), new Vector3(30.4f, -19.6f, 1.25f), new Vector3(-32f, -9f, 1.3f), new Vector3(21.6f, -16.4f, 1f) }) k.Tree("palm", t.x, t.y, t.z);
        for (int i = 0; i < 26; i++) k.Tree(i % 3 == 0 ? "tree" : "palm", -66f + i * 5.3f, -35f - i * 5 % 4 * 2f, 1.1f + i % 4 * 0.16f);
        for (int i = 0; i < 8; i++) k.Tree("palm", (i % 2 == 0 ? -1f : 1f) * (39f + i * 1.9f), -9f + i * 2.6f, 1.1f + i % 3 * 0.2f);
        k.Wild(61, 34, -33f, -22f, 33f, -10.6f, "flowers", "flowers", "grass_tall"); k.Wild(62, 22, -60f, -9f, 60f, 15f, "grass_tall");
        k.Lawn(-60f, -46f, 60f, -10.2f); k.Sky(new Rect(-38f, -34f, 76f, 74f), false, false, Weather.EKind.Sunny, Weather.EKind.Breezy, Weather.EKind.Cloudy, Weather.EKind.Storm, Weather.EKind.Rain);
        Getaway boat = k.Vehicle("speedboat", 22.95f, 25.4f, 0f, new Vector3(0f, 2.6f, -5.4f), "Start the speedboat", "Take the lifeguards' speedboat at the end of the jetty.", 0f, 0f, 0f, true);
        End(k, "Beach", boat, k.Point("Checkout", -11.8f, -5f, 0f), k.Point("Exit", 3f, -23.4f, 0f), null, k.Area(0f, -6.3f, 58f, 3.6f), k.Area(1.6f, 14.8f, 34f, 5f), k.Area(-25.4f, 10.6f, 12f, 2.4f), k.Area(-6.9f, -1.3f, 5f, 2.4f), k.Area(26.6f, 0.2f, 2.8f, 4f), k.Area(9f, 8.4f, 12f, 2.4f), k.Area(5f, -14f, 6f, 8f));
    }
}
