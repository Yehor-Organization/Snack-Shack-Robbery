using UnityEngine;

public static partial class Places
{
    /// <summary>A flat face with any outline, seen from above, from below or both. Corners go counter-clockwise seen from above.</summary>
    private static void TrainStationPoly(PlaceKit k, float y, string above, string below, params Vector2[] p)
    {
        var up = new Vector3[p.Length]; var down = new Vector3[p.Length];
        for (int i = 0; i < p.Length; i++) { down[i] = new Vector3(p[i].x, y, p[i].y); up[p.Length - 1 - i] = down[i]; }
        if (above != null) k.Face(above, up);
        if (below != null) k.Face(below, down);
        if (above == null || y > 0.1f) return;
        float z0 = float.MaxValue, z1 = float.MinValue; foreach (Vector2 q in p) { z0 = Mathf.Min(z0, q.y); z1 = Mathf.Max(z1, q.y); }
        for (float z = z0; z < z1; z += 1f)        // no grass on the floor
        {
            float a = float.MaxValue, b = float.MinValue, m = Mathf.Min(z + 0.5f, z1 - 0.01f);
            for (int i = 0; i < p.Length; i++) { Vector2 q = p[i], w = p[(i + 1) % p.Length]; if (q.y > m == w.y > m) continue; float x = Mathf.Lerp(q.x, w.x, (m - q.y) / (w.y - q.y)); a = Mathf.Min(a, x); b = Mathf.Max(b, x); }
            if (b > a) k.NoGrass(a, z, b, Mathf.Min(z + 1f, z1));
        }
    }

    /// <summary>A coach you can walk through, standing along Z. side is where its seats are: -1 west, 1 east.</summary>
    private static void TrainStationCoach(PlaceKit k, float x, float z, int side, Item[] north, Item[] south)
    {
        k.Put("coach_car", x, z, side < 0 ? 90f : -90f, 0f, false);
        foreach (int s in new[] { -1, 1 })
        {
            k.Collider(new Vector3(x + s * 1.55f, 0.5f, z), new Vector3(0.12f, 1f, 8.8f), Quaternion.identity);
            k.Collider(new Vector3(x + s * 1.55f, 1.8f, z), new Vector3(0.12f, 1.6f, 8.8f), Quaternion.identity, 2);
            k.Box(new Vector3(x + s * 1.55f, 1.5f, z), new Vector3(0.02f, 1.1f, 8.7f), null);
            k.Collider(new Vector3(x, 1.3f, z + s * 6.94f), new Vector3(3.2f, 2.6f, 0.14f), Quaternion.identity);
            foreach (int e in new[] { -1, 1 }) k.Collider(new Vector3(x + s * 1.55f, 1.3f, z + e * 6.44f), new Vector3(0.12f, 2.6f, 0.9f), Quaternion.identity);
            foreach (int e in new[] { -1, 1 }) k.Collider(new Vector3(x + side * 1.0f, 0.65f, z + s * 2.3f + e * 0.8f), new Vector3(0.95f, 1.3f, 0.74f), Quaternion.identity);
            k.Counter(x + side * 1.0f, z + s * 2.3f, side < 0 ? 90f : -90f, 0.78f, 0.88f, 0.76f, "wood_dark", "cream", false, s > 0 ? north : south);
        }
        k.Hide(x + side * 0.95f, z, 1.1f, 1.7f, false);
        k.Lamp(x, 2.5f, z, 5f, 8f, C(1f, 0.82f, 0.55f), false);
    }

    // ---------------------------------------------------------------- the grand station, early in the morning
    public static void TrainStation()
    {
        PlaceKit k = Begin("TrainStation", -30f, -21.4f, 40f);
        Sky("TrainStation", 19f, -62f, C(1f, 0.80f, 0.52f), 1.45f, C(0.54f, 0.56f, 0.62f), C(0.60f, 0.52f, 0.43f), C(0.38f, 0.33f, 0.27f), C(0.28f, 0.50f, 0.72f), C(0.84f, 0.78f, 0.66f), 0f, C(1f, 0.86f, 0.64f), 40f, 150f);
        Color warm = C(1f, 0.84f, 0.58f), gold = C(1f, 0.74f, 0.38f);
        k.Bounds(-36f, -31f, 36f, 37f);

        // The ground, with four pits for the tracks
        float[] tracks = { -21f, -7f, 7f, 21f };
        k.Ground(-120f, -120f, 120f, 14f, "grey");
        for (int i = 0; i <= 4; i++) k.Ground(i == 0 ? -120f : tracks[i - 1] + 1.8f, 14f, i == 4 ? 120f : tracks[i] - 1.8f, 120f, "grey");
        k.Road(-120f, 120f, -27.6f, 7f);
        k.Tiles(-36f, 8.2f, 36f, 14f, 2f, "tile_a", "tile_b", 0.012f);
        for (int i = 0; i < 5; i++) k.Tiles(i == 0 ? -36f : tracks[i - 1] + 1.8f, 14f, i == 4 ? 36f : tracks[i] - 1.8f, 48f, 2f, "tile_b", "tile_a", 0.012f);
        foreach (float x in tracks)
        {
            k.Ground(x - 1.8f, 14f, x + 1.8f, 120f, "charcoal", -1.14f);
            foreach (int s in new[] { -1, 1 }) { k.Box(new Vector3(x + s * 1.85f, -0.57f, 67f), new Vector3(0.1f, 1.14f, 106f), "tan"); k.Box(new Vector3(x + s * 2.1f, 0.02f, 40f), new Vector3(0.45f, 0.03f, 52f), "mustard"); }
            k.Box(new Vector3(x, -0.57f, 13.95f), new Vector3(3.7f, 1.14f, 0.1f), "tan"); k.Box(new Vector3(x, 0.02f, 13.75f), new Vector3(4.65f, 0.03f, 0.45f), "mustard");
            for (int i = 0; i < 4; i++) k.Put("rails", x, 19.2f + i * 10f, 90f, -1.15f, false);
            k.Box(new Vector3(x, 0.05f, 14.5f), new Vector3(2.4f, 0.5f, 0.4f), "red", null, true); k.Box(new Vector3(x, -0.6f, 14.1f), new Vector3(1.6f, 1f, 0.2f), "charcoal");
        }
        void Pit(float x, float z0, float z1) => k.Collider(new Vector3(x, 1.5f, (z0 + z1) / 2f), new Vector3(3.7f, 3f, z1 - z0), Quaternion.identity, 2);
        Pit(-21f, 14f, 37f); Pit(21f, 14f, 37f);
        foreach (float x in new[] { -7f, 7f }) { Pit(x, 14f, 15f); Pit(x, 29f, 37f); }

        // The trains: the middle two are short cuts between the platforms
        TrainStationCoach(k, -7f, 22f, -1, new[] { I("Laptop") }, new[] { I("Pretzel") });
        TrainStationCoach(k, 7f, 22f, 1, new[] { I("Headphones") }, new[] { I("Cupcake") });
        k.Put("express_engine", -7f, 33.7f, -90f, 0f, false); k.Put("coach_car", 7f, 36.6f, -90f, 0f, false);
        k.Put("express_engine", 21f, 20.6f, 90f, 0f, false); k.Put("coach_car", 21f, 32.4f, 90f, 0f, false);

        // The glass roof over the platforms: two long arches on iron ribs
        Vector3 Arch(float x0, float half, float y, float rise, int i, int n, float z) { float a = Mathf.PI * i / n; return new Vector3(x0 - Mathf.Cos(a) * half, y + Mathf.Sin(a) * rise, z); }
        foreach (float mid in new[] { -16.5f, 16.5f })
            for (int r = 0; r < 6; r++)
            {
                float z = 9f + r * 7f;
                for (int i = 0; i < 10; i++)
                {
                    Vector3 a = Arch(mid, 16.5f, 6.6f, 5.4f, i, 10, z), b = Arch(mid, 16.5f, 6.6f, 5.4f, i + 1, 10, z), d = b - a;
                    k.Box((a + b) / 2f, new Vector3(d.magnitude + 0.1f, 0.34f, 0.2f), "leaf_dark", Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg));
                    if (r < 5) { Vector3 f = Vector3.forward * 7f; k.Face(null, a, b, b + f, a + f); k.Face(null, a + f, b + f, b, a); if (i % 2 == 1) k.Box(a + f / 2f, new Vector3(0.12f, 0.12f, 7f), "leaf_dark"); }
                }
                foreach (float x in new[] { mid - 16.5f, mid + 16.5f }) if (z > 10f && !(mid > 0f && x < 1f)) { k.Box(new Vector3(x, 3.3f, z), new Vector3(0.36f, 6.6f, 0.36f), "leaf_dark", null, true); k.Box(new Vector3(x, 0.3f, z), new Vector3(0.7f, 0.6f, 0.7f), "charcoal", null, true); k.Box(new Vector3(x, 6.2f, z), new Vector3(0.9f, 0.3f, 0.9f), "gold"); }
            }

        // The concourse: a hall with cut-off corners under a painted vault
        const float h = 8.4f;
        k.Wall(-14f, -12f, 14f, -12f, h, "cream", "wall", true, PlaceKit.Window(0.8f, 3.8f, 1.4f, 6.6f), PlaceKit.Door(5f, 7.8f, 3.2f), PlaceKit.Window(8.9f, 11.5f, 1.4f, 6.6f), PlaceKit.Door(12.4f, 15.6f, 4f), PlaceKit.Window(16.5f, 19.1f, 1.4f, 6.6f), PlaceKit.Door(20.2f, 23f, 3.2f), PlaceKit.Window(24.2f, 27.2f, 1.4f, 6.6f));
        k.Wall(14f, -12f, 14f, 3f, h, "cream", "wall", true, PlaceKit.Door(5.4f, 8.4f, 3f)); k.Wall(14f, 3f, 9f, 8f, h, "cream", "wall", true, PlaceKit.Door(2.1f, 5f, 3.2f));
        k.Wall(9f, 8f, -9f, 8f, h, "cream", "wall", true, PlaceKit.Door(1.4f, 4.6f, 4f), PlaceKit.Door(7f, 11f, 4f), PlaceKit.Door(13.4f, 16.6f, 4f)); k.Wall(-9f, 8f, -14f, 3f, h, "cream", "wall", true, PlaceKit.Door(2.1f, 5f, 3.2f)); k.Wall(-14f, 3f, -14f, -12f, h, "cream", "wall", true, PlaceKit.Door(3.4f, 5.4f, 2.6f));
        k.Tiles(-14f, -12f, 14f, 3f, 1.4f, "cream", "tan"); k.Tiles(-9f, 3f, 9f, 8f, 1.4f, "tan", "cream");
        TrainStationPoly(k, 0.02f, "tan", null, new Vector2(9f, 3f), new Vector2(14f, 3f), new Vector2(9f, 8f)); TrainStationPoly(k, 0.02f, "tan", null, new Vector2(-14f, 3f), new Vector2(-9f, 3f), new Vector2(-9f, 8f));
        k.Disc(0f, -2.5f, 4.2f, 4.2f, "teal", 0.026f, 0f); k.Disc(0f, -2.5f, 3.9f, 3.9f, "cream", 0.030f, 0f); k.Disc(0f, -2.5f, 2.6f, 2.6f, "gold", 0.034f, 0f);
        for (int i = 0; i < 14; i++)
        {
            Vector3 V(int j, float x, float grow) { float a = Mathf.PI * j / 14f; return new Vector3(x, 8.5f + Mathf.Sin(a) * (5.2f + grow), -2f - Mathf.Cos(a) * (10f + grow)); }
            k.Face("teal", V(i, 14f, 0f), V(i + 1, 14f, 0f), V(i + 1, -14f, 0f), V(i, -14f, 0f)); k.Face("leaf_dark", V(i, -14.4f, 0.4f), V(i + 1, -14.4f, 0.4f), V(i + 1, 14.4f, 0.4f), V(i, 14.4f, 0.4f));
            foreach (float x in new[] { -13.8f, -7f, 0f, 7f, 13.8f }) { Vector3 a = V(i, x, -0.1f), b = V(i + 1, x, -0.1f), d = b - a; k.Box((a + b) / 2f, new Vector3(0.4f, 0.22f, d.magnitude + 0.1f), "gold", Quaternion.Euler(-Mathf.Atan2(d.y, d.z) * Mathf.Rad2Deg, 0f, 0f)); }
            if (i > 1 && i < 12) for (int s = 0; s < 4; s++) { Vector3 p = V(i, -11f + s * 7f + (i * 13 % 5 - 2f), -0.05f); k.Box(p, new Vector3(0.22f, 0.22f, 0.22f), "gold", Quaternion.Euler(45f, 30f, 45f)); }        // a sky full of snacks, they say
            foreach (int s in new[] { -1, 1 }) { Vector3 a = V(i, s * 14f, 0.2f), b = V(i + 1, s * 14f, 0.2f), c = new Vector3(s * 14f, 8.4f, -2f); k.Face("cream", a, b, c); k.Face("cream", c, b, a); a = c + (a - c) * 0.72f; b = c + (b - c) * 0.72f; Vector3 o = Vector3.right * s * 0.05f; k.Face("shirt_blue", a + o, b + o, c + o); k.Face("shirt_blue", c + o, b + o, a + o); k.Face("shirt_blue", a - o, b - o, c - o); k.Face("shirt_blue", c - o, b - o, a - o); }
        }
        k.Collider(new Vector3(0f, 9f, -2f), new Vector3(28f, 0.2f, 20f), Quaternion.identity);
        k.Put("station_clock", 0f, -2.5f); k.Put("departure_board", 0f, 7.6f, 180f, 5.9f, false); k.Put("sign_treats", 0f, 8.15f, 0f, 4.8f, false, 0.9f);
        Item[] twist = { I("Pretzel") };
        k.Table("stall_counter", -5.6f, 5.2f, 180f, false, twist); k.Put("umbrella_teal", -5.6f, 6.3f, 0f, 0f, false, 1.05f); k.Table("stall_counter", 5.8f, 5f, 180f, false, I("Headphones"), I("ChocolateBar")); k.Put("display_chips", 8f, 5.6f, 200f); k.Hide(5.8f, 6.2f, 2.2f, 1.1f, false); k.Hide(-5.6f, 6.2f, 2.2f, 1.1f, false);
        foreach (int s in new[] { -1, 1 }) { k.Put("bench", s * 6f, -6.6f, 0f); k.Put("bench", s * 6f, -7.5f, 180f); k.Put("plant", s * 7.7f, -7f, s * 40f); k.Put("bench", s * 8.6f, 0.6f, s * 90f); k.Put("lamp_floor", s * 13.2f, 2f); k.Put("bin", s * 2.9f, -11.2f); }
        k.Counter(-12.2f, -8.8f, 90f, 4.4f, 0.9f, 1.05f, "maroon", "gold", false); k.Hide(-13.3f, -8.8f, 1.2f, 4f, false); k.Put("office_chair", -13.2f, -11.3f, 60f); foreach (int i in new[] { -1, 0, 1 }) k.Box(new Vector3(-12.2f, 1.75f, -8.8f + i * 2.1f), new Vector3(0.08f, 1.4f, 0.08f), "gold");
        k.Box(new Vector3(-12.2f, 2.5f, -8.8f), new Vector3(0.5f, 0.45f, 4.5f), "maroon"); k.Put("rope_post", -10.4f, -7.6f, 90f); foreach (Vector3 n in new[] { new Vector3(-7.9f, -10.8f, 0f), new Vector3(8.4f, -10.8f, 0f), new Vector3(3.6f, 1.7f, 90f), new Vector3(-3.4f, 1.7f, -90f) }) { Vector3 o = Quaternion.Euler(0f, n.z, 0f) * Vector3.right * 1.35f; k.Put("luggage_pile", n.x + o.x, n.y + o.z, n.z + 80f); k.Put("luggage_pile", n.x - o.x, n.y - o.z, n.z - 85f); k.Hide(n.x, n.y, 1.5f, 1.3f, false, n.z); } k.Put("vending", 13.3f, -10.6f, -90f); k.Put("arcade", 13.3f, -8.8f, -90f); k.Put("trolley", -10.6f, 1.6f, 120f); k.Put("kitty_ginger", 5.6f, -5.6f, 200f, 0f, false);
        k.Put("board_camera", 13.86f, 0.8f, -90f, 4.6f, false, 0.8f); k.Put("board_donut", -13.86f, -4.4f, 90f, 4.6f, false, 0.8f);
        k.Lamp(-7f, 7.8f, -4f, 20f, 15f, warm, false); k.Lamp(7f, 7.8f, -4f, 20f, 15f, warm, false); k.Lamp(0f, 4.6f, 4.6f, 8f, 10f, gold, false);

        // Lost luggage: a counter in front, shelves of other people's things behind
        const float w = 4.4f;
        k.Wall(-30f, -9f, -14f, -9f, w, "maroon", "wall", true, PlaceKit.Window(2f, 5f, 1.8f, 3f), PlaceKit.Window(11f, 14.6f, 0.8f, 2.9f)); k.Wall(-14f, 3f, -30f, 3f, w, "maroon", "wall", true, PlaceKit.Window(1f, 4f, 0.9f, 2.9f), PlaceKit.Door(12.6f, 14.2f, 2.4f)); k.Wall(-30f, 3f, -30f, -9f, w, "maroon", "wall", true, PlaceKit.Door(8.4f, 10f, 2.4f));
        k.Wall(-20f, 3f, -20f, -9f, 3.9f, "wall", "wall", true, PlaceKit.Door(1f, 2.6f, 2.4f), PlaceKit.Window(4.4f, 7.4f, 1.1f, 2.6f), PlaceKit.Door(9.4f, 11f, 2.4f)); k.Room(-30f, -9f, -14f, 3f, 3.9f, 1f, "wood", "straw", "cream", "red_dark"); k.Put("sign_lost", -17f, 3.14f, 0f, 3.5f, false, 0.9f); k.Put("sign_lost", -21f, -9.14f, 180f, 3.6f, false);
        Item[] lost = { I("Headphones"), I("Laptop"), I("Teddy"), I("Sneakers") }, found = { I("Radio"), I("Headphones"), I("Teddy") };
        k.Rack(-26.7f, -4.7f, 90f, lost); k.Rack(-26.7f, -1.7f, 90f, found); k.Rack(-23.1f, -4.7f, 90f, found); k.Rack(-23.1f, -1.7f, 90f, lost); k.Coats(-28.8f, 1.8f, 0f); k.Coats(-21.2f, -7.7f, 0f); k.Put("luggage_pile", -29.2f, -3.2f, 90f); k.Put("luggage_pile", -26.2f, -8.3f, 0f); k.Put("luggage_pile", -22.6f, 2.3f, 180f); k.Put("surfboards", -23.8f, -8.7f, 0f); k.Put("dino", -25f, -3f, 90f, 4.55f, false, 0.55f);
        k.Put("desk", -17.2f, -3.2f, 90f); BagPickup bag = k.Bag(-17.2f, 1f, -2.6f); k.Put("office_chair", -18.5f, -3.4f, 90f); k.Put("bench", -15f, 2.3f, 180f); k.Put("luggage_pile", -15f, -7.8f, 20f); k.Put("teddy", -18f, -8.4f, 20f, 0f, true, 3f); k.Put("poster_wanted", -19.86f, -8f, 90f, -0.4f, false);
        k.Lamp(-17f, 3.85f, -3f, 7f, 9f, warm); k.Lamp(-24.9f, 3.85f, -3f, 8f, 10f, gold);

        // The cafe, with a round nose towards the taxis
        k.Wall(14f, -11f, 22f, -11f, w, "teal", "cream", true, PlaceKit.Window(1f, 7f)); k.Wall(22f, -11f, 27f, -7f, w, "teal", "cream", true, PlaceKit.Door(2.3f, 4.1f)); k.Wall(27f, -7f, 27f, -1f, w, "teal", "cream", true, PlaceKit.Window(0.8f, 5.2f)); k.Wall(27f, -1f, 22f, 3f, w, "teal", "cream", true, PlaceKit.Window(1.2f, 5.2f)); k.Wall(22f, 3f, 14f, 3f, w, "teal", "cream", true, PlaceKit.Window(0.6f, 3.4f), PlaceKit.Door(4.6f, 6.4f));
        Vector2[] nose = { new Vector2(14f, -11f), new Vector2(22f, -11f), new Vector2(27f, -7f), new Vector2(27f, -1f), new Vector2(22f, 3f), new Vector2(14f, 3f) };
        k.Tiles(14f, -11f, 22f, 3f, 1f, "white", "maroon"); TrainStationPoly(k, 0.018f, "maroon", null, nose); TrainStationPoly(k, 3.9f, null, "cream", nose); TrainStationPoly(k, 4.6f, "leaf_dark", null, nose); k.Collider(new Vector3(20f, 4.2f, -4f), new Vector3(12f, 0.1f, 13f), Quaternion.identity);
        k.Counter(18f, -2.2f, 180f, 5f, 0.8f, 1.05f, "wood_dark", "cream", false, I("Pretzel"), I("Cupcake"), I("Donuts")); k.Hide(18.2f, -0.9f, 3.6f, 1.4f, false); k.Put("copier", 20.8f, 2.4f, 180f); k.Put("fridge_home", 15f, -0.2f, 90f); k.Row("stool", 16.4f, -3.6f, 0f, 2, 3.4f, 0f);
        k.Table("table_farm", 25.2f, -4f, -90f, false, I("Donuts"), I("Laptop")); k.Put("booth", 16f, -8.6f, 90f); k.Put("booth", 19.6f, -8.6f, 90f); k.Put("plant", 23f, 1f); k.Put("jukebox", 26.2f, -6.6f, -90f); k.Put("board_cup", 17.4f, 2.86f, 180f, 2.9f, false, 0.55f); k.Lamp(18f, 3.8f, -6f, 8f, 9f, gold, false); k.Lamp(23.6f, 3.8f, -3f, 6f, 8f, gold, false);
        k.Put("picnic", 28.4f, -11.4f, 25f); k.Put("beach_umbrella", 28.4f, -11.4f, 0f, 0f, false); k.Put("picnic", 32f, -8f, 70f); k.Put("umbrella_teal", 32f, -8f, 0f, 0f, false); k.Bush(30.6f, -4.4f, 90f); k.Bush(23.4f, -13.8f, 30f);

        // Platforms: kiosks, benches, mail and people's mountains of luggage
        k.Put("clothes_rack", -13.6f, 12.4f, 20f, 0f, false); k.Hide(-13.6f, 12.4f, 1.5f, 1.5f, false); k.Put("vending", -12f, 8.9f, 0f); k.Put("vending", 12.6f, 8.9f, 0f); k.Put("popcorn_machine", 17f, 9f, 0f);
        k.Table("table_plain", -14f, 24f, 90f, false, twist); k.Put("tent_mustard", -14.6f, 24f, 90f, 0f, false); k.Put("bench", -14f, 18.4f, 90f); k.Put("bench", -14f, 32f, 90f); k.Put("luggage_pile", -16.6f, 21f, 80f); k.Put("luggage_pile", -14.4f, 28.4f, 200f); k.Fort(-12f, 34.6f, 0f);
        k.Table("table_farm", 0f, 27f, 0f, true, I("Pretzel"), I("Headphones")); k.Put("bench", -1f, 19f, -90f); k.Put("bench", 1f, 19f, 90f); k.Put("luggage_pile", 0f, 31f, 30f); k.Fort(0f, 34.6f, 0f); k.Put("bin", 1.2f, 23f); k.Put("lamp_floor", -1.6f, 16f);
        k.Put("bench", 14f, 17.6f, 90f); k.Put("luggage_pile", 14.6f, 21.6f, 95f); k.Put("luggage_pile", 13.8f, 23.4f, 70f); k.Hide(13f, 22.4f, 1.3f, 1.6f, false); k.Table("table_plain", 14.4f, 28.4f, -90f, true, I("Laptop"), I("ChocolateBar")); k.Fort(15f, 34.4f, 20f); k.Put("moving_boxes", 16.2f, 25f, 40f);
        k.Put("wardrobe", -34.6f, 22f, 90f); k.Put("wardrobe", -34.6f, 23.5f, 90f); k.Put("wardrobe", -34.6f, 25f, 90f); k.Put("luggage_pile", -26f, 18f, 60f); k.Put("luggage_pile", -27.4f, 26f, -20f); k.Fort(-28.6f, 32f, 90f); k.Fort(-27f, 9.4f, 180f); k.Put("mailbox", -33f, 15f, 90f); k.Put("bench", -25.4f, 22f, 90f); k.Put("trolley", -31f, 13f, 30f); k.Put("cooler", -30f, 20f, 70f);
        k.Put("luggage_pile", 26.2f, 13f, 80f); k.Put("pallet_boxes", 34.4f, 26f, 90f); k.Put("crate", 34.6f, 29f, 10f); k.Hide(34.4f, 27.5f, 1.3f, 1.4f, false); k.Bush(35f, -21.8f, 90f); k.Bush(-7f, -18.6f, 0f); k.Fort(33.6f, 13f, -90f); k.Put("bin", 25f, 24f); k.Put("bench", 25.2f, 30f, 90f); k.Fort(29.4f, 5.8f, 200f); k.Put("luggage_pile", 25.6f, 4.8f, 20f);
        foreach (Vector3 l in new[] { new Vector3(-14f, 5.6f, 20f), new Vector3(0f, 5.6f, 22f), new Vector3(14f, 5.6f, 20f), new Vector3(-28f, 5.6f, 20f), new Vector3(29f, 5.6f, 18f) }) k.Lamp(l.x, l.y, l.z, 10f, 12f, warm, false);
        foreach (float x in new[] { -14f, 0f, 14f, 28f }) { int n = x < -1f ? 1 : x < 1f ? 2 : x < 20f ? 3 : 4; k.Box(new Vector3(x, 3.7f, 14.6f), new Vector3(1.5f, 0.9f, 0.14f), "navy"); for (int i = 0; i < n; i++) k.Box(new Vector3(x + (i - (n - 1) / 2f) * 0.26f, 3.7f, 14.52f), new Vector3(0.1f, 0.56f, 0.06f), "cream"); foreach (int s in new[] { -1, 1 }) k.Box(new Vector3(x + s * 0.6f, 5.4f, 14.6f), new Vector3(0.05f, 2.6f, 0.05f), "brass"); }

        // The forecourt and the taxi rank
        k.Tiles(-13f, -23.4f, 13f, -12.2f, 2.6f, "tile_a", "cream", 0.014f); foreach (float x in new[] { -12.6f, -9.8f, -4.2f, 4.2f, 9.8f, 12.6f }) k.Put("column", x, -14.6f, 0f, 0f, true, 1.1f); k.Slab(-13.6f, -15.4f, 13.6f, -12.2f, 4.1f, 0.9f, "cream"); k.Box(new Vector3(0f, 5.1f, -13.8f), new Vector3(27.8f, 0.2f, 3.6f), "leaf_dark");
        k.Put("sign_grand", 0f, -12.16f, 180f, 7.4f, false); foreach (int s in new[] { -1, 1 }) { k.Put("topiary", s * 2.6f, -16.4f); k.Put("flowers", s * 7f, -16.2f, 0f, 0f, false); k.Bush(s * 15.6f, -15f, 0f); }
        for (int i = 0; i < 4; i++) k.Put("car_taxi", 5.4f + i * 5.2f, -22.4f, 90f); k.Put("board_pizza", 19.4f, -14.4f, 180f, 1f, false, 0.8f); foreach (int s in new[] { -1, 1 }) k.Box(new Vector3(19.4f + s * 1.1f, 0.6f, -14.34f), new Vector3(0.1f, 1.2f, 0.1f), "charcoal");
        k.Put("fountain", -20f, -16f); k.Put("bench", -20f, -19.4f, 180f); k.Put("bench", -23.4f, -16f, -90f); k.Put("food_truck", 31f, -19f, -100f); k.Put("bicycle", -16.4f, -10.4f, 90f); k.Put("bicycle", -18.6f, -10.4f, 90f); k.Put("luggage_pile", 6.6f, -20.2f, 10f); k.Put("bin", 24.6f, -19f); k.Bush(-27.4f, -12.6f, 20f); k.Bush(-33.6f, -13f, 90f); k.Put("van", -33.9f, -5f, 0f); k.Bush(-33.4f, 2.6f, 90f); k.Put("barrier", 33.8f, -1.6f, 0f);
        k.Streetlamp(-28f, -23f, 180f, warm); k.Streetlamp(-10f, -23f, 180f, warm); k.Streetlamp(26f, -23.2f, 180f, warm); k.Row("rope_post", -1f, -20.6f, 0f, 2, 2f, 0f);
        k.Fence(-35.6f, -9f, -32f, -9f, "barrier", 2.3f); k.Fence(-35.6f, -9f, -35.6f, 37f, "barrier", 2.3f); k.Fence(35.6f, -14f, 35.6f, 37f, "barrier", 2.3f);
        k.Camera(-13.6f, 5.2f, 2.6f, 135f); k.Camera(-20.4f, 3.5f, -8.6f, -45f); k.Camera(0.4f, 5.4f, 16.4f, 20f); k.Camera(31f, 5f, 8.6f, 30f);

        // The town outside
        k.Tower(-46f, -44f, 18f, 12f, 17f, "tan", "red_dark", false); k.Tower(-22f, -46f, 16f, 12f, 23f, "cream", "leaf_dark", false); k.Tower(2f, -45f, 20f, 12f, 15f, "maroon", "charcoal", false); k.Tower(26f, -46f, 16f, 12f, 26f, "tan", "teal", false); k.Tower(48f, -44f, 16f, 12f, 18f, "cream", "red_dark", false); k.Tower(-56f, -4f, 14f, 22f, 16f, "maroon", "charcoal", false); k.Tower(56f, 0f, 14f, 24f, 19f, "cream", "leaf_dark", false); k.Tower(-54f, 34f, 14f, 24f, 13f, "tan", "charcoal", false); k.Tower(54f, 40f, 14f, 24f, 14f, "maroon", "charcoal", false);
        k.Sky(new Rect(-40f, -34f, 80f, 74f), false, false, Weather.EKind.Sunny, Weather.EKind.Rain, Weather.EKind.Cloudy, Weather.EKind.Fog, Weather.EKind.Snow);
        Getaway tug = k.Vehicle("luggage_train", 30f, 18.4f, 0f, new Vector3(0f, 2.9f, -5.6f), "Drive the luggage train", "Take the yellow luggage train on platform 4, far right.", 0f, 0f, 0f, false, 9f);
        End(k, "TrainStation", tug, k.Point("Checkout", 18f, -4f, 0f), k.Point("Exit", -5f, -22.4f, 0f), bag, k.Area(0f, -8.9f, 20f, 2f), k.Area(0f, 11f, 28f, 3f), k.Area(0f, 2.4f, 5f, 2f), k.Area(-13f, 16f, 4f, 3f), k.Area(0f, 24f, 6f, 3f), k.Area(12f, 25f, 3f, 12f), k.Area(-31f, 17f, 5f, 8f), k.Area(26.4f, 17f, 3f, 8f), k.Area(-24.9f, -3.2f, 1.2f, 8f), k.Area(22.6f, -6f, 3f, 4f), k.Area(0f, -18f, 22f, 3f));
    }
}
