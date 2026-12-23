using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- Crumbly School: a horseshoe of classrooms round the playground
    public static void School()
    {
        PlaceKit k = Begin("School", -30f, 33.6f, 128f);
        Sky("School", 34f, -118f, C(1f, 0.93f, 0.78f), 1.35f, C(0.60f, 0.70f, 0.84f), C(0.64f, 0.62f, 0.56f), C(0.40f, 0.36f, 0.30f), C(0.20f, 0.48f, 0.82f), C(0.72f, 0.86f, 0.94f), 0f, C(0.88f, 0.92f, 0.92f), 60f, 180f);
        k.Ground(-130f, -130f, 130f, 130f, "grass"); k.Bounds(-34f, -20.6f, 34f, 37f); Hills(k, "grass", 112f);
        const float h = 3.4f, gym = 5.6f;
        Vector2 V(float x, float z) => new Vector2(x, z); Vector3 T(float x, float y, float z) => new Vector3(x, y, z);

        // Outside: the road, the bus stop, a yard of asphalt with games painted on it
        k.Road(-140f, 140f, -14f); k.Ground(-34f, -10.4f, 34f, -9f, "tile_b", 0.03f); k.Path("tile_b", 4f, V(0f, -9f), V(0f, 0f)); k.Ground(-10f, 12f, 12f, 33f, "grey", 0.012f); k.Ground(24f, 6f, 34f, 34f, "charcoal", 0.012f); k.Path("tan", 2f, V(-26.4f, -9f), V(-26.4f, 34f), V(24f, 35f));
        for (int i = 0; i < 5; i++) k.Ground(27.6f, 13f + i * 3.4f, 34f, 13.1f + i * 3.4f, "cream", 0.02f);
        k.Ground(26.6f, -9.2f, 31.4f, 6.2f, "charcoal", 0.014f);

        // The building
        k.Wall(-24f, 0f, 24f, 0f, h, "red_dark", "cream", true, PlaceKit.Window(1.4f, 4.6f, 1f, 2.7f), PlaceKit.Window(5.6f, 8.8f, 1f, 2.7f), PlaceKit.Window(11.4f, 14.6f, 1f, 2.7f), PlaceKit.Window(15.6f, 18.8f, 1f, 2.7f), PlaceKit.Door(22.2f, 25.8f, 2.7f), PlaceKit.Window(29.6f, 32.4f, 1f, 2.7f), PlaceKit.Window(33.2f, 36f, 1f, 2.7f), PlaceKit.Window(38.6f, 42f, 1f, 2.7f), PlaceKit.Window(43f, 46.4f, 1f, 2.7f));
        k.Wall(24f, 0f, 24f, 32f, h, "red_dark", "cream", true, PlaceKit.Window(2f, 6f, 1f, 2.7f), PlaceKit.Door(9.2f, 10.8f, 2.5f), PlaceKit.Window(13.6f, 17.6f, 1f, 2.7f), PlaceKit.Window(19.4f, 23.4f, 1f, 2.7f), PlaceKit.Door(28.2f, 29.8f, 2.4f));
        k.Wall(24f, 32f, 12f, 32f, h, "red_dark", "white", false, PlaceKit.Window(3f, 5.4f, 1.6f, 2.6f));
        k.Wall(12f, 32f, 12f, 12f, h, "red_dark", "cream", true, PlaceKit.Window(7f, 11.4f, 1f, 2.7f), PlaceKit.Door(13.2f, 15.2f, 2.5f));
        k.Wall(12f, 12f, -10f, 12f, h, "red_dark", "cream", true, PlaceKit.Door(2f, 4f, 2.5f), PlaceKit.Window(6f, 9.4f, 0.9f, 2.7f), PlaceKit.Window(11f, 14.4f, 0.9f, 2.7f), PlaceKit.Door(16.4f, 18.4f, 2.5f));
        k.Wall(-10f, 12f, -10f, 30f, gym, "red_dark", "tan", true, PlaceKit.Window(1.4f, 5f, 3.4f, 4.8f), PlaceKit.Door(7f, 9f, 2.6f), PlaceKit.Window(11f, 16f, 3.4f, 4.8f));
        k.Wall(-10f, 30f, -24f, 30f, gym, "red_dark", "tan", true); k.Wall(-24f, 30f, -24f, 12f, gym, "red_dark", "tan", true, PlaceKit.Door(3f, 4.8f, 2.6f), PlaceKit.Window(6.4f, 10.4f, 3.4f, 4.8f), PlaceKit.Window(11.4f, 15.4f, 3.4f, 4.8f));
        k.Wall(-24f, 12f, -24f, 0f, h, "red_dark", "cream", true, PlaceKit.Door(1.2f, 2.8f, 2.5f)); k.Wall(-10f, 12f, -24f, 12f, gym, "tan", "cream", true, PlaceKit.Door(6f, 8f, 2.5f));
        // Rooms along the corridor
        k.Wall(24f, 8f, 4f, 8f, h, "cream", "lip1", true, PlaceKit.Door(7.6f, 9.4f, 2.4f), PlaceKit.Door(17.4f, 19f, 2.4f)); k.Wall(-4f, 8f, -24f, 8f, h, "cream", "shirt_blue", true, PlaceKit.Door(1.4f, 3f, 2.4f), PlaceKit.Door(16.9f, 18.5f, 2.4f));
        k.Wall(13f, 0f, 13f, 8f, h, "lip1", "cream", true, PlaceKit.Door(1.6f, 3.2f, 2.4f)); k.Wall(4f, 0f, 4f, 8f, h, "lip1", "cream", true, PlaceKit.Window(3f, 6f, 1.1f, 2.5f)); k.Wall(-4f, 0f, -4f, 8f, h, "cream", "shirt_blue", true); k.Wall(-14f, 0f, -14f, 8f, h, "shirt_blue", "shirt_blue", true, PlaceKit.Door(1.8f, 3.4f, 2.4f));
        k.Wall(24f, 12f, 12f, 12f, h, "teal", "cream", true, PlaceKit.Door(5.6f, 8f, 2.5f)); k.Wall(24f, 26f, 12f, 26f, h, "white", "teal", true, PlaceKit.Window(2f, 7.4f, 1.05f, 2.3f), PlaceKit.Door(9.2f, 10.8f, 2.4f));

        // Floors, ceilings, flat roofs with a cream edge
        k.Tiles(-23.9f, 8f, 23.9f, 11.9f, 1f, "cream", "teal", 0.024f); k.Tiles(-4f, 0f, 4f, 8f, 1f, "cream", "teal", 0.024f); k.Tiles(-23.9f, 0.1f, -4f, 8f, 1.4f, "tan", "straw", 0.022f); k.Tiles(4f, 0.1f, 13f, 8f, 1.5f, "navy", "navy_dark", 0.022f); k.Tiles(13f, 0.1f, 23.9f, 8f, 0.9f, "white", "tile_b", 0.022f); k.Tiles(12f, 12f, 23.9f, 26f, 1f, "white", "mustard", 0.024f); k.Tiles(12f, 26f, 23.9f, 31.9f, 0.6f, "white", "tile_b", 0.024f); k.Ground(-23.9f, 12.1f, -10.1f, 29.9f, "tan", 0.022f); for (int i = 0; i < 9; i++) k.Ground(-23.9f + i * 1.6f, 12.1f, -23.15f + i * 1.6f, 29.9f, "straw", 0.024f);
        k.Slab(-24f, 0f, 24f, 12f, h, 0.12f, "white"); k.Slab(12f, 12f, 24f, 32f, h, 0.12f, "white"); k.Slab(-24f, 12f, -10f, 30f, gym, 0.12f, "cream"); k.Slab(-24.4f, -0.4f, 24.4f, 12.2f, 3.6f, 0.2f, "charcoal"); k.Slab(11.6f, 12.2f, 24.4f, 32.4f, 3.6f, 0.2f, "charcoal"); k.Slab(-24.4f, 11.6f, -9.6f, 30.4f, 5.8f, 0.22f, "teal");
        k.Box(T(0f, 3.55f, -0.3f), T(48.8f, 0.34f, 0.16f), "cream"); k.Box(T(24.3f, 3.55f, 16f), T(0.16f, 0.34f, 32.8f), "cream"); k.Box(T(-24.3f, 3.55f, 5.8f), T(0.16f, 0.34f, 12.4f), "cream"); k.Box(T(11.7f, 3.55f, 22.2f), T(0.16f, 0.34f, 20f), "cream"); k.Box(T(1f, 3.55f, 12.3f), T(21.2f, 0.34f, 0.16f), "cream"); foreach (float z in new[] { 11.6f, 30.4f }) k.Box(T(-17f, 5.75f, z), T(14.9f, 0.4f, 0.16f), "cream");
        // A little bell tower over the door
        k.Box(T(0f, 4.7f, 1.6f), T(3.4f, 2.4f, 3.4f), "red_dark"); k.Box(T(0f, 5.98f, 1.6f), T(3.7f, 0.18f, 3.7f), "cream"); foreach (int s in new[] { -1, 1 }) foreach (int t in new[] { -1, 1 }) k.Box(T(s * 1.35f, 6.9f, 1.6f + t * 1.35f), T(0.3f, 1.7f, 0.3f), "cream"); k.Gable(-2f, -0.4f, 2f, 3.6f, 7.75f, 1.7f, "teal", "cream"); k.Box(T(0f, 7f, 1.6f), T(0.7f, 0.7f, 0.7f), "gold", Quaternion.Euler(0f, 45f, 0f)); k.Box(T(0f, 6.62f, 1.6f), T(0.95f, 0.14f, 0.95f), "gold", Quaternion.Euler(0f, 45f, 0f));
        k.Put("sign_school", 0f, -0.42f, 180f, 4.25f, false); k.Box(T(0f, 2.95f, -1f), T(5f, 0.16f, 2f), "teal"); foreach (int s in new[] { -1, 1 }) k.Box(T(s * 2.3f, 1.45f, -1.8f), T(0.16f, 2.9f, 0.16f), "cream", null, true);

        // Corridor: lockers all the way down
        foreach (float x in new[] { 8.2f, 9.9f, 11.6f, 13.3f, 17.6f, 19.3f, 21.0f, -8.6f, -10.3f, -12.0f, -13.7f, -15.4f, -17.1f, -18.8f }) k.Put("lockers", x, 8.4f, 0f);
        k.Put("bench", 4.2f, 11.4f, 180f); k.Put("water_cooler", -7.6f, 11.6f, 180f); k.Put("bin", 6.6f, 11.5f); k.Put("cork_board", -12.6f, 11.86f, 180f, 1.7f, false); k.Put("cork_board", 21f, 11.86f, 180f, 1.7f, false); k.Put("poster_banana", 12.9f, 11.86f, 180f, -0.6f, false); k.Coats(-21.4f, 10.9f, 90f);
        k.Stand("pedestal", -0.6f, 11.3f, 180f, 0.96f, 0.62f, 0f, false, 1f, I("Trophy")); k.Put("backpack", 1.4f, 11.5f, 160f); k.Put("backpack", -14.9f, 11.4f, 200f); k.Put("plant", -3.2f, 0.9f, 0f); k.Put("plant", 3.2f, 0.9f, 0f); k.Put("sofa", -3.2f, 4.6f, 90f);

        // Class 1 is empty: sums on the board, six desks, one teacher's banana
        k.Put("blackboard", -23.84f, 3.6f, 90f, 1.7f, false); k.Stand("office_desk", -21.7f, 3.6f, 90f, 0.75f, 0.62f, 0.2f, false, 1f, I("Banana"));
        foreach (float x in new[] { -18.9f, -16.4f }) foreach (float z in new[] { 1.3f, 3.6f, 5.9f }) k.Put("school_desk", x, z, -90f); k.Put("globe_floor", -23f, 7.2f, 40f); k.Put("bookshelf", -23.75f, 0.95f, 90f, 0f, true, 0.7f);
        // Class 2 has a birthday
        k.Put("blackboard", -4.16f, 4f, -90f, 1.7f, false); k.Table("table_plain", -8.6f, 3.4f, 0f, true, I("Cupcake"), I("Soda")); k.Put("balloons", -4.6f, 7.2f, 0f, 0f, false); k.Put("balloons", -13.2f, 7.2f, 60f, 0f, false); k.Put("bunting", -8.8f, 7.6f, 0f, 0f, false); foreach (float x in new[] { -12.4f, -10.6f }) k.Put("school_desk", x, 0.95f, 0f); k.Put("teddy", -10.6f, 0.4f, 0f, 0.45f, false); k.Put("school_desk", -13.1f, 5.2f, 90f); k.Coats(-5.5f, 1.4f, 90f);
        // Staff room: sofas and secrets
        k.Put("sofa", 9.6f, 0.95f, 0f); k.Put("coffee_table", 9.6f, 2.7f, 0f); k.Counter(4.75f, 1.8f, 90f, 2.6f, 0.8f, 0.92f, "maroon", "wood", false, I("Cupcake"), I("Cookies")); k.Put("copier", 12.2f, 6.9f, 180f); k.Put("cork_board", 8.8f, 7.86f, 180f, 1.7f, false); k.Coats(11.6f, 5.0f, 0f); k.Put("water_cooler", 7.4f, 7.5f, 180f); k.Put("staff_sign", 5.8f, 8.16f, 0f, 2.75f, false, 0.6f);
        // Science room: a volcano, planets on strings
        k.Counter(18f, 4.0f, 0f, 4.4f, 1f, 0.92f, "teal", "white", true, I("ToyRobot"), I("Banana"), I("Candy")); k.Put("wardrobe", 23.5f, 1.2f, -90f); k.Put("bookshelf", 23.75f, 6.9f, -90f, 0f, true, 0.9f); k.Counter(20.4f, 7.4f, 180f, 3.4f, 0.8f, 0.92f, "teal", "white", false); for (int i = 0; i < 5; i++) k.Box(T(20.4f, 0.98f + i * 0.12f, 7.45f), T(0.9f - i * 0.16f, 0.13f, 0.66f - i * 0.11f), i < 4 ? "wood_dark" : "orange", Quaternion.Euler(0f, i * 14f, 0f)); k.Put("plant", 15f, 0.9f, 0f, 0f, true, 0.8f);
        string[] planets = { "mustard", "orange", "shirt_blue", "red", "tan", "teal" }; for (int i = 0; i < 6; i++) { Vector3 p = T(14.6f + i * 1.5f, 2.5f + i % 2 * 0.25f, 2f + i * 7 % 5 * 0.5f); float s = 0.3f + i * 5 % 4 * 0.09f; k.Box(p, Vector3.one * s, planets[i], Quaternion.Euler(35f, i * 40f, 45f)); k.Box(p, Vector3.one * s, planets[i], Quaternion.Euler(0f, i * 40f + 20f, 0f)); k.Box(p + Vector3.up * (3.3f - p.y) / 2f, T(0.015f, 3.3f - p.y, 0.015f), "ink"); }

        // Gym: a full court, a mat tent, a vaulting horse and something in a bag
        foreach (float z in new[] { 14.2f, 28.4f }) k.Ground(-22.6f, z, -11.4f, z + 0.1f, "red", 0.028f); foreach (float x in new[] { -22.6f, -11.5f }) k.Ground(x, 14.2f, x + 0.1f, 28.5f, "red", 0.028f); k.Ground(-22.6f, 21.3f, -11.4f, 21.4f, "red", 0.028f); k.Disc(-17f, 21.35f, 1.8f, 1.8f, "red", 0.026f, 0f); k.Disc(-17f, 21.35f, 1.68f, 1.68f, "tan", 0.027f, 0f);
        k.Put("hoop_stand", -20.6f, 13.6f, 0f); k.Put("hoop_stand", -17f, 28.6f, 180f);
        foreach (int s in new[] { -1, 1 }) { k.Box(T(-12.5f + s * 0.75f, 0.85f, 25.4f), T(0.16f, 2.1f, 2.4f), s < 0 ? "shirt_blue" : "red", Quaternion.Euler(0f, 0f, s * 34f)); k.Collider(T(-12.5f + s * 1.0f, 0.5f, 25.4f), T(0.5f, 1f, 2.4f), Quaternion.identity); } k.Hide(-12.5f, 25.4f, 1.3f, 2.4f, false);
        for (int i = 0; i < 4; i++) k.Box(T(-22.4f, 0.12f + i * 0.2f, 18.4f), T(1.5f, 0.18f, 2.6f), i % 2 == 0 ? "shirt_blue" : "navy", Quaternion.Euler(0f, i * 3f, 0f), i == 1); k.Collider(T(-22.4f, 0.42f, 18.4f), T(1.5f, 0.84f, 2.6f), Quaternion.identity);
        for (int i = 0; i < 4; i++) k.Box(T(-13.6f, 0.17f + i * 0.3f, 19.6f), T(0.95f - i * 0.1f, 0.28f, 1.9f - i * 0.08f), i == 3 ? "leather" : "tan"); k.Collider(T(-13.6f, 0.65f, 19.6f), T(0.95f, 1.3f, 1.9f), Quaternion.identity); k.Table("table_plain", -20.4f, 24.2f, 90f, true, I("Banana"), I("Soda"), I("Cupcake")); k.Put("bench", -12f, 12.75f, 0f); k.Put("vending", -22.8f, 29.4f, 180f); k.Coats(-13f, 28.6f, 90f); foreach (float x in new[] { -21.6f, -19.8f }) k.Box(T(x, 3.6f, 21.3f), T(0.09f, 3.8f, 0.09f), "straw");

        // Canteen: queue, long tables, today's cupcakes
        k.Counter(19.3f, 25.2f, 180f, 6f, 0.95f, 0.95f, "teal", "steel", false, I("Cupcake"), I("Banana"), I("Pizza")); k.Put("price_sign", 15.6f, 24.4f, 180f); foreach (float x in new[] { 15.6f, 20.4f }) foreach (float z in new[] { 15.6f, 20.0f }) { if (x > 20f && z > 18f) k.Stand("picnic", x, z, 90f, 0.76f, 1.6f, 0.2f, true, 1.1f, I("Banana"), I("Crisps")); else k.Put("picnic", x, z, 90f); }
        k.Put("trolley", 23.2f, 22.6f, 0f); k.Put("bin", 12.8f, 21.6f); k.Put("vending", 23.4f, 13.2f, -90f); k.Fort(22.0f, 18.0f, 90f); k.Put("bunting", 18f, 22.6f, 0f, 0f, false); k.Put("cork_board", 14.2f, 12.14f, 0f, 1.7f, false);
        k.Put("kitchen", 14.2f, 31.5f, 180f); k.Put("kitchen", 17.4f, 31.5f, 180f); k.Put("fridge", 21.4f, 31.4f, 180f); k.Counter(18.2f, 28.7f, 0f, 3.4f, 1f, 0.92f, "steel", "white", true, I("Cupcake"), I("Cheese"), I("Banana")); k.Put("stock_bags", 22.4f, 26.6f, 0f); k.Put("mixer", 12.8f, 29.4f, 90f, 0f, true, 0.8f);

        // Playground
        k.Put("play_slide", -5.6f, 18.4f, 20f); k.Put("hoop_stand", 1.4f, 32f, 180f); k.Disc(1.4f, 28.4f, 2.6f, 2.6f, "teal", 0.018f, 0f); k.Disc(1.4f, 28.4f, 2.4f, 2.4f, "grey", 0.019f, 0f); k.Disc(7.4f, 27.8f, 2.4f, 2f, "straw", 0.03f, 0.03f); for (int i = 0; i < 10; i++) { float a = i * 36f * Mathf.Deg2Rad; k.Box(T(7.4f + Mathf.Cos(a) * 2.45f, 0.1f, 27.8f + Mathf.Sin(a) * 2.05f), T(0.3f, 0.2f, 1.4f), "wood", Quaternion.Euler(0f, -i * 36f, 0f)); }
        for (int i = 0; i < 8; i++) { bool two = i == 3 || i == 5; foreach (float x in two ? new[] { 4.1f, 5.1f } : new[] { 4.6f }) k.Ground(x - 0.44f, 14.2f + i * 0.95f, x + 0.44f, 15.1f + i * 0.95f, new[] { "red", "mustard", "teal", "shirt_blue" }[i % 4], 0.018f); }
        k.Stand("picnic", 0.6f, 21.4f, 25f, 0.76f, 1.6f, 0.2f, true, 1.1f, I("Banana"), I("Lemonade"), I("Cookies")); k.Put("bench", 10.9f, 22f, -90f); k.Put("bicycle", 10.8f, 14.8f, 4f); k.Put("bicycle", 10.0f, 14.9f, -3f); k.Bush(-7.8f, 26.4f, 90f); k.Bush(9.6f, 32.2f, 0f); k.Bush(-1.2f, 14.6f, 0f, 1f); k.Tree("tree", -3.6f, 28.2f, 1f); k.Box(T(-3.6f, 0.2f, 28.2f), T(1.8f, 0.4f, 1.8f), "wood");

        // Around the school: vegetable garden, car park, front lawn, flag
        for (int i = 0; i < 4; i++) { k.Ground(-32.6f, 3f + i * 4.2f, -28.6f, 5.4f + i * 4.2f, "soil", 0.02f); for (int j = 0; j < 4; j++) k.Put(i % 2 == 0 ? "pumpkin" : "flowers", -32.1f + j * 1.05f, 4.2f + i * 4.2f, j * 70f, 0f, false, i % 2 == 0 ? 1.2f : 1f); } k.Put("scarecrow", -31.8f, 21.8f, 110f); k.Bush(-29.4f, 24.6f, 20f); k.Bush(-31.6f, -5.4f, 0f); k.Bush(-22f, 34f, 0f);
        k.Put("car_teal", 31f, 18.2f, 90f); k.Put("car_cream", 31f, 25f, -90f); k.Put("car_red", 31f, 28.4f, 92f); k.Put("dumpster", 25.4f, 25.2f, 90f); k.Put("crate", 25f, 31.6f, 10f); k.Bush(26.0f, 3.6f, 90f, 1f); k.Bush(26.2f, 21.6f, 90f, 1f); k.Bush(32.2f, 11.4f, 90f); k.Bush(20f, 34.6f, 0f, 1f);
        foreach (float x in new[] { -20f, -11f, 11f, 20f }) k.Bush(x, -1.9f, 0f, 1f); foreach (float x in new[] { -15.5f, -6f, 6f, 15.5f }) k.Put("flowers", x, -1.4f, x * 9f, 0f, false); k.Box(T(6.4f, 4.4f, -5.6f), T(0.14f, 8.8f, 0.14f), "white", null, true); k.Box(T(7.5f, 7.9f, -5.6f), T(2.1f, 1.2f, 0.05f), "teal"); k.Put("golden_donut", 7.5f, -5.63f, 180f, 7.6f, false, 1.2f);
        k.Tree("tree", -18f, -6f, 1.2f); k.Tree("tree", 17f, -6.2f, 1.1f); k.Tree("tree", -31.4f, 0f, 1f); k.Tree("tree", -6.4f, 34.8f, 0.9f); k.Tree("tree", 32.2f, 35f, 1f); k.Put("bench", -4.4f, -6.4f, 90f); k.Put("bin", -4.4f, -4.9f); foreach (float x in new[] { -25f, -11f, 2f, 15f, 28f }) k.Bush(x, -19f, 0f, 1f); k.Bush(-31.8f, 13.6f, 90f, 0.9f); k.Bush(27.4f, 33.6f, 0f, 1f); k.Bush(28.8f, -7.4f, 0f, 1f); foreach (float x in new[] { -13f, 13f }) k.Put("streetlamp", x, -9.2f, 180f);
        k.Fence(-33.4f, -8.2f, -4f, -8.2f, "hedge", 2.7f); k.Fence(4f, -8.2f, 25.4f, -8.2f, "hedge", 2.7f); k.Fence(-33.4f, -8.2f, -33.4f, 36.4f); k.Fence(33.6f, 6f, 33.6f, 36.4f); k.Fence(-33.4f, 36.4f, 33.6f, 36.4f);

        // Light, eyes and the neighbourhood
        Color day = C(1f, 0.95f, 0.84f); foreach (float x in new[] { -19f, -9f, 0f, 9f, 19f }) k.Lamp(x, 3.25f, 10f, 5f, 8f, day); foreach (float x in new[] { -19f, -9f, 8.5f, 18.5f }) k.Lamp(x, 3.25f, 4f, 5f, 8f, day); foreach (float z in new[] { 16f, 22f }) k.Lamp(18f, 3.25f, z, 6f, 9f, day); k.Lamp(18f, 3.25f, 29f, 5f, 8f, day); foreach (float z in new[] { 17f, 25f }) k.Lamp(-17f, 5.45f, z, 9f, 12f, day);
        k.Camera(23.6f, 3.0f, 11.6f, 245f); k.Camera(12.4f, 3.0f, 25.6f, 140f);
        for (int i = 0; i < 7; i++) { float x = -72f + i * 24f; k.Box(T(x, 2.2f, -31f), T(13f, 4.4f, 9f), new[] { "cream", "mustard", "shirt_blue", "lip1" }[i % 4]); k.Gable(x - 6.5f, -35.5f, x + 6.5f, -26.5f, 4.4f, 3f, new[] { "maroon", "navy", "teal" }[i % 3], "cream"); foreach (float s in new[] { -3.6f, 3.6f }) k.Box(T(x + s, 2.4f, -26.45f), T(1.9f, 1.4f, 0.1f), "iris_blue"); k.Box(T(x, 1.2f, -26.45f), T(1.2f, 2.4f, 0.12f), "wood_dark"); }
        k.Forest(30, 0f, 12f, 44f, 38f, -110f, 110f, "tree", "tree", "pine"); k.Wild(251, 40, -33f, -8f, 33f, 36f, "flowers", "grass_tall"); k.Wild(252, 16, -50f, -26f, 50f, -21f, "flowers", "bush");
        k.Lawn(-48f, -22f, 48f, 50f, 0.15f); k.Sky(new Rect(-40f, -24f, 80f, 68f), false, false, Weather.EKind.Sunny, Weather.EKind.Breezy, Weather.EKind.Cloudy, Weather.EKind.Rain, Weather.EKind.Snow);
        Getaway bus = k.Vehicle("school_bus", 7f, -12.6f, 90f, new Vector3(0f, 3.5f, -7.4f), "Drive the bus", "Borrow the yellow school bus waiting at the front gate.", 0f, 0f, 0f, false, 12f);
        End(k, "School", bus, k.Point("Checkout", 19.3f, 23.4f, 0f), k.Point("Exit", 0f, -8.6f, 0f), null, k.Area(18f, 18f, 9f, 9f), k.Area(0f, 10f, 40f, 2f), k.Area(1.4f, 24f, 14f, 13f), k.Area(-17f, 21f, 9f, 10f), k.Area(-9f, 5.6f, 6f, 2f), k.Area(0f, 4f, 5f, 6f), k.Area(8.4f, 5f, 3f, 3f));
    }
}
