using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- the museum of snacks
    public static void Museum()
    {
        PlaceKit k = Begin("Museum", -9f, -26.5f, 28f);
        Sky("Museum", 40f, 32f, C(1f, 0.94f, 0.82f), 1.4f, C(0.56f, 0.62f, 0.72f), C(0.54f, 0.52f, 0.48f), C(0.36f, 0.35f, 0.30f), C(0.16f, 0.42f, 0.74f), C(0.52f, 0.74f, 0.90f), 0f, C(0.88f, 0.92f, 0.92f), 50f, 165f);
        k.Ground(-120f, -120f, 120f, 120f, "grass");
        k.Bounds(-36f, -30.5f, 36f, 37f);
        k.Road(-120f, 120f, -34.5f, 7f);
        k.Ground(-120f, 29.4f, 32f, 34.6f, "charcoal", 0.012f); k.Ground(8f, 27.2f, 32f, 29.4f, "charcoal", 0.012f); k.Ground(20.2f, 20.2f, 27f, 27.2f, "charcoal", 0.012f);
        Hills(k, "grass", 118f);
        Color warm = C(1f, 0.90f, 0.74f), gold = C(1f, 0.80f, 0.38f), cold = C(0.86f, 0.94f, 1f);

        // An eight-sided hall in the middle, a temple front, and wings of different sizes all around it
        const float h = 5.2f, hall = 7.6f;
        k.Wall(-18f, -10f, 18f, -10f, h, "cream", "wall", true, PlaceKit.Window(2f, 5f, 1.2f, 3.4f), PlaceKit.Window(6f, 9f, 1.2f, 3.4f), PlaceKit.Window(11.2f, 14.6f, 0.6f, 3.6f), PlaceKit.Door(16f, 20f, 3.3f), PlaceKit.Window(21.4f, 24.8f, 0.6f, 3.6f), PlaceKit.Window(27.4f, 34.6f, 0.6f, 3.4f));
        k.Wall(18f, -10f, 18f, -2f, h, "cream", "wall", true, PlaceKit.Window(5f, 7.2f, 1.2f, 3.4f));
        k.Wall(18f, -2f, 22f, -2f, h, "cream", "maroon", false);
        k.Wall(22f, -2f, 22f, 10f, h, "cream", "maroon", false, PlaceKit.Window(1.8f, 4.4f, 1.8f, 3.6f), PlaceKit.Window(7.4f, 10f, 1.8f, 3.6f));
        k.Wall(22f, 10f, 24f, 10f, h, "cream", "wall", false);
        k.Wall(24f, 10f, 24f, 20f, h, "cream", "wall", true, PlaceKit.Window(0.8f, 4f, 0.6f, 3.2f), PlaceKit.Door(4.4f, 6.4f, 2.8f), PlaceKit.Window(6.8f, 9.4f, 0.6f, 3.2f));
        k.Wall(24f, 20f, 20f, 20f, h, "cream", "wall", true, PlaceKit.Window(0.8f, 3.2f, 1.2f, 3.2f));
        k.Wall(20f, 20f, 20f, 27f, h, "tan", "grey", false, PlaceKit.Door(2.5f, 4.3f, 2.8f));
        k.Wall(20f, 27f, 8f, 27f, h, "tan", "grey", false, PlaceKit.Window(2f, 5f, 3f, 4.2f), PlaceKit.Door(9.7f, 11.3f, 2.4f));
        k.Wall(8f, 27f, -8f, 27f, h, "cream", "navy_dark", false);
        k.Wall(-8f, 27f, -8f, 23f, h, "cream", "navy_dark", false);
        k.Wall(-8f, 23f, -20f, 23f, h, "cream", "mustard", false, PlaceKit.Window(2f, 5f, 1.8f, 3.6f), PlaceKit.Window(7f, 10f, 1.8f, 3.6f));
        k.Wall(-20f, 23f, -20f, 11f, h, "cream", "mustard", false, PlaceKit.Window(4.6f, 7.6f, 1.8f, 3.6f));
        k.Wall(-20f, 11f, -26f, 11f, h, "cream", "olive", false);
        k.Wall(-26f, 11f, -26f, -2f, h, "cream", "olive", false, PlaceKit.Window(2f, 5.4f, 1.6f, 3.8f), PlaceKit.Window(7.6f, 11f, 1.6f, 3.8f));
        k.Wall(-26f, -2f, -18f, -2f, h, "cream", "olive", false, PlaceKit.Door(2.4f, 4.2f, 2.6f));
        // Inside
        k.Wall(-8f, -10f, -8f, -2f, h, "wall", "wall", true, PlaceKit.Door(3f, 4.8f)); k.Wall(8f, -2f, 8f, -10f, h, "wall", "wall", true, PlaceKit.Door(2.5f, 5.5f, 3f));
        k.Wall(-18f, -2f, -8f, -2f, h, "wall", "olive", false, PlaceKit.Door(4f, 5.8f)); k.Wall(8f, -2f, 18f, -2f, h, "wall", "maroon", false, PlaceKit.Door(5f, 6.8f));
        k.Wall(-8f, -2f, 8f, -2f, hall, "wall", "cream", true, PlaceKit.Door(6f, 10f, 3.4f));
        k.Wall(8f, -2f, 8f, 14f, hall, "maroon", "cream", true, PlaceKit.Door(6.5f, 9.5f, 3.2f), PlaceKit.Door(13f, 14.6f, 2.4f));
        k.Wall(8f, 14f, -8f, 14f, hall, "maroon", "cream", true, PlaceKit.Door(6.4f, 9.6f, 3.2f));
        k.Wall(-8f, 14f, -8f, -2f, hall, "olive", "cream", true, PlaceKit.Door(6.5f, 9.5f, 3.2f));
        k.Wall(-8f, 2.7f, -3.3f, -2f, 6.95f, "grey", "cream", true); k.Wall(3.3f, -2f, 8f, 2.7f, 6.95f, "grey", "cream", true);
        k.Wall(8f, 9.3f, 3.3f, 14f, 6.95f, "grey", "cream", true, PlaceKit.Door(2.5f, 4.1f, 2.4f)); k.Wall(-3.3f, 14f, -8f, 9.3f, 6.95f, "grey", "cream", true, PlaceKit.Door(2.5f, 4.1f, 2.4f));
        k.Wall(-8f, 17f, -8f, 14f, h, "mustard", "maroon", false, PlaceKit.Door(0.7f, 2.3f)); k.Wall(8f, 14f, 8f, 17f, h, "grey", "maroon", false, PlaceKit.Door(0.7f, 2.3f));
        k.Wall(-8f, 17f, 8f, 17f, h, "maroon", "navy_dark", false, PlaceKit.Window(1.6f, 5.4f, 0.9f, 3f), PlaceKit.Door(6.8f, 9.2f, 3f), PlaceKit.Window(10.6f, 14.4f, 0.9f, 3f));
        k.Wall(-8f, 23f, -8f, 17f, h, "mustard", "navy_dark", false); k.Wall(8f, 17f, 8f, 27f, h, "grey", "navy_dark", false, PlaceKit.Door(5f, 6.6f, 2.4f));
        k.Wall(-20f, 11f, -8f, 11f, h, "olive", "mustard", false, PlaceKit.Door(4.5f, 7f, 3f));
        k.Wall(22f, 10f, 8f, 10f, h, "wall", "maroon", false, PlaceKit.Door(4f, 6f, 2.8f));
        k.Wall(11f, 20f, 11f, 10f, h, "grey", "wall", true, PlaceKit.Door(1.4f, 3f, 2.4f)); k.Wall(11f, 27f, 11f, 20f, h, "grey", "grey", false, PlaceKit.Door(3.4f, 5f, 2.4f)); k.Wall(11f, 20f, 20f, 20f, h, "wall", "grey", false);

        k.Room(-8f, -10f, 8f, -2f, 4.7f, 1.6f, "white", "tile_b", "wall", "charcoal"); k.Room(-18f, -10f, -8f, -2f, 4.7f, 1f, "wood", "wood_dark", "wall", "charcoal"); k.Room(8f, -10f, 18f, -2f, 4.7f, 1f, "tile_a", "white", "wall", "charcoal");
        k.Room(-8f, -2f, 8f, 14f, 7f, 1.6f, "white", "tile_b", "wall", "charcoal"); k.Room(-26f, -2f, -8f, 11f, 4.7f, 1.5f, "wood", "straw", "wall", "charcoal"); k.Room(-20f, 11f, -8f, 23f, 4.7f, 1.2f, "cream", "tile_a", "cream", "charcoal");
        k.Room(8f, -2f, 22f, 10f, 4.7f, 1f, "wood_dark", "wood", "cream", "charcoal"); k.Room(-8f, 14f, 8f, 17f, 4.7f, 1.5f, "maroon", "red_dark", "cream", "charcoal"); k.Room(-8f, 17f, 8f, 27f, 4.7f, 2f, "charcoal", "navy_dark", "navy", "charcoal");
        k.Room(8f, 10f, 11f, 27f, 4.7f, 1.5f, "grey", "tile_b", "grey", "charcoal"); k.Room(11f, 10f, 24f, 20f, 4.7f, 1f, "white", "teal", "wall", "charcoal"); k.Room(11f, 20f, 20f, 27f, 4.7f, 3f, "grey", "tile_b", "grey", "charcoal");

        // Temple front
        k.Tiles(-9.4f, -15.4f, 9.4f, -10.2f, 1.3f, "cream", "tile_b", 0.03f);
        foreach (float x in new[] { -8f, -5.3f, -2.7f, 2.7f, 5.3f, 8f }) k.Put("column", x, -13.6f);
        k.Slab(-9f, -14.3f, 9f, -10.1f, 3.7f, 1.3f, "cream"); k.Gable(-9f, -13.9f, 9f, -10.6f, 5f, 2.4f, "teal", "cream");
        k.Put("sign_museum", 0f, -14.32f, 180f, 4.35f, false);
        // The dome, seen from the garden
        Vector3 Round(float angle, float radius, float y) => new Vector3(Mathf.Sin(angle * Mathf.Deg2Rad) * radius, y, 6f + Mathf.Cos(angle * Mathf.Deg2Rad) * radius);
        for (int i = 0; i < 16; i++)
        {
            float a = i * 22.5f, b = a + 22.5f;
            k.Face(i % 2 == 0 ? "cream" : "navy", Round(b, 6f, 7.4f), Round(b, 6f, 9.2f), Round(a, 6f, 9.2f), Round(a, 6f, 7.4f));
            float[] radius = { 6.4f, 6f, 4.6f, 2.4f, 0.5f }, height = { 9.2f, 10.8f, 12.6f, 13.8f, 14.1f };
            for (int r = 0; r < 4; r++) k.Face(i % 2 == 0 ? "teal" : "leaf_dark", Round(b, radius[r], height[r]), Round(b, radius[r + 1], height[r + 1]), Round(a, radius[r + 1], height[r + 1]), Round(a, radius[r], height[r]));
        }
        k.Box(new Vector3(0f, 14.7f, 6f), new Vector3(0.5f, 1.6f, 0.5f), "gold", Quaternion.Euler(0f, 45f, 0f));

        // The hall: the biggest donut in the country, and eight columns that hold up the dome
        k.Disc(0f, 6f, 5.6f, 5.6f, "maroon", 0.030f, 0f); k.Disc(0f, 6f, 5.2f, 5.2f, "gold", 0.034f, 0f); k.Disc(0f, 6f, 5f, 5f, "cream", 0.038f, 0f); k.Disc(0f, 6f, 3.4f, 3.4f, "teal", 0.042f, 0f);
        k.Put("giant_donut", 0f, 6f, 180f, 0f, true, 1.35f);
        for (int i = 0; i < 8; i++)
        {
            Vector3 p = Round(22.5f + i * 45f, 7.55f, 0f), m = Round(i * 45f, 6.98f, 5.85f);
            k.Put("column", p.x, p.z, 0f, 0f, true, 1.5f);
            k.Box(m, new Vector3(6f, 0.6f, 0.7f), "cream", Quaternion.Euler(0f, i * 45f, 0f)); k.Box(m + Vector3.up * 0.36f, new Vector3(6.2f, 0.12f, 0.9f), "gold", Quaternion.Euler(0f, i * 45f, 0f));
        }
        k.Row("rope_post", -1f, 3.2f, 0f, 2, 2f, 0f); k.Row("rope_post", -1f, 8.8f, 0f, 2, 2f, 0f);
        k.Put("bench", -5.4f, 3.2f, 45f); k.Put("bench", 5.4f, 3.2f, -45f); k.Put("plant", -4.6f, 9.8f); k.Put("plant", 4.4f, 1.0f, 50f);
        k.Coats(-6.5f, 12.5f, 45f); k.Put("bin", -4.7f, 13.4f);        // the attendants' cupboard
        k.Put("trolley", 5f, 13.5f, 90f);
        k.Lamp(-3.6f, 6.2f, 6f, 17f, 14f, warm, false); k.Lamp(3.6f, 6.2f, 6f, 17f, 14f, warm, false);

        // Entrance: tickets left, information right
        k.Counter(-5f, -3.7f, 180f, 3.4f, 0.9f, 1.05f, "navy", "gold", false); k.Counter(5f, -3.7f, 180f, 3f, 0.9f, 1.05f, "navy", "gold", false); k.Hide(-5f, -2.65f, 3f, 1.1f, false); k.Hide(5f, -2.65f, 2.8f, 1.1f, false);
        foreach (float x in new[] { -3f, 3f }) k.Put("column", x, -7.9f, 0f, 0f, true, 1.2f);
        k.Row("rope_post", -5.2f, -5.9f, 90f, 1, 0f, 0f); k.Put("popcorn_machine", 7.2f, -8.9f, -90f); k.Put("plant", -7.1f, -9.1f); k.Put("plant", 7.2f, -3.8f, 0f); k.Put("bench", -5.6f, -9.2f, 0f);
        k.Put("board_donut", -5f, -2.14f, 180f, 3f, false, 0.8f); k.Put("board_popcorn", 5f, -2.14f, 180f, 3f, false, 0.8f); k.Put("rug", 0f, -7.9f, 0f, 0.03f, false); k.Put("rug", 0f, -4.4f, 0f, 0.03f, false);
        k.Lamp(0f, 4.2f, -6f, 13f, 12f, warm, false);

        // Cloakroom, where somebody forgot a bag
        k.Coats(-16.5f, -3.6f, 90f); k.Coats(-16.4f, -6.2f, 70f); k.Coats(-14f, -8.5f, 0f); k.Coats(-11.2f, -8.4f, 15f);
        k.Put("desk", -10f, -3.3f, 180f); BagPickup bag = k.Bag(-10.2f, 1f, -3.3f);
        k.Put("wardrobe", -16.8f, -9.4f, 0f); k.Put("bench", -13.4f, -5.3f, 90f); k.Put("teddy", -13.4f, -5f, 90f, 0.5f, false); k.Put("cork_board", -17.84f, -5f, 90f, 2.5f, false, 0.8f); k.Put("sneakers", -15f, -4.4f, 60f, 0.02f, false);
        k.Lamp(-13f, 4.6f, -6f, 9f, 11f, warm);

        // Gift shop
        Item[] gifts = { I("Teddy"), I("Candy"), I("ChocolateBar"), I("Popcorn") };
        k.LowShelf(11.2f, -8.1f, 0f, gifts); k.LowShelf(11f, -3.7f, 0f, gifts); k.Table("table_farm", 14.6f, -8.9f, 0f, false, I("Teddy"), I("Donuts"));
        k.Counter(16.2f, -5.6f, -90f, 3f, 0.9f, 1.05f, "teal", "cream", false); k.Put("radio", 16.2f, -4.8f, -90f, 1.05f, false);
        k.Put("teddy", 17f, -9f, -40f, 0f, true, 4.4f); k.Put("balloons", 9f, -9.2f, 0f, 0f, false); k.Put("display", 16.6f, -2.7f, 180f); k.Put("board_cone", 13.9f, -9.86f, 0f, 3f, false, 0.6f);
        k.Lamp(13f, 4.6f, -6f, 10f, 11f, warm);

        // The Snackosaurus and its eggs. The jungle is plastic, but thick
        k.Ground(-21.6f, 2.4f, -12.4f, 6.8f, "olive", 0.03f);
        k.Put("dino", -17f, 4.6f, 8f, 0f, true, 1.3f);
        k.Row("rope_post", -20.4f, 2.4f, 0f, 4, 2.2f, 0f); k.Row("rope_post", -20.4f, 6.9f, 0f, 2, 2.2f, 0f); k.Row("rope_post", -14.6f, 6.9f, 0f, 1, 0f, 0f);
        k.Bush(-24.3f, 9.7f, 0f, 1f); k.Bush(-9.8f, 0f, 70f, 1f); k.Bush(-19.8f, 9.8f, 10f, 1f); k.Put("grass_tall", -22.4f, 9.6f, 0f, 0f, false, 1.4f); k.Put("grass_tall", -11.8f, 0.8f, 40f, 0f, false); k.Put("plant", -25f, -1f); k.Put("plant", -24.9f, 5.2f, 70f);
        k.Stand("pedestal", -25f, 2.4f, 90f, 0.96f, 0.62f, 0f, false, 1f, I("Eggs")); k.Stand("pedestal", -25f, 7.4f, 90f, 0.96f, 0.62f, 0f, false, 1f, I("Eggs")); k.Stand("pedestal", -10.6f, 10.2f, 180f, 0.96f, 0.62f, 0f, false, 1f, I("Cheese"));
        k.Put("cork_board", -18f, -1.84f, 0f, 2.6f, false); k.Put("board_wanted", -17.6f, 10.86f, 180f, 2.9f, false); k.Put("board_pizza", -8.14f, 1.4f, -90f, 3f, false, 0.8f); k.Put("bench", -16.4f, 0f, 0f);
        k.Lamp(-21.5f, 4.2f, 4.5f, 12f, 12f, warm, false); k.Lamp(-13f, 4.2f, 4.5f, 12f, 12f, warm, false);

        // The cheese gallery, with a wedge as big as a car
        Vector3 W(float x, float y, float z) => new Vector3(-14.4f, y, 17.4f) + Quaternion.Euler(0f, 25f, 0f) * new Vector3(x, 0f, z);
        k.Box(new Vector3(-14.4f, 0.15f, 17.4f), new Vector3(4.2f, 0.3f, 3f), "charcoal", Quaternion.Euler(0f, 25f, 0f));
        Vector3 tip = W(-1.9f, 0.3f, 0f), tipTop = W(-1.9f, 1.9f, 0f), left = W(1.7f, 0.3f, -1.2f), leftTop = W(1.7f, 1.9f, -1.2f), right = W(1.7f, 0.3f, 1.2f), rightTop = W(1.7f, 1.9f, 1.2f);
        k.Face("gold", tip, tipTop, leftTop, left); k.Face("gold", right, rightTop, tipTop, tip); k.Face("orange", left, leftTop, rightTop, right); k.Face("mustard", tipTop, rightTop, leftTop);
        foreach (Vector3 o in new[] { new Vector3(0f, 0.9f, 0.5f), new Vector3(0.9f, 1.4f, 0.9f), new Vector3(0.9f, 0.8f, 1.2f), new Vector3(-0.8f, 1.3f, 0.5f) }) foreach (int s in new[] { -1, 1 }) k.Box(W(o.x, o.y, s * (o.x + 1.9f) / 3f), new Vector3(0.36f, 0.36f, 0.05f), "orange", Quaternion.Euler(0f, 25f - s * 18.4f, 45f));
        k.Collider(new Vector3(-14.4f, 0.95f, 17.4f), new Vector3(4.2f, 1.9f, 3f), Quaternion.Euler(0f, 25f, 0f));
        foreach (Vector3 p in new[] { new Vector3(-19f, 13.2f, 90f), new Vector3(-19f, 20.6f, 90f), new Vector3(-9f, 20.4f, -90f), new Vector3(-9.6f, 12f, 0f) }) k.Stand("pedestal", p.x, p.y, p.z, 0.96f, 0.62f, 0f, false, 1f, I("Cheese"));
        k.Stand("pedestal", -17.2f, 12f, 0f, 0.96f, 0.62f, 0f, false, 1f, I("Honey")); k.Stand("pedestal", -11.8f, 22.2f, 180f, 0.96f, 0.62f, 0f, false, 1f, I("Pie"));
        k.Counter(-15.4f, 21.3f, 180f, 2.8f, 0.9f, 0.95f, "wood", "cream", false, I("Cheese"), I("Honey")); k.Fort(-18.1f, 16.9f, -90f);
        k.Put("board_cup", -8.14f, 18.6f, -90f, 3f, false, 0.8f); k.Put("plant", -19.2f, 22.2f); k.Put("rope_post", -11f, 14.4f, 90f);
        k.Lamp(-16.8f, 4.2f, 15.4f, 9f, 11f, gold, false); k.Lamp(-11.6f, 4.2f, 19.4f, 9f, 11f, warm, false);

        // A short history of snacks, told round two corners
        k.Box(new Vector3(12.2f, 1.6f, 0.6f), new Vector3(0.3f, 3.2f, 5f), "teal", null, true); k.Box(new Vector3(15.2f, 1.6f, 7.2f), new Vector3(0.3f, 3.2f, 5.4f), "teal", null, true);
        string[] tale = { "Popcorn", "Soda", "Cereal", "Burger", "Cheese", "Candy", "Cheese", "Can" };
        Vector3[] stops = { new Vector3(9.3f, -1.1f, 0f), new Vector3(9.4f, 9.1f, 180f), new Vector3(11.5f, 1.6f, -90f), new Vector3(12.4f, 9.1f, 180f), new Vector3(12.9f, 1.2f, 90f), new Vector3(14.5f, 6.6f, -90f), new Vector3(21f, -1f, -45f), new Vector3(21f, 9f, 225f) };
        for (int i = 0; i < stops.Length; i++) k.Stand("pedestal", stops[i].x, stops[i].y, stops[i].z, 0.96f, 0.62f, 0f, false, 1f, I(tale[i]));
        k.Put("board_popcorn", 12.03f, 0.6f, -90f, 2.2f, false, 0.9f); k.Put("board_camera", 12.37f, -0.4f, 90f, 2.3f, false, 0.7f); k.Put("board_donut", 15.03f, 7.6f, -90f, 2.3f, false, 0.9f); k.Put("board_pizza", 15.37f, 7.6f, 90f, 2.3f, false, 0.9f);
        k.Put("jukebox", 18.6f, -1.3f, 0f); k.Put("arcade", 15.9f, 5.4f, 90f); k.Put("vending", 18.6f, 4.6f, 200f); k.Put("rope_post", 18.4f, 3.2f, 20f); k.Put("rope_post", 19f, 6f, 20f); k.Coats(16.6f, -0.7f, 10f); k.Put("popcorn_machine", 21.4f, 4f, -90f); k.Put("plant", 8.9f, 2.6f);
        k.Lamp(10.4f, 4.2f, 4.4f, 9f, 10f, warm, false); k.Lamp(18.4f, 4.2f, 3.4f, 11f, 11f, warm, false);

        // Hall of fame, then the only three solid gold donuts in the world
        k.Put("bench", -4.6f, 14.6f, 0f); k.Put("bench", 4.6f, 14.6f, 0f); k.Put("board_donut", -4.6f, 14.14f, 0f, 2.6f, false, 0.8f); k.Put("board_wanted", 4.6f, 14.14f, 0f, 2.6f, false, 0.8f); k.Put("plant", -6.9f, 14.7f); k.Lamp(0f, 4.2f, 15.5f, 7f, 9f, warm, false);
        k.Disc(0f, 22.6f, 6.4f, 3.6f, "maroon", 0.03f, 0f); k.Disc(0f, 23.4f, 1.5f, 1.5f, "gold", 0.036f, 0f); k.Disc(-4.6f, 21.8f, 1.3f, 1.3f, "gold", 0.036f, 0f); k.Disc(4.4f, 21.4f, 1.3f, 1.3f, "gold", 0.036f, 0f);
        k.Stand("pedestal", 0f, 23.4f, 180f, 0.96f, 0.62f, 0f, false, 1f, I("GoldenDonut")); k.Stand("pedestal", -4.6f, 21.8f, 160f, 0.96f, 0.62f, 0f, false, 1f, I("GoldenDonut")); k.Stand("pedestal", 4.4f, 21.4f, 200f, 0.96f, 0.62f, 0f, false, 1f, I("GoldenDonut"));
        k.Put("rope_post", -1.6f, 23.4f, 90f); k.Put("rope_post", 1.6f, 23.4f, 90f); k.Put("rope_post", -4.9f, 23.1f, -20f); k.Put("rope_post", 4.8f, 22.7f, 20f);
        foreach (float x in new[] { -2.9f, 2.9f }) k.Put("column", x, 26.2f, 0f, 0f, true, 1.2f);
        for (int i = 0; i < 5; i++) k.Box(new Vector3(-2.2f + i * 1.1f, 2.2f, 26.74f), new Vector3(0.6f, 4f, 0.16f), i % 2 == 0 ? "gold" : "maroon");
        k.Fort(-6f, 24.9f, 0f);        // new exhibits, still packed
        k.Box(new Vector3(5.6f, 1.5f, 25.5f), new Vector3(2.6f, 3f, 0.14f), "maroon", null, true); k.Box(new Vector3(5.6f, 3.05f, 25.5f), new Vector3(2.8f, 0.12f, 0.12f), "gold"); k.Hide(5.6f, 26.2f, 2.4f, 1.1f, false);
        foreach (Vector3 l in new[] { new Vector3(0f, 3.8f, 22.4f), new Vector3(-4.6f, 3.6f, 21f), new Vector3(4.4f, 3.6f, 20.6f) }) k.Lamp(l.x, l.y, l.z, 7f, 7f, gold, false);

        // Staff only
        k.Put("water_cooler", 10.7f, 14f, -90f); k.Put("cork_board", 10.84f, 15.8f, -90f, 2.2f, false, 0.7f); k.Put("crate", 8.7f, 19.4f, 5f); k.Put("crate", 8.7f, 20.3f, 20f); k.Put("crate", 8.7f, 19.8f, 12f, 0.8f); k.Put("bin", 10.6f, 20.8f); k.Put("trolley", 8.6f, 25.6f, 0f); k.Put("poster_wanted", 8.14f, 18.4f, 90f, -0.4f, false, 0.9f);
        k.Lamp(9.5f, 4.6f, 13f, 5f, 8f, cold, true, 90f); k.Lamp(9.5f, 4.6f, 22.8f, 5f, 8f, cold, true, 90f);
        k.Rack(16.4f, 25.2f, 0f, I("Can"), I("Popcorn"), I("Teddy")); k.Fort(16.6f, 22f, 180f); k.Put("moving_boxes", 12.2f, 26f, 180f); k.Put("moving_boxes", 12.6f, 21f, 20f); k.Put("pallet_boxes", 19.2f, 26.2f, 80f); k.Put("giant_donut", 13.2f, 25.2f, 160f, 0f, true, 0.4f); k.Put("barrel_blue", 19.4f, 20.8f);
        k.Lamp(15.5f, 4.6f, 23.5f, 8f, 10f, cold);

        // Cafe and terrace
        k.Counter(13.4f, 13.4f, 90f, 4.8f, 0.9f, 1.05f, "maroon", "cream", false, I("Donuts"), I("Pie"), I("Cheese")); k.Put("fridge_soda", 11.7f, 13.6f, 90f); k.Put("jukebox", 23.4f, 10.9f, -90f);
        k.Put("booth", 13.8f, 18.5f, 0f); k.Put("booth", 16.2f, 18.5f, 0f); k.Put("booth", 18.6f, 18.5f, 0f); k.Put("coffee_table", 20.8f, 12.6f, 90f); k.Put("chair_red", 20.8f, 13.8f, 180f); k.Put("chair_red", 20.8f, 11.4f, 0f); k.Put("coffee_table", 21.4f, 17.6f, 0f); k.Put("chair", 22.6f, 17.6f, -90f); k.Put("chair", 20.2f, 17.6f, 90f);
        k.Put("board_cup", 14f, 19.86f, 180f, 3.2f, false, 0.7f); k.Put("board_cone", 18f, 19.86f, 180f, 3.2f, false, 0.7f); k.Put("plant", 23.2f, 19.1f);
        k.Lamp(15f, 4.2f, 14.6f, 8f, 10f, warm, false); k.Lamp(20.6f, 4.2f, 15f, 8f, 10f, warm, false);
        k.Tiles(24.2f, 10.6f, 32f, 19.8f, 1.3f, "tan", "cream", 0.03f);
        k.Put("picnic", 28f, 12.8f, 15f); k.Put("beach_umbrella", 28f, 12.8f, 0f, 0f, false); k.Put("picnic", 28.8f, 17.6f, -10f); k.Put("umbrella_teal", 28.8f, 17.6f, 0f, 0f, false); k.Put("bin", 25f, 19.2f); k.Put("topiary", 25f, 11.2f);

        k.Camera(-7.6f, 3.9f, 26.6f, 135f); k.Camera(7.6f, 3.9f, 17.4f, -45f); k.Camera(-19.6f, 3.9f, 22.6f, 135f); k.Camera(0f, 4.6f, 13.7f, 180f); k.Camera(21.6f, 3.9f, 9.6f, 225f);

        // Garden: a fountain, clipped trees and two masterpieces on plinths
        k.Path("tan", 4f, new Vector2(0f, -31f), new Vector2(0f, -15f)); k.Disc(0f, -22f, 5.4f, 5.4f, "tan", 0.022f, 0.02f); k.Put("fountain", 0f, -22f);
        k.Path("tan", 2.4f, new Vector2(-5f, -22f), new Vector2(-21f, -20f), new Vector2(-29.5f, -10f), new Vector2(-30f, 12f), new Vector2(-24f, 28f)); k.Path("tan", 2.4f, new Vector2(5f, -22f), new Vector2(21f, -19f), new Vector2(29f, -8f), new Vector2(30f, 10f)); k.Path("tan", 2f, new Vector2(-22.7f, -2.4f), new Vector2(-22.7f, -8f), new Vector2(-28.6f, -11f));
        k.Box(new Vector3(-13.5f, 0.3f, -17f), new Vector3(2.6f, 0.6f, 2.6f), "cream", null, true); k.Put("burger", -13.5f, -17f, 20f, 0.6f, true, 10f); k.Box(new Vector3(14f, 0.3f, -16.6f), new Vector3(1.6f, 0.6f, 1.6f), "cream", null, true); k.Put("icecream", 14f, -16.6f, 0f, 0.6f, true, 9f);
        foreach (float x in new[] { -3.2f, 3.2f }) { k.Put("topiary", x, -17.2f); k.Put("topiary", x, -28.4f); }
        k.Put("bench", -5.9f, -24.8f, 70f); k.Put("bench", 5.9f, -24.8f, -70f); k.Put("bench", -28f, -2f, 90f); k.Put("bench", 27.6f, 2f, -90f); k.Put("lamp_floor", 9.2f, -12f); k.Put("bicycle", 11.4f, -11.2f, 85f); k.Put("bin", 10f, -11f);
        k.Fence(-35f, -29f, -4f, -29f, "hedge", 2.7f); k.Fence(4f, -29f, 35f, -29f, "hedge", 2.7f); k.Fence(-34f, 36f, 34f, 36f);
        k.Bush(-9.4f, -18.4f, 80f); k.Bush(9.6f, -25f, 100f); k.Bush(26.6f, -22f, 40f); k.Bush(-20f, -13f, 30f); k.Bush(20.6f, -12f, 150f); k.Bush(-29f, -17f, 60f); k.Bush(-28f, 5f, 90f); k.Bush(-22.4f, 15f, 90f); k.Bush(-17f, 25.6f, 0f); k.Bush(26f, -3f, 90f); k.Bush(26.4f, 7.4f, 20f); k.Bush(-3f, 28.4f, 0f, 1f); k.Bush(29.6f, 23f, 90f);
        foreach (Vector3 t in new[] { new Vector3(-24f, -25f, 1.2f), new Vector3(-33f, -5f, 1.3f), new Vector3(-33.4f, 18f, 1.1f), new Vector3(24.6f, -24f, 1.2f), new Vector3(33f, -15f, 1f), new Vector3(33.4f, 5f, 1.3f), new Vector3(24f, -14f, 0.9f), new Vector3(-24.6f, 21f, 1.2f), new Vector3(-13.8f, -25.4f, 0.9f), new Vector3(14f, -25.4f, 1f) }) k.Tree("tree", t.x, t.y, t.z);

        // Behind the museum
        k.Put("dumpster", 21.4f, 26f, 90f); k.Put("crate", 21f, 21.2f, 12f); k.Put("crate", 21.1f, 22.1f, 30f); k.Put("van", 25f, 23.6f, 180f); k.Put("tyres", 27.4f, 28f); k.Put("barrel_red", 12.6f, 27.8f); k.Put("barrel_blue", 13.4f, 28f); k.Put("streetlamp", 7f, 28.8f, 0f); k.Put("car_teal", 24f, 33f, 90f); k.Put("kitty_ginger", 14.4f, 28.4f, 200f, 0f, false);
        k.Put("car_navy", -17f, -32.4f, 90f); k.Put("car_taxi", 15f, -32.4f, 90f); k.Put("streetlamp", -24f, -30.2f, 180f); k.Put("streetlamp", 24f, -30.2f, 180f);
        k.Forest(38, 0f, 4f, 46f, 44f, -118f, 118f, "tree", "pine", "tree");
        k.Tower(-44f, -52f, 16f, 12f, 17f, "tan", "red_dark", false); k.Tower(-24f, -54f, 14f, 12f, 11f, "cream", "teal", false); k.Tower(-4f, -53f, 17f, 12f, 14f, "wall", "charcoal", false); k.Tower(18f, -54f, 13f, 12f, 20f, "maroon", "charcoal", false); k.Tower(39f, -52f, 18f, 12f, 12f, "cream", "red_dark", false);
        k.Wild(131, 55, -35f, -28f, 35f, 28f, "flowers", "flowers", "grass_tall"); k.Wild(132, 25, -60f, 38f, 60f, 60f, "grass_tall", "bush");
        k.Lawn(-52f, -46f, 52f, 54f, 0.18f); k.Sky(new Rect(-40f, -36f, 80f, 78f), false, false, Weather.EKind.Sunny, Weather.EKind.Cloudy, Weather.EKind.Breezy, Weather.EKind.Rain, Weather.EKind.Snow);
        Getaway car = k.Vehicle("car_cream", 15f, 31.6f, -90f, new Vector3(0f, 2.5f, -5f), "Drive off", "Your driver waits in the cream car behind the museum.");
        End(k, "Museum", car, k.Point("Checkout", 14.2f, -5.6f, 90f), k.Point("Exit", 2.4f, -29.4f, 0f), bag, k.Area(0f, 1.4f, 10f, 5f), k.Area(0f, 11.2f, 6f, 4.6f), k.Area(-16.4f, 1.2f, 15f, 2.4f), k.Area(-15f, 8.6f, 9f, 3f), k.Area(-10.6f, 16f, 3.4f, 8f), k.Area(-15f, 13.6f, 7f, 3f), k.Area(15f, 4f, 13f, 11f), k.Area(0f, 20.5f, 14f, 6f), k.Area(17.5f, 15f, 12f, 9f), k.Area(0f, -6f, 15f, 7f), k.Area(13f, -6f, 9f, 7f));
    }
}
