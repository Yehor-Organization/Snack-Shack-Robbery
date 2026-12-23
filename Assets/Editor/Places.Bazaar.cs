using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- Sandstone Bazaar: a slanted souk under coloured cloth, a palace and an oasis
    public static void Bazaar()
    {
        PlaceKit k = Begin("Bazaar", 1.6f, -28.4f, -4f);
        Sky("Bazaar", 58f, 35f, C(1f, 0.95f, 0.80f), 1.6f, C(0.62f, 0.68f, 0.78f), C(0.72f, 0.58f, 0.42f), C(0.52f, 0.40f, 0.26f), C(0.10f, 0.42f, 0.72f), C(0.80f, 0.86f, 0.80f), 0f, C(0.97f, 0.87f, 0.68f), 45f, 170f);
        k.Ground(-160f, -160f, 160f, 160f, "tan"); k.Bounds(-33f, -30.6f, 36f, 35.6f);
        Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        Vector2 P(float x, float z) => new Vector2(x, z);
        Quaternion Q(float turn) => Quaternion.Euler(0f, turn, 0f);
        Color warm = C(1f, 0.78f, 0.46f), violet = C(0.80f, 0.55f, 1f);
        Item pineapple = I("Pineapple"), honey = I("Honey"), teddy = I("Teddy"), lemonade = I("Lemonade"), cookies = I("Cookies"), candy = I("Candy"), banana = I("Banana");
        string[] cloth = { "red", "teal", "mustard", "maroon", "navy", "orange", "leaf" }, clay = { "cream", "skin1", "skin2", "tile_a", "orange" };

        // ------------------------------------------------ paving
        k.Tiles(-31f, -26f, 21f, 9.6f, 1.6f, "tile_a", "skin1", 0.012f); k.Path("tile_a", 5f, P(0f, -60f), P(0f, -25f)); k.Path("tile_a", 3f, P(-30f, 9f), P(-20f, 11f), P(-20f, 33f), P(20f, 33.4f), P(20f, 10f), P(26f, 2f)); k.Tiles(-15.8f, 10.2f, 15.8f, 22.8f, 1.1f, "white", "teal", 0.03f);
        for (int i = 0; i < 18; i++) k.Disc(-30f + i * 17 % 64, -29f + i * 23 % 62, 1.1f + i % 4 * 0.4f, 0.7f + i % 3 * 0.3f, "straw", 0.022f + i * 0.0002f, 0.2f);

        // ------------------------------------------------ the souk. Blocks stand on a slanted grid, so every lane runs diagonally: m counts rows, n columns.
        const float step = 6.22f, half = 3f; Vector3 At(int m, int n) => V(n * step, 0f, -8f + m * step);
        void Trim(Vector3 c, float height, string wall, string band, int seed)
        {
            for (int f = 0; f < 4; f++)
            {
                Quaternion q = Q(45f + f * 90f); void B(float u, float y, float d, float sx, float sy, float sz, string color) => k.Box(c + q * V(u, y, half + d), V(sx, sy, sz), color, q);
                B(0f, height + 0.3f, -0.15f, 6.2f, 0.5f, 0.35f, wall); for (int i = 0; i < 5; i++) B(-2.6f + i * 1.3f, height + 0.72f, -0.15f, 0.6f, 0.4f, 0.35f, wall); B(0f, height - 0.35f, 0.03f, 6.1f, 0.22f, 0.12f, band); for (int i = 0; i < 6; i++) B(-2.5f + i, height - 0.7f, 0.12f, 0.16f, 0.16f, 0.5f, "wood_dark");
                foreach (int s in new[] { -1, 1 }) { B(s * 2.1f, 2.7f, 0.03f, 0.8f, 1f, 0.1f, "wood_dark"); B(s * 2.1f, 3.25f, 0.03f, 0.5f, 0.2f, 0.1f, "wood_dark"); B(s * 2.1f, 2.7f, 0.07f, 0.08f, 1f, 0.08f, band); B(s * 2.1f, 2.7f, 0.07f, 0.8f, 0.08f, 0.08f, band); }
            }
            if (seed % 3 == 0) k.Put(seed % 2 == 0 ? "onion_dome_gold" : "onion_dome", c.x, c.z, 45f, height, false, 0.8f); else if (seed % 3 == 1) { k.Put("tent_" + new[] { "red", "teal", "mustard" }[seed % 4 % 3], c.x, c.z, 45f, height, false); k.Put("big_jar", c.x + 2.4f, c.z, 0f, height, false, 0.8f); } else { k.Box(c + V(0f, height + 0.9f, 0f), V(3f, 1.8f, 3f), wall, Q(45f)); k.Put("onion_dome", c.x, c.z, 45f, height + 1.8f, false, 0.5f); }
        }
        void Block(int m, int n, float height, int seed)
        {
            Vector3 c = At(m, n); k.Box(c + V(0f, height / 2f, 0f), V(6f, height, 6f), clay[seed % 5], Q(45f), true); Trim(c, height, clay[seed % 5], cloth[seed % 7], seed);
            for (int f = 0; f < 4; f++) { Quaternion q = Q(45f + f * 90f); k.Box(c + q * V(0f, 1.1f, 3.02f), V(1.7f, 2.2f, 0.1f), "white", q); k.Box(c + q * V(0f, 2.3f, 3.02f), V(1.2f, 0.4f, 0.1f), "white", q); k.Box(c + q * V(0f, 1.05f, 3.06f), V(1.3f, 2.1f, 0.1f), cloth[(seed + f) % 7], q); k.Box(c + q * V(0f, 2.2f, 3.06f), V(0.8f, 0.3f, 0.1f), cloth[(seed + f) % 7], q); k.Box(c + q * V(0f, 1.05f, 3.12f), V(0.07f, 2.1f, 0.05f), "gold", q); }
        }
        // A hollow block: doors on two opposite sides, goods along the other two, and jars to hide between in a corner
        void Shop(int m, int n, float extra, int seed, Item[] left, Item[] right)
        {
            Vector3 c = At(m, n); float t = 45f + extra; Quaternion q = Q(t); const float h = 4f; string wall = clay[seed % 5];
            for (int f = 0; f < 4; f++) { Quaternion r = Q(t + f * 90f); Vector3 a = c + r * V(-3f, 0f, -3f), b = c + r * V(3f, 0f, -3f); if (f % 2 == 0) k.Wall(a.x, a.z, b.x, b.z, h, wall, "cream", false, PlaceKit.Door(2.1f, 3.9f, 2.6f)); else k.Wall(a.x, a.z, b.x, b.z, h, wall, "cream", false); }
            k.Box(c + V(0f, h - 0.05f, 0f), V(6f, 0.14f, 6f), "wood", q, true); k.Box(c + V(0f, 0.02f, 0f), V(5.8f, 0.03f, 5.8f), "red_dark", q); k.Put("rug", c.x, c.z, t, 0.04f, false); Trim(c, h, wall, cloth[seed % 7], seed);
            Vector3 l = c + q * V(-2.3f, 0f, 0.7f), g = c + q * V(2.3f, 0f, -0.5f), j = c + q * V(-2.1f, 0f, -2f); k.Table("table_farm", l.x, l.z, t + 90f, false, left); k.Table("table_plain", g.x, g.z, t - 90f, false, right);
            k.Hide(j.x, j.z, 1.4f, 1.3f, false, t); k.Put("big_jar", j.x, j.z, 0f, 0f, false, 0.85f); k.Put("star_lamp", c.x, c.z, 0f, h - 0.1f, false, 0.6f); k.Lamp(c.x, 3.4f, c.z, 5f, 7f, seed % 2 == 0 ? warm : violet, false);
        }
        Block(-2, -4, 4.6f, 1); Block(-2, 2, 5.2f, 3); Block(-2, 4, 4.4f, 5); Block(-1, -1, 4.6f, 6); Block(-1, 1, 5f, 7); Block(0, -2, 5.2f, 8); Block(0, 2, 4.6f, 10); Block(1, -3, 4.8f, 9); Block(1, 1, 5.4f, 12); Block(1, 3, 4.4f, 11); Block(2, -4, 5f, 13); Block(2, 0, 4.6f, 14);
        Shop(-2, -2, 0f, 2, new[] { honey, honey }, new[] { cookies, candy }); Shop(-1, 3, 90f, 4, new[] { teddy, candy }, new[] { teddy, cookies }); Shop(0, -4, 90f, 15, new[] { pineapple, banana }, new[] { honey, lemonade }); Shop(1, -1, 0f, 16, new[] { teddy, teddy }, new[] { lemonade, candy }); Shop(2, 2, 90f, 19, new[] { pineapple, honey }, new[] { banana, cookies });

        // Cloth over the lanes, sagging from roof to roof
        int hue = 0; void Cloth(Vector3 at, float turn, float across, float along, string color)
        {
            Quaternion q = Q(turn); float a = across / 2f, l = along / 2f; Vector3 K(float u, float y, float d) => at + q * V(u, y, d);
            foreach (int s in new[] { -1, 1 }) { Vector3 p0 = K(0f, 3.05f, -l), p1 = K(0f, 3.05f, l), p2 = K(s * a, 3.75f, l), p3 = K(s * a, 3.75f, -l); k.Face(color, p0, p1, p2, p3); k.Face(color, p3, p2, p1, p0); foreach (int e in new[] { -1, 1 }) { Vector3 f0 = K(0f, 3.05f, e * l), f1 = K(s * a, 3.75f, e * l); k.Face("cream", f0, f1, f1 + V(0f, -0.28f, 0f), f0 + V(0f, -0.28f, 0f)); k.Face("cream", f0 + V(0f, -0.28f, 0f), f1 + V(0f, -0.28f, 0f), f1, f0); } }
        }
        for (int m = -2; m < 2; m++) for (int n = -4; n < 5; n++)
                foreach (int s in new[] { -1, 1 })
                {
                    if ((m + n) % 2 != 0 || Mathf.Abs(n + s) > 4 || (m == 0 && (n == 0 || n == 4)) || (m == -2 && (n == 0 || n + s == -3)) || (m == -1 && (n == -3 || n + s == 0 || n + s == 4)) || (m == 1 && (n + s == -2 || n + s == 4))) continue;
                    hue++; Vector3 mid = (At(m, n) + At(m + 1, n + s)) / 2f; Quaternion lane = Q(s * 45f); foreach (int e in new[] { -1, 1 }) Cloth(mid + lane * V(e * 1.45f, 0f, 0f), s * 45f + 90f, 2.8f, 2.5f, cloth[(hue * 2 + e + 1) % 7]);
                }

        // Goods against the solid houses: u runs along the wall
        void Lean(int m, int n, int face, string model, float u, float out_, float scale = 1f) { Quaternion q = Q(45f + face * 90f); Vector3 p = At(m, n) + q * V(u, 0f, half + out_); k.Put(model, p.x, p.z, 45f + face * 90f, 0f, true, scale); }
        Lean(-2, -4, 0, "spice_sacks", 0f, 0.6f, 0.9f); Lean(-2, 2, 3, "rug_rolls", 0f, 0.6f, 0.9f); Lean(-1, -1, 1, "spice_sacks", 0f, 0.6f, 0.9f); Lean(-1, 1, 2, "big_jar_teal", 2f, 0.7f, 0.8f); Lean(-1, 1, 0, "rug_rack", 0f, 0.5f, 0.85f); Lean(0, -2, 1, "rug_rolls", 0.6f, 0.6f, 0.9f); Lean(0, -2, 3, "big_jar", -2f, 0.7f, 0.8f); Lean(0, 2, 2, "spice_sacks", 0f, 0.6f, 0.9f); Lean(1, -3, 1, "rug_rack", 0f, 0.5f, 0.85f); Lean(1, 1, 3, "spice_sacks", 0f, 0.6f, 0.9f); Lean(1, 1, 1, "big_jar", 2f, 0.7f, 0.8f); Lean(1, 3, 2, "rug_rolls", 0f, 0.6f, 0.9f); Lean(2, -4, 1, "spice_sacks", 0f, 0.6f, 0.9f); Lean(2, 0, 2, "big_jar_teal", 0f, 0.7f, 0.8f); Lean(-2, 4, 3, "big_jar", 0f, 0.7f, 0.8f); Lean(-2, 4, 0, "rug_rack", 0f, 0.5f, 0.85f);

        // Open squares inside the maze
        void Tent(float x, float z, float turn, string color, params Item[] goods) { k.Put("tent_" + color, x, z, turn, 0f, false); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) k.Collider(V(x, 1.2f, z) + Q(turn) * V(a * 1.45f, 0f, b * 1.45f), V(0.12f, 2.4f, 0.12f), Q(turn)); k.Table("stall_counter", x, z, turn, true, goods); }
        void Jars(float x, float z) { k.Hide(x, z, 1.7f, 1.7f, false); k.Put("big_jar", x - 0.45f, z + 0.3f, 20f, 0f, false, 0.8f); k.Put("big_jar_teal", x + 0.5f, z + 0.35f, 70f, 0f, false, 0.65f); k.Put("big_jar", x + 0.1f, z - 0.5f, 140f, 0f, false, 0.6f); }
        k.Put("fountain", 0f, -8f, 45f, 0f, true, 0.7f); Tent(-4.2f, -8f, 90f, "red", pineapple, honey); Tent(4.2f, -8.2f, 90f, "teal", teddy, lemonade); Jars(0f, -4.6f); k.Put("camel", 0.4f, -11.8f, 80f);
        Tent(-18.7f, -14.2f, 45f, "mustard", honey, banana); Jars(-18.7f, -10.8f); k.Put("spice_sacks", -21.6f, -14.4f, 90f, 0f, true, 0.9f); Tent(-12.4f, 4.6f, -45f, "navy", pineapple, candy); Jars(-12.2f, 8.2f); k.Put("rug_rolls", -15.2f, 4.2f, 90f, 0f, true, 0.9f); Tent(-3f, -20.6f, 90f, "teal", lemonade, banana); k.Put("camel", 3.2f, -20.4f, 200f); Jars(4.6f, -26.4f); Jars(-9f, -26.9f); Jars(20.4f, -26.6f); Jars(-29.8f, -2.4f); Jars(-29.6f, -14.4f); Jars(31.6f, -14.4f);
        for (int i = 0; i < 6; i++) { float x = new[] { 0f, -6.2f, 6.2f, -18.7f, -12.4f, 15.5f }[i], z = new[] { -19f, -7.6f, -7.6f, -9.4f, 0.4f, -8f }[i]; k.Lamp(x, 3.6f, z, 3.5f, 9f, i % 2 == 0 ? warm : violet, false); }
        k.Put("kitty_ginger", -6.4f, -8.4f, 60f, 0f, false); k.Put("kitty_black", 15.2f, 9f, 200f, 0f, false); foreach (float x in new[] { -28.6f, -14f, 9f, 28f }) k.Put("bench", x, -29f, 0f);

        // ------------------------------------------------ the palace: a tiled court, a throne hall and two side rooms
        const float ph = 5f; k.Wall(-16f, 10f, 16f, 10f, ph, "white", "cream", false, PlaceKit.Window(4f, 6f, 1.4f, 3f), PlaceKit.Window(8.5f, 10.5f, 1.4f, 3f), PlaceKit.Door(14.4f, 17.6f, 3.4f), PlaceKit.Window(21.5f, 23.5f, 1.4f, 3f), PlaceKit.Window(26f, 28f, 1.4f, 3f)); k.Wall(16f, 10f, 16f, 31f, ph, "white", "cream", false, PlaceKit.Door(5f, 6.8f, 2.8f), PlaceKit.Window(15.5f, 17.5f, 1.4f, 3f));
        k.Wall(16f, 31f, -16f, 31f, ph, "white", "cream", false, PlaceKit.Door(2.2f, 3.9f), PlaceKit.Window(8.5f, 11f, 1.2f, 3.2f), PlaceKit.Window(21f, 23.5f, 1.2f, 3.2f), PlaceKit.Door(28f, 29.7f)); k.Wall(-16f, 31f, -16f, 10f, ph, "white", "cream", false, PlaceKit.Window(3.5f, 5.5f, 1.4f, 3f), PlaceKit.Door(14f, 15.8f, 2.8f));
        k.Wall(-16f, 23f, 16f, 23f, ph, "cream", "shirt_blue", false, PlaceKit.Door(2.2f, 3.9f), PlaceKit.Window(8f, 11f, 0.8f, 3.2f), PlaceKit.Door(14.4f, 17.6f, 3.2f), PlaceKit.Window(21f, 24f, 0.8f, 3.2f), PlaceKit.Door(28.1f, 29.8f)); k.Wall(-9.6f, 31f, -9.6f, 23f, ph, "cream", "shirt_blue", false, PlaceKit.Door(4.4f, 6f)); k.Wall(9.6f, 23f, 9.6f, 31f, ph, "cream", "shirt_blue", false, PlaceKit.Door(2f, 3.6f));
        k.Tiles(-15.9f, 23.1f, 15.9f, 30.9f, 1f, "navy", "cream", 0.03f); k.Slab(-16.2f, 22.8f, 16.2f, 31.2f, ph, 0.3f, "cream"); for (int i = 0; i < 24; i++) { float x = -15.5f + i * 1.348f; foreach (float z in new[] { 9.9f, 31.1f }) k.Box(V(x, z > 20f ? 5.6f : 5.3f, z), V(0.7f, 0.7f, 0.4f), "white"); } for (int i = 0; i < 9; i++) foreach (int s in new[] { -1, 1 }) k.Box(V(s * 16.1f, 5.3f, 10.8f + i * 1.4f), V(0.4f, 0.7f, 0.7f), "white");
        k.Box(V(0f, 4.2f, 9.7f), V(6.4f, 0.4f, 0.4f), "teal"); k.Box(V(0f, 5.8f, 9.9f), V(6.4f, 1.8f, 0.8f), "white"); k.Box(V(0f, 6.8f, 9.9f), V(7f, 0.3f, 1.1f), "gold"); k.Box(V(0f, 5.8f, 9.46f), V(4.6f, 1.1f, 0.08f), "teal"); foreach (int s in new[] { -1, 1 }) { k.Box(V(s * 2.9f, 2.6f, 9.6f), V(1f, 5.2f, 1f), "teal", null, true); k.Put("onion_dome_gold", s * 2.9f, 9.7f, 0f, 6.9f, false, 0.32f); }
        k.Put("onion_dome_gold", 0f, 27f, 0f, 5.3f, false, 1.7f); foreach (int s in new[] { -1, 1 }) { k.Put("onion_dome", s * 11.4f, 27f, 0f, 5.3f, false, 0.95f); foreach (float z in new[] { 10.4f, 30.6f }) { k.Box(V(s * 17.2f, 4.5f, z), V(2.4f, 9f, 2.4f), "white", null, true); k.Box(V(s * 17.2f, 6.6f, z), V(2.5f, 0.4f, 2.5f), "teal"); k.Box(V(s * 17.2f, 9.1f, z), V(3f, 0.4f, 3f), "gold"); k.Put("onion_dome", s * 17.2f, z, 0f, 9.3f, false, 0.55f); } }
        // The court: a long pool between hedges, and an arcade on both sides
        k.Box(V(0f, 0.12f, 16.8f), V(3.4f, 0.24f, 6.4f), "cream"); k.Box(V(0f, 0.2f, 16.8f), V(2.8f, 0.12f, 5.8f), "teal"); k.Collider(V(0f, 0.6f, 16.8f), V(3.4f, 1.2f, 6.4f), Quaternion.identity, 2); for (int i = 0; i < 3; i++) k.Put("flowers", -0.6f + i * 0.6f, 14.8f + i * 2f, i * 60f, 0.25f, false, 0.4f);
        foreach (int s in new[] { -1, 1 })
        {
            for (int i = 0; i < 4; i++) { k.Put("column", s * 11.6f, 11.9f + i * 3.2f, 0f, 0f, true, 0.95f); if (i < 3) k.Put("star_lamp", s * 13.8f, 13.5f + i * 3.2f, 0f, 3.9f, false, 0.6f); } k.Slab(s > 0 ? 11.2f : -15.9f, 10.1f, s > 0 ? 15.9f : -11.2f, 22.9f, 4f, 0.2f, "teal"); k.Tree("palm", s * 6.8f, 13f, 0.8f); k.Tree("palm", s * 6.8f, 20.6f, 0.75f); k.Bush(s * 4.4f, 16.8f, 90f); k.Bush(s * 8.6f, 16.8f, 90f); k.Lamp(s * 13.6f, 3.6f, 16.6f, 4f, 9f, warm, false); k.Put("topiary", s * 2.8f, 21.8f, 0f);
        }
        k.Table("table_farm", -13.6f, 18.6f, 90f, true, pineapple, honey); k.Table("table_plain", 13.6f, 19f, 90f, true, honey, cookies); k.Camera(-15.6f, 3.6f, 10.5f, 45f); k.Camera(9.2f, 3.8f, 30.5f, 225f);
        // The throne hall
        k.Path("red", 2.2f, P(0f, 23.4f), P(0f, 28.4f)); k.Box(V(0f, 0.1f, 29.6f), V(4.4f, 0.2f, 2.2f), "gold", null, true); k.Box(V(0f, 0.7f, 29.8f), V(1.7f, 1f, 1f), "red_dark", null, true); k.Box(V(0f, 1.7f, 30.3f), V(1.9f, 2.4f, 0.3f), "gold"); k.Box(V(0f, 1.7f, 30.12f), V(1.4f, 1.9f, 0.1f), "red"); k.Put("teddy", 0f, 29.7f, 180f, 1.2f, false, 2f);
        foreach (int s in new[] { -1, 1 }) { k.Put("column", s * 3.8f, 25.2f, 0f, 0f, true, 1.1f); k.Put("column", s * 3.8f, 28.8f, 0f, 0f, true, 1.1f); k.Put("big_jar_teal", s * 8.7f, 30.1f, 0f); k.Put("star_lamp", s * 5.8f, 27f, 0f, 4.9f, false, 0.9f); k.Lamp(s * 5.6f, 4.2f, 27f, 5f, 10f, warm, false); }
        k.Stand("pedestal", -5.8f, 29.6f, 180f, 0.96f, 0.62f, 0f, false, 1f, pineapple); k.Stand("pedestal", 5.8f, 29.6f, 180f, 0.96f, 0.62f, 0f, false, 1f, teddy); k.Stand("pedestal", 7f, 24.6f, 0f, 0.96f, 0.62f, 0f, false, 1f, honey); k.Hide(-8.4f, 24.2f, 1.5f, 1.4f, false); k.Put("big_jar", -8.4f, 24.2f, 0f, 0f, false);
        // West: the pantry. East: the treasury with the bag.
        k.Table("table_plain", -15.2f, 27.6f, 90f, false, honey, pineapple); k.Put("spice_sacks", -11.2f, 29.8f, 180f, 0f, true, 0.9f); k.Hide(-10.6f, 24.2f, 1.4f, 1.4f, false); k.Put("big_jar_teal", -10.6f, 24.2f, 0f, 0f, false); k.Lamp(-12.8f, 4f, 27f, 4f, 8f, warm);
        k.Stand("pedestal", 15.1f, 25.4f, -90f, 0.96f, 0.62f, 0f, false, 1f, teddy); k.Put("table_farm", 15.2f, 28f, -90f); k.Put("rug_rolls", 10.9f, 30.2f, 180f, 0f, true, 0.8f); for (int i = 0; i < 14; i++) k.Box(V(10.7f + i * 7 % 10 * 0.12f, 0.1f + i % 4 * 0.12f, 28.2f + i * 3 % 7 * 0.13f), V(0.4f, 0.16f, 0.4f), "gold", Q(i * 40f)); k.Lamp(12.8f, 4f, 27f, 4f, 8f, violet); k.Camera(15.6f, 3.8f, 23.5f, -45f);

        // ------------------------------------------------ the caravan yard in the west, the garden behind and the oasis in the east
        k.Put("camel", -28.4f, 14f, 60f); k.Put("camel", -28.8f, 18.4f, 100f); k.Put("camel", -25.4f, 21.8f, 200f); Tent(-24.6f, 14.6f, 90f, "red", lemonade, pineapple); Tent(-26.4f, 27f, 0f, "mustard", honey, teddy); k.Fort(-21.4f, 25.4f, 90f); Jars(-30.6f, 23.4f); Jars(-29.4f, 10.8f); k.Put("covered_wagon", -28.6f, 30.6f, 100f); k.Put("hay", -31f, 16.2f, 90f); k.Put("log_seat", -23.4f, 30.6f, 40f); k.Put("rug", -23.6f, 18.4f, 30f, 0.03f, false); Jars(-10f, 34.4f); Jars(8.6f, 34.4f); k.Put("bench", 0f, 34.8f, 180f);
        k.Disc(28.6f, -5.6f, 6f, 4.6f, "grass", 0.024f, 0.06f); k.Disc(28.6f, -5.6f, 4.4f, 3.1f, "cream", 0.03f, 0.05f); k.Disc(28.6f, -5.6f, 4f, 2.7f, "teal", 0.036f, 0.05f); k.Collider(V(28.6f, 0.8f, -5.6f), V(7f, 1.6f, 3.2f), Quaternion.identity, 2); k.Collider(V(28.6f, 0.8f, -5.6f), V(4.6f, 1.6f, 4.8f), Quaternion.identity, 2);
        foreach (Vector3 t in new[] { V(23.2f, -3.4f, 1f), V(33.8f, -8.4f, 1.1f), V(34.2f, -2.4f, 0.95f), V(24.4f, -10f, 0.9f), V(33.6f, 11.6f, 1.05f), V(22.6f, 15.6f, 1f), V(32.8f, 20.4f, 1.1f), V(23.4f, 26.4f, 0.95f), V(31.4f, 30.6f, 1f), V(-31.2f, 9f, 1f), V(-22f, 31.8f, 0.9f), V(31.8f, -25f, 1f) }) k.Tree("palm", t.x, t.y, t.z);
        foreach (Vector2 g in new[] { P(33f, -11.6f), P(34f, 1.6f), P(23.4f, 0.4f) }) { k.Hide(g.x, g.y, 2f, 1.8f, true); foreach (int s in new[] { -1, 1 }) k.Put("grass_tall", g.x + s * 0.4f, g.y, s * 50f, 0f, false, 1.5f); } Tent(28.6f, 13.6f, 0f, "navy", pineapple, lemonade); Tent(27.4f, 22f, 0f, "teal", honey, candy); k.Put("camel", 32.6f, 16f, 250f); Jars(23.4f, 20.6f); k.Bush(32.4f, 25.6f, 90f); k.Fort(26.6f, 30f, 180f); k.Put("rug_rack", 33.4f, 5.4f, -90f); k.Disc(28f, 6.4f, 2.6f, 2.6f, "maroon", 0.03f, 0f); k.Disc(28f, 6.4f, 2.3f, 2.3f, "gold", 0.036f, 0f); k.Disc(28f, 6.4f, 2f, 2f, "maroon", 0.042f, 0f);

        // ------------------------------------------------ the city wall, the south gate, and the desert beyond
        void Rampart(float x0, float z0, float x1, float z1) { Vector3 a = V(x0, 0f, z0), b = V(x1, 0f, z1), d = b - a; float len = d.magnitude; Quaternion q = Quaternion.LookRotation(d); k.Box((a + b) / 2f + V(0f, 2.2f, 0f), V(1f, 4.4f, len), "skin2", q, true); k.Box((a + b) / 2f + V(0f, 3.6f, 0f), V(1.14f, 0.24f, len), "orange", q); k.Box((a + b) / 2f + V(0f, 0.3f, 0f), V(1.2f, 0.6f, len), "leather", q); for (float t = 1f; t < len; t += 2f) k.Box(a + d * (t / len) + V(0f, 4.75f, 0f), V(1f, 0.7f, 1.1f), "skin2", q); for (float t = 4f; t < len; t += 8f) k.Box(a + d * (t / len) + V(0f, 2.2f, 0f), V(1.5f, 4.4f, 1f), "skin2", q); }
        Rampart(-33.6f, -31.2f, -4f, -31.2f); Rampart(4f, -31.2f, 36.6f, -31.2f); Rampart(-33.6f, -31.2f, -33.6f, 36.2f); Rampart(36.6f, -31.2f, 36.6f, 36.2f); Rampart(-33.6f, 36.2f, 36.6f, 36.2f);
        foreach (int s in new[] { -1, 1 }) { k.Box(V(s * 4.6f, 3.6f, -31.2f), V(2.6f, 7.2f, 2.6f), "skin1", null, true); k.Box(V(s * 4.6f, 7.3f, -31.2f), V(3f, 0.3f, 3f), "teal"); k.Put("onion_dome", s * 4.6f, -31.2f, 0f, 7.4f, false, 0.6f); } k.Box(V(0f, 5.4f, -31.2f), V(7f, 1.4f, 1.2f), "skin1"); k.Box(V(0f, 5.4f, -30.55f), V(5f, 0.7f, 0.1f), "teal");
        for (int i = 0; i < 12; i++) { float a = i * 0.5236f + 0.2f, d = 88f + i * 7 % 5 * 7f; k.Hill(Mathf.Sin(a) * d, Mathf.Cos(a) * d, 32f, 8f + i * 5 % 4 * 3f, i % 2 == 0 ? "straw" : "tan"); } for (int i = 0; i < 9; i++) { float x = -46f + i * 11.5f, z = 47f + i % 2 * 7f, y = 6f + i * 5 % 4 * 2f; k.Tower(x, z, 7f, 7f, y, clay[i % 4], "tan", false); k.Put(i % 2 == 0 ? "onion_dome" : "onion_dome_gold", x, z, 0f, y, false, 1.3f); }
        k.Forest(20, 0f, 0f, 41f, 41f, -66f, 66f, "palm", "palm", "cactus"); k.Wild(171, 16, 21f, 10f, 35f, 34f, "grass_tall", "flowers");
        k.Sky(new Rect(-37f, -35f, 77f, 74f), false, false, Weather.EKind.Sunny, Weather.EKind.Breezy, Weather.EKind.Fog, Weather.EKind.Cloudy);
        Getaway carpet = k.Vehicle("magic_carpet", 28f, 6.4f, -90f, new Vector3(0f, 2.8f, -4f), "Fly away", "A carpet hovers by the oasis, east of the souk. It knows the way.", 0f, 4f, 0f, false, 12f);
        End(k, "Bazaar", carpet, k.Point("Checkout", 2.4f, 24.9f, 180f), k.Point("Exit", -1.4f, -29f, 0f), k.Bag(15.1f, 0.98f, 28f), k.Area(0f, -27f, 14f, 1.6f), k.Area(0f, -16f, 2f, 2f), k.Area(-30f, 2f, 1.6f, 16f), k.Area(0f, 9f, 24f, 0.8f), k.Area(0f, 11.9f, 16f, 2f), k.Area(0f, 26.6f, 5f, 3f), k.Area(-22f, 17f, 2f, 10f), k.Area(0f, 33f, 26f, 1.2f), k.Area(28f, 9.4f, 9f, 1.6f), k.Area(26f, -12.4f, 8f, 1.6f), k.Area(-12.8f, 27f, 2f, 3f));
    }
}
