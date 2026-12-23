using UnityEngine;

public static partial class Places
{
    /// <summary>A round building of n equal walls. gaps gives the doors and windows of each wall; wall 0 looks towards -Z and the numbers go counter-clockwise (east, north, west).</summary>
    private static void SpaceCentreRound(PlaceKit k, float x, float z, float radius, int n, float height, string outside, string inside, System.Func<int, float, PlaceKit.Gap[]> gaps)
    {
        for (int i = 0; i < n; i++)
        {
            float a = (i - 0.5f) * 2f * Mathf.PI / n, b = (i + 0.5f) * 2f * Mathf.PI / n, length = 2f * radius * Mathf.Sin(Mathf.PI / n);
            k.Wall(x + Mathf.Sin(a) * radius, z - Mathf.Cos(a) * radius, x + Mathf.Sin(b) * radius, z - Mathf.Cos(b) * radius, height, outside, inside, false, gaps(i, length));
        }
    }

    // ---------------------------------------------------------------- the space centre, eight minutes before the launch
    public static void SpaceCentre()
    {
        PlaceKit k = Begin("SpaceCentre", -31f, -28.4f, 40f);
        Sky("SpaceCentre", 36f, 200f, C(0.60f, 0.70f, 1f), 0.40f, C(0.17f, 0.21f, 0.35f), C(0.18f, 0.21f, 0.32f), C(0.12f, 0.13f, 0.18f), C(0.01f, 0.02f, 0.09f), C(0.06f, 0.10f, 0.26f), 1f, C(0.10f, 0.15f, 0.31f), 45f, 160f);
        Color cold = C(0.72f, 0.88f, 1f), blue = C(0.42f, 0.66f, 1f), warm = C(1f, 0.80f, 0.52f), alarm = C(1f, 0.52f, 0.30f);
        k.Ground(-130f, -130f, 130f, 130f, "leaf_dark"); k.Bounds(-37f, -33f, 36f, 38f); k.Road(-130f, 130f, -31f, 5f);
        k.Ground(-36f, -28.5f, 35f, -26f, "charcoal", 0.012f); k.Ground(-2f, -26f, 4f, 12f, "tile_b", 0.013f); k.Ground(-13f, 2f, 20f, 11f, "tile_b", 0.012f); k.Ground(-13f, 11f, 35f, 37f, "grey", 0.012f);

        // The pad. Everything points at the rocket
        k.Disc(8f, 23f, 10.6f, 10.6f, "charcoal", 0.018f, 0f); k.Disc(8f, 23f, 10f, 10f, "tile_b", 0.022f, 0f); k.Disc(8f, 23f, 6.2f, 6.2f, "orange", 0.026f, 0f); k.Disc(8f, 23f, 5.7f, 5.7f, "tile_b", 0.030f, 0f); k.Disc(8f, 23f, 3.2f, 3.2f, "charcoal", 0.034f, 0f);
        for (int i = 0; i < 12; i++) { float a = i * 30f; Vector3 p = new Vector3(8f, 0.04f, 23f) + Quaternion.Euler(0f, a, 0f) * Vector3.forward * 8f; k.Box(p, new Vector3(0.5f, 0.03f, 2.6f), i % 3 == 0 ? "red" : "cream", Quaternion.Euler(0f, a, 0f)); }
        k.Put("launch_gantry", 8f, 27.75f, 180f, 0f, false); k.Collider(new Vector3(8f, 4f, 27.75f), new Vector3(2.8f, 8f, 2.8f), Quaternion.identity);
        foreach (Vector3 p in new[] { new Vector3(-3.4f, 16.6f, 59f), new Vector3(19.6f, 16.6f, -61f), new Vector3(-3.4f, 31f, 125f), new Vector3(19.6f, 31f, -125f) })
        {
            k.Box(new Vector3(p.x, 4f, p.y), new Vector3(0.36f, 8f, 0.36f), "steel", null, true); k.Box(new Vector3(p.x, 0.4f, p.y), new Vector3(1.1f, 0.8f, 1.1f), "charcoal", null, true); k.Box(new Vector3(p.x, 8.2f, p.y), new Vector3(2.4f, 1.1f, 0.4f), "charcoal", Quaternion.Euler(24f, p.z, 0f)); k.Box(new Vector3(p.x, 8.2f, p.y) + Quaternion.Euler(24f, p.z, 0f) * Vector3.forward * 0.22f, new Vector3(2.1f, 0.8f, 0.06f), "white", Quaternion.Euler(24f, p.z, 0f));
            Vector3 l = Quaternion.Euler(0f, p.z, 0f) * Vector3.forward * 3f; k.Lamp(p.x + l.x, 7.6f, p.y + l.z, 34f, 18f, cold, false);
        }
        foreach (Vector2 t in new[] { new Vector2(27f, 27f), new Vector2(31.6f, 31f) }) { k.Put("silo", t.x, t.y, t.x * 20f); k.Box(new Vector3(t.x - 3.2f, 0.7f, t.y - 1.4f), new Vector3(4.4f, 0.24f, 0.24f), "iris_blue"); }
        k.Put("vat", 25.4f, 20f, 0f); k.Box(new Vector3(20.6f, 0.35f, 20.6f), new Vector3(7f, 0.3f, 0.3f), "red", null, true); k.Put("pallet_boxes", 28.4f, 20.6f, 20f); k.Fort(22.6f, 33.6f, 200f); k.Fort(-0.6f, 34f, 180f); k.Fort(-6f, 27f, 90f); k.Fort(29.4f, 14.6f, -90f); k.Fort(17.6f, 13.6f, 30f); k.Fort(15.6f, 25.4f, 100f); k.Fort(0.6f, 20.6f, -80f); k.Fort(33.2f, 23.6f, -90f); k.Coats(32f, -16.8f, -90f); k.Put("container_teal", -8.4f, 33.4f, 80f); k.Put("container_orange", 13.8f, 35.4f, 4f); k.Put("forklift", 1.4f, 30.4f, 130f); k.Put("golf_cart", -7f, 20.6f, 100f); k.Hide(-5f, 14.4f, 1.7f, 1.4f, false); k.Put("crate", -6.4f, 14.4f, 10f); k.Put("barrel_blue", -3.6f, 14.8f); k.Put("barrel_blue", -3.7f, 14f); k.Put("barrier", 1.2f, 13f, 10f); k.Put("barrier", 14.6f, 12.4f, -8f);

        // Mission control: a fan of desks in front of one enormous screen
        const float h = 6.4f;
        Vector2[] fan = { new Vector2(-32f, 15f), new Vector2(-32f, -3f), new Vector2(-20f, -7f), new Vector2(-13f, -1f), new Vector2(-13f, 13f), new Vector2(-20f, 19f) };
        PlaceKit.Gap[][] ways = { new PlaceKit.Gap[0], new[] { PlaceKit.Door(9.4f, 11f, 2.4f) }, new[] { PlaceKit.Door(3.8f, 5.6f, 2.6f) }, new[] { PlaceKit.Window(0.8f, 4.6f, 1f, 3.4f), PlaceKit.Door(5.6f, 8.4f, 3f), PlaceKit.Window(9.4f, 13.2f, 1f, 3.4f) }, new[] { PlaceKit.Door(3.6f, 5.4f, 2.6f) }, new[] { PlaceKit.Window(5f, 9f, 3.4f, 4.6f) } };
        for (int i = 0; i < 6; i++) k.Wall(fan[i].x, fan[i].y, fan[(i + 1) % 6].x, fan[(i + 1) % 6].y, h, "white", i == 0 ? "navy_dark" : "navy", false, ways[i]);
        TrainStationPoly(k, 0.022f, "charcoal", null, fan); TrainStationPoly(k, 5.9f, null, "navy_dark", fan); TrainStationPoly(k, 6.4f, "steel", null, fan); k.Collider(new Vector3(-21f, 6.2f, 6f), new Vector3(17f, 0.1f, 20f), Quaternion.identity); k.Disc(-32f, 6f, 5.4f, 5.4f, "navy_dark", 0.018f, 0f);
        k.Box(new Vector3(-31.8f, 3.5f, 6f), new Vector3(0.12f, 4.2f, 13.6f), "ink"); k.Box(new Vector3(-31.72f, 3.5f, 6f), new Vector3(0.06f, 3.9f, 7.4f), "iris_blue");
        foreach (Vector3 c in new[] { new Vector3(7.4f, 4.2f, 1.4f), new Vector3(8f, 3f, 0.8f), new Vector3(5.6f, 4.3f, 1.7f), new Vector3(5.2f, 3.1f, 1f), new Vector3(3.6f, 2.6f, 0.9f), new Vector3(3.9f, 4.1f, 1f) }) k.Box(new Vector3(-31.67f, c.y, c.x), new Vector3(0.04f, c.z * 0.7f, c.z), "leaf", Quaternion.Euler(c.x * 17f % 30f, 0f, 0f));
        for (int i = 0; i < 22; i++) k.Box(new Vector3(-31.63f, 3.5f + Mathf.Sin(i * 0.42f) * 1.3f, 2.6f + i * 0.324f), new Vector3(0.04f, 0.09f, 0.16f), i == 13 ? "red" : "mustard");
        foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 4; i++) { k.Box(new Vector3(-31.7f, 4.9f - i * 0.95f, 6f + s * 5.3f), new Vector3(0.05f, 0.78f, 2.7f), (i + s) % 3 == 0 ? "teal" : "leaf_dark"); k.Box(new Vector3(-31.66f, 4.9f - i * 0.95f, 6f + s * 5.3f - 0.6f + i * 0.2f), new Vector3(0.03f, 0.12f, 1.1f + i * 0.2f), i == 1 ? "red" : "leaf"); }
        k.Box(new Vector3(-31.7f, 5.7f, 6f), new Vector3(0.1f, 0.36f, 3.4f), "red"); for (int i = 0; i < 6; i++) k.Box(new Vector3(-31.62f, 5.7f, 4.6f + i * 0.56f), new Vector3(0.05f, 0.2f, 0.3f), "cream");
        void Console(float r, float a, params Item[] goods)
        {
            float x = -32f + r * Mathf.Cos(a * Mathf.Deg2Rad), z = 6f + r * Mathf.Sin(a * Mathf.Deg2Rad);
            if (goods.Length == 0) k.Put("mission_console", x, z, 90f - a); else k.Stand("mission_console", x, z, 90f - a, 0.78f, 2.6f, 0.26f, false, 1.05f, goods);
            Vector3 c = new Vector3(x, 0f, z) + Quaternion.Euler(0f, 90f - a, 0f) * new Vector3(0.9f, 0f, 1.1f); if (r < 15f) k.Put("office_chair", c.x, c.z, a * 7f + 200f);
        }
        Console(7.2f, -27f); Console(7.2f, 0f, I("Laptop"), I("Noodles")); Console(7.2f, 27f); Console(11.8f, -25.5f, I("Laptop")); Console(11.8f, -8.5f); Console(11.8f, 8.5f, I("Noodles"), I("Soda")); Console(11.8f, 25.5f, I("Laptop")); Console(16f, -24f); Console(16f, 24f, I("Laptop"), I("Donuts"));
        k.Hide(-26.4f, 6f, 1.1f, 2.4f, false); k.Hide(-22.6f, 10.5f, 1.1f, 2f, false, -25f); k.Hide(-22.6f, 1.5f, 1.1f, 2f, false, 25f); k.Put("water_cooler", -14f, 11.6f, -90f); k.Put("plant", -14.1f, 0.6f); k.Put("vending", -21.6f, 17.4f, 164f); k.Put("arcade", -23.4f, 16.9f, 164f); k.Put("copier", -28.6f, 14.8f, 164f); k.Put("coffee_table", -29.6f, -2f, 70f); k.Coats(-26.2f, -3.4f, -18f);
        k.Lamp(-27f, 5.2f, 6f, 13f, 13f, blue, false); k.Lamp(-18f, 5.2f, 2f, 9f, 11f, cold, false); k.Lamp(-18f, 5.2f, 11f, 9f, 11f, cold, false);

        // The museum: a round glass pavilion with the capsule that came back
        SpaceCentreRound(k, -11f, -18f, 7.4f, 12, 4.4f, "white", "white", (i, l) => i == 0 || i == 4 || i == 8 ? new[] { PlaceKit.Door(0.7f, l - 0.7f, 2.9f) } : new[] { PlaceKit.Window(0.3f, l - 0.3f, 0.5f, 3.6f) });
        k.Disc(-11f, -18f, 7.1f, 7.1f, "navy", 0.020f, 0f); k.Disc(-11f, -18f, 3.4f, 3.4f, "gold", 0.024f, 0f); k.Disc(-11f, -18f, 3.2f, 3.2f, "charcoal", 0.028f, 0f);
        for (int i = 0; i < 12; i++)
        {
            Vector3 R(float a, float r, float y) => new Vector3(-11f + Mathf.Sin(a * Mathf.Deg2Rad) * r, y, -18f + Mathf.Cos(a * Mathf.Deg2Rad) * r); float a0 = i * 30f - 15f, a1 = a0 + 30f;
            k.Face(i % 2 == 0 ? "white" : "orange", R(a0, 7.9f, 4.5f), R(a1, 7.9f, 4.5f), R(a1, 3.4f, 5.6f), R(a0, 3.4f, 5.6f)); k.Face("navy", R(a1, 7.9f, 4.45f), R(a0, 7.9f, 4.45f), R(a0, 3.4f, 5.4f), R(a1, 3.4f, 5.4f)); k.Face(null, R(a1, 3.4f, 5.6f), R(a0, 3.4f, 5.6f), R(0f, 0f, 7f)); k.Face(null, R(a0, 3.4f, 5.6f), R(a1, 3.4f, 5.6f), R(0f, 0f, 7f));
        }
        k.Collider(new Vector3(-11f, 4.6f, -18f), new Vector3(11f, 0.1f, 11f), Quaternion.identity); k.Put("space_capsule", -11f, -18f, 180f); foreach (float a in new[] { 60f, 180f, 300f }) { Vector3 p = new Vector3(-11f, 0f, -18f) + Quaternion.Euler(0f, a, 0f) * Vector3.forward * 2.75f; k.Put("rope_post", p.x, p.z, a); }
        k.Put("space_suit", -16.6f, -20.2f, 60f); k.Put("space_suit", -8.4f, -12.6f, 200f); k.Put("moon_cheese", -5.6f, -15.8f, 0f, 0.96f, false); k.Put("pedestal", -5.6f, -15.8f); k.Table("table_farm", -7f, -22f, -45f, false, I("ToyRobot"), I("Noodles")); k.Put("display", -14f, -23f, 30f, 0f, true, 0.8f); k.Coats(-16.2f, -15.4f, 60f); k.Lamp(-11f, 4.3f, -14.4f, 8f, 10f, warm, false); k.Lamp(-11f, 4.3f, -21.6f, 8f, 10f, warm, false);

        // Astronaut training, with the canteen in front
        Vector2[] hall = { new Vector2(6f, -24f), new Vector2(27f, -24f), new Vector2(33f, -18f), new Vector2(33f, -7f), new Vector2(6f, -7f) };
        k.Wall(6f, -24f, 27f, -24f, 5.4f, "steel", "wall", true, PlaceKit.Window(1f, 5.6f, 1.2f, 3f), PlaceKit.Window(10f, 18f, 3f, 4.4f)); k.Wall(27f, -24f, 33f, -18f, 5.4f, "steel", "wall", true, PlaceKit.Door(3f, 4.8f, 2.6f)); k.Wall(33f, -18f, 33f, -7f, 5.4f, "steel", "wall", true, PlaceKit.Window(2f, 9f, 3f, 4.4f)); k.Wall(33f, -7f, 6f, -7f, 5.4f, "steel", "wall", true, PlaceKit.Window(2f, 6f, 1.2f, 3f), PlaceKit.Door(8f, 10.4f, 3f), PlaceKit.Door(20.4f, 22.2f, 2.6f)); k.Wall(6f, -7f, 6f, -24f, 5.4f, "steel", "wall", true, PlaceKit.Window(1f, 5f, 1.2f, 3f), PlaceKit.Door(7f, 9.4f, 3f), PlaceKit.Window(11f, 15.6f, 1.2f, 3f));
        k.Wall(14f, -24f, 14f, -7f, 4.8f, "wall", "wall", true, PlaceKit.Door(3f, 5f, 2.6f), PlaceKit.Window(6.4f, 10.6f, 1f, 2.8f), PlaceKit.Door(12.2f, 14.2f, 2.6f)); k.Tiles(6f, -24f, 14f, -7f, 1f, "white", "teal"); TrainStationPoly(k, 0.016f, "tan", null, hall); TrainStationPoly(k, 4.8f, null, "steel", hall); TrainStationPoly(k, 5.4f, "charcoal", null, hall); k.Collider(new Vector3(19f, 5.1f, -15f), new Vector3(24f, 0.1f, 15f), Quaternion.identity);
        k.Disc(22.6f, -15.2f, 4.7f, 4.7f, "orange", 0.022f, 0f); k.Disc(22.6f, -15.2f, 4.5f, 4.5f, "charcoal", 0.026f, 0f); k.Put("centrifuge", 22.6f, -15.2f, 28f, 0f, false); k.Collider(new Vector3(22.6f, 1f, -15.2f), new Vector3(1.6f, 2f, 1.6f), Quaternion.identity); k.Collider(new Vector3(22.6f, 1.2f, -15.2f), new Vector3(7.4f, 1.5f, 1.6f), Quaternion.Euler(0f, 28f, 0f));
        k.Counter(8.6f, -20.8f, 0f, 3.8f, 0.8f, 1.05f, "orange", "white", false, I("Noodles")); k.Hide(8.6f, -22.4f, 3f, 1.5f, false); k.Put("kitchen", 12.2f, -23.5f, 0f, 0f, true, 0.9f); k.Table("table_plain", 9f, -14.4f, 90f, false, I("Noodles"), I("Marshmallows")); k.Put("booth", 12.8f, -14.4f, 0f); k.Put("booth", 7.2f, -10.4f, 0f, 0f, true, 0.9f); k.Put("vending", 13.3f, -10.4f, -90f); k.Put("board_cup", 9.8f, -23.86f, 0f, 3.4f, false, 0.6f); k.Put("board_popcorn", 13.86f, -7.9f, -90f, 3.4f, false, 0.4f);
        k.Coats(16f, -22.6f, 0f); k.Coats(18.6f, -22.6f, 8f); k.Put("space_suit", 21.4f, -23.1f, 0f); k.Put("space_suit", 23f, -23.1f, 0f); k.Put("wardrobe", 24.8f, -23.4f, 0f); k.Table("table_plain", 31.4f, -13.6f, -90f, false, I("ToyRobot"), I("Radio")); k.Put("lounger", 30.6f, -9.4f, 200f); k.Put("lounger", 28.8f, -9f, 180f); k.Fort(15.8f, -13.4f, -90f); k.Put("bicycle", 20f, -8.4f, 90f); k.Put("board_camera", 17.4f, -7.14f, 180f, 3.2f, false, 0.7f); k.Lamp(9.8f, 4.7f, -15f, 9f, 11f, warm); k.Lamp(18f, 4.7f, -12f, 9f, 11f, cold); k.Lamp(27f, 4.7f, -17f, 9f, 11f, cold);

        // Clean room: hair nets on. A satellite, robots and very white walls
        k.Wall(20f, -3f, 34f, -3f, 4.6f, "white", "white", false, PlaceKit.Window(1f, 5f, 1f, 3.2f), PlaceKit.Door(10f, 11.6f, 2.4f)); k.Wall(34f, -3f, 34f, 9.6f, 4.6f, "white", "white", false, PlaceKit.Window(2f, 6f, 1f, 3.2f)); k.Wall(34f, 9.6f, 24f, 9.6f, 4.6f, "white", "white", false, PlaceKit.Window(1f, 5.6f, 1f, 3.2f), PlaceKit.Door(7.4f, 9f, 2.4f)); k.Wall(24f, 9.6f, 20f, 5.6f, 4.6f, "white", "white", false, PlaceKit.Window(1f, 4.6f, 1f, 3.2f)); k.Wall(20f, 5.6f, 20f, -3f, 4.6f, "white", "white", false, PlaceKit.Door(3.4f, 5.4f, 2.4f));
        k.Wall(23.4f, -3f, 23.4f, 5f, 3.6f, "white", "shirt_blue", false, PlaceKit.Window(0.6f, 2.4f, 1f, 2.4f), PlaceKit.Door(5.8f, 7.4f, 2.4f));
        Vector2[] clean = { new Vector2(20f, -3f), new Vector2(34f, -3f), new Vector2(34f, 9.6f), new Vector2(24f, 9.6f), new Vector2(20f, 5.6f) }; TrainStationPoly(k, 0.02f, "white", null, clean); TrainStationPoly(k, 4.2f, null, "white", clean); TrainStationPoly(k, 4.6f, "steel", null, clean); k.Collider(new Vector3(28f, 4.4f, 3f), new Vector3(12f, 0.1f, 11f), Quaternion.identity); k.Tiles(20f, -3f, 23.4f, 5f, 0.8f, "shirt_blue", "white", 0.024f);
        k.Box(new Vector3(28.8f, 0.4f, 3.4f), new Vector3(2.2f, 0.8f, 2.2f), "steel", null, true); k.Box(new Vector3(28.8f, 1.7f, 3.4f), new Vector3(1.5f, 1.8f, 1.5f), "gold", Quaternion.Euler(0f, 20f, 0f), true); k.Box(new Vector3(28.8f, 2.8f, 3.4f), new Vector3(0.8f, 0.4f, 0.8f), "charcoal", Quaternion.Euler(0f, 20f, 0f)); foreach (int s in new[] { -1, 1 }) { Vector3 o = Quaternion.Euler(0f, 20f, 0f) * Vector3.right * s; k.Box(new Vector3(28.8f, 1.9f, 3.4f) + o * 1f, new Vector3(0.6f, 0.08f, 0.08f), "steel", Quaternion.Euler(0f, 20f, 0f)); for (int i = 0; i < 2; i++) k.Box(new Vector3(28.8f, 1.9f, 3.4f) + o * (1.62f + i * 0.74f), new Vector3(0.68f, 1.2f, 0.05f), i == 0 ? "iris_blue" : "navy", Quaternion.Euler(0f, 20f, 0f)); }
        k.Counter(28.4f, -1.9f, 0f, 3.6f, 0.8f, 0.9f, "steel", "white", false, I("ToyRobot"), I("Laptop")); k.Counter(33f, 4.4f, -90f, 3.6f, 0.8f, 0.9f, "steel", "white", false, I("ToyRobot"), I("Headphones")); k.Put("desk", 31.6f, 8.2f, 180f, 0f, true, 0.9f); BagPickup bag = k.Bag(31.6f, 0.9f, 8.2f); k.Coats(24.7f, -1.6f, 0f); k.Hide(28.8f, 5.6f, 2.2f, 1.2f, false); k.Put("space_suit", 20.9f, -2.2f, 45f); k.Put("water_cooler", 22.9f, 1.4f, -90f); k.Put("bin", 20.8f, 4.6f); k.Lamp(21.7f, 4.1f, 1f, 5f, 7f, blue); k.Lamp(28.6f, 4.1f, 0.6f, 10f, 11f, cold); k.Lamp(29f, 4.1f, 6.8f, 7f, 9f, cold);

        // Outside: a covered way, antennas and an old lawn
        for (int i = 0; i < 7; i++) { foreach (int s in new[] { -1, 1 }) k.Box(new Vector3(1f + s * 2.6f, 1.5f, -23f + i * 4.6f), new Vector3(0.18f, 3f, 0.18f), "steel", null, true); if (i < 6) k.Box(new Vector3(1f, 3.1f, -20.7f + i * 4.6f), new Vector3(5.6f, 0.14f, 4.5f), i % 2 == 0 ? "white" : "steel", null, true); }
        foreach (float z in new[] { -20.7f, -11.5f, -2.3f }) { k.Box(new Vector3(1f, 3f, z), new Vector3(0.2f, 0.06f, 2.4f), "white"); k.Lamp(1f, 2.9f, z, 5f, 9f, blue, false); }
        k.Put("sign_space", 1f, -26.2f, 180f, 3.7f, false); foreach (int s in new[] { -1, 1 }) k.Box(new Vector3(1f + s * 4.6f, 1.7f, -26f), new Vector3(0.3f, 3.4f, 0.3f), "navy", null, true); k.Put("moon_dish", -28f, 28f, 140f, 0f, true, 1.3f); k.Put("moon_dish", -20.6f, 32.6f, 170f); k.Put("moon_dish", -33.4f, 21.4f, 120f);
        k.Path("tile_b", 2.2f, new Vector2(-2f, -17f), new Vector2(-4.4f, -18f)); k.Path("tile_b", 2f, new Vector2(-2f, -4f), new Vector2(-11f, -4.6f), new Vector2(-15.4f, -5f)); k.Path("tile_b", 1.8f, new Vector2(-14.6f, 17.8f), new Vector2(-19f, 25f), new Vector2(-24f, 26.6f)); k.Path("tile_b", 2f, new Vector2(-11f, -26f), new Vector2(-11f, -25f));
        k.Put("car_cream", -24f, -22.6f, 0f); k.Put("car_navy", -27.4f, -22.6f, 180f); k.Put("car_red", -20.6f, -22.6f, 0f); k.Put("van", -34f, -22f, 0f); k.Put("bench", -4f, -1f, 0f); k.Put("bench", -8f, -7.6f, 160f); k.Put("bin", -2.7f, -9f); k.Put("fountain", -7f, 0.6f, 0f, 0f, true, 0.9f); k.Put("moon_rocket", -24f, -13.4f, 30f, 0f, true, 0.42f); k.Disc(-24f, -13.4f, 2.6f, 2.6f, "cream", 0.016f, 0f);        // the first rocket, still a good climbing frame
        foreach (Vector3 b in new[] { new Vector3(-30.4f, -19f, 90f), new Vector3(-24f, -18.8f, 5f), new Vector3(-19.6f, -10.4f, 20f), new Vector3(-30f, -9f, 0f), new Vector3(-34.4f, 2f, 90f), new Vector3(-5f, -11f, 90f), new Vector3(-34.4f, 12f, 90f), new Vector3(-26f, 21f, 10f), new Vector3(-16.4f, 27.6f, 60f), new Vector3(5.6f, -4.6f, 0f), new Vector3(-20f, -27f, 0f), new Vector3(-7f, -27.2f, 0f), new Vector3(8f, -27.2f, 0f), new Vector3(21f, -27f, 0f), new Vector3(6.6f, 8.8f, 0f), new Vector3(31f, -26.8f, 0f), new Vector3(11.6f, -4.4f, 0f), new Vector3(16.4f, 0.4f, 90f), new Vector3(-12f, 32f, 90f), new Vector3(-32f, 34f, 0f), new Vector3(-10.4f, 10.8f, 80f) }) k.Bush(b.x, b.y, b.z);
        k.Put("golf_cart", 9f, 0f, 60f); k.Put("moon_dish", 14f, 3.6f, 200f, 0f, true, 0.6f); k.Put("streetlamp", -30f, -26.4f, 180f); k.Lamp(-30f, 6f, -27f, 14f, 13f, warm, false); k.Streetlamp(-16.4f, 22.4f, 200f, warm, 16f); k.Streetlamp(34.4f, -27f, -90f, warm, 16f); k.Lamp(-26f, 4f, 26f, 9f, 11f, alarm, false);
        k.Fence(-36.4f, -25.6f, -14f, -25.6f, "barrier", 2.3f); k.Fence(7f, -25.6f, 35.4f, -25.6f, "barrier", 2.3f); k.Fence(-36.4f, -25.6f, -36.4f, 37.4f, "barrier", 2.3f); k.Fence(35.4f, -25.6f, 35.4f, 37.4f, "barrier", 2.3f); k.Fence(-36.4f, 37.4f, 35.4f, 37.4f, "barrier", 2.3f);
        k.Camera(-13.4f, 5f, 12.4f, 235f); k.Camera(-31.4f, 5.6f, -2.4f, 60f); k.Camera(14.4f, 4.2f, -7.4f, 135f); k.Camera(33.6f, 3.8f, -2.6f, -45f); k.Camera(5.8f, 5f, 26.2f, 200f); k.Camera(-4.8f, 3.8f, -21.8f, 300f); k.Camera(19.7f, 4f, 5f, 260f);

        foreach (Vector3 t in new[] { new Vector3(-33f, -14f, 1.1f), new Vector3(-22f, 24.8f, 1f), new Vector3(-34f, 30f, 1.2f), new Vector3(-16f, 35f, 1.1f) }) k.Tree("pine", t.x, t.y, t.z);
        k.Forest(38, 0f, 0f, 52f, 54f, -100f, 100f, "pine"); k.Hill(-70f, 90f, 50f, 16f, "leaf_dark"); k.Hill(30f, 105f, 60f, 20f, "leaf_dark"); k.Hill(96f, 50f, 46f, 14f, "leaf_dark"); k.Tower(-40f, -52f, 26f, 12f, 9f, "steel", "navy", true); k.Tower(-6f, -54f, 20f, 14f, 24f, "white", "red_dark", true); k.Tower(28f, -52f, 24f, 12f, 11f, "navy", "charcoal", true);
        k.Wild(491, 40, -36f, -25f, -3f, 37f, "grass_tall", "flowers"); k.Wild(492, 24, -60f, 40f, 60f, 60f, "grass_tall", "bush"); k.Lawn(-56f, -28f, 56f, 58f, 0.18f, "leaf_dark", "leaf");
        k.Sky(new Rect(-41f, -37f, 81f, 79f), true, false, Weather.EKind.Sunny, Weather.EKind.Breezy, Weather.EKind.Cloudy, Weather.EKind.Fog, Weather.EKind.Rain);
        Getaway rocket = k.Vehicle("moon_rocket", 8f, 23f, 0f, new Vector3(0f, 6.4f, -15f), "Blast off", "There is a rocket on the pad. The engine is warm. You know what to do.", 0f, 9f, 0f, false, 0f);
        End(k, "SpaceCentre", rocket, k.Point("Checkout", 8.6f, -18.6f, 180f), k.Point("Exit", 1f, -28.6f, 0f), bag, k.Area(-15.4f, 6f, 2f, 9f), k.Area(-21.4f, 6f, 3f, 3f), k.Area(10f, -11.6f, 2.4f, 3f), k.Area(18f, -9.4f, 5f, 2f), k.Area(28f, -20f, 2f, 2f), k.Area(25.6f, 1f, 2f, 3f), k.Area(1f, -8f, 4f, 26f), k.Area(4f, 9f, 18f, 3f), k.Area(8f, 17f, 14f, 3f), k.Area(-1f, 24f, 4f, 8f), k.Area(-11f, -21.8f, 3f, 1.4f), k.Area(-22f, -17.6f, 10f, 2f));
    }
}
