using UnityEngine;

public static partial class Places
{
    /// <summary>A rough rock wall about a metre thick from a to b. gaps are openings (metres from a) with a steel frame and rock above.</summary>
    private static void VolcanoLairRock(PlaceKit k, int seed, float height, float ax, float az, float bx, float bz, params Vector2[] gaps)
    {
        var random = new System.Random(seed); float R(float from, float to) => from + (float)random.NextDouble() * (to - from);
        Vector3 a = new Vector3(ax, 0f, az), b = new Vector3(bx, 0f, bz), d = (b - a).normalized, side = Quaternion.Euler(0f, 90f, 0f) * d; float length = (b - a).magnitude, turn = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
        string Stone() { int n = random.Next(9); return n < 5 ? "charcoal" : n < 7 ? "iris_brown" : n < 8 ? "ink" : "red_dark"; }
        void Piece(float from, float to)
        {
            if (to - from < 0.05f) return;
            int n = Mathf.Max(1, Mathf.RoundToInt((to - from) / 1.9f)), m = Mathf.Max(3, Mathf.RoundToInt(height / 1.9f)); var v = new Vector3[2, n + 1, m + 1];
            for (int s = 0; s < 2; s++) for (int i = 0; i <= n; i++) for (int j = 0; j <= m; j++)
            {
                bool end = i == 0 || i == n;
                v[s, i, j] = a + d * (Mathf.Lerp(from, to, i / (float)n) + (end ? 0f : R(-0.4f, 0.4f))) + side * ((s == 0 ? -1f : 1f) * (end ? 0.5f : R(0.36f, 0.72f))) + Vector3.up * (height * j / m + (j == 0 ? 0f : j == m ? R(-0.1f, 0.5f) : R(-0.35f, 0.35f)));
            }
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++) { k.Face(Stone(), v[1, i, j], v[1, i, j + 1], v[1, i + 1, j + 1], v[1, i + 1, j]); k.Face(Stone(), v[0, i + 1, j], v[0, i + 1, j + 1], v[0, i, j + 1], v[0, i, j]); }
                k.Face("charcoal", v[0, i, m], v[0, i + 1, m], v[1, i + 1, m], v[1, i, m]);
            }
            for (int j = 0; j < m; j++) { k.Face("charcoal", v[0, 0, j], v[0, 0, j + 1], v[1, 0, j + 1], v[1, 0, j]); k.Face("charcoal", v[1, n, j], v[1, n, j + 1], v[0, n, j + 1], v[0, n, j]); }
            k.Collider(a + d * (from + to) / 2f + Vector3.up * height / 2f, new Vector3(1f, height, to - from), Quaternion.Euler(0f, turn, 0f));
        }
        float at = 0f; Quaternion q = Quaternion.Euler(0f, turn, 0f);
        foreach (Vector2 g in gaps)
        {
            Piece(at, g.x); at = g.y; Vector3 mid = a + d * (g.x + g.y) / 2f; float wide = g.y - g.x;
            k.Box(mid + Vector3.up * (2.8f + height) / 2f, new Vector3(1f, height - 2.8f, wide), "charcoal", q, true); k.Box(mid + Vector3.up * 2.72f, new Vector3(1.24f, 0.3f, wide + 0.3f), "steel", q); k.Box(mid + Vector3.up * 2.74f, new Vector3(1.28f, 0.1f, wide), "mustard", q);
            foreach (int s in new[] { -1, 1 }) k.Box(mid + d * (s * (wide / 2f + 0.05f)) + Vector3.up * 1.36f, new Vector3(1.24f, 2.72f, 0.2f), "steel", q);
        }
        Piece(at, length); k.Box(new Vector3(ax, height / 2f, az), new Vector3(1f, height, 1f), "charcoal", Quaternion.Euler(0f, turn + 45f, 0f), true);
    }

    // ---------------------------------------------------------------- the secret base of Doctor Crunch
    public static void VolcanoLair()
    {
        PlaceKit k = Begin("VolcanoLair", 3.4f, -28.4f, 0f);
        Sky("VolcanoLair", 52f, 205f, C(1f, 0.56f, 0.38f), 0.42f, C(0.30f, 0.20f, 0.27f), C(0.31f, 0.21f, 0.24f), C(0.24f, 0.12f, 0.09f), C(0.07f, 0.02f, 0.08f), C(0.34f, 0.08f, 0.08f), 0.35f, C(0.30f, 0.10f, 0.10f), 45f, 165f);
        Color lava = C(1f, 0.44f, 0.12f), villain = C(0.62f, 0.80f, 1f), toxic = C(0.56f, 1f, 0.56f), warm = C(1f, 0.76f, 0.46f), pool = C(0.36f, 0.86f, 0.92f); Vector2 G(float from, float to) => new Vector2(from, to);
        k.Ground(-130f, -30.6f, 130f, 130f, "charcoal"); k.Water(-130f, -130f, 130f, -30.8f, 0f); k.Bounds(-36f, -34f, 37f, 37f);

        // Rock: the crater in the middle, rooms all round it, and the outer skin
        VolcanoLairRock(k, 1, 12f, -6f, -14f, 6f, -14f, G(4.4f, 7.6f)); VolcanoLairRock(k, 2, 12f, 6f, -14f, 14f, -6f, G(4.6f, 6.7f)); VolcanoLairRock(k, 3, 12f, 14f, -6f, 14f, 6f, G(4.8f, 7.2f)); VolcanoLairRock(k, 4, 12f, 14f, 6f, 6f, 14f, G(4.6f, 6.7f)); VolcanoLairRock(k, 5, 12f, -6f, 14f, -14f, 6f, G(4.6f, 6.7f)); VolcanoLairRock(k, 6, 12f, -14f, 6f, -14f, -6f, G(4.8f, 7.2f)); VolcanoLairRock(k, 7, 12f, -14f, -6f, -6f, -14f, G(4.6f, 6.7f));
        k.Wall(6f, 14f, -6f, 14f, 12f, "steel", "steel", false, PlaceKit.Window(0.8f, 5.6f, 0.9f, 3.8f), PlaceKit.Window(6.4f, 11.2f, 0.9f, 3.8f)); foreach (float x in new[] { -4f, 0f, 4f }) k.Box(new Vector3(x, 7.6f, 13.7f), new Vector3(0.5f, 7.4f, 0.4f), "red_dark"); k.Put("crunch_sign", 0f, 13.6f, 180f, 7.4f, false, 1.5f);
        const float r = 5f;
        VolcanoLairRock(k, 10, r, -14f, -21.6f, -14f, -6f, G(2.6f, 4.6f), G(10f, 11.8f)); VolcanoLairRock(k, 11, r, 14f, -6f, 14f, -21.6f, G(3.8f, 5.6f), G(11f, 13f)); VolcanoLairRock(k, 12, r, -14f, -14f, -6f, -14f, G(3f, 4.8f)); VolcanoLairRock(k, 13, r, 6f, -14f, 14f, -14f, G(3.2f, 5f));
        VolcanoLairRock(k, 14, r, -14f, 6f, -14f, 27.4f, G(4.2f, 6f), G(13f, 15f)); VolcanoLairRock(k, 15, r, 14f, 27.4f, 14f, 6f, G(6.4f, 8.4f), G(15.4f, 17.2f)); VolcanoLairRock(k, 16, r, -6f, 14f, -14f, 14f, G(3.2f, 5f)); VolcanoLairRock(k, 17, r, 14f, 14f, 6f, 14f, G(3f, 4.8f));
        VolcanoLairRock(k, 18, r, -14f, -21.6f, 14f, -21.6f, G(3f, 4.8f), G(12.4f, 15.6f)); VolcanoLairRock(k, 19, r, -14f, -6f, -32f, -7f, G(9f, 11f)); VolcanoLairRock(k, 20, r, 32f, -7f, 14f, -6f, G(6f, 8f)); VolcanoLairRock(k, 21, r, -33f, 10f, -14f, 8.4f, G(6.6f, 8.6f)); VolcanoLairRock(k, 22, r, 14f, 7.4f, 33.6f, 9f, G(10f, 12f));
        VolcanoLairRock(k, 23, r, -33f, 27.6f, -14f, 27.4f, G(8f, 10.2f)); VolcanoLairRock(k, 24, r, -14f, 27.4f, 14f, 27.4f, G(3f, 5f), G(21f, 23f)); VolcanoLairRock(k, 25, r, 14f, 27.4f, 33f, 27.6f, G(6f, 8.2f));
        VolcanoLairRock(k, 30, r, -13f, -31f, -13f, -21.6f, G(3.4f, 5.4f)); VolcanoLairRock(k, 31, r, -13f, -28.6f, -25.4f, -28f); VolcanoLairRock(k, 32, r, -25.4f, -28f, -26.4f, -22f); VolcanoLairRock(k, 33, r, -30f, -19f, -26.4f, -22f); VolcanoLairRock(k, 34, r, -26.4f, -22f, -14f, -21.6f, G(5f, 7f)); VolcanoLairRock(k, 35, r, -32f, -7f, -30f, -19f); VolcanoLairRock(k, 36, r, -34.4f, 2f, -32f, -7f); VolcanoLairRock(k, 37, r, -33f, 10f, -34.4f, 2f); VolcanoLairRock(k, 38, r, -34.6f, 19f, -33f, 10f); VolcanoLairRock(k, 39, r, -33f, 27.6f, -34.6f, 19f); VolcanoLairRock(k, 40, r, -31f, 35.4f, -33f, 27.6f); VolcanoLairRock(k, 41, r, -4f, 36.2f, -31f, 35.4f); VolcanoLairRock(k, 42, r, 35f, 35.2f, -4f, 36.2f);
        VolcanoLairRock(k, 43, r, 13f, -21.6f, 13f, -31f, G(4f, 6f)); VolcanoLairRock(k, 44, r, 25.4f, -28.4f, 13f, -28.8f); VolcanoLairRock(k, 45, r, 26.8f, -21.8f, 25.4f, -28.4f); VolcanoLairRock(k, 46, r, 14f, -21.6f, 26.8f, -21.8f, G(6f, 8f)); VolcanoLairRock(k, 47, r, 30.6f, -17f, 26.8f, -21.8f); VolcanoLairRock(k, 48, r, 32f, -7f, 30.6f, -17f); VolcanoLairRock(k, 49, r, 34.6f, 1f, 32f, -7f); VolcanoLairRock(k, 50, r, 33.6f, 9f, 34.6f, 1f); VolcanoLairRock(k, 51, r, 35f, 18f, 33.6f, 9f); VolcanoLairRock(k, 52, r, 33f, 27.6f, 35f, 18f); VolcanoLairRock(k, 53, r, 35.4f, 28.6f, 33f, 27.6f);
        k.Collider(new Vector3(35.6f, 1f, 32f), new Vector3(0.4f, 2f, 6.4f), Quaternion.identity, 2);
        // The mountain itself, over the roofs
        for (int i = 0; i < 32; i++)
        {
            Vector3 M(int n, int ring) { float a = n * 11.25f, jag = 1f + 0.06f * Mathf.Sin(n * 2.4f) + 0.04f * Mathf.Sin(n * 5.7f); if (n % 32 == 0) jag = 1f; float far = Mathf.Abs(Mathf.DeltaAngle(a, 180f)) < 30f ? 32.4f : 47f; float d = ring == 0 ? 14.4f : ring == 1 ? 24f * jag : ring == 2 ? far * (far > 40f ? jag : 1f) : 66f * jag; return Quaternion.Euler(0f, a, 0f) * Vector3.forward * d + Vector3.up * (ring == 0 ? 11.8f : ring == 1 ? 9.4f * jag : ring == 2 ? 5.7f : -0.4f); }
            bool sea = Mathf.Abs(Mathf.DeltaAngle(i * 11.25f + 5.6f, 180f)) < 78f, tunnel = Mathf.Abs(Mathf.DeltaAngle(i * 11.25f + 5.6f, 56f)) < 15f;
            for (int g = 0; g < 3; g++) if (g < 2 || !sea && !tunnel) k.Face((i * 7 + g * 3) % 5 == 0 ? "iris_brown" : (i + g) % 4 == 0 ? "ink" : "charcoal", M(i, g + 1), M(i, g), M(i + 1, g), M(i + 1, g + 1));
            if (i % 3 != 1) k.Box(M(i, 0) + Vector3.up * 0.5f, new Vector3(2.4f, 2.2f + i % 4 * 0.6f, 1.6f), "charcoal", Quaternion.Euler(i * 13f % 24f - 12f, i * 11.25f, i * 29f % 30f - 15f));
        }

        // The crater: a cake for the end of the world, on an island in the lava
        k.Disc(0f, 0f, 9.3f, 9.3f, "orange", 0.02f, 0f); k.Disc(0f, 0f, 5.1f, 5.1f, "iris_brown", 0.03f, 0f); k.Disc(0f, 0f, 3.4f, 3.4f, "maroon", 0.036f, 0f);
        float[] bridges = { 180f, 60f, 300f };
        for (int i = 0; i < 12; i++) { float a = i * 30f + 15f; if (i % 4 == 1) a += 4f; Vector3 p = Quaternion.Euler(0f, a, 0f) * Vector3.forward * 7.15f; bool free = true; foreach (float w in bridges) free &= Mathf.Abs(Mathf.DeltaAngle(a, w)) > 12f; if (free) k.Put("lava_pool", p.x, p.z, a * 3f, 0.03f, false, 1.08f); }
        for (int i = 0; i < 36; i++)
        {
            float a = i * 10f; bool free = true; foreach (float w in bridges) free &= Mathf.Abs(Mathf.DeltaAngle(a, w)) > 24f; Quaternion q = Quaternion.Euler(0f, a, 0f);
            if (free) k.Collider(q * Vector3.forward * 7.1f + Vector3.up, new Vector3(1.6f, 2f, 3.9f), q, 2);
            bool gate = false; foreach (float w in bridges) gate |= Mathf.Abs(Mathf.DeltaAngle(a, w)) < 11f; if (gate) continue;
            k.Box(q * Vector3.forward * 9.35f + Vector3.up * 0.16f, new Vector3(1.5f, 0.32f + i % 3 * 0.1f, 0.6f), i % 2 == 0 ? "charcoal" : "ink", Quaternion.Euler(i * 17f % 10f - 5f, a + i * 31f % 14f - 7f, 0f)); if (i % 2 == 0) k.Box(q * Vector3.forward * 4.95f + Vector3.up * 0.14f, new Vector3(1.5f, 0.3f, 0.4f), "ink", Quaternion.Euler(0f, a + 5f, i % 4));
        }
        foreach (float w in bridges)
        {
            Quaternion q = Quaternion.Euler(0f, w, 0f); k.Box(q * new Vector3(0f, 0.04f, 7.15f), new Vector3(2.6f, 0.06f, 5f), "steel", q); for (int i = 0; i < 6; i++) k.Box(q * new Vector3(0f, 0.075f, 5.1f + i * 0.82f), new Vector3(2.3f, 0.02f, 0.12f), "charcoal", q);
            foreach (int s in new[] { -1, 1 }) { k.Collider(q * new Vector3(s * 2.05f, 1f, 7.1f), new Vector3(1.5f, 2f, 4.6f), q, 2); k.Box(q * new Vector3(s * 1.28f, 1f, 7.1f), new Vector3(0.1f, 0.1f, 4.6f), "mustard", q); k.Box(q * new Vector3(s * 1.28f, 0.55f, 7.1f), new Vector3(0.06f, 0.06f, 4.6f), "mustard", q); for (int i = 0; i < 3; i++) k.Box(q * new Vector3(s * 1.28f, 0.5f, 4.9f + i * 2.2f), new Vector3(0.12f, 1.05f, 0.12f), "charcoal", q); }
        }
        k.Put("doom_cake", 0f, 0f, 180f, 0f, true, 0.86f); k.Put("rope_post", -2.6f, -2.6f, 45f); k.Put("rope_post", 2.6f, -2.6f, -45f); k.Stand("pedestal", 3.6f, 1.6f, 66f, 0.96f, 0.62f, 0f, false, 1f, I("Cake")); k.Stand("pedestal", -3.6f, 1.6f, -66f, 0.96f, 0.62f, 0f, false, 1f, I("Cake"));
        foreach (Vector3 l in new[] { new Vector3(-7f, 2.4f, -2.6f), new Vector3(7f, 2.4f, -2.6f), new Vector3(0f, 2.4f, 7.2f) }) k.Lamp(l.x, l.y, l.z, 24f, 13f, lava, false);
        foreach (Vector3 p in new[] { new Vector3(-11.4f, -4.2f, 80f), new Vector3(11.4f, -4.4f, -80f), new Vector3(-4.6f, 11.8f, 170f), new Vector3(4.4f, 11.9f, 190f), new Vector3(-6.2f, -11.4f, 30f), new Vector3(11.8f, 4.4f, -100f) }) k.Put("lava_rock", p.x, p.y, p.z, 0f, true, 0.62f);
        k.Fort(-11.8f, 4f, 80f); k.Fort(6.6f, -11.2f, 150f); k.Hide(0f, 12f, 2.6f, 1.4f, false); k.Put("barrel_red", 0.9f, 12.9f); k.Put("barrel_red", -0.9f, 12.8f); k.Put("crate", 1.7f, 11.8f, 14f); k.Put("crate", -1.7f, 11.8f, -10f);

        // The sea cave where the boats come in
        TrainStationPoly(k, 0.018f, "iris_brown", null, G(-13f, -30.8f), G(13f, -30.8f), G(13f, -21.6f), G(-13f, -21.6f)); TrainStationPoly(k, 5.2f, null, "charcoal", G(-13.4f, -32.4f), G(13.4f, -32.4f), G(13.4f, -21.4f), G(-13.4f, -21.4f));
        k.Ground(-7f, -30.8f, 7f, -26f, "wood_dark", 0.03f); for (int i = 0; i < 12; i++) k.Ground(-7f + i * 1.17f, -30.8f, -6.94f + i * 1.17f, -26f, "ink", 0.036f); for (int i = 0; i < 5; i++) k.Box(new Vector3(-7f + i * 3.5f, 0.3f, -30.9f), new Vector3(0.3f, 1.1f, 0.3f), "wood");
        k.Put("speedboat", -4f, -33.2f, 90f, -0.1f, false); k.Put("canoe", 5.4f, -32.2f, 86f, 0f, false); k.Fort(-9.4f, -23.4f, 180f); k.Fort(9.6f, -28.8f, 0f); k.Hide(-3.4f, -23.6f, 1.6f, 1.3f, false); k.Put("crate", -4.9f, -23.4f, 5f); k.Put("barrel_blue", -2f, -23.6f); k.Put("container_orange", 8.4f, -23.4f, 90f, 0f, true, 0.8f); k.Put("board_wanted", -10f, -22.24f, 180f, 2.2f, false, 0.7f); k.Put("lava_rock", -11f, -29.6f, 20f, 0f, true, 0.8f); k.Lamp(0f, 4.6f, -25.6f, 9f, 13f, warm);
        foreach (int s in new[] { -1, 1 }) k.Box(new Vector3(s * 2.6f, 2.2f, -22.26f), new Vector3(0.9f, 2.6f, 0.05f), "red_dark"); k.Put("crunch_sign", 0f, -22.3f, 180f, 4f, false, 0.55f);

        // Two rock corridors, for people who do not like front doors
        TrainStationPoly(k, 0.016f, "brown", null, G(-25.4f, -28f), G(-13f, -28.6f), G(-13f, -21.6f), G(-26.4f, -22f)); TrainStationPoly(k, 4.4f, null, "charcoal", G(-25.4f, -28f), G(-13f, -28.6f), G(-13f, -21.6f), G(-26.4f, -22f)); TrainStationPoly(k, 0.016f, "brown", null, G(13f, -28.8f), G(25.4f, -28.4f), G(26.8f, -21.8f), G(13f, -21.6f)); TrainStationPoly(k, 4.4f, null, "charcoal", G(13f, -28.8f), G(25.4f, -28.4f), G(26.8f, -21.8f), G(13f, -21.6f));
        k.Put("lava_rock", -17f, -27f, 5f, 0f, true, 0.6f); k.Put("stock_bags", -22.8f, -26.6f, 180f, 0f, true, 0.8f); k.Hide(-24f, -24.6f, 1.4f, 1.4f, false); k.Put("barrel_red", -24.6f, -23.2f); k.Put("mine_cart", -16f, -23f, 90f); k.Hide(17.6f, -26.9f, 1.8f, 1.2f, false); k.Put("mine_cart", 17.6f, -25.6f, 6f); k.Put("tyres", 24f, -26.8f); k.Put("moving_boxes", 23.6f, -23f, 10f); k.Lamp(-19f, 3.6f, -25f, 4f, 8f, lava); k.Lamp(19f, 3.6f, -25f, 4f, 8f, lava);

        // The hall behind the blast door: a reception, because even villains get post
        TrainStationPoly(k, 0.02f, "maroon", null, G(-14f, -21.6f), G(14f, -21.6f), G(14f, -14f), G(-14f, -14f)); TrainStationPoly(k, 4.4f, null, "charcoal", G(-14f, -21.6f), G(14f, -21.6f), G(14f, -14f), G(-14f, -14f)); k.Ground(-1.6f, -21f, 1.6f, -9.4f, "red", 0.028f);
        k.Counter(5f, -18f, -90f, 3f, 0.8f, 1.05f, "red_dark", "gold", false, I("Donuts"), I("Candy")); k.Hide(6.5f, -18f, 1.5f, 2.6f, false); k.Put("sofa", -7f, -20.4f, 0f); k.Put("coffee_table", -7f, -18.8f, 0f); k.Put("plant", -5f, -20.6f); k.Put("board_camera", 9.8f, -21.04f, 0f, 2.9f, false, 0.6f); k.Put("cork_board", -4.6f, -14.56f, 180f, 2f, false, 0.7f); k.Coats(-12.6f, -15.4f, 90f); k.Coats(12.2f, -20.4f, 0f); foreach (int s in new[] { -1, 1 }) { k.Put("column", s * 3.4f, -15.4f, 0f, 0f, true, 1.1f); k.Put("lava_rock", s * 12.4f, s < 0 ? -20.4f : -15.2f, s * 40f, 0f, true, 0.45f); } k.Lamp(0f, 4.2f, -18f, 9f, 13f, warm);

        // Henchmen canteen
        Vector2[] canteen = { G(-30f, -19f), G(-26.4f, -22f), G(-14f, -21.6f), G(-14f, -6f), G(-32f, -7f) }; TrainStationPoly(k, 0.02f, "tile_a", null, canteen); TrainStationPoly(k, 4.4f, null, "charcoal", canteen);
        k.Stand("banquet", -23.4f, -16.6f, 90f, 0.79f, 3.2f, 0.36f, true, 1.1f, I("Cake"), I("Noodles"), I("Donuts")); k.Stand("banquet", -19f, -13.4f, 90f, 0.79f, 3.2f, 0.36f, true, 1.1f, I("Noodles"), I("Pizza"), I("Soda")); foreach (Vector3 c in new[] { new Vector3(-25f, -17.6f, 90f), new Vector3(-25f, -15.8f, 80f), new Vector3(-21.8f, -17.4f, -95f), new Vector3(-20.6f, -12.4f, 90f), new Vector3(-20.6f, -14.4f, 100f) }) k.Put("stool", c.x, c.y, c.z);
        k.Put("kitchen", -28.8f, -11.4f, 80f); k.Counter(-26.8f, -11.2f, 90f, 3.2f, 0.7f, 1.05f, "red_dark", "steel", false, I("Cake"), I("Pie")); k.Hide(-27.8f, -13.8f, 1.4f, 1.4f, false); k.Put("fridge_home", -30f, -9f, 90f); k.Put("vending", -15.2f, -12.6f, -90f); k.Put("arcade", -15.1f, -8.8f, -90f); k.Put("booth", -28f, -18.6f, 30f, 0f, true, 0.9f); k.Fort(-18f, -8.6f, 180f); k.Coats(-15.6f, -15.4f, -90f); k.Put("board_pizza", -27f, -7.28f, 183f, 2.9f, false, 0.6f); k.Put("popcorn_machine", -22f, -7.6f, 180f); k.Lamp(-24f, 4.2f, -14f, 9f, 12f, warm); k.Lamp(-17f, 4.2f, -10.6f, 6f, 9f, warm);

        // Sharks. With lasers. One pool each side of the catwalk
        Vector2[] sharks = { G(-32f, -7f), G(-14f, -6f), G(-14f, 8.4f), G(-33f, 10f), G(-34.4f, 2f) }; TrainStationPoly(k, 0.02f, "steel", null, sharks); TrainStationPoly(k, 4.4f, null, "charcoal", sharks); k.Water(-31.4f, -3.2f, -25.4f, 6f, 0.05f); k.Water(-22.8f, -3.2f, -17.6f, 6f, 0.05f);
        foreach (Vector4 e in new[] { new Vector4(-31.4f, -3.2f, -25.4f, 6f), new Vector4(-22.8f, -3.2f, -17.6f, 6f) }) { float mx = (e.x + e.z) / 2f, mz = (e.y + e.w) / 2f, wx = e.z - e.x, wz = e.w - e.y; foreach (int s in new[] { -1, 1 }) { k.Box(new Vector3(mx, 0.11f, mz + s * wz / 2f), new Vector3(wx + 0.4f, 0.22f, 0.4f), "mustard"); k.Box(new Vector3(mx + s * wx / 2f, 0.11f, mz), new Vector3(0.4f, 0.22f, wz), "mustard"); for (int i = 0; i < 5; i++) k.Box(new Vector3(mx + (i - 2) * wx / 5f, 0.225f, mz + s * wz / 2f), new Vector3(0.4f, 0.02f, 0.42f), "ink"); } }
        k.Put("laser_shark", -28.8f, 0.6f, 25f, -0.5f, false); k.Put("laser_shark", -26.9f, 3.8f, 160f, -0.55f, false); k.Put("laser_shark", -20.4f, 1.6f, -40f, -0.5f, false); k.Put("lifeguard", -24.1f, 7.6f, 180f, 0f, true, 0.8f); k.Fort(-19.4f, 7.3f, 180f); k.Put("ice_chest", -30.6f, 8.2f, 160f); k.Hide(-32.4f, 7f, 1.3f, 1.4f, false); k.Stand("office_desk", -16f, -4.6f, 0f, 0.75f, 0.62f, 0.2f, false, 1f, I("Fish"), I("Laptop")); k.Coats(-29.4f, -5.2f, 0f); k.Put("canoe", -22.6f, -5.4f, 86f, 0f, true, 0.7f); k.Put("board_wanted", -14.56f, 7f, -90f, 2.2f, false, 0.5f); k.Lamp(-28.4f, 3.8f, 1.6f, 9f, 10f, pool); k.Lamp(-20f, 3.8f, 1.6f, 9f, 10f, pool);

        // Doctor Crunch at home: dining room, trophies and a very good oven
        Vector2[] home = { G(14f, -6f), G(32f, -7f), G(34.6f, 1f), G(33.6f, 9f), G(14f, 7.4f) }; TrainStationPoly(k, 0.02f, "wood_dark", null, home); TrainStationPoly(k, 4.4f, null, "maroon", home); k.Put("rug", 22f, 0.4f, 0f, 0.02f, false, 1.5f);
        k.Stand("banquet", 22f, 0.4f, 90f, 0.79f, 3.2f, 0.36f, true, 1.1f, I("Cake"), I("Cupcake"), I("Cookies")); k.Put("chair_red", 22f, 3.2f, 180f); k.Put("chair_red", 22f, -2.6f, 0f); k.Put("kitchen", 32.4f, -2.6f, -108f); k.Counter(30f, -2.2f, -108f, 3f, 0.8f, 0.95f, "maroon", "gold", false, I("Cake")); k.Hide(31.3f, 2.2f, 1.4f, 1.4f, false); k.Stand("office_desk", 31.6f, 6.6f, 200f, 0.75f, 0.62f, 0.2f, false, 1f, I("Console"), I("Laptop")); k.Put("sofa", 28.6f, 5.6f, 190f); k.Coats(17f, 5.6f, 0f); k.Put("bookshelf", 18.8f, -5.3f, 0f); k.Put("wardrobe", 21.2f, -5.2f, 0f); k.Put("dino", 17f, -2.8f, 90f, 0f, true, 0.5f); k.Put("arcade", 20.4f, 6.8f, 180f); k.Put("lamp_floor", 27f, 6.6f); k.Put("plant", 15.6f, -4.6f); k.Put("crunch_sign", 29.4f, 8.02f, 184f, 3.2f, false, 0.6f); k.Put("kitty_grey", 27.4f, 4f, 40f, 0f, false); k.Lamp(20f, 4.2f, 0f, 9f, 11f, warm); k.Lamp(29.4f, 4.2f, 1.6f, 9f, 11f, warm);

        // Bunks and the strongroom
        Vector2[] bunks = { G(14f, -21.6f), G(26.8f, -21.8f), G(30.6f, -17f), G(32f, -7f), G(14f, -6f) }; TrainStationPoly(k, 0.02f, "denim", null, bunks); TrainStationPoly(k, 4.4f, null, "charcoal", bunks);
        for (int i = 0; i < 4; i++) { float x = 16f + i * 2.5f; if (i == 3) x = 30.2f; k.Put("bed", x, i == 3 ? -9.4f : -8.2f, 180f); if (i < 2) k.Put("wardrobe", x + 1.25f, -7.2f, 180f, 0f, true, 0.7f); } k.Hide(17.3f, -9f, 0.9f, 1.5f, false); k.Hide(19.8f, -9f, 0.9f, 1.5f, false); k.Coats(16f, -14.6f, 90f); k.Table("table_plain", 20f, -13.4f, 30f, true, I("Console"), I("Crisps")); k.Put("lounger", 23.6f, -12f, -40f); k.Put("bicycle", 16f, -20.2f, 80f);
        k.Wall(23.4f, -21.2f, 23.4f, -16f, 3.6f, "steel", "gold", false, PlaceKit.Window(0.8f, 2.4f, 1.1f, 2.2f)); k.Wall(23.4f, -16f, 30.2f, -16f, 3.6f, "gold", "steel", false, PlaceKit.Door(1.4f, 3f, 2.4f), PlaceKit.Window(4f, 6f, 1.1f, 2.2f)); k.Ground(23.4f, -21.2f, 28f, -16f, "gold", 0.03f); k.Put("desk", 25.4f, -20.4f, 0f, 0f, true, 0.9f); BagPickup bag = k.Bag(25.4f, 0.9f, -20.4f); k.Put("pedestal", 28.4f, -17.6f); k.Put("golden_donut", 28.4f, -17.6f, 0f, 0.96f, false); k.Lamp(25.6f, 3.3f, -18.4f, 5f, 7f, warm); k.Lamp(20f, 4.2f, -12f, 7f, 11f, villain);

        // Laser workshop
        Vector2[] workshop = { G(14f, 7.4f), G(33.6f, 9f), G(35f, 18f), G(33f, 27.6f), G(14f, 27.4f) }; TrainStationPoly(k, 0.02f, "grey", null, workshop); TrainStationPoly(k, 4.4f, null, "charcoal", workshop); k.Disc(25.4f, 18f, 3.4f, 3.4f, "mustard", 0.026f, 0f); k.Disc(25.4f, 18f, 3.1f, 3.1f, "charcoal", 0.030f, 0f);
        k.Put("laser_cannon", 25.4f, 18f, 60f); k.Box(new Vector3(30f, 1.7f, 20.7f), new Vector3(0.05f, 0.05f, 6.6f), "red", Quaternion.Euler(0f, 60f, 0f)); k.Put("vat", 32.4f, 22.2f, 20f, 0f, true, 0.8f); k.Table("table_farm", 21f, 25.8f, 180f, false, I("Laptop"), I("Radio")); k.Counter(17f, 18.6f, 90f, 3.4f, 0.8f, 0.92f, "red_dark", "steel", true, I("Laptop"), I("Headphones")); k.Rack(29f, 11.4f, 4f, I("Laptop"), I("Radio"), I("Console")); k.Fort(20f, 11.4f, 180f); k.Fort(29.6f, 25.4f, 180f); k.Coats(15.8f, 22f, 90f); k.Put("pipes", 30f, 26.96f, 180f, 0f, false); k.Put("forklift", 19.6f, 21.8f, 40f); k.Put("barrel_blue", 33f, 12f); k.Put("barrel_red", 33f, 13f); k.Hide(32f, 14.6f, 1.4f, 1.6f, false); k.Lamp(20f, 4.2f, 17f, 9f, 12f, villain); k.Lamp(29f, 4.2f, 17f, 9f, 12f, C(1f, 0.36f, 0.36f));

        // Control room, with the best view in the volcano
        Vector2[] control = { G(-14f, 14f), G(14f, 14f), G(14f, 27.4f), G(-14f, 27.4f) }; TrainStationPoly(k, 0.02f, "navy_dark", null, control); TrainStationPoly(k, 4.4f, null, "charcoal", control);
        k.Stand("mission_console", -3.2f, 16f, 0f, 0.78f, 2.6f, 0.26f, false, 1.05f, I("Laptop")); k.Stand("mission_console", 3.2f, 16f, 0f, 0.78f, 2.6f, 0.26f, false, 1.05f, I("Laptop"), I("Soda")); k.Put("mission_console", -8.4f, 21.6f, 90f); k.Stand("mission_console", 8.4f, 21.6f, -90f, 0.78f, 2.6f, 0.26f, false, 1.05f, I("Console"), I("Donuts")); k.Disc(0f, 21.6f, 2.6f, 2.6f, "red", 0.026f, 0f); k.Disc(0f, 21.6f, 2.3f, 2.3f, "ink", 0.030f, 0f); k.Put("chair_red", 0f, 21.6f, 180f, 0f, true, 1.3f); k.Put("kitty_ginger", 0.1f, 21.4f, 180f, 0.6f, false); k.Put("office_chair", -3f, 17.4f, 190f); k.Put("office_chair", 3.4f, 17.5f, 160f); k.Put("office_chair", 6.9f, 21.8f, 80f);
        k.Box(new Vector3(0f, 2.6f, 26.74f), new Vector3(9.4f, 2.8f, 0.14f), "ink"); k.Box(new Vector3(0f, 2.6f, 26.64f), new Vector3(9f, 2.5f, 0.05f), "navy"); foreach (Vector4 m in new[] { new Vector4(-3f, 2.9f, 2f, 1.1f), new Vector4(-2.4f, 2f, 0.9f, 0.9f), new Vector4(0.3f, 3.1f, 1.2f, 0.7f), new Vector4(0.4f, 2.2f, 0.9f, 1.1f), new Vector4(2.6f, 2.9f, 2.2f, 1.2f), new Vector4(3.4f, 1.8f, 0.9f, 0.5f) }) k.Box(new Vector3(-m.x, m.y, 26.6f), new Vector3(m.z, m.w, 0.03f), "leaf", Quaternion.Euler(0f, 0f, m.x * 9f)); foreach (Vector2 t in new[] { G(-2.8f, 3f), G(0.5f, 2.3f), G(2.2f, 2.9f) }) { k.Box(new Vector3(-t.x, t.y, 26.57f), new Vector3(0.7f, 0.08f, 0.03f), "red"); k.Box(new Vector3(-t.x, t.y, 26.57f), new Vector3(0.08f, 0.7f, 0.03f), "red"); }
        k.Hide(-8.4f, 23.8f, 1.5f, 1.3f, false); k.Fort(10f, 18f, -90f); k.Coats(-12.6f, 17.6f, 90f); k.Coats(12.6f, 25.4f, -90f); k.Put("water_cooler", -13f, 24f, 90f); k.Put("copier", 6.2f, 26.2f, 180f); k.Put("bookshelf", -6.6f, 26.6f, 180f); k.Lamp(-6f, 4.2f, 20.6f, 9f, 11f, villain); k.Lamp(6f, 4.2f, 20.6f, 9f, 11f, villain);

        // The engine room: free heat from below
        Vector2[] engine = { G(-33f, 10f), G(-14f, 8.4f), G(-14f, 27.4f), G(-33f, 27.6f), G(-34.6f, 19f) }; TrainStationPoly(k, 0.02f, "olive", null, engine); TrainStationPoly(k, 4.4f, null, "charcoal", engine);
        foreach (Vector2 p in new[] { G(-29f, 15f), G(-29f, 21f) }) k.Put("vat", p.x, p.y, p.y * 40f); k.Disc(-23f, 18f, 2.5f, 2.5f, "orange", 0.028f, 0f); k.Put("lava_pool", -23f, 18f, 40f, 0.03f, false, 1.1f); k.Collider(new Vector3(-23f, 1f, 18f), new Vector3(3.8f, 2f, 3.8f), Quaternion.identity, 2); for (int i = 0; i < 4; i++) { Quaternion q = Quaternion.Euler(0f, i * 90f, 0f); k.Box(new Vector3(-23f, 0.95f, 18f) + q * Vector3.forward * 2.5f, new Vector3(5f, 0.1f, 0.1f), "mustard", q, true); k.Box(new Vector3(-23f, 0.5f, 18f) + q * new Vector3(2.5f, 0f, 2.5f), new Vector3(0.14f, 1f, 0.14f), "charcoal", q, true); }
        foreach (float y in new[] { 3.4f, 3.8f }) k.Box(new Vector3(-26f, y, 18f + (y - 3.6f) * 14f), new Vector3(6f, 0.26f, 0.26f), y > 3.6f ? "red" : "teal"); k.Put("pipes", -21f, 26.9f, 180f, 0f, false); k.Fort(-17f, 20.4f, 90f); k.Fort(-31.6f, 25f, -60f); k.Hide(-32.8f, 18f, 1.4f, 1.8f, false); k.Put("tyres", -15.4f, 25.8f); k.Put("barrel_red", -16.2f, 11f); k.Rack(-19.6f, 11.4f, 0f, I("Radio"), I("Laptop")); k.Put("board_camera", -14.56f, 24f, -90f, 2.4f, false, 0.5f); k.Lamp(-23f, 3f, 18f, 12f, 11f, lava, false); k.Lamp(-30f, 4.2f, 18f, 6f, 9f, toxic);

        // Monorail station behind it all
        Vector2[] rail = { G(-33f, 27.6f), G(35.4f, 28.2f), G(35.4f, 35.2f), G(-4f, 36.2f), G(-31f, 35.4f) }; TrainStationPoly(k, 0.02f, "tile_b", null, rail); TrainStationPoly(k, 4.8f, null, "ink", rail); k.Ground(-31f, 30.6f, 120f, 30.9f, "mustard", 0.03f); k.Ground(35f, 30f, 120f, 34f, "ink", 0.022f);
        for (int i = 0; i < 26; i++) { float x = -29f + i * 5f; k.Box(new Vector3(x, 0.42f, 32.4f), new Vector3(4.9f, 0.36f, 0.5f), "steel", null, i < 13); k.Box(new Vector3(x, 0.12f, 32.4f), new Vector3(0.7f, 0.24f, 0.9f), "charcoal"); }
        foreach (float x in new[] { -24f, 3f, 24f }) { k.Box(new Vector3(x, 4.5f, 31.8f), new Vector3(0.5f, 0.5f, 7.6f), "steel"); k.Box(new Vector3(x + 1f, 4.4f, 31.8f), new Vector3(0.14f, 0.14f, 7.6f), "red"); }
        k.Put("bench", -1f, 28.7f, 0f); k.Put("bin", 0.6f, 28.7f); k.Coats(-26.6f, 29.4f, 0f); k.Fort(21f, 34.4f, 0f); k.Hide(3.4f, 28.9f, 1.8f, 1.2f, false); k.Put("luggage_pile", 5f, 28.8f, 10f); k.Put("vending", 1.7f, 28.6f, 0f); k.Hide(30.4f, 29.2f, 1.6f, 1.3f, false); k.Put("crate", 31.8f, 29.4f, 10f); k.Fort(-8f, 34.6f, 180f); k.Lamp(-16f, 4.4f, 31.6f, 8f, 12f, villain); k.Lamp(14f, 4.4f, 31.6f, 8f, 12f, villain);

        // Nooks where the tunnels meet
        foreach (Vector3 n in new[] { new Vector3(-12.7f, -12.8f, 0f), new Vector3(12.8f, -12.7f, 90f), new Vector3(12.7f, 12.8f, 180f), new Vector3(-12.8f, 12.7f, 270f) }) k.Hide(n.x, n.y, 1.1f, 1.1f, false, n.z);
        foreach (int s in new[] { -1, 1 }) foreach (int t in new[] { -1, 1 }) { TrainStationPoly(k, 0.019f, "iris_brown", null, s * t > 0 ? new[] { G(s * 6f, t * 14f), G(s * 14f, t * 6f), G(s * 14f, t * 14f) } : new[] { G(s * 14f, t * 14f), G(s * 14f, t * 6f), G(s * 6f, t * 14f) }); }
        k.Camera(0f, 4f, -14.8f, 180f); k.Camera(-13.2f, 3.8f, 26.6f, 135f); k.Camera(33.6f, 3.8f, 10.4f, -60f); k.Camera(33f, 3.8f, 2f, 260f); k.Camera(-31f, 3.8f, -8.2f, 135f); k.Camera(23.2f, 3.4f, -15.7f, 0f); k.Camera(12.8f, 4.6f, 5.2f, 235f); k.Camera(-13.3f, 3.9f, -4.8f, -60f);

        // Little volcanoes out at sea
        foreach (Vector4 i in new[] { new Vector4(-52f, -74f, 13f, 9f), new Vector4(40f, -88f, 18f, 14f), new Vector4(76f, -60f, 12f, 7f) }) k.Hill(i.x, i.y, i.z, i.w, "iris_brown"); k.Put("speedboat", -26f, -46f, 60f, -0.1f, false);
        k.Sky(new Rect(-40f, -38f, 81f, 78f), true, false, Weather.EKind.Sunny, Weather.EKind.Fog, Weather.EKind.Breezy, Weather.EKind.Storm);
        Getaway pod = k.Vehicle("mono_pod", -13f, 32.4f, 90f, new Vector3(0f, 3.9f, -6.6f), "Escape pod", "Doctor Crunch keeps an escape pod on the monorail, at the very back.", 0f, 0f, 0f, false, 16f);
        End(k, "VolcanoLair", pod, k.Point("Checkout", 5.9f, -20f, -90f), k.Point("Exit", -3f, -28.6f, 0f), bag, k.Area(0f, -11.2f, 8f, 1.6f), k.Area(0f, 4.2f, 3f, 0.8f), k.Area(0f, -17.6f, 5f, 4f), k.Area(-22f, -10.4f, 5f, 2f), k.Area(-24.1f, 1f, 1.6f, 9f), k.Area(26f, 2f, 3f, 4f), k.Area(22f, -16f, 2f, 3f), k.Area(24f, 23f, 8f, 2f), k.Area(0f, 18.8f, 8f, 1.6f), k.Area(-21f, 23.6f, 6f, 2f), k.Area(2f, 30f, 40f, 1f), k.Area(0f, -25f, 8f, 3f));
    }
}
