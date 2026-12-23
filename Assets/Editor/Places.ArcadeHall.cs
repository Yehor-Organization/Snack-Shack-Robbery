using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- Pixel Palace, an arcade on the roof of a tower block, at night
    public static void ArcadeHall()
    {
        PlaceKit k = Begin("ArcadeHall", -25f, -23f, 40f);
        Sky("ArcadeHall", 38f, 200f, C(0.60f, 0.62f, 1f), 0.34f, C(0.18f, 0.18f, 0.35f), C(0.22f, 0.17f, 0.32f), C(0.13f, 0.11f, 0.19f), C(0.03f, 0.02f, 0.10f), C(0.22f, 0.09f, 0.28f), 0.9f, C(0.17f, 0.10f, 0.26f), 45f, 160f);
        Color pink = C(1f, 0.40f, 0.78f), cyan = C(0.35f, 0.90f, 1f), violet = C(0.66f, 0.48f, 1f), lime = C(0.62f, 1f, 0.50f), warm = C(1f, 0.80f, 0.54f);
        const float deep = -20f;
        k.Ground(-140f, -140f, 140f, 140f, "ink", deep); k.Bounds(-30f, -27f, 30f, 29f);

        // The roof everything stands on: a parapet around it and nothing but city below
        k.Tiles(-30f, -27f, 30f, 29f, 2f, "steel", "grey", 0.01f); k.Box(new Vector3(0f, deep / 2f - 0.05f, 1f), new Vector3(60.6f, -deep - 0.1f, 56.6f), "navy_dark");
        foreach (float z in new[] { -26.8f, 28.8f }) { k.Box(new Vector3(0f, 0.55f, z), new Vector3(60f, 1.1f, 0.4f), "navy", null, true); k.Box(new Vector3(0f, 1.14f, z), new Vector3(60f, 0.08f, 0.5f), "lip1"); }
        k.Box(new Vector3(-29.8f, 0.55f, 1f), new Vector3(0.4f, 1.1f, 56f), "navy", null, true); k.Box(new Vector3(-29.8f, 1.14f, 1f), new Vector3(0.5f, 0.08f, 56f), "teal"); k.Box(new Vector3(29.8f, 0.55f, -2.2f), new Vector3(0.4f, 1.1f, 49.6f), "navy", null, true); k.Box(new Vector3(29.8f, 1.14f, -2.2f), new Vector3(0.5f, 0.08f, 49.6f), "teal"); k.Box(new Vector3(29.8f, 0.55f, 28.2f), new Vector3(0.4f, 1.1f, 1.2f), "navy", null, true);

        // The plan is a sprite: a wide body, an arm on each side, a head at the back and a chin for the door
        const float h = 5.4f, low = 4.2f;
        k.Wall(-8f, -14f, 8f, -14f, low, "navy", "maroon", false, PlaceKit.Window(1f, 4.6f, 0.5f, 3f), PlaceKit.Door(6.2f, 9.8f, 3f), PlaceKit.Window(11.4f, 15f, 0.5f, 3f)); k.Wall(8f, -14f, 8f, -6f, low, "navy", "maroon", false, PlaceKit.Window(2f, 6f, 1f, 3f)); k.Wall(-8f, -6f, -8f, -14f, low, "navy", "maroon", false, PlaceKit.Window(2f, 6f, 1f, 3f));
        k.Wall(-16f, -6f, 16f, -6f, h, "navy", "navy_dark", false, PlaceKit.Window(2f, 6f, 3f, 4.4f), PlaceKit.Door(13f, 19f, 3.4f), PlaceKit.Window(26f, 30f, 3f, 4.4f)); k.Wall(16f, -6f, 16f, 10f, h, "navy", "navy_dark", false, PlaceKit.Door(10f, 11.6f, 2.4f)); k.Wall(-16f, 10f, -16f, -6f, h, "navy", "navy_dark", false, PlaceKit.Door(5.4f, 10.6f, 3.4f));
        k.Wall(16f, 10f, -16f, 10f, h, "navy", "navy_dark", false, PlaceKit.Door(1.6f, 3.2f, 2.4f), PlaceKit.Door(7.2f, 8.8f, 2.4f), PlaceKit.Door(23.2f, 24.8f, 2.4f));
        k.Wall(-26f, -4f, -16f, -4f, low, "navy", "maroon", false, PlaceKit.Door(4f, 5.8f, 2.6f)); k.Wall(-16f, 8f, -26f, 8f, low, "navy", "maroon", false, PlaceKit.Door(6.6f, 8.2f, 2.4f)); k.Wall(-26f, 8f, -26f, -4f, low, "navy", "maroon", false, PlaceKit.Window(2f, 5.4f, 0.8f, 3f), PlaceKit.Window(6.8f, 10.2f, 0.8f, 3f));
        k.Wall(16f, -4f, 26f, -4f, low, "navy", "grey", false, PlaceKit.Window(3f, 7f, 1.2f, 2.8f)); k.Wall(26f, -4f, 26f, 8f, low, "navy", "grey", false, PlaceKit.Window(3f, 6f, 1.2f, 2.8f)); k.Wall(26f, 8f, 16f, 8f, low, "navy", "grey", false, PlaceKit.Door(2f, 3.6f, 2.4f));
        k.Wall(10f, 10f, 10f, 20f, low, "navy", "ink", false); k.Wall(10f, 20f, -10f, 20f, low, "navy", "ink", false, PlaceKit.Door(3.4f, 5f, 2.4f)); k.Wall(-10f, 20f, -10f, 10f, low, "navy", "ink", false, PlaceKit.Door(1f, 2.6f, 2.4f));
        k.Slab(-16f, -6f, 16f, 10f, 5.3f, 0.2f, "ink"); k.Slab(-8f, -14f, 8f, -6f, 4.1f, 0.2f, "ink"); k.Slab(-26f, -4f, -16f, 8f, 4.1f, 0.2f, "ink"); k.Slab(16f, -4f, 26f, 8f, 4.1f, 0.2f, "ink"); k.Slab(-10f, 10f, 10f, 20f, 4.1f, 0.2f, "ink");
        k.Tiles(-8f, -13.9f, 8f, -6f, 1f, "maroon", "red_dark"); k.Tiles(-16f, -6f, 16f, 10f, 2f, "navy_dark", "ink"); k.Tiles(-10f, 10f, 10f, 20f, 1.25f, "ink", "charcoal"); k.Tiles(16f, -4f, 26f, 8f, 1f, "tile_b", "grey");
        for (int i = 0; i < 46; i++) { float x = -15f + i * 11 % 30, z = -5.2f + i * 7 % 15 * 0.98f; k.Ground(x, z, x + 0.3f + i % 3 * 0.2f, z + 0.14f, new[] { "teal", "lip1", "mustard" }[i % 3], 0.03f); }

        // Neon: pixel steps on the roofline, tubes along the walls, and a sprite that waves from the top
        foreach (float x in new[] { -16.2f, 16.2f }) k.Box(new Vector3(x, 5.5f, 2f), new Vector3(0.16f, 0.16f, 16.6f), "teal"); k.Box(new Vector3(0f, 5.5f, -6.2f), new Vector3(32.6f, 0.16f, 0.16f), "teal"); k.Box(new Vector3(0f, 5.5f, 10.2f), new Vector3(32.6f, 0.16f, 0.16f), "teal"); foreach (int s in new[] { -1, 1 }) { k.Box(new Vector3(s * 21.2f, 4.3f, -4.2f), new Vector3(10f, 0.14f, 0.14f), "lip1"); k.Box(new Vector3(s * 21.2f, 4.3f, 8.2f), new Vector3(10f, 0.14f, 0.14f), "lip1"); k.Box(new Vector3(s * 26.2f, 4.3f, 2f), new Vector3(0.14f, 0.14f, 12.5f), "lip1"); k.Box(new Vector3(s * 8.2f, 4.3f, -10f), new Vector3(0.14f, 0.14f, 8.2f), "mustard"); }
        k.Box(new Vector3(0f, 4.7f, -14.05f), new Vector3(9.2f, 1.5f, 0.3f), "ink"); k.Put("sign_arcade", 0f, -14.22f, 180f, 4.7f, false); k.Slab(-3f, -16.4f, 3f, -14f, 3.4f, 0.16f, "navy"); k.Lamp(0f, 3.8f, -15.6f, 11f, 11f, pink, false);
        ArcadeHallSprite(k, new Vector3(0f, 5.7f, -5.6f), 0.55f, "teal", new[] { "..#.....#..", "...#...#...", "..#######..", ".##.###.##.", "###########", "#.#######.#", "#.#.....#.#", "...##.##..." }); ArcadeHallSprite(k, new Vector3(-21f, 4.6f, -3.8f), 0.34f, "lip1", new[] { ".##.##.", "#######", "#######", ".#####.", "..###..", "...#..." }); ArcadeHallSprite(k, new Vector3(21f, 4.6f, -3.8f), 0.34f, "mustard", new[] { ".####.", "######", "###...", "##....", "###...", "######", ".####." });

        // Lobby: change machines, claws and a sofa nobody has left since spring
        k.Put("arcade_claw", -7.1f, -9.4f, 90f); k.Put("arcade_claw", -7.1f, -10.8f, 90f); k.Put("arcade_claw", -7.1f, -12.2f, 90f); k.Counter(5.4f, -9.4f, -90f, 3.4f, 0.8f, 1.05f, "teal", "lip1", false, I("Soda"), I("Candy"), I("Crisps")); k.Put("office_chair", 6.8f, -9.2f, -80f); k.Put("vending", 7.3f, -6.9f, -90f); k.Put("sofa", -4.9f, -13.1f, 0f); k.Put("plant", 3.2f, -13.2f); k.Put("bin", -3f, -6.7f); k.Put("rope_post", 2.8f, -11.6f, 90f); k.Coats(-5f, -7.6f, 0f); k.Lamp(0f, 4f, -10f, 11f, 11f, warm); k.Camera(7.6f, 3.4f, -13.6f, -45f);

        // The floor. Every island has its own shape
        for (int i = 0; i < 4; i++) { k.Put("arcade", -12.4f + i * 0.85f, 1.45f, 0f); k.Put("arcade", -12.4f + i * 0.85f, 0.6f, 180f); k.Put("arcade", 10.6f, -1.4f + i * 0.85f, 90f); k.Put("arcade", 9.75f, -1.4f + i * 0.85f, -90f); k.Put("arcade_racer", -14.8f + i * 1.25f, -4.5f, 0f); k.Put("arcade_claw", 9.6f + i * 1.3f, -5.2f, 0f); }
        foreach (float y in new[] { 2.1f }) { k.Box(new Vector3(-11.1f, y, 1.02f), new Vector3(3.5f, 0.3f, 0.5f), "lip1"); k.Box(new Vector3(10.17f, y, -0.12f), new Vector3(0.5f, 0.3f, 3.5f), "teal"); }
        k.Put("arcade_hockey", -4.4f, 0.4f, 90f); k.Put("arcade_hockey", 4.6f, 0.2f, 0f); for (int i = 0; i < 4; i++) { k.Put("arcade", -14.9f + i * 0.9f, 9.45f, 180f); if (i < 3) k.Put("arcade", 9.4f + i * 0.9f, 9.45f, 180f); }
        for (int i = 0; i < 6; i++) { float a = i * 60f, r = 0.86f; k.Put("arcade", Mathf.Sin(a * Mathf.Deg2Rad) * r, -2.2f + Mathf.Cos(a * Mathf.Deg2Rad) * r, a); } k.Disc(0f, -2.2f, 2.5f, 2.5f, "lip1", 0.034f, 0f); k.Disc(0f, -2.2f, 2.35f, 2.35f, "navy_dark", 0.038f, 0f); k.Box(new Vector3(0f, 3.4f, -2.2f), new Vector3(1.2f, 0.5f, 1.2f), "mustard", Quaternion.Euler(0f, 45f, 0f)); k.Box(new Vector3(0f, 4.4f, -2.2f), new Vector3(0.1f, 1.6f, 0.1f), "steel");
        k.Hide(-6.6f, -4.9f, 1.4f, 1.2f, false); k.Hide(6.6f, -4.9f, 1.4f, 1.2f, false); k.Hide(15.1f, -1.4f, 1.2f, 1.4f, false); k.Coats(-13.4f, 5.4f, 0f); k.Coats(7f, 6.4f, 0f); k.LowShelf(-9.4f, 5.2f, 0f, I("Console"), I("Headphones")); k.LowShelf(12.6f, 6f, 90f, I("Console"), I("ToyRobot")); k.Put("vending", 15.4f, 1.2f, -90f); k.Put("bin", 15.4f, 2.6f); k.Put("stool", -7.2f, 1.4f); k.Put("stool", 7.4f, -0.6f);
        // Prizes
        k.Counter(0f, 6.2f, 180f, 6.4f, 0.8f, 1.05f, "red", "mustard", false, I("ToyRobot"), I("Teddy"), I("Console"), I("Lollipop")); k.Put("sign_prizes", 0f, 9.72f, 180f, 4.4f, false, 1.4f); foreach (float x in new[] { -2.2f, 0f, 2.2f }) k.Put("bookshelf", x, 9.6f, 180f); for (int i = 0; i < 9; i++) k.Put(i % 3 == 0 ? "teddy" : i % 3 == 1 ? "toy_robot" : "dino", -2.8f + i * 0.7f, 9.5f, 180f, 2.02f, false, i % 3 == 2 ? 0.26f : 1.2f); k.Stand("pedestal", -5.2f, 4.2f, 180f, 0.96f, 0.62f, 0f, false, 1f, I("Console")); k.Stand("pedestal", 5f, 3.6f, 180f, 0.96f, 0.62f, 0f, false, 1f, I("ToyRobot")); k.Put("teddy", -4.2f, 9.1f, 160f, 0f, true, 3.4f);
        k.Lamp(-10f, 5f, 1f, 13f, 12f, pink, false); k.Lamp(10f, 5f, 0f, 13f, 12f, cyan, false); k.Lamp(0f, 5f, 5f, 11f, 10f, warm); k.Lamp(0f, 3f, -3f, 7f, 8f, violet, false); k.Camera(-15.6f, 4.4f, 9.6f, 135f); k.Put("board_wanted", 15.84f, 7.6f, -90f, 3.2f, false, 0.7f); k.Put("poster_yum", -15.84f, -4.6f, 90f, -0.2f, false);

        // Dance floor in the left arm
        string[] glow = { "lip1", "teal", "mustard", "shirt_blue", "red", "navy" }; k.Ground(-26f, -4f, -16f, 8f, "ink", 0.02f); for (int i = 0; i < 6; i++) for (int j = 0; j < 6; j++) k.Ground(-24f + i, -1.4f + j, -23.06f + i, -0.46f + j, glow[(i * 2 + j * 3 + i * j) % 6], 0.034f);
        k.Put("arcade_dance", -19.4f, 6.8f, 180f); k.Put("arcade_dance", -17.3f, 6.8f, 180f); k.Table("table_plain", -25f, -2.6f, 90f, false, I("Headphones"), I("Console")); k.Put("jukebox", -25.5f, 1.9f, 90f); k.Hide(-25.2f, 7.1f, 1.3f, 1.3f, false); k.Put("booth", -17.6f, -2.9f, 0f); k.Coats(-24.6f, 5.2f, 90f); for (int i = 0; i < 6; i++) k.Box(new Vector3(-21f, 3.3f, 1.6f), Vector3.one * 0.52f, i % 2 == 0 ? "white" : "shirt_blue", Quaternion.Euler(i * 33f, i * 15f, i * 41f)); k.Box(new Vector3(-21f, 3.85f, 1.6f), new Vector3(0.05f, 0.7f, 0.05f), "steel"); k.Lamp(-22.6f, 3.6f, 0f, 9f, 8f, cyan, false); k.Lamp(-19f, 3.6f, 4f, 9f, 8f, pink, false);

        // Laser tag at the back: glowing panels, some with a hole to crawl through
        ArcadeHallPanel(k, -7.4f, 13.3f, -2f, 13.3f, "teal", -5.4f); ArcadeHallPanel(k, 1f, 13.3f, 7.4f, 13.3f, "lip1", 5.4f); ArcadeHallPanel(k, -10f, 16.7f, -6.4f, 16.7f, "mustard", 99f); ArcadeHallPanel(k, -3.8f, 16.7f, 3.2f, 16.7f, "teal", -0.6f); ArcadeHallPanel(k, 6f, 16.7f, 10f, 16.7f, "lip1", 99f); ArcadeHallPanel(k, -4f, 13.3f, -4f, 15f, "mustard", 99f); ArcadeHallPanel(k, 3.2f, 14.8f, 3.2f, 16.7f, "mustard", 99f); ArcadeHallPanel(k, 0f, 16.7f, 0f, 18.2f, "lip1", 99f);
        k.LowShelf(0.2f, 14.9f, 0f, I("Console"), I("ToyRobot")); k.Hide(8.9f, 15.4f, 1.3f, 1.3f, false); k.Hide(-3.1f, 19.2f, 1.4f, 1.1f, false); k.Hide(0f, 10.8f, 1.6f, 1.1f, false); k.Put("barrel_blue", -9.3f, 15.9f); k.Put("barrel_red", 9.3f, 19.3f); k.Put("crate", 3f, 19.2f, 14f); k.Put("crate", -6f, 14f, 30f); k.Put("toy_robot", 9.2f, 11f, -100f, 0f, true, 4.5f); for (int i = 0; i < 6; i++) k.Box(new Vector3(i % 2 == 0 ? -9.84f : 9.84f, 1.6f + i % 3 * 0.5f, 12f + i * 1.3f), new Vector3(0.06f, 0.5f, 0.5f), i % 2 == 0 ? "lip1" : "teal", Quaternion.Euler(45f, 0f, 0f)); k.Lamp(-6f, 3.7f, 15f, 8f, 9f, lime, false); k.Lamp(6f, 3.7f, 15f, 8f, 9f, violet, false);

        // Repairs in the right arm: open machines, spare heads, and the bag on the bench
        k.Table("table_plain", 24.9f, 1f, -90f, false, I("Console"), I("Headphones")); k.Table("table_plain", 20f, -3f, 0f, false, I("ToyRobot"), I("Radio")); BagPickup bag = k.Bag(24.2f, 0.77f, -3.2f); k.Put("office_desk", 24.2f, -3.2f, 0f); k.LowShelf(21f, 2.4f, 0f, I("Console"), I("ToyRobot"), I("Can")); k.Put("arcade", 17f, 0f, 60f); k.Put("arcade", 17.2f, -1.2f, 110f); k.Put("arcade_claw", 17f, 7.1f, 160f); k.Put("arcade", 25.2f, 6.9f, 200f); k.Hide(20f, 7.1f, 1.5f, 1.2f, false); k.Put("cork_board", 18.8f, -3.84f, 0f, 2.4f, false, 0.7f); k.Put("crate", 25.2f, 4.6f, 8f); k.Lamp(21f, 3.9f, 0f, 9f, 10f, C(0.85f, 0.93f, 1f)); k.Lamp(21.4f, 3.9f, 5.4f, 7f, 8f, C(0.85f, 0.93f, 1f)); k.Camera(16.4f, 3.4f, 7.6f, 135f);

        // Terrace in front: tables under parasols, a van that must have come up by crane, and the lift
        k.Box(new Vector3(25f, 1.7f, -23.6f), new Vector3(4.4f, 3.4f, 3.6f), "maroon", null, true); k.Box(new Vector3(25f, 1.25f, -21.76f), new Vector3(2f, 2.5f, 0.1f), "steel"); k.Box(new Vector3(25f, 1.25f, -21.7f), new Vector3(0.05f, 2.4f, 0.06f), "ink"); k.Box(new Vector3(25f, 2.8f, -21.7f), new Vector3(0.7f, 0.3f, 0.1f), "mustard"); k.Lamp(25f, 3.6f, -20.8f, 8f, 9f, warm, false);
        k.Put("food_truck", 14f, -23.4f, 0f); foreach (Vector2 p in new[] { new Vector2(12f, -18.6f), new Vector2(16.6f, -17.6f), new Vector2(-14.6f, -18.4f) }) { k.Put("picnic", p.x, p.y, p.x * 9f); k.Put(p.x > 13f ? "umbrella_teal" : "beach_umbrella", p.x + 1.5f, p.y + 0.9f, 0f, 0f, false); } k.Table("stall_counter", 7.6f, -20.8f, 0f, false, I("Pizza"), I("Soda")); for (int i = 0; i < 4; i++) k.Put("lights_string", -9f + i * 6f, -18.6f, 0f, 0.6f, false); k.Lamp(13f, 3.4f, -18f, 9f, 11f, warm, false);
        ArcadeHallPlanter(k, -20f, -14f, 6f, 1.6f); ArcadeHallPlanter(k, 20.6f, -11.4f, 5f, 1.6f); ArcadeHallPlanter(k, -8f, -23.6f, 7f, 1.4f); k.Bush(-18.6f, -9.4f, 0f); k.Bush(12.6f, -9f, 20f); k.Bush(-12.4f, -9.6f, 90f); k.Bush(26.8f, -8f, 90f); k.Bush(-26.4f, -17f, 60f); k.Bush(2.4f, -23.8f, 0f); k.Bush(20.4f, -17.4f, 0f, 0.9f);
        k.Put("arcade", -20.8f, -20.4f, 200f); k.Put("bench", -20f, -11.9f, 0f); k.Put("bicycle", -27.6f, -10f, 100f); k.Put("bench", 9.4f, -11.4f, 90f); k.Streetlamp(-28f, -20f, 90f, cyan, 18f); k.Streetlamp(-10f, -16.4f, 180f, pink, 18f);
        // West: plant room gear and dishes; the way round for people who don't like doors
        foreach (float z in new[] { -1f, 4.4f }) { k.Box(new Vector3(-28.4f, 0.8f, z), new Vector3(1.8f, 1.6f, 2.2f), "steel", null, true); k.Disc(-28.4f, z, 0.6f, 0.6f, "ink", 1.62f, 0f); } k.Hide(-28.3f, 8.6f, 1.6f, 1.5f, false); k.Put("vat", -14.4f, 13.6f, 0f); k.Put("vat", -18f, 13.4f, 0f); k.Fort(-23f, 15.6f, 0f); k.Put("pipes", -13f, 10.36f, 0f, -0.1f, false); k.Put("pallet_boxes", -12f, 17.4f, 80f); k.Hide(-13f, 20.4f, 1.6f, 1.4f, false); k.Streetlamp(-27.6f, 19f, 60f, violet, 18f); k.Put("dumpster", 14f, 11.6f, 0f);
        foreach (Vector2 p in new[] { new Vector2(-24f, 11.6f), new Vector2(27.6f, 13f) }) { k.Box(new Vector3(p.x, 1f, p.y), new Vector3(0.16f, 2f, 0.16f), "steel", null, true); for (int i = 0; i < 8; i++) k.Box(new Vector3(p.x, 2.3f, p.y) + Quaternion.Euler(-30f, 210f, 0f) * new Vector3(Mathf.Sin(i * 0.785f) * 0.55f, Mathf.Cos(i * 0.785f) * 0.55f, 0.18f), new Vector3(0.5f, 0.5f, 0.06f), "white", Quaternion.Euler(-30f, 210f, 0f) * Quaternion.Euler(0f, 0f, i * 45f)); }

        // Kart track round the back. It has one jump, and no landing
        k.Path("charcoal", 4.4f, new Vector2(29.6f, 25f), new Vector2(-20f, 25f), new Vector2(-26.6f, 20.4f), new Vector2(-26.6f, 12f)); k.Path("charcoal", 4f, new Vector2(18f, 25f), new Vector2(22f, 18f), new Vector2(22f, 10f)); for (int i = 0; i < 15; i++) k.Ground(-18f + i * 2.4f, 24.92f, -16.8f + i * 2.4f, 25.08f, "cream", 0.045f); k.Tiles(15.4f, 23f, 16.4f, 27f, 0.5f, "white", "ink", 0.045f);
        for (int i = 0; i < 9; i++) { float x = -18f + i * 3.6f; k.Put("tyres", x, i % 2 == 0 ? 22.1f : 27.9f, i * 40f); } k.Put("arcade_kart", 8f, 26.4f, 95f); k.Put("arcade_kart", 4.6f, 24f, 88f); k.Hide(12.2f, 21.6f, 1.6f, 1.3f, false); k.Fort(16.4f, 15.6f, 0f); k.Put("barrier", 24f, 22.4f, 0f); k.Bush(26.6f, 17.4f, 90f); k.Put("board_wanted", 15.9f, 28.4f, 180f, 2.6f, false, 0.8f); foreach (float z in new[] { 22.8f, 27.3f }) k.Box(new Vector3(15.9f, 1.8f, z), new Vector3(0.16f, 3.6f, 0.16f), "steel", null, true); k.Tiles(15.8f, 22.8f, 16f, 27.3f, 0.45f, "white", "ink", 3.6f); k.Box(new Vector3(15.9f, 3.35f, 25.05f), new Vector3(0.14f, 0.5f, 4.6f), "lip1"); k.Lamp(18f, 4.4f, 24f, 12f, 12f, cyan, false); k.Lamp(-8f, 3.6f, 24f, 10f, 12f, violet, false);
        for (int i = 0; i < 18; i++) { float a = 1.2f + i * 0.5f, b = a + 0.52f, ya = ArcadeHallJump(a) - 0.14f, yb = ArcadeHallJump(b) - 0.14f, x = 18.4f; k.Face(i % 2 == 0 ? "mustard" : "ink", new Vector3(x + a, ya, 23.7f), new Vector3(x + a, ya, 26.3f), new Vector3(x + b, yb, 26.3f), new Vector3(x + b, yb, 23.7f)); foreach (float z in new[] { 23.7f, 26.3f }) k.Box(new Vector3(x + (a + b) / 2f, ya / 2f, z), new Vector3(0.5f, Mathf.Max(0.05f, ya), 0.1f), "navy", null, i > 4); } k.Collider(new Vector3(26f, 0.8f, 25f), new Vector3(3.2f, 1.6f, 2.6f), Quaternion.identity);

        // The city, going down as well as up
        for (int i = 0; i < 26; i++) { float a = i * 360f / 26f * Mathf.Deg2Rad, r = 58f + i * 7 % 4 * 9f, x = Mathf.Sin(a) * r, z = Mathf.Cos(a) * r, w = 13f + i % 3 * 3f; if (x > 34f && z > 2f && z < 50f) continue; string wall = new[] { "navy", "maroon", "navy_dark", "charcoal", "leather" }[i % 5]; k.Tower(x, z, w, 13f, 5f + i * 5 % 7 * 4f, wall, "ink", true); k.Box(new Vector3(x, deep / 2f, z), new Vector3(w, -deep, 13f), wall); }
        k.Box(new Vector3(56f, -10f, 25f), new Vector3(24f, 20f, 26f), "maroon"); k.Tiles(44f, 12f, 68f, 38f, 2f, "grey", "steel", 0.02f); k.Put("giant_donut", 60f, 33f, -110f, 0f, false); for (int i = 0; i < 7; i++) foreach (int s in new[] { -1, 1 }) { k.Box(new Vector3(s * 36f, deep + 0.1f, -90f + i * 28f), new Vector3(1f, 0.1f, 12f), "mustard"); k.Box(new Vector3(-90f + i * 28f, deep + 0.1f, s * 37f), new Vector3(12f, 0.1f, 1f), "lip1"); }
        k.Sky(new Rect(-34f, -31f, 68f, 64f), true, false, Weather.EKind.Rain, Weather.EKind.Breezy, Weather.EKind.Fog, Weather.EKind.Storm);
        Getaway kart = k.Vehicle("arcade_kart", 18.4f, 25f, 90f, new Vector3(0f, 1.5f, -0.5f), "Floor it off the roof", "The go-kart stands on the start line behind the arcade. Mind the jump.", 0f, 1f, 0f, false, 13f);
        End(k, "ArcadeHall", kart, k.Point("Checkout", 4f, -9.4f, 90f), k.Point("Exit", 25f, -20.2f, 0f), bag, k.Area(0f, 2.6f, 24f, 2f), k.Area(-6.6f, -2.2f, 3f, 2f), k.Area(6f, -2.6f, 2f, 3f), k.Area(0f, -10f, 5f, 5f), k.Area(-20.4f, 1.4f, 5f, 5f), k.Area(-1f, 11.9f, 14f, 1f), k.Area(6f, 18.4f, 5f, 1.4f), k.Area(20f, 5f, 6f, 1.6f), k.Area(0f, -19.6f, 30f, 3f), k.Area(-2f, 22.6f, 20f, 1.4f), k.Area(19.6f, 12f, 3f, 5f));
    }

    /// <summary>How high the kart is after driving this many metres: it speeds up by 4 m/s² while it climbs.</summary>
    private static float ArcadeHallJump(float metres) { float t = Mathf.Sqrt(metres / 2f); return t < 1f ? t * t / 2f : t - 0.5f; }

    /// <summary>A picture made of glowing cubes, its lowest row standing at `at`.</summary>
    private static void ArcadeHallSprite(PlaceKit k, Vector3 at, float pixel, string color, string[] rows)
    {
        for (int r = 0; r < rows.Length; r++) for (int c = 0; c < rows[r].Length; c++) if (rows[r][c] == '#') k.Box(at + new Vector3((c - (rows[r].Length - 1) / 2f) * pixel, (rows.Length - 0.5f - r) * pixel, 0f), Vector3.one * pixel * 0.92f, color);
    }

    /// <summary>A laser tag wall along X or Z, with an optional hole (centre along the wall) that only a crouching thief fits through.</summary>
    private static void ArcadeHallPanel(PlaceKit k, float x0, float z0, float x1, float z1, string neon, float hole)
    {
        bool alongX = Mathf.Abs(x1 - x0) > Mathf.Abs(z1 - z0);
        float a = alongX ? x0 : z0, b = alongX ? x1 : z1, across = alongX ? z0 : x0;
        void Piece(float from, float to, float bottom, float top, string color, float thick, bool solid)
        {
            if (to - from < 0.05f) return;
            float m = (from + to) / 2f, l = to - from; k.Box(new Vector3(alongX ? m : across, (bottom + top) / 2f, alongX ? across : m), new Vector3(alongX ? l : thick, top - bottom, alongX ? thick : l), color, null, solid);
        }
        if (hole > 90f) Piece(a, b, 0f, 2.4f, "charcoal", 0.24f, true);
        else { Piece(a, hole - 0.75f, 0f, 2.4f, "charcoal", 0.24f, true); Piece(hole + 0.75f, b, 0f, 2.4f, "charcoal", 0.24f, true); Piece(hole - 0.75f, hole + 0.75f, 1.35f, 2.4f, "charcoal", 0.24f, true); Piece(hole - 0.75f, hole + 0.75f, 1.29f, 1.36f, neon, 0.3f, false); }
        Piece(a, b, 2.4f, 2.48f, neon, 0.3f, false); if (hole > 90f) Piece(a, b, 1.1f, 1.18f, neon, 0.28f, false);
    }

    private static void ArcadeHallPlanter(PlaceKit k, float x, float z, float length, float depth)
    {
        k.Box(new Vector3(x, 0.3f, z), new Vector3(length, 0.6f, depth), "leather", null, true); k.Box(new Vector3(x, 0.6f, z), new Vector3(length - 0.2f, 0.06f, depth - 0.2f), "soil");
        for (int i = 0; i < 3; i++) { float o = (i - 1) * length * 0.32f; k.Put("topiary", x + o, z, i * 50f, 0.6f, false, 0.8f); k.Put("flowers", x + o + length * 0.14f, z, i * 80f, 0.62f, false, 0.8f); }
    }
}
