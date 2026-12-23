using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- the airport, on a bright windy day
    public static void Airport()
    {
        PlaceKit k = Begin("Airport", -31f, -22.6f, 45f);
        Sky("Airport", 46f, 118f, C(1f, 0.97f, 0.90f), 1.5f, C(0.58f, 0.66f, 0.76f), C(0.56f, 0.58f, 0.58f), C(0.40f, 0.40f, 0.38f), C(0.10f, 0.40f, 0.80f), C(0.46f, 0.74f, 0.94f), 0f, C(0.82f, 0.91f, 0.96f), 60f, 190f);
        k.Ground(-140f, -140f, 140f, 140f, "grass"); k.Bounds(-36f, -33f, 37f, 38f); k.Road(-140f, 140f, -29f, 7f);
        k.Ground(-24f, -25.5f, 37f, -19f, "tile_b", 0.012f); k.Ground(-5f, 5f, 37f, 60f, "grey", 0.012f); k.Ground(20f, -19f, 37f, 5f, "grey", 0.012f); k.Ground(-140f, 60f, 140f, 74f, "charcoal", 0.014f); k.Ground(24.6f, 5f, 33.4f, 60f, "charcoal", 0.016f);
        for (float x = -130f; x < 130f; x += 9f) k.Ground(x, 66.7f, x + 5f, 67.3f, "white", 0.022f);
        k.Ground(28.9f, 10f, 29.1f, 66f, "mustard", 0.024f); k.Ground(8.9f, 7f, 9.1f, 40f, "mustard", 0.024f); k.Ground(9f, 39.9f, 29f, 40.1f, "mustard", 0.024f); for (int i = 0; i < 6; i++) k.Ground(25.4f + i * 1.3f, 58f, 26f + i * 1.3f, 62f, "white", 0.024f);
        Color day = C(1f, 0.97f, 0.90f), cool = C(0.80f, 0.92f, 1f), warm = C(1f, 0.82f, 0.56f);

        // Check-in and arrivals side by side, security and the baggage hall behind them, then a funnel of duty-free that ends in a round gate hall
        const float h = 6f, l = 4.8f;
        k.Wall(-20f, -19f, 8f, -19f, h, "white", "white", false, PlaceKit.Window(0.8f, 5.6f, 0.4f, 4.6f), PlaceKit.Door(6.6f, 9.4f, 3f), PlaceKit.Window(10.4f, 17.6f, 0.4f, 4.6f), PlaceKit.Door(18.6f, 21.4f, 3f), PlaceKit.Window(22.4f, 27.2f, 0.4f, 4.6f));
        k.Wall(8f, -19f, 24f, -19f, l, "shirt_blue", "white", false, PlaceKit.Window(1f, 5.6f, 0.4f, 3.4f), PlaceKit.Door(6.8f, 9.4f, 3f), PlaceKit.Window(10.4f, 15f, 0.4f, 3.4f)); k.Wall(24f, -19f, 24f, -8f, l, "shirt_blue", "white", false, PlaceKit.Window(1.4f, 5f, 1.4f, 3.2f), PlaceKit.Door(8f, 9.6f, 2.4f)); k.Wall(24f, -8f, 20f, -8f, l, "shirt_blue", "white", false);
        k.Wall(20f, -8f, 20f, 5f, l, "steel", "grey", false, PlaceKit.Door(8.4f, 10f, 2.4f)); k.Wall(20f, 5f, -6f, 5f, l, "steel", "grey", false, PlaceKit.Door(3f, 4.8f, 2.6f), PlaceKit.Window(7f, 11f, 2.4f, 3.6f), PlaceKit.Door(13f, 17.4f, 3.6f), PlaceKit.Window(19.6f, 23.6f, 2.4f, 3.6f)); k.Wall(-6f, 5f, -6f, 1f, l, "steel", "grey", false);
        k.Wall(-20f, 1f, -20f, -8f, l, "white", "tile_a", false, PlaceKit.Window(1.4f, 4.6f, 1.6f, 3.4f)); k.Wall(-20f, -8f, -20f, -19f, h, "white", "white", false, PlaceKit.Window(2.4f, 8.6f, 0.4f, 4.6f));
        k.Wall(8f, -8f, -20f, -8f, h, "tile_a", "white", false, PlaceKit.Door(1.2f, 2.8f, 2.4f), PlaceKit.Door(16.6f, 20f, 3f), PlaceKit.Door(23.4f, 26.4f, 3f)); k.Wall(24f, -8f, 8f, -8f, l, "grey", "white", false, PlaceKit.Door(12.2f, 13.8f, 2.4f)); k.Wall(8f, -19f, 8f, -8f, h, "white", "white", false, PlaceKit.Door(4.4f, 7.4f, 3f));
        k.Wall(-6f, 1f, -6f, -8f, l, "tile_a", "grey", false, PlaceKit.Door(1.2f, 2.8f, 2.4f)); k.Wall(-6f, 1f, -20f, 1f, l, "wall", "tile_a", false, PlaceKit.Door(1.6f, 4f, 2.8f), PlaceKit.Door(8.6f, 12f, 2.8f));
        k.Wall(-6f, 1f, -10.27f, 9f, l, "white", "wall", false); k.Wall(-17.73f, 9f, -20f, 1f, l, "white", "wall", false, PlaceKit.Window(2f, 6.4f, 0.5f, 3.2f));
        // The round hall. Its glass looks at the runway
        Vector2[] ring = { new Vector2(-17.73f, 9f), new Vector2(-10.27f, 9f), new Vector2(-5f, 14.27f), new Vector2(-5f, 21.73f), new Vector2(-10.27f, 27f), new Vector2(-17.73f, 27f), new Vector2(-23f, 21.73f), new Vector2(-23f, 14.27f) };
        for (int i = 0; i < 8; i++)
        {
            Vector2 a = ring[i], b = ring[(i + 1) % 8], mid = new Vector2(-14f, 18f);
            PlaceKit.Gap[] gaps = i == 0 ? new[] { PlaceKit.Door(1.8f, 5.6f, 3f) } : i == 2 ? new[] { PlaceKit.Window(0.4f, 2.4f, 0.4f, 4.2f), PlaceKit.Door(2.9f, 4.6f, 2.6f), PlaceKit.Window(5.1f, 7f, 0.4f, 4.2f) } : i == 6 ? new[] { PlaceKit.Window(0.4f, 2.4f, 0.4f, 4.2f), PlaceKit.Door(2.9f, 4.6f, 2.6f), PlaceKit.Window(5.1f, 7f, 0.4f, 4.2f) } : new[] { PlaceKit.Window(0.4f, 7f, 0.4f, 4.2f) };
            k.Wall(a.x, a.y, b.x, b.y, h - 0.8f, "white", "white", false, gaps);
            Vector2 A = mid + (a - mid) * 1.09f, B = mid + (b - mid) * 1.09f, c = mid + (a - mid) * 0.32f, d = mid + (b - mid) * 0.32f;
            Vector3 P(Vector2 p, float y) => new Vector3(p.x, y, p.y);
            k.Face(i % 2 == 0 ? "white" : "steel", P(B, 5.3f), P(A, 5.3f), P(c, 7.2f), P(d, 7.2f)); k.Face("white", P(A, 5.25f), P(B, 5.25f), P(d, 6.9f), P(c, 6.9f));
            k.Face(null, P(d, 7.2f), P(c, 7.2f), P(mid, 8.6f)); k.Face(null, P(c, 7.2f), P(d, 7.2f), P(mid, 8.6f)); Vector3 e = (P(c, 7.2f) + P(mid, 8.6f)) / 2f; k.Box(e, new Vector3(0.12f, 0.12f, 3.2f), "teal", Quaternion.LookRotation(P(mid, 8.6f) - P(c, 7.2f)));
        }
        k.Collider(new Vector3(-14f, 5.4f, 18f), new Vector3(16f, 0.1f, 16f), Quaternion.identity); k.Disc(-14f, 18f, 9.4f, 9.4f, "shirt_blue", 0.018f, 0f); k.Disc(-14f, 18f, 7.4f, 7.4f, "steel", 0.022f, 0f); k.Disc(-14f, 18f, 4.6f, 4.6f, "navy", 0.026f, 0f);
        k.Tiles(-20f, -19f, 8f, -8f, 2f, "white", "tile_a"); k.Room(8f, -19f, 24f, -8f, 4.3f, 2f, "shirt_blue", "steel", "white", "steel"); k.Room(-20f, -8f, -6f, 1f, 4.3f, 1f, "tile_b", "tile_a", "white", "steel"); k.Room(-6f, -8f, 20f, 5f, 4.3f, 4f, "grey", "charcoal", "steel", "charcoal");
        Vector2[] funnel = { new Vector2(-20f, 1f), new Vector2(-6f, 1f), new Vector2(-10.27f, 9f), new Vector2(-17.73f, 9f) }; TrainStationPoly(k, 0.02f, "wood", null, funnel); TrainStationPoly(k, 4.4f, null, "navy", funnel); TrainStationPoly(k, 4.8f, "steel", null, funnel); k.Collider(new Vector3(-14f, 4.6f, 5f), new Vector3(8f, 0.1f, 8f), Quaternion.identity);
        // Gull-wing roof over check-in
        foreach (int s in new[] { -1, 1 }) { k.Box(new Vector3(-6f + s * 7.6f, 6.9f, -13.7f), new Vector3(15.6f, 0.3f, 14f), "white", Quaternion.Euler(0f, 0f, s * 7f), true); k.Box(new Vector3(-6f + s * 15.2f, 7.82f, -13.7f), new Vector3(0.3f, 0.5f, 14.2f), "teal"); foreach (float z in new[] { -19f, -8f }) { float x0 = -6f + s * 14f; Vector3 a = new Vector3(-6f, 6f, z), b = new Vector3(x0, 6f, z), c = new Vector3(x0, 7.6f, z); k.Face("shirt_blue", a, b, c); k.Face("shirt_blue", c, b, a); } }
        k.Put("sign_snackport", -6f, -19.14f, 180f, 5.3f, false); k.Put("sign_gates", -13.6f, 0.86f, 180f, 3.5f, false, 0.8f);

        // Check-in
        for (int i = 0; i < 3; i++) { float x = -4f + i * 3.4f; k.Counter(x, -11.2f, 180f, 2.5f, 0.8f, 1.05f, i == 1 ? "mustard" : "teal", "white", false); k.Box(new Vector3(x, 3.6f, -8.2f), new Vector3(2.6f, 0.8f, 0.1f), "navy"); k.Box(new Vector3(x - 0.4f, 3.6f, -8.28f), new Vector3(1.4f, 0.14f, 0.04f), "mustard"); k.Box(new Vector3(x + 0.8f, 3.6f, -8.28f), new Vector3(0.4f, 0.4f, 0.04f), i == 2 ? "red" : "leaf"); }
        k.Hide(-4f, -10f, 2.4f, 1.3f, false); k.Hide(2.8f, -10f, 2.4f, 1.3f, false); k.Put("luggage_pile", -0.6f, -8.8f, 180f); k.Row("rope_post", -3.6f, -13.6f, 0f, 2, 5f, 0f); k.Row("rope_post", -1.4f, -15f, 0f, 2, 4.4f, 0f);
        k.Table("stall_counter", -17.2f, -16.6f, 60f, false, I("Pretzel"), I("Donuts")); k.Put("umbrella_teal", -18.2f, -17.4f, 0f, 0f, false); k.Hide(-18.4f, -17.5f, 1.4f, 1.4f, false); k.Put("vending", -19.4f, -12f, 90f); k.Put("vending", -19.4f, -10.9f, 90f); k.Put("bench", -10f, -14.6f, 90f); k.Put("bench", -11f, -14.6f, -90f); k.Put("luggage_pile", -10.5f, -12.4f, 5f); k.Hide(-10.5f, -11.3f, 1.8f, 1f, false); k.Put("plant", -19.2f, -9f); k.Put("plant", 7.2f, -18.2f); k.Row("trolley", -6.8f, -18f, 90f, 1, 0f, 0f); k.Put("trolley", -5.8f, -18f, 90f); k.Put("trolley", -4.8f, -18f, 90f); 
        // Flags of every country that sells snacks
        for (int i = 0; i < 9; i++) k.Box(new Vector3(-18f + i * 3f, 5f, -13.6f), new Vector3(1.1f, 1f, 0.03f), new[] { "red", "mustard", "teal", "orange", "navy", "leaf", "maroon", "gold", "iris_blue" }[i]);
        k.Box(new Vector3(-6f, 5.55f, -13.6f), new Vector3(27.6f, 0.06f, 0.06f), "steel");
        k.Lamp(-13f, 5f, -13.6f, 10f, 13f, day, false); k.Lamp(1f, 5f, -13.6f, 10f, 13f, day, false);

        // Security: two lanes. Laptops out of the bag, please
        foreach (float x in new[] { -18.3f, -13.2f })
        {
            k.Stand("xray_belt", x, -3.8f, 90f, 0.80f, 1.8f, 0.10f, false, 1.05f, I("Laptop"), I("Headphones"), I("Sneakers"));
            k.Put("scan_arch", x + 2.55f, -2.4f, 180f, 0f, false); foreach (int s in new[] { -1, 1 }) k.Collider(new Vector3(x + 2.55f + s * 0.9f, 1.2f, -2.4f), new Vector3(0.36f, 2.4f, 0.8f), Quaternion.identity);
            k.Box(new Vector3(x + 0.94f, 0.55f, -2.4f), new Vector3(0.96f, 1.1f, 0.12f), "shirt_blue", null, true);
        }
        k.Box(new Vector3(-19.4f, 0.55f, -2.4f), new Vector3(1.1f, 1.1f, 0.12f), "shirt_blue", null, true); k.Box(new Vector3(-14.25f, 0.55f, -2.4f), new Vector3(0.96f, 1.1f, 0.12f), "shirt_blue", null, true); k.Box(new Vector3(-8.6f, 0.55f, -2.4f), new Vector3(1.6f, 1.1f, 0.12f), "shirt_blue", null, true);
        k.Put("desk", -7.2f, -6.8f, 180f, 0f, true, 0.9f); k.Put("office_chair", -7f, -5.4f, 200f); k.Coats(-7.2f, -3.4f, 0f); k.Put("bin", -10.4f, -7.2f); k.Put("board_wanted", -6.14f, -5.4f, -90f, 3.1f, false, 0.6f); k.Put("baskets", -19.4f, -6.8f, 40f); k.Put("rope_post", -11.6f, -6.6f, 90f); k.Lamp(-16f, 4.25f, -4.4f, 8f, 10f, cool); k.Lamp(-9.6f, 4.25f, -4f, 7f, 9f, cool);

        // Duty-free: everything is dearer than outside
        Item[] duty = { I("Headphones"), I("ChocolateBar"), I("Teddy"), I("Candy") };
        k.LowShelf(-16.8f, 4.2f, 104f, duty); k.LowShelf(-10.3f, 4.2f, 62f, duty); k.Put("display", -13.6f, 5.4f, 200f, 0f, true, 0.8f); k.Put("display_chips", -8f, 2.3f, -118f, 0f, true, 0.8f); k.Put("board_donut", -8.5f, 5.32f, -118f, 3f, false, 0.6f); k.Lamp(-13.6f, 4.3f, 5f, 9f, 10f, warm);

        // The gate hall: a pretzel bar in the middle, seats around it, desks for people who never stop working
        for (int i = 0; i < 6; i++) { if (i == 0) continue; float a = i * 60f; Vector3 p = new Vector3(-14f, 0f, 18f) + Quaternion.Euler(0f, a, 0f) * Vector3.forward * 2.5f; if (i % 2 == 1) k.Counter(p.x, p.z, a, 2.4f, 0.75f, 1.05f, "maroon", "gold", false, I("Pretzel")); else k.Counter(p.x, p.z, a, 2.4f, 0.75f, 1.05f, "maroon", "gold", false, I("Cookies"), I("Soda")); }
        k.Hide(-14f, 17.8f, 2.2f, 2.2f, false); k.Box(new Vector3(-14f, 4.5f, 18f), new Vector3(2.6f, 0.5f, 2.6f), "maroon", Quaternion.Euler(0f, 45f, 0f)); k.Box(new Vector3(-14f, 5.9f, 18f), new Vector3(0.1f, 2.4f, 0.1f), "gold"); k.Put("giant_donut", -14f, 18f, 90f, 4.75f, false, 0.42f);
        k.Put("cinema_seats", -9.1f, 12.7f, 135f); k.Put("cinema_seats", -19f, 12.6f, -135f); k.Put("cinema_seats", -8.8f, 23.6f, 45f); k.Put("cinema_seats", -19.2f, 23.6f, -45f); k.Put("luggage_pile", -6.4f, 14.9f, 80f); k.Put("luggage_pile", -21.7f, 14.9f, -80f); k.Hide(-7.4f, 13.4f, 1.1f, 1.4f, false, 45f);
        k.Counter(-14f, 25.9f, 180f, 4.4f, 0.8f, 0.9f, "wood", "cream", false, I("Laptop"), I("Soda")); k.Row("stool", -15.6f, 24.6f, 0f, 1, 0f, 0f); k.Coats(-21f, 21f, 30f); k.Put("plant", -11f, 26f); k.Put("plant", -17.4f, 26f); k.Put("vending", -11.2f, 9.7f, 0f); k.Put("arcade", -16.9f, 9.7f, 0f); k.Counter(-6.2f, 21f, -90f, 1.4f, 0.7f, 1.05f, "teal", "white", false); k.Lamp(-18f, 4.8f, 18f, 8f, 11f, day, false); k.Lamp(-10f, 4.8f, 18f, 8f, 11f, day, false);

        // The bridge to the plane, with the crew's way down to the apron
        k.Wall(-5f, 16.6f, 5.4f, 16.6f, 3f, "steel", "white", false, PlaceKit.Window(1.4f, 5f, 0.9f, 2.2f), PlaceKit.Door(7.6f, 9.4f, 2.4f)); k.Wall(5.4f, 16.6f, 5.4f, 19.6f, 3f, "steel", "teal", false); k.Wall(5.4f, 19.6f, -5f, 19.6f, 3f, "steel", "white", false, PlaceKit.Window(1.4f, 9f, 0.9f, 2.2f));
        k.Room(-5f, 16.6f, 5.4f, 19.6f, 2.8f, 1f, "shirt_blue", "navy", "white", "steel"); for (int i = 0; i < 4; i++) k.Box(new Vector3(5.7f + i * 0.5f, 2.5f, 18.1f), new Vector3(0.4f, 2.7f - i % 2 * 0.2f, 2.8f - i % 2 * 0.2f), i % 2 == 0 ? "charcoal" : "ink"); k.Box(new Vector3(5.25f, 1.15f, 18.1f), new Vector3(0.1f, 2.2f, 1.2f), "mustard"); k.Put("luggage_pile", 4.8f, 18.9f, -90f, 0f, true, 0.7f); k.Lamp(0f, 2.75f, 18.1f, 5f, 8f, cool);
        k.Put("jet_airliner", 9f, 25f, 180f, 0f, false); k.Collider(new Vector3(9f, 2.2f, 25f), new Vector3(3f, 4.4f, 20.4f), Quaternion.identity); foreach (int s in new[] { -1, 1 }) k.Collider(new Vector3(9f + s * 3.7f, 1.3f, 24.6f), new Vector3(1.4f, 2.6f, 2.8f), Quaternion.identity);

        // Baggage hall: where the bags really go
        Item[] bags = { I("Headphones"), I("Laptop"), I("Radio"), I("Sneakers") };
        k.Stand("conveyor", -0.4f, -4.6f, 90f, 0.90f, 3.6f, 0.15f, true, 1f, bags); k.Stand("conveyor", -0.4f, -0.5f, 90f, 0.90f, 3.6f, 0.15f, true, 1f, bags); k.Stand("conveyor", 5f, -2.2f, 0f, 0.90f, 3.6f, 0.15f, true, 1f, bags); k.Stand("conveyor", 9.1f, -2.2f, 0f, 0.90f, 3.6f, 0.15f, true, 1f, bags);
        k.Box(new Vector3(-0.4f, 2.2f, -7.3f), new Vector3(1.6f, 1.8f, 1.2f), "teal"); k.Box(new Vector3(-0.4f, 0.5f, -7.3f), new Vector3(1.4f, 1f, 1f), "charcoal", null, true); k.Rack(16.6f, 2.6f, 90f, bags); k.Rack(-3.2f, 3.8f, 0f, I("Teddy"), I("Radio")); k.Fort(4.4f, 1.8f, 0f); k.Fort(-4.2f, -5.4f, 90f); k.Hide(11.8f, 0.4f, 1.6f, 1.4f, false); k.Put("luggage_pile", 11.8f, 1.6f, 0f); k.Put("luggage_pile", 13.2f, 0.4f, 90f); k.Put("pallet_boxes", 18.9f, 3.8f, 0f); k.Put("luggage_pile", 8.4f, -7.2f, 0f); k.Put("moving_boxes", 4.6f, -7.2f, 8f); k.Put("board_camera", 10f, 4.86f, 180f, 3.2f, false, 0.4f);
        k.Wall(14f, -8f, 14f, -1.6f, 3.4f, "wall", "white", false, PlaceKit.Window(0.8f, 3.2f, 1f, 2.4f), PlaceKit.Door(4f, 5.6f, 2.4f)); k.Wall(14f, -1.6f, 20f, -1.6f, 3.4f, "white", "wall", false, PlaceKit.Window(3f, 5.4f, 1f, 2.4f)); k.Tiles(14f, -8f, 20f, -1.6f, 1f, "wood", "tan", 0.026f);
        k.Put("desk", 17.4f, -5.2f, -90f); BagPickup bag = k.Bag(17.4f, 1f, -5.6f); k.Put("office_chair", 18.8f, -5f, -90f); k.Coats(15.2f, -6.8f, 0f); k.Put("bookshelf", 19.7f, -7f, -90f); k.Put("luggage_pile", 19.2f, -2.6f, -90f); k.Put("cork_board", 17.6f, -7.86f, 0f, 2.2f, false, 0.7f); k.Lamp(17f, 4.2f, -5f, 5f, 7f, warm); k.Lamp(1.6f, 4.25f, -2f, 9f, 11f, cool); k.Lamp(9.6f, 4.25f, 0f, 9f, 11f, cool);

        // Arrivals
        k.Stand("bag_carousel", 15.6f, -13.6f, 0f, 0.47f, 3.2f, 1.08f, true, 1.1f, I("Headphones"), I("Laptop"), I("Teddy")); k.Put("bench", 19.4f, -18.3f, 0f); k.Put("luggage_pile", 9f, -17.6f, 100f); k.Put("luggage_pile", 22.8f, -9.2f, 200f); k.Hide(20.8f, -8.8f, 1.6f, 1.2f, false); k.Put("luggage_pile", 19.2f, -9f, 160f); k.Put("vending", 23.4f, -17.8f, -90f); k.Put("trolley", 21.6f, -17.8f, 10f); k.Put("trolley", 20.7f, -17.8f, 4f); k.Coats(9.3f, -9.2f, 0f); k.Put("board_pizza", 23.86f, -14f, -90f, 3.7f, false, 0.4f); k.Put("board_cone", 11.6f, -8.14f, 180f, 3.4f, false, 0.6f); k.Lamp(12.4f, 4.25f, -13.4f, 8f, 11f, day); k.Lamp(19.4f, 4.25f, -13.4f, 8f, 11f, day);

        // The apron
        k.Put("golf_cart", 1.6f, 9.6f, 80f); k.Put("luggage_pile", 4.4f, 9.2f, 100f); k.Put("luggage_pile", 14.4f, 9.4f, 60f); k.Hide(15.5f, 10.4f, 1.4f, 1.4f, false); k.Put("luggage_pile", 16.6f, 11.4f, 60f); k.Put("container_teal", -1.6f, 12f, 0f, 0f, true, 0.8f); k.Fort(20.4f, 17f, 90f); k.Put("container_orange", 18.4f, 31f, 90f); k.Fort(4f, 32f, 20f); k.Fort(21.6f, 35.8f, 200f); k.Fort(-1.4f, 25f, 100f); k.Fort(19.8f, 7.6f, 180f); k.Put("tyres", 13.6f, 32f); k.Put("barrel_red", 21.6f, 25.4f); k.Put("barrel_blue", 21.4f, 24.6f); k.Put("forklift", 3f, 29f, -60f); k.Put("stool", 17.4f, 20f);
        foreach (Vector2 c in new[] { new Vector2(6f, 13f), new Vector2(12f, 13f), new Vector2(0f, 22.4f), new Vector2(18f, 22.4f), new Vector2(7f, 36f), new Vector2(11f, 36f) }) { k.Box(new Vector3(c.x, 0.04f, c.y), new Vector3(0.4f, 0.06f, 0.4f), "ink"); k.Box(new Vector3(c.x, 0.32f, c.y), new Vector3(0.22f, 0.55f, 0.22f), "orange"); k.Box(new Vector3(c.x, 0.40f, c.y), new Vector3(0.24f, 0.12f, 0.24f), "white"); }
        // The flying club's hangar
        k.Wall(23f, -5.4f, 35f, -5.4f, 4.4f, "red_dark", "wood", false, PlaceKit.Door(1f, 2.8f, 2.4f), PlaceKit.Window(6f, 10f, 1.4f, 2.8f)); k.Wall(35f, -5.4f, 35f, 3f, 4.4f, "red_dark", "wood", false, PlaceKit.Window(3f, 6f, 1.4f, 2.8f)); k.Wall(23f, 3f, 23f, -5.4f, 4.4f, "red_dark", "wood", false); k.Gable(23f, -5.4f, 35f, 3f, 4.5f, 2f, "charcoal", "red_dark"); k.Ground(23f, -5.4f, 35f, 3f, "tan", 0.02f);
        k.Table("table_plain", 31f, -4.4f, 0f, false, I("Radio"), I("Donuts")); k.Put("tyres", 34f, -4f); k.Put("barrel_red", 34.2f, 1.8f); k.Coats(33.7f, -1.4f, 90f); k.Put("lounger", 24.4f, 0f, 60f); k.Put("fridge_home", 26.8f, -4.8f, 0f); k.Put("board_popcorn", 23.14f, -2f, 90f, 3f, false, 0.6f); k.Lamp(29f, 4.2f, -1f, 8f, 10f, warm, false); k.Put("kitty_black", 28.6f, -1.6f, 30f, 0f, false);

        // In front, and the green way round on the left
        k.Put("car_taxi", -8f, -24.2f, 90f); k.Put("car_navy", 14f, -24.2f, 90f); k.Put("van", 20.4f, -24f, 90f); k.Put("bench", -13f, -19.8f, 180f); k.Put("bench", 4.6f, -19.8f, 180f); k.Put("luggage_pile", 2.4f, -20.2f, 170f); k.Put("bin", -10.8f, -20f); k.Put("topiary", -20.8f, -20f); k.Put("topiary", 24.8f, -20f); k.Bush(-22.8f, -21.4f, 30f); k.Bush(27.6f, -21.8f, 0f); k.Bush(9.4f, -21f, 0f, 1f);
        k.Path("tan", 2.2f, new Vector2(-24f, -23f), new Vector2(-29f, -16f), new Vector2(-26.4f, -6f), new Vector2(-30f, 4f), new Vector2(-26.4f, 14f), new Vector2(-23.4f, 18f)); k.Bush(-25.4f, -13f, 90f); k.Bush(-31.6f, -9f, 80f); k.Bush(-23.4f, -2f, 95f); k.Bush(-27f, 8f, 20f); k.Bush(-33f, 0f, 90f); k.Bush(-27.4f, 21f, 90f); k.Put("grass_tall", -33.6f, 11f, 0f, 0f, false, 1.4f); k.Hide(-33.6f, 11f, 2.4f, 1.8f, false); k.Bush(-9f, 30.6f, 10f); k.Bush(-20f, 30f, -30f); k.Put("bench", -31.6f, -13.6f, 60f); k.Put("bench", -23.6f, 5f, 90f); k.Put("flowers", -28f, 1f, 0f, 0f, false); k.Put("flowers", -30.6f, -18f, 0f, 0f, false);
        // Control tower
        for (int i = 0; i < 2; i++) { k.Box(new Vector3(-30.4f, 5.5f, 31f), new Vector3(3.4f, 11f, 3.4f), "white", Quaternion.Euler(0f, i * 45f, 0f), true); k.Box(new Vector3(-30.4f, 11.3f, 31f), new Vector3(5f, 0.7f, 5f), "teal", Quaternion.Euler(0f, i * 45f, 0f)); k.Box(new Vector3(-30.4f, 12.8f, 31f), new Vector3(4.6f, 2.4f, 4.6f), null, Quaternion.Euler(0f, i * 45f, 0f)); k.Box(new Vector3(-30.4f, 14.1f, 31f), new Vector3(5.4f, 0.4f, 5.4f), "white", Quaternion.Euler(0f, i * 45f, 0f)); k.Box(new Vector3(-30.4f, 8.2f, 31f), new Vector3(3.5f, 0.5f, 3.5f), "red", Quaternion.Euler(0f, i * 45f, 0f)); }
        k.Box(new Vector3(-30.4f, 12.2f, 31f), new Vector3(2.6f, 1.2f, 2.6f), "charcoal"); k.Box(new Vector3(-30.4f, 16f, 31f), new Vector3(0.14f, 3.6f, 0.14f), "red"); k.Bush(-30f, 26.4f, 0f);
        foreach (float z in new[] { 16f, 27f }) { k.Put("luggage_pile", 35.4f, z - 1.4f, 84f); k.Put("crate", 35.2f, z + 1.4f, z); k.Hide(35.2f, z, 1.4f, 1.5f, false); }
        k.Bush(-16.6f, -21f, 0f); k.Bush(-4.4f, -20.8f, 0f, 1f);
        k.Fence(-35.6f, -25f, -35.6f, 37.6f, "barrier", 2.3f); k.Fence(-35.6f, 37.6f, -5f, 37.6f, "barrier", 2.3f); k.Fence(36.6f, -20f, 36.6f, 37.6f, "barrier", 2.3f); k.Fence(-5f, 28.4f, -5f, 37.6f, "barrier", 2.3f); k.Fence(28.6f, -19f, 36.6f, -19f, "barrier", 2.3f);
        foreach (Vector3 p in new[] { new Vector3(-28f, -24.6f, 0f), new Vector3(35f, -15f, -90f), new Vector3(22.4f, 11f, -90f) }) k.Put("streetlamp", p.x, p.y, p.z);
        k.Camera(-19.6f, 4.4f, -18.6f, 45f); k.Camera(-6.4f, 3.7f, 0.6f, 225f); k.Camera(-22.4f, 4.4f, 18f, 60f); k.Camera(19.6f, 3.8f, 4.6f, 225f); k.Camera(8.4f, 3.8f, -18.6f, 45f);

        // Beyond the fence: more planes, terminals and a town
        k.Put("jet_airliner", 60f, 40f, -120f, 0f, false); k.Put("jet_airliner", -52f, 52f, 100f, 0f, false); k.Tower(62f, -8f, 22f, 26f, 8f, "white", "teal", false); k.Tower(-60f, 8f, 18f, 30f, 9f, "shirt_blue", "white", false); k.Tower(-46f, -48f, 16f, 12f, 18f, "cream", "teal", false); k.Tower(-20f, -50f, 14f, 12f, 25f, "steel", "navy", false); k.Tower(6f, -48f, 20f, 12f, 14f, "white", "red_dark", false); k.Tower(34f, -50f, 16f, 12f, 21f, "tan", "teal", false); k.Hill(-70f, 120f, 60f, 16f, "grass"); k.Hill(10f, 135f, 70f, 20f, "leaf_dark"); k.Hill(90f, 120f, 60f, 15f, "grass"); k.Forest(26, 0f, 0f, 58f, 84f, -64f, 64f, "pine", "tree");
        foreach (Vector3 t in new[] { new Vector3(-33.4f, -18f, 1f), new Vector3(-33f, 5.6f, 1.2f), new Vector3(-24.6f, 28.4f, 1.1f), new Vector3(-24.6f, 1.8f, 0.8f), new Vector3(-12f, 34.6f, 1.1f) }) k.Tree("tree", t.x, t.y, t.z);
        k.Wild(411, 34, -35f, -24f, -21f, 37f, "flowers", "grass_tall"); k.Wild(412, 26, -60f, 38f, 60f, 58f, "grass_tall", "flowers");
        k.Lawn(-60f, -46f, 60f, 60f, 0.18f); k.Sky(new Rect(-40f, -36f, 82f, 78f), false, false, Weather.EKind.Breezy, Weather.EKind.Sunny, Weather.EKind.Cloudy, Weather.EKind.Rain, Weather.EKind.Fog);
        Getaway plane = k.Vehicle("prop_plane", 29f, 8.4f, 0f, new Vector3(0f, 3.4f, -7.4f), "Take off", "The little red plane is ready in front of the hangar, far right on the apron.", 0f, 2.8f, 0f, false, 17f);
        BoxCollider body = plane.GetComponent<BoxCollider>(); body.center = new Vector3(0f, 1.1f, -0.3f); body.size = new Vector3(1.6f, 2.2f, 6f);        // people can walk under the wings
        End(k, "Airport", plane, k.Point("Checkout", -0.6f, -12.8f, 0f), k.Point("Exit", -2f, -22.4f, 0f), bag, k.Area(-6f, -13f, 22f, 3f), k.Area(-13f, -6.4f, 8f, 1.6f), k.Area(-13f, 2.4f, 6f, 1.4f), k.Area(-14f, 21.8f, 8f, 1.6f), k.Area(-18.4f, 18f, 2f, 5f), k.Area(12f, -10.4f, 6f, 1.6f), k.Area(4f, -4.8f, 6f, 1.6f), k.Area(8f, 1f, 4f, 3f), k.Area(9f, 9.6f, 8f, 3f), k.Area(22.8f, 20f, 2f, 16f), k.Area(0f, 18.1f, 6f, 1.6f));
    }
}
