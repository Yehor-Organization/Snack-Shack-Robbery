using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- Crumb Manor, a garden party at golden hour
    public static void Mansion()
    {
        PlaceKit k = Begin("Mansion", 3f, -31.4f, 0f);
        Sky("Mansion", 15f, 42f, C(1f, 0.72f, 0.42f), 1.35f, C(0.50f, 0.50f, 0.62f), C(0.60f, 0.48f, 0.40f), C(0.34f, 0.30f, 0.24f), C(0.18f, 0.34f, 0.62f), C(0.76f, 0.62f, 0.60f), 0f, C(1f, 0.76f, 0.50f), 45f, 155f);
        k.Ground(-120f, -120f, 120f, 120f, "grass");
        k.Bounds(-36f, -33f, 36f, 38f);
        k.Road(-120f, 120f, -37f, 7f);
        Hills(k, "grass", 116f);
        Color warm = C(1f, 0.82f, 0.56f), candle = C(1f, 0.72f, 0.42f);

        // The manor: ballroom in the middle, library left, kitchen right, a long gallery behind them and two rooms at the back
        const float h = 5.2f;
        k.Wall(-10f, 8f, 8f, 8f, h, "cream", "wall", true, PlaceKit.Window(0.7f, 3.2f, 0.12f, 3.2f), PlaceKit.Door(3.6f, 5.2f, 3.2f), PlaceKit.Window(5.5f, 7.4f, 0.12f, 3.2f), PlaceKit.Door(7.8f, 10.2f, 3.3f), PlaceKit.Window(10.6f, 12.5f, 0.12f, 3.2f), PlaceKit.Door(12.8f, 14.4f, 3.2f), PlaceKit.Window(14.8f, 17.3f, 0.12f, 3.2f));
        k.Wall(8f, 8f, 8f, 10f, h, "cream", "wall", true);
        k.Wall(8f, 10f, 20f, 10f, h, "cream", "white", false, PlaceKit.Window(1.4f, 4.2f, 1.2f, 3f), PlaceKit.Window(6f, 8.8f, 1.2f, 3f));
        k.Wall(20f, 10f, 20f, 20f, h, "cream", "white", false, PlaceKit.Door(4f, 5.6f, 2.5f), PlaceKit.Window(6.8f, 8.8f, 1.2f, 3f));
        k.Wall(20f, 20f, 14f, 20f, h, "cream", "white", false);
        k.Wall(14f, 20f, 14f, 24f, h, "cream", "maroon", false, PlaceKit.Door(1.1f, 2.9f, 2.6f));
        k.Wall(14f, 24f, 6f, 24f, h, "cream", "maroon", false, PlaceKit.Window(0.8f, 3.2f, 1.2f, 3.4f), PlaceKit.Window(4.8f, 7.2f, 1.2f, 3.4f));
        k.Wall(6f, 24f, 6f, 32f, h, "cream", "teal", false, PlaceKit.Window(2.2f, 5.6f, 0.9f, 3.2f));
        k.Wall(6f, 32f, -20f, 32f, h, "cream", "teal", false, PlaceKit.Window(2f, 5f, 0.9f, 3.2f), PlaceKit.Door(7f, 8.8f, 2.8f), PlaceKit.Window(10.2f, 13f, 0.9f, 3.2f), PlaceKit.Window(18.6f, 22.2f, 1.6f, 3.4f));
        k.Wall(-20f, 32f, -20f, 24f, h, "cream", "navy", false, PlaceKit.Window(2.4f, 5.4f, 0.9f, 3.2f));
        k.Wall(-20f, 24f, -22f, 24f, h, "cream", "maroon", false);
        k.Wall(-22f, 24f, -22f, 20f, h, "cream", "maroon", false, PlaceKit.Door(1.1f, 2.9f, 2.6f));
        k.Wall(-22f, 20f, -22f, 10f, h, "cream", "olive", false, PlaceKit.Window(1.5f, 3.9f, 2.5f, 4f), PlaceKit.Window(5f, 7.4f, 2.5f, 4f));
        k.Wall(-22f, 10f, -10f, 10f, h, "cream", "olive", false, PlaceKit.Door(2.6f, 4.4f, 2.8f), PlaceKit.Window(6.4f, 10.4f, 1f, 3.4f));
        k.Wall(-10f, 10f, -10f, 8f, h, "cream", "wall", true);
        // Inside
        k.Wall(-10f, 20f, -10f, 10f, h, "olive", "wall", true, PlaceKit.Door(4f, 6f, 3f)); k.Wall(8f, 10f, 8f, 20f, h, "white", "wall", true, PlaceKit.Door(3f, 4.6f));
        k.Wall(-22f, 20f, -10f, 20f, h, "olive", "maroon", false, PlaceKit.Door(5f, 6.6f)); k.Wall(-10f, 20f, 8f, 20f, h, "wall", "maroon", false, PlaceKit.Door(4f, 5.8f, 3f), PlaceKit.Door(12.4f, 14.2f, 3f)); k.Wall(8f, 20f, 14f, 20f, h, "white", "maroon", false, PlaceKit.Door(2.4f, 4f));
        k.Wall(6f, 24f, -8f, 24f, h, "teal", "maroon", false, PlaceKit.Door(3.4f, 5f), PlaceKit.Door(10.4f, 12f)); k.Wall(-8f, 24f, -20f, 24f, h, "navy", "maroon", false, PlaceKit.Door(3.4f, 5f)); k.Wall(-8f, 32f, -8f, 24f, h, "navy", "teal", false, PlaceKit.Door(1.9f, 3.5f));

        k.Tiles(-9.9f, 8.1f, 7.9f, 19.9f, 1.2f, "wood", "straw"); k.Tiles(-21.9f, 10.1f, -10f, 19.9f, 0.8f, "wood_dark", "wood"); k.Tiles(8f, 10.1f, 19.9f, 19.9f, 1f, "white", "tile_b");
        k.Slab(-10f, 8f, 8f, 20f, 4.85f, 0.12f, "wall"); k.Slab(-22f, 10f, -10f, 20f, 4.85f, 0.12f, "cream"); k.Slab(8f, 10f, 20f, 20f, 4.85f, 0.12f, "white");
        k.Gable(-10f, 8f, 8f, 20f, 5.3f, 4.4f, "red_dark", "cream"); k.Gable(-22f, 10f, -10f, 20f, 5.3f, 3f, "red_dark", "cream"); k.Gable(8f, 10f, 20f, 20f, 5.3f, 3f, "red_dark", "cream");
        k.Room(-22f, 20f, 14f, 24f, 4.6f, 1f, "wood", "wood_dark", "cream", "charcoal"); k.Room(-8f, 24f, 6f, 32f, 4.6f, 1f, "tan", "wood", "cream", "charcoal"); k.Room(-20f, 24f, -8f, 32f, 4.6f, 1f, "wood", "tan", "cream", "charcoal");
        k.Box(new Vector3(-1f, 7.2f, 7.84f), new Vector3(2f, 2f, 0.1f), "white", Quaternion.Euler(0f, 0f, 45f)); k.Box(new Vector3(-1f, 7.2f, 7.80f), new Vector3(1.6f, 1.6f, 0.1f), "mustard", Quaternion.Euler(0f, 0f, 45f));
        foreach (float x in new[] { -16.5f, 13.2f }) { k.Box(new Vector3(x, 8.4f, 17f), new Vector3(1.1f, 4f, 1.1f), "maroon"); k.Box(new Vector3(x, 10.5f, 17f), new Vector3(1.4f, 0.25f, 1.4f), "charcoal"); }
        foreach (float x in new[] { -22.4f, 20.4f }) Turret(x, 9.6f);
        void Turret(float x, float z)
        {
            const int n = 12;
            Vector3 P(int i, float r, float y) => new Vector3(x + Mathf.Sin(i * 2f * Mathf.PI / n) * r, y, z + Mathf.Cos(i * 2f * Mathf.PI / n) * r);
            for (int i = 0; i < n; i++)
            {
                k.Face("cream", P(i + 1, 1.6f, 0f), P(i + 1, 1.6f, 7.4f), P(i, 1.6f, 7.4f), P(i, 1.6f, 0f)); k.Face("teal", P(i + 1, 1.62f, 5.2f), P(i + 1, 1.62f, 5.5f), P(i, 1.62f, 5.5f), P(i, 1.62f, 5.2f));
                k.Face("charcoal", P(i, 2f, 7.4f), P(i, 1.5f, 7.4f), P(i + 1, 1.5f, 7.4f), P(i + 1, 2f, 7.4f)); k.Face(i % 2 == 0 ? "red_dark" : "maroon", P(i + 1, 2f, 7.4f), new Vector3(x, 11.4f, z), P(i, 2f, 7.4f));
            }
            foreach (float a in new[] { 135f, 225f }) k.Box(new Vector3(x, 6.4f, z) + Quaternion.Euler(0f, a, 0f) * Vector3.forward * 1.56f, new Vector3(0.6f, 1.1f, 0.1f), "mustard", Quaternion.Euler(0f, a, 0f));
            k.Box(new Vector3(x, 11.8f, z), new Vector3(0.07f, 1.2f, 0.07f), "gold"); k.Box(new Vector3(x + 0.35f, 12.1f, z), new Vector3(0.7f, 0.4f, 0.04f), "teal");
            foreach (float a in new[] { 0f, 45f }) k.Collider(new Vector3(x, 3.7f, z), new Vector3(2.7f, 7.4f, 2.7f), Quaternion.Euler(0f, a, 0f));
        }

        // Terrace under a balcony on columns
        k.Tiles(-12f, 2.6f, 10f, 7.9f, 1.1f, "cream", "tan", 0.03f);
        foreach (float x in new[] { -8f, -4.2f, 2.2f, 6f }) k.Put("column", x, 4.6f);
        k.Slab(-8.8f, 3.9f, 6.8f, 7.9f, 3.7f, 0.4f, "cream"); k.Box(new Vector3(-1f, 4.95f, 4.05f), new Vector3(15.6f, 0.12f, 0.24f), "white");
        for (int i = 0; i < 21; i++) k.Box(new Vector3(-8.6f + i * 0.76f, 4.5f, 4.05f), new Vector3(0.14f, 0.8f, 0.14f), "white");
        foreach (float x in new[] { -8.3f, 6.3f }) { k.Box(new Vector3(x, 0.4f, 2.6f), new Vector3(7.4f, 0.8f, 0.4f), "cream", null, true); k.Box(new Vector3(x, 0.84f, 2.6f), new Vector3(7.6f, 0.1f, 0.55f), "white"); }
        k.Put("sofa", -10.6f, 5.4f, 100f); k.Put("coffee_table", -9f, 6.3f, 100f); k.Put("lounger", 8.6f, 5.6f, 160f); k.Put("topiary", -3.4f, 3.2f); k.Put("topiary", 1.4f, 3.2f); k.Put("plant", 7f, 7.3f);

        void Chandelier(float x, float y, float z, float power)
        {
            k.Box(new Vector3(x, (y + 4.7f) / 2f, z), new Vector3(0.05f, 4.7f - y, 0.05f), "gold");
            for (int i = 0; i < 8; i++)
            {
                Quaternion q = Quaternion.Euler(0f, i * 45f, 0f); Vector3 p = new Vector3(x, y, z) + q * Vector3.forward * 0.75f;
                k.Box(p, new Vector3(0.64f, 0.09f, 0.08f), "gold", q); k.Box(p + Vector3.up * 0.18f, new Vector3(0.06f, 0.26f, 0.06f), "white");
                if (i < 4) k.Box(new Vector3(x, y, z), new Vector3(0.04f, 0.04f, 1.5f), "brass", q);
            }
            k.Lamp(x, y + 0.5f, z, power, 13f, warm, false);
        }

        // Ballroom
        k.Disc(-1f, 14f, 4.6f, 4.6f, "maroon", 0.03f, 0f); k.Disc(-1f, 14f, 4.3f, 4.3f, "cream", 0.035f, 0f); k.Disc(-1f, 14f, 1.6f, 1.6f, "gold", 0.04f, 0f);
        foreach (float x in new[] { -6.6f, 4.6f }) foreach (float z in new[] { 11.2f, 16.8f }) k.Put("column", x, z, 0f, 0f, true, 1.31f);
        k.Stand("banquet", -0.9f, 18.8f, 180f, 0.79f, 3.2f, 0.36f, false, 1f, I("Cake"), I("Cheese")); k.Stand("banquet", 7f, 10.7f, -90f, 0.79f, 3.2f, 0.36f, false, 1f, I("IceCream"), I("Cake")); k.Stand("banquet", -9f, 11.4f, 90f, 0.79f, 3.2f, 0.36f, false, 1f, I("Cheese"), I("Pie"));
        k.Coats(6.3f, 18.4f, 0f); k.Box(new Vector3(-8.9f, 1.7f, 17.4f), new Vector3(1.9f, 3.4f, 0.14f), "maroon", null, true); k.Box(new Vector3(-8.9f, 3.45f, 17.4f), new Vector3(2f, 0.12f, 0.12f), "gold"); k.Hide(-8.7f, 18.5f, 2f, 1.6f, false);
        k.Put("board_cup", -3f, 19.86f, 180f, 3f, false, 0.7f); k.Put("board_donut", 0.9f, 19.86f, 180f, 3f, false, 0.7f); k.Put("chair_red", -3.6f, 8.8f, 0f); k.Put("chair_red", 1.6f, 8.8f, 0f); k.Put("balloons", 7.2f, 15.8f, 0f, 0f, false); k.Put("bunting", -1f, 11.2f, 0f, 1f, false); k.Put("bunting", -1f, 16.8f, 0f, 1f, false);
        Chandelier(-4f, 3.6f, 14f, 13f); Chandelier(2f, 3.6f, 14f, 13f);

        // Library. The bag is on the desk, under a very serious collection
        for (int i = 0; i < 4; i++) k.Put("bookshelf", -21.68f, 13f + i * 1.66f, 90f);
        k.Put("bookshelf", -20.8f, 19.7f, 180f); k.Put("bookshelf", -18.4f, 19.7f, 180f); k.Put("bookshelf", -14.2f, 19.7f, 180f); k.Put("bookshelf", -12.5f, 19.7f, 180f); k.Put("bookshelf", -10.3f, 17.4f, -90f); k.Put("bookshelf", -10.32f, 11.4f, -90f);
        for (int i = 0; i < 2; i++) { k.Put("bookshelf", -14.6f, 16.2f + i * 1.64f, 90f); k.Put("bookshelf", -14.96f, 16.2f + i * 1.64f, -90f); k.Put("bookshelf", -18.4f, 13.7f + i * 1.64f, 90f); k.Put("bookshelf", -18.76f, 13.7f + i * 1.64f, -90f); }
        k.Counter(-13.4f, 12.6f, 0f, 2.2f, 1f, 0.8f, "wood_dark", "wood", false); BagPickup bag = k.Bag(-13f, 0.8f, 12.6f); k.Put("laptop", -13.9f, 12.6f, 180f, 0.8f, false); k.Hide(-13.4f, 11.3f, 2f, 1.3f, false);
        k.Put("office_chair", -11.7f, 12.9f, -120f); k.Put("rug", -16.6f, 12.6f, 0f, 0.03f, false); k.Put("lamp_floor", -15.4f, 11f); k.Put("sofa", -12.2f, 15.2f, 180f); k.Put("kitty_black", -16.4f, 12.8f, 200f, 0.05f, false);
        k.Lamp(-13f, 4f, 13.6f, 8f, 10f, candle, false); k.Lamp(-19.6f, 4f, 16.4f, 8f, 10f, candle, false);

        // Kitchen
        k.Put("kitchen", 14f, 19.58f, 180f); k.Put("kitchen", 17.05f, 19.58f, 180f); k.Put("fridge_home", 19.3f, 19.5f, 180f); k.Put("fridge", 8.62f, 17.4f, 90f);
        k.Counter(13.8f, 15.8f, 0f, 3.6f, 1.1f, 0.95f, "teal", "cream", true, I("Cake"), I("Pie"), I("Cheese")); k.Counter(11.4f, 10.7f, 0f, 3f, 0.8f, 0.95f, "teal", "cream", false, I("Donuts"), I("Pie"), I("Eggs"));
        k.Put("mixer", 15f, 11f, 0f); k.Put("barrel_red", 17f, 10.7f); k.Put("crate", 19.3f, 12.1f, 4f); k.Put("crate", 19.3f, 13.05f, -5f); k.Put("moving_boxes", 18.4f, 17.6f, -90f); k.Coats(16.9f, 13f, 0f); k.Put("stool", 12.6f, 13.9f); k.Put("bin", 9f, 15.2f);
        k.Lamp(14f, 4.8f, 15.4f, 12f, 12f, C(1f, 0.94f, 0.82f));

        // The long gallery: portraits of famous snacks
        k.Ground(-21.6f, 21.1f, 13.6f, 22.9f, "red_dark", 0.03f); k.Ground(-21.6f, 21.3f, 13.6f, 22.7f, "maroon", 0.034f);
        k.Stand("pedestal", -18.6f, 23.3f, 180f, 0.96f, 0.62f, 0f, false, 1f, I("Cheese")); k.Stand("pedestal", -9.4f, 23.3f, 180f, 0.96f, 0.62f, 0f, false, 1f, I("Honey")); k.Stand("pedestal", 8.9f, 23.3f, 180f, 0.96f, 0.62f, 0f, false, 1f, I("Cheese")); k.Stand("pedestal", 0f, 20.7f, 0f, 0.96f, 0.62f, 0f, false, 1f, I("Candy"));
        string[] portraits = { "donut", "cone", "pizza", "popcorn", "cup" };
        for (int i = 0; i < 5; i++) k.Put("board_" + portraits[i], new[] { -20f, -12.6f, -8f, 0f, 7f }[i], 20.14f, 0f, 2.7f, false, 0.7f);
        k.Put("board_wanted", -17f, 23.86f, 180f, 2.7f, false, 0.7f); k.Put("board_camera", -2f, 23.86f, 180f, 2.7f, false, 0.7f); k.Put("board_pizza", -9.4f, 23.86f, 180f, 2.7f, false, 0.6f);
        k.Coats(6.8f, 21.2f, 90f); k.Coats(-13.2f, 21.2f, 90f); k.Put("bench", -2f, 23.4f, 180f); k.Put("topiary", -20.9f, 23.3f); k.Put("topiary", 13.2f, 23.4f); k.Put("topiary", 13.2f, 20.7f); k.Put("plant", 4.6f, 23.3f); k.Put("lamp_floor", -10.4f, 20.6f);
        foreach (float x in new[] { -16f, -4f, 9f }) k.Lamp(x, 4.1f, 22f, 7f, 10f, candle, false);

        // Dining room and the master bedroom
        k.Stand("banquet", -0.4f, 27.6f, 0f, 0.79f, 3.2f, 0.36f, true, 1f, I("Cheese"), I("Cake"), I("Pie")); k.Put("chair", -2.7f, 27.6f, 90f); k.Put("chair", 1.9f, 27.6f, -90f); k.Put("rug", -0.4f, 27.6f, 0f, 0.03f, false, 1.5f);
        k.Coats(4.7f, 30.6f, 0f); k.Put("bookshelf", 5.7f, 25f, -90f); k.Put("plant", -7.2f, 31.2f); k.Put("wardrobe", -7.5f, 26.2f, 90f); k.Put("jukebox", 5.4f, 28.6f, -90f); k.Put("board_popcorn", 4.6f, 24.14f, 0f, 2.8f, false, 0.6f);
        Chandelier(-0.4f, 3.5f, 27.6f, 11f);
        k.Put("bed", -15.4f, 30.7f, 180f); k.Put("teddy", -15.4f, 31.2f, 180f, 0.62f, false, 1.2f); k.Put("rug", -14.6f, 27.4f, 0f, 0.03f, false); k.Put("wardrobe", -8.5f, 26.4f, -90f); k.Put("sofa", -17f, 24.9f, 0f); k.Put("tv", -18.9f, 28f, 90f); k.Put("lamp_floor", -13.9f, 31.4f); k.Coats(-18.7f, 30.7f, 0f); k.Put("sneakers", -13.8f, 29.6f, 40f, 0.02f, false);
        k.Counter(-10.6f, 31.4f, 180f, 2.2f, 0.8f, 0.9f, "wood_dark", "wood", false, I("Cheese"), I("Candy")); k.Lamp(-14f, 4f, 28f, 9f, 11f, candle, false);

        k.Camera(-9.6f, 3.9f, 19.6f, 135f); k.Camera(13.6f, 3.9f, 20.5f, -82f); k.Camera(-10.4f, 3.9f, 10.5f, -45f); k.Camera(8.4f, 3.9f, 10.5f, 40f); k.Camera(14.4f, 3.6f, 23.6f, 80f);

        // Hedge maze: a ring in a ring in a ring, with cake in the middle
        k.Ground(-34.6f, -19.6f, -12.4f, 5.6f, "tan", 0.013f);
        void Hedge(float x, float z, float turn) { Transform t = k.Put("hedge", x, z, turn).transform; t.localScale = Vector3.Scale(t.localScale, new Vector3(1.12f, 1.36f, 0.72f)); }
        void Ring(int c0, int r0, int c1, int r1, params int[] gaps)        // north, east, south, west: the cell left open, or -1
        {
            for (int c = c0; c < c1; c++) { if (c != gaps[0]) Hedge(-32.5f + c * 3f, 5f - r0 * 3f, 0f); if (c != gaps[2]) Hedge(-32.5f + c * 3f, 5f - r1 * 3f, 0f); }
            for (int r = r0; r < r1; r++) { if (r != gaps[1]) Hedge(-34f + c1 * 3f, 3.5f - r * 3f, 90f); if (r != gaps[3]) Hedge(-34f + c0 * 3f, 3.5f - r * 3f, 90f); }
        }
        Ring(0, 0, 7, 8, 3, 5, 1, -1); Ring(1, 1, 6, 7, -1, 1, 2, 2); Ring(2, 2, 5, 6, -1, 3, 4, 4);
        Hedge(-19f, 3.5f, 90f); Hedge(-32.5f, -10f, 0f); Hedge(-22f, -17.5f, 90f); Hedge(-17.5f, -7f, 0f); Hedge(-25f, 0.5f, 90f);
        k.Stand("banquet", -23.5f, -7f, 90f, 0.79f, 3.2f, 0.36f, true, 1f, I("Cake"), I("IceCream"), I("Donuts"));
        foreach (Vector2 p in new[] { new Vector2(-27f, -2f), new Vector2(-20f, -2f), new Vector2(-27f, -12f), new Vector2(-20f, -10f) }) k.Put("topiary", p.x, p.y);
        k.Put("bench", -23.5f, -2.2f, 180f); k.Bush(-20.6f, 3.5f, 0f, 0.8f); k.Bush(-32.5f, -8.4f, 0f, 0.8f); k.Bush(-23.7f, -17.5f, 0f, 0.8f); k.Bush(-17.5f, -5.4f, 0f, 0.8f); k.Put("balloons", -26f, -7f, 0f, 0f, false); k.Put("teddy", -14.5f, 3.6f, 220f, 0f, false);

        // Garden wall with a gate, a side gate by the maze, and the drive
        k.Wall(-36f, -27.5f, -0.6f, -27.5f, 1.8f, "tan", "tan", false, PlaceKit.Door(5.6f, 7.4f, 1.8f)); k.Wall(6.6f, -27.5f, 36f, -27.5f, 1.8f, "tan", "tan", false);
        foreach (float x in new[] { -0.7f, 6.7f }) { k.Box(new Vector3(x, 1.5f, -27.5f), new Vector3(1f, 3f, 1f), "cream", null, true); k.Box(new Vector3(x, 3.1f, -27.5f), new Vector3(1.3f, 0.2f, 1.3f), "charcoal"); k.Box(new Vector3(x, 3.5f, -27.5f), new Vector3(0.5f, 0.6f, 0.5f), "gold", Quaternion.Euler(0f, 45f, 0f)); }
        k.Put("sign_mansion", 8.6f, -28.8f, 190f); k.Put("rope_post", 1f, -26.4f, 90f); k.Put("rope_post", 5f, -26.4f, 90f);
        k.Path("tan", 4f, new Vector2(3f, -34f), new Vector2(3f, -14f)); k.Disc(3f, -10f, 5.6f, 5.6f, "tan", 0.022f, 0.02f); k.Path("tan", 3f, new Vector2(3f, -6f), new Vector2(-1f, 2.8f)); k.Path("tan", 2f, new Vector2(-29.6f, -28.4f), new Vector2(-29.6f, -19.4f)); k.Path("tan", 2f, new Vector2(-23.4f, 5.4f), new Vector2(-24.6f, 9f), new Vector2(-24.6f, 22f), new Vector2(-22.2f, 22f));
        k.Path("tan", 2.4f, new Vector2(8f, -9f), new Vector2(18f, -5.6f), new Vector2(23.4f, 1f), new Vector2(23.4f, 21f)); k.Path("tan", 2f, new Vector2(-2f, -10f), new Vector2(-13f, -11.4f));
        k.Put("fountain", 3f, -10f);

        // The party
        k.Stand("banquet", -6.6f, -3.6f, 14f, 0.79f, 3.2f, 0.36f, true, 1f, I("Cake"), I("Cheese")); k.Stand("banquet", 11.4f, -2.6f, -14f, 0.79f, 3.2f, 0.36f, true, 1f, I("Cheese"), I("IceCream")); k.Stand("banquet", -6f, -19f, -24f, 0.79f, 3.2f, 0.36f, true, 1f, I("Pie"), I("Cake")); k.Stand("banquet", 19f, -18f, 70f, 0.79f, 3.2f, 0.36f, true, 1f, I("IceCream"), I("Donuts"));
        foreach (Vector3 t in new[] { new Vector3(16.6f, -10.4f, -90f), new Vector3(-9f, -10.6f, 78f) })
        {
            Quaternion q = Quaternion.Euler(0f, t.z, 0f); Vector3 c = new Vector3(t.x, 0f, t.y), f = c + q * Vector3.forward * 1.1f;
            k.Put(t.x > 0f ? "tent_teal" : "tent_mustard", t.x, t.y, t.z, 0f, false); k.Table("stall_counter", f.x, f.z, t.z, false, t.x > 0f ? I("IceCream") : I("Cake"), t.x > 0f ? I("Soda") : I("Donuts"));
            foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) { Vector3 p = c + q * new Vector3(x * 1.45f, 1.2f, z * 1.45f); k.Collider(p, new Vector3(0.12f, 2.4f, 0.12f), q); }
            k.Lamp(c.x, 3f, c.z, 5f, 7f, warm, false); k.Hide(c.x, c.z, 1.8f, 1.5f, false, t.z);
        }
        k.Put("ice_chest", 18.7f, -9.6f, -90f);
        k.Tiles(8.6f, -25.4f, 15.8f, -19.4f, 1.2f, "white", "maroon", 0.03f); k.Put("jukebox", 12.2f, -26.4f, 0f); k.Put("lights_string", 12.2f, -19.2f, 0f, 0f, false); k.Put("lights_string", 12.2f, -25.8f, 0f, 0f, false); k.Put("radio", 9f, -26.2f, 20f, 0f, false);
        foreach (float z in new[] { -24.4f, -20.6f, -16.8f }) foreach (float x in new[] { 0.3f, 5.7f }) k.Put("topiary", x, z);
        k.Put("coffee_table", 14.6f, -14.4f, 20f); k.Put("chair_red", 14.2f, -15.6f, 10f); k.Put("chair_red", 15.4f, -13.4f, 200f); k.Put("coffee_table", -3f, -14.6f, -40f); k.Put("chair", -4.2f, -14f, 110f); k.Put("lounger", 29.6f, -3.6f, 120f); k.Put("beach_umbrella", 28.4f, -4.6f, 0f, 0f, false);
        k.Put("balloons", -1.6f, -25.8f, 0f, 0f, false); k.Put("balloons", 7.6f, -25.8f, 0f, 0f, false); k.Put("balloons", -9f, 1.4f, 0f, 0f, false); k.Put("bunting", -5.6f, -7.4f, 14f, 0f, false); k.Put("bunting", 11.4f, -6f, -14f, 0f, false);
        k.Streetlamp(-9.8f, -23f, 45f, candle, 10f); k.Streetlamp(20.6f, -6.8f, -120f, candle, 10f); k.Streetlamp(-11f, 0.6f, 120f, candle, 8f);

        // Pool behind the library
        k.NoGrass(-34.6f, 11.4f, -27.4f, 25.6f); k.Slab(-34.6f, 11.4f, -27.4f, 25.6f, 0f, 0.1f, "cream"); k.Water(-34f, 12f, -28f, 25f, 0.11f);
        k.Put("lounger", -26.4f, 13.6f, 100f); k.Put("umbrella_teal", -26.6f, 15f, 0f, 0f, false); k.Put("lounger", -26.4f, 16.6f, 80f); k.Put("surfboards", -30f, 27.2f, 180f); k.Put("cooler", -26.4f, 24.8f, 80f); k.Put("teddy", -31f, 18f, 30f, 0.12f, false, 1.6f);

        // Glasshouse, where the cook hides a cake from the guests
        const float g = 3.1f;
        k.Wall(25.6f, 0f, 34f, 0f, g, "white", "white", false, PlaceKit.Window(0.3f, 3.2f, 0.5f, 2.8f), PlaceKit.Door(3.4f, 5f, 2.5f), PlaceKit.Window(5.2f, 8.1f, 0.5f, 2.8f)); k.Wall(34f, 0f, 34f, 12f, g, "white", "white", false, PlaceKit.Window(0.3f, 5.8f, 0.5f, 2.8f), PlaceKit.Window(6.2f, 11.7f, 0.5f, 2.8f));
        k.Wall(34f, 12f, 25.6f, 12f, g, "white", "white", false, PlaceKit.Window(0.3f, 3.2f, 0.5f, 2.8f), PlaceKit.Door(3.4f, 5f, 2.5f), PlaceKit.Window(5.2f, 8.1f, 0.5f, 2.8f)); k.Wall(25.6f, 12f, 25.6f, 0f, g, "white", "white", false, PlaceKit.Window(0.3f, 5.8f, 0.5f, 2.8f), PlaceKit.Window(6.2f, 11.7f, 0.5f, 2.8f));
        k.Tiles(25.7f, 0.1f, 33.9f, 11.9f, 1.4f, "tan", "soil");
        foreach (int s in new[] { -1, 1 }) { Quaternion q = Quaternion.Euler(0f, 0f, -s * 22f); k.Box(new Vector3(29.8f + s * 2.15f, 4.05f, 6f), new Vector3(4.6f, 0.05f, 12.3f), null, q); for (int i = 0; i < 7; i++) k.Box(new Vector3(29.8f + s * 2.15f, 4.08f, i * 2f), new Vector3(4.6f, 0.09f, 0.09f), "white", q); }
        k.Box(new Vector3(29.8f, 4.92f, 6f), new Vector3(0.2f, 0.16f, 12.4f), "white");
        k.Table("table_farm", 27f, 6f, 90f, false, I("Pumpkin"), I("Honey")); k.Table("table_plain", 32.6f, 4f, -90f, false, I("Cake"), I("Honey")); k.Put("pumpkin", 32.6f, 7f, 0f, 0f, true, 2.2f);
        foreach (Vector2 p in new[] { new Vector2(32.4f, 9.6f), new Vector2(27.2f, 9.8f) }) { k.Put("grass_tall", p.x, p.y, 0f, 0f, false, 1.2f); k.Hide(p.x, p.y, 2f, 2.2f, false); }
        k.Put("plant", 26.4f, 1f); k.Put("flowers", 33f, 1.2f, 0f, 0f, false); k.Put("flowers", 26.6f, 3.2f, 80f, 0f, false); k.Put("topiary", 33.2f, 11.2f); k.Lamp(29.8f, 3.6f, 6f, 6f, 10f, warm, false);

        // Garages and yard
        k.Ground(14.4f, 20.4f, 35f, 27f, "grey", 0.012f);
        k.Wall(19f, 27f, 34.6f, 27f, 3.4f, "cream", "grey", false, PlaceKit.Door(0.9f, 4.7f, 2.7f), PlaceKit.Door(5.9f, 9.7f, 2.7f), PlaceKit.Door(10.9f, 14.7f, 2.7f)); k.Wall(34.6f, 27f, 34.6f, 35f, 3.4f, "cream", "grey", false); k.Wall(34.6f, 35f, 19f, 35f, 3.4f, "cream", "grey", false, PlaceKit.Window(2f, 5f, 1.6f, 2.7f)); k.Wall(19f, 35f, 19f, 27f, 3.4f, "cream", "grey", false, PlaceKit.Door(3f, 4.6f, 2.4f));
        k.Room(19f, 27f, 34.6f, 35f, 2.95f, 2f, "grey", "tile_b", "cream", "charcoal"); k.Gable(19f, 27f, 34.6f, 35f, 3.5f, 2.6f, "red_dark", "cream");
        k.Put("car_red", 26.8f, 31.6f, 180f); k.Put("car_navy", 31.8f, 31.6f, 180f); k.Fort(21f, 32.8f, 0f); k.Put("tyres", 24f, 34.2f); k.Put("tyres", 23.8f, 28.2f); k.Put("bicycle", 29.4f, 34f, 90f); k.Lamp(26.8f, 2.9f, 30f, 8f, 11f, warm);
        k.Put("dumpster", 16f, 21.4f, 0f); k.Put("crate", 17.8f, 21.2f, 12f); k.Put("crate", 18.7f, 21.3f, 0f); k.Put("crate", 18.2f, 21.2f, 6f, 0.8f); k.Put("hay", 33f, 21f, 80f); k.Put("barrel_blue", 34f, 22.4f); k.Put("car_taxi", 30f, 24f, 90f); k.Put("tractor", 16.4f, 32.4f, 200f);

        // Flowers, bushes and the woods around
        k.Bush(-16f, -23.6f, 0f); k.Bush(-11f, -15.4f, 90f); k.Bush(-10.6f, -6.6f, 90f); k.Bush(9f, -12.6f, 40f); k.Bush(23f, -13f, 90f); k.Bush(8f, 0.8f, 0f, 1f); k.Bush(20.6f, 4.6f, 90f); k.Bush(-24f, 27f, 90f); k.Bush(-13f, 34.4f, 0f); k.Bush(2.4f, 34.6f, 0f); k.Bush(10.8f, 27f, 30f); k.Bush(-26f, -29.6f, 0f); k.Bush(15f, -30f, 0f); k.Bush(-1.6f, -21.6f, 90f); k.Bush(28f, 14.8f, 0f); k.Bush(33.6f, -9f, 90f); k.Bush(-31f, 33.6f, 0f); k.Bush(-33f, 8.6f, 0f);
        foreach (Vector3 t in new[] { new Vector3(27f, -8f, 1.3f), new Vector3(31f, -20f, 1.2f), new Vector3(-15f, -30.6f, 1f), new Vector3(24f, -30.6f, 1.1f), new Vector3(-28f, 32f, 1.2f), new Vector3(12f, 32.6f, 1.2f), new Vector3(-33f, -23.6f, 1f), new Vector3(24.4f, -23.4f, 0.9f), new Vector3(9.4f, 29.8f, 0.9f) }) k.Tree("tree", t.x, t.y, t.z);
        k.Put("car_teal", 17f, -34.8f, 90f); k.Put("car_cream", 23f, -34.8f, 90f); k.Put("car_red", -20f, -34.8f, -90f); k.Put("bench", 11.6f, -30f, 180f); k.Put("bench", 6.8f, -16f, -60f);
        k.Forest(42, 0f, 2f, 45f, 45f, -122f, 122f, "tree", "pine", "tree", "tree"); k.Forest(12, 0f, 0f, 56f, 50f, 140f, 220f, "tree", "pine");
        k.Wild(141, 60, -35f, -27f, 35f, 36f, "flowers", "flowers", "grass_tall"); k.Wild(142, 25, -60f, -58f, 60f, -42f, "grass_tall", "bush");
        k.Lawn(-52f, -48f, 52f, 54f, 0.16f); k.Sky(new Rect(-40f, -38f, 80f, 80f), false, false, Weather.EKind.Sunny, Weather.EKind.Breezy, Weather.EKind.Cloudy, Weather.EKind.Rain, Weather.EKind.Fog);
        Getaway cart = k.Vehicle("golf_cart", 23.4f, 23.6f, 180f, new Vector3(0f, 1.5f, -0.3f), "Drive off", "Take the golf cart in the yard by the garages.", 0f, 0f, 0f, false, 9f);
        End(k, "Mansion", cart, k.Point("Checkout", 14f, -10.4f, 90f), k.Point("Exit", 3f, -30f, 0f), bag, k.Area(4f, -3.5f, 26f, 8f), k.Area(4f, -17.5f, 24f, 8f), k.Area(-1f, 14f, 16f, 10f), k.Area(-23.5f, -4.6f, 8f, 1.4f), k.Area(-16.6f, 14f, 9f, 7f), k.Area(12f, 13.4f, 7f, 5f), k.Area(-4f, 22.2f, 33f, 2.4f), k.Area(-1f, 25.8f, 12f, 2.6f), k.Area(-13f, 27.4f, 8f, 4f), k.Area(21f, 24.6f, 12f, 3f));
    }
}
