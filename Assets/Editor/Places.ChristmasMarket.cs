using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- Jingle Square on the last evening before Christmas
    /// <summary>A half-timbered town house to look at, its gable towards the square (+Z at turn 0), with snow on the roof and light in the windows.</summary>
    private static void ChristmasHouse(PlaceKit k, float x, float z, float turn, float wide, float deep, int floors, string wall, string beam, int seed)
    {
        Quaternion q = Quaternion.Euler(0f, turn, 0f); Vector3 at = new Vector3(x, 0f, z); float high = floors * 3f + 0.3f, rise = wide * 0.62f, slope = Mathf.Atan2(rise, wide / 2f) * Mathf.Rad2Deg, run = Mathf.Sqrt(rise * rise + wide * wide / 4f) + 0.6f, front = deep / 2f;
        void Bit(float u, float y, float v, float w, float h, float d, string color, float tilt = 0f) => k.Box(at + q * new Vector3(u, 0f, v) + Vector3.up * y, new Vector3(w, h, d), color, q * Quaternion.Euler(0f, 0f, tilt));
        k.Box(at + Vector3.up * high / 2f, new Vector3(wide, high, deep), wall, q, true); Bit(0f, 0.35f, 0f, wide + 0.2f, 0.7f, deep + 0.2f, "grey");
        Vector3 L = at + q * new Vector3(-wide / 2f, 0f, front) + Vector3.up * high, R = at + q * new Vector3(wide / 2f, 0f, front) + Vector3.up * high, T = at + q * new Vector3(0f, 0f, front) + Vector3.up * (high + rise);
        k.Face(wall, R, T, L); Vector3 back = q * Vector3.back * deep; k.Face(wall, L + back, T + back, R + back);
        foreach (int s in new[] { -1, 1 })
        {
            Quaternion roof = q * Quaternion.Euler(0f, 0f, -s * slope); Vector3 mid = at + Vector3.up * (high + rise + 0.05f) + roof * new Vector3(s * run / 2f, 0f, 0f);
            k.Box(mid, new Vector3(run, 0.18f, deep + 0.9f), "maroon", roof); k.Box(mid + roof * new Vector3(-s * 0.06f, 0.21f, 0f), new Vector3(run - 0.2f, 0.24f, deep + 1.1f), "white", roof);
        }
        Bit(-wide * 0.24f, high + rise * 0.9f, -deep * 0.2f, 0.9f, rise * 0.9f, 0.9f, "red_dark"); Bit(-wide * 0.24f, high + rise * 1.36f, -deep * 0.2f, 1.1f, 0.22f, 1.1f, "white");
        // Beams, windows with candles in them, and a door with a wreath
        float f0 = front + 0.05f; int n = Mathf.Max(2, Mathf.RoundToInt(wide / 2.3f)); float step = wide / n;
        for (int f = 0; f <= floors; f++) Bit(0f, f * 3f + 0.42f, f0, wide + 0.04f, 0.24f, 0.12f, beam);
        for (int i = 0; i <= n; i++) if (floors > 1) Bit(-wide / 2f + i * step, high / 2f + 1.7f, f0, 0.2f, high - 3.4f, 0.10f, beam);
        for (int f = 0; f < floors; f++) for (int i = 0; i < n; i++)
        {
            float u = -wide / 2f + (i + 0.5f) * step, y = f * 3f + 1.95f;
            if (f == 0 && i == n / 2) { Bit(u, 1.45f, f0, 1.5f, 2.1f, 0.12f, beam); Bit(u, 1.4f, f0 + 0.05f, 1.2f, 1.95f, 0.10f, (seed & 1) == 0 ? "teal" : "red_dark"); Bit(u, 1.85f, f0 + 0.12f, 0.62f, 0.16f, 0.08f, "leaf"); Bit(u, 1.55f, f0 + 0.12f, 0.62f, 0.16f, 0.08f, "leaf"); Bit(u - 0.23f, 1.7f, f0 + 0.12f, 0.16f, 0.46f, 0.08f, "leaf"); Bit(u + 0.23f, 1.7f, f0 + 0.12f, 0.16f, 0.46f, 0.08f, "leaf"); continue; }
            bool lit = (i * 3 + f * 5 + seed) % 5 != 0; Bit(u, y, f0, 1.24f, 1.5f, 0.10f, "cream"); Bit(u, y, f0 + 0.04f, 1.0f, 1.26f, 0.08f, lit ? "mustard" : "navy"); Bit(u, y, f0 + 0.08f, 0.07f, 1.26f, 0.06f, "cream"); Bit(u, y - 0.84f, f0 + 0.14f, 1.4f, 0.12f, 0.30f, "white");
            if (f > 0 && (i + f + seed) % 2 == 0) foreach (int s in new[] { -1, 1 }) Bit(u + s * step * 0.40f, y - 0.1f, f0, 0.14f, 1.9f, 0.09f, beam, s * 24f);
        }
        Bit(0f, high + rise * 0.34f, f0 - 0.02f, 1.1f, 1.3f, 0.10f, "cream"); Bit(0f, high + rise * 0.34f, f0 + 0.02f, 0.86f, 1.06f, 0.08f, "mustard"); Bit(0f, high + rise * 0.34f, f0 + 0.06f, 0.07f, 1.06f, 0.06f, "cream");
    }

    /// <summary>A snow castle to duck behind. Its walls stand towards +Z at turn 0.</summary>
    private static void ChristmasFort(PlaceKit k, float x, float z, float turn)
    {
        Quaternion q = Quaternion.Euler(0f, turn, 0f); k.Put("xmas_snowfort", x, z, turn, 0f, false); Vector3 at = new Vector3(x, 0.5f, z);
        k.Collider(at + q * new Vector3(0f, 0f, 0.85f), new Vector3(1.9f, 1f, 0.45f), q); foreach (int s in new[] { -1, 1 }) k.Collider(at + q * new Vector3(s * 1.32f, 0f, 0.05f), new Vector3(0.45f, 1f, 1.5f), q); k.Hide(x, z, 1.9f, 1.3f, false, turn);
    }

    public static void ChristmasMarket()
    {
        PlaceKit k = Begin("ChristmasMarket", -9.6f, -30.6f, 24f);
        Sky("ChristmasMarket", 36f, -38f, C(0.64f, 0.74f, 1f), 0.52f, C(0.32f, 0.38f, 0.60f), C(0.36f, 0.36f, 0.52f), C(0.34f, 0.34f, 0.46f), C(0.04f, 0.07f, 0.24f), C(0.24f, 0.28f, 0.54f), 0.75f, C(0.32f, 0.36f, 0.57f), 42f, 150f);
        Color warm = C(1f, 0.76f, 0.44f), amber = C(1f, 0.64f, 0.34f), rose = C(1f, 0.58f, 0.52f), ice = C(0.62f, 0.82f, 1f), white = C(1f, 0.90f, 0.74f); Vector2 P(float x, float z) => new Vector2(x, z);
        const float cz = 3f, h = 3.6f; Vector3 Ring(float a, float r) => new Vector3(Mathf.Cos(a * Mathf.Deg2Rad) * r, 0f, cz + Mathf.Sin(a * Mathf.Deg2Rad) * r);
        k.Ground(-125f, -125f, 125f, 125f, "white"); k.Bounds(-35f, -33f, 35f, 36f);

        // Trodden snow between the huts, and a round floor of cobbles that somebody has swept
        k.Path("shirt_blue", 5.4f, P(0f, -44f), P(0f, -6f)); k.Path("shirt_blue", 3f, P(0f, 10f), P(2f, 23f)); k.Path("shirt_blue", 2.6f, P(-1f, -10f), P(-11f, -8.4f), P(-14.8f, 1f), P(-11.4f, 12.8f), P(-1f, 17.4f), P(10f, 14.6f), P(13f, 6.6f)); k.Path("shirt_blue", 2.2f, P(-14.6f, 3f), P(-18.6f, 8.6f), P(-20.6f, 9f)); k.Path("shirt_blue", 2.2f, P(-11f, -8.6f), P(-15.6f, -15f), P(-23f, -16.8f), P(-28.4f, -11f), P(-26.6f, -3f), P(-19.4f, 4f)); k.Path("shirt_blue", 2.2f, P(1f, -13f), P(12f, -13.6f), P(21f, -13.8f)); k.Path("shirt_blue", 2.4f, P(11.6f, 14f), P(20f, 12.4f), P(31f, 12.4f)); k.Path("shirt_blue", 1.8f, P(12f, 29f), P(12.6f, 34f), P(-6f, 34.3f), P(-20f, 33.4f), P(-23f, 24f), P(-20f, 19.4f), P(-10.6f, 21.4f));
        for (int r = 0; r < 5; r++) for (int i = 0; i < 24; i++) { float a = (i + r * 0.5f) * 15f, b = a + 15f, near = 1.4f + r * 1.55f, far = near + 1.55f; Vector3 up = Vector3.up * 0.022f; k.Face(r == 4 ? i % 2 == 0 ? "maroon" : "tan" : (i + r) % 3 == 0 ? "tile_b" : (i + r) % 3 == 1 ? "tile_a" : "steel", Ring(a, near) + up, Ring(b, near) + up, Ring(b, far) + up, Ring(a, far) + up); }
        k.NoGrass(-9f, -6f, 9f, 12f);

        for (int i = 0; i < 22; i++) k.Disc(Mathf.Sin(i * 12.9f) * 31f, Mathf.Cos(i * 7.3f) * 30f + 1f, 1.5f + i % 3 * 0.5f, 1f + i % 4 * 0.3f, i % 2 == 0 ? "shirt_blue" : "steel", 0.006f + i % 2 * 0.004f, 0.3f);
        // The tree, and what lies under it
        k.Put("xmas_tree", 0f, cz, 0f, 0f, false); k.Collider(new Vector3(0f, 2f, cz), new Vector3(3.6f, 4f, 3.6f), Quaternion.identity); k.Collider(new Vector3(0f, 2f, cz), new Vector3(3.6f, 4f, 3.6f), Quaternion.Euler(0f, 45f, 0f));
        k.Put("xmas_presents", 2.9f, cz - 1.7f, 120f); k.Put("xmas_presents", -2.8f, cz + 2.0f, -60f); k.Put("toy_train", -2.2f, cz - 2.9f, 40f, 0f, true, 0.7f); for (int i = 0; i < 4; i++) { Vector3 p = Ring(45f + i * 90f, 5.4f); k.Lamp(p.x, 4.4f, p.z, 9f, 12f, i % 2 == 0 ? warm : amber, false); }

        // Two crooked rings of huts looking at the tree. Between them is where the nice children walk; behind them is where you are
        Item[] ginger = { I("Gingerbread"), I("Cookies") }, punch = { I("Pretzel"), I("Gingerbread"), I("Pie") }, toys = { I("ToyRobot"), I("Teddy") }, sweet = { I("Candy"), I("Lollipop"), I("ChocolateBar") };
        void Hut(string color, float x, float z, float turn, Item[] sells) => k.Stand("xmas_stall_" + color, x, z, turn, 0.98f, 2.6f, 0.74f, false, 1.15f, sells);
        void Round(string color, float a, float r, float crooked, Item[] sells) { Vector3 p = Ring(a, r); Hut(color, p.x, p.z, 270f - a + crooked, sells); }
        Round("red", 302f, 11.2f, 6f, ginger); Round("green", 338f, 10.8f, -5f, punch); Round("blue", 14f, 10.9f, 7f, toys); Round("gold", 51f, 11.4f, -6f, sweet); Round("red", 127f, 11f, 5f, ginger); Round("gold", 163f, 10.6f, -7f, sweet); Round("blue", 199f, 11.2f, 4f, toys); Round("green", 238f, 10.9f, -4f, punch);
        Round("green", 67f, 17.8f, 8f, punch); Round("red", 107f, 17.6f, -9f, ginger); Round("blue", 141f, 18.4f, 6f, toys); Round("gold", 41f, 19.0f, -4f, sweet); Hut("gold", -5.6f, -18.6f, 97f, sweet); Hut("red", 5.9f, -20.4f, -84f, ginger); Hut("blue", 6.1f, -15.4f, -96f, toys);
        foreach (Vector3 s in new[] { new Vector3(320f, 13.0f, 1f), new Vector3(181f, 13.6f, 0f), new Vector3(187f, 13.4f, 1f) }) { Vector3 p = Ring(s.x, s.y); k.Put(s.z > 0f ? "crate" : "barrel_red", p.x, p.z, s.x); } foreach (Vector2 s in new[] { P(145f, 13.4f), P(219f, 13.2f), P(33f, 13.4f) }) { Vector3 p = Ring(s.x, s.y); ChristmasFort(k, p.x, p.z, 270f - s.x); }
        foreach (float a in new[] { 90f, 182f, 320f }) { Vector3 p = Ring(a + 9f, 8.6f); k.Put("xmas_cane", p.x, p.z, 270f - a); } foreach (float a in new[] { 145f, 218f, 33f }) { Vector3 p = Ring(a, 8.6f); k.Put("bench", p.x, p.z, 270f - a); } { Vector3 p = Ring(356f, 9f); k.Put("castle_brazier", p.x, p.z); p = Ring(182f, 8.9f); k.Put("castle_brazier", p.x, p.z); }
        foreach (Vector3 l in new[] { new Vector3(320f, 9.2f, 0f), new Vector3(33f, 9.4f, 1f), new Vector3(146f, 9.6f, 0f), new Vector3(90f, 15.4f, 0f), new Vector3(140f, 15.6f, 1f), new Vector3(45f, 15.6f, 0f) }) { Vector3 p = Ring(l.x, l.y); k.Lamp(p.x, 3.1f, p.z, 6f, 9f, l.z > 0f ? rose : warm, false); }

        // The way in: the arch, two wooden soldiers and the candle pyramid
        foreach (int s in new[] { -1, 1 }) { for (int i = 0; i < 6; i++) k.Box(new Vector3(s * 3.9f, 0.45f + i * 0.9f, -26f), new Vector3(0.52f, 0.9f, 0.52f), i % 2 == 0 ? "red" : "white", null, true); k.Box(new Vector3(s * 3.9f, 5.5f, -26f), new Vector3(0.9f, 0.24f, 0.9f), "white"); k.Put("xmas_nutcracker", s * 5.3f, -26.4f, 180f - s * 8f); k.Fence(s * 6.6f, -26f, s * 18.6f, -26f, "fence"); k.Put("lights_string", s * 3.3f, -22.6f, 90f, 0f, false); }
        k.Box(new Vector3(0f, 5.34f, -26f), new Vector3(7.5f, 0.3f, 0.4f), "leaf_dark"); k.Put("sign_jingle", 0f, -26.2f, 180f, 4.5f, false); k.Put("xmas_pyramid", 0f, -10.4f, 15f); k.Spin("xmas_rotor", 0f, 4.02f, -10.4f, 34f, Vector3.up); k.Lamp(0f, 3.6f, -13f, 7f, 10f, amber, false); k.Streetlamp(-4.6f, -29.4f, 60f, warm, 14f);

        // The carousel corner
        k.Spin("carousel", -22f, 0f, -9.6f, 16f, Vector3.up); foreach (float a in new[] { 0f, 45f }) k.Collider(new Vector3(-22f, 1.5f, -9.6f), new Vector3(6.3f, 3f, 6.3f), Quaternion.Euler(0f, a, 0f)); k.Lamp(-22f, 3.0f, -14.2f, 8f, 10f, rose, false); k.Table("stall_counter", -17f, -20f, 20f, false, I("CottonCandy"), I("Popcorn"), I("Gingerbread")); k.Put("tent_red", -17.2f, -20.6f, 20f, 0f, false); k.Hide(-17.4f, -21.3f, 2.2f, 1.1f, false, 20f); k.Put("popcorn_machine", -14.6f, -21.8f, 10f); k.Put("balloons", -19.6f, -18.8f); k.Put("bin", -13.4f, -16.6f); k.Put("bench", -29.8f, -14.8f, 90f);
        ChristmasFort(k, -29.6f, -21.6f, 40f); ChristmasFort(k, -27.4f, -27.6f, 20f); k.Put("ski_snowman", -24.6f, -23.6f, 60f); k.Put("ski_snowman", -31.6f, -25.2f, 100f, 0f, true, 0.7f); k.Put("ski_sled", -23.4f, -27f, 75f);

        // Crumble Cottage: walls you could eat. Somebody has started
        k.Wall(-32f, 6f, -21.5f, 6f, h, "card_dark", "card", false, PlaceKit.Window(1.4f, 3.6f, 0.9f, 2.6f), PlaceKit.Window(6.6f, 8.8f, 0.9f, 2.6f)); k.Wall(-21.5f, 6f, -21.5f, 17.4f, h, "card_dark", "card", false, PlaceKit.Door(2.2f, 3.9f, 2.5f), PlaceKit.Window(7.6f, 9.6f, 0.9f, 2.6f)); k.Wall(-21.5f, 17.4f, -32f, 17.4f, h, "card_dark", "card", false, PlaceKit.Door(1.4f, 3f, 2.5f)); k.Wall(-32f, 17.4f, -32f, 6f, h, "card_dark", "card", false, PlaceKit.Window(1.6f, 3.6f, 0.9f, 2.6f), PlaceKit.Door(8.4f, 9.9f, 2.4f)); k.Wall(-32f, 11.8f, -21.5f, 11.8f, h, "card", "card", false, PlaceKit.Door(1.2f, 2.8f, 2.5f), PlaceKit.Door(7.2f, 8.8f, 2.5f));
        k.Room(-31.9f, 6.1f, -21.6f, 17.3f, h - 0.1f, 0.8f, "white", "lip1", "cream", "card_dark"); k.Gable(-32f, 6f, -21.5f, 17.4f, h + 0.42f, 4.6f, "brown", "card_dark");
        foreach (float z in new[] { 6.9f, 9.95f, 13f, 16.05f }) { k.Put("xmas_icing", -20.85f, z, 90f, h + 0.02f, false); k.Put("xmas_icing", -32.65f, z, -90f, h + 0.02f, false); }
        foreach (float x in new[] { -32f, -21.5f }) foreach (float z in new[] { 6f, 17.4f }) { k.Box(new Vector3(x, 1.95f, z), new Vector3(0.62f, 3.9f, 0.62f), "white"); k.Box(new Vector3(x, 4.1f, z), new Vector3(0.7f, 0.5f, 0.7f), x > -30f ? "red" : "leaf", Quaternion.Euler(0f, 45f, 0f)); }
        for (int i = 0; i < 7; i++) { float x = -31f + i * 1.42f; k.Box(new Vector3(x, 0.5f, 5.78f), new Vector3(0.34f, 0.34f, 0.12f), new[] { "red", "mustard", "leaf", "iris_blue" }[i % 4], Quaternion.Euler(0f, 0f, 45f)); }
        k.Put("sign_ginger", -21.2f, 9.05f, 90f, 3.05f, false, 0.72f); k.Put("xmas_cane", -20.6f, 7.4f, 90f); k.Put("xmas_cane", -20.6f, 10.8f, 90f); k.Put("xmas_ginger_man", -19.4f, 13.6f, 100f); k.Put("xmas_ginger_man", -26.8f, 4.6f, 170f, 0f, true, 0.8f);
        k.Put("sofa", -27f, 11.1f, 180f, 0f, true, 0.9f); k.Stand("banquet", -26.8f, 9f, 0f, 0.79f, 3.2f, 0.36f, true, 1.1f, I("Gingerbread"), I("Cake"), I("Gingerbread")); k.Put("chair_red", -29.2f, 9.2f, 90f); k.Put("plant", -22.4f, 6.8f, 0f, 0f, true, 0.8f); k.Put("rug", -26.8f, 8.9f, 0f, 0.012f, false, 1.2f); k.Lamp(-26.8f, 3.2f, 8.8f, 8f, 10f, warm);
        k.Put("pizza_oven", -26.6f, 16.1f, 180f, 0f, true, 0.95f); k.Counter(-29.6f, 16.7f, 180f, 3f, 0.8f, 0.95f, "white", "lip1", false, I("Gingerbread"), I("Cupcake")); k.Put("bed", -30.8f, 14.1f, 90f, 0f, true, 0.9f); k.Coats(-27.2f, 12.95f, 0f); k.Put("cooler", -22.2f, 13.2f, 90f); k.Lamp(-27f, 3.2f, 14.2f, 7f, 9f, amber); k.Camera(-21.9f, 3f, 17f, 215f);

        // Santa's workshop with its striped roofs, and the round study where the list is kept
        k.Wall(-11.3f, 23.5f, 10f, 23.5f, h, "red_dark", "cream", true, PlaceKit.Window(1.4f, 4f), PlaceKit.Window(5.4f, 8f), PlaceKit.Door(12.2f, 14.4f, 2.7f), PlaceKit.Window(16.4f, 19.6f)); k.Wall(10f, 23.5f, 10f, 32.5f, h, "red_dark", "cream", true, PlaceKit.Door(4.6f, 6.3f)); k.Wall(10f, 32.5f, -11.3f, 32.5f, h, "red_dark", "cream", true, PlaceKit.Window(1.2f, 3.2f, 1.6f, 2.7f), PlaceKit.Door(17f, 18.7f)); k.Wall(-11.3f, 32.5f, -11.3f, 23.5f, h, "leaf_dark", "cream", false, PlaceKit.Door(3.7f, 5.4f)); k.Wall(-2f, 32.5f, -2f, 23.5f, h, "cream", "cream", true, PlaceKit.Door(1.2f, 2.9f), PlaceKit.Door(5.8f, 7.6f));
        k.Room(-11.2f, 23.6f, 9.9f, 32.4f, h - 0.1f, 1.1f, "wood", "card", "cream", "white"); k.Gable(-11.3f, 23.5f, -2.35f, 32.5f, h + 0.42f, 3.4f, "white", "red_dark"); k.Gable(-0.65f, 23.5f, 10f, 32.5f, h + 0.42f, 4.2f, "white", "red_dark"); foreach (float x in new[] { -8.6f, -5.1f, 1.7f, 4.7f, 7.7f }) k.Put("xmas_icing", x, 23.3f, 180f, h + 0.5f, false);
        k.Put("sign_elves", 2f, 23.16f, 180f, h + 0.86f, false, 1f); k.Put("xmas_nutcracker", -0.4f, 22.6f, 180f, 0f, true, 0.9f); k.Put("xmas_nutcracker", 4.4f, 22.6f, 180f, 0f, true, 0.9f);
        k.Put("xmas_machine", 6.4f, 31.2f, 180f); k.Stand("conveyor", 5.6f, 27.6f, 0f, 0.90f, 3.6f, 0.15f, true, 1.15f, I("ToyRobot"), I("ToyRobot"), I("Teddy")); k.Table("table_plain", 0.6f, 30.6f, 180f, false, I("ToyRobot"), I("Radio")); k.Rack(8.9f, 25.6f, -90f, I("ToyRobot"), I("Teddy"), I("Candy")); k.Fort(0.4f, 27.3f, -90f); k.Put("toy_windup", 3.4f, 31.2f, 200f, 0f, true, 0.6f); k.Lamp(2f, 3.2f, 27.8f, 8f, 10f, white); k.Lamp(7f, 3.2f, 28.6f, 8f, 9f, white); k.Camera(9.6f, 3f, 32f, 225f);
        k.Counter(-6.8f, 27.8f, 0f, 3.4f, 1.1f, 0.92f, "leaf_dark", "wood", true, I("Gingerbread"), I("ToyRobot"), I("Candy")); k.Put("xmas_presents", -9.8f, 24.9f, 10f); k.Put("xmas_presents", -3.4f, 28.4f, 80f, 0f, true, 0.8f); k.Put("moving_boxes", -4f, 24.6f, 0f, 0f, true, 0.8f); k.Coats(-9.6f, 31.2f, 90f); k.Put("bookshelf", -4.4f, 32.1f, 180f); k.Lamp(-6.8f, 3.2f, 27.2f, 8f, 10f, warm);
        const float sx = -15.18f, sz = 28f, sr = 4.2f; Vector2[] eight = new Vector2[8]; for (int i = 0; i < 8; i++) { float a = (i - 0.5f) * Mathf.PI / 4f; eight[i] = P(sx + Mathf.Sin(a) * sr, sz - Mathf.Cos(a) * sr); }
        for (int i = 0; i < 8; i++) if (i != 2) { Vector2 a = eight[i], b = eight[(i + 1) % 8]; k.Wall(a.x, a.y, b.x, b.y, h, "leaf_dark", "maroon", false, i == 0 ? new[] { PlaceKit.Door(0.8f, 2.4f) } : i == 5 || i == 7 ? new[] { PlaceKit.Window(0.6f, 2.6f, 0.8f, 2.8f) } : new PlaceKit.Gap[0]); }
        TrainStationPoly(k, 0.02f, "red_dark", null, eight); TrainStationPoly(k, h - 0.1f, "charcoal", "cream", eight); k.Collider(new Vector3(sx, h + 0.06f, sz), new Vector3(6f, 0.2f, 6f), Quaternion.identity); k.Disc(sx, sz, 2.5f, 2.5f, "gold", 0.028f, 0f); k.Disc(sx, sz, 2.3f, 2.3f, "leaf_dark", 0.036f, 0f);
        for (int i = 0; i < 16; i++) { float a = (i - 0.5f) * Mathf.PI / 8f, b = a + Mathf.PI / 8f; Vector3 A = new Vector3(sx + Mathf.Sin(a) * 5f, h + 0.22f, sz - Mathf.Cos(a) * 5f), B = new Vector3(sx + Mathf.Sin(b) * 5f, h + 0.22f, sz - Mathf.Cos(b) * 5f), T = new Vector3(sx, h + 6.4f, sz); k.Face(i % 2 == 0 ? "red" : "white", B, A, T); k.Face("tan", T + Vector3.down * 0.1f, A + Vector3.down * 0.02f, B + Vector3.down * 0.02f); } k.Box(new Vector3(sx, h + 6.5f, sz), new Vector3(0.7f, 0.7f, 0.7f), "gold", Quaternion.Euler(45f, 45f, 0f));
        k.Counter(-16f, 28.6f, 90f, 2.6f, 1f, 0.82f, "wood_dark", "leather", false); BagPickup bag = k.Bag(-16f, 0.83f, 28f); k.Put("laptop", -16f, 29.2f, 90f, 0.83f, false); k.Put("chair_red", -14.2f, 29.4f, -100f); k.Hide(-17.5f, 28.2f, 1.2f, 2.4f, false); k.Put("bookshelf", -15.2f, 31.5f, 180f); k.Put("globe_floor", -13.7f, 30.6f, 0f, 0f, true, 0.7f); k.Put("lamp_floor", -13f, 25.6f); k.Stand("pedestal", -17.6f, 25.8f, 45f, 0.96f, 0.62f, 0f, false, 1f, I("Gingerbread"), I("Cookies")); k.Lamp(sx, 3.3f, sz, 7f, 8f, amber, false);

        // The ice rink, with red and white boards and a way on at both ends
        k.Disc(22f, -3f, 8.6f, 7.4f, "steel", 0.018f, 0f); k.Disc(22f, -3f, 8.2f, 7f, "glass", 0.026f, 0f); k.Disc(22f, -3f, 2.2f, 2f, "white", 0.034f, 0f); k.Disc(22f, -3f, 2.0f, 1.8f, "glass", 0.042f, 0f); for (int i = 0; i < 9; i++) k.Box(new Vector3(17.6f + i * 1.1f, 0.03f, -3f + Mathf.Sin(i * 2.1f) * 4.2f), new Vector3(2.4f, 0.01f, 0.05f), "white", Quaternion.Euler(0f, i * 47f, 0f));
        for (int i = 0; i < 36; i++)
        {
            float a = i * 10f + 5f; if (Mathf.Abs(Mathf.DeltaAngle(a, 262f)) < 12f || Mathf.Abs(Mathf.DeltaAngle(a, 150f)) < 11f) continue;
            float c = Mathf.Cos(a * Mathf.Deg2Rad), s = Mathf.Sin(a * Mathf.Deg2Rad); Quaternion q = Quaternion.LookRotation(new Vector3(c * 7.3f, 0f, s * 8.5f)); Vector3 p = new Vector3(22f + c * 8.5f, 0f, -3f + s * 7.3f); k.Box(p + Vector3.up * 0.5f, new Vector3(1.52f, 0.9f, 0.10f), i % 2 == 0 ? "white" : "red", q, true); k.Box(p + Vector3.up * 0.99f, new Vector3(1.54f, 0.08f, 0.18f), "wood_dark", q);
        }
        k.Put("ski_snowman", 25.4f, -5.2f, 250f); k.Put("pier_gull", 19.4f, 0.2f, 120f, 0f, false); k.Put("ski_sled", 24.6f, 1.2f, 40f); k.Lamp(18.6f, 4.6f, -5f, 9f, 12f, ice, false); k.Lamp(26f, 4.6f, -1f, 9f, 12f, ice, false); foreach (Vector2 p in new[] { P(13.6f, -9.4f), P(30.6f, -9.2f), P(31f, 3.6f) }) k.Put("pine_snow", p.x, p.y, p.x * 9f, 0f, false, 0.7f); k.Collider(new Vector3(13.6f, 1f, -9.4f), new Vector3(0.6f, 2f, 0.6f), Quaternion.identity); k.Collider(new Vector3(30.6f, 1f, -9.2f), new Vector3(0.6f, 2f, 0.6f), Quaternion.identity);

        // Where frozen skaters are defrosted: skates on the left, hot punch on the right
        k.Wall(13f, -26f, 29f, -26f, h, "teal", "wood", false, PlaceKit.Window(1.6f, 4.2f), PlaceKit.Window(6.4f, 9f), PlaceKit.Door(13f, 14.7f)); k.Wall(29f, -26f, 29f, -17f, h, "teal", "wood", false, PlaceKit.Window(3f, 6f)); k.Wall(29f, -17f, 13f, -17f, h, "teal", "wood", false, PlaceKit.Window(1.4f, 4.4f), PlaceKit.Door(6.8f, 8.8f), PlaceKit.Window(10.8f, 13.8f)); k.Wall(13f, -17f, 13f, -26f, h, "teal", "wood", false, PlaceKit.Door(3.4f, 5.1f)); k.Wall(19.4f, -26f, 19.4f, -17f, h, "wood", "wood", false, PlaceKit.Door(1f, 2.6f), PlaceKit.Door(6.2f, 7.8f));
        k.Room(13.1f, -25.9f, 28.9f, -17.1f, h - 0.1f, 0.9f, "wood_dark", "wood", "card", "charcoal"); k.Gable(13f, -26f, 29f, -17f, h + 0.42f, 3.6f, "white", "teal"); foreach (float x in new[] { 15f, 19f, 23f, 27f }) k.Put("xmas_icing", x, -16.8f, 0f, h + 0.44f, false);
        k.Put("bowl_shoes", 16.6f, -25.6f, 0f); k.Counter(16.8f, -23.2f, 0f, 3f, 0.8f, 1f, "red_dark", "wood", false, I("Sneakers"), I("Cookies")); k.Hide(16.8f, -24.3f, 2.4f, 0.9f, false); k.Put("bench", 14f, -18.6f, 90f, 0f, true, 0.9f); k.Coats(16.4f, -18.3f, 0f); k.Lamp(16.2f, 3.2f, -21f, 7f, 9f, warm);
        k.Counter(26.6f, -21.6f, -90f, 4.4f, 0.8f, 1.05f, "maroon", "gold", false, I("Gingerbread"), I("Pretzel"), I("Pie")); k.Hide(27.7f, -21.4f, 1f, 2.4f, false); k.Put("cafe_table", 24f, -18.6f, 0f); k.Put("cafe_table_teal", 22f, -24.6f, 0f); k.Put("lamp_floor", 28.3f, -17.8f); k.Put("campfire", 23.4f, -21.8f, 0f, 0f, true, 0.8f); k.Lamp(24f, 3.2f, -21.4f, 8f, 10f, amber); k.Camera(28.6f, 3f, -25.6f, 320f);
        k.Bush(11f, -21f, 90f, 1f); k.Bush(31.8f, -14.6f, 30f); ChristmasFort(k, 32f, -20.6f, 90f); k.Put("dumpster", 25f, -28.4f, 180f); k.Bush(18.4f, -29.6f, 5f); k.Put("crate", 22.4f, -27.4f, 12f); k.Put("crate", 22.6f, -27.4f, 34f, 0.80f);

        // The stable, six reindeer short of a team, and the sleigh, packed and ready
        k.Wall(31.4f, 18.4f, 31.4f, 29f, 3.2f, "red_dark", "wood", false); k.Wall(31.4f, 29f, 18.6f, 29f, 3.2f, "red_dark", "wood", false, PlaceKit.Door(9.6f, 11.4f)); k.Wall(18.6f, 29f, 18.6f, 18.4f, 3.2f, "red_dark", "wood", false, PlaceKit.Door(6.2f, 8f)); k.Wall(18.6f, 18.4f, 31.4f, 18.4f, 3.2f, "red_dark", "wood", false, PlaceKit.Door(1f, 4.6f, 2.8f), PlaceKit.Door(5.8f, 11.6f, 2.8f)); k.Room(18.7f, 18.5f, 31.3f, 28.9f, 3.1f, 1f, "straw", "tan", "wood", "white"); k.Gable(18.6f, 18.4f, 31.4f, 29f, 3.62f, 3.6f, "white", "red_dark");
        foreach (float x in new[] { 24.6f, 28f }) { k.Box(new Vector3(x, 0.7f, 26.6f), new Vector3(0.14f, 1.4f, 4.2f), "wood_dark", null, true); k.Box(new Vector3(x, 1.44f, 26.6f), new Vector3(0.24f, 0.12f, 4.3f), "wood"); } k.Put("xmas_rudolf", 26.3f, 26.6f, 170f); k.Put("xmas_deer", 29.8f, 26.4f, 195f); k.Put("hay", 23.4f, 27.8f, 8f); k.Put("hay", 23.4f, 27.8f, 14f, 0.56f); k.Put("hay_round", 30.4f, 20.6f, 0f, 0f, true, 0.8f); k.Hide(20.1f, 25.4f, 1.8f, 2.2f, false); k.Put("hay", 19.6f, 27f, 90f); k.Put("hay", 21.8f, 25.2f, 88f); k.Put("trough", 30.6f, 23.4f, 90f, 0f, true, 0.7f); k.Put("xmas_presents", 23.8f, 20f, 30f); k.Lamp(24.8f, 2.9f, 22.4f, 8f, 11f, warm); k.Camera(18.9f, 2.8f, 18.7f, 40f);
        k.Put("xmas_deer", 20.6f, 15.4f, 235f); k.Put("xmas_presents", 21.6f, 9.4f, 160f); k.Put("xmas_cane", 30.8f, 14.4f, 200f); k.Put("xmas_cane", 30.8f, 8f, -20f); k.Bush(17.4f, 8.4f, 60f, 1f); k.Bush(14f, 21f, 40f); k.Bush(33.3f, 19f, 90f); ChristmasFort(k, 32.9f, 1.4f, -90f); ChristmasFort(k, 15.4f, 32.2f, -40f); k.Streetlamp(33.4f, 16f, -110f, warm, 14f);

        // Corners to hide in, and snow on whatever stood still
        k.Bush(-17f, 20.6f, 20f, 1f); k.Bush(-24.8f, 21.4f, 10f); k.Bush(-33f, 0.8f, 90f, 1f); ChristmasFort(k, -29.4f, -2.4f, 150f); k.Bush(-21.6f, 29f, 80f); ChristmasFort(k, -29.4f, 29.6f, 130f); k.Put("ski_snowman", -26.4f, 26.6f, 140f); k.Put("toy_house_blue", -32.6f, 24f, 90f); k.Bush(-13.4f, -28f, 0f, 1f); k.Bush(-18f, -1.8f, 80f, 1f); k.Bush(8.6f, -28.8f, 10f); k.Bush(10.4f, -11f, 30f, 0.9f); ChristmasFort(k, 16.8f, -11.4f, 180f); k.Bush(-9.6f, -21.8f, 60f, 0.9f); k.Bush(-10.4f, -13.6f, 40f, 0.9f); k.Put("bench", 4.4f, -10f, -100f); k.Put("bench", -4.4f, -11f, 95f);
        foreach (Vector3 t in new[] { new Vector3(-33f, -30f, 1f), new Vector3(-19f, -30.6f, 0.9f), new Vector3(-33.4f, -7f, 0.9f), new Vector3(-33f, 20.6f, 0.8f), new Vector3(-25f, 33.6f, 1f), new Vector3(20f, 33.6f, 1.1f), new Vector3(28f, 32.6f, 0.9f), new Vector3(33.4f, -29.4f, 1f), new Vector3(33.6f, 31f, 0.9f), new Vector3(-16.6f, 11.8f, 0.6f), new Vector3(33.8f, -2f, 0.8f) }) k.Tree("pine_snow", t.x, t.y, t.z);
        k.Camera(0f, 4.9f, -25.7f, 0f); k.Camera(-1.6f, 3.2f, 23.2f, 200f);

        // The town, with everybody at the window
        string[] walls = { "cream", "mustard", "lip1", "shirt_blue", "wall", "tan", "teal", "orange" };
        for (int i = 0; i < 6; i++) { ChristmasHouse(k, -42f - i % 2 * 1.5f, -30f + i * 12.4f, 90f, 9.4f, 10f, 2 + i % 2, walls[i], "leather", i); ChristmasHouse(k, -31f + i * 12.2f, 44f + i % 2 * 1.4f, 180f, 9.6f, 10f, 2 + (i + 1) % 2, walls[(i + 3) % 8], "wood_dark", i + 3); }
        foreach (Vector4 t in new[] { new Vector4(44f, -28f, -90f, 1f), new Vector4(44.6f, -15f, -90f, 2f), new Vector4(43.6f, -2f, -90f, 3f), new Vector4(44.4f, 27f, -90f, 4f), new Vector4(-26f, -43f, 0f, 5f), new Vector4(-13f, -44f, 0f, 6f), new Vector4(13f, -43.4f, 0f, 7f), new Vector4(26f, -44f, 0f, 8f) }) ChristmasHouse(k, t.x, t.y, t.z, 9.6f, 10f, 2 + (int)t.w % 2, walls[(int)t.w % 8], "leather", (int)t.w);
        k.Box(new Vector3(-16f, 9f, 60f), new Vector3(7f, 18f, 7f), "wall"); for (int i = 0; i < 4; i++) { Quaternion q = Quaternion.Euler(0f, i * 90f, 0f); Vector3 o = new Vector3(-16f, 18f, 60f); k.Face(i % 2 == 0 ? "white" : "steel", o + q * new Vector3(3.9f, 0f, 3.9f), o + Vector3.up * 14f, o + q * new Vector3(-3.9f, 0f, 3.9f)); k.Box(o + q * new Vector3(0f, -3f, 3.52f), new Vector3(1.6f, 3f, 0.12f), "mustard", q); }
        k.Forest(18, 0f, 0f, 62f, 62f, 20f, 160f, "pine_snow"); k.Forest(14, 0f, 0f, 64f, 64f, 200f, 340f, "pine_snow"); Hills(k, "white", 112f);

        k.Sky(new Rect(-36f, -34f, 72f, 71f), true, false, Weather.EKind.Snow, Weather.EKind.Cloudy, Weather.EKind.Fog, Weather.EKind.Breezy);
        Getaway sled = k.Vehicle("santa_sled", 24.4f, 11.6f, 90f, new Vector3(0f, 1.75f, -0.2f), "Ho ho hold on", "Santa's sleigh stands in front of the stable, and the reindeer are bored.", 0f, 2.4f, 0f, false, 12f);
        End(k, "ChristmasMarket", sled, k.Point("Checkout", 4.6f, -13f, 90f), k.Point("Exit", 0f, -30f, 180f), bag, k.Area(0f, -20f, 4f, 9f), k.Area(0f, -4.4f, 9f, 3f), k.Area(6.6f, 4f, 2f, 8f), k.Area(-6.6f, 3f, 2f, 9f), k.Area(0f, 9.6f, 9f, 2f), k.Area(22f, -3f, 6f, 5f), k.Area(0f, 17.6f, 5f, 2f), k.Area(3.4f, 25.4f, 3f, 1.4f), k.Area(-6f, 25.8f, 4f, 1.2f), k.Area(-24.6f, 10.8f, 4f, 1f), k.Area(16.4f, -19.6f, 3f, 2f), k.Area(24f, 23f, 6f, 2f), k.Area(-15f, -14.4f, 4f, 3f), k.Area(24f, 14.6f, 6f, 1.6f));
    }
}
