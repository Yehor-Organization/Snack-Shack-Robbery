using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- the candy factory, on a stormy night
    public static void Factory()
    {
        PlaceKit k = Begin("Factory", -31f, -24.6f, 42f);
        Sky("Factory", 34f, 150f, C(0.55f, 0.64f, 1f), 0.36f, C(0.17f, 0.20f, 0.33f), C(0.20f, 0.20f, 0.30f), C(0.13f, 0.12f, 0.16f), C(0.02f, 0.03f, 0.08f), C(0.07f, 0.08f, 0.18f), 0.2f, C(0.12f, 0.14f, 0.25f), 32f, 125f);
        k.Ground(-120f, -120f, 120f, 120f, "leaf_dark");
        k.Bounds(-36f, -32f, 38f, 42f);
        k.Road(-120f, 120f, -34.5f, 7f);
        k.Ground(-34f, -26.6f, 36f, 19f, "charcoal", 0.01f); k.Ground(-3f, -31f, 4f, -26.6f, "charcoal", 0.01f); k.Ground(-9f, 19f, 36f, 40f, "charcoal", 0.01f);
        Color warm = C(1f, 0.78f, 0.48f), cold = C(0.72f, 0.86f, 1f), sweet = C(1f, 0.62f, 0.66f);

        // Production hall, with the packing hall on its right, the warehouse and control room behind, lockers and sugar store on the left
        const float tall = 8f, h = 6.5f, low = 4.2f;
        k.Wall(-14f, -6f, 12f, -6f, tall, "maroon", "wall", true, PlaceKit.Window(1.6f, 8.6f, 4.4f, 6f), PlaceKit.Door(11f, 14.6f, 3.4f), PlaceKit.Window(17.2f, 24.2f, 4.4f, 6f));
        k.Wall(12f, -6f, 12f, 0f, tall, "maroon", "wall", true, PlaceKit.Window(1.4f, 4.6f, 4.4f, 6f));
        k.Wall(12f, 0f, 28f, 0f, h, "steel", "grey", false, PlaceKit.Door(5f, 9f, 3.6f), PlaceKit.Window(10.4f, 14.8f, 3.6f, 5f));
        k.Wall(28f, 0f, 28f, 18f, h, "steel", "grey", false, PlaceKit.Door(4f, 7.6f, 3.6f), PlaceKit.Window(10f, 16f, 3.6f, 5f));
        k.Wall(28f, 18f, 12f, 18f, h, "steel", "grey", false, PlaceKit.Window(2f, 12f, 3.6f, 5f));
        k.Wall(12f, 18f, 12f, 28f, h, "steel", "grey", false, PlaceKit.Door(4f, 5.6f, 2.4f));
        k.Wall(12f, 28f, -4f, 28f, h, "steel", "grey", false, PlaceKit.Door(6f, 9.6f, 3.4f), PlaceKit.Window(11f, 15f, 3.6f, 5f));
        k.Wall(-4f, 28f, -4f, 21f, h, "steel", "grey", false);
        k.Wall(-4f, 21f, -14f, 21f, low, "teal", "wall", true, PlaceKit.Window(2.4f, 5.4f, 1.3f, 2.6f));
        k.Wall(-14f, 21f, -14f, 14f, low, "teal", "wall", true, PlaceKit.Door(4.5f, 6.1f, 2.4f));
        k.Wall(-14f, 14f, -24f, 14f, low, "teal", "tile_a", false, PlaceKit.Window(1.4f, 4f, 2.6f, 3.5f), PlaceKit.Window(6f, 8.6f, 2.6f, 3.5f));
        k.Wall(-24f, 14f, -24f, 4f, low, "teal", "tile_a", false, PlaceKit.Door(4f, 5.6f, 2.4f));
        k.Wall(-24f, 4f, -22f, 4f, low, "teal", "tile_a", false);
        k.Wall(-22f, 4f, -22f, -6f, low, "maroon", "grey", false, PlaceKit.Door(4f, 5.8f, 2.6f));
        k.Wall(-22f, -6f, -14f, -6f, low, "maroon", "grey", false, PlaceKit.Window(2f, 6f, 1.8f, 3.2f));
        // Inside
        k.Wall(-14f, 14f, -14f, -6f, tall, "maroon", "wall", true, PlaceKit.Door(4f, 5.6f, 2.4f), PlaceKit.Door(14f, 15.8f, 2.6f));
        k.Wall(12f, 0f, 12f, 14f, tall, "grey", "wall", true, PlaceKit.Door(3f, 5.6f, 3.2f), PlaceKit.Door(10f, 11.8f, 2.6f)); k.Wall(12f, 14f, 12f, 18f, h, "grey", "grey", false, PlaceKit.Door(1.2f, 2.8f, 2.4f));
        k.Wall(12f, 14f, -14f, 14f, tall, "steel", "wall", true, PlaceKit.Door(6.5f, 9.5f, 3.2f), PlaceKit.Door(17f, 18.6f, 2.4f), PlaceKit.Window(19.2f, 25.2f, 1.1f, 2.9f));
        k.Wall(-4f, 21f, -4f, 14f, h, "wall", "grey", false, PlaceKit.Door(3f, 4.6f, 2.4f)); k.Wall(-22f, 4f, -14f, 4f, low, "grey", "tile_a", false, PlaceKit.Door(5f, 6.6f, 2.4f));

        k.Tiles(-13.9f, -5.9f, 11.9f, 13.9f, 2f, "tile_a", "white"); k.Slab(-14f, -6f, 12f, 14f, 7.6f, 0.2f, "navy_dark");
        k.Room(12f, 0f, 28f, 18f, 5.9f, 4f, "grey", "tile_b", "navy_dark", "charcoal"); k.Room(-4f, 14f, 12f, 28f, 5.9f, 4f, "tile_b", "grey", "navy_dark", "charcoal"); k.Room(-14f, 14f, -4f, 21f, 3.6f, 1f, "teal", "tile_b", "wall", "charcoal");
        k.Room(-24f, 4f, -14f, 14f, 3.6f, 1f, "white", "tile_b", "wall", "charcoal"); k.Room(-22f, -6f, -14f, 4f, 3.6f, 2f, "grey", "tile_b", "grey", "charcoal");
        // Saw-tooth roof, and candy-cane chimneys
        for (int i = 0; i < 4; i++)
        {
            float x = -14f + i * 6.5f;
            k.Box(new Vector3(x + 3.25f, 9.2f, 4f), new Vector3(6.9f, 0.14f, 20.2f), "red_dark", Quaternion.Euler(0f, 0f, 18.7f)); k.Box(new Vector3(x + 6.45f, 9.1f, 4f), new Vector3(0.12f, 2f, 20f), "mustard");
            for (int n = 0; n < 11; n++) k.Box(new Vector3(x + 6.52f, 9.1f, -6f + n * 2f), new Vector3(0.12f, 2.1f, 0.12f), "charcoal");
            foreach (float z in new[] { -6.05f, 14.05f }) { Vector3 a = new Vector3(x, 8.05f, z), b = new Vector3(x + 6.5f, 10.25f, z), c = new Vector3(x + 6.5f, 8.05f, z); k.Face("maroon", a, b, c); k.Face("maroon", c, b, a); }
        }
        foreach (Vector3 c in new[] { new Vector3(-24.6f, 20f, -4.8f), new Vector3(14.4f, 24f, 20.4f) })
        {
            for (int i = 0; i * 1.6f < c.y; i++) k.Box(new Vector3(c.x, 0.8f + i * 1.6f, c.z), new Vector3(1.9f, 1.6f, 1.9f) - new Vector3(0.03f, 0f, 0.03f) * i, i % 2 == 0 ? "red" : "white");
            k.Box(new Vector3(c.x, c.y + 0.5f, c.z), new Vector3(2.1f, 0.35f, 2.1f), "charcoal"); k.Collider(new Vector3(c.x, 5f, c.z), new Vector3(1.9f, 10f, 1.9f), Quaternion.identity);
        }
        k.Put("sign_factory", -1.2f, -6.14f, 180f, 6.8f, false); k.Lamp(-1.2f, 6.4f, -8.2f, 9f, 9f, warm, false);
        k.Put("roller_door", 19f, -0.14f, 180f, 0.02f, false, 0.94f); k.Put("roller_door", 28.14f, 5.8f, 90f, 0.02f, false, 0.92f);

        // Production: two long lines, fed by a pair of machines. The dark stretch along the vats is the quiet way through
        Item[] line = { I("Candy"), I("ChocolateBar") };
        for (int i = 0; i < 4; i++) { k.Stand("conveyor", -7.6f + i * 4.08f, -0.2f, 0f, 0.90f, 3.6f, 0.15f, true, 1f, line); k.Stand("conveyor", -4.4f + i * 4.08f, 5.6f, 0f, 0.90f, 3.6f, 0.15f, true, 1f, line); }
        foreach (Vector2 m in new[] { new Vector2(-10.7f, -0.2f), new Vector2(-7.5f, 5.6f) })
        {
            k.Box(new Vector3(m.x, 1.1f, m.y), new Vector3(2f, 2.2f, 1.7f), "teal", null, true); k.Box(new Vector3(m.x, 2.3f, m.y), new Vector3(2.1f, 0.2f, 1.8f), "mustard"); k.Box(new Vector3(m.x, 2.9f, m.y), new Vector3(1.1f, 1f, 1.1f), "steel", Quaternion.Euler(0f, 45f, 0f)); k.Box(new Vector3(m.x, 5.4f, m.y), new Vector3(0.5f, 4.4f, 0.5f), "red");
            k.Box(new Vector3(m.x - 0.4f, 1.5f, m.y - 0.87f), new Vector3(0.7f, 0.5f, 0.06f), "ink"); for (int i = 0; i < 3; i++) k.Box(new Vector3(m.x + 0.3f + i * 0.2f, 1.5f, m.y - 0.87f), new Vector3(0.12f, 0.12f, 0.08f), i == 0 ? "red" : i == 1 ? "mustard" : "leaf");
        }
        foreach (Vector3 v in new[] { new Vector3(-9.6f, 9.8f, 0f), new Vector3(-2.4f, 10.2f, 30f), new Vector3(0.6f, 10.2f, 0f), new Vector3(8.6f, 10.4f, -20f) }) { k.Put("vat", v.x, v.y, v.z); k.Box(new Vector3(v.x, 4.5f, v.y), new Vector3(0.34f, 4.4f, 0.34f), "steel"); k.Box(new Vector3(v.x, 4f, v.y), new Vector3(0.5f, 0.2f, 0.5f), "red"); }
        k.Box(new Vector3(-0.4f, 6.7f, 10.2f), new Vector3(19.4f, 0.42f, 0.42f), "steel"); k.Box(new Vector3(-0.4f, 6.2f, 10.7f), new Vector3(24f, 0.26f, 0.26f), "teal"); k.Box(new Vector3(-1f, 7.25f, 2.7f), new Vector3(25.6f, 0.5f, 0.3f), "mustard"); k.Box(new Vector3(4f, 6.7f, 2.7f), new Vector3(0.9f, 0.6f, 0.9f), "charcoal"); k.Box(new Vector3(4f, 5.2f, 2.7f), new Vector3(0.05f, 2.6f, 0.05f), "ink");
        foreach (float x in new[] { -12.4f, -10.1f, -7.8f, 4.2f, 6.7f }) k.Put("mixer", x, -5.1f, 0f);
        k.Table("table_plain", 9.9f, -5.1f, 0f, false, I("Marshmallows"), I("Candy")); k.Fort(9.8f, -0.9f, 90f); k.Fort(-5f, -4.1f, 180f); k.Fort(-12.1f, 5.6f, -90f); k.Fort(-6.4f, 12.2f, 0f);
        k.Put("pipes", -13.7f, 2.2f, 90f, 0f, false); k.Put("pipes", 11.7f, -3.6f, -90f, 0f, false); k.Put("pipes", 8f, 13.7f, 180f, 0f, false); k.Put("pipes", -11.6f, -5.8f, 0f, 0.6f, false); k.Put("pipes", 6f, -5.8f, 0f, 0.6f, false);
        k.Put("barrel_blue", 11.2f, 12.8f); k.Put("barrel_red", 10.4f, 13.2f); k.Put("pallet_boxes", -13f, 12.2f, 90f); k.Put("trolley", 2.6f, 2.6f, 110f); k.Put("board_popcorn", -13.86f, 6.4f, 90f, 4.6f, false); k.Put("board_wanted", 11.86f, 7.8f, -90f, 4.6f, false); k.Put("bin", 1.4f, -5.4f); k.Put("water_cooler", 2.4f, -5.5f, 0f);
        k.Lamp(-6f, 6f, 1.6f, 22f, 13f, warm, false); k.Lamp(5f, 6f, 1.6f, 22f, 13f, warm, false); k.Lamp(-6f, 5.4f, 11f, 9f, 9f, sweet, false); k.Lamp(5f, 5.4f, 11f, 9f, 9f, cold, false);

        // Packing hall
        Item[] packed = { I("Candy"), I("Marshmallows"), I("ChocolateBar"), I("Crisps") };
        k.Rack(16.4f, 9.4f, 90f, packed); k.Rack(16.4f, 12.25f, 90f, packed); k.Rack(20.4f, 10.4f, 90f, packed); k.Rack(20.4f, 13.25f, 90f, packed); k.Rack(24.4f, 9.6f, 90f, packed); k.Rack(24.4f, 12.45f, 90f, packed); k.Rack(24.2f, 1.7f, 8f, packed);
        k.Stand("conveyor", 12.75f, 7.72f, 90f, 0.90f, 3.6f, 0.15f, false, 1f, I("Marshmallows"), I("Candy"));
        k.Fort(14f, 16f, 0f); k.Fort(26.2f, 15.8f, 0f); k.Fort(14.6f, 2f, 180f); k.Put("forklift", 21f, 5.8f, 250f); k.Put("pallet_boxes", 27f, 9.2f, 80f); k.Put("pallet_boxes", 20.2f, 16.6f, 10f); k.Put("pallet_boxes", 21.6f, 16.9f, -8f); k.Put("crate", 18.2f, 17.2f, 12f); k.Put("moving_boxes", 27.2f, 3f, -90f); k.Put("board_donut", 27.86f, 14f, -90f, 2.6f, false, 0.8f); k.Put("poster_yum", 12.14f, 13f, 90f, -0.2f, false);
        k.Lamp(18.4f, 5.4f, 5f, 20f, 13f, warm); k.Lamp(22.4f, 5.4f, 13f, 16f, 12f, cold); k.Lamp(14.4f, 5.4f, 14f, 10f, 9f, warm);

        // Warehouse
        k.Rack(-1.6f, 20.4f, 0f, packed); k.Rack(1.25f, 20.4f, 0f, packed); k.Rack(-1.7f, 23.6f, 0f, I("Marshmallows"), I("Cereal")); k.Rack(8.8f, 19.8f, 90f, packed); k.Rack(8.6f, 25f, 70f, I("ChocolateBar"), I("Can"));
        k.Fort(-2.1f, 26.2f, -90f); k.Fort(10f, 15.8f, 180f); k.Put("pallet_boxes", 0.2f, 15f, 0f); k.Put("pallet_boxes", -1.2f, 15.1f, 12f); k.Put("teddy", 0.2f, 15f, 10f, 1.38f, false, 2f); k.Put("forklift", 4.8f, 23.2f, 160f); k.Put("barrel_red", 11.3f, 27.2f); k.Put("barrel_blue", 10.5f, 27.3f); k.Put("roller_door", 4.2f, 28.14f, 0f, 0.02f, false, 0.88f); k.Put("board_camera", 11.86f, 20f, -90f, 3f, false, 0.7f); k.Put("crate", -3.2f, 22.2f, 20f);
        k.Lamp(3.8f, 5.4f, 18.2f, 15f, 12f, warm); k.Lamp(4.2f, 5.4f, 25.4f, 14f, 12f, cold);

        // Control room, with windows onto the hall
        foreach (float x in new[] { -12.6f, -10.5f, -8.4f }) { k.Put("office_desk", x, 14.9f, 0f); k.Put("office_chair", x + 0.1f, 16.1f, 170f + x * 6f); }
        for (int i = 0; i < 6; i++) { Vector3 p = new Vector3(-13f + i % 3 * 1.3f, 1.7f + i / 3 * 0.86f, 20.8f); k.Box(p, new Vector3(1.2f, 0.76f, 0.1f), "ink"); k.Box(p + Vector3.back * 0.06f, new Vector3(1.06f, 0.62f, 0.02f), i == 4 ? "red" : i % 2 == 0 ? "iris_blue" : "teal"); }
        k.Stand("office_desk", -12.4f, 19.9f, 180f, 0.75f, 0.62f, 0.2f, false, 1f, I("ChocolateBar")); k.Stand("office_desk", -10.6f, 19.9f, 180f, 0.75f, 0.62f, 0.2f, false, 1f, I("Candy")); k.Coats(-5.2f, 19.8f, 0f); k.Put("vending", -7.6f, 20.5f, 180f); k.Put("copier", -4.6f, 15.4f, -90f); k.Put("cork_board", -13.84f, 18.6f, 90f, 2f, false, 0.7f);
        k.Lamp(-9.5f, 3.55f, 17.6f, 6f, 9f, cold);

        // Lockers. Somebody left a bag on the bench
        for (int i = 0; i < 5; i++) k.Put("wardrobe", -23.2f + i * 1.45f, 13.5f, 180f);
        k.Counter(-19.8f, 11.1f, 0f, 2.6f, 0.6f, 0.55f, "wood_dark", "wood", false); BagPickup bag = k.Bag(-20.2f, 0.55f, 11.1f); k.Counter(-20f, 7.4f, 0f, 2.6f, 0.6f, 0.55f, "wood_dark", "wood", false); k.Put("sneakers", -20.6f, 7.4f, 30f, 0.55f, false);
        k.Coats(-22.6f, 5.6f, 0f); k.Coats(-20.4f, 5.5f, 5f); k.Coats(-15.4f, 12.6f, 90f); k.Put("arcade", -14.7f, 6.2f, -90f); k.Put("water_cooler", -18.2f, 4.5f, 0f); k.Put("poster_wanted", -23.86f, 6.8f, 90f, -0.5f, false); k.Put("bin", -14.6f, 7.6f);
        k.Lamp(-19f, 3.55f, 9f, 6f, 9f, C(1f, 0.93f, 0.82f));

        // Sugar store and boilers
        k.Put("vat", -20.3f, 2.3f, 60f); k.Box(new Vector3(-20.4f, 1.2f, -4.2f), new Vector3(2.2f, 2.4f, 2.4f), "red_dark", null, true); k.Box(new Vector3(-20.4f, 3f, -4.2f), new Vector3(0.6f, 1.2f, 0.6f), "steel"); k.Box(new Vector3(-19.26f, 0.9f, -4.2f), new Vector3(0.08f, 0.7f, 1f), "orange"); k.Put("pipes", -17.8f, -5.75f, 0f, 0f, false);
        k.Fort(-16f, -3.6f, 180f); k.Put("barrel_red", -17.8f, 3.3f); k.Put("barrel_red", -18.5f, 3.4f); k.Put("crate", -14.7f, 2.9f, 8f); k.Put("crate", -14.7f, 1.95f, 20f); k.Put("crate", -14.7f, 2.4f, 0f, 0.8f); k.Counter(-18.2f, 0.9f, 180f, 1.6f, 0.8f, 0.9f, "steel", "white", false, I("Candy"));
        k.Lamp(-18f, 3.3f, -1.4f, 8f, 9f, C(1f, 0.58f, 0.34f), false);

        // Silos and their feed pipes
        for (int i = 0; i < 3; i++) { k.Put("silo", -31f, -3f + i * 5.4f, i * 70f); k.Box(new Vector3(-31f, 5.6f, -3f + i * 5.4f), new Vector3(3.95f, 0.7f, 3.95f), i == 1 ? "white" : "red", Quaternion.Euler(0f, 45f, 0f)); }
        k.Box(new Vector3(-25.4f, 4.75f, 2.4f), new Vector3(8.6f, 0.4f, 0.4f), "steel"); k.Box(new Vector3(-21.2f, 4.45f, 2.4f), new Vector3(0.4f, 1f, 0.4f), "steel"); k.Put("tyres", -28.2f, -0.4f); k.Put("barrel_blue", -28.4f, 5f); k.Put("barrel_red", -27.8f, 5.6f);

        // Yard: containers, lorries, and the founder's favourite donut on a roundabout
        k.Disc(0.4f, -17f, 4.6f, 4.6f, "leaf", 0.03f, 0.02f); k.Put("giant_donut", 0.4f, -17f, 180f, 0f, true, 1.2f); foreach (int s in new[] { -1, 1 }) k.Put("flowers", 0.4f + s * 2.8f, -17.6f, s * 60f, 0f, false);
        k.Put("container_orange", -13f, -12.6f, 4f); k.Put("container_teal", -13f, -12.6f, 1f, 2.62f); k.Put("container_teal", -21f, -14f, 72f); k.Put("container_orange", -10.6f, -21f, 96f); k.Put("container_teal", 12.4f, -13f, 90f); k.Put("container_orange", 16.6f, -20f, 12f); k.Put("container_orange", 26f, -6.6f, 0f); k.Put("container_teal", 26f, -6.6f, 3f, 2.62f); k.Put("container_teal", 32f, 24f, 84f); k.Put("container_orange", 20.4f, 24.8f, 14f);
        k.Put("van", 32.6f, 5.8f, 90f); k.Put("van", 24.6f, -13.4f, 150f); k.Put("van", 32.6f, 11.6f, 96f); k.Put("car_navy", 30f, -22.6f, 0f); k.Put("car_red", 33.4f, -22.4f, 180f); k.Put("forklift", 18.4f, -4.8f, 200f);
        k.Put("pallet_boxes", 14.8f, -3f, 20f); k.Put("pallet_boxes", 30f, 1.6f, 0f); k.Put("crate", -16f, -9f, 20f); k.Put("crate", -15f, -8.8f, 5f); k.Put("crate", -15.6f, -8.9f, 12f, 0.8f); k.Put("dumpster", 9f, -7.2f, 180f); k.Put("dumpster", -25.4f, 15.4f, 90f); k.Put("bicycle", -6.6f, -7f, 90f); k.Put("vending", 4.2f, -6.9f, 180f); k.Put("bench", 6.4f, -7f, 180f); k.Put("tyres", 29.6f, 16f); k.Put("tyres", 30.5f, 16.4f); k.Put("kitty_black", 16f, -4.6f, 140f, 0f, false);
        k.Fort(-17.4f, -20f, 200f); k.Fort(7f, -22.6f, 160f); k.Fort(21.9f, -2.8f, 180f); k.Fort(17.6f, 21.4f, -60f);
        k.Hide(-12.6f, -10.5f, 2.6f, 1.6f, false); k.Put("crate", -14.6f, -10.6f, 8f); k.Put("barrel_blue", -10.7f, -10.4f); k.Hide(14.5f, -12.6f, 1.6f, 2.6f, false); k.Put("tyres", 14.4f, -14.6f); k.Put("crate", 14.4f, -10.6f, 25f);
        // Gatehouse
        k.Wall(6f, -28.4f, 9.4f, -28.4f, 2.8f, "cream", "wall", false, PlaceKit.Window(0.6f, 2.8f, 1f, 2.2f)); k.Wall(9.4f, -28.4f, 9.4f, -25.2f, 2.8f, "cream", "wall", false, PlaceKit.Window(0.6f, 2.6f, 1f, 2.2f)); k.Wall(9.4f, -25.2f, 6f, -25.2f, 2.8f, "cream", "wall", false, PlaceKit.Door(0.9f, 2.5f, 2.3f)); k.Wall(6f, -25.2f, 6f, -28.4f, 2.8f, "cream", "wall", false, PlaceKit.Window(0.6f, 2.6f, 1f, 2.2f));
        k.Room(6f, -28.4f, 9.4f, -25.2f, 2.5f, 1f, "wood", "tan", "wall", "red"); k.Put("office_chair", 7f, -27.4f, 200f); k.Lamp(7.7f, 2.5f, -26.8f, 5f, 8f, warm, false);
        foreach (Vector3 p in new[] { new Vector3(-24f, -23f, 30f), new Vector3(-6f, -13f, 200f), new Vector3(20f, -16.4f, -40f), new Vector3(-26.4f, 6.4f, -90f), new Vector3(33.6f, -2.4f, -90f), new Vector3(26f, 21f, 0f), new Vector3(-8.6f, 30.6f, -90f) }) k.Streetlamp(p.x, p.y, p.z, p.x < 10f && p.y > -20f ? warm : cold, 22f);
        k.Fence(-35f, -27.4f, -3f, -27.4f, "barrier", 2.3f); k.Fence(10f, -27.4f, 37f, -27.4f, "barrier", 2.3f); k.Fence(-35f, -27.4f, -35f, 41f, "barrier", 2.3f); k.Fence(37f, -27.4f, 37f, 41f, "barrier", 2.3f); k.Fence(-35f, 41f, 37f, 41f, "barrier", 2.3f);

        k.Camera(-13.6f, 5f, -5.6f, 45f); k.Camera(11.6f, 5f, 13.6f, 225f); k.Camera(27.6f, 4.8f, 17.6f, 225f); k.Camera(-3.6f, 4.8f, 27.6f, 135f); k.Camera(4.6f, 5f, -6.4f, 180f); k.Camera(-14.4f, 3.8f, 19.6f, -50f); k.Camera(28.4f, 5f, 0.6f, 80f);

        // The balloon meadow behind the factory: "Yum Candy, uplifting since 1952"
        k.Disc(-22f, 29f, 5.4f, 5.4f, "tan", 0.02f, 0.04f); for (int i = 0; i < 10; i++) { Vector3 p = new Vector3(-22f, 0.12f, 29f) + Quaternion.Euler(0f, i * 36f + 18f, 0f) * Vector3.forward * 5f; k.Box(p, new Vector3(0.24f, 0.24f, 0.24f), i % 2 == 0 ? "red" : "mustard", Quaternion.Euler(0f, i * 36f, 0f)); }
        k.Path("tan", 2f, new Vector2(-15f, 15.7f), new Vector2(-17.6f, 19f), new Vector2(-20f, 24.6f)); k.Path("tan", 2f, new Vector2(-17f, 29.6f), new Vector2(-9f, 30f)); k.Lamp(-22f, 3.4f, 25.6f, 12f, 11f, warm, false);
        k.Put("crate", -26.4f, 25.6f, 15f); k.Put("log_seat", -27.6f, 31.6f, 60f); k.Put("barrel_red", -17.2f, 33.4f); k.Put("barrel_red", -16.6f, 32.8f); k.Put("moving_boxes", -25.4f, 33.6f, 200f);
        k.Bush(-28.6f, 24f, 40f); k.Bush(-15f, 24.4f, 80f); k.Bush(-13f, 34.4f, 0f); k.Bush(-29f, 36f, 0f); k.Bush(-18f, 18.4f, 100f); 
        foreach (Vector3 p in new[] { new Vector3(-31.6f, 16.4f, 20f), new Vector3(-31.6f, -21.4f, 90f), new Vector3(-27f, -10.6f, 60f), new Vector3(-3f, 34.4f, 0f), new Vector3(16f, 34f, 20f), new Vector3(30f, 33f, 80f), new Vector3(33f, -14.6f, 90f), new Vector3(18f, -25.4f, 0f) }) { k.Disc(p.x, p.y, 1.7f, 1.7f, "soil", 0.022f, 0.08f); k.Bush(p.x, p.y, p.z); }
        k.Put("boxcar", 7f, 38.4f, 0f, 0.34f); k.Put("boxcar", 17.4f, 38.4f, 0f, 0.34f); k.Put("locomotive", 27.6f, 38.4f, 0f, 0.3f); k.Put("signal", 33.4f, 36.4f, 90f);
        k.Put("container_teal", 7.6f, 32.4f, 6f); k.Put("container_orange", 24f, 31.2f, -20f); k.Put("pallet_boxes", 11.8f, 31.4f, 30f); k.Put("pallet_boxes", 11.4f, 33f, 5f); k.Put("portaloo", 18.6f, 28.6f, 160f); k.Put("trolley", 1.4f, 31.4f, 40f); k.Put("barrel_red", 27.8f, 32.6f); k.Put("barrel_blue", 28.4f, 32f); k.Put("crate", 20f, 34.6f, 15f); for (int i = 0; i < 4; i++) k.Put("rails", -4f + i * 10f, 38.4f, 0f, 0f, false);
        k.Tree("pine", -31f, 32f, 1.3f); k.Tree("pine", -32.4f, 22f, 1.2f); k.Tree("pine", -10.4f, 38f, 1.1f); k.Forest(40, 0f, 4f, 48f, 48f, -112f, 112f, "pine");
        k.Tower(-46f, -54f, 16f, 12f, 16f, "navy", "charcoal", true); k.Tower(-22f, -56f, 14f, 12f, 23f, "charcoal", "ink", true); k.Tower(2f, -55f, 18f, 12f, 13f, "maroon", "charcoal", true); k.Tower(26f, -56f, 14f, 12f, 19f, "navy", "ink", true); k.Tower(48f, -54f, 16f, 12f, 11f, "charcoal", "ink", true);
        k.Wild(151, 34, -34f, 20f, -9f, 40f, "grass_tall", "flowers"); k.Wild(152, 24, -60f, 43f, 60f, 60f, "grass_tall", "bush");
        k.Lawn(-52f, -48f, 52f, 56f, 0.2f, "leaf_dark", "leaf"); k.Sky(new Rect(-42f, -38f, 86f, 86f), true, false, Weather.EKind.Storm, Weather.EKind.Rain, Weather.EKind.Fog, Weather.EKind.Cloudy, Weather.EKind.Breezy);
        Getaway balloon = k.Vehicle("balloon_ride", -22f, 29f, -30f, new Vector3(0f, 1.7f, 0f), "Fly away", "The company balloon waits in the meadow behind the factory.", 0f, 2.6f, 0f, false, 3f);
        BoxCollider basket = balloon.GetComponent<BoxCollider>();        // only the basket is solid, not the air under the balloon
        basket.center = new Vector3(0f, 0.55f, 0f); basket.size = new Vector3(1.5f, 1.1f, 1.5f);
        End(k, "Factory", balloon, k.Point("Checkout", -1.2f, -9.6f, 0f), k.Point("Exit", 0.5f, -29.6f, 0f), bag, k.Area(-1f, 2.7f, 22f, 4f), k.Area(0f, -3f, 16f, 3f), k.Area(16.8f, 5.4f, 6f, 4f), k.Area(25f, 5.4f, 4f, 4f), k.Area(22.4f, 12f, 1.6f, 9f), k.Area(4f, 18f, 5f, 7f), k.Area(-9f, 17.6f, 8f, 3f), k.Area(-18f, 9.2f, 9f, 2f), k.Area(0f, -11.4f, 40f, 5f), k.Area(-22f, 22.6f, 12f, 4f));
    }
}
