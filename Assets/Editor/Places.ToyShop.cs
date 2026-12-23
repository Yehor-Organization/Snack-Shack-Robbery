using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- Tick Tock Toys, a snowy evening before the holidays
    public static void ToyShop()
    {
        PlaceKit k = Begin("ToyShop", 24.5f, -18.4f, -40f);
        Sky("ToyShop", 24f, 40f, C(0.74f, 0.78f, 1f), 0.5f, C(0.36f, 0.42f, 0.60f), C(0.40f, 0.42f, 0.55f), C(0.34f, 0.36f, 0.44f), C(0.10f, 0.16f, 0.38f), C(0.36f, 0.42f, 0.64f), 0.5f, C(0.66f, 0.68f, 0.82f), 32f, 125f);
        k.Ground(-130f, -130f, 130f, 130f, "white");
        k.Bounds(-31.4f, -27.4f, 31.4f, 33.4f);
        k.Road(-130f, 130f, -23.6f); k.Tiles(-60f, -20.1f, 60f, -16.8f, 1.1f, "steel", "grey", 0.03f); k.Tiles(-18f, -16.8f, 18f, -12f, 1f, "tile_a", "steel", 0.03f);
        Color candle = C(1f, 0.80f, 0.50f), cosy = C(1f, 0.90f, 0.72f), pink = C(1f, 0.66f, 0.74f), blue = C(0.60f, 0.76f, 1f);
        for (int i = 0; i < 9; i++) { float a = i * 0.698f + 0.2f; k.Hill(Mathf.Sin(a) * 108f, Mathf.Cos(a) * 108f, 36f + i % 3 * 8f, 11f + i * 5 % 7 * 1.6f, i % 3 == 1 ? "steel" : "white"); }

        // One very big room, a store on the left and the workshop behind
        const float h = 7f, low = 4.2f;
        k.Wall(-18f, -12f, 18f, -12f, h, "maroon", "cream", false, PlaceKit.Window(1.4f, 6f, 0.5f, 3.3f), PlaceKit.Window(7.2f, 11.6f, 0.5f, 3.3f), PlaceKit.Door(16f, 20f, 3f), PlaceKit.Window(24.4f, 28.8f, 0.5f, 3.3f), PlaceKit.Window(30f, 34.6f, 0.5f, 3.3f));
        k.Wall(18f, -12f, 18f, 18f, h, "maroon", "cream", false, PlaceKit.Window(3f, 9f, 0.8f, 3.6f), PlaceKit.Door(15.4f, 17f, 2.4f), PlaceKit.Window(21f, 28f, 3.8f, 5.4f));
        k.Wall(18f, 18f, -18f, 18f, h, "maroon", "cream", false, PlaceKit.Door(6.6f, 8.4f, 2.4f), PlaceKit.Door(19f, 20.8f, 2.4f), PlaceKit.Door(28.2f, 29.8f, 2.4f)); k.Wall(-18f, 18f, -18f, -12f, h, "maroon", "cream", false, PlaceKit.Door(2.4f, 4f, 2.4f), PlaceKit.Door(14.4f, 16f, 2.4f), PlaceKit.Window(21f, 27.4f, 0.8f, 3.6f));
        k.Wall(-26f, 1f, -18f, 1f, low, "leather", "wood", false, PlaceKit.Door(1.6f, 3.2f, 2.4f)); k.Wall(-18f, 18f, -26f, 18f, low, "leather", "wood", false, PlaceKit.Door(3f, 6f, 3f)); k.Wall(-26f, 18f, -26f, 1f, low, "leather", "wood", false, PlaceKit.Window(3f, 6f, 2.2f, 3.3f), PlaceKit.Window(10f, 13f, 2.2f, 3.3f));
        k.Wall(14f, 18f, 14f, 27f, low, "leather", "teal", false, PlaceKit.Window(2.4f, 6.6f, 1f, 3f)); k.Wall(14f, 27f, -4f, 27f, low, "leather", "teal", false, PlaceKit.Window(1.6f, 6f, 1f, 3f), PlaceKit.Window(8f, 12.4f, 1f, 3f)); k.Wall(-4f, 27f, -4f, 18f, low, "leather", "teal", false, PlaceKit.Door(3.4f, 5.2f, 2.4f));
        k.Slab(-18f, -12f, 18f, 18f, 6.7f, 0.12f, "navy"); k.Slab(-18f, -12f, 18f, 18f, 7.02f, 0.2f, "white"); k.Slab(-26f, 1f, -18f, 18f, 3.95f, 0.1f, "wood_dark"); k.Slab(-26f, 1f, -18f, 18f, 4.2f, 0.2f, "white"); k.Slab(-4f, 18f, 14f, 27f, 3.95f, 0.1f, "cream"); k.Slab(-4f, 18f, 14f, 27f, 4.2f, 0.2f, "white");
        for (int i = 0; i < 26; i++) { float x = -16.4f + i * 13 % 33, z = -10.6f + i * 7 % 27; k.Box(new Vector3(x, 6.62f, z), new Vector3(0.22f, 0.03f, 0.22f), "mustard", Quaternion.Euler(0f, 45f, 0f)); }
        k.Tiles(-17.9f, -11.9f, 17.9f, 17.9f, 2f, "cream", "wall"); k.Tiles(4f, 4f, 17.9f, 10.8f, 1.4f, "navy", "navy_dark", 0.026f); k.Tiles(4f, 10.8f, 17.9f, 17.9f, 1f, "cream", "lip1", 0.026f); k.Tiles(-17.9f, 5f, -4f, 17.9f, 1.2f, "grey", "steel", 0.026f); k.Ground(5f, -11.9f, 17.9f, 3f, "leaf", 0.026f); k.Ground(-17.9f, -11.9f, -6.6f, 1f, "leaf", 0.026f);
        k.Tiles(-25.9f, 1f, -18f, 17.9f, 2f, "wood", "wood_dark"); k.Tiles(-3.9f, 18f, 13.9f, 26.9f, 1f, "wood", "tan");

        // Three narrow fronts squeezed side by side, with the big clock on the middle one
        ToyShopFront(k, -18f, -6.2f, 9.4f, 3.6f, "teal", "cream"); ToyShopFront(k, 6.2f, 18f, 9.4f, 3.6f, "red", "cream"); ToyShopFront(k, -6.2f, 6.2f, 11.6f, 4.4f, "mustard", "red_dark");
        ToyShopClock(k, new Vector3(0f, 9.6f, -12.6f), 1.9f); k.Put("sign_toyshop", 0f, -12.42f, 180f, 4.6f, false); for (int i = 0; i < 20; i++) k.Box(new Vector3(-17.5f + i * 0.62f + (i > 9 ? 23.2f : 0f), 3.62f, -13f), new Vector3(0.62f, 0.08f, 1.7f), i % 2 == 0 ? "white" : i > 9 ? "red" : "teal", Quaternion.Euler(-16f, 0f, 0f));
        foreach (int s in new[] { -1, 1 }) { k.Put("toy_robot", s * 3.4f, -13.4f, 180f, 0f, true, 6f); k.Lamp(s * 4.6f, 4.2f, -15f, 10f, 10f, candle, false); k.Put("poster_yum", s * 5.1f, -12.16f, 180f, -0.4f, false); } k.Lamp(0f, 9f, -16f, 8f, 12f, candle, false);
        for (int i = 0; i < 4; i++) { float x = new[] { -14.3f, -8.6f, 8.6f, 14.3f }[i]; k.Put("teddy", x - 1.1f, -11.2f, 160f, 0.3f, false, 2.4f); k.Put(i % 2 == 0 ? "toy_robot" : "bookshelf", x + 0.6f, -11.3f, 185f, 0.3f, false, i % 2 == 0 ? 2.4f : 0.6f); k.Box(new Vector3(x, 0.15f, -11.25f), new Vector3(4.2f, 0.3f, 1.1f), i % 2 == 0 ? "red" : "teal", null, true); }

        // The clock on the floor, with the tills beside it
        k.Disc(0f, -3.4f, 3.9f, 3.9f, "red_dark", 0.032f, 0f); k.Disc(0f, -3.4f, 3.6f, 3.6f, "cream", 0.036f, 0f); k.Disc(0f, -3.4f, 2.5f, 2.5f, "wall", 0.040f, 0f); for (int i = 0; i < 12; i++) { float a = i * 30f; Vector3 p = new Vector3(0f, 0.045f, -3.4f) + Quaternion.Euler(0f, a, 0f) * Vector3.forward * 3.05f; k.Box(p, new Vector3(i % 3 == 0 ? 0.34f : 0.18f, 0.012f, 0.8f), i % 3 == 0 ? "red_dark" : "navy", Quaternion.Euler(0f, a, 0f)); }
        k.Box(new Vector3(0.62f, 0.05f, -2.7f), new Vector3(0.26f, 0.012f, 1.9f), "ink", Quaternion.Euler(0f, 42f, 0f)); k.Box(new Vector3(-0.95f, 0.056f, -2.3f), new Vector3(0.18f, 0.012f, 2.9f), "ink", Quaternion.Euler(0f, -41f, 0f)); k.Disc(0f, -3.4f, 0.24f, 0.24f, "gold", 0.068f, 0f);
        k.Counter(-4.8f, -8.6f, 90f, 3.6f, 0.9f, 1.05f, "red", "cream", false, I("Lollipop"), I("Candy")); k.Put("office_chair", -6.1f, -8.6f, 100f); k.Put("rope_post", -2.9f, -6.2f, 0f); k.Put("rope_post", 2.6f, -10.4f, 90f); k.Table("stall_counter", 3.9f, -8.6f, -90f, false, I("Lollipop"), I("Teddy")); k.Camera(-1.4f, 5.2f, -11.7f, 0f);

        // Dolls' house street: rows of houses, a road with tiny cars, and gardens to creep through
        k.Ground(-15.2f, -11.4f, -9.6f, 0.6f, "charcoal", 0.03f); k.Ground(-15.4f, -11.4f, -15f, 0.6f, "tile_a", 0.036f); k.Ground(-9.8f, -11.4f, -9.4f, 0.6f, "tile_a", 0.036f); for (int i = 0; i < 8; i++) k.Ground(-12.5f, -11f + i * 1.45f, -12.3f, -10.3f + i * 1.45f, "cream", 0.036f);
        string[] homes = { "toy_house_pink", "toy_house_blue", "toy_house_cream" }; for (int i = 0; i < 4; i++) k.Put(homes[i % 3], -16.7f, -8.9f + i * 2.8f, 90f); for (int i = 0; i < 3; i++) k.Put(homes[(i + 1) % 3], -8.1f, -7.4f + i * 2.8f, -90f);
        k.Put("car_red", -13.8f, -5.6f, 0f, 0.03f, true, 0.34f); k.Put("car_taxi", -11f, -3.2f, 180f, 0.03f, true, 0.34f); k.Put("van", -13.8f, -1.4f, 0f, 0.03f, true, 0.34f); k.Put("food_truck", -10.9f, -7.4f, 90f, 0.03f, true, 0.32f); foreach (float z in new[] { -6f, -0.4f }) k.Put("streetlamp", -9.7f, z, -90f, 0f, false, 0.45f); foreach (float z in new[] { -7.5f, -4.7f, -1.9f }) { k.Put("topiary", -15.7f, z, 0f, 0f, false, 0.5f); k.Put("flowers", -9.1f, z + 1.4f, 40f, 0.03f, false, 0.8f); }
        k.LowShelf(-12.4f, -10.3f, 0f, I("Teddy"), I("Candy"), I("Lollipop")); k.Coats(-8.4f, -9.5f, 0f); k.Hide(-7.9f, -0.4f, 1.6f, 1.1f, false); k.Put("hedge", -7.3f, -0.4f, 90f, 0f, true, 0.6f); k.Lamp(-12.4f, 6.4f, -5f, 14f, 13f, cosy); k.Camera(-17.7f, 4.8f, 0.6f, 120f);

        // The railway runs round a hill, and through a tunnel big enough for a thief
        k.Hill(11.6f, -4.6f, 2.7f, 2.5f, "leaf_dark"); k.Hill(11.6f, -4.6f, 1.3f, 2.62f, "white"); k.Collider(new Vector3(11.6f, 0.8f, -4.6f), new Vector3(3.2f, 1.6f, 3.2f), Quaternion.identity); k.Collider(new Vector3(11.6f, 0.8f, -4.6f), new Vector3(3.2f, 1.6f, 3.2f), Quaternion.Euler(0f, 45f, 0f));
        for (int i = 0; i < 44; i++) { float a = i * 360f / 44f; Quaternion q = Quaternion.Euler(0f, a, 0f); Vector3 c = new Vector3(11.6f, 0f, -4.6f), d = q * Vector3.forward; Vector3 p = c + new Vector3(d.x * 4.3f, 0.05f, d.z * 3.7f); Quaternion t = Quaternion.LookRotation(new Vector3(d.x * 3.7f, 0f, d.z * 4.3f)); k.Box(p, new Vector3(0.2f, 0.06f, 0.9f), "wood_dark", t); foreach (int s in new[] { -1, 1 }) k.Box(p + t * Vector3.forward * s * 0.31f + Vector3.up * 0.05f, new Vector3(0.62f, 0.05f, 0.05f), "steel", t); }
        k.Put("toy_train", 11.4f, -8.3f, 0f, 0.1f); foreach (int s in new[] { -1, 1 }) k.Box(new Vector3(15.9f + s * 0.95f, 0.8f, -4.6f), new Vector3(0.3f, 1.6f, 3f), "leaf_dark", null, true); k.Box(new Vector3(15.9f, 1.65f, -4.6f), new Vector3(2.4f, 0.24f, 3.1f), "leaf"); k.Collider(new Vector3(15.9f, 1.65f, -4.6f), new Vector3(2.4f, 0.24f, 3.1f), Quaternion.identity); foreach (float z in new[] { -6.16f, -3.04f }) for (int i = 0; i < 7; i++) { float a = (i * 30f) * Mathf.Deg2Rad; k.Box(new Vector3(15.9f + Mathf.Cos(a) * 1.0f, 1.02f + Mathf.Sin(a) * 0.72f, z), new Vector3(0.34f, 0.3f, 0.2f), i % 2 == 0 ? "red_dark" : "tan", Quaternion.Euler(0f, 0f, a * Mathf.Rad2Deg)); } k.Hide(15.9f, -4.6f, 1.5f, 2.8f, false);
        foreach (Vector3 p in new[] { new Vector3(9f, -4f, 0.36f), new Vector3(13.7f, -6f, 0.3f), new Vector3(13.9f, -3f, 0.34f), new Vector3(9.4f, -6f, 0.3f), new Vector3(11.4f, -1.9f, 0.3f) }) k.Put("pine", p.x, p.y, p.x * 40f, 0f, false, p.z); k.Put("signal", 7.1f, -7.6f, -60f, 0f, true, 0.5f); k.Put("sign_station", 6.05f, -4.6f, 90f, 1.4f, false, 0.4f); k.Box(new Vector3(5.8f, 0.7f, -4.6f), new Vector3(0.12f, 1.4f, 2.6f), "wood", null, true); k.Put("bench", 6.4f, -4.6f, 90f, 0f, true, 0.7f);
        k.LowShelf(7.2f, 1.2f, 0f, I("ToyRobot"), I("Radio"), I("Lollipop")); k.LowShelf(12.6f, 1.2f, 0f, I("Teddy"), I("Console")); k.Coats(16.6f, 0.8f, 0f); k.Put("board_wanted", 17.84f, -10.4f, -90f, 3f, false, 0.8f); k.Lamp(11.6f, 6.4f, -4.6f, 14f, 13f, cosy);

        // Robots: a landing pad with a giant, and shelves of small ones
        ToyShopBricks(k, 4f, 4f, 4f, 7.4f, 3); ToyShopBricks(k, 4f, 9.4f, 4f, 12.4f, 3); ToyShopBricks(k, 4f, 14.4f, 4f, 17.8f, 3); ToyShopBricks(k, 4f, 10.8f, 11.2f, 10.8f, 3); ToyShopBricks(k, 13.4f, 10.8f, 17.8f, 10.8f, 3);
        k.Disc(10.6f, 7.4f, 1.9f, 1.9f, "mustard", 0.034f, 0f); k.Disc(10.6f, 7.4f, 1.6f, 1.6f, "ink", 0.038f, 0f); k.Put("toy_robot", 10.6f, 7.4f, 180f, 0.04f, true, 7.4f); for (int i = 0; i < 8; i++) k.Box(new Vector3(10.6f + Mathf.Sin(i * 0.785f) * 1.75f, 0.08f, 7.4f + Mathf.Cos(i * 0.785f) * 1.75f), Vector3.one * 0.14f, i % 2 == 0 ? "red" : "white");
        k.LowShelf(6.3f, 8.3f, 0f, I("ToyRobot"), I("Console")); k.LowShelf(14.6f, 8.3f, 0f, I("ToyRobot"), I("Headphones"), I("Radio")); k.Stand("pedestal", 14.7f, 5.4f, -90f, 0.96f, 0.62f, 0f, false, 1f, I("ToyRobot")); k.Hide(17.1f, 9.8f, 1.3f, 1.2f, false); k.Put("barrel_blue", 17.2f, 8.6f); k.Put("arcade", 5f, 5.6f, 90f); k.Lamp(10.8f, 6.4f, 7.4f, 13f, 12f, blue);

        // Plush mountain
        foreach (Vector4 t in new[] { new Vector4(15.4f, 0f, 16f, 5f), new Vector4(17f, 0f, 14.4f, 3.6f), new Vector4(13.4f, 0f, 16.9f, 3.4f), new Vector4(16.6f, 1.7f, 16.6f, 3.4f), new Vector4(14.6f, 1.5f, 17.1f, 2.8f), new Vector4(15.8f, 1.9f, 17.1f, 3f), new Vector4(17.2f, 1.3f, 15.6f, 2.6f), new Vector4(13.9f, 0f, 15.4f, 2f), new Vector4(17.3f, 0f, 13f, 2.2f), new Vector4(12.6f, 0f, 16.2f, 1.7f) }) k.Put("teddy", t.x, t.z, 205f + (t.x * 37f) % 60f, t.y, false, t.w);
        k.Collider(new Vector3(16f, 1.4f, 16.4f), new Vector3(3.8f, 2.8f, 2.8f), Quaternion.identity); k.Collider(new Vector3(17.1f, 0.8f, 14.2f), new Vector3(1.2f, 1.6f, 1.6f), Quaternion.identity); k.Hide(12.9f, 16.2f, 1.5f, 1.9f, false); k.Put("teddy", 5.2f, 16.7f, 140f, 0f, false, 3.6f); k.Put("teddy", 6.6f, 17.1f, 170f, 0f, false, 2.6f); k.Collider(new Vector3(5.7f, 0.7f, 16.9f), new Vector3(1.7f, 1.4f, 1.1f), Quaternion.identity);
        k.LowShelf(7.6f, 12.7f, 0f, I("Teddy"), I("Marshmallows")); k.LowShelf(14.2f, 12.9f, 0f, I("Teddy"), I("Candy")); k.Put("balloons", 11.8f, 17.2f, 0f, 0f, false); k.Put("rug", 10f, 15.2f, 0f, 0.03f, false); k.Lamp(11f, 6.4f, 14.4f, 13f, 12f, pink); k.Camera(17.7f, 5.4f, 11.2f, -50f);

        // Building block castle, home of the teddy king
        ToyShopBricks(k, -17.8f, 5f, -12f, 5f, 4); ToyShopBricks(k, -8f, 5f, -4f, 5f, 4); ToyShopBricks(k, -4f, 5f, -4f, 10.6f, 4); ToyShopBricks(k, -4f, 13f, -4f, 17.8f, 4); k.Put("toy_castle", -10f, 5f, 180f, 0f, false); foreach (int s in new[] { -1, 1 }) k.Collider(new Vector3(-10f + s * 1.5f, 1.6f, 5f), new Vector3(1.05f, 3.2f, 1.05f), Quaternion.identity);
        k.Box(new Vector3(-6.2f, 0.2f, 16.2f), new Vector3(2.8f, 0.4f, 2.4f), "red_dark", null, true); k.Box(new Vector3(-6.2f, 1.7f, 17f), new Vector3(1.8f, 2.6f, 0.4f), "gold", null, true); k.Box(new Vector3(-6.2f, 0.7f, 16.4f), new Vector3(1.8f, 0.6f, 1.2f), "gold", null, true); k.Put("teddy", -6.2f, 16.3f, 200f, 0.98f, false, 4.4f); foreach (int s in new[] { -1, 0, 1 }) k.Box(new Vector3(-6.2f + s * 0.24f, 2.72f, 16.1f), new Vector3(0.14f, 0.34f, 0.14f), "mustard", Quaternion.Euler(0f, 45f, 0f)); k.Ground(-10.8f, 5.4f, -9.2f, 13.4f, "red", 0.034f);
        k.Stand("banquet", -13.4f, 9.4f, 90f, 0.79f, 3.2f, 0.36f, true, 1.05f, I("Teddy"), I("Cake"), I("Lollipop")); k.LowShelf(-6.9f, 9.2f, 90f, I("ToyRobot"), I("Teddy")); k.Stand("pedestal", -8.8f, 16.8f, 180f, 0.96f, 0.62f, 0f, false, 1f, I("Teddy")); k.Put("toy_jack", -16.6f, 6.4f, 60f, 0f, true, 0.85f); k.Coats(-14.8f, 13.4f, 0f); k.Hide(-4.9f, 14.2f, 1.2f, 1.5f, false); foreach (float x in new[] { -16.8f, -13.2f }) k.Box(new Vector3(x, 4.4f, 17.8f), new Vector3(1.1f, 3f, 0.1f), x < -15f ? "red" : "teal"); k.Lamp(-11f, 6.4f, 11.4f, 14f, 14f, candle);

        // The middle aisle
        k.Put("toy_jack", 0f, 7.6f, 180f); foreach (float t in new[] { 0f, 90f }) foreach (int s in new[] { -1, 1 }) k.Put("rope_post", t > 0f ? s * 1.35f : 0f, 7.6f + (t > 0f ? 0f : s * 1.35f), t); k.Stand("pedestal", -2.6f, 3.2f, 180f, 0.96f, 0.62f, 0f, false, 1f, I("ToyRobot")); k.Stand("pedestal", 2.4f, 1.6f, 180f, 0.96f, 0.62f, 0f, false, 1f, I("Teddy")); k.LowShelf(0.4f, 12.6f, 0f, I("ToyRobot"), I("Candy"), I("Sneakers")); k.Coats(2.2f, 16.6f, 20f); k.Put("plant", -3f, 17.3f); k.Put("bin", 3.4f, 13.2f); foreach (float z in new[] { 0.4f, 5.2f, 10.4f, 15f }) k.Put("bunting", 0f, z, 0f, 2.3f, false, 1.1f); k.Put("sign_treats", 3.8f, 13.4f, -90f, 3f, false, 0.6f); k.Put("sign_staff", -1.9f, 17.84f, 180f, 3f, false, 0.7f); k.Put("sign_staff", 10.5f, 17.84f, 180f, 3f, false, 0.7f);
        k.Lamp(0f, 6.4f, -4f, 14f, 13f, cosy); k.Lamp(0f, 6.4f, 9f, 12f, 12f, cosy);

        // Workshop, where the robots come off the belt
        k.Stand("conveyor", 1.4f, 24.2f, 0f, 0.9f, 3.6f, 0.15f, true, 1.05f, I("ToyRobot"), I("ToyRobot"), I("Radio")); k.Put("conveyor", 5.4f, 24.2f, 0f); k.Table("table_plain", 9.8f, 24.2f, 0f, true, I("Teddy"), I("Sneakers")); k.Put("mixer", 12.8f, 21.4f, -90f); k.Put("vat", 12.4f, 25.4f, 0f, 0f, true, 0.8f); k.Put("office_desk", 4f, 19f, 0f); k.Put("office_chair", 4.1f, 20f, 200f); k.Put("cork_board", 5.6f, 18.16f, 0f, 2.1f, false, 0.8f); k.Fort(-2.2f, 25.2f, 0f); k.Put("toy_windup", 6.8f, 20.6f, 60f, 0f, true, 0.6f); k.Coats(0.8f, 19.8f, 0f); foreach (Vector2 p in new[] { new Vector2(13.4f, 19.2f), new Vector2(12.6f, 18.7f) }) k.Put("barrel_red", p.x, p.y); k.Put("crate", 7.3f, 18.7f, 6f);
        k.Lamp(1f, 3.9f, 22.4f, 9f, 11f, cosy); k.Lamp(9.4f, 3.9f, 22.4f, 9f, 11f, cosy);
        // Store room
        k.LowShelf(-23.9f, 6f, 90f, I("Teddy"), I("Console"), I("ToyRobot")); k.LowShelf(-23.9f, 9.2f, 90f, I("ToyRobot"), I("Radio")); k.LowShelf(-20.6f, 12.4f, 0f, I("Teddy"), I("Sneakers")); k.Fort(-24f, 13.6f, 0f); k.Put("pallet_boxes", -19f, 8.4f, 80f); k.Put("moving_boxes", -19.2f, 6.2f, 200f); k.Put("crate", -19f, 16.9f, 12f); k.Put("trolley", -21.4f, 2.6f, 60f); k.Hide(-19f, 10.1f, 1.3f, 1.5f, false); k.Lamp(-21.6f, 3.9f, 8f, 9f, 11f, cosy); k.Lamp(-21.4f, 3.9f, 15f, 7f, 8f, cosy); k.Camera(-18.4f, 3.5f, 17.6f, 215f);

        // Snowy square on the right, with a tree and a skating pond
        k.Disc(24.4f, 12f, 4.2f, 5.4f, "steel", 0.02f, 0.06f); k.Disc(24.4f, 12f, 3.8f, 5f, "shirt_blue", 0.03f, 0.06f); k.Tree("pine", 24.6f, -4f, 1.7f); for (int i = 0; i < 40; i++) { float a = i * 2.4f, y = 1.6f + i * 0.19f, r = 2.45f * (1f - i / 44f); k.Box(new Vector3(24.6f + Mathf.Sin(a) * r, y, -4f + Mathf.Cos(a) * r), Vector3.one * 0.22f, new[] { "red", "mustard", "teal", "white" }[i % 4], Quaternion.Euler(30f, a * 50f, 0f)); } k.Lamp(24.6f, 4.4f, -7f, 12f, 11f, candle, false);
        k.Put("toy_snowman", 21f, 2.6f, 120f); k.Put("toy_snowman", 28.8f, 5f, -110f, 0f, true, 0.8f); k.Put("toy_snowman", -23.4f, -13.6f, 150f); k.Put("bench", 21.2f, -7f, 60f); k.Put("bench", 28.4f, -6.6f, -60f); k.Put("bench", 20f, 13f, 90f); k.Put("picnic", 27.6f, 20f, 20f); k.Put("log_seat", 29.6f, 11f, 90f);
        k.Path("tile_a", 2.6f, new Vector2(20.4f, -15f), new Vector2(20.4f, 4.6f), new Vector2(19.2f, 20f), new Vector2(17f, 29f), new Vector2(-24f, 29.8f)); k.Path("tile_a", 2.4f, new Vector2(-22f, -15f), new Vector2(-23f, -2f), new Vector2(-28.6f, 0f), new Vector2(-28.6f, 20f), new Vector2(-23f, 29f));
        k.Bush(20.8f, 20f, 90f); k.Bush(28.6f, 15.8f, 80f); k.Bush(28.4f, -11f, 20f); k.Bush(20.6f, 27f, 40f); k.Bush(-20.4f, -7f, 90f); k.Bush(-26.4f, -9f, 90f); k.Bush(-20.4f, -1.6f, 0f, 1f); k.Bush(-29.8f, 8.6f, 90f, 0.8f); k.Bush(-13f, 20f, 0f); k.Bush(8f, 28.6f, 0f, 1f); k.Bush(-27.6f, 20.6f, 60f, 0.9f);

        // The yard behind, with the test track for the wind-up car
        k.Ground(-31.4f, 24.6f, -5f, 27.4f, "steel", 0.018f); k.Put("container_orange", -21f, 20.6f, 0f); k.Fort(-14.6f, 23.2f, 0f); k.Put("pallet_boxes", -7f, 20f, 20f); k.Put("pallet_boxes", -16.4f, 19.4f, 70f); k.Put("dumpster", -8.8f, 19.2f, 0f); k.Hide(-5.2f, 19.4f, 1.6f, 1.6f, false); k.Tiles(-13.4f, 24.8f, -6.6f, 27.2f, 0.6f, "red", "cream", 0.03f); foreach (float x in new[] { -13.4f, -6.6f }) k.Put("tyres", x, 28.2f); k.Put("lights_string", -10f, 28.4f, 0f, 0f, false); k.Put("lights_string", -16f, 28.4f, 0f, 0f, false); k.Put("van", -2f, 30.8f, 90f); k.Lamp(-10f, 3.6f, 27f, 10f, 11f, candle, false);
        k.Fence(-31.2f, 28f, -31.2f, 33.2f); k.Fence(-31.2f, -14f, -31.2f, 24f); k.Fence(-31.2f, 33.2f, 31.2f, 33.2f); k.Fence(31.2f, -14f, 31.2f, 33.2f); k.Fence(-31.2f, -14f, -24f, -14f); k.Fence(23.4f, -14f, 31.2f, -14f);
        k.Streetlamp(-19.6f, -17.2f, 200f, candle, 20f); k.Streetlamp(20f, -17.2f, 160f, candle, 20f); k.Streetlamp(-27f, 14f, -90f, candle, 18f); k.Streetlamp(17f, 24f, 60f, candle, 18f); foreach (float x in new[] { -9f, 9f }) k.Put("bench", x, -13.6f, 180f); k.Put("bin", 6.4f, -13.4f); k.Put("mailbox", -20.6f, -18.6f, 180f); k.Put("balloons", 5.2f, -14f, 0f, 0f, false); k.Put("food_truck", -13f, -18.5f, 180f); k.Put("car_navy", 12f, -21.6f, 90f); k.Put("car_cream", -26f, -25.6f, -90f); for (int i = 0; i < 4; i++) k.Put("lights_string", -9.2f + i * 6.1f, -15.8f, 0f, 0.8f, false);
        for (int i = 0; i < 7; i++) { float x = -66f + i * 22f; k.Tower(x, -40f - i % 2 * 3f, 15f, 11f, 9f + i * 5 % 4 * 3f, new[] { "maroon", "tan", "teal", "leather", "cream" }[i % 5], "white", true); } foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 3; i++) k.Tower(s * (44f + i % 2 * 4f), -8f + i * 19f, 12f, 14f, 10f + i * 4f, new[] { "leather", "teal", "maroon" }[i], "white", true);
        k.Forest(24, 0f, 6f, 38f, 38f, -70f, 70f, "pine"); foreach (Vector2 p in new[] { new Vector2(29.4f, 26f), new Vector2(24.8f, 29f), new Vector2(-28.6f, -5f), new Vector2(-19f, 31.4f), new Vector2(6f, 31.6f) }) k.Tree("pine", p.x, p.y, 0.9f);
        k.Sky(new Rect(-36f, -32f, 72f, 70f), true, false, Weather.EKind.Snow, Weather.EKind.Cloudy, Weather.EKind.Fog, Weather.EKind.Breezy);
        Getaway car = k.Vehicle("toy_windup", -10f, 26f, -90f, new Vector3(0f, 2.6f, -3.6f), "Wind it up and go", "Take the giant wind-up car on the test track behind the shop.", 0f, 0f, 0f, false, 11f);
        End(k, "ToyShop", car, k.Point("Checkout", -3.4f, -8.6f, -90f), k.Point("Exit", -2f, -18.6f, 0f), null, k.Area(0f, -4f, 6f, 9f), k.Area(0f, 3.4f, 24f, 1f), k.Area(-12.4f, -5f, 3f, 8f), k.Area(9.6f, 15f, 6f, 1.6f), k.Area(8f, 5.4f, 6f, 1.4f), k.Area(-10f, 11f, 2f, 9f), k.Area(4f, 21.8f, 10f, 1.6f), k.Area(-21.4f, 6.6f, 1.6f, 7f), k.Area(24.6f, 4.6f, 7f, 2.4f), k.Area(0f, -18.4f, 38f, 2f), k.Area(9f, 0f, 1f, 0.6f));
    }

    /// <summary>A wall of giant building blocks along X or Z, `courses` blocks tall.</summary>
    private static void ToyShopBricks(PlaceKit k, float x0, float z0, float x1, float z1, int courses)
    {
        string[] colors = { "red", "mustard", "teal", "leaf", "navy", "orange" };
        bool alongX = Mathf.Abs(x1 - x0) > Mathf.Abs(z1 - z0);
        float length = alongX ? x1 - x0 : z1 - z0;
        int n = Mathf.Max(2, Mathf.RoundToInt(length / 1.2f));
        for (int c = 0; c < courses; c++)
            for (int i = 0; i < n + c % 2; i++)
            {
                float a = Mathf.Max(0f, (i - c % 2 * 0.5f) / n) * length, b = Mathf.Min(1f, (i + 1 - c % 2 * 0.5f) / n) * length, m = (a + b) / 2f;
                Vector3 p = new Vector3(alongX ? x0 + m : x0, 0.3f + c * 0.6f, alongX ? z0 : z0 + m);
                k.Box(p, alongX ? new Vector3(b - a - 0.02f, 0.58f, 0.6f) : new Vector3(0.6f, 0.58f, b - a - 0.02f), colors[(i * 2 + c * 3 + n) % 6]);
                if (c == courses - 1) for (int s = 0; s < 2; s++) { float o = (s - 0.5f) * 0.56f * (b - a); k.Box(p + new Vector3(alongX ? o : 0f, 0.36f, alongX ? 0f : o), new Vector3(0.3f, 0.14f, 0.3f), colors[(i * 2 + c * 3 + n) % 6]); }
            }
        Vector3 mid = new Vector3((x0 + x1) / 2f, courses * 0.3f, (z0 + z1) / 2f);
        k.Collider(mid, alongX ? new Vector3(length, courses * 0.6f, 0.6f) : new Vector3(0.6f, courses * 0.6f, length), Quaternion.identity);
    }

    /// <summary>A tall painted front with lit windows and a pointed top, standing on the shop windows.</summary>
    private static void ToyShopFront(PlaceKit k, float x0, float x1, float top, float rise, string wall, string trim)
    {
        float mid = (x0 + x1) / 2f, z = -12.3f;
        k.Box(new Vector3(mid, (top + 3.9f) / 2f, z + 0.1f), new Vector3(x1 - x0 - 0.1f, top - 3.9f, 0.4f), wall); k.Box(new Vector3(mid, 3.9f, z), new Vector3(x1 - x0, 0.24f, 0.6f), trim); k.Box(new Vector3(mid, top, z), new Vector3(x1 - x0 + 0.2f, 0.26f, 0.7f), trim);
        Vector3 l = new Vector3(x0 + 0.1f, top, z - 0.1f), t = new Vector3(mid, top + rise, z - 0.1f), r = new Vector3(x1 - 0.1f, top, z - 0.1f), back = Vector3.forward * 0.4f;
        k.Face(wall, l, t, r); k.Face(wall, r + back, t + back, l + back);
        float slope = Mathf.Atan2(rise, (x1 - x0) / 2f) * Mathf.Rad2Deg, run = Mathf.Sqrt(rise * rise + (x1 - x0) * (x1 - x0) / 4f) + 0.4f;
        foreach (int s in new[] { -1, 1 }) { k.Box(new Vector3(mid + s * (x1 - x0) / 4f, top + rise / 2f + 0.1f, z + 0.1f), new Vector3(run, 0.3f, 0.9f), trim, Quaternion.Euler(0f, 0f, -s * slope)); k.Box(new Vector3(mid + s * (x1 - x0) / 4f, top + rise / 2f + 0.3f, z + 0.1f), new Vector3(run, 0.14f, 1f), "white", Quaternion.Euler(0f, 0f, -s * slope)); }
        if (top > 10f) { foreach (int s in new[] { -1, 1 }) ToyShopPane(k, mid + s * 4.4f, 6.8f, z); ToyShopPane(k, mid, 13.2f, z); return; }
        for (int i = 0; i < 3; i++) { ToyShopPane(k, mid + (i - 1) * 3.6f, 5.4f, z); ToyShopPane(k, mid + (i - 1) * 3.6f, 7.9f, z); }
        ToyShopPane(k, mid, top + 1.2f, z);
    }

    private static void ToyShopPane(PlaceKit k, float x, float y, float z)
    {
        k.Box(new Vector3(x, y, z - 0.12f), new Vector3(1.5f, 1.8f, 0.1f), "white"); k.Box(new Vector3(x, y, z - 0.16f), new Vector3(1.24f, 1.54f, 0.08f), "mustard"); k.Box(new Vector3(x, y, z - 0.2f), new Vector3(0.09f, 1.54f, 0.06f), "white"); k.Box(new Vector3(x, y, z - 0.2f), new Vector3(1.24f, 0.09f, 0.06f), "white"); k.Box(new Vector3(x, y - 0.95f, z - 0.24f), new Vector3(1.7f, 0.14f, 0.36f), "white");
    }

    /// <summary>A round clock on the front, looking at the street.</summary>
    private static void ToyShopClock(PlaceKit k, Vector3 at, float radius)
    {
        void Plate(float r, float z, string color) { for (int i = 0; i < 32; i++) { float a = i * Mathf.PI / 16f, b = (i + 1) * Mathf.PI / 16f; Vector3 c = at + Vector3.forward * z; k.Face(color, c, c + new Vector3(Mathf.Cos(b), Mathf.Sin(b), 0f) * r, c + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * r); } }
        Plate(radius, 0f, "red_dark"); Plate(radius * 0.88f, -0.04f, "white");
        for (int i = 0; i < 12; i++) { float a = i * 30f; k.Box(at + Quaternion.Euler(0f, 0f, a) * Vector3.up * radius * 0.72f + Vector3.back * 0.07f, new Vector3(i % 3 == 0 ? 0.16f : 0.08f, 0.34f, 0.05f), "ink", Quaternion.Euler(0f, 0f, a)); }
        k.Box(at + new Vector3(-0.26f, 0.32f, -0.12f), new Vector3(0.15f, 0.95f, 0.05f), "red", Quaternion.Euler(0f, 0f, 40f)); k.Box(at + new Vector3(0.36f, 0.44f, -0.15f), new Vector3(0.11f, 1.3f, 0.05f), "ink", Quaternion.Euler(0f, 0f, -40f)); k.Box(at + Vector3.back * 0.17f, Vector3.one * 0.2f, "gold");
    }
}
