using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- Lucky Pins Lanes, just after sunset
    public static void BowlingAlley()
    {
        PlaceKit k = Begin("BowlingAlley", -25f, -19f, 35f);
        Sky("BowlingAlley", 7f, -70f, C(1f, 0.56f, 0.52f), 0.55f, C(0.30f, 0.27f, 0.46f), C(0.38f, 0.27f, 0.38f), C(0.18f, 0.16f, 0.22f), C(0.10f, 0.08f, 0.28f), C(0.52f, 0.28f, 0.48f), 0.6f, C(0.92f, 0.50f, 0.46f), 45f, 160f);
        k.Ground(-130f, -130f, 130f, 130f, "olive");
        k.Bounds(-31f, -29.6f, 31f, 33.6f);
        k.Road(-130f, 130f, -26f);
        k.Ground(-31f, -22.4f, 31f, -12f, "charcoal", 0.012f); k.Ground(-31f, 24.6f, 31f, 34f, "charcoal", 0.012f); k.NoGrass(-21.4f, -9.4f, -4f, 8f); k.Tiles(-60f, -22.5f, 60f, -20.4f, 1.05f, "grey", "steel", 0.03f);
        Color warm = C(1f, 0.80f, 0.55f), rose = C(1f, 0.52f, 0.62f), mint = C(0.55f, 1f, 0.86f), cold = C(0.75f, 0.88f, 1f);
        Hills(k, "olive", 118f);

        // A long hall for the lanes, a machine room across its end, a round bar on the left and a gallery behind that
        const float low = 4.4f, high = 5.6f;
        k.Wall(-4f, -15f, 21f, -15f, low, "teal", "cream", false, PlaceKit.Window(1f, 3.4f, 0.6f, 3f), PlaceKit.Door(4.2f, 7.2f, 2.8f), PlaceKit.Window(8f, 11.2f, 0.6f, 3f), PlaceKit.Window(14f, 17.5f, 0.9f, 3f), PlaceKit.Window(19f, 23f, 0.9f, 3f));
        k.Wall(21f, -15f, 21f, -8f, low, "teal", "mustard", false, PlaceKit.Door(3f, 4.6f, 2.4f)); k.Wall(8f, -15f, 8f, -8f, low, "mustard", "cream", false, PlaceKit.Door(4f, 5.6f, 2.4f)); k.Wall(-4f, -8f, -4f, -15f, low, "teal", "cream", false, PlaceKit.Window(1.6f, 5.2f, 0.9f, 3f));
        k.Wall(-4f, -8f, 21f, -8f, high, "cream", "teal", false, PlaceKit.Door(1.5f, 4.5f, 3f), PlaceKit.Door(8f, 11f, 3f), PlaceKit.Door(21f, 23f, 2.6f));
        k.Wall(21f, -8f, 21f, 18.2f, high, "teal", "maroon", false, PlaceKit.Door(9f, 10.6f, 2.4f), PlaceKit.Window(14f, 22f, 3.2f, 4.4f)); k.Wall(-4f, 18.2f, -4f, -8f, high, "teal", "maroon", false, PlaceKit.Door(7.2f, 8.8f, 2.4f), PlaceKit.Door(17.6f, 20.8f, 2.8f));
        k.Wall(-4f, 18.2f, 21f, 18.2f, high, "ink", "grey", false, PlaceKit.Door(0.3f, 1.9f, 2.4f), PlaceKit.Door(10.7f, 12.3f, 2.4f), PlaceKit.Door(20.7f, 22.2f, 1.35f));
        k.Wall(21f, 18.2f, 21f, 24.5f, low, "teal", "grey", false); k.Wall(21f, 24.5f, -19f, 24.5f, low, "teal", "grey", false, PlaceKit.Door(3.6f, 5.2f, 2.4f), PlaceKit.Door(16.5f, 20f, 3.2f), PlaceKit.Window(32f, 36f, 1f, 2.6f));
        k.Wall(-19f, 24.5f, -19f, 8f, low, "teal", "navy", false, PlaceKit.Window(9.5f, 13.5f, 1.2f, 3f)); k.Wall(-19f, 8f, -7f, 8f, low, "teal", "navy", false, PlaceKit.Door(4.4f, 7.6f, 2.8f)); k.Wall(-7f, 8f, -7f, 24.5f, low, "teal", "navy", false, PlaceKit.Door(5f, 6.6f, 2.4f), PlaceKit.Door(12f, 13.6f, 2.4f)); k.Wall(-19f, 18.2f, -7f, 18.2f, low, "navy", "wood", false, PlaceKit.Door(2f, 3.6f, 2.4f));
        Vector2[] ring = BowlingAlleyRing(-13f, -1f, 7f);
        PlaceKit.Gap[][] gaps = { new[] { PlaceKit.Door(1.7f, 4.1f, 2.7f) }, new[] { PlaceKit.Window(0.9f, 4.9f, 0.6f, 3.2f) }, new[] { PlaceKit.Door(1.3f, 4.5f, 2.8f) }, new PlaceKit.Gap[0], new[] { PlaceKit.Door(1.3f, 4.5f, 2.8f) }, new[] { PlaceKit.Window(0.9f, 4.9f, 0.6f, 3.2f) }, new[] { PlaceKit.Window(0.9f, 4.9f, 0.6f, 3.2f) }, new[] { PlaceKit.Window(0.9f, 4.9f, 0.6f, 3.2f) } };
        for (int i = 0; i < 8; i++) k.Wall(ring[i].x, ring[i].y, ring[(i + 1) % 8].x, ring[(i + 1) % 8].y, low, "red", "teal", false, gaps[i]);
        k.Wall(-5.9f, -2.7f, -4.1f, -2.7f, 3.4f, "teal", "teal", false); k.Wall(-4.1f, 0.7f, -5.9f, 0.7f, 3.4f, "teal", "teal", false); k.Wall(-11.3f, 6.1f, -11.3f, 7.9f, 3.4f, "teal", "teal", false); k.Wall(-14.7f, 7.9f, -14.7f, 6.1f, 3.4f, "teal", "teal", false);
        k.Slab(-6f, -2.7f, -4f, 0.7f, 3.3f, 0.12f, "cream"); k.Slab(-14.7f, 6f, -11.3f, 8f, 3.3f, 0.12f, "cream");
        k.Tiles(-3.9f, -14.9f, 8f, -8f, 1f, "cream", "teal"); k.Tiles(8f, -14.9f, 20.9f, -8f, 1f, "mustard", "cream"); k.Tiles(-3.9f, -8f, 20.9f, 1.6f, 1.2f, "maroon", "red_dark"); k.Ground(-3.9f, 1.6f, 20.9f, 18.2f, "wood", 0.02f); for (int i = 0; i < 21; i++) k.Ground(-3.4f + i * 1.2f, 1.6f, -3.36f + i * 1.2f, 6f, "wood_dark", 0.024f);
        k.Tiles(-7f, 18.2f, 20.9f, 24.4f, 1.6f, "grey", "tile_b"); k.Tiles(-18.9f, 8f, -7f, 18.2f, 1f, "navy", "navy_dark"); k.Tiles(-18.9f, 18.2f, -7f, 24.4f, 0.8f, "wood", "tan"); k.Tiles(-6.1f, -2.7f, -4f, 0.7f, 0.8f, "ink", "cream", 0.026f); k.Tiles(-14.7f, 5.9f, -11.3f, 8f, 0.8f, "ink", "cream", 0.026f);
        for (int i = 0; i < 14; i++) for (int j = 0; j < 14; j++) { float x = -19.5f + i, z = -7.5f + j; if ((i + j) % 2 == 0 && Mathf.Abs(x + 13f) + Mathf.Abs(z + 1f) < 9f) k.Ground(x - 0.5f, z - 0.5f, x + 0.5f, z + 0.5f, "ink", 0.028f); } for (int i = 0; i < 8; i++) k.Face("cream", new Vector3(-13f, 0.022f, -1f), new Vector3(ring[(i + 1) % 8].x, 0.022f, ring[(i + 1) % 8].y), new Vector3(ring[i].x, 0.022f, ring[i].y));
        k.Slab(-4f, -8f, 21f, 18.2f, 5.3f, 0.12f, "navy"); k.Slab(-4f, -8f, 21f, 18.2f, 5.5f, 0.1f, "charcoal"); k.Slab(-4f, -15f, 21f, -8f, 4.1f, 0.12f, "cream"); k.Slab(-4f, -15f, 21f, -8f, 4.3f, 0.1f, "charcoal"); k.Slab(-7f, 18.2f, 21f, 24.5f, 4.1f, 0.12f, "grey"); k.Slab(-7f, 18.2f, 21f, 24.5f, 4.3f, 0.1f, "charcoal"); k.Slab(-19f, 8f, -7f, 24.5f, 4.1f, 0.12f, "navy_dark"); k.Slab(-19f, 8f, -7f, 24.5f, 4.3f, 0.1f, "charcoal");

        // The round bar wears a stack of drums with a giant pin on top
        BowlingAlleyDrum(k, -13f, -1f, 8.4f, 8.4f, 4.35f, 4.75f, "cream"); BowlingAlleyDrum(k, -13f, -1f, 6.4f, 5.8f, 4.75f, 5.7f, "red"); BowlingAlleyDrum(k, -13f, -1f, 3.4f, 3f, 5.7f, 6.5f, "mustard"); k.Collider(new Vector3(-13f, 4.5f, -1f), new Vector3(13.4f, 0.3f, 13.4f), Quaternion.identity);
        k.Put("bowl_pin_big", -13f, -1f, 0f, 6.45f, false, 1.25f); for (int i = 0; i < 24; i++) { float a = i * 15f * Mathf.Deg2Rad; k.Box(new Vector3(-13f + Mathf.Cos(a) * 8.45f, 4.55f, -1f + Mathf.Sin(a) * 8.45f), Vector3.one * 0.17f, i % 2 == 0 ? "mustard" : "white"); } k.Lamp(-13f, 8.4f, -7.2f, 9f, 10f, rose, false);
        // Front: a flying canopy, the sign, and the road sign with its own pin
        k.Slab(-3.2f, -18.6f, 7f, -15f, 3.35f, 0.24f, "red"); k.Box(new Vector3(1.9f, 3.46f, -18.65f), new Vector3(10.4f, 0.3f, 0.1f), "mustard"); foreach (float x in new[] { -2.8f, 6.6f }) k.Box(new Vector3(x, 1.7f, -18.2f), new Vector3(0.16f, 3.5f, 0.16f), "white", Quaternion.Euler(0f, 0f, x > 0f ? -8f : 8f), true); k.Box(new Vector3(1.9f, 4.9f, -15.06f), new Vector3(9.4f, 1.8f, 0.3f), "navy"); k.Put("sign_bowling", 1.9f, -15.23f, 180f, 4.95f, false);
        for (int i = 0; i < 17; i++) k.Box(new Vector3(-3f + i * 0.61f, 3.3f, -18.5f), Vector3.one * 0.15f, i % 2 == 0 ? "white" : "mustard"); k.Lamp(1.9f, 3.9f, -17f, 11f, 10f, warm, false); k.Put("board_donut", 13.7f, -15.15f, 180f, 3.72f, false, 0.6f); k.Put("board_cup", 18f, -15.15f, 180f, 3.72f, false, 0.6f);
        k.Box(new Vector3(12.6f, 0.3f, -19.2f), new Vector3(2.4f, 0.6f, 1.4f), "cream", null, true); foreach (int s in new[] { -1, 1 }) k.Box(new Vector3(12.6f + s * 0.8f, 3.4f, -19.2f), new Vector3(0.18f, 6.2f, 0.18f), "charcoal"); k.Box(new Vector3(12.6f, 5.6f, -19.2f), new Vector3(4.2f, 1.3f, 0.5f), "teal", Quaternion.Euler(0f, 0f, 7f)); k.Box(new Vector3(12.6f, 4.2f, -19.2f), new Vector3(3.2f, 0.9f, 0.5f), "mustard", Quaternion.Euler(0f, 0f, -4f)); k.Put("bowl_pin_big", 12.6f, -19.2f, 0f, 6.3f, false, 0.8f); k.Put("board_wanted", 12.6f, -19.48f, 180f, 5.6f, false, 0.55f); k.Put("board_popcorn", 12.6f, -18.93f, 0f, 5.6f, false, 0.55f);

        // Lobby: the shoe counter
        k.Counter(-1.6f, -11.4f, 90f, 4.4f, 0.8f, 1.05f, "red", "cream", false, I("Sneakers"), I("Sneakers"), I("Soda")); k.Put("bowl_shoes", -3.6f, -11.6f, 90f); k.Put("rope_post", 1f, -9.4f, 90f); k.Put("rope_post", 1f, -12.4f, 90f); k.Put("sofa", 6.4f, -13.9f, 0f); k.Put("plant", 7.3f, -8.7f); k.Put("vending", 7.45f, -11.9f, -90f); k.Put("bin", -2.9f, -14.3f); k.Put("board_wanted", 2.4f, -8.17f, 180f, 3.5f, false, 0.65f); k.Coats(2.6f, -9.4f, 20f); k.Put("rug", 1.9f, -13.2f, 0f, 0.03f, false, 0.9f);
        k.Lamp(2f, 4f, -11.4f, 10f, 11f, warm); k.Camera(7.6f, 3.4f, -14.6f, -45f);

        // Birthday room: two hot dogs per guest, and a cup for the winner
        k.Stand("banquet", 12.4f, -11.2f, 0f, 0.79f, 3.2f, 0.36f, true, 1.05f, I("HotDog"), I("Cake"), I("HotDog")); k.Stand("pedestal", 19.9f, -9.2f, -90f, 0.96f, 0.62f, 0f, false, 1f, I("Trophy")); k.Row("chair_red", 11f, -9.2f, 180f, 3, 1.3f, 0f); foreach (Vector2 p in new[] { new Vector2(9f, -14.2f), new Vector2(16.2f, -8.8f), new Vector2(20.2f, -14.2f) }) k.Put("balloons", p.x, p.y, p.x * 40f, 0f, false); k.Put("bunting", 13f, -9.6f, 0f, 0.4f, false); k.Put("bunting", 17f, -13f, 0f, 0.4f, false); k.Coats(16.9f, -13.4f, 40f); k.Table("table_plain", 12.6f, -14.2f, 0f, false, I("Teddy"), I("Donuts")); k.Put("board_donut", 13.2f, -8.17f, 180f, 2.7f, false, 0.8f); k.Lamp(14f, 4f, -11.4f, 10f, 11f, C(1f, 0.86f, 0.6f));

        // The lanes. Two pairs to the left, two to the right, and number nine, which is broken: its pins never came back.
        float[] lanes = { -0.75f, 0.95f, 3.85f, 5.55f, 9.45f, 11.15f, 14.05f, 15.75f, 17.45f };
        for (int i = 0; i < 9; i++)
        {
            k.Put("bowl_lane", lanes[i], 12f, 180f, 0f, false); k.Collider(new Vector3(lanes[i], 0.06f, 12f), new Vector3(1.7f, 0.12f, 12f), Quaternion.identity); k.KeepOut(k.Point("Lane", lanes[i], 12f, 0f), Vector3.up, new Vector3(1.7f, 2.4f, 12.2f));
            if (i < 8) { k.Put("bowl_pins", lanes[i], 17.1f, 180f, 0.12f); k.Put("bowl_pinsetter", lanes[i], 19.1f, 180f); }
        }
        foreach (float x in new[] { 2.4f, 12.6f }) { k.Box(new Vector3(x, 0.22f, 12f), new Vector3(1.14f, 0.44f, 12f), "teal", null, true); k.Box(new Vector3(x, 0.47f, 12f), new Vector3(1.2f, 0.06f, 12.06f), "mustard"); foreach (float z in new[] { 7.4f, 10.4f, 13.4f }) k.Put("flowers", x, z, z * 50f, 0.47f, false, 0.7f); k.Put("lamp_floor", x, 15.4f, 0f, 0.5f, false); }
        foreach (Vector2 m in new[] { new Vector2(-1.6f, 6.4f), new Vector2(8.6f, 18.3f) })
        {
            k.Box(new Vector3((m.x + m.y) / 2f, 2.75f, 16.2f), new Vector3(m.y - m.x, 2.7f, 0.2f), "red", null, true); k.Box(new Vector3((m.x + m.y) / 2f, 1.45f, 16.1f), new Vector3(m.y - m.x, 0.12f, 0.12f), "mustard"); k.Box(new Vector3((m.x + m.y) / 2f, 4.05f, 16.1f), new Vector3(m.y - m.x, 0.12f, 0.12f), "mustard"); k.Slab(m.x, 16.2f, m.y, 18.1f, 4.0f, 0.1f, "charcoal");
            foreach (float x in new[] { m.x, m.y }) k.Box(new Vector3(x, 2f, 17.1f), new Vector3(0.12f, 4f, 1.9f), "charcoal", null, true); k.Lamp((m.x + m.y) / 2f, 1.9f, 15.6f, 7f, 8f, cold, false);
        }
        string[] art = { "donut", "pizza", "cone", "cup", "popcorn" }; for (int i = 0; i < 5; i++) { float x = new[] { 0.1f, 4.7f, 10.3f, 13.6f, 16.9f }[i]; k.Put("board_" + art[i], x, 16.08f, 180f, 2.75f, false, 0.95f); }
        for (int i = 0; i < 4; i++)
        {
            float x = new[] { 0.1f, 4.7f, 10.3f, 14.9f }[i]; k.Put("bowl_return", x, 4.5f, 180f); k.Put("booth", x, -0.9f, 90f); k.Box(new Vector3(x, 3.9f, 5.4f), new Vector3(2.3f, 1.1f, 0.16f), "ink"); k.Box(new Vector3(x, 3.9f, 5.3f), new Vector3(2.1f, 0.9f, 0.06f), i % 2 == 0 ? "teal" : "navy"); foreach (int s in new[] { -1, 1 }) k.Box(new Vector3(x + s * 0.9f, 4.85f, 5.4f), new Vector3(0.05f, 0.9f, 0.05f), "steel");
            for (int j = 0; j < 10; j++) k.Box(new Vector3(x - 0.86f + j * 0.19f, 4.05f, 5.26f), new Vector3(0.14f, 0.2f, 0.04f), (i * 3 + j * 7) % 4 == 0 ? "red" : "cream"); k.Box(new Vector3(x - 0.3f, 3.65f, 5.26f), new Vector3(1.2f, 0.14f, 0.04f), "mustard");
        }
        k.Box(new Vector3(17.45f, 0.75f, 7.4f), new Vector3(1.5f, 0.5f, 0.06f), "mustard"); k.Put("board_wanted", 17.45f, 7.36f, 180f, 0.78f, false, 0.28f); foreach (int s in new[] { -1, 1 }) k.Box(new Vector3(17.45f + s * 0.6f, 0.5f, 7.45f), new Vector3(0.05f, 0.9f, 0.05f), "charcoal"); k.Put("crate", 17.7f, 14.6f, 12f, 0.12f, false, 0.7f);

        // Snack bar and the lounge around it
        k.Counter(12.2f, -4.7f, 0f, 6f, 0.9f, 1.05f, "red", "cream", false, I("HotDog"), I("Soda"), I("HotDog"), I("Crisps")); k.Put("kitchen", 11f, -7.4f, 0f, 0f, true, 0.95f); k.Put("popcorn_machine", 13.6f, -7.4f, 0f); k.Put("fridge_soda", 15.7f, -7.3f, 0f, 0f, true, 0.85f); for (int i = 0; i < 8; i++) k.Box(new Vector3(9.55f + i * 0.76f, 3.2f, -4.6f), new Vector3(0.76f, 0.1f, 1.5f), i % 2 == 0 ? "cream" : "red", Quaternion.Euler(14f, 0f, 0f)); k.Put("hotdog", 12.2f, -4.5f, 0f, 3.4f, false, 8f); foreach (float x in new[] { 9.06f, 15.34f }) k.Box(new Vector3(x, 1.65f, -4.4f), new Vector3(0.09f, 3.3f, 0.09f), "white", null, true);
        k.Put("arcade", 20.4f, -6.6f, -90f); k.Put("arcade", 20.4f, -5.6f, -90f); k.Put("arcade", 20.4f, -4.6f, -90f); k.Hide(19.9f, -3.2f, 1.3f, 1.2f, false); k.Put("vending", 20.4f, -2.1f, -90f); k.Put("bin", 8.4f, -7.4f); k.Put("plant", 20.2f, 4f); k.Put("plant", 2.2f, -7f, 50f); k.Coats(-2.8f, 4.8f, 0f); k.Coats(19.7f, 13.2f, 40f); k.Coats(7.4f, 2.6f, 0f); k.Put("bench", 19.9f, 8.4f, -90f); k.Put("water_cooler", 20.6f, 5.8f, -90f); k.Put("bench", -3.4f, 12.4f, 90f); k.Put("bin", -3.4f, 14.4f); k.Put("jukebox", -3.5f, -4.8f, 90f);
        k.Put("poster_cup", -3.84f, 7f, 90f, -0.3f, false); k.Put("poster_pizza", -3.84f, 15.6f, 90f, -0.3f, false); k.Put("poster_yum", 20.84f, 7f, -90f, -0.3f, false); k.Put("poster_chili", 20.84f, 15.2f, -90f, -0.3f, false); k.Put("poster_wanted", 20.84f, 0f, -90f, -0.3f, false);
        k.Lamp(2.4f, 5.2f, -2.6f, 12f, 12f, warm); k.Lamp(12.4f, 5.2f, -1.6f, 12f, 12f, warm); k.Lamp(2.4f, 5.2f, 9f, 8f, 12f, rose, false); k.Lamp(12.6f, 5.2f, 9f, 8f, 12f, mint, false); k.Camera(20.6f, 4.4f, 17.6f, 215f);

        // The round bar, with a gap in the ring for the barman
        for (int i = 0; i < 7; i++) { float a = (i * 45f - 45f) * Mathf.Deg2Rad; Vector3 p = new Vector3(-13f + Mathf.Cos(a) * 2.5f, 0f, -1f + Mathf.Sin(a) * 2.5f); float turn = 90f - (i * 45f - 45f); if (i % 2 == 0) k.Counter(p.x, p.z, turn, 2.25f, 0.6f, 1.08f, "maroon", "mustard", false, I("Soda"), i == 2 ? I("HotDog") : I("Crisps")); else { k.Counter(p.x, p.z, turn, 2.25f, 0.6f, 1.08f, "maroon", "mustard", false); Vector3 q = p + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.75f; k.Put("stool", q.x + Mathf.Sin(a) * 0.45f, q.z - Mathf.Cos(a) * 0.45f); k.Put("stool", q.x - Mathf.Sin(a) * 0.45f, q.z + Mathf.Cos(a) * 0.45f); } }
        k.Box(new Vector3(-13f, 1.1f, -1f), new Vector3(0.9f, 2.2f, 0.9f), "wood_dark", null, true); for (int i = 0; i < 8; i++) { float a = i * 45f * Mathf.Deg2Rad; k.Put("soda", -13f + Mathf.Cos(a) * 0.3f, -1f + Mathf.Sin(a) * 0.3f, i * 45f, 2.2f, false, 1.5f); }
        k.Put("jukebox", -18.6f, -1f, 90f); k.Put("booth", -17.2f, 3.2f, 45f); k.Put("booth", -17.2f, -5.2f, -45f); k.Put("booth", -8.8f, 3.2f, -45f); k.Put("bowl_pin_big", -8.9f, -5.2f, 0f, 0f, true, 0.62f); k.Put("plant", -10.8f, -7f); k.Hide(-9.7f, 5.1f, 1.3f, 1.1f, false); k.Lamp(-13f, 4.2f, -1f, 13f, 11f, rose, false);

        // Hall of champions
        foreach (Vector2 p in new[] { new Vector2(-16.6f, 12f), new Vector2(-16.6f, 14.4f), new Vector2(-9.4f, 10.4f), new Vector2(-9.4f, 12.4f) }) k.Stand("pedestal", p.x, p.y, p.x < -13f ? 90f : -90f, 0.96f, 0.62f, 0f, false, 1f, I("Trophy")); k.Put("bowl_pin_big", -13f, 13.4f, 0f, 0.3f, false, 0.85f); BowlingAlleyDrum(k, -13f, 13.4f, 0.9f, 0.9f, 0f, 0.3f, "white"); k.Collider(new Vector3(-13f, 1.6f, 13.4f), new Vector3(1.4f, 3.2f, 1.4f), Quaternion.identity); foreach (float t in new[] { 0f, 90f }) { k.Put("rope_post", -13f - (t > 0f ? 1.3f : 0f), 13.4f - (t > 0f ? 0f : 1.3f), t); k.Put("rope_post", -13f + (t > 0f ? 1.3f : 0f), 13.4f + (t > 0f ? 0f : 1.3f), t); }
        foreach (float x in new[] { -13.4f, -11.6f, -9.8f }) { k.Put("bookshelf", x, 17.9f, 180f); for (int i = 0; i < 6; i++) k.Put("trophy", x - 0.5f + i % 3 * 0.5f, 17.86f, 180f + i * 15f, i < 3 ? 1.50f : 1.04f, false, 0.85f); }
        k.Put("board_wanted", -18.84f, 9.6f, 90f, 2.3f, false, 0.6f); k.Put("poster_banana", -7.16f, 9.4f, -90f, -0.3f, false); k.Put("poster_donut", -7.16f, 16.4f, -90f, -0.3f, false); k.Put("column", -18.4f, 8.6f, 0f, 0f, true, 1f); k.Coats(-17.8f, 17f, 0f); k.Put("sofa", -8.7f, 8.7f, 0f, 0f, true, 0.8f); k.Lamp(-16f, 4f, 12.6f, 6f, 8f, warm); k.Lamp(-10f, 4f, 13f, 6f, 8f, warm); k.Camera(-18.6f, 3.4f, 17.8f, 135f);
        // Manager's office
        k.Stand("office_desk", -12f, 22.6f, 180f, 0.75f, 0.62f, 0.2f, false, 1f, I("Trophy"), I("Radio")); k.Put("office_chair", -11.8f, 23.7f, 10f); k.Put("sofa", -17.8f, 21.8f, 90f); k.Hide(-17.8f, 23.9f, 1.5f, 1f, false); k.Put("copier", -9.6f, 18.8f, 0f); k.Put("water_cooler", -13.6f, 18.5f, 0f); k.Put("plant", -7.8f, 23.7f); k.Put("cork_board", -14.6f, 24.34f, 180f, 2.2f, false, 0.7f); k.Put("kitty_ginger", -16.2f, 18.9f, 30f, 0f, false); k.Lamp(-12.6f, 4f, 21.4f, 8f, 9f, warm);

        // Machine room: pinsetters in a row, spare pins, and somebody's lunch
        k.Put("bowl_pinsetter", 19.8f, 21.4f, -70f); k.Table("table_plain", 13.9f, 23.7f, 180f, false, I("HotDog"), I("Donuts")); k.Table("table_plain", -1.8f, 23.5f, 180f, false, I("HotDog"), I("Radio")); k.LowShelf(10.6f, 23.2f, 0f, I("Can"), I("Soda"), I("Crisps")); k.Fort(7f, 22.6f, 0f); k.Fort(-5f, 22.6f, 0f); foreach (Vector3 p in new[] { new Vector3(18.6f, 23.6f, 30f), new Vector3(-6f, 18.9f, 0f) }) k.Put("crate", p.x, p.y, p.z); k.Put("bowl_pins", 18.6f, 23.6f, 30f, 0.8f, false, 0.7f); k.Put("pipes", 3f, 24.36f, 180f, -0.1f, false); k.Put("pipes", -2.4f, 24.36f, 180f, -0.1f, false); k.Put("barrel_blue", 20.4f, 18.9f); k.Put("tyres", -4.8f, 18.8f);
        k.Lamp(0f, 4f, 21.8f, 8f, 10f, cold); k.Lamp(9.4f, 4f, 21.8f, 8f, 10f, cold); k.Lamp(18f, 4f, 21.6f, 7f, 9f, cold);

        // The little yard between hall and gallery
        k.Ground(-6.9f, 0.9f, -4.1f, 18f, "tile_b", 0.03f); k.Put("dumpster", -5.4f, 16.9f, 180f); k.Hide(-5.5f, 14.9f, 2f, 1.3f, false); k.Put("log_seat", -6.4f, 8.4f, 90f); k.Bush(-5.5f, 3f, 0f, 0.8f); k.Put("bin", -4.7f, 7f); k.Lamp(-5.5f, 3f, 11.6f, 6f, 8f, warm, false); k.Slab(-7f, 18.2f, -4f, 18.4f, 0f, 3f, "teal");

        // Car park and street
        for (int i = 0; i < 11; i++) k.Ground(-29f + i * 2.9f + (i > 7 ? 5f : 0f), -20.2f, -28.88f + i * 2.9f + (i > 7 ? 5f : 0f), -15.6f, "cream", 0.03f);
        k.Put("car_teal", -21.8f, -14.4f, 180f); k.Put("car_cream", -18.9f, -14.2f, 2f); k.Put("car_navy", -13.2f, -14.6f, 178f); k.Put("car_red", 17.2f, -18f, 178f); k.Put("car_taxi", 23f, -17.8f, 0f); k.Put("van", 26.6f, -10f, 4f); k.Put("bicycle", -7.2f, -15.2f, 80f); k.Put("bicycle", -7.6f, -16f, 95f); k.Put("scooter", 9.6f, -17f, 200f);
        k.Streetlamp(-27f, -14f, 60f, warm); k.Streetlamp(-9.6f, -20f, 0f, warm); k.Streetlamp(23.4f, -14f, 200f, warm); k.Streetlamp(26f, 9f, -90f, cold); k.Streetlamp(-22f, 27.4f, 30f, cold); k.Streetlamp(4f, 32.4f, 180f, cold);
        k.Bush(-22.4f, -7.4f, 90f); k.Bush(-22.6f, 4f, 90f); k.Bush(-21.4f, 14f, 90f); k.Bush(-9.6f, -10.4f, 0f); k.Bush(-17f, -10f, 0f); k.Bush(23.4f, -3f, 90f); k.Bush(23.4f, 14f, 90f); k.Bush(28f, 1f, 90f); k.Bush(-28f, 9f, 90f); k.Bush(-28f, -6f, 90f); k.Bush(28.6f, 22f, 90f); foreach (float z in new[] { -4f, 8f, 20f }) { k.Tree("palm", -25.6f, z, 0.95f); k.Tree("palm", 27.6f, z - 1f, 0.95f); }
        foreach (int s in new[] { -1, 1 }) { k.Path("tile_b", 2.4f, new Vector2(s * 25.4f, -13f), new Vector2(s * 25.4f, 4f), new Vector2(s * 24.6f, 25f)); } k.Put("bench", -22f, -1.6f, -90f); k.Put("picnic", 28.4f, 9f, 80f); k.Put("bench", 22f, 7.6f, 90f);

        // Out the back stands the Pinmobile
        k.Fort(9.4f, 26.6f, 180f); k.Put("dumpster", -8f, 25.7f, 0f); k.Hide(-10f, 25.6f, 1.5f, 1.3f, false); k.Put("pallet_boxes", 6.6f, 25.6f, 10f); k.Put("container_teal", 19.6f, 26.2f, 0f); foreach (float x in new[] { 9f, 15.4f }) foreach (float z in new[] { 28.4f, 32.6f }) k.Box(new Vector3(x, 1.5f, z), new Vector3(0.14f, 3f, 0.14f), "white", null, true); k.Slab(8.4f, 28f, 16f, 33f, 3f, 0.14f, "red"); k.Lamp(12.4f, 2.9f, 30.4f, 9f, 9f, mint, false); for (int i = 0; i < 8; i++) k.Box(new Vector3(8.36f, 3.05f, 28.4f + i * 0.6f), Vector3.one * 0.16f, i % 2 == 0 ? "mustard" : "white"); k.Tiles(8.6f, 28.2f, 15.8f, 32.8f, 0.9f, "ink", "cream", 0.03f);
        k.Fence(-31f, 33.4f, 31f, 33.4f, "barrier", 2.3f); k.Put("portaloo", 22.4f, 32f, 200f); k.Put("tyres", 17.4f, 31.8f); k.Put("tyres", 18.3f, 32.2f); k.Put("barrel_red", 17.6f, 30.8f);
        for (int i = 0; i < 7; i++) k.Tower(-68f + i * 22.6f, -43f - i % 2 * 4f, 17f, 12f, 8f + i * 5 % 4 * 3f, new[] { "maroon", "card_dark", "navy", "leather" }[i % 4], "ink", true); for (int i = 0; i < 5; i++) k.Tower(-62f + i * 31f, 62f + i % 2 * 6f, 18f, 14f, 10f + i * 3 % 4 * 5f, new[] { "navy", "maroon", "card_dark" }[i % 3], "ink", true);
        k.Forest(26, 0f, 2f, 40f, 42f, -110f, 110f, "palm", "tree", "tree"); k.Wild(171, 26, -30f, -12f, -20.6f, 24f, "flowers", "grass_tall", "flowers"); k.Wild(172, 22, 21.4f, -12f, 30f, 24f, "flowers", "grass_tall"); k.Lawn(-46f, -12f, 46f, 60f, 0.24f, "olive", "leaf_dark");
        k.Sky(new Rect(-36f, -34f, 72f, 72f), true, false, Weather.EKind.Breezy, Weather.EKind.Sunny, Weather.EKind.Rain, Weather.EKind.Fog, Weather.EKind.Storm);
        BowlingAlleyEnd(k);
    }

    private static void BowlingAlleyEnd(PlaceKit k)
    {
        Getaway pin = k.Vehicle("bowl_car", 12.2f, 30.5f, -90f, new Vector3(0f, 2.9f, -4.4f), "Drive the Pinmobile", "The Pinmobile is parked under the red roof behind the building.", 0f, 0f, 0f, false, 11f);
        End(k, "BowlingAlley", pin, k.Point("Checkout", 0.2f, -11.4f, -90f), k.Point("Exit", -3f, -20.8f, 0f), null, k.Area(8f, 2.2f, 22f, 1.4f), k.Area(4f, -3.4f, 8f, 1.6f), k.Area(2f, -11f, 4f, 5f), k.Area(15f, -9.6f, 4f, 2f), k.Area(-13f, -5.6f, 5f, 1.6f), k.Area(-13f, 10f, 5f, 2f), k.Area(5f, 21.3f, 18f, 1.4f), k.Area(-13f, 20.6f, 6f, 1.6f), k.Area(-6f, -19.8f, 34f, 3f), k.Area(-14f, 28.6f, 20f, 3f));
    }

    /// <summary>The corners of an octagon, against the clock, starting at the bottom left.</summary>
    private static Vector2[] BowlingAlleyRing(float x, float z, float apothem)
    {
        var ring = new Vector2[8];
        for (int i = 0; i < 8; i++) { float a = (-112.5f + i * 45f) * Mathf.Deg2Rad, r = apothem / Mathf.Cos(22.5f * Mathf.Deg2Rad); ring[i] = new Vector2(x + Mathf.Cos(a) * r, z + Mathf.Sin(a) * r); }
        return ring;
    }

    /// <summary>A round slab, or a cone with its top cut off.</summary>
    private static void BowlingAlleyDrum(PlaceKit k, float x, float z, float r0, float r1, float y0, float y1, string color)
    {
        const int n = 32;
        for (int i = 0; i < n; i++)
        {
            float a = i * 2f * Mathf.PI / n, b = (i + 1) * 2f * Mathf.PI / n;
            Vector3 u = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), v = new Vector3(Mathf.Cos(b), 0f, Mathf.Sin(b)), c = new Vector3(x, 0f, z);
            k.Face(color, c + u * r0 + Vector3.up * y0, c + u * r1 + Vector3.up * y1, c + v * r1 + Vector3.up * y1, c + v * r0 + Vector3.up * y0);
            k.Face(color, c + Vector3.up * y1, c + v * r1 + Vector3.up * y1, c + u * r1 + Vector3.up * y1);
            k.Face(color, c + Vector3.up * y0, c + u * r0 + Vector3.up * y0, c + v * r0 + Vector3.up * y0);
        }
    }
}
