using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- the lighthouse on its rock, with a wire for the brave
    public static void Lighthouse()
    {
        PlaceKit k = Begin("Lighthouse", 1f, -29f, 0f);
        Sky("Lighthouse", 34f, 150f, C(0.60f, 0.70f, 0.96f), 0.42f, C(0.18f, 0.22f, 0.36f), C(0.16f, 0.20f, 0.31f), C(0.10f, 0.12f, 0.18f), C(0.03f, 0.05f, 0.13f), C(0.13f, 0.18f, 0.28f), 0.5f, C(0.14f, 0.18f, 0.26f), 14f, 92f);
        const float sea = -9f;
        Color amber = C(1f, 0.70f, 0.38f), cold = C(0.72f, 0.86f, 1f);
        Vector2[] cliff =
        {
            new Vector2(-14f, -32f), new Vector2(-20f, -24f), new Vector2(-27f, -14f), new Vector2(-25f, -4f), new Vector2(-28f, 6f), new Vector2(-22f, 14f), new Vector2(-13f, 17f), new Vector2(-9f, 25f), new Vector2(0f, 29f),
            new Vector2(8f, 26f), new Vector2(11f, 18f), new Vector2(20f, 15f), new Vector2(28f, 8f), new Vector2(24f, -3f), new Vector2(28f, -12f), new Vector2(21f, -22f), new Vector2(15f, -32f),
        };
        k.Ground(-170f, -32f, 170f, 170f, "navy", sea); k.Ground(-170f, -170f, 170f, -32f, "grass"); k.Bounds(-30f, -31.6f, 30f, 30f);
        Vector3 P(Vector2 p, float y) => new Vector3(p.x, y, p.y);
        for (int i = 0; i + 1 < cliff.Length; i++)
        {
            Vector2 a = cliff[i], b = cliff[i + 1], along = (b - a).normalized, sea2 = new Vector2(-along.y, along.x); float length = (b - a).magnitude;
            k.Face("grass", new Vector3(0f, 0f, -4f), P(a, 0f), P(b, 0f));
            k.Face("steel", P(b, -1.2f), P(b, 0f), P(a, 0f), P(a, -1.2f)); k.Face(i % 2 == 0 ? "grey" : "steel", P(b + sea2 * 1.2f, sea), P(b, -1.2f), P(a, -1.2f), P(a + sea2 * 1.2f, sea));
            k.Collider(P((a + b) / 2f - sea2 * 0.25f, 1.5f), new Vector3(0.3f, 5f, length + 0.3f), Quaternion.LookRotation(new Vector3(along.x, 0f, along.y)), 2);
            int n = Mathf.RoundToInt(length / 2.6f);
            for (int j = 0; j < n; j++) { Vector2 p = Vector2.Lerp(a, b, (j + 0.5f) / n) - sea2 * 0.45f; k.Box(P(p, 0.45f), new Vector3(0.14f, 0.9f, 0.14f), "white", Quaternion.Euler(0f, j * 20f, j * 7 % 5 * 2f - 4f)); k.Box(P(p, 0.86f), new Vector3(0.16f, 0.1f, 0.16f), "red"); }
            for (int j = 0; j < 2; j++) { Vector2 p = Vector2.Lerp(a, b, 0.3f + j * 0.45f) + sea2 * (1.4f + j); k.Put("cove_rock", p.x, p.y, i * 77f + j * 130f, sea - 0.7f - j, false, 1.4f + (i + j) % 3 * 0.5f); }
        }
        k.Face("grass", new Vector3(0f, 0f, -4f), new Vector3(15f, 0f, -32f), new Vector3(-14f, 0f, -32f));
        foreach (int s in new[] { -1, 1 }) { float x = s < 0 ? -14f : 15f; k.Face("grey", s < 0 ? new Vector3(x, sea, -32f) : new Vector3(170f, sea, -32f), s < 0 ? new Vector3(x, 0f, -32f) : new Vector3(170f, 0f, -32f), s < 0 ? new Vector3(-170f, 0f, -32f) : new Vector3(x, 0f, -32f), s < 0 ? new Vector3(-170f, sea, -32f) : new Vector3(x, sea, -32f)); }
        for (int i = 0; i < 40; i++) { float a = i * 2.4f, r = 36f + i * 17 % 60; k.Box(new Vector3(Mathf.Sin(a) * r, sea + 0.04f, 18f + Mathf.Abs(Mathf.Cos(a)) * r), new Vector3(2.5f + i % 4 * 1.2f, 0.04f, 0.2f), "steel"); }
        k.Path("tan", 2.4f, new Vector2(1f, -40f), new Vector2(0.6f, -24f), new Vector2(-2.4f, -14f), new Vector2(0.4f, -3f), new Vector2(0f, 12.4f));
        k.Path("tan", 1.8f, new Vector2(-2.4f, -14f), new Vector2(-9.4f, -8f), new Vector2(-12f, -6.4f)); k.Path("tan", 1.8f, new Vector2(0.4f, -3f), new Vector2(8f, -5f), new Vector2(12.6f, -8f)); k.Path("tan", 1.6f, new Vector2(0.4f, -3f), new Vector2(12f, 4.6f), new Vector2(23f, 6.4f)); k.Path("tan", 1.6f, new Vector2(0.6f, -24f), new Vector2(8f, -21.6f));

        // The lighthouse stands inside a ring-shaped engine house. One can run round and round in it.
        const float tx = 0f, tz = 19f, apothem = 5.8f;
        Vector2 Corner(int i, float r) { float a = (i * 45f + 22.5f) * Mathf.Deg2Rad; return new Vector2(tx + Mathf.Cos(a) * r, tz + Mathf.Sin(a) * r); }
        float outer = apothem / Mathf.Cos(Mathf.PI / 8f), side = 2f * apothem * Mathf.Tan(Mathf.PI / 8f);
        for (int i = 0; i < 8; i++)
        {
            Vector2 a = Corner(i, outer), b = Corner(i + 1, outer), c = Corner(i, 1.9f), d = Corner(i + 1, 1.9f), e = Corner(i, outer + 0.5f), f = Corner(i + 1, outer + 0.5f);
            // Sides 0 north-east, 1 north, 3 west, 5 south; three of them have doors
            PlaceKit.Gap[] gaps = i == 5 || i == 3 || i == 0 ? new[] { PlaceKit.Door(side / 2f - 0.95f, side / 2f + 0.95f, 2.5f) } : i == 7 ? new PlaceKit.Gap[0] : new[] { PlaceKit.Window(side / 2f - 0.8f, side / 2f + 0.8f, 1.2f, 2.4f) };
            k.Wall(a.x, a.y, b.x, b.y, 3.3f, "white", "cream", true, gaps);
            k.Face(i % 2 == 0 ? "red_dark" : "maroon", P(e, 3.3f), P(c, 5.2f), P(d, 5.2f), P(f, 3.3f)); k.Face("wood_dark", P(c, 4.9f), P(e, 3.24f), P(f, 3.24f), P(d, 4.9f));
            k.Face(i % 2 == 0 ? "steel" : "grey", new Vector3(tx, 0.022f, tz), P(b, 0.022f), P(a, 0.022f));
            Vector2 l = Corner(i, 4.4f); if (i % 2 == 0) k.Lamp(l.x, 3.0f, l.y, 3.6f, 7f, amber, false);
        }
        k.Put("lighthouse_tower", tx, tz, 0f, 0f, false); for (int i = 0; i < 3; i++) k.Collider(new Vector3(tx, 2.5f, tz), new Vector3(5.3f, 5f, 2.6f), Quaternion.Euler(0f, i * 60f, 0f));
        k.NoGrass(-7f, 12f, 7f, 26f);
        k.Lamp(tx, 15f, tz, 30f, 26f, C(1f, 0.93f, 0.74f), false);
        for (int s = 0; s < 2; s++)
        {
            Quaternion q = Quaternion.Euler(2.5f, 212f + s * 180f, 0f); Vector3 at = new Vector3(tx, 14.3f, tz); Vector3 V(float x, float y, float z) => at + q * new Vector3(x, y, z);
            float n = 0.45f, w = 5f; k.Face(null, V(-n, n, 1.4f), V(-w, w, 70f), V(w, w, 70f), V(n, n, 1.4f)); k.Face(null, V(n, -n, 1.4f), V(w, -w, 70f), V(-w, -w, 70f), V(-n, -n, 1.4f)); k.Face(null, V(-n, -n, 1.4f), V(-w, -w, 70f), V(-w, w, 70f), V(-n, n, 1.4f)); k.Face(null, V(n, n, 1.4f), V(w, w, 70f), V(w, -w, 70f), V(n, -n, 1.4f));
        }
        k.Table("table_plain", -3.5f, 22.6f, 135f, false, I("Cheese"), I("Can")); k.Put("office_desk", 4.9f, 19f, -90f); k.Put("stool", 3.7f, 19.7f); k.Counter(3.4f, 15.5f, -45f, 2.2f, 0.7f, 0.95f, "teal", "wood", false, I("Fish"), I("Soda"));
        k.Put("barrel_red", 1.9f, 24.1f); k.Coats(-3.25f, 15.6f, 45f);
        k.Camera(0f, 3.0f, 13.5f, 180f); k.Put("fog_horn", -7.4f, 23.4f, -50f); k.Put("fog_horn", 7.6f, 22.4f, 62f, 0f, true, 0.8f); k.Put("bench", -2.6f, 12.4f, 180f); k.Put("bin", 2.2f, 12.5f);

        // The keeper's cottage: living room, larder with cheeses, bedroom
        k.Wall(-22f, -10f, -13f, -10f, 3f, "white", "wall", false, PlaceKit.Window(1.4f, 3.2f, 1f, 2.2f), PlaceKit.Window(5.6f, 7.6f, 1f, 2.2f)); k.Wall(-13f, -10f, -13f, -1f, 3f, "white", "wall", false, PlaceKit.Door(2.7f, 4.4f, 2.4f), PlaceKit.Window(6f, 7.6f, 1f, 2.2f));
        k.Wall(-13f, -1f, -16f, -1f, 3f, "white", "wall", false); k.Wall(-16f, -1f, -16f, 5f, 3f, "white", "wall", false, PlaceKit.Door(2f, 3.6f, 2.3f)); k.Wall(-16f, 5f, -22f, 5f, 3f, "white", "wall", false, PlaceKit.Window(2.2f, 4f, 1f, 2.2f)); k.Wall(-22f, 5f, -22f, -10f, 3f, "white", "wall", false, PlaceKit.Window(2f, 3.6f, 1f, 2.2f), PlaceKit.Door(8.6f, 10.3f, 2.3f));
        k.Wall(-22f, -1f, -16f, -1f, 2.9f, "wall", "wall", false, PlaceKit.Door(3.2f, 4.9f, 2.3f)); k.Wall(-17.6f, -10f, -17.6f, -5.6f, 2.9f, "wall", "wall", false, PlaceKit.Door(1.6f, 3.2f, 2.3f)); k.Wall(-22f, -5.6f, -17.6f, -5.6f, 2.9f, "wall", "wall", false);
        k.Tiles(-21.9f, -9.9f, -13.1f, -1f, 0.8f, "wood", "card"); k.Tiles(-21.9f, -1f, -16.1f, 4.9f, 0.7f, "tile_a", "tile_b"); k.Slab(-21.9f, -9.9f, -13.1f, -1.1f, 2.86f, 0.1f, "cream"); k.Slab(-21.9f, -1.1f, -16.1f, 4.9f, 2.86f, 0.1f, "cream");
        k.Gable(-22f, -10f, -13f, -1f, 3.1f, 2.6f, "charcoal", "white"); k.Gable(-22f, -1f, -16f, 5f, 3.1f, 1.8f, "charcoal", "white"); k.Box(new Vector3(-14.4f, 4.8f, -7.6f), new Vector3(0.9f, 2.6f, 0.9f), "red_dark"); k.Box(new Vector3(-14.4f, 6.2f, -7.6f), new Vector3(0.5f, 0.4f, 0.5f), "orange");
        k.Put("kitchen", -14.8f, -1.5f, 180f, 0f, true, 0.95f); k.Table("table_farm", -16.9f, -3.6f, 90f, true, I("Fish"), I("Cheese"), I("Honey")); k.Put("chair", -19.4f, -8.7f, 180f); k.Put("rug", -15f, -7.9f, 0f, 0f, false, 0.9f); k.Put("coffee_table", -15f, -7.7f, 0f, 0f, true, 0.8f); k.Put("chair_red", -16.6f, -8.8f, 40f); k.Put("lamp_floor", -13.6f, -9.4f); k.Put("cat", -14.2f, -8.4f, 210f, 0f, false);
        k.Put("bed", -20.9f, -6.95f, 180f, 0f, false); k.Collider(new Vector3(-20.9f, 0.4f, -6.95f), new Vector3(1.6f, 0.8f, 2.1f), Quaternion.identity); k.Put("desk_home", -19f, -9.5f, 0f); k.Coats(-21f, -2.4f, 90f); k.Put("poster_wanted", -17.75f, -9.5f, -90f, -0.9f, false, 0.8f);
        k.LowShelf(-20.3f, 0.9f, 90f, I("Cheese"), I("Honey"), I("Can")); k.Counter(-19f, 4.35f, 180f, 3.6f, 0.8f, 0.95f, "wood", "tile_a", false, I("Cheese"), I("Honey"), I("Cheese")); k.Put("barrel_blue", -16.6f, 4.3f);
        k.Lamp(-15.4f, 2.8f, -5.4f, 4.5f, 8f, amber, false); k.Lamp(-19.6f, 2.8f, -8f, 2.5f, 6f, amber, false); k.Lamp(-18.8f, 2.8f, 2f, 4f, 7f, amber, false); k.Put("mailbox", -11.4f, -8.6f, 90f); k.Bush(-11f, -1.4f, 85f); k.Bush(-14f, 2.4f, 80f); k.Put("flowers", -12.4f, -3f, 90f, 0f, false); k.Bush(-24.2f, -8.4f, 95f, 0.95f);

        // The rescue shed with its boat, and a crane that lowers it down the cliff
        k.Wall(13f, -15f, 21f, -15f, 3.6f, "teal", "wood", false, PlaceKit.Window(2.8f, 5.2f, 1.2f, 2.4f)); k.Wall(21f, -15f, 21f, -4f, 3.6f, "teal", "wood", false, PlaceKit.Door(3.4f, 7.4f, 3.1f)); k.Wall(21f, -4f, 13f, -4f, 3.6f, "teal", "wood", false, PlaceKit.Door(1.2f, 2.9f, 2.4f), PlaceKit.Window(4.6f, 6.8f, 1.2f, 2.4f)); k.Wall(13f, -4f, 13f, -15f, 3.6f, "teal", "wood", false, PlaceKit.Door(3f, 5.2f, 2.6f));
        k.Gable(13f, -15f, 21f, -4f, 3.7f, 2.2f, "red", "teal"); k.Ground(13.1f, -14.9f, 20.9f, -4.1f, "tan", 0.02f); k.Box(new Vector3(17f, 3.75f, -9.5f), new Vector3(8f, 0.2f, 0.2f), "wood_dark");
        k.Put("canoe", 16.8f, -9.6f, 90f, 0.35f, false); foreach (float x in new[] { 15.8f, 17.8f }) k.Box(new Vector3(x, 0.2f, -9.6f), new Vector3(0.2f, 0.4f, 1f), "wood_dark", null, true); k.Put("canoe", 17f, -14.5f, 90f, 2.5f, false); k.Rack(16.4f, -13.4f, 0f, I("Fish"), I("Can"), I("Cheese")); k.Table("table_plain", 17f, -5.9f, 180f, false, I("Fish"), I("Honey"));
        k.Put("lobster_pots", 14.2f, -5.4f, 120f); k.Fort(19.3f, -12.95f, 180f); k.Put("tyres", 13.7f, -14.3f); k.Lamp(17f, 3.4f, -7.4f, 4f, 8f, cold); k.Lamp(17f, 3.4f, -12f, 3f, 7f, cold);
        k.Box(new Vector3(24.6f, 1.6f, -9.4f), new Vector3(0.3f, 3.2f, 0.3f), "red", null, true); k.Box(new Vector3(25.8f, 3.5f, -9.4f), new Vector3(3.6f, 0.24f, 0.24f), "red", Quaternion.Euler(0f, 0f, 12f)); k.Box(new Vector3(27.4f, 2.4f, -9.4f), new Vector3(0.04f, 2.8f, 0.04f), "ink");
        k.Put("bell_buoy", 23.4f, -15.4f, 40f); k.Put("lobster_pots", 11.8f, -13.4f, -90f); k.Put("crate", 12f, -4.6f, 15f);

        // The smoke house, the honey garden and dry stone walls to duck behind
        k.Wall(-13f, -22f, -8f, -22f, 2.7f, "wood_dark", "wood", false, PlaceKit.Window(1.8f, 3.2f, 1.1f, 2f)); k.Wall(-8f, -22f, -8f, -17.6f, 2.7f, "wood_dark", "wood", false, PlaceKit.Door(1.4f, 3f, 2.3f)); k.Wall(-8f, -17.6f, -13f, -17.6f, 2.7f, "wood_dark", "wood", false); k.Wall(-13f, -17.6f, -13f, -22f, 2.7f, "wood_dark", "wood", false, PlaceKit.Door(1.4f, 2.9f, 2.3f));
        k.Gable(-13f, -22f, -8f, -17.6f, 2.8f, 1.5f, "charcoal", "wood_dark"); k.Counter(-10.6f, -18.3f, 180f, 2.6f, 0.8f, 0.95f, "wood", "card", false, I("Fish"), I("Fish")); for (int i = 0; i < 6; i++) k.Put("fish", -12.2f + i * 0.66f, -20f, 90f, 2.05f, false, 1.3f); k.Put("campfire", -10.4f, -21.2f, 0f, 0f, false, 0.6f); k.Lamp(-10.4f, 1.8f, -20.8f, 4f, 6f, C(1f, 0.52f, 0.24f), false);
        k.Put("log_seat", -6.6f, -21.4f, 60f); k.Put("crate", -7.2f, -17f, 10f); k.Put("barrel_red", -13.8f, -18.4f);
        void Stones(float ax, float az, float bx, float bz)
        {
            Vector3 a = new Vector3(ax, 0f, az), d = new Vector3(bx - ax, 0f, bz - az); int n = Mathf.RoundToInt(d.magnitude / 0.55f); Quaternion q = Quaternion.LookRotation(d);
            for (int i = 0; i < n; i++) for (int j = 0; j < 3; j++) k.Box(a + d * ((i + 0.5f + j % 2 * 0.4f - 0.2f) / n) + Vector3.up * (0.17f + j * 0.31f), new Vector3(0.52f - j * 0.05f, 0.32f, 0.5f + (i + j) % 3 * 0.05f), (i * 3 + j) % 5 == 0 ? "steel" : (i + j * 2) % 4 == 0 ? "tan" : "grey", q * Quaternion.Euler(0f, (i * 7 + j * 5) % 9 * 2f - 8f, (i + j) % 3 * 2f - 2f));
            k.Collider(a + d / 2f + Vector3.up * 0.5f, new Vector3(0.5f, 1f, d.magnitude), q);
        }
        Stones(6f, -28f, 14f, -26f); Stones(14.6f, -25f, 15.6f, -18f); Stones(6.4f, -18.4f, 12.6f, -17.6f); Stones(5f, -27f, 5.2f, -23.6f); Stones(-8f, -1.4f, -4f, 1.2f); Stones(-9.6f, 6f, -5.4f, 9.4f); Stones(4.4f, 6.6f, 9.4f, 10.4f); Stones(4.6f, -11f, 9f, -13.6f); Stones(15f, 0.6f, 20f, 1.8f); Stones(-18f, 8.4f, -13f, 10.6f);
        k.Put("keeper_hive", 8.4f, -25.4f, 0f); k.Put("keeper_hive", 10.6f, -24.8f, -10f); k.Put("keeper_hive", 12.8f, -24f, -20f); k.Table("table_farm", 9.6f, -20.2f, 180f, true, I("Honey")); k.Table("table_plain", 13.4f, -20.8f, -80f, false, I("Honey"), I("Cheese"));
        foreach (Vector2 f in new[] { new Vector2(7f, -23.8f), new Vector2(9.4f, -23.4f), new Vector2(11.8f, -22.6f), new Vector2(7.4f, -19.4f) }) k.Put("flowers", f.x, f.y, f.x * 50f, 0f, false);
        foreach (Vector3 g in new[] { new Vector3(-6.4f, -11.4f, 1.4f), new Vector3(5f, -8.6f, 1.4f), new Vector3(-7f, 3.6f, 1.4f), new Vector3(7.4f, 4.6f, 1.5f), new Vector3(3.4f, -15.4f, 1.4f), new Vector3(-10.6f, 11.6f, 1.4f), new Vector3(13.4f, 11.4f, 1.4f), new Vector3(17.6f, 4.8f, 1.4f), new Vector3(22f, 0f, 1.3f), new Vector3(-20f, 9.6f, 1.4f), new Vector3(-17f, -15.4f, 1.4f) }) { k.Put("grass_tall", g.x, g.y, g.x * 61f, 0f, false, g.z); k.Hide(g.x, g.y, 2.4f, 1.8f, false); }
        k.Bush(-4f, -26.6f, 30f); k.Bush(19f, -19f, 70f); k.Put("bench", -19.4f, 11.6f, -20f); k.Put("bench", 15.4f, 13.6f, 20f); k.Fence(-13f, -30.6f, -2.4f, -30.6f); k.Fence(4f, -30.6f, 14f, -30.6f);
        k.Streetlamp(-3.6f, -23.6f, 90f, amber, 11f); k.Streetlamp(-1.6f, 2.4f, 60f, amber, 11f); k.Streetlamp(10.6f, -1.6f, -140f, amber, 10f); k.Streetlamp(21.4f, 10f, 160f, amber, 10f);

        // The wire: it sags exactly the way the ride goes, down to a rock where a boat is waiting
        const float speed = 8f, drop = -2.6f; Vector3 post = new Vector3(25f, 0f, 6.8f);
        Vector3 last = post + new Vector3(-0.9f, 3.3f, 0f); float gone = 0f, down = 0f;
        for (float t = 0f; t < 4.4f; t += 0.1f) { Vector3 now = post + new Vector3(gone, 3.0f + down, 0f); k.Box((last + now) / 2f, new Vector3(0.035f, 0.035f, (now - last).magnitude + 0.02f), "ink", Quaternion.LookRotation(now - last)); last = now; gone += Mathf.Min(speed, 4f * t + 0.2f) * 0.1f; down += drop * Mathf.Min(1f, t) * 0.1f; }
        foreach (int s in new[] { -1, 1 }) { k.Box(post + new Vector3(-1f, 1.75f, s * 0.8f), new Vector3(0.22f, 3.6f, 0.22f), "wood_dark", Quaternion.Euler(s * 8f, 0f, 0f), true); k.Box(post + new Vector3(-1.9f, 1.5f, s * 0.6f), new Vector3(0.05f, 3.9f, 0.05f), "ink", Quaternion.Euler(0f, 0f, -28f)); }
        k.Box(post + new Vector3(-1f, 3.4f, 0f), new Vector3(0.26f, 0.26f, 1.7f), "wood_dark"); k.Put("staff_sign", post.x - 1f, post.z, -90f, 3.86f, false, 0.7f);
        k.Box(last + Vector3.down * 1.2f, new Vector3(0.25f, 3f, 0.25f), "wood_dark"); for (int i = 0; i < 5; i++) k.Put("cove_rock", last.x + 1.4f + Mathf.Sin(i * 1.3f) * 2.6f, last.z + Mathf.Cos(i * 1.3f) * 2.4f, i * 80f, sea - 1f + i % 2 * 0.5f, false, 1.2f); k.Put("speedboat", last.x + 1f, last.z + 7f, 60f, sea - 0.35f, false); k.Lamp(last.x, last.y + 1f, last.z, 10f, 12f, amber, false);

        k.Hill(-90f, -70f, 46f, 13f, "leaf_dark"); k.Hill(20f, -112f, 50f, 17f, "leaf_dark"); k.Hill(95f, -80f, 44f, 12f, "olive"); k.Hill(-30f, -90f, 34f, 11f, "olive");
        k.Forest(24, 0f, -46f, 26f, 8f, 95f, 265f, "pine", "pine", "tree"); foreach (Vector3 t in new[] { new Vector3(-17f, -25f, 0.9f), new Vector3(18f, -26f, 0.8f), new Vector3(-10f, 14.4f, 0.7f) }) k.Tree("pine", t.x, t.y, t.z);
        k.Wild(131, 34, -19f, -30f, 19f, 12f, "flowers", "grass_tall", "grass_tall"); k.Lawn(-19.8f, -23f, 19.8f, 13.4f, 0.3f, "olive", "leaf_dark"); k.Lawn(-13f, -60f, 13f, -23f, 0.3f, "olive", "leaf_dark"); k.Lawn(-8.6f, 13.4f, 9.6f, 24f, 0.3f, "olive", "leaf_dark");
        k.Sky(new Rect(-34f, -36f, 68f, 70f), true, false, Weather.EKind.Fog, Weather.EKind.Storm, Weather.EKind.Rain, Weather.EKind.Cloudy, Weather.EKind.Breezy);
        Getaway zip = k.Vehicle("zip_seat", post.x, post.z, 90f, new Vector3(0f, 2.0f, -0.1f), "Ride the zip line", "Take the zip line at the east cliff. It only goes one way.", 0f, drop, 0f, false, speed);
        End(k, "Lighthouse", zip, k.Point("Checkout", -5f, -4f, 0f), k.Point("Exit", 1f, -27f, 0f), k.Bag(4.9f, 0.76f, 18.35f), k.Area(0f, 9f, 9f, 5f), k.Area(-15.2f, -4.4f, 2.4f, 3f), k.Area(-18.6f, 1.6f, 2f, 4f), k.Area(18.6f, -7.6f, 3f, 2.4f), k.Area(0f, -12f, 14f, 14f), k.Area(10f, -22f, 6f, 1.6f), k.Area(0f, 14.6f, 5f, 1.8f), k.Area(19f, 8f, 8f, 4f));
    }
}
