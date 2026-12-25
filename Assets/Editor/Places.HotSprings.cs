using UnityEngine;

public static partial class Places
{
    /// <summary>A Japanese wall from a to b: planks below, glowing paper windows, plaster on top. Gaps are doorways in metres from a, with a cloth of the given colour hung in them.</summary>
    private static void HotSpringsWall(PlaceKit k, string cloth, float ax, float az, float bx, float bz, params Vector2[] gaps)
    {
        Vector3 a = new Vector3(ax, 0f, az), d = new Vector3(bx - ax, 0f, bz - az); float length = d.magnitude, at = 0f; d /= length; Quaternion q = Quaternion.Euler(0f, Mathf.Atan2(-d.z, d.x) * Mathf.Rad2Deg, 0f);
        void B(float u, float y, float sx, float sy, float sz, string color, float side = 0f) => k.Box(a + d * u + Vector3.up * y + q * new Vector3(0f, 0f, side), new Vector3(sx, sy, sz), color, q);
        void Piece(float from, float to)
        {
            float w = to - from; if (w < 0.1f) return; float mid = (from + to) / 2f; int n = Mathf.Max(1, Mathf.RoundToInt(w / 1.7f)); float step = w / n;
            k.Collider(a + d * mid + Vector3.up * 1.5f, new Vector3(w, 3f, 0.2f), q); B(mid, 0.36f, w, 0.72f, 0.12f, "wood"); B(mid, 0.76f, w, 0.10f, 0.20f, "wood_dark"); B(mid, 0.06f, w, 0.12f, 0.20f, "wood_dark");
            for (int i = 0; i < n; i++)
            {
                float u = from + (i + 0.5f) * step; B(u, 1.52f, step - 0.1f, 1.44f, 0.05f, (i * 7 + (int)(ax * 3f + az * 5f) & 7) == 3 ? "straw" : "cream"); int bars = step > 1.2f ? 3 : 1;
                for (int j = 1; j <= bars; j++) B(u - step / 2f + step * j / (bars + 1f), 1.52f, 0.045f, 1.44f, 0.09f, "wood_dark"); foreach (float y in new[] { 1.16f, 1.52f, 1.88f }) B(u, y, step - 0.1f, 0.035f, 0.08f, "wood_dark");
            }
            for (int i = 0; i <= n; i++) if (i > 0 && i < n || i == 0 || to > length - 0.2f || i == n) B(from + Mathf.Clamp(i * step, 0.09f, w - 0.09f), 1.5f, 0.18f, 3f, 0.24f, "brown");
        }
        foreach (Vector2 g in gaps)
        {
            Piece(at, g.x); at = g.y; float w = g.y - g.x, mid = (g.x + g.y) / 2f; B(g.x - 0.5f, 1.1f, 0.96f, 2.1f, 0.05f, "straw", 0.17f); B(g.x - 0.5f, 1.1f, 0.05f, 2.1f, 0.07f, "wood_dark", 0.17f); B(g.x - 0.5f, 1.1f, 0.96f, 0.05f, 0.07f, "wood_dark", 0.17f);       // the sliding door, pushed aside
            if (cloth != null) { int n = Mathf.Max(2, Mathf.RoundToInt(w / 0.8f)); for (int i = 0; i < n; i++) { float u = g.x + (i + 0.5f) * w / n; B(u, 1.96f, w / n - 0.05f, 0.5f, 0.03f, cloth); B(u, 1.94f, 0.2f, 0.2f, 0.045f, "cream"); } }
        }
        Piece(at, length); B(length / 2f, 2.29f, length, 0.12f, 0.22f, "wood_dark"); B(length / 2f, 2.66f, length, 0.64f, 0.10f, "cream");
    }

    /// <summary>A deep tiled roof with a ceiling under it, turned up a little at the eaves.</summary>
    private static void HotSpringsRoof(PlaceKit k, float x0, float z0, float x1, float z1, float rise, string dark = "navy_dark", string light = "navy")
    {
        const float height = 3f; Vector3 V(float x, float y, float z) => new Vector3(x, y, z); k.Slab(x0, z0, x1, z1, height, 0.12f, "wood");
        bool along = x1 - x0 >= z1 - z0; float half = (along ? z1 - z0 : x1 - x0) / 2f, len = along ? x1 - x0 : z1 - z0; Quaternion r = Quaternion.Euler(0f, along ? 0f : 90f, 0f); Vector3 o = V((x0 + x1) / 2f, height, (z0 + z1) / 2f);
        for (float u = -len / 2f + 1.5f; u < len / 2f; u += 3f) k.Box(o + r * V(u, -0.09f, 0f), V(0.16f, 0.18f, half * 2f), "wood_dark", r);                 // beams under the ceiling
        float[] w = { half + 1.2f, half * 0.72f, half * 0.38f, 0.02f }, y = { 0.16f, 0.62f + rise * 0.1f, rise * 0.58f, rise };
        foreach (int s in new[] { -1, 1 })
        {
            for (int i = 0; i < 3; i++)
            {
                float l0 = len / 2f + 0.9f - i * 0.25f, l1 = l0 - 0.25f; int n = Mathf.RoundToInt(len / 2.4f);
                for (int j = 0; j < n; j++) { float f0 = -1f + 2f * j / n, f1 = -1f + 2f * (j + 1) / n; Vector3 a = o + r * V(f0 * l0, y[i], s * w[i]), b = o + r * V(f1 * l0, y[i], s * w[i]), c = o + r * V(f1 * l1, y[i + 1], s * w[i + 1]), d = o + r * V(f0 * l1, y[i + 1], s * w[i + 1]); string color = (i + j) % 2 == 0 ? dark : light; if (s < 0) k.Face(color, a, d, c, b); else k.Face(color, b, c, d, a); }
            }
            k.Box(o + r * V(0f, 0.12f, s * (half + 1.16f)), V(len + 1.9f, 0.14f, 0.16f), "black", r); k.Face("wood_dark", s < 0 ? new[] { o + r * V(-len / 2f - 0.9f, 0.1f, -half - 1.2f), o + r * V(len / 2f + 0.9f, 0.1f, -half - 1.2f), o + r * V(len / 2f + 0.9f, 0.13f, -half), o + r * V(-len / 2f - 0.9f, 0.13f, -half) } : new[] { o + r * V(len / 2f + 0.9f, 0.1f, half + 1.2f), o + r * V(-len / 2f - 0.9f, 0.1f, half + 1.2f), o + r * V(-len / 2f - 0.9f, 0.13f, half), o + r * V(len / 2f + 0.9f, 0.13f, half) });
            Vector3 g = r * V(s * (len / 2f + 0.2f), 0f, 0f); k.Face("cream", o + g + r * V(0f, 0.12f, -s * half), o + g + V(0f, rise - 0.2f, 0f), o + g + r * V(0f, 0.12f, s * half)); k.Box(o + g + V(0f, rise * 0.36f, 0f), V(0.14f, rise * 0.72f, 0.2f), "wood_dark", r);
            k.Box(o + r * V(s * (len / 2f + 0.2f), rise + 0.3f, 0f), V(0.34f, 0.7f, 0.5f), "black", r);
        }
        k.Box(o + V(0f, rise + 0.08f, 0f), V(len + 0.6f, 0.3f, 0.4f), "black", r);
    }

    // ---------------------------------------------------------------- the Steaming Lotus Baths: a wooden bath house round a garden, and hot pools in the bamboo under the stars
    public static void HotSprings()
    {
        PlaceKit k = Begin("HotSprings", 0f, -28.6f, 0f);
        Sky("HotSprings", 48f, 140f, C(0.62f, 0.70f, 1f), 0.66f, C(0.33f, 0.37f, 0.56f), C(0.29f, 0.30f, 0.42f), C(0.23f, 0.20f, 0.25f), C(0.02f, 0.03f, 0.11f), C(0.14f, 0.18f, 0.36f), 0.9f, C(0.15f, 0.19f, 0.31f), 26f, 105f);
        k.Ground(-120f, -120f, 120f, 120f, "leaf_dark"); k.Bounds(-34f, -31f, 34f, 33f); Hills(k, "navy", 74f);
        foreach (Vector4 h in new[] { new Vector4(-58f, 82f, 44f, 34f), new Vector4(6f, 108f, 56f, 48f), new Vector4(72f, 84f, 40f, 30f), new Vector4(-98f, 14f, 42f, 28f) }) { k.Hill(h.x, h.y, h.z, h.w, "navy_dark"); k.Hill(h.x, h.y, h.z * 0.36f, h.w * 1.12f, "shirt_blue"); }
        Vector3 V(float x, float y, float z) => new Vector3(x, y, z); Vector2 P(float x, float z) => new Vector2(x, z); Vector2 G(float from, float to) => new Vector2(from, to);
        Color warm = C(1f, 0.76f, 0.44f), red = C(1f, 0.46f, 0.28f), aqua = C(0.45f, 0.95f, 1f); Item sushi = I("Sushi"), noodles = I("Noodles"), eggs = I("Eggs"), fish = I("Fish"), cookies = I("Cookies"), lemonade = I("Lemonade"), ice = I("IceCream"), candy = I("Candy"), honey = I("Honey");
        void Lantern(float x, float y, float z, float power, float range, Color c, float scale = 0.7f) { k.Put("big_lantern", x, z, x * 31f, y, false, scale); k.Lamp(x, y - 1f, z, power, range, c, false); }
        void Tea(float x, float z, float turn, params Item[] items) => k.Stand("spa_tea", x, z, turn, 0.42f, 2.2f, 0.16f, true, 1.1f, items);
        void Steam(float x, float z, float speed = 18f, float y = 0.05f) => k.Steam(x, y, z);
        void Bamboo(float x, float z, float turn, float scale = 1f) => k.Tree("spa_bamboo", x, z, scale);
        // A hot pool: pale stone rim, teal water, darker in the middle, boulders round it with ways in at the given angles
        void Pool(float x, float z, float rx, float rz, float size, params float[] ways)
        {
            k.Disc(x, z, rx + 0.8f, rz + 0.8f, "steel", 0.022f, 0.06f); k.Disc(x, z, rx, rz, "teal", 0.040f, 0.03f); k.Disc(x + 0.2f, z, rx * 0.8f, rz * 0.76f, "iris_blue", 0.052f, 0.06f); k.Disc(x - 0.4f, z + 0.2f, rx * 0.42f, rz * 0.4f, "teal", 0.064f, 0.12f);
            int n = Mathf.RoundToInt((rx + rz) * 3.3f / size / 2.7f); for (int i = 0; i < n; i++) { float t = i * 360f / n; bool open = false; foreach (float w in ways) open |= Mathf.Abs(Mathf.DeltaAngle(t, w)) < 150f / (rx + rz); if (!open) k.Put("jun_rock", x + Mathf.Sin(t * Mathf.Deg2Rad) * (rx + 0.7f), z + Mathf.Cos(t * Mathf.Deg2Rad) * (rz + 0.7f), t + i % 3 * 14f, -0.05f, true, size * (0.85f + i * 3 % 4 * 0.1f)); }
        }

        // ------------------------------------------------ paths outside: big flat stones through the moss
        k.Tiles(-2f, -40f, 2f, -15.1f, 1f, "grey", "steel", 0.016f); k.Path("soil", 2.2f, P(-2f, -19f), P(-24f, -19f), P(-28f, -10f), P(-27f, 4f), P(-28.6f, 14f), P(-26f, 21f)); k.Path("soil", 2.2f, P(2f, -19f), P(20f, -19f), P(22.2f, -14f), P(22f, 9f), P(22f, 19.6f), P(12f, 20f));
        for (int i = 0; i < 40; i++) { float t = i / 40f; bool west = i % 2 == 0; float x = west ? Mathf.Lerp(-27.6f, -28.4f, t) + Mathf.Sin(i) * 0.5f : 22.1f + Mathf.Sin(i) * 0.35f, z = Mathf.Lerp(-15f, 18f, t); k.Disc(x, z, 0.42f, 0.32f, i % 3 == 0 ? "steel" : "grey", 0.03f + i % 4 * 0.001f, 0.1f); }
        k.Ground(-34f, 18.4f, 22.6f, 20.4f, "soil", 0.012f); k.Tiles(-3f, 18.2f, 9.6f, 20.4f, 1f, "wood", "card", 0.022f);

        // ------------------------------------------------ the bath house
        HotSpringsWall(k, "navy", -22f, -15f, 21f, -15f, G(3f, 4.6f), G(20.3f, 23.7f), G(38.4f, 40f)); HotSpringsWall(k, "navy", 21f, -6f, -22f, -6f, G(3.4f, 5f), G(11.4f, 13f), G(19f, 23f), G(29.4f, 31f), G(37.6f, 39.2f));
        HotSpringsWall(k, null, -22f, -6f, -22f, -15f); HotSpringsWall(k, null, 21f, -15f, 21f, -6f); HotSpringsWall(k, "teal", -13f, -15f, -13f, -6f, G(4f, 5.6f)); HotSpringsWall(k, "iris_blue", -5f, -15f, -5f, -6f, G(2.4f, 4f)); HotSpringsWall(k, "red", 5f, -15f, 5f, -6f, G(2.4f, 4f)); HotSpringsWall(k, "teal", 13f, -15f, 13f, -6f, G(5f, 6.6f));
        HotSpringsWall(k, "leaf", -22f, 18f, -22f, -6f, G(8.4f, 10f), G(20f, 21.6f)); HotSpringsWall(k, "leaf", -13f, -6f, -13f, 18f, G(4f, 6f), G(18f, 19.6f)); HotSpringsWall(k, "maroon", -22f, 6f, -13f, 6f, G(5f, 6.6f)); HotSpringsWall(k, "maroon", -13f, 18f, -22f, 18f, G(5.4f, 7f));
        HotSpringsWall(k, "red", -13f, 10f, 5f, 10f, G(5f, 7f), G(13f, 15f)); HotSpringsWall(k, "red", 5f, 10f, 5f, 18f, G(3f, 5f)); HotSpringsWall(k, "red", 5f, 18f, -13f, 18f, G(7.6f, 9.6f));
        HotSpringsWall(k, "teal", 13f, 18f, 13f, -6f, G(3.4f, 5f), G(16.4f, 18.2f)); HotSpringsWall(k, "teal", 21f, -6f, 21f, 18f, G(14f, 15.8f)); HotSpringsWall(k, "teal", 21f, 18f, 13f, 18f, G(3f, 4.8f));
        HotSpringsRoof(k, -22.1f, -15.1f, 21.1f, -5.9f, 3.6f); HotSpringsRoof(k, -22.1f, -5.9f, -12.9f, 18.1f, 3.1f); HotSpringsRoof(k, 12.9f, -5.9f, 21.1f, 18.1f, 2.9f); HotSpringsRoof(k, -12.9f, 9.9f, 5.1f, 18.1f, 2.7f, "red_dark", "maroon");
        // A little tower over the way in, because one roof is never enough
        k.Box(V(0f, 5.9f, -10.5f), V(6f, 3.2f, 5f), "cream"); foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 4; i++) { k.Box(V(-2.25f + i * 1.5f, 6.6f, -10.5f + s * 2.52f), V(1.1f, 1.2f, 0.06f), i % 3 == 0 ? "straw" : "mustard"); k.Box(V(-2.25f + i * 1.5f, 6.6f, -10.5f + s * 2.56f), V(0.06f, 1.2f, 0.06f), "wood_dark"); }
        foreach (int s in new[] { -1, 1 }) { k.Face(s < 0 ? "navy" : "navy_dark", s < 0 ? new[] { V(-4f, 7.4f, -14f), V(-3f, 9.2f, -10.5f), V(3f, 9.2f, -10.5f), V(4f, 7.4f, -14f) } : new[] { V(4f, 7.4f, -7f), V(3f, 9.2f, -10.5f), V(-3f, 9.2f, -10.5f), V(-4f, 7.4f, -7f) }); k.Face("navy", s < 0 ? new[] { V(-4f, 7.4f, -7f), V(-3f, 9.2f, -10.5f), V(-4f, 7.4f, -14f) } : new[] { V(4f, 7.4f, -14f), V(3f, 9.2f, -10.5f), V(4f, 7.4f, -7f) }); } k.Box(V(0f, 9.26f, -10.5f), V(6.6f, 0.3f, 0.4f), "black"); k.Box(V(0f, 7.38f, -10.5f), V(8f, 0.1f, 7f), "wood_dark");
        k.Put("sign_lotus", 0f, -16.5f, 180f, 3.62f, false, 0.85f); foreach (int s in new[] { -1, 1 }) Lantern(s * 2.8f, 3f, -16f, 6f, 8f, red, 0.85f);

        // Floors: straw mats where people sit, planks where they walk, tiles where they drip
        k.Tiles(-4.9f, -14.9f, 4.9f, -6.1f, 1.1f, "wood", "card", 0.026f); foreach (int s in new[] { -1, 1 }) k.Tiles(s < 0 ? -12.9f : 5.1f, -14.9f, s < 0 ? -5.1f : 12.9f, -6.1f, 0.8f, "wood", "leather", 0.026f); k.Tiles(-21.9f, -14.9f, -13.1f, -6.1f, 0.7f, "tile_a", "teal", 0.026f); k.Tiles(13.1f, -14.9f, 20.9f, -6.1f, 0.9f, "grey", "steel", 0.026f);
        void Mats(float x0, float z0, float x1, float z1) { k.Ground(x0, z0, x1, z1, "leaf_dark", 0.024f); int n = Mathf.RoundToInt((x1 - x0) / 1.8f), m = Mathf.RoundToInt((z1 - z0) / 1.8f); float a = (x1 - x0) / n, b = (z1 - z0) / m; for (int i = 0; i < n; i++) for (int j = 0; j < m; j++) for (int h = 0; h < 2; h++) { bool flat = (i + j) % 2 == 0; float u = x0 + i * a + (flat ? 0f : h * a / 2f), v = z0 + j * b + (flat ? h * b / 2f : 0f); k.Ground(u + 0.04f, v + 0.04f, u + (flat ? a : a / 2f) - 0.04f, v + (flat ? b / 2f : b) - 0.04f, (i + j + h) % 5 == 0 ? "tan" : "straw", 0.036f); } }
        Mats(-21.9f, -5.9f, -13.1f, 5.9f); Mats(-21.9f, 6.1f, -13.1f, 17.9f); Mats(-12.9f, 10.1f, 4.9f, 17.9f); k.Tiles(13.1f, -5.9f, 20.9f, 17.9f, 0.8f, "tile_a", "shirt_blue", 0.026f);
        // The verandah round the garden
        k.Tiles(-12.9f, -5.9f, 12.9f, -3.9f, 1f, "wood", "tan", 0.03f); k.Tiles(-12.9f, -3.9f, -10.9f, 9.9f, 1f, "wood", "tan", 0.03f); k.Tiles(10.9f, -3.9f, 12.9f, 18f, 1f, "wood", "tan", 0.03f); k.Tiles(-10.9f, 7.9f, 10.9f, 9.9f, 1f, "wood", "tan", 0.03f); k.Tiles(5.1f, 9.9f, 7.1f, 18f, 1f, "wood", "tan", 0.03f);
        foreach (Vector2 p in new[] { P(-10.9f, -3.9f), P(-5.6f, -3.9f), P(5.6f, -3.9f), P(10.9f, -3.9f), P(-10.9f, 2f), P(-10.9f, 7.9f), P(10.9f, 2f), P(10.9f, 7.9f), P(-3.6f, 7.9f), P(5.6f, 7.9f) }) { k.Box(V(p.x, 1.6f, p.y), V(0.2f, 3.2f, 0.2f), "brown", null, true); k.Box(V(p.x, 0.12f, p.y), V(0.36f, 0.24f, 0.36f), "steel"); }

        // ------------------------------------------------ front garden: a gate, lanterns and two rickshaws waiting for tired feet
        k.Put("torii", 0f, -23f, 0f, 0f, false); foreach (int s in new[] { -1, 1 }) { k.Collider(V(s * 1.95f, 2f, -23f), V(0.5f, 4f, 0.5f), Quaternion.identity); foreach (float z in new[] { -26.4f, -19.9f }) k.Put("stone_lantern", s * 2.9f, z, 180f); k.Lamp(s * 2.9f, 1.6f, -26.4f, 4f, 7f, warm, false); }
        k.Put("rickshaw", 8f, -21.6f, 60f); k.Put("rickshaw", 11f, -22.4f, 75f); k.Put("bench", -6.4f, -16.6f, 180f); k.Put("bench", 6.8f, -16.6f, 180f); k.Put("board_cone", -9.4f, -16.9f, 200f); k.Bush(-7.6f, -24f, 30f, 1.2f); k.Bush(6.4f, -26.6f, 100f, 1.2f); k.Bush(-15.6f, -16.6f, 0f, 1f); k.Bush(12.6f, -16.8f, 0f, 1f); k.Put("lucky_cat", 4.2f, -18.2f, 200f, 0f, true, 0.6f);
        foreach (Vector3 t in new[] { V(-12f, 1f, -23f), V(12.4f, 1f, -28f), V(-13.4f, 0.8f, -28.4f), V(4.6f, 0.8f, -29.6f) }) k.Tree("cherry_tree", t.x, t.z, t.y); k.Fence(-33f, -30.4f, -3f, -30.4f); k.Fence(3f, -30.4f, 21f, -30.4f); k.Camera(-4.6f, 3.2f, -15.7f, 200f);

        // A foot bath for people who only came for the feet, and a noodle cart for everybody else
        k.Tiles(-26.6f, -28.4f, -16.8f, -21.6f, 1.2f, "steel", "grey", 0.014f); Pool(-21.4f, -25f, 2.6f, 1.7f, 0.42f, 0f, 90f, 180f, 270f); Steam(-21.2f, -25f, 15f); k.Put("bench", -21.4f, -21.9f, 180f); k.Put("bench", -26f, -25f, 90f); k.Hide(-21.4f, -25f, 2.6f, 1.8f, true); k.Path("soil", 1.8f, P(-21.4f, -21.4f), P(-21.4f, -19f)); k.Lamp(-24.6f, 1.6f, -28f, 5f, 8f, warm, false); k.Put("stone_lantern", -24.6f, -28.2f, 20f); k.Bush(-30.4f, -26f, 80f, 1.2f);
        k.Tiles(15f, -28.6f, 21.6f, -21f, 1.2f, "grey", "steel", 0.014f); k.Stand("noodle_stall", 18.4f, -25.6f, 0f, 0.98f, 2.2f, 0.3f, false, 1f, noodles, sushi, eggs); k.Path("soil", 1.8f, P(18.4f, -21f), P(18.4f, -19f)); foreach (float x in new[] { 17.2f, 18.4f, 19.6f }) k.Put("stool", x, -23.2f, 0f, 0f, true, 0.8f); k.Hide(21.6f, -26.4f, 1.6f, 1.6f, false); k.Put("barrel_blue", 21.7f, -28.2f); k.Lamp(18.4f, 2.3f, -24.2f, 6f, 8f, red, false);

        // Lobby: shoes off, please
        k.Counter(-2.9f, -9.4f, 90f, 3.6f, 0.9f, 1f, "wood_dark", "wood", false, cookies, candy); k.Put("lucky_cat", -4.2f, -6.9f, 130f, 0f, true, 0.55f); k.Put("spa_lockers", 3.6f, -14.55f, 0f, 0f, true, 0.9f); k.Stand("spa_tea", 3.1f, -8.2f, 90f, 0.42f, 2.2f, 0.16f, true, 1f, eggs, cookies, sushi); k.Put("plant", -4.05f, -14f, 20f); k.Put("reading_table", -2.6f, -13.4f, 0f, 0f, true, 0.6f); k.Put("rug", 0.4f, -11.6f, 0f, 0.032f, false); Lantern(0.4f, 2.95f, -11.8f, 5f, 9f, warm); k.Camera(4.6f, 2.7f, -6.5f, 215f);
        // Changing rooms: blue curtain for people who snore, red curtain for people who say they don't
        foreach (int s in new[] { -1, 1 })
        {
            k.Put("spa_lockers", s * 7.4f, -14.5f, 0f); k.Put("spa_lockers", s * 10.4f, -14.5f, 0f); k.Put("spa_lockers", s * 9f, -10.6f, 90f); k.Put("bench", s * 7.4f, -11.6f, 0f); k.Coats(s * 11.7f, -11.8f, 90f); k.Put("spa_screen", s * 6.8f, -7.4f, s * 24f); k.Hide(s * 6.4f, -6.8f, 1.4f, 1f, true, s * 24f); k.Put("laundry_basket", s * 11.9f, -6.9f, 30f); k.Put("laundry_basket", s * 11.1f, -6.6f, 70f); k.Put("rug", s * 11f, -8.8f, 0f, 0.032f, false, 0.7f); Lantern(s * 9f, 2.95f, -8.4f, 4f, 7f, warm, 0.55f);
        }
        k.Stand("spa_tea", 10.9f, -13.6f, 0f, 0.42f, 0f, 0f, false, 1f, lemonade); k.Put("dressing_table", -12.3f, -8.9f, 90f, 0f, true, 0.8f);
        // Kitchen
        k.Counter(-17.4f, -10.8f, 0f, 4.4f, 1f, 0.95f, "wood_dark", "steel", true, sushi, noodles, fish); k.Put("kitchen", -20.2f, -14.5f, 0f, 0f, true, 0.85f); k.Put("kitchen", -15.2f, -14.5f, 0f, 0f, true, 0.85f); k.Put("fridge_ice", -21.3f, -10.6f, 90f, 0f, true, 0.8f); k.Table("table_plain", -20.9f, -7.6f, 90f, false, noodles, eggs, sushi); k.Put("spice_sacks", -14.1f, -7.1f, -60f, 0f, true, 0.7f); k.Hide(-13.9f, -12.4f, 1f, 1.4f, false); k.Put("barrel_red", -13.6f, -13.8f); Lantern(-17.4f, 2.95f, -10.8f, 6f, 9f, warm, 0.6f);
        // Boiler room: the monkeys pay in firewood
        k.Put("spa_stove", 19.6f, -10.8f, -90f); k.Put("washers", 16.2f, -14.4f, 0f); k.Put("laundry_cart", 14.4f, -7.4f, 40f); k.Rack(16.4f, -10.6f, 90f, eggs, candy, noodles); k.Put("pipes", 20.4f, -7.4f, -90f, 0f, true, 0.6f); k.Hide(19.8f, -13.8f, 1.6f, 1.6f, false); for (int i = 0; i < 9; i++) k.Box(V(20.3f, 0.12f + i / 3 * 0.2f, -13.9f + i % 3 * 0.22f), V(0.9f, 0.18f, 0.18f), i % 2 == 0 ? "wood" : "brown", Quaternion.Euler(0f, 6f * i, 0f)); k.Lamp(18.4f, 1.6f, -10.8f, 8f, 8f, red, false);

        // ------------------------------------------------ tea room, nap room and the hall where the big dinners happen
        Tea(-17.6f, -2.2f, 0f, sushi, cookies, eggs); Tea(-19f, 1.6f, 90f, noodles, honey); Tea(-15.6f, 2.2f, 90f, cookies, sushi); k.Put("spa_screen", -14.6f, -3.8f, -60f); k.Put("spa_screen", -20.4f, 4.6f, 35f); k.Hide(-20.9f, 5.35f, 1.3f, 0.9f, true); k.Put("topiary", -21.2f, -5.2f, 0f, 0f, true, 0.5f); k.Put("stone_lantern", -13.8f, 5.2f, 0f, 0f, true, 0.7f); k.Put("spa_koi_gold", -21.5f, -3.4f, 0f, 1.6f, false, 1.4f); Lantern(-17.5f, 2.95f, 0.2f, 6f, 10f, warm, 0.8f); k.Camera(-13.4f, 2.7f, 5.4f, 220f);
        foreach (float x in new[] { -20.6f, -17.6f, -14.6f }) { k.Box(V(x, 0.12f, 15.2f), V(1.3f, 0.2f, 2.4f), x < -20f ? "navy" : x < -17f ? "maroon" : "leaf", null, true); k.Box(V(x, 0.27f, 16f), V(0.7f, 0.14f, 0.4f), "cream"); k.Box(V(x, 0.25f, 14.7f), V(1.34f, 0.08f, 1.3f), x < -20f ? "shirt_blue" : x < -17f ? "red" : "grass"); } k.Put("spa_screen", -19.1f, 15.4f, 90f); k.Put("pillow_fort", -14.8f, 8.2f, -30f, 0f, false, 0.7f); k.Hide(-14.8f, 8.2f, 1.5f, 1.4f, false, -30f); Tea(-19.2f, 11f, 0f, eggs, ice, noodles); k.Put("plant", -20.95f, 7f, 40f); Lantern(-17.5f, 2.95f, 11.4f, 4f, 9f, red, 0.7f);
        foreach (float x in new[] { -9.4f, -4f, 1.4f }) Tea(x, 14.2f, 90f, x < -5f ? sushi : x < 0f ? noodles : fish, x < -5f ? fish : x < 0f ? sushi : eggs, sushi); k.Box(V(-12.2f, 0.15f, 11.4f), V(1.3f, 0.3f, 2.4f), "wood_dark", null, true); k.Put("spa_screen", -6.7f, 16.6f, 8f); k.Put("spa_screen", -1.4f, 11.4f, 82f); k.Hide(-11.9f, 16.9f, 1.5f, 1.3f, false); k.Put("laundry_basket", -12.4f, 17.4f, 0f); k.Put("moving_boxes", -11.8f, 16.9f, 180f, 0f, false, 0.8f); k.Put("jukebox", -12.2f, 11.4f, 90f, 0.3f, false, 0.7f); foreach (float x in new[] { -7f, 0f }) Lantern(x, 2.95f, 13.8f, 5f, 9f, warm, 0.8f); k.Camera(4.5f, 2.7f, 17.5f, 230f);

        // ------------------------------------------------ the cedar bath hall
        k.Ground(15.2f, -2.4f, 19f, 7.8f, "wood_dark", 0.034f); k.Ground(15.5f, -2.1f, 18.7f, 7.5f, "teal", 0.044f); k.Ground(16.1f, -1.3f, 18.1f, 6.7f, "iris_blue", 0.054f); foreach (int i in new[] { 0, 1, 2 }) k.Disc(16.6f + i % 2 * 0.9f, 0f + i * 2.6f, 0.5f, 0.4f, "teal", 0.062f + i * 0.002f, 0.1f);
        Steam(17f, 1.2f); Steam(17.4f, 5.4f, -14f); k.Hide(17.1f, 2.7f, 2.6f, 3.2f, true); k.Put("pool_duck", 17.4f, -0.8f, 40f, 0.05f, false, 0.5f); k.Put("spa_tub", 14.8f, 12f, 90f); k.Put("spa_tub", 19.4f, 14.4f, -90f); k.Hide(16.6f, 16.8f, 1.3f, 1.2f, false); k.Put("spa_screen", 16.6f, 16f, 0f); Steam(14.8f, 12f, 10f, 0.9f);
        foreach (float z in new[] { -4.4f, -3.2f }) k.Put("stool", 20.3f, z, 0f, 0f, true, 0.7f); k.Stand("spa_tea", 14f, 6.8f, 90f, 0.42f, 2.2f, 0.16f, false, 1.1f, lemonade, eggs); k.Put("laundry_basket", 20.4f, 1f, 0f); for (int i = 0; i < 5; i++) k.Box(V(20.86f, 0.6f, -4.6f + i * 1.2f), V(0.08f, 0.9f, 0.7f), i % 2 == 0 ? "shirt_blue" : "white"); Lantern(17f, 2.95f, -4f, 4f, 7f, warm, 0.6f); k.Lamp(17f, 0.7f, 2.6f, 6f, 8f, aqua, false); Lantern(17f, 2.95f, 12.6f, 5f, 9f, warm, 0.7f); k.Camera(20.6f, 2.7f, 17.5f, 215f);

        // ------------------------------------------------ the garden in the middle: a pond, a red bridge, raked sand and fish that have seen everything
        k.Ground(-10.9f, -3.9f, -5.2f, 7.9f, "cream", 0.016f); for (int i = 0; i < 9; i++) k.Ground(-10.7f, -3.5f + i * 1.28f, -5.4f, -3.4f + i * 1.28f, "tan", 0.026f); foreach (Vector3 r in new[] { V(-8.8f, 0.6f, 4.6f), V(-7f, 0.42f, 5.8f), V(-9.4f, 0.4f, -1.6f) }) { for (int i = 3; i > 0; i--) k.Disc(r.x, r.z, r.y * (1.2f + i * 0.6f), r.y * (1f + i * 0.5f), i % 2 == 0 ? "cream" : "tan", 0.045f - i * 0.004f, 0f); k.Put("jun_rock", r.x, r.z, r.x * 50f, 0f, true, r.y); }
        k.Disc(1f, 2f, 5.6f, 3.9f, "steel", 0.018f, 0.05f); k.Disc(1f, 2f, 5.1f, 3.4f, "teal", 0.030f, 0.05f); k.Disc(1f, 2f, 3.6f, 2.2f, "navy", 0.042f, 0.1f); foreach (int s in new[] { -1, 1 }) { k.Collider(V(1f + s * 2.75f, 1f, 2f), V(3.3f, 3f, 4.6f), Quaternion.identity, 2); k.Collider(V(1f + s * 4.7f, 1f, 2f), V(0.8f, 3f, 2.6f), Quaternion.identity, 2); }
        for (int i = 0; i < 15; i++) k.Box(V(1f, 0.05f, -1.8f + i * 0.545f), V(1.9f, 0.08f, 0.5f), i % 3 == 0 ? "red_dark" : "red"); foreach (int s in new[] { -1, 1 }) { for (int i = 0; i < 4; i++) { k.Box(V(1f + s * 1.02f, 0.5f, -1.7f + i * 2.47f), V(0.16f, 1f, 0.16f), "red_dark"); k.Box(V(1f + s * 1.02f, 1.05f, -1.7f + i * 2.47f), V(0.22f, 0.12f, 0.22f), "gold"); } foreach (float y in new[] { 0.42f, 0.8f }) k.Box(V(1f + s * 1.02f, y, 2f), V(0.08f, 0.08f, 7.4f), "red"); }
        foreach (Vector4 f in new[] { new Vector4(-2f, 1.6f, 30f, 0f), new Vector4(-1.2f, 3.2f, 120f, 1f), new Vector4(3.6f, 1f, 250f, 0f), new Vector4(4.6f, 2.8f, 160f, 1f), new Vector4(-3f, 2.8f, 200f, 0f), new Vector4(2.9f, 3.6f, 80f, 0f) }) k.Put(f.w > 0f ? "spa_koi_gold" : "spa_koi", f.x, f.y, f.z, 0.08f, false, 1.1f); for (int i = 0; i < 6; i++) k.Disc(i < 3 ? -2.8f + i * 0.9f : 3f + (i - 3) * 1f, i % 2 == 0 ? 0.4f : 4.2f, 0.32f, 0.3f, "leaf", 0.056f + i * 0.001f, 0.04f);
        k.Put("spa_spout", 7.6f, 3f, -90f); k.Tree("cherry_tree", 8.2f, -1.4f, 1f); k.Put("stone_lantern", -4.2f, -2.6f, 30f); k.Put("stone_lantern", 5.4f, 6.4f, 200f); k.Lamp(-4.2f, 1.6f, -2.6f, 4f, 7f, warm, false); k.Bush(-4.4f, 6.2f, 10f, 0.9f); k.Bush(8.6f, 5.9f, 80f, 0.8f); k.Put("garden_bench", -8f, -2.9f, 0f, 0f, true, 0.9f); foreach (Vector2 p in new[] { P(-12f, -5f), P(12f, 5.6f), P(-12f, 8.8f), P(6.1f, 9f) }) { if (p.y > 8f) Lantern(p.x, 3.1f, p.y, 4f, 8f, red, 0.5f); else k.Put("big_lantern", p.x, p.y, 0f, 3.1f, false, 0.5f); } k.Bush(9f, 13f, 90f, 1f); k.Put("topiary", 9f, 16.6f, 0f, 0f, true, 0.6f); k.Ground(7.1f, 9.9f, 10.9f, 18f, "grass", 0.018f);

        // ------------------------------------------------ the hot pools in the bamboo
        Pool(1f, 25.4f, 9f, 3.9f, 0.62f, 180f, 270f, 110f, 30f, 326f); foreach (Vector2 p in new[] { P(-4.6f, 25f), P(0.8f, 25.6f), P(5.6f, 24.6f), P(-0.6f, 23.6f) }) Steam(p.x, p.y, p.x < 0f ? 16f : -20f); k.Hide(-4.4f, 25.6f, 3f, 2.6f, true); k.Hide(5.2f, 25.4f, 3f, 2.6f, true); k.Put("spa_macaque", 2f, 27.4f, 180f, 0.02f); k.Put("spa_macaque", 0.4f, 27.9f, 160f, 0.02f, true, 0.7f); k.Put("spa_macaque", -6f, 26.9f, 130f, 0.02f); k.Put("spa_spout", 5.7f, 29.6f, 205f); k.Lamp(-3.6f, 1.2f, 25.4f, 8f, 9f, aqua, false); k.Lamp(5f, 1.2f, 25.4f, 8f, 9f, aqua, false);
        k.Stand("spa_tea", 12.4f, 22.6f, 50f, 0.42f, 2.2f, 0.16f, true, 1f, eggs, ice, sushi); Tea(-10.8f, 22.4f, -20f, eggs, lemonade); k.Put("stone_lantern", 12.4f, 27.6f, 230f); k.Put("lounger", -5f, 19.9f, 90f); k.Put("lounger", 11.6f, 19.3f, 90f); k.Coats(-12.4f, 25.8f, 30f);
        // The Emperor's own puddle: smaller, hotter, and behind a fence with a sign that only a very polite thief would obey
        k.Tiles(-33f, 20.6f, -19f, 32.4f, 1.2f, "steel", "grey", 0.018f); Pool(-27.6f, 26.8f, 3.6f, 3f, 0.55f, 120f, 190f); Steam(-28.4f, 27f, 24f); Steam(-26.4f, 26.4f, -16f); k.Hide(-28.4f, 27f, 2.4f, 2f, true); k.Fence(-19.4f, 32.6f, -19.4f, 26.4f); k.Fence(-19.4f, 22.8f, -19.4f, 20.6f); k.Fence(-33.4f, 20.6f, -29f, 20.6f); k.Fence(-24.4f, 20.6f, -19.4f, 20.6f); k.Put("spa_screen", -21.6f, 30.6f, 40f); k.Put("lucky_cat", -32.4f, 31.4f, 135f, 0f, true, 0.7f); k.Stand("spa_tea", -21.4f, 23f, 90f, 0.42f, 2.2f, 0.16f, true, 1f, sushi, eggs, noodles); k.Put("stone_lantern", -31.8f, 22.4f, 40f); k.Put("stone_lantern", -23.2f, 31.6f, 180f); k.Lamp(-27.6f, 1.2f, 26.8f, 9f, 9f, red, false); k.Lamp(-22.4f, 1.8f, 29f, 5f, 8f, warm, false); k.Camera(-19.8f, 3f, 31.8f, 235f);

        // ------------------------------------------------ west: the bamboo walk
        foreach (Vector4 b in new[] { new Vector4(-31.4f, -14f, 0f, 1f), new Vector4(-32f, -7f, 0f, 1.1f), new Vector4(-31.4f, -1f, 0f, 0.95f), new Vector4(-32f, 6f, 0f, 1.1f), new Vector4(-31.8f, 12f, 0f, 1f), new Vector4(-24.4f, -5f, 0f, 0.8f), new Vector4(-24f, 13f, 0f, 0.75f), new Vector4(-16.6f, 29.6f, 0f, 1f), new Vector4(-12.6f, 31.2f, 0f, 1.1f), new Vector4(-6.6f, 31.8f, 0f, 1f), new Vector4(13.4f, 31f, 0f, 1.1f), new Vector4(18.6f, 28f, 0f, 1f), new Vector4(17f, 22.8f, 0f, 0.8f) }) Bamboo(b.x, b.y, b.z, b.w);
        k.Hide(-31.4f, -10.6f, 2f, 2f, true); k.Hide(-31.6f, 2.6f, 2f, 2f, true); k.Hide(-15f, 27.4f, 2f, 1.8f, true); k.Hide(15.8f, 26f, 2f, 1.8f, true); k.Put("stone_lantern", -25.2f, -9f, 100f); k.Put("stone_lantern", -30.4f, 9.4f, 80f); k.Lamp(-25.2f, 1.6f, -9f, 4f, 8f, warm, false); k.Lamp(-30.4f, 1.6f, 9.4f, 4f, 8f, warm, false); k.Put("washing_line", -24.8f, 3.6f, 90f, -1.9f, false); k.Stand("spa_tea", -30.6f, -17.6f, 20f, 0.42f, 2.2f, 0.16f, true, 1f, noodles, candy); k.Bush(-24f, 16.4f, 90f, 1f); k.Put("garden_barrow", -23.4f, -12.6f, 160f);

        // ------------------------------------------------ east: the river and the raft that brings the shampoo
        k.Ground(23.2f, -120f, 34.6f, 120f, "steel", 0.014f); k.Water(24f, -120f, 34f, 120f); k.Ground(26f, -120f, 32.4f, 120f, "navy", 0.036f); for (int i = 0; i < 18; i++) { k.Disc(27f + i * 7 % 5, -52f + i * 6.7f, 0.26f, 1.7f, "shirt_blue", 0.045f + i % 3 * 0.002f, 0.1f); if (i % 2 == 0) k.Put("jun_rock", 36f + i % 3, -46f + i * 6f, i * 80f, 0f, false, 0.8f); }
        for (int i = 0; i < 9; i++) k.Box(V(23.3f, 0.05f, 6.2f + i * 0.62f), V(1.9f, 0.08f, 0.56f), i % 3 == 0 ? "wood_dark" : "wood"); foreach (float z in new[] { 5.6f, 12.2f }) { k.Box(V(24.2f, 0.6f, z), V(0.24f, 1.4f, 0.24f), "wood_dark", null, true); k.Box(V(24.2f, 1.34f, z), V(0.3f, 0.12f, 0.3f), "red"); } k.Put("stone_lantern", 22.8f, 13.6f, -90f); k.Lamp(22.8f, 1.7f, 13.2f, 6f, 9f, warm, false); k.Bush(22.9f, 0.6f, 90f, 0.7f); k.Bush(22.6f, -9f, 90f, 0.8f); k.Put("crate", 22.6f, 4.4f, 12f); k.Fort(20.2f, 23.6f, 200f); k.Camera(21.5f, 2.8f, 4f, 100f);
        k.Forest(26, 0f, 0f, 40f, 40f, -95f, 24f, "pine", "cypress", "pine", "cherry_tree"); k.Forest(10, 0f, 0f, 44f, 38f, 158f, 250f, "pine", "cypress"); foreach (float z in new[] { 46f, 58f, 70f }) { k.Put("stone_lantern", 22f, z, 90f, 0f, false); }
        k.Wild(301, 70, -33f, -30f, 23f, -16f, "grass_tall", "flowers", "grass_tall"); k.Wild(302, 40, -33.4f, -16f, -22.4f, 20f, "grass_tall", "grass_tall", "flowers"); k.Wild(303, 30, -19f, 20.6f, 22f, 32.6f, "grass_tall", "flowers"); k.Lawn(-34f, -30.6f, 23f, -15.4f, 0.18f, "leaf", "leaf_dark"); k.Lawn(-34f, -15f, -22.4f, 20f, 0.18f, "leaf", "leaf_dark"); k.Lawn(-19f, 20.6f, 23f, 33f, 0.18f, "leaf", "leaf_dark");
        k.Sky(new Rect(-34f, -31f, 68f, 64f), true, false, Weather.EKind.Fog, Weather.EKind.Sunny, Weather.EKind.Breezy, Weather.EKind.Rain, Weather.EKind.Snow);
        Getaway raft = k.Vehicle("spa_raft", 25.5f, 9f, 0f, V(0f, 3.2f, -6f), "Drift off", "The shampoo raft is tied up at the landing behind the cedar bath hall. The river does the rest.", 0f, 0f, 0f, true, 8f);
        BagPickup bag = k.Bag(-20.9f, 0.99f, 1.9f);
        End(k, "HotSprings", raft, k.Point("Checkout", -1.4f, -9.4f, -90f), k.Point("Exit", 0f, -29f, 180f), bag, k.Area(0f, -18f, 3f, 2f), k.Area(1f, -11.4f, 2f, 2f), k.Area(-9f, -8f, 3f, 1f), k.Area(9f, -8f, 3f, 1f), k.Area(-17.6f, -8.4f, 4f, 1f), k.Area(-17.4f, 0f, 2f, 1.6f), k.Area(-17f, 9f, 3f, 1f), k.Area(-6.8f, 12.6f, 1f, 2f), k.Area(0f, -4.9f, 8f, 1f), k.Area(4f, 8.9f, 5f, 1f), k.Area(14.4f, 1f, 1f, 3f), k.Area(17f, 9.4f, 3f, 1f), k.Area(0f, 19.4f, 6f, 1f), k.Area(-8f, 21.4f, 1.4f, 1f), k.Area(22f, 6f, 1f, 4f), k.Area(-23f, 25f, 1.4f, 1f), k.Area(-27.6f, -4f, 1f, 3f), k.Area(12f, -19.4f, 4f, 1f), k.Area(18.4f, -22f, 2f, 0.6f), k.Area(-21.4f, -21f, 3f, 0.8f));
    }
}
