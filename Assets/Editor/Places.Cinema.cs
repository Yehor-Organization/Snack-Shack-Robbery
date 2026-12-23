using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- the cinema, at night
    public static void Cinema()
    {
        PlaceKit k = Begin("Cinema", 21f, -18.5f, -50f);
        Sky("Cinema", 40f, 150f, C(0.55f, 0.66f, 1f), 0.36f, C(0.17f, 0.20f, 0.33f), C(0.19f, 0.19f, 0.30f), C(0.12f, 0.12f, 0.17f), C(0.02f, 0.02f, 0.08f), C(0.08f, 0.07f, 0.18f), 1f, C(0.13f, 0.13f, 0.27f), 35f, 130f);
        k.Ground(-130f, -130f, 130f, 130f, "charcoal");
        k.Bounds(-33f, -29f, 31f, 31f);
        k.Road(-130f, 130f, -25f);
        k.Tiles(-60f, -21.5f, 60f, -13f, 1.6f, "grey", "steel", 0.03f); k.Tiles(-60f, -34f, 60f, -28.5f, 1.6f, "grey", "steel", 0.03f);
        for (int i = 0; i < 6; i++) k.Ground(-1.8f + i * 0.9f, -28f, -1.3f + i * 0.9f, -22f, "cream", 0.036f);
        Color warm = C(1f, 0.80f, 0.52f), cold = C(0.72f, 0.84f, 1f);

        // The town around it. Between the towers on the left there is one dark way out.
        k.Tower(-30.4f, 0.5f, 7f, 27f, 15f, "maroon", "ink", true); k.Tower(-31f, 38f, 22f, 13f, 19f, "leather", "ink", true); k.Tower(-46f, 8f, 20f, 13f, 22f, "navy", "ink", true); k.Tower(-50f, 40f, 12f, 20f, 13f, "card_dark", "ink", true);
        k.Tower(-7f, 41f, 20f, 16f, 14f, "card_dark", "ink", true); k.Tower(16f, 40f, 19f, 14f, 21f, "navy", "ink", true); k.Tower(38f, 24f, 12f, 24f, 17f, "maroon", "ink", true); k.Tower(39f, -5f, 14f, 18f, 12f, "leather", "ink", true);
        for (int i = 0; i < 7; i++) k.Tower(-66f + i * 22f, -42f - i % 2 * 3f, 18f, 13f, 13f + i * 5 % 4 * 4f, new[] { "leather", "navy", "maroon", "card_dark" }[i % 4], "ink", true);
        for (int i = 0; i < 6; i++) k.Tower(-90f + i * 36f, 82f, 22f, 16f, 26f + i * 3 % 4 * 7f, "navy_dark", "ink", true);

        // Lobby and arcade in front, a corridor, two halls, and a store room at the back
        const float low = 4.6f, high = 6.6f;
        k.Wall(-12f, -13f, 12f, -13f, low, "red_dark", "maroon", false, PlaceKit.Window(1f, 7.6f, 0.6f, 3f), PlaceKit.Door(8.8f, 11.2f, 2.7f), PlaceKit.Door(12.8f, 15.2f, 2.7f), PlaceKit.Window(16.4f, 23f, 0.6f, 3f));
        k.Wall(12f, -13f, 12f, -10f, low, "red_dark", "maroon", false); k.Wall(12f, -10f, 20f, -10f, low, "navy", "navy", false, PlaceKit.Window(1.2f, 6.8f, 0.9f, 2.9f)); k.Wall(20f, -10f, 20f, -2f, low, "navy", "navy", false, PlaceKit.Door(3.2f, 4.8f, 2.4f));
        k.Wall(-12f, -2f, -12f, -13f, low, "red_dark", "maroon", false, PlaceKit.Door(1.6f, 3.2f, 2.4f), PlaceKit.Window(5f, 9.6f, 0.9f, 2.9f));
        k.Wall(12f, -2f, 12f, -10f, low, "navy", "maroon", false, PlaceKit.Door(1.4f, 6.4f, 3f));
        k.Wall(-20f, -2f, 20f, -2f, high, "red_dark", "maroon", false, PlaceKit.Door(12f, 14.2f, 2.6f), PlaceKit.Door(25.8f, 28f, 2.6f), PlaceKit.Door(35.6f, 37.2f, 2.4f));
        k.Wall(20f, -2f, 20f, 2f, high, "red_dark", "maroon", false); k.Wall(20f, 2f, 24f, 2f, high, "leather", "navy_dark", false, PlaceKit.Door(1.6f, 3.2f, 2.4f)); k.Wall(24f, 2f, 24f, 16f, high, "leather", "navy_dark", false); k.Wall(24f, 16f, 20f, 16f, high, "leather", "navy_dark", false);
        k.Wall(20f, 16f, 20f, 26f, high, "leather", "grey", false, PlaceKit.Window(5f, 8f, 2.2f, 3.2f)); k.Wall(20f, 26f, 8f, 26f, high, "leather", "grey", false, PlaceKit.Door(3f, 4.8f, 2.4f)); k.Wall(8f, 26f, 4f, 26f, high, "leather", "maroon", false, PlaceKit.Door(1.1f, 2.9f, 2.4f));
        k.Wall(4f, 26f, -20f, 26f, high, "leather", "navy_dark", false); k.Wall(-20f, 26f, -20f, -2f, high, "leather", "navy_dark", false, PlaceKit.Door(16.4f, 18.2f, 2.4f));
        k.Wall(-20f, 2f, 20f, 2f, 6.4f, "maroon", "navy_dark", false, PlaceKit.Door(2.4f, 4.4f, 2.5f), PlaceKit.Door(18.2f, 20.2f, 2.5f), PlaceKit.Door(24.9f, 27.1f, 2.8f), PlaceKit.Door(29.4f, 31.4f, 2.5f));
        k.Wall(4f, 26f, 4f, 2f, 6.4f, "navy_dark", "maroon", false, PlaceKit.Door(3.2f, 5f, 2.4f)); k.Wall(8f, 2f, 8f, 26f, 6.4f, "navy_dark", "maroon", false, PlaceKit.Door(10.8f, 12.6f, 2.4f), PlaceKit.Door(17f, 18.8f, 2.4f)); k.Wall(8f, 16f, 20f, 16f, 6.4f, "navy_dark", "grey", false);
        k.Tiles(-11.9f, -12.9f, 11.9f, -2f, 1.2f, "red_dark", "maroon", 0.034f); k.Tiles(12f, -9.9f, 19.9f, -2f, 1f, "navy", "ink", 0.034f); k.Tiles(-19.9f, -2f, 19.9f, 2f, 1f, "maroon", "red_dark", 0.034f); k.Tiles(4f, 2f, 8f, 25.9f, 1f, "maroon", "red_dark", 0.034f);
        k.Tiles(-19.9f, 2f, 4f, 25.9f, 2f, "navy_dark", "charcoal", 0.034f); k.Tiles(8f, 2f, 23.9f, 16f, 2f, "charcoal", "navy_dark", 0.034f); k.Tiles(8f, 16f, 19.9f, 25.9f, 1.5f, "grey", "tile_b", 0.034f);
        k.Slab(-12f, -13f, 12f, -2f, 3.95f, 0.12f, "cream"); k.Slab(-12f, -13f, 12f, -2f, 4.42f, 0.12f, "charcoal"); k.Slab(12f, -10f, 20f, -2f, 3.95f, 0.12f, "navy_dark"); k.Slab(12f, -10f, 20f, -2f, 4.42f, 0.12f, "charcoal"); k.Slab(-20f, -2f, 20f, 2f, 3.5f, 0.12f, "cream"); k.Slab(4f, 2f, 8f, 26f, 3.5f, 0.12f, "cream");
        k.Slab(-20f, 2f, 4f, 26f, 6.4f, 0.12f, "ink"); k.Slab(8f, 2f, 24f, 16f, 6.4f, 0.12f, "ink"); k.Slab(8f, 16f, 20f, 26f, 3.9f, 0.12f, "grey"); k.Slab(-20f, -2f, 20f, 26f, 6.62f, 0.12f, "charcoal"); k.Slab(20f, 2f, 24f, 16f, 6.62f, 0.12f, "charcoal");

        // A stepped front with a marquee
        for (int i = 0; i < 5; i++) foreach (int s in new[] { -1, 1 }) { float hi = 9.6f - i * 1.05f; k.Box(new Vector3(s * (0.7f + i * 1.5f), hi / 2f + 2.2f, -12.7f), new Vector3(1.4f, hi - 4.4f, 0.7f), i % 2 == 0 ? "red_dark" : "maroon"); k.Box(new Vector3(s * (0.7f + i * 1.5f), hi, -12.7f), new Vector3(1.5f, 0.14f, 0.8f), "gold"); }
        k.Box(new Vector3(0f, 6.4f, -13.25f), new Vector3(0.5f, 6f, 0.7f), "navy"); foreach (int s in new[] { -1, 1 }) k.Box(new Vector3(s * 0.3f, 6.4f, -13.25f), new Vector3(0.1f, 6.1f, 0.76f), "gold"); k.Put("popcorn", 0f, -13.2f, 180f, 9.65f, false, 8f);
        k.Slab(-6.6f, -16.4f, 6.6f, -13.1f, 3.4f, 0.5f, "maroon"); k.Box(new Vector3(0f, 3.65f, -16.42f), new Vector3(13.3f, 0.14f, 0.1f), "gold"); k.Put("sign_cinema", 0f, -16.2f, 180f, 4.5f, false); foreach (float x in new[] { -6.2f, 6.2f }) k.Box(new Vector3(x, 1.7f, -16f), new Vector3(0.2f, 3.4f, 0.2f), "gold", null, true);
        for (int i = 0; i < 20; i++) k.Box(new Vector3(-6.2f + i * 0.652f, 3.42f, -16.38f), new Vector3(0.16f, 0.16f, 0.16f), i % 2 == 0 ? "mustard" : "white");
        k.Lamp(-3f, 3.4f, -15.2f, 10f, 9f, warm, false); k.Lamp(3f, 3.4f, -15.2f, 10f, 9f, warm, false);
        k.Put("board_popcorn", -9.6f, -13.2f, 180f, 3.78f, false, 0.7f); k.Put("board_camera", 9.6f, -13.2f, 180f, 3.78f, false, 0.7f); k.Put("board_wanted", -17f, -2.2f, 180f, 2.6f, false); k.Put("board_pizza", 16f, -10.2f, 180f, 3.7f, false, 0.6f);

        // Lobby: popcorn in the middle, tickets to the left
        k.Counter(0f, -5.6f, 180f, 8f, 0.9f, 1.05f, "red", "cream", true, I("Popcorn"), I("Soda"), I("Popcorn"), I("Candy")); foreach (float x in new[] { -3.2f, -1.9f, 1.9f }) k.Put("popcorn_machine", x, -2.5f, 180f); k.Put("fridge_soda", 0f, -2.75f, 180f, 0f, true, 0.9f); k.Put("water_cooler", 3.4f, -2.5f, 180f);
        k.Counter(-9.6f, -9.4f, 90f, 2.8f, 0.8f, 1.1f, "mustard", "wood_dark", false); k.Put("office_chair", -10.7f, -9.2f, 80f); k.Box(new Vector3(-9.6f, 2.75f, -9.4f), new Vector3(0.3f, 1.1f, 1.9f), "navy"); k.Put("board_popcorn", -9.43f, -9.4f, 90f, 2.75f, false, 0.55f);
        k.Put("rope_post", -6.9f, -8.4f, 0f); k.Put("rope_post", -6.9f, -10.6f, 0f); k.Put("rope_post", 3.4f, -8f, 90f);
        k.Stand("pedestal", 9.8f, -9.2f, -90f, 0.96f, 0.62f, 0f, false, 1f, I("Popcorn")); k.Table("stall_counter", 8.6f, -3.2f, 180f, false, I("Popcorn"), I("ChocolateBar"));
        k.Put("column", -5.6f, -7.4f); k.Put("column", 5.6f, -7.4f); k.Put("sofa", 8.8f, -12.2f, 0f); k.Put("plant", 10.95f, -12.1f); k.Put("plant", -10.9f, -12f, 60f); k.Put("display_chips", -8.4f, -3.5f, 200f); k.Put("bin", 4.4f, -12.4f); k.Put("rug", 0f, -10.4f, 0f, 0.04f, false); k.Put("cork_board", -11.84f, -11.3f, 90f, 2f, false, 0.7f);
        k.Put("poster_popcorn", -5f, -2.16f, 180f, -0.4f, false); k.Put("poster_wanted", 5f, -2.16f, 180f, -0.4f, false); k.Put("poster_banana", 11.84f, -11.6f, -90f, -0.4f, false); k.Coats(-10.9f, -6.6f, 90f);
        k.Lamp(-7f, 3.9f, -8f, 8f, 10f, warm); k.Lamp(0f, 3.9f, -7.4f, 8f, 10f, warm); k.Lamp(7f, 3.9f, -8f, 8f, 10f, warm); k.Camera(-11.7f, 3.3f, -2.4f, 135f);
        // Arcade
        foreach (float z in new[] { -8.8f, -7.9f, -4.2f, -3.3f }) k.Put("arcade", 19.5f, z, -90f); k.Put("arcade", 15.2f, -6.5f, 0f); k.Put("arcade", 16.1f, -6.5f, 0f); k.Put("arcade", 15.2f, -7.4f, 180f); k.Put("arcade", 16.1f, -7.4f, 180f); k.Put("jukebox", 13.2f, -9.4f, 0f); k.Put("stool", 15.3f, -5.4f); k.Put("board_cup", 13.8f, -2.18f, 180f, 2.3f, false, 0.55f); k.Hide(17.6f, -9.1f, 1.3f, 1.2f, false); k.Put("vending", 16.6f, -9.4f, 0f);
        k.Lamp(16f, 3.9f, -6f, 8f, 9f, C(0.85f, 0.5f, 1f));

        // Corridors
        string[] films = { "donut", "camera", "cone", "chili" }; for (int i = 0; i < 4; i++) k.Put("poster_" + films[i], new[] { -13f, -9f, 2.4f, 12.6f }[i], 1.86f, 180f, -0.4f, false); k.Put("bench", -11f, 1.6f, 180f); k.Put("bin", -6f, 1.5f); k.Put("plant", -19f, 1.05f, 30f); k.Put("sofa", 16f, 1.25f, 180f); k.Put("plant", 19.2f, 1.2f, 80f); k.Put("lamp_floor", 14.4f, 1.5f); k.Put("vending", -18.6f, -1.5f, 0f);
        k.Put("board_cone", -11f, 1.86f, 180f, 2.4f, false, 0.45f);
        k.Coats(6.85f, 9.4f, 0f); k.Put("poster_cup", 4.16f, 7f, 90f, -0.4f, false); k.Put("poster_yum", 4.16f, 16f, 90f, -0.4f, false); k.Put("poster_pizza", 7.84f, 5f, -90f, -0.4f, false); k.Put("crate", 7.3f, 25f, 10f); k.Put("crate", 7.3f, 23.95f, -5f); k.Put("water_cooler", 4.5f, 11.4f, 90f); k.Put("bin", 7.5f, 16f);
        k.Lamp(-14f, 3.45f, 0f, 5f, 9f, warm); k.Lamp(2f, 3.45f, 0f, 5f, 9f, warm); k.Lamp(15f, 3.45f, 0f, 5f, 8f, warm); k.Lamp(6f, 3.45f, 8f, 5f, 8f, warm); k.Lamp(6f, 3.45f, 20f, 5f, 8f, warm);
        k.Camera(7.7f, 2.95f, 25.6f, 190f);

        // The big hall. The outer blocks turn towards the screen.
        for (int r = 0; r < 6; r++)
        {
            float z = 7f + r * 2.3f;
            for (int i = 0; i < 2; i++) if (r != 3 || i == 0) k.Put("cinema_seats", -9.25f + i * 2.5f, z, 0f);
            for (int i = 0; i < 2; i++) if (r > 0 || i == 0) k.Put("cinema_seats", -14.6f - i * 2.42f, z + 0.3f + i * 0.6f, 14f);
            if (r != 4) k.Put("cinema_seats", -1.7f, z + 0.3f, -14f);
        }
        k.Box(new Vector3(-8f, 3.7f, 25.72f), new Vector3(13.2f, 5f, 0.16f), "ink"); k.Box(new Vector3(-8f, 3.7f, 25.6f), new Vector3(12.8f, 4.6f, 0.12f), "white"); k.Put("board_popcorn", -8f, 25.52f, 180f, 3.7f, false, 2.5f);
        k.Box(new Vector3(-8f, 0.3f, 24.7f), new Vector3(17f, 0.6f, 2.2f), "wood_dark", null, true); foreach (int s in new[] { -1, 1 }) { for (int i = 0; i < 6; i++) k.Box(new Vector3(-8f + s * (6.9f + i * 0.4f), 3.4f, 25.5f - i % 2 * 0.14f), new Vector3(0.42f, 5.8f, 0.2f), i % 2 == 0 ? "red_dark" : "red"); k.Box(new Vector3(-8f + s * 7.6f, 1.5f, 24.4f), new Vector3(0.9f, 1.8f, 0.8f), "ink"); }
        k.Box(new Vector3(-8f, 6.15f, 25.4f), new Vector3(17.4f, 0.5f, 0.4f), "red_dark"); k.Lamp(-8f, 4.4f, 22.4f, 20f, 15f, C(0.80f, 0.90f, 1f), false); k.Lamp(-8f, 5.8f, 9.5f, 6f, 14f, C(0.45f, 0.50f, 0.95f), false);
        for (int i = 0; i < 6; i++) { k.Box(new Vector3(-19.8f, 2.6f, 4.4f + i * 3.6f), new Vector3(0.12f, 5.2f, 0.9f), "red_dark"); k.Box(new Vector3(-19.7f, 2.4f, 4.4f + i * 3.6f), new Vector3(0.16f, 0.5f, 0.24f), "mustard"); if (i < 5) { k.Box(new Vector3(3.8f, 2.6f, 4.4f + i * 3.6f), new Vector3(0.12f, 5.2f, 0.9f), "red_dark"); k.Box(new Vector3(3.7f, 2.4f, 4.4f + i * 3.6f), new Vector3(0.16f, 0.5f, 0.24f), "mustard"); } }
        k.Counter(-8.4f, 3.2f, 0f, 4f, 0.8f, 1f, "wood_dark", "red", false, I("Popcorn"), I("Soda")); k.Table("stall_counter", 2.7f, 11.6f, -90f, false, I("Popcorn")); k.Put("popcorn_machine", 3.3f, 13.7f, -90f); k.Put("bin", 3.4f, 9.8f); k.Put("trolley", 3.2f, 17.4f, 160f);
        k.Hide(-18.5f, 24.6f, 2f, 2f, true); k.Box(new Vector3(-18.6f, 2.6f, 23.5f), new Vector3(1.6f, 5.2f, 0.1f), "red_dark", null, true); k.Hide(2.4f, 24.8f, 2.4f, 1.8f, true); k.Box(new Vector3(2.7f, 2.6f, 23.8f), new Vector3(2.2f, 5.2f, 0.1f), "red_dark", null, true); k.Put("clothes_rack", -12.6f, 3.4f, 20f, 0f, false); k.Hide(-12.6f, 3.4f, 1.5f, 1.5f, false, 20f);
        k.Put("backpack", -4.2f, 9.8f, 160f, 0.2f, false); k.Put("rope_post", -18.4f, 5f, 80f);

        // The small hall is turned a quarter: its screen is on the right
        for (int r = 0; r < 4; r++) for (int i = 0; i < 3; i++) if (r != 1 || i != 2) k.Put("cinema_seats", 12.4f + r * 2.3f, new[] { 5.4f, 7.9f, 12.2f }[i], 90f);
        k.Box(new Vector3(23.76f, 3.4f, 9f), new Vector3(0.16f, 4.3f, 8.6f), "ink"); k.Box(new Vector3(23.66f, 3.4f, 9f), new Vector3(0.1f, 3.9f, 8.2f), "cream"); k.Put("board_wanted", 23.58f, 9f, -90f, 3.4f, false, 2.05f); foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 4; i++) k.Box(new Vector3(23.6f - i % 2 * 0.12f, 3.2f, 9f + s * (4.5f + i * 0.4f)), new Vector3(0.2f, 5.6f, 0.42f), i % 2 == 0 ? "teal" : "leaf_dark");
        k.Lamp(21.6f, 4f, 9f, 13f, 11f, C(1f, 0.92f, 0.76f), false); k.Lamp(11f, 5.8f, 9f, 4f, 10f, C(0.5f, 0.5f, 0.95f), false);
        k.Counter(9.2f, 8.4f, 90f, 2.6f, 0.8f, 1f, "teal", "wood_dark", false, I("Popcorn"), I("ChocolateBar")); k.Put("popcorn_machine", 8.6f, 5.8f, 90f); k.Coats(20f, 14.6f, 90f); k.Put("teddy", 14.75f, 7.6f, 90f, 0.5f, false); k.Put("board_donut", 15.4f, 15.84f, 180f, 3f, false, 0.8f); k.Put("board_pizza", 13.6f, 2.16f, 0f, 3f, false, 0.8f); k.Put("bin", 23.2f, 15.2f);

        // Store room and projector workshop
        k.LowShelf(11.4f, 22.6f, 90f, I("Popcorn"), I("Soda"), I("Crisps")); k.LowShelf(15.6f, 20.4f, 0f, I("Popcorn"), I("Candy")); k.Fort(18f, 24f, 180f); k.Put("popcorn_machine", 9.6f, 16.6f, 0f); k.Put("popcorn_machine", 10.9f, 16.6f, 12f); k.Put("moving_boxes", 8.9f, 25.2f, 180f);
        k.Put("office_desk", 18.4f, 16.7f, 0f); k.Put("office_chair", 18.2f, 17.7f, 190f); k.Put("board_wanted", 14.4f, 16.16f, 0f, 2.3f, false, 0.6f); k.Put("crate", 19.3f, 19.8f, 10f); k.Put("crate", 19.3f, 20.85f, -5f); k.Put("crate", 19.3f, 20.2f, 20f, 0.8f, false);
        k.Box(new Vector3(14.4f, 0.55f, 17.4f), new Vector3(0.8f, 1.1f, 1.3f), "steel", null, true); k.Box(new Vector3(14.4f, 1.4f, 17.4f), new Vector3(0.5f, 0.6f, 1.1f), "ink"); k.Box(new Vector3(14.4f, 1.45f, 18.1f), new Vector3(0.24f, 0.24f, 0.4f), "brass"); foreach (float z in new[] { 17f, 17.8f }) { k.Box(new Vector3(14.4f, 2.1f, z), new Vector3(0.08f, 0.7f, 0.7f), "grey"); k.Box(new Vector3(14.4f, 2.1f, z), new Vector3(0.07f, 0.7f, 0.7f), "charcoal", Quaternion.Euler(45f, 0f, 0f)); }
        k.Lamp(14f, 3.85f, 21f, 9f, 11f, C(1f, 0.92f, 0.78f)); k.Put("sign_staff", 7.86f, 19.9f, -90f, 2.9f, false, 0.7f);

        // Street, garden and alleys
        k.Put("car_navy", -14f, -22.4f, 90f); k.Put("car_taxi", 9f, -22.5f, 90f); k.Put("car_cream", 25f, -27.4f, -90f); k.Put("van", -24f, -27.3f, -90f); k.Put("scooter", 13.4f, -19.6f, 40f); k.Put("bicycle", 14.6f, -13.6f, 90f);
        k.Streetlamp(-9f, -20.6f, 0f, warm, 20f); k.Streetlamp(17f, -20.6f, 0f, warm, 20f); k.Streetlamp(-25.4f, -19f, 60f, warm, 18f); k.Streetlamp(29.4f, -8f, -90f, cold, 18f); k.Streetlamp(29f, 20f, -120f, cold, 18f); k.Streetlamp(-21.2f, 27.6f, -90f, cold, 20f);
        k.Put("bench", -7.8f, -13.9f, 180f); k.Put("bench", 8.6f, -13.9f, 180f); k.Put("topiary", -5.4f, -13.9f); k.Put("topiary", 4.8f, -13.9f); k.Put("bin", 10.4f, -14f); k.Row("rope_post", -3.6f, -17.6f, 0f, 2, 1.94f, 0f); k.Row("rope_post", 2f, -17.6f, 0f, 2, 1.94f, 0f); k.Ground(-0.9f, -21.4f, 0.9f, -13.2f, "red", 0.04f); k.Put("food_truck", 25.6f, -15.4f, 200f);
        k.Ground(-26.4f, -13f, -12.3f, -2.3f, "leaf_dark", 0.032f); k.Path("grey", 2.4f, new Vector2(-19f, -13f), new Vector2(-19f, -3f)); k.Tiles(-22.8f, -11.4f, -15.4f, -4f, 0.9f, "grey", "steel", 0.036f); k.Put("fountain", -19.1f, -7.7f, 0f, 0.03f); k.Lamp(-19.1f, 3.2f, -7.7f, 8f, 9f, C(0.55f, 0.85f, 1f), false);
        k.Put("bench", -15.8f, -9.6f, -70f); k.Put("bench", -22.6f, -5.6f, 110f); k.Bush(-14f, -11.4f, 10f); k.Bush(-24.4f, -11.6f, 0f); k.Bush(-24.6f, -3.6f, 90f); k.Bush(-14.6f, -6.4f, 90f, 1f); k.Put("flowers", -16.4f, -12f, 0f, 0f, false); k.Put("flowers", -22f, -12.2f, 40f, 0f, false); k.Put("flowers", -14f, -3.4f, 20f, 0f, false);
        k.Put("dumpster", -21.3f, 3f, 90f); k.Put("pipes", -20.12f, 1f, -90f, 0f, false); k.Put("pipes", -20.12f, 17.6f, -90f, 0f, false); k.Put("board_wanted", -20.2f, 22.4f, -90f, 3.4f, false, 0.8f); k.Hide(-21f, 5f, 1.4f, 1.5f, false); k.Put("crate", -21f, 6.4f, 12f); k.Put("dumpster", -25.8f, 11f, 90f); k.Put("tyres", -26.2f, 5.6f); k.Put("barrel_red", -26.2f, 4.7f); k.Put("moving_boxes", -21f, 12.4f, 90f); k.Fort(-22.6f, 20.4f, 90f); k.Put("container_teal", -28.6f, 18.4f, 4f); k.Put("board_donut", -20.2f, 14f, -90f, 3f, false, 0.8f); k.Put("kitty_ginger", -25.8f, 11f, 60f, 1.3f, false);
        k.Put("dumpster", -2f, 27f, 0f); k.Hide(-4f, 27f, 1.5f, 1.4f, false); k.Put("crate", -5.4f, 26.8f, 20f); k.Put("pallet_boxes", -14f, 27f, 8f); k.Put("barrel_blue", -12.8f, 26.8f); k.Put("pallet_boxes", 12f, 30f, 60f); k.Put("pipes", 1f, 26.1f, 0f, 0f, false); k.Put("pipes", -10f, 26.1f, 0f, 0f, false); k.Put("kitty_black", 1.8f, 27.2f, 220f, 0f, false);
        k.Put("container_orange", 28f, 12f, 88f); k.Fort(22.4f, 22f, -90f); k.Put("car_red", 27.4f, 1f, 176f); k.Put("dumpster", 21.2f, 0.8f, 90f); k.Bush(24.6f, -8.4f, 90f); k.Bush(29.4f, 26.8f, 80f); k.Put("pallet_boxes", 25f, 17.8f, 20f); k.Put("tyres", 24.8f, 4.4f); k.Put("portaloo", 30f, -3f, -90f); k.Put("roller_door", 24.14f, 11f, 90f, 0f, false, 0.8f); k.Put("board_popcorn", 24.16f, 5.8f, 90f, 3.6f, false);
        k.Fence(-32.8f, -13.4f, -32.8f, -21f, "barrier", 2.3f); k.Fence(-26.6f, 26.4f, -26.6f, 30.6f, "barrier", 2.3f);
        for (int i = 0; i < 9; i++) k.Tree("tree", -56f + i * 14f, -30.4f, 0.8f + i % 3 * 0.12f);
        k.Sky(new Rect(-38f, -34f, 74f, 70f), true, false, Weather.EKind.Rain, Weather.EKind.Cloudy, Weather.EKind.Fog, Weather.EKind.Snow);
        Getaway run = k.OnFoot(-31.6f, 23.5f, 2.6f, 6f, "Slip out through the dark alley behind the cinema, far left.");
        End(k, "Cinema", run, k.Point("Checkout", 0f, -7.2f, 0f), k.Point("Exit", -5f, -20f, 0f), null, k.Area(0f, -9.6f, 20f, 5f), k.Area(0f, -0.4f, 36f, 2.6f), k.Area(-8f, 21.4f, 20f, 3.4f), k.Area(-12f, 11.6f, 1.6f, 14f), k.Area(14.6f, 10f, 11f, 1.4f), k.Area(6f, 13f, 3f, 20f), k.Area(14f, -4.4f, 3f, 3.4f), k.Area(13.4f, 22.8f, 2.4f, 5f), k.Area(0f, -18.8f, 36f, 2.4f));
    }
}
