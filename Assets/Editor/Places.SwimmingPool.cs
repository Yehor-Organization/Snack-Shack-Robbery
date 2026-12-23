using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- Splash Lagoon, a hot summer day
    public static void SwimmingPool()
    {
        PlaceKit k = Begin("SwimmingPool", -22f, -18.6f, 40f);
        Sky("SwimmingPool", 56f, -35f, C(1f, 0.96f, 0.84f), 1.55f, C(0.60f, 0.72f, 0.80f), C(0.55f, 0.62f, 0.62f), C(0.40f, 0.42f, 0.38f), C(0.10f, 0.46f, 0.80f), C(0.42f, 0.76f, 0.92f), 0f, C(0.82f, 0.94f, 0.96f), 50f, 160f);
        k.Ground(-130f, -130f, 130f, 130f, "grass");
        k.Bounds(-31.6f, -27.4f, 31.4f, 33.6f);
        k.Road(-130f, 130f, -24f);
        k.Tiles(-60f, -20.5f, 60f, -17f, 1.2f, "grey", "steel", 0.03f); k.Tiles(-15f, -17f, -1f, -14f, 1f, "cream", "shirt_blue", 0.03f);
        Color day = C(1f, 0.96f, 0.86f), blue = C(0.70f, 0.92f, 1f), warm = C(1f, 0.66f, 0.34f);
        Hills(k, "grass", 116f);

        // Low wings along the street: changing rooms, lobby, pump room and sauna. Behind them the big glass hall with cut corners.
        const float low = 4.2f, high = 6.6f;
        k.Wall(-28f, -14f, -14f, -14f, low, "white", "shirt_blue", false, PlaceKit.Window(2f, 5f, 2.2f, 3.3f), PlaceKit.Window(8.5f, 11.5f, 2.2f, 3.3f));
        k.Wall(-14f, -14f, -2f, -14f, low, "teal", "cream", false, PlaceKit.Window(0.9f, 4f, 0.6f, 3f), PlaceKit.Door(4.8f, 7.2f, 2.8f), PlaceKit.Window(8f, 11.1f, 0.6f, 3f));
        k.Wall(-2f, -14f, 8f, -14f, low, "white", "grey", false, PlaceKit.Window(3f, 7f, 2.4f, 3.4f)); k.Wall(8f, -14f, 8f, -7f, low, "white", "grey", false, PlaceKit.Door(2.4f, 4f, 2.4f));
        k.Wall(8f, -7f, -2f, -7f, low, "wood", "grey", false, PlaceKit.Door(6.6f, 8.2f, 2.3f)); k.Wall(4f, -7f, 4f, 0f, low, "white", "wood", false);
        k.Wall(-2f, -14f, -2f, 0f, low, "wood", "cream", false, PlaceKit.Door(1.6f, 3.2f, 2.4f)); k.Wall(-14f, 0f, -14f, -14f, low, "shirt_blue", "cream", false, PlaceKit.Door(3.2f, 5f, 2.4f)); k.Wall(-28f, 0f, -28f, -14f, low, "white", "shirt_blue", false, PlaceKit.Door(9.4f, 11f, 2.4f));
        k.Wall(-28f, 0f, 4f, 0f, high, "white", "white", false, PlaceKit.Door(2f, 3.8f, 2.4f), PlaceKit.Door(10.6f, 12.4f, 2.4f), PlaceKit.Door(18.6f, 21.4f, 2.8f), PlaceKit.Door(28.6f, 30.2f, 2.3f));
        k.Wall(4f, 0f, 4f, 19f, high, "white", "white", false, PlaceKit.Window(1f, 7.6f, 0.5f, 5.2f), PlaceKit.Door(8.6f, 11.4f, 2.8f), PlaceKit.Window(12.4f, 18f, 0.5f, 5.2f));
        k.Wall(4f, 19f, -3f, 26f, high, "white", "white", false, PlaceKit.Window(1f, 8.9f, 0.5f, 5.2f)); k.Wall(-3f, 26f, -21f, 26f, high, "white", "white", false, PlaceKit.Window(1f, 7.4f, 0.5f, 5.2f), PlaceKit.Door(8.2f, 10.6f, 2.8f), PlaceKit.Window(11.4f, 17f, 0.5f, 5.2f));
        k.Wall(-21f, 26f, -28f, 19f, high, "white", "white", false, PlaceKit.Window(1f, 8.9f, 0.5f, 5.2f)); k.Wall(-28f, 19f, -28f, 0f, high, "white", "white", false, PlaceKit.Window(1f, 6.4f, 0.5f, 5.2f), PlaceKit.Door(7.4f, 9f, 2.4f), PlaceKit.Window(10f, 18f, 0.5f, 5.2f));
        k.Tiles(-27.9f, 0f, 3.9f, 25.9f, 1f, "white", "shirt_blue"); k.Tiles(-27.9f, -13.9f, -14f, 0f, 0.8f, "white", "teal"); k.Tiles(-14f, -13.9f, -2f, 0f, 1f, "cream", "shirt_blue"); k.Tiles(-2f, -13.9f, 7.9f, -7f, 2f, "grey", "tile_b"); k.Tiles(-2f, -7f, 3.9f, 0f, 0.5f, "wood", "wood_dark");
        k.Face("tile_a", new Vector3(4.2f, 0.03f, 19f), new Vector3(-3f, 0.03f, 26.2f), new Vector3(4.2f, 0.03f, 26.2f)); k.Face("tile_a", new Vector3(-28.2f, 0.03f, 19f), new Vector3(-28.2f, 0.03f, 26.2f), new Vector3(-21f, 0.03f, 26.2f));
        k.Slab(-28f, -14f, 8f, -7f, low, 0.12f, "white"); k.Slab(-28f, -7f, 4f, 0f, low, 0.12f, "white"); k.Slab(-28f, -14f, 8f, -7f, low + 0.2f, 0.1f, "teal"); k.Slab(-28f, -7f, 4f, 0f, low + 0.2f, 0.1f, "teal");
        SwimmingPoolRoof(k, high);
        k.Box(new Vector3(-8f, 5.2f, -14f), new Vector3(12.4f, 1.9f, 0.3f), "teal"); k.Put("sign_pool", -8f, -14.17f, 180f, 5.25f, false);
        for (int i = 0; i < 9; i++) { k.Box(new Vector3(-12.8f + i * 1.2f, 3.35f, -14.9f), new Vector3(1.2f, 0.08f, 1.7f), i % 2 == 0 ? "red" : "cream", Quaternion.Euler(-14f, 0f, 0f)); }

        // Pools
        SwimmingPoolBasin(k, -12.5f, 14.5f, 8.6f, 6.2f); SwimmingPoolBasin(k, -0.8f, 5.2f, 2.3f, 2.3f); SwimmingPoolBasin(k, -23.7f, 19.7f, 1.7f, 1.7f); SwimmingPoolBasin(k, 17f, 1.5f, 5.6f, 4.4f); SwimmingPoolBasin(k, 22.4f, 6.4f, 4.4f, 4f);
        k.Ground(25.8f, 4.4f, 31.2f, 74f, "white", 0.04f); k.Water(26.4f, 5f, 30.6f, 74f, 0.08f); k.Water(24.6f, 5.2f, 26.6f, 8f, 0.081f); k.Ground(-130f, 74f, 130f, 96f, "teal", 0.05f);
        for (int w = 0; w < 4; w++) for (int i = 0; i < 9; i++) { float a = (-48f + i * 12f) * Mathf.Deg2Rad, r = 3f + w * 2.1f; k.Box(new Vector3(-20.4f + Mathf.Cos(a) * r * 1.25f, 0.10f, 14.5f + Mathf.Sin(a) * r * 0.62f), new Vector3(0.14f, 0.03f, r * 0.17f), "white", Quaternion.Euler(0f, -a * Mathf.Rad2Deg * 0.7f, 0f)); }
        k.Put("pool_slide", -18f, 6f); k.Put("pool_mushroom", -0.8f, 5.2f, 0f, 0.04f);
        SwimmingPoolFloat(k, -9f, 12f, "red"); SwimmingPoolFloat(k, -6.6f, 15.6f, "mustard"); SwimmingPoolFloat(k, -13.6f, 17.6f, "orange"); SwimmingPoolFloat(k, 15f, 0.6f, "red"); SwimmingPoolFloat(k, 19.4f, 2.6f, "orange"); SwimmingPoolFloat(k, 23.4f, 8f, "mustard");
        for (int i = 0; i < 7; i++) k.Box(new Vector3(-23.7f + Mathf.Sin(i * 2.4f) * 0.9f, 0.1f, 19.7f + Mathf.Cos(i * 2.4f) * 0.9f), new Vector3(0.5f, 0.05f, 0.5f), "white", Quaternion.Euler(0f, i * 25f, 0f));

        // Lobby: tickets on the right, swimming things on the left
        k.Counter(-4.6f, -7.2f, -90f, 4f, 0.9f, 1.1f, "teal", "white", false, I("Pretzel"), I("Crisps")); k.Put("office_chair", -3.2f, -6.4f, -80f); k.Put("board_cone", -2.16f, -7.2f, -90f, 2.7f, false, 0.8f); k.LowShelf(-11.2f, -9.4f, 90f, I("Teddy"), I("Pretzel"), I("Sneakers"));
        k.Put("vending", -13.45f, -12.6f, 90f); k.Put("fridge_soda", -12f, -0.55f, 180f, 0f, true, 0.9f); k.Put("rope_post", -6.6f, -4f, 0f); k.Put("rope_post", -7.6f, -10.2f, 90f); k.Put("plant", -2.8f, -13.1f); k.Put("sofa", -4.8f, -13.2f, 0f); k.Put("plant", -3f, -0.9f, 40f); k.Put("cork_board", -13.84f, -8.4f, 90f, 2.1f, false, 0.7f); k.Put("surfboards", -12.6f, -6.4f, 90f, 0f, true, 0.9f);
        k.Lamp(-9f, 4.1f, -10f, 7f, 10f, day); k.Lamp(-7f, 4.1f, -4f, 7f, 10f, day); k.Camera(-2.4f, 3.5f, -13.5f, -40f);

        // Changing rooms: two rows of striped cabins, lockers, showers
        for (int i = 0; i < 4; i++) { k.Put(i % 2 == 0 ? "pool_cabin_red" : "pool_cabin_teal", -24.2f + i * 1.52f, -9.35f, 180f); k.Put(i % 2 == 0 ? "pool_cabin_teal" : "pool_cabin_red", -24.2f + i * 1.52f, -7.7f, 0f); }
        SwimmingPoolLockers(k, -27.2f, -13.62f, 12); k.Put("bench", -23f, -11.9f, 0f, 0f, true, 0.9f); k.Put("bench", -20.6f, -3.4f, 90f); k.Put("bench", -21.6f, -3.4f, -90f); k.Put("trolley", -14.8f, -8.6f, 20f); k.Put("bin", -22.4f, -0.6f);
        foreach (float z in new[] { -13.8f, -12.2f, -10.6f }) k.Box(new Vector3(-15f, 1.1f, z), new Vector3(2f, 2.2f, 0.1f), "teal", null, true); foreach (float z in new[] { -13f, -11.4f }) { k.Box(new Vector3(-14.25f, 1.5f, z), new Vector3(0.08f, 1.6f, 0.08f), "steel"); k.Box(new Vector3(-14.4f, 2.3f, z), new Vector3(0.4f, 0.06f, 0.3f), "steel"); k.Box(new Vector3(-14.9f, 0.05f, z), new Vector3(0.4f, 0.03f, 0.4f), "charcoal"); }
        k.Box(new Vector3(-16f, 1.3f, -13.45f), new Vector3(0.05f, 1.8f, 0.6f), "orange", null, true); k.Hide(-15f, -13f, 1.7f, 1.3f, true); k.Hide(-27.1f, -6.4f, 1.5f, 1.4f, true); k.Box(new Vector3(-26.3f, 1.3f, -6.95f), new Vector3(0.05f, 1.9f, 0.6f), "red", null, true); k.Box(new Vector3(-27.1f, 1.1f, -7.3f), new Vector3(1.7f, 2.2f, 0.1f), "teal", null, true); k.Box(new Vector3(-27.1f, 1.1f, -5.6f), new Vector3(1.7f, 2.2f, 0.1f), "teal", null, true);
        k.Coats(-18.8f, -1.5f, 30f); k.Put("sneakers", -19.9f, -3.9f, 40f, 0f, false); k.Lamp(-22f, 4.1f, -12f, 6f, 9f, blue); k.Lamp(-20f, 4.1f, -3.6f, 6f, 10f, blue);

        // Sauna: hot stones, steps of wood, and firewood to hide behind
        k.Box(new Vector3(3.45f, 0.45f, -3.6f), new Vector3(0.9f, 0.9f, 5.4f), "wood", null, true); k.Box(new Vector3(2.7f, 0.22f, -3.6f), new Vector3(0.6f, 0.44f, 5.4f), "tan", null, true); foreach (float z in new[] { -5.6f, -2f }) k.Box(new Vector3(3.5f, 0.95f, z), new Vector3(0.8f, 0.08f, 0.6f), "white"); k.Box(new Vector3(3.84f, 1.5f, -3.6f), new Vector3(0.06f, 0.7f, 5.4f), "wood_dark");
        k.Box(new Vector3(-1.45f, 0.4f, -2.6f), new Vector3(0.9f, 0.8f, 1.3f), "charcoal", null, true); for (int i = 0; i < 8; i++) k.Box(new Vector3(-1.7f + i % 3 * 0.26f, 0.86f, -3f + i / 3 * 0.36f), new Vector3(0.24f, 0.2f, 0.26f), i % 3 == 0 ? "orange" : "grey", Quaternion.Euler(20f * i, 33f * i, 15f)); k.Box(new Vector3(-0.98f, 0.9f, -2.6f), new Vector3(0.06f, 0.06f, 1.6f), "wood"); k.Box(new Vector3(-0.98f, 0.45f, -1.8f), new Vector3(0.06f, 0.9f, 0.06f), "wood");
        for (int i = 0; i < 10; i++) k.Box(new Vector3(-1.3f, 0.12f + i / 2 * 0.22f, -4.3f + i % 2 * 0.24f), new Vector3(1.2f, 0.2f, 0.22f), i % 3 == 0 ? "tan" : "wood_dark"); k.Collider(new Vector3(-1.3f, 0.6f, -4.2f), new Vector3(1.2f, 1.2f, 0.5f), Quaternion.identity); k.Hide(-1.3f, -5.4f, 1.3f, 1.5f, false); k.Lamp(0.6f, 3.2f, -3.4f, 8f, 8f, warm);

        // Pump room, with the plumber's lunch on the desk
        k.Put("pool_filter", 2.2f, -13.1f, 0f); k.Put("pool_filter", 5.4f, -13.1f, 0f); k.Put("pool_filter", 6.2f, -7.95f, 180f); k.Stand("office_desk", 3.6f, -7.6f, 180f, 0.75f, 0.62f, 0.2f, false, 1f, I("Pretzel"), I("Donuts")); k.Put("office_chair", 2.5f, -8.4f, 40f);
        k.Put("barrel_blue", -0.1f, -13.4f); k.Put("barrel_red", -0.1f, -12.75f); k.Put("barrel_blue", 0.45f, -13.1f, 0f, 0.9f, false); k.Hide(-1.2f, -13.2f, 1.2f, 1.3f, false); k.Put("pipes", 0.4f, -7.14f, 180f, 0f, false); k.Put("crate", 7.4f, -9.4f, 8f); k.Put("sign_staff", -2.14f, -11.6f, -90f, 2.95f, false, 0.7f); k.Lamp(3f, 4.1f, -10.4f, 9f, 10f, C(0.85f, 1f, 0.85f));

        // The hall: snack bar by the window, sunbeds, a tall chair for the lifeguard
        k.Counter(0.5f, 15.4f, -90f, 3.8f, 0.9f, 1.05f, "red", "white", false, I("IceCream"), I("Soda"), I("IceCream")); k.Put("fridge_ice", 3.35f, 15.4f, -90f); for (int i = 0; i < 6; i++) k.Box(new Vector3(0.5f, 2.7f, 13.65f + i * 0.7f), new Vector3(1.8f, 0.08f, 0.7f), i % 2 == 0 ? "red" : "white", Quaternion.Euler(0f, 0f, 10f)); foreach (float z in new[] { 13.4f, 17.4f }) k.Box(new Vector3(0.1f, 1.35f, z), new Vector3(0.08f, 2.7f, 0.08f), "white", null, true);
        k.Row("lounger", -26.4f, 2.4f, 90f, 4, 0f, 1.5f); k.Put("lifeguard", -23.6f, 13.6f, 90f); k.Row("lounger", -17.4f, 24.7f, 180f, 2, 1.4f, 0f); k.Row("lounger", -8.6f, 24.7f, 180f, 3, 1.4f, 0f); k.Put("plant", -11.4f, 7.2f); k.Put("plant", 3f, 1f, 30f); k.Put("plant", -3.4f, 24.6f, 60f); k.Put("plant", -27.2f, 13.4f, 0f); k.Put("plant", -4.2f, 1.1f, 70f);
        k.Coats(-12.6f, 2f, 0f); k.Coats(-1.2f, 21.4f, 30f); k.Put("bin", -5.4f, 0.7f); k.Put("bench", -22.8f, 0.6f, 0f); k.Put("surfboards", -14f, 0.35f, 0f, 0f, true, 0.9f); k.Put("cooler", -21.4f, 23f, 40f); k.Fort(-26.2f, 17f, -90f); k.Table("table_plain", -4.6f, 22.4f, -140f, true, I("Soda"), I("Pretzel"));
        k.Put("poster_cone", -11f, 0.16f, 0f, -0.2f, false); k.Put("poster_cup", -2.4f, 0.16f, 0f, -0.2f, false); k.Put("board_cone", -20.8f, 0.17f, 0f, 3.9f, false); k.Put("board_cup", -5.2f, 0.17f, 0f, 4.4f, false, 0.8f); k.Put("bunting", -8f, 4.6f, 0f, 1.6f, false); k.Put("bunting", -14f, 21.6f, 0f, 1.6f, false);
        k.Lamp(-20f, 6.4f, 10f, 12f, 15f, day, false); k.Lamp(-6f, 6.4f, 4f, 12f, 14f, day, false); k.Lamp(-8f, 6.4f, 20f, 12f, 15f, day, false); k.Camera(3.6f, 4.9f, 18.2f, 225f);

        // Outside: a beach around the lagoon and an ice cream hut
        k.Disc(16f, 0.6f, 9.4f, 7.6f, "straw", 0.012f, 0.03f); k.Path("tile_a", 2.6f, new Vector2(5f, 10f), new Vector2(10f, 11f), new Vector2(11.6f, 14f), new Vector2(12f, 20f), new Vector2(4f, 26f), new Vector2(-6f, 29.6f), new Vector2(-24f, 29.6f), new Vector2(-29.9f, 24f), new Vector2(-29.9f, -14f)); k.Path("tile_a", 2.6f, new Vector2(10f, 11f), new Vector2(8.4f, 2f), new Vector2(9.6f, -8f), new Vector2(18.3f, -10f), new Vector2(18.3f, -17f)); k.Path("tile_a", 2.4f, new Vector2(12f, 14f), new Vector2(19f, 13.6f), new Vector2(24.8f, 18f), new Vector2(24.8f, 30f));
        k.Put("tent_mustard", 15.6f, 17.6f, 0f, 0f, false, 1.35f); foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) k.Collider(new Vector3(15.6f + x * 1.96f, 1.4f, 17.6f + z * 1.96f), new Vector3(0.12f, 2.8f, 0.12f), Quaternion.identity);
        k.Counter(15.6f, 15.1f, 180f, 3.4f, 0.8f, 1.05f, "teal", "cream", false, I("IceCream"), I("Soda")); k.Counter(15.6f, 20.1f, 0f, 3.4f, 0.8f, 1.05f, "teal", "cream", false, I("Pretzel"), I("IceCream")); k.Put("ice_chest", 17.5f, 17.6f, -90f); k.Put("icecream", 15.6f, 17.6f, 20f, 4.55f, false, 4.4f); k.Lamp(15.6f, 3f, 17.6f, 5f, 7f, day, false);
        k.Row("lounger", 12f, -5.6f, 0f, 2, 1.6f, 0f); k.Put("beach_umbrella", 12.8f, -4f, 0f, 0f, false); k.Row("lounger", 19.4f, -5.2f, 0f, 3, 1.6f, 0f); k.Put("umbrella_teal", 20.2f, -3.8f, 0f, 0f, false); k.Put("umbrella_teal", 9.8f, 5.6f, 0f, 0f, false); k.Put("lounger", 10.8f, 5.6f, 70f); k.Put("beach_umbrella", 9.2f, 18f, 0f, 0f, false); k.Put("picnic", 8.2f, 16.4f, 20f); k.Put("surfboards", 26.2f, -2.4f, -110f); k.Put("cooler", 14.8f, -5.9f, 20f); k.Put("lifeguard", 25.8f, 1.4f, -70f); k.Put("giant_donut", -14f, 31.8f, 180f, 0f, true, 0.7f);
        k.Table("table_plain", 6.6f, 22.8f, -50f, true, I("IceCream"), I("Soda")); k.Table("table_plain", -5.4f, 31.8f, 180f, true, I("Pretzel"), I("IceCream")); k.Table("table_plain", 23.6f, -9.4f, -60f, true, I("IceCream"), I("Crisps")); k.Put("picnic", -20f, 32f, 0f); k.Put("beach_umbrella", 1.6f, 31.4f, 0f, 0f, false); k.Row("lounger", 0.6f, 30.8f, 180f, 2, 2f, 0f);
        k.Tree("palm", 9.6f, -2.6f, 0.9f); k.Tree("palm", 24.6f, -4.8f, 1f); k.Tree("palm", 21.8f, 12.4f, 1.05f); k.Tree("palm", 19.6f, 26f, 1f); k.Tree("palm", 5.8f, 30f, 0.9f); k.Tree("palm", 11f, 27f, 1.1f); k.Tree("palm", -30.6f, 28f, 0.9f);
        k.Bush(6f, 5.4f, 90f); k.Bush(6f, 14.6f, 90f, 1f); k.Bush(10.2f, 23.2f, 30f); k.Bush(17.4f, 11f, 10f, 0.9f); k.Bush(20.6f, 21.6f, 20f); k.Bush(23f, 26.4f, 90f); k.Bush(15f, 30.4f, 0f); k.Bush(-10f, 32f, 0f); k.Bush(-24.8f, 32.2f, 10f); k.Bush(12.6f, -9f, 0f); k.Bush(27.4f, -6.2f, 80f); k.Bush(-29f, 5f, 90f, 0.7f); k.Bush(-29f, 16.4f, 90f, 0.7f); k.Bush(-17.4f, -15.6f, 0f, 1f); k.Bush(4f, -15.4f, 0f, 1f); k.Bush(-26f, -15.6f, 0f, 1f);
        k.Put("portaloo", 6.8f, -0.8f, 90f); k.Put("dumpster", 6f, -5.8f, 0f); k.Put("bin", 10.4f, 9f); k.Put("bin", 19.6f, 11.8f); k.Put("bench", 13f, 24f, 200f);

        // The river gate: the duck waits in the canal
        k.Fence(25.6f, 11f, 25.6f, 15.8f, "barrier", 2.4f); k.Fence(25.6f, 25.2f, 25.6f, 33f, "barrier", 2.4f); k.Put("log_seat", 23.2f, 20.6f, 90f); k.Put("sign_pool", 28.5f, 33.4f, 180f, 3.4f, false, 0.55f); foreach (float x in new[] { 26.1f, 30.9f }) k.Box(new Vector3(x, 1.9f, 33.4f), new Vector3(0.22f, 3.8f, 0.22f), "white"); k.Put("lights_string", 23.4f, 17.6f, 90f, 0f, false);
        k.Fence(8.2f, -14f, 16.8f, -14f); k.Fence(19.8f, -14f, 31.2f, -14f); k.Fence(31f, -14f, 31f, 5f); foreach (float x in new[] { 16.8f, 19.8f }) k.Box(new Vector3(x, 1.4f, -14f), new Vector3(0.3f, 2.8f, 0.3f), "red", null, true); k.Box(new Vector3(18.3f, 2.9f, -14f), new Vector3(3.6f, 0.5f, 0.24f), "red"); k.Put("bunting", 18.3f, -14.2f, 0f, -0.6f, false, 1f);
        k.Ground(20.6f, -17f, 31.4f, -14.4f, "charcoal", 0.025f); k.Put("car_red", 22.2f, -16.7f, 180f); k.Put("car_cream", 25.2f, -16.6f, 2f); k.Put("car_teal", 28.6f, -16.7f, 180f); k.Put("bicycle", 0.6f, -15.2f, 80f); k.Put("bicycle", 1f, -16f, 95f); k.Put("scooter", -16.2f, -17.4f, 60f); k.Put("van", 12f, -25.6f, -90f); k.Put("bench", -11.6f, -16.6f, 180f); k.Put("bench", -4.4f, -16.6f, 180f); k.Put("mailbox", -0.4f, -17.2f, 180f); k.Put("food_truck", 7f, -18f, 180f);
        for (int i = 0; i < 6; i++) k.Put("streetlamp", -26f + i * 11f, -20f, 180f); for (int i = 0; i < 7; i++) k.Tower(-66f + i * 22f, -42f - i % 2 * 3f, 15f, 11f, 6f + i * 5 % 3 * 3f, new[] { "cream", "tan", "white", "tile_a" }[i % 4], i % 2 == 0 ? "red_dark" : "teal", false);
        k.Forest(28, 0f, 4f, 42f, 42f, -118f, 26f, "tree", "pine", "tree"); k.Forest(8, 0f, 4f, 40f, 40f, 62f, 120f, "palm", "tree", "tree");
        k.Wild(161, 46, -31f, -14f, 31f, 33f, "flowers", "flowers", "grass_tall"); k.Wild(162, 26, -56f, -36f, 56f, -28.5f, "bush", "flowers", "grass_tall"); k.Lawn(-44f, -40f, 44f, 44f);
        k.Sky(new Rect(-36f, -30f, 72f, 68f), false, false, Weather.EKind.Sunny, Weather.EKind.Breezy, Weather.EKind.Cloudy, Weather.EKind.Rain, Weather.EKind.Storm);
        Getaway duck = k.Vehicle("pool_duck", 28f, 20f, 0f, new Vector3(0f, 2.9f, -4.6f), "Paddle the duck", "Take the giant inflatable duck in the canal behind the lagoon, far right.", 0f, 0f, 0f, true, 6f);
        End(k, "SwimmingPool", duck, k.Point("Checkout", -6.2f, -7.2f, 90f), k.Point("Exit", -8f, -18.8f, 0f), null, k.Area(-8f, 1.7f, 20f, 2f), k.Area(-13f, 22.8f, 14f, 2f), k.Area(-1.6f, 12f, 2f, 7f), k.Area(-17.2f, -4.6f, 4f, 6f), k.Area(-8f, -7f, 4f, 9f), k.Area(15f, 23f, 7f, 3f), k.Area(10f, -9f, 14f, 4f), k.Area(9f, 9f, 3f, 8f), k.Area(-6f, -18.8f, 34f, 2.4f));
    }

    /// <summary>An oval pool with a white rim. Nobody can walk into it.</summary>
    private static void SwimmingPoolBasin(PlaceKit k, float x, float z, float rx, float rz)
    {
        k.Disc(x, z, rx + 0.5f, rz + 0.5f, "cream", 0.045f, 0f); k.Disc(x, z, rx, rz, "shirt_blue", 0.06f, 0f); k.Disc(x, z, rx * 0.8f, rz * 0.8f, "iris_blue", 0.07f, 0.03f); k.Disc(x, z, rx * 0.45f, rz * 0.42f, "teal", 0.08f, 0.04f);
        const int n = 7;
        for (int i = 0; i < n; i++)
        {
            float u = (i + 0.5f) / n * 2f - 1f;
            k.Collider(new Vector3(x + u * rx, 1f, z), new Vector3(rx * 2f / n, 4f, 2f * rz * Mathf.Sqrt(1f - u * u)), Quaternion.identity, 2);
        }
    }

    /// <summary>White and glass strips over the hall, cut off at the northern corners.</summary>
    private static void SwimmingPoolRoof(PlaceKit k, float y)
    {
        for (int i = 0; i < 13; i++)
        {
            float z0 = i * 2f, z1 = z0 + 2f, a = Mathf.Max(0f, z0 - 19f), b = Mathf.Max(0f, z1 - 19f);
            string color = i % 3 == 1 ? null : "white";
            Vector3 p = new Vector3(-28f + a, y, z0), q = new Vector3(-28f + b, y, z1), r = new Vector3(4f - b, y, z1), s = new Vector3(4f - a, y, z0), up = Vector3.up * 0.16f;
            k.Face(color, p + up, q + up, r + up, s + up); k.Face(color, s, r, q, p);
            k.Box(new Vector3(-12f, y - 0.2f, z0 + 0.1f), new Vector3(32f - 2f * a, 0.4f, 0.2f), "teal");
        }
        k.Collider(new Vector3(-12f, y + 0.1f, 9.5f), new Vector3(32f, 0.2f, 19f), Quaternion.identity); k.Collider(new Vector3(-12f, y + 0.1f, 22.5f), new Vector3(23f, 0.2f, 7f), Quaternion.identity);
    }

    private static void SwimmingPoolLockers(PlaceKit k, float x, float z, int count)
    {
        string[] colors = { "red", "mustard", "teal", "cream", "orange" };
        for (int i = 0; i < count; i++)
        {
            k.Box(new Vector3(x + i * 0.56f, 1f, z), new Vector3(0.55f, 2f, 0.5f), "steel");
            for (int j = 0; j < 2; j++) { k.Box(new Vector3(x + i * 0.56f, 0.54f + j * 0.94f, z + 0.25f), new Vector3(0.48f, 0.86f, 0.05f), colors[(i * 2 + j * 3) % 5]); k.Box(new Vector3(x + i * 0.56f + 0.16f, 0.54f + j * 0.94f, z + 0.29f), new Vector3(0.05f, 0.12f, 0.04f), "charcoal"); }
        }
        k.Collider(new Vector3(x + (count - 1) * 0.28f, 1f, z), new Vector3(count * 0.56f, 2f, 0.55f), Quaternion.identity);
    }

    /// <summary>A swimming ring lying on the water.</summary>
    private static void SwimmingPoolFloat(PlaceKit k, float x, float z, string color)
    {
        for (int i = 0; i < 12; i++) { float a = i * 30f; Vector3 p = new Vector3(x, 0.16f, z) + Quaternion.Euler(0f, a, 0f) * Vector3.forward * 0.46f; k.Box(p, new Vector3(0.27f, 0.2f, 0.22f), i % 3 == 0 ? "white" : color, Quaternion.Euler(0f, a, 0f)); }
    }
}
