using UnityEngine;

public static partial class Places
{
    /// <summary>The roof of a round building made with SpaceCentreRound: three rings of plates, the last one of glass if wanted.</summary>
    private static void MoonBaseDome(PlaceKit k, float x, float z, float radius, int n, float height, string plateA, string plateB, string inside, bool glass)
    {
        Vector3 P(int i, int ring) { float a = (i - 0.5f) * 2f * Mathf.PI / n, r = radius * (ring == 0 ? 1.05f : ring == 1 ? 0.84f : ring == 2 ? 0.48f : 0f), y = height + radius * (ring == 0 ? -0.02f : ring == 1 ? 0.30f : ring == 2 ? 0.52f : 0.60f); return new Vector3(x + Mathf.Sin(a) * r, y, z - Mathf.Cos(a) * r); }
        for (int i = 0; i < n; i++)
        {
            for (int r = 0; r < 3; r++)
            {
                bool clear = glass && r > 0; Vector3 a = P(i, r), b = P(i, r + 1), c = P(i + 1, r + 1), d = P(i + 1, r), low = Vector3.up * -0.14f;
                if (r < 2) { k.Face(clear ? null : (i + r) % 2 == 0 ? plateA : plateB, a, b, c, d); k.Face(clear ? null : inside, d + low, c + low, b + low, a + low); } else { k.Face(clear ? null : (i + r) % 2 == 0 ? plateA : plateB, a, b, d); k.Face(clear ? null : inside, d + low, b + low, a + low); }
                Vector3 along = b - a; float flat = new Vector2(along.x, along.z).magnitude; k.Box((a + b) / 2f, new Vector3(0.2f, 0.2f, along.magnitude + 0.1f), "steel", Quaternion.Euler(-Mathf.Atan2(along.y, flat) * Mathf.Rad2Deg, Mathf.Atan2(along.x, along.z) * Mathf.Rad2Deg, 0f));
            }
        }
        k.Box(new Vector3(x, height + radius * 0.60f + 0.3f, z), new Vector3(0.7f, 0.6f, 0.7f), plateB); k.Box(new Vector3(x, height + radius * 0.60f + 1.3f, z), new Vector3(0.08f, 1.6f, 0.08f), "steel"); k.Box(new Vector3(x, height + radius * 0.60f + 2.1f, z), new Vector3(0.22f, 0.22f, 0.22f), "red");
        k.Collider(new Vector3(x, height + radius * 0.3f, z), new Vector3(radius * 1.4f, 0.1f, radius * 1.4f), Quaternion.identity);
        var floor = new Vector2[n]; for (int i = 0; i < n; i++) { Vector3 p = P(i, 0); floor[i] = new Vector2(x + (p.x - x) / 1.05f, z + (p.z - z) / 1.05f); } TrainStationPoly(k, 0.02f, "tile_b", null, floor);
    }

    /// <summary>A passage 3 m wide along X or Z with an arched roof. Gaps are for the wall on the south or east side, then for the other one.</summary>
    private static void MoonBaseTube(PlaceKit k, float x0, float z0, float x1, float z1, PlaceKit.Gap[] first, PlaceKit.Gap[] second)
    {
        bool alongX = x1 - x0 > z1 - z0; Vector3 a = new Vector3((alongX ? x0 : (x0 + x1) / 2f), 0f, (alongX ? (z0 + z1) / 2f : z0)), d = alongX ? Vector3.right : Vector3.forward, s = alongX ? Vector3.forward : Vector3.left; float length = alongX ? x1 - x0 : z1 - z0;
        Vector3 p = a - s * 1.5f, q = p + d * length; k.Wall(p.x, p.z, q.x, q.z, 2.6f, "white", "steel", false, first); p = a + s * 1.5f; q = p + d * length; k.Wall(q.x, q.z, p.x, p.z, 2.6f, "white", "steel", false, second);
        Vector2[] arch = { new Vector2(-1.72f, 2.5f), new Vector2(-1.1f, 3.15f), new Vector2(0f, 3.4f), new Vector2(1.1f, 3.15f), new Vector2(1.72f, 2.5f) }; Vector3 At(int i, float t, float grow) => a + d * t + s * (arch[i].x * (1f + grow)) + Vector3.up * (arch[i].y + grow * 2f);
        for (int i = 0; i < 4; i++) { string color = i == 1 || i == 2 ? "white" : "shirt_blue"; k.Face(color, At(i, 0f, 0f), At(i + 1, 0f, 0f), At(i + 1, length, 0f), At(i, length, 0f)); k.Face("white", At(i, length, -0.03f), At(i + 1, length, -0.03f), At(i + 1, 0f, -0.03f), At(i, 0f, -0.03f)); }
        for (float t = 0.2f; t < length; t += (length - 0.4f) / 3f) for (int i = 0; i < 4; i++) { Vector3 u = At(i, t, 0.03f), v = At(i + 1, t, 0.03f), w = v - u; k.Box((u + v) / 2f, new Vector3(0.24f, 0.12f, w.magnitude + 0.06f), "orange", Quaternion.LookRotation(w)); }
        k.Collider(a + d * length / 2f + Vector3.up * 2.9f, alongX ? new Vector3(length, 0.1f, 3f) : new Vector3(3f, 0.1f, length), Quaternion.identity); k.Ground(x0, z0, x1, z1, "grey", 0.018f); if (alongX) k.Ground(x0, z0 + 1.3f, x1, z1 - 1.3f, "orange", 0.026f); else k.Ground(x0 + 1.3f, z0, x1 - 1.3f, z1, "orange", 0.026f);
    }

    /// <summary>A crater: a raised ring of dust. With solid it can be hidden behind, and gates (degrees from north) are the ways in.</summary>
    private static void MoonBaseCrater(PlaceKit k, float x, float z, float radius, float rim, bool solid, params float[] gates)
    {
        const int n = 20; k.Disc(x, z, radius * 0.86f, radius * 0.86f, "steel", 0.012f, 0.02f); k.Disc(x, z, radius * 0.55f, radius * 0.55f, "grey", 0.016f, 0.05f);
        bool Open(int i) { foreach (float g in gates) if (Mathf.Abs(Mathf.Repeat((i + 0.5f) * 360f / n - g + 180f, 360f) - 180f) < Mathf.Max(18.5f, 110f / radius)) return true; return false; }
        Vector3 P(int i, int ring) { float a = i * 360f / n, r = radius * (ring == 0 ? 0.84f : ring == 1 ? 1f : 1.26f) * (1f + 0.03f * Mathf.Sin(i % n * 2.7f + x)); return new Vector3(x, ring == 1 ? rim * (0.85f + 0.2f * Mathf.Sin(i % n * 1.9f)) : 0f, z) + Quaternion.Euler(0f, a, 0f) * Vector3.forward * r; }
        for (int i = 0; i < n; i++)
        {
            if (Open(i)) continue; Vector3 a = P(i, 0), b = P(i, 1), c = P(i, 2), a1 = P(i + 1, 0), b1 = P(i + 1, 1), c1 = P(i + 1, 2); k.Face("steel", c1, b1, b, c); k.Face("grey", a, b, b1, a1);
            if (Open((i + n - 1) % n)) k.Face("grey", c, b, a); if (Open((i + 1) % n)) k.Face("grey", a1, b1, c1);
            if (solid) k.Collider((b + b1) / 2f + Vector3.up * (0.5f - (b.y + b1.y) / 2f), new Vector3((b1 - b).magnitude + 0.1f, 1f, radius * 0.26f), Quaternion.Euler(0f, (i + 0.5f) * 360f / n, 0f));
        }
    }

    /// <summary>Boulders on three sides of a hiding place, open towards turn + 180.</summary>
    private static void MoonBaseRocks(PlaceKit k, float x, float z, float turn)
    {
        Quaternion q = Quaternion.Euler(0f, turn, 0f); int i = 0;
        foreach (Vector3 p in new[] { new Vector3(-1.25f, 0.95f, 0.1f), new Vector3(1.25f, 0.8f, 0f), new Vector3(0.1f, 1.25f, 1.2f) }) { Vector3 at = new Vector3(x, p.y * 0.4f, z) + q * new Vector3(p.x, 0f, p.z); float s = 1.05f + p.y * 0.25f; Quaternion tilt = Quaternion.Euler(17f + i * 9f, turn + 35f + i * 50f, 11f - i * 8f); k.Box(at, new Vector3(s, p.y * 1.1f, s * 0.9f), "steel", tilt); k.Box(at + Vector3.up * 0.1f, new Vector3(s * 0.8f, p.y * 1.05f, s * 1.05f), "grey", Quaternion.Euler(-14f, turn + i * 70f, 20f)); k.Collider(at, new Vector3(1.05f, 1.6f, 1.05f), q); i++; }
        k.Hide(x, z, 1.35f, 1.35f, false, turn);
    }

    // ---------------------------------------------------------------- the moon, which really is made of cheese
    public static void MoonBase()
    {
        PlaceKit k = Begin("MoonBase", 1.4f, -31f, 0f);
        Sky("MoonBase", 32f, 128f, C(1f, 0.98f, 0.93f), 1.15f, C(0.24f, 0.27f, 0.38f), C(0.25f, 0.27f, 0.34f), C(0.24f, 0.24f, 0.25f), C(0.002f, 0.003f, 0.012f), C(0.01f, 0.014f, 0.04f), 1f, C(0.01f, 0.014f, 0.04f), 210f, 620f);
        Color cold = C(0.76f, 0.90f, 1f), warm = C(1f, 0.80f, 0.52f), grow = C(0.90f, 0.52f, 1f), gold = C(1f, 0.82f, 0.34f), alarm = C(1f, 0.40f, 0.30f);
        k.Ground(-140f, -140f, 140f, 140f, "grey"); k.Bounds(-36f, -34f, 36f, 38f); const float h = 3.5f; var shut = new PlaceKit.Gap[0];
        PlaceKit.Gap[] Way(float l, float half = 0.95f) => new[] { PlaceKit.Door(l / 2f - half, l / 2f + half, 2.4f) };
        PlaceKit.Gap[] Pane(float l) => new[] { PlaceKit.Window(0.6f, l - 0.6f, 0.8f, 2.7f) };

        // The hub in the middle, with the first cheese ever found up here
        SpaceCentreRound(k, 0f, 0f, 8f, 8, h, "white", "white", (i, l) => i % 2 == 0 ? Way(l, 1.1f) : Pane(l)); MoonBaseDome(k, 0f, 0f, 8f, 8, h, "white", "steel", "white", true);
        k.Disc(0f, 0f, 5.6f, 5.6f, "orange", 0.026f, 0f); k.Disc(0f, 0f, 5.3f, 5.3f, "white", 0.030f, 0f); k.Disc(0f, 0f, 2f, 2f, "navy", 0.034f, 0f);
        k.Stand("pedestal", 0f, 0f, 180f, 0.96f, 0.62f, 0f, false, 1f, I("MoonCheese")); foreach (int s in new[] { -1, 1 }) foreach (int t in new[] { -1, 1 }) k.Put("rope_post", s * 1.5f, t * 1.5f, s * t * 45f);
        k.Stand("mission_console", -3.7f, 3.7f, 135f, 0.78f, 2.6f, 0.26f, false, 1.05f, I("Laptop"), I("Cookies")); k.Hide(-4.75f, 4.75f, 2f, 0.9f, false, 135f); k.Put("office_chair", -2.2f, 2.9f, 310f); k.Put("mission_console", 3.7f, 3.7f, 225f); k.Hide(4.75f, 4.75f, 2f, 0.9f, false, 225f); k.Put("sofa", 4.5f, -4.5f, -45f); k.Put("plant", 6f, -3f); k.Coats(-4.2f, -4.2f, 45f); k.Put("space_suit", -3.3f, -5.9f, 30f); k.Put("space_suit", -6f, -3.1f, 60f); k.Put("water_cooler", 3f, -6.3f, 0f);
        k.Lamp(-3.4f, 3.4f, 0f, 9f, 11f, cold, false); k.Lamp(3.4f, 3.4f, 0f, 9f, 11f, cold, false); k.Put("sign_brie", 0f, -12.7f, 180f, 3.6f, false, 0.8f);

        // Tubes. Every one has a way out to the dust as well
        PlaceKit.Gap[] windows = { PlaceKit.Window(0.8f, 2.8f, 0.9f, 2.1f), PlaceKit.Window(4.6f, 6.6f, 0.9f, 2.1f) }, hatch = { PlaceKit.Window(0.6f, 2.2f, 0.9f, 2.1f), PlaceKit.Door(3.1f, 4.8f, 2.3f) };
        MoonBaseTube(k, -1.5f, -12.6f, 1.5f, -7.39f, shut, shut); MoonBaseTube(k, -15.61f, -1.5f, -7.39f, 1.5f, windows, hatch); MoonBaseTube(k, 7.39f, -1.5f, 15.07f, 1.5f, hatch, windows); MoonBaseTube(k, -1.5f, 7.39f, 1.5f, 15.39f, hatch, windows); MoonBaseTube(k, 20.5f, 6.93f, 23.5f, 15f, windows, hatch);
        k.Lamp(0f, 2.9f, -10f, 4f, 7f, cold, false); k.Lamp(-11.5f, 2.9f, 0f, 4f, 7f, cold, false); k.Lamp(11.2f, 2.9f, 0f, 4f, 7f, cold, false); k.Lamp(0f, 2.9f, 11.4f, 4f, 7f, gold, false); k.Lamp(22f, 2.9f, 11f, 4f, 7f, cold, false);

        // Hydroponics: salad for people who are tired of cheese
        SpaceCentreRound(k, -23f, 0f, 8f, 8, h, "white", "white", (i, l) => i == 6 ? Pane(l) : i % 2 == 0 ? Way(l) : Pane(l)); MoonBaseDome(k, -23f, 0f, 8f, 8, h, "white", "leaf", "white", true); k.Disc(-23f, 0f, 7.1f, 7.1f, "leaf_dark", 0.024f, 0f); k.Disc(-23f, 0f, 6.8f, 6.8f, "tile_b", 0.028f, 0f);
        foreach (float x in new[] { -27.4f, -24.9f, -21.1f, -18.6f }) foreach (float z in new[] { -2.6f, 2.6f }) k.Put("hydro_rack", x, z, x < -23f ? 90f : -90f);
        k.Hide(-26.2f, 2.8f, 1.2f, 1.8f, false); k.Hide(-19.8f, -2.8f, 1.2f, 1.8f, false); k.Counter(-23f, 0f, 0f, 1.8f, 0.9f, 0.9f, "leaf", "white", true, I("MoonCheese"), I("Honey")); k.Put("vat", -28.6f, 0f, 90f, 0f, true, 0.55f); k.Put("produce", -25.4f, -5.8f, 25f, 0f, true, 0.7f); k.Put("stock_bags", -20.2f, 5.9f, 205f, 0f, true, 0.6f); k.Lamp(-26.2f, 3.4f, 0f, 9f, 10f, grow, false); k.Lamp(-19.8f, 3.4f, 0f, 9f, 10f, grow, false);

        // Living dome: bunks, a canteen and one very homesick robot
        SpaceCentreRound(k, 22f, 0f, 7.5f, 8, h, "white", "cream", (i, l) => i == 2 ? Pane(l) : i % 2 == 0 ? Way(l) : Pane(l)); MoonBaseDome(k, 22f, 0f, 7.5f, 8, h, "white", "mustard", "cream", false); k.Disc(22f, 0f, 6.6f, 6.6f, "denim", 0.024f, 0f); k.Put("rug", 22f, 0f, 20f, 0.03f, false, 1.2f);
        k.Stand("banquet", 22f, 0f, 90f, 0.79f, 3.2f, 0.36f, true, 1.1f, I("Cookies"), I("MoonCheese"), I("Noodles")); k.Put("stool", 20.6f, -0.9f); k.Put("stool", 20.7f, 0.8f); k.Put("stool", 23.4f, 0.3f); k.Put("kitchen", 26.5f, -4.3f, -45f, 0f, true, 0.85f); k.Put("bed", 25.8f, 3.3f, -90f); k.Put("bed", 25.8f, 0.9f, -90f); k.Hide(26.4f, 2.1f, 1.5f, 0.8f, false); k.Coats(18.3f, 3.7f, 135f); k.Table("table_plain", 17.9f, -4.1f, 45f, false, I("ToyRobot"), I("Cookies")); k.Put("arcade", 24.8f, 5f, 210f); k.Put("vending", 19.4f, -5.8f, 22f); k.Lamp(20f, 4.2f, 0f, 9f, 10f, warm, false); k.Lamp(24.6f, 4.2f, 0f, 8f, 9f, warm, false);

        // The cheese mine: yellow walls, big holes and a smell
        SpaceCentreRound(k, 0f, 23f, 8f, 10, 4.2f, "mustard", "gold", (i, l) => i == 0 || i == 3 || i == 7 ? Way(l) : shut); MoonBaseDome(k, 0f, 23f, 8f, 10, 4.2f, "mustard", "gold", "mustard", false); k.Disc(0f, 23f, 7.5f, 7.5f, "gold", 0.026f, 0f);
        for (int i = 0; i < 10; i++) for (int j = 0; j < 3; j++) { if (i == 0 || i == 3 || i == 7) continue; Quaternion q = Quaternion.Euler(0f, 180f - i * 36f, 0f); foreach (int s in new[] { -1, 1 }) { float w = 0.55f + (i * 3 + j * 5) % 4 * 0.18f; Vector3 at = new Vector3(0f, 0.8f + j * 1.15f, 23f) + q * new Vector3((j - 1) * 1.45f + (i % 3 - 1) * 0.2f, 0f, 7.61f + s * 0.15f); k.Box(at, new Vector3(w, w * 0.62f, 0.08f), "iris_brown", q); k.Box(at, new Vector3(w * 0.62f, w, 0.085f), "iris_brown", q); } }
        foreach (Vector3 c in new[] { new Vector3(-3.6f, 26.7f, 20f), new Vector3(3.9f, 19.5f, 200f), new Vector3(3f, 26.9f, -30f) }) k.Put("cheese_rock", c.x, c.y, c.z); k.Hide(-5.6f, 19.2f, 1.4f, 1.4f, false); k.Put("cheese_rock", -3.8f, 18.4f, 100f, 0f, true, 0.6f); k.Hide(5.4f, 26.9f, 1.2f, 1.2f, false);
        k.Table("table_farm", -0.4f, 28.6f, 180f, false, I("MoonCheese"), I("MoonCheese")); k.Counter(-2.6f, 23.6f, 90f, 2.6f, 0.9f, 0.9f, "wood", "mustard", true, I("MoonCheese"), I("Cheese")); k.Rack(2.8f, 23f, 90f, I("MoonCheese"), I("Cheese"), I("Crisps")); k.Put("mine_cart", 0.2f, 20f, 90f); foreach (float x in new[] { -0.4f, 0.4f }) k.Box(new Vector3(x, 0.06f, 20.6f), new Vector3(0.08f, 0.1f, 5.6f), "steel"); for (int i = 0; i < 7; i++) k.Box(new Vector3(0f, 0.03f, 18.2f + i * 0.8f), new Vector3(1.3f, 0.05f, 0.2f), "wood_dark"); k.Lamp(-3f, 4f, 21f, 8f, 10f, gold); k.Lamp(3f, 4f, 25.6f, 8f, 10f, gold);

        // Rover garage: half a barrel on its side
        k.Wall(14f, 15f, 30f, 15f, 3f, "white", "steel", false, PlaceKit.Window(1.4f, 5f, 1f, 2.3f), PlaceKit.Door(7.05f, 8.95f, 2.4f), PlaceKit.Window(11f, 14.6f, 1f, 2.3f)); k.Wall(30f, 15f, 30f, 27f, 3f, "white", "steel", false, PlaceKit.Door(7f, 8.8f, 2.4f)); k.Wall(30f, 27f, 14f, 27f, 3f, "white", "steel", false, PlaceKit.Window(2f, 6f, 1f, 2.3f), PlaceKit.Window(10f, 14f, 1f, 2.3f)); k.Wall(14f, 27f, 14f, 15f, 3f, "orange", "steel", false, PlaceKit.Door(4f, 8.4f, 2.8f)); k.Ground(14f, 15f, 30f, 27f, "charcoal", 0.02f);
        for (int i = 0; i < 8; i++)
        {
            Vector3 V(int j, float x, float grow) { float a = Mathf.PI * j / 8f; return new Vector3(x, 2.95f + Mathf.Sin(a) * (3.2f + grow), 21f - Mathf.Cos(a) * (6.2f + grow)); }
            k.Face(i % 2 == 0 ? "white" : "steel", V(i, 13.7f, 0.1f), V(i + 1, 13.7f, 0.1f), V(i + 1, 30.3f, 0.1f), V(i, 30.3f, 0.1f)); k.Face("steel", V(i, 30.3f, 0f), V(i + 1, 30.3f, 0f), V(i + 1, 13.7f, 0f), V(i, 13.7f, 0f)); foreach (float x in new[] { 13.95f, 30.05f }) { Vector3 mid = new Vector3(x, 2.95f, 21f); k.Face("orange", mid, V(i + 1, x, 0f), V(i, x, 0f)); k.Face("orange", V(i, x, 0f), V(i + 1, x, 0f), mid); }
        }
        k.Collider(new Vector3(22f, 4.4f, 21f), new Vector3(16f, 0.1f, 12f), Quaternion.identity); for (int i = 0; i < 6; i++) k.Ground(14.2f + i * 0.9f, 18.5f, 14.6f + i * 0.9f, 18.7f, "mustard", 0.026f);
        k.Put("moon_rover", 24.6f, 23.6f, 60f); k.Put("moon_rover", 19.4f, 18f, 90f, 0f, true, 0.9f); k.Rack(18.6f, 24.5f, 0f, I("MoonCheese"), I("ToyRobot"), I("Radio")); k.Counter(28.9f, 18.4f, -90f, 3f, 0.8f, 0.92f, "red_dark", "steel", false, I("ToyRobot"), I("Laptop")); k.Fort(26.6f, 16.9f, 180f); k.Hide(22.4f, 25.8f, 1.5f, 1.4f, false); k.Put("tyres", 23.5f, 26.2f); k.Put("tyres", 21.3f, 26.2f); k.Put("barrel_blue", 29.2f, 26f); k.Coats(15.4f, 25.6f, 90f); k.Lamp(18.6f, 4.2f, 21f, 9f, 12f, cold, false); k.Lamp(26f, 4.2f, 21f, 9f, 12f, cold, false);

        // The commander's dome, where the bag of the last visitor was put away, and the gift shop that nobody visits
        SpaceCentreRound(k, -16f, -19f, 5.8f, 8, h, "shirt_blue", "white", (i, l) => i == 2 || i == 4 ? Way(l) : i % 2 == 1 ? Pane(l) : shut); MoonBaseDome(k, -16f, -19f, 5.8f, 8, h, "shirt_blue", "white", "white", false);
        k.Put("desk", -16.4f, -20.6f, 0f); BagPickup bag = k.Bag(-16.4f, 1f, -20.6f); k.Put("office_chair", -16.2f, -22.2f, 10f); k.Stand("office_desk", -20.4f, -19f, 90f, 0.75f, 0.62f, 0.2f, false, 1f, I("Laptop"), I("ToyRobot")); k.Coats(-19.2f, -16.2f, 135f); k.Put("bookshelf", -12.8f, -22.2f, -45f); k.Put("lamp_floor", -19f, -22f); k.Put("space_suit", -13f, -16f, 225f); k.Lamp(-16f, 4f, -18.4f, 8f, 9f, warm, false);
        SpaceCentreRound(k, 16f, -19f, 5.8f, 8, h, "orange", "white", (i, l) => i == 6 || i == 4 ? Way(l) : i % 2 == 1 ? Pane(l) : shut); MoonBaseDome(k, 16f, -19f, 5.8f, 8, h, "orange", "white", "white", false);
        k.LowShelf(16.4f, -19f, 90f, I("ToyRobot"), I("Cookies"), I("Teddy"), I("Marshmallows")); k.Counter(19.8f, -19f, -90f, 2.6f, 0.8f, 1.05f, "navy", "white", false, I("Cookies"), I("MoonCheese")); k.Hide(13.4f, -22f, 1.4f, 1.3f, false); k.Put("display", 15.2f, -22.9f, 10f, 0f, true, 0.7f); k.Put("moving_boxes", 12f, -21f, 70f, 0f, true, 0.8f); k.Coats(18.8f, -16.4f, 225f); k.Lamp(16f, 4f, -19f, 8f, 9f, warm, false);

        // The saucer's crater and smaller ones, some deep enough to lie in
        MoonBaseCrater(k, -22f, 25f, 7.4f, 1f, true, 126f, 180f, 306f); MoonBaseCrater(k, 31f, -10f, 3f, 0.9f, true, 270f, 0f); k.Hide(31.4f, -10.4f, 2f, 2f, false); MoonBaseCrater(k, -31.4f, -12f, 3f, 0.9f, true, 90f, 200f); k.Hide(-31.8f, -11.8f, 2f, 2f, false); MoonBaseCrater(k, 8.4f, 33f, 3f, 0.9f, true, 180f, 90f); k.Hide(8.2f, 33.5f, 2f, 2f, false); MoonBaseCrater(k, 0f, -21f, 3f, 0.9f, true, 126f, 306f); k.Hide(0f, -21f, 2f, 2f, false);
        foreach (Vector3 c in new[] { new Vector3(-8f, -27f, 1.6f), new Vector3(10f, -9f, 1.8f), new Vector3(-9f, 8f, 1.5f), new Vector3(11f, 8.4f, 1.6f), new Vector3(28f, -27f, 2f), new Vector3(-30f, 12f, 1.7f), new Vector3(33f, 32f, 1.6f) }) MoonBaseCrater(k, c.x, c.y, c.z, 0.16f, false);
        foreach (Vector4 c in new[] { new Vector4(-62f, -40f, 13f, 2.6f), new Vector4(58f, -52f, 16f, 3f), new Vector4(70f, 44f, 14f, 2.8f), new Vector4(-20f, 78f, 18f, 3.4f), new Vector4(10f, -70f, 12f, 2.4f) }) MoonBaseCrater(k, c.x, c.y, c.z, c.w, false);
        foreach (Vector3 p in new[] { new Vector3(-26f, -27f, 20f), new Vector3(9f, -25.6f, 150f), new Vector3(27.6f, -18.6f, -60f), new Vector3(-7.4f, -14f, 90f), new Vector3(8.4f, -15f, -90f), new Vector3(-11.6f, 6.6f, 200f), new Vector3(9.6f, 11.8f, 40f), new Vector3(-32.6f, 9.4f, -90f), new Vector3(33.4f, 8.6f, 90f), new Vector3(-10.4f, 18.4f, 120f), new Vector3(22f, 33f, 0f), new Vector3(-8.6f, 33.4f, 0f), new Vector3(-32.4f, 33f, -45f), new Vector3(-24.6f, -13f, 180f), new Vector3(33f, 21.4f, 90f), new Vector3(10.6f, 26.4f, 0f), new Vector3(-14f, -29.4f, 160f), new Vector3(18f, -29.6f, 200f), new Vector3(-32.8f, 22f, -90f), new Vector3(33f, -22.4f, 90f) }) MoonBaseRocks(k, p.x, p.y, p.z);
        // Solar panels, a dish, a parked lander, a flag and a very slow game of golf
        for (int i = 0; i < 4; i++) { Vector3 p = new Vector3(24f + i * 2.9f, 0f, -31f); k.Box(p + Vector3.up * 0.7f, new Vector3(0.16f, 1.4f, 0.16f), "steel", null, true); k.Box(p + Vector3.up * 1.6f, new Vector3(2.6f, 0.08f, 1.9f), "navy", Quaternion.Euler(-32f, 0f, 0f), true); for (int j = -1; j < 2; j++) k.Box(p + Vector3.up * 1.6f + Quaternion.Euler(-32f, 0f, 0f) * new Vector3(j * 0.85f, 0.05f, 0f), new Vector3(0.74f, 0.02f, 1.7f), "iris_blue", Quaternion.Euler(-32f, 0f, 0f)); }
        k.Put("moon_dish", -31f, -22f, 40f, 0f, true, 1.1f); k.Put("moon_dish", 32f, 14f, 250f, 0f, true, 0.8f); k.Put("space_capsule", -7f, -20.6f, 160f); k.Put("moon_rover", 7.4f, -20.4f, 30f); k.Put("container_orange", 9f, 17.4f, 80f, 0f, true, 0.7f); k.Put("cooler", -5f, -30f, 20f); k.Put("lounger", -5.8f, -31.4f, 60f); k.Put("beach_umbrella", -7f, -31.6f, 0f, 0f, false); k.Put("kitty_grey", 5f, -28.4f, 210f, 0f, false);
        k.Box(new Vector3(4.6f, 2f, -30.4f), new Vector3(0.1f, 4f, 0.1f), "white", null, true); k.Box(new Vector3(5.5f, 3.4f, -30.4f), new Vector3(1.7f, 1.1f, 0.05f), "red"); k.Box(new Vector3(5.5f, 3.4f, -30.4f), new Vector3(0.7f, 0.42f, 0.07f), "mustard"); k.Box(new Vector3(33f, 0.9f, -3f), new Vector3(0.05f, 1.8f, 0.05f), "white"); k.Box(new Vector3(33.3f, 1.6f, -3f), new Vector3(0.6f, 0.4f, 0.03f), "red"); k.Disc(33f, -3f, 0.2f, 0.2f, "ink", 0.02f, 0f);
        for (int i = 0; i < 34; i++) { float t = i / 33f, side = i % 2 == 0 ? 0.16f : -0.16f; k.Box(new Vector3(1.4f - 1.4f * t + side + (i > 11 && i < 25 ? 3.8f * Mathf.Sin((i - 11) / 14f * Mathf.PI) : 0f), 0.012f, -31.6f + 18f * t), new Vector3(0.16f, 0.02f, 0.34f), "steel", Quaternion.Euler(0f, i * 23f % 16f - 8f, 0f)); }
        foreach (float s in new[] { -0.8f, 0.8f }) k.Ground(6f, 20.9f + s, 14f, 21.1f + s, "steel", 0.008f);
        foreach (Vector3 l in new[] { new Vector3(-26.4f, 18.2f, 0f), new Vector3(-15.4f, 28.4f, 0f), new Vector3(-8.6f, -10f, 0f), new Vector3(12.4f, -11.4f, 0f) }) { k.Box(new Vector3(l.x, 1.3f, l.y), new Vector3(0.16f, 2.6f, 0.16f), "orange", null, true); k.Box(new Vector3(l.x, 2.7f, l.y), new Vector3(0.4f, 0.3f, 0.4f), "white"); k.Lamp(l.x, 3f, l.y, 9f, 11f, l.y > 0f ? alarm : cold, false); }
        k.Fence(-35.6f, -33.6f, -35.6f, 37.6f, "barrier", 4.6f); k.Fence(35.6f, -33.6f, 35.6f, 37.6f, "barrier", 4.6f); k.Fence(-35.6f, 37.6f, 35.6f, 37.6f, "barrier", 4.6f);
        k.Camera(6.2f, 3.1f, -1.8f, 270f); k.Camera(-16.4f, 3.1f, 1.9f, 250f); k.Camera(28f, 3.1f, -1.4f, 285f); k.Camera(-1.6f, 3.6f, 15.9f, 0f); k.Camera(29.6f, 2.8f, 26.5f, 225f); k.Camera(-11f, 3.1f, -17.6f, 235f); k.Camera(-13.8f, 2.9f, 28.4f, 250f);
        k.Put("earth_globe", 70f, 190f, 30f, 62f, false, 4.2f);

        k.Sky(new Rect(-40f, -38f, 80f, 80f), true, false, Weather.EKind.Space);
        Getaway saucer = k.Vehicle("moon_saucer", -22f, 25f, 160f, new Vector3(0f, 3.6f, -7.4f), "Beam me home", "Somebody parked a flying saucer in the big crater, far left at the back.", 0f, 10f, 0f, false, 0f);
        BoxCollider body = saucer.GetComponent<BoxCollider>(); body.center = new Vector3(0f, 1.3f, 0f); body.size = new Vector3(3.6f, 2.6f, 3.6f);        // the rim is above your head
        End(k, "MoonBase", saucer, k.Point("Checkout", 17.9f, -18.4f, 90f), k.Point("Exit", -3f, -29.4f, 0f), bag, k.Area(0f, -3.6f, 6f, 2f), k.Area(0f, 5f, 4f, 2f), k.Area(-23f, 5f, 4f, 1.4f), k.Area(-23f, -5f, 4f, 1.4f), k.Area(22f, -4.4f, 4f, 1.4f), k.Area(0f, 25.4f, 3f, 2f), k.Area(22f, 20.6f, 6f, 1.4f), k.Area(-15.6f, -17.4f, 4f, 1.6f), k.Area(-22f, 18f, 5f, 1.6f), k.Area(-11.4f, 29f, 3f, 6f), k.Area(0f, -15.4f, 12f, 2f), k.Area(27f, 31f, 8f, 3f), k.Area(29f, -14.6f, 5f, 2f));
    }
}
