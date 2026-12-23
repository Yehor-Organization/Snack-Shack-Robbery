using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- the roadside diner, at sunset
    public static void Diner()
    {
        PlaceKit k = Begin("Diner", -19f, -20f, 40f);
        Sky("Diner", 11f, 62f, C(1f, 0.60f, 0.34f), 1.05f, C(0.42f, 0.38f, 0.52f), C(0.54f, 0.40f, 0.38f), C(0.34f, 0.26f, 0.22f), C(0.16f, 0.18f, 0.42f), C(0.78f, 0.42f, 0.42f), 0.15f, C(1f, 0.62f, 0.36f), 50f, 165f);
        k.Ground(-160f, -160f, 160f, 160f, "tan");
        k.Bounds(-35f, -30f, 33f, 27f);
        k.Road(-160f, 160f, -26f);
        k.Ground(-22f, -21f, 17f, -2.4f, "charcoal", 0.012f); k.Ground(-9f, -22.6f, -3f, -21f, "charcoal", 0.013f); k.Ground(9f, -22.6f, 15f, -21f, "charcoal", 0.013f);
        k.Tiles(-13.6f, -2.4f, 13.6f, 3.2f, 0.8f, "tile_a", "red_dark", 0.024f);
        k.Path("soil", 2.4f, new Vector2(-24f, 13f), new Vector2(-14f, 17f), new Vector2(0f, 17.4f), new Vector2(13f, 16.4f), new Vector2(17f, 8f), new Vector2(17f, -3f));

        // The landscape: mesas, cacti, telegraph poles, and a long train going nowhere
        void Mesa(float x, float z, float size, float height, float turn)
        {
            Quaternion q = Quaternion.Euler(0f, turn, 0f); string[] layers = { "leather", "orange", "maroon", "orange" };
            for (int i = 0; i < 4; i++) k.Box(new Vector3(x, height * (0.125f + i * 0.25f), z), new Vector3(size * (1f - i * 0.09f), height * 0.25f, size * 0.62f * (1f - i * 0.12f)), layers[i], q * Quaternion.Euler(0f, i * 4f, 0f));
            k.Hill(x, z, size * 1.05f, height * 0.42f, "leather");
        }
        Mesa(-78f, 84f, 40f, 30f, 15f); Mesa(-20f, 118f, 34f, 22f, -10f); Mesa(52f, 100f, 46f, 34f, 25f); Mesa(108f, 40f, 30f, 26f, 70f); Mesa(-112f, 14f, 32f, 24f, 80f); Mesa(70f, -92f, 38f, 20f, 10f); Mesa(-60f, -104f, 44f, 28f, -20f);
        foreach (Vector3 hill in new[] { new Vector3(-62f, 40f, 24f), new Vector3(66f, 34f, 26f), new Vector3(10f, 78f, 30f), new Vector3(-30f, -74f, 28f), new Vector3(34f, -70f, 24f) }) k.Hill(hill.x, hill.y, hill.z, 5f + hill.z % 5f, "straw");
        void Cactus(float x, float z, float size, float turn)
        {
            Quaternion q = Quaternion.Euler(0f, turn, 0f); Vector3 P(float a, float b) => new Vector3(x, 0f, z) + q * new Vector3(a, b, 0f) * size;
            void Limb(Vector3 c, float w, float tall) { k.Box(c, new Vector3(w, tall, w) * size, "leaf_dark", q); k.Box(c, new Vector3(w * 1.12f, tall * 0.97f, w * 0.34f) * size, "leaf", q); k.Box(c, new Vector3(w * 0.34f, tall * 0.97f, w * 1.12f) * size, "leaf", q); }
            Limb(P(0f, 1.5f), 0.42f, 3f); Limb(P(-0.75f, 1.75f), 0.28f, 1.3f); Limb(P(0.72f, 2.1f), 0.28f, 1.4f); k.Box(P(-0.45f, 1.25f), new Vector3(0.75f, 0.26f, 0.26f) * size, "leaf_dark", q); k.Box(P(0.45f, 1.55f), new Vector3(0.75f, 0.26f, 0.26f) * size, "leaf_dark", q);
            k.Box(P(0f, 3.04f), new Vector3(0.2f, 0.12f, 0.2f) * size, "red", q); k.Collider(P(0f, 1.5f), new Vector3(0.5f, 3f, 0.5f) * size, q);
        }
        foreach (Vector4 c in new[] { new Vector4(-31f, -18f, 1.2f, 20f), new Vector4(20f, -12f, 1.1f, 60f), new Vector4(29f, -14f, 1.4f, 10f), new Vector4(-17f, 19f, 1.3f, 0f), new Vector4(8f, 23f, 1.1f, 40f), new Vector4(28f, 20f, 1.5f, 90f), new Vector4(-28f, 22f, 1.2f, 70f), new Vector4(-18.5f, 5f, 0.9f, 30f), new Vector4(-42f, -10f, 1.6f, 15f), new Vector4(42f, 6f, 1.7f, 50f), new Vector4(-46f, 24f, 1.5f, 0f), new Vector4(38f, 30f, 1.8f, 70f), new Vector4(-12f, 34f, 1.6f, 25f), new Vector4(-24f, -38f, 1.7f, 45f), new Vector4(14f, -40f, 1.5f, 5f), new Vector4(48f, -36f, 1.9f, 80f) }) Cactus(c.x, c.y, c.z, c.w);
        for (int i = 0; i < 9; i++)
        {
            float x = -96f + i * 24f; k.Box(new Vector3(x, 3.8f, -33f), new Vector3(0.26f, 7.6f, 0.26f), "wood_dark"); k.Box(new Vector3(x, 7f, -33f), new Vector3(0.16f, 0.16f, 2.4f), "wood_dark");
            foreach (int s in new[] { -1, 1 }) k.Box(new Vector3(x + 12f, 7f, -33f + s), new Vector3(24f, 0.03f, 0.03f), "ink");
        }
        for (int i = 0; i < 16; i++) k.Put("rails", -75f + i * 10f, 44f, 0f, 0f, false);
        k.Put("locomotive", 24f, 44f, 0f, 0.3f, false); for (int i = 0; i < 4; i++) k.Put("boxcar", 14f - i * 10.4f, 44f, 0f, 0.3f, false);
        for (int i = 0; i < 34; i++) { float a = i * 2.4f, r = 37f + i * 7 % 23, s = 0.5f + i % 4 * 0.45f; k.Box(new Vector3(Mathf.Sin(a) * r, s * 0.25f, Mathf.Cos(a) * r - 1f), new Vector3(s * 1.5f, s, s), i % 2 == 0 ? "leather" : "card_dark", Quaternion.Euler(i * 17f % 30f, i * 50f, i * 11f % 24f)); }
        k.Box(new Vector3(26f, 5.8f, -37.4f), new Vector3(9.4f, 5.6f, 0.2f), "wood_dark"); k.Put("board_donut", 26f, -37.2f, 0f, 5.8f, false, 2.9f); foreach (float x in new[] { 22.6f, 29.4f }) k.Box(new Vector3(x, 1.6f, -37.5f), new Vector3(0.35f, 3.2f, 0.35f), "wood_dark");

        // The diner: glass front with cut-off corners, kitchen, store room and toilets behind
        const float h = 4.4f;
        k.Wall(-10f, 0f, 10f, 0f, h, "steel", "cream", true, PlaceKit.Window(0.5f, 8.3f, 0.7f, 2.9f), PlaceKit.Door(8.9f, 11.1f, 2.6f), PlaceKit.Window(11.7f, 19.5f, 0.7f, 2.9f));
        k.Wall(10f, 0f, 13f, 3f, h, "steel", "cream", true, PlaceKit.Window(0.4f, 3.84f, 0.7f, 2.9f));
        k.Wall(13f, 3f, 13f, 13.5f, h, "steel", "cream", true, PlaceKit.Window(0.6f, 3.4f, 0.7f, 2.9f), PlaceKit.Window(6f, 7.4f, 2f, 2.7f));
        k.Wall(13f, 13.5f, -13f, 13.5f, h, "cream", "wall", false, PlaceKit.Door(7.2f, 8.8f, 2.4f), PlaceKit.Window(13.2f, 15.8f, 1.8f, 2.7f), PlaceKit.Door(20.4f, 22f, 2.4f));
        k.Wall(-13f, 13.5f, -13f, 3f, h, "steel", "cream", true, PlaceKit.Window(7.1f, 9.9f, 0.7f, 2.9f));
        k.Wall(-13f, 3f, -10f, 0f, h, "steel", "cream", true, PlaceKit.Window(0.4f, 3.84f, 0.7f, 2.9f));
        k.Wall(-13f, 7.5f, 13f, 7.5f, 3.2f, "teal", "wall", false, PlaceKit.Door(3.4f, 5f, 2.4f), PlaceKit.Door(7.5f, 12f, 2.3f), PlaceKit.Door(19f, 20.6f, 2.4f), PlaceKit.Door(22.6f, 24.2f, 2.4f));
        k.Wall(3f, 13.5f, 3f, 7.5f, 3.2f, "wall", "wall", false, PlaceKit.Door(2.6f, 4.2f, 2.4f)); k.Wall(8f, 13.5f, 8f, 7.5f, 3.2f, "white", "wall", false, PlaceKit.Door(0.4f, 1.9f, 2.3f));
        k.Tiles(-12.9f, 3.2f, 12.9f, 7.4f, 0.8f, "tile_a", "red_dark", 0.024f); k.Tiles(-12.9f, 7.4f, 2.9f, 13.4f, 0.75f, "white", "tile_b", 0.026f); k.Tiles(2.9f, 7.4f, 8f, 13.4f, 1.2f, "grey", "tile_b", 0.026f); k.Tiles(8f, 7.4f, 12.9f, 13.4f, 0.5f, "white", "teal", 0.026f);
        k.Slab(-13f, 0f, 13f, 13.5f, 3.2f, 0.1f, "cream"); k.Slab(-13.4f, -0.8f, 13.4f, 13.8f, 4.45f, 0.18f, "steel");
        k.Box(new Vector3(0f, 4.55f, -0.85f), new Vector3(27f, 0.34f, 0.14f), "red"); k.Box(new Vector3(0f, 3.35f, -0.18f), new Vector3(20f, 0.12f, 0.12f), "red"); k.Box(new Vector3(0f, 3.6f, -0.18f), new Vector3(20f, 0.08f, 0.1f), "mustard");
        k.Put("sign_diner", 0f, -0.75f, 180f, 5.3f, false); foreach (float x in new[] { -3f, 3f }) k.Box(new Vector3(x, 5f, -0.5f), new Vector3(0.12f, 0.9f, 0.12f), "charcoal");
        k.Box(new Vector3(9.4f, 5.6f, 11f), new Vector3(1.2f, 2f, 1.2f), "steel"); k.Box(new Vector3(-7f, 5.3f, 11.4f), new Vector3(1.8f, 1.4f, 1.4f), "grey"); k.Put("burger", -9.6f, 3.4f, 20f, 4.62f, false, 13f);
        foreach (float x in new[] { -8.4f, 0f, 8.4f }) k.Lamp(x, 3.15f, 3.6f, 6f, 9f, C(1f, 0.82f, 0.56f)); foreach (float x in new[] { -9f, -1.6f }) k.Lamp(x, 3.15f, 10.6f, 6f, 8f, C(1f, 0.96f, 0.86f)); k.Lamp(5.5f, 3.15f, 10.6f, 4f, 7f, C(1f, 0.85f, 0.62f)); k.Lamp(10.4f, 3.15f, 10.6f, 4f, 7f, C(0.85f, 0.95f, 1f));
        k.Lamp(-5.5f, 3f, -1.8f, 5f, 8f, C(1f, 0.45f, 0.35f), false); k.Lamp(5.5f, 3f, -1.8f, 5f, 8f, C(1f, 0.45f, 0.35f), false);

        // Booths by the window, and stools along the counter
        foreach (float x in new[] { -8.1f, -5.7f, -3.3f, 3.3f, 5.7f, 8.1f }) k.Put("booth", x, 1.05f, 90f);
        k.Counter(-0.8f, 5f, 180f, 10.4f, 0.9f, 1.05f, "red", "cream", true, I("Burger"), I("Soda"), I("Pie"), I("Donuts"));
        k.Box(new Vector3(-0.8f, 0.9f, 4.53f), new Vector3(10.4f, 0.1f, 0.05f), "steel"); foreach (float x in new[] { -5.4f, -4.4f, -3.4f, -1.2f, -0.2f, 1.8f, 2.8f, 3.8f }) k.Put("stool", x, 4f, x * 30f);
        k.Put("kitty_grey", 1.8f, 4f, 200f, 0.78f, false, 0.9f); k.Put("jukebox", -12.4f, 4.4f, 90f); k.Put("arcade", -12.4f, 6.2f, 90f); k.Put("rug", -10f, 4.6f, 0f, 0.03f, false);
        k.Table("table_plain", 9.6f, 5f, 90f, true, I("Pie"), I("Soda")); k.Put("chair_red", 11.2f, 3.7f, 200f); k.Put("vending", 12.4f, 6.6f, -90f); k.Put("plant", 5.4f, 6.8f); k.Put("popcorn_machine", 8.6f, 7f, 180f);
        k.Put("board_cup", 3f, 7.34f, 180f, 2.2f, false, 0.55f); k.Put("board_wanted", -11f, 7.34f, 180f, 2.3f, false, 0.5f); k.Put("poster_yum", 8.5f, 7.34f, 180f, -0.5f, false, 0.85f); k.Put("poster_pizza", -12.84f, 7f, 90f, -0.5f, false, 0.85f);
        k.Camera(12.7f, 2.95f, 7.2f, 235f);

        // Kitchen: burgers on the pass-through, on the island and by the stove
        k.Counter(-3.25f, 7.5f, 180f, 4.3f, 0.9f, 1.05f, "steel", "white", true, I("Burger")); k.Counter(-5f, 10.4f, 0f, 5f, 1f, 0.95f, "steel", "white", true, I("Burger"), I("Soda"));
        k.Put("kitchen", -11.2f, 13.05f, 180f); k.Put("kitchen", -5.4f, 13.05f, 180f); k.Put("kitchen", -2.3f, 13.05f, 180f); k.Put("mixer", -12.2f, 10.6f, 90f); k.Put("fridge_home", 2.45f, 8.4f, -90f); k.Put("fridge_milk", 2.4f, 12.1f, -90f);
        k.Coats(-11.7f, 8.6f, 90f); k.Put("bin", -1.6f, 10.8f); k.Put("stock_bags", -2.4f, 13.05f, 180f, 2.22f, false, 0.7f); k.Camera(-12.7f, 2.95f, 13.1f, 135f);
        // Store room, between the kitchen, the dining room and the yard
        k.LowShelf(7.3f, 10f, 90f, I("Soda"), I("Can"), I("Burger")); k.Put("crate", 3.6f, 12.9f, 4f); k.Put("crate", 3.6f, 12f, -7f); k.Put("crate", 3.6f, 12.5f, 12f, 0.8f, false); k.Put("stock_crates", 3.4f, 8.4f, 90f, 0f, false, 0.6f); k.Put("sign_staff", 6.8f, 7.3f, 180f, 2.8f, false, 0.6f);
        // Toilets
        foreach (float z in new[] { 9.4f, 11.4f }) k.Box(new Vector3(12f, 1.15f, z), new Vector3(1.8f, 1.9f, 0.08f), "teal", null, true);
        for (int i = 0; i < 3; i++) { float z = 8.5f + i * 1.95f; k.Box(new Vector3(12.35f, 0.24f, z), new Vector3(0.55f, 0.44f, 0.42f), "white", null, true); k.Box(new Vector3(12.68f, 0.65f, z), new Vector3(0.2f, 0.5f, 0.5f), "white"); k.Box(new Vector3(11.1f, 1.15f, z + 0.8f - i * 0.1f), new Vector3(0.06f, 1.9f, 0.45f), "teal"); k.Hide(11.8f, z, 1.4f, 1.6f, true); }
        k.Box(new Vector3(8.42f, 0.86f, 9.5f), new Vector3(0.6f, 0.12f, 2.6f), "white", null, true); foreach (float z in new[] { 8.8f, 10.2f }) { k.Box(new Vector3(8.42f, 0.94f, z), new Vector3(0.4f, 0.05f, 0.5f), "steel"); k.Box(new Vector3(8.15f, 1.7f, z), new Vector3(0.04f, 0.9f, 0.9f), "glass"); }

        // Motel wing to the west: rooms 1 and 2 share a door, 3 is taken, and the office is open
        const float m = 3.2f;
        k.Wall(-32f, -13f, -25.5f, -13f, m, "cream", "wall", false, PlaceKit.Window(2f, 4.4f, 1f, 2.3f));
        k.Wall(-25.5f, -13f, -25.5f, 10f, m, "teal", "wall", false, PlaceKit.Door(0.6f, 2.2f, 2.4f), PlaceKit.Window(3f, 5f, 1f, 2.3f), PlaceKit.Door(6.4f, 8f, 2.4f), PlaceKit.Window(8.8f, 10.8f, 1f, 2.3f), PlaceKit.Window(14.4f, 16.4f, 1f, 2.3f), PlaceKit.Door(18.2f, 19.9f, 2.4f), PlaceKit.Window(20.6f, 22.4f, 1f, 2.3f));
        k.Wall(-25.5f, 10f, -32f, 10f, m, "cream", "wall", false, PlaceKit.Door(3.4f, 5f, 2.4f)); k.Wall(-32f, 10f, -32f, -13f, m, "cream", "wall", false, PlaceKit.Window(13.4f, 15f, 1.2f, 2.3f), PlaceKit.Window(19.4f, 21f, 1.2f, 2.3f));
        k.Wall(-32f, -7.2f, -25.5f, -7.2f, m, "wall", "wall", false, PlaceKit.Door(2.5f, 4.1f, 2.3f)); k.Wall(-32f, -1.4f, -25.5f, -1.4f, m, "wall", "wall", false); k.Wall(-32f, 4.4f, -25.5f, 4.4f, m, "wall", "wall", false);
        k.Room(-32f, -13f, -25.5f, 10f, 3f, 1.3f, "maroon", "red_dark", "cream", "steel"); k.Slab(-25.5f, -13.2f, -23.2f, 10.2f, 3.15f, 0.14f, "red"); k.Ground(-25.4f, -13.4f, -23f, 10.4f, "grey", 0.03f); for (int i = 0; i < 6; i++) k.Box(new Vector3(-23.35f, 1.58f, -12.9f + i * 4.55f), new Vector3(0.12f, 3.15f, 0.12f), "white", null, true);
        k.Box(new Vector3(-25.32f, 1.1f, 0.4f), new Vector3(0.12f, 2.2f, 1.1f), "red"); k.Box(new Vector3(-25.24f, 1.1f, 0.75f), new Vector3(0.08f, 0.08f, 0.08f), "gold"); k.Box(new Vector3(-25.66f, 1.65f, 2.4f), new Vector3(0.05f, 1.5f, 2.2f), "mustard");
        k.Put("bed", -30.7f, -9.4f, 90f); k.Put("tv", -28.8f, -12.6f, 0f); k.Put("lamp_floor", -31.5f, -8.2f); k.Put("wardrobe", -26.6f, -7.65f, 180f); k.Put("rug", -28f, -10.2f, 0f, 0.03f, false); k.Hide(-31f, -11.5f, 1.6f, 1.8f, false);
        k.Put("bed", -30.7f, -3.4f, 90f); k.Put("coffee_table", -28.6f, -1.95f, 180f); k.Counter(-31.6f, -5.8f, 90f, 1.6f, 0.6f, 0.75f, "wood", "wood_dark", false, I("Burger")); k.Put("cork_board", -28.6f, -1.54f, 180f, 2f, false, 0.6f); k.Put("lamp_floor", -26f, -1.9f); k.Coats(-27f, -4.2f, 60f);
        k.Counter(-29.2f, 7f, 90f, 2.6f, 0.8f, 1.05f, "wood", "cream", true, I("Soda"), I("Crisps"), I("Burger")); k.Put("sofa", -30.6f, 5.2f, 0f, 0f, true, 0.9f); k.Put("water_cooler", -26f, 9.5f, 180f); k.Put("board_camera", -31.84f, 7.4f, 90f, 2f, false, 0.55f); k.Put("plant", -26.4f, 5.3f); k.Camera(-25.8f, 2.8f, 9.7f, 225f);
        k.Lamp(-28.6f, 2.95f, -10f, 4f, 7f, C(1f, 0.75f, 0.5f)); k.Lamp(-28.6f, 2.95f, -4.4f, 4f, 7f, C(1f, 0.75f, 0.5f)); k.Lamp(-28.6f, 2.95f, 7f, 5f, 8f, C(1f, 0.88f, 0.66f)); k.Lamp(-24.4f, 3f, -5f, 5f, 9f, C(1f, 0.62f, 0.4f), false); k.Lamp(-24.4f, 3f, 5f, 5f, 9f, C(1f, 0.62f, 0.4f), false);
        k.Put("vending", -24.9f, 3.9f, 90f); k.Put("chair", -24.9f, -4.1f, 90f); k.Put("bin", -24.9f, -9.4f);

        // Garage to the east, with a car that has been waiting since spring
        k.Wall(20f, 1f, 30f, 1f, 3.8f, "orange", "grey", false, PlaceKit.Door(1f, 5.4f, 3.1f), PlaceKit.Window(6.6f, 9f, 1.1f, 2.4f)); k.Wall(30f, 1f, 30f, 11f, 3.8f, "orange", "grey", false, PlaceKit.Window(3f, 6f, 1.2f, 2.5f)); k.Wall(30f, 11f, 20f, 11f, 3.8f, "orange", "grey", false, PlaceKit.Door(1.2f, 2.8f, 2.4f)); k.Wall(20f, 11f, 20f, 1f, 3.8f, "orange", "grey", false, PlaceKit.Window(5f, 8f, 1.2f, 2.5f));
        k.Tiles(20.1f, 1.1f, 29.9f, 10.9f, 2f, "grey", "tile_b"); k.Slab(20f, 1f, 30f, 11f, 3.9f, 0.16f, "charcoal"); k.Put("car_teal", 22.9f, 6.4f, 184f, 0.42f); foreach (float z in new[] { 5.2f, 7.6f }) k.Box(new Vector3(22.9f, 0.22f, z), new Vector3(1.6f, 0.42f, 0.5f), "red"); k.Lamp(25f, 3.7f, 6f, 7f, 10f, C(1f, 0.85f, 0.6f));
        k.Put("tyres", 29.3f, 1.9f); k.Put("tyres", 29.2f, 2.8f, 30f); k.Put("barrel_red", 25.4f, 10.4f); k.Put("barrel_blue", 26.1f, 10.5f); k.Table("table_farm", 29.2f, 5.6f, -90f, false, I("Radio"), I("Soda"), I("Can")); k.Put("roller_door", 23.2f, 0.82f, 180f, 2.75f, false, 0.28f); k.Hide(20.9f, 10.1f, 1.4f, 1.4f, false); k.Put("crate", 21.9f, 10.4f, 8f);
        k.Put("tyres", 19.2f, 0.4f); k.Put("tyres", 18.6f, 1.2f); k.Put("pump", 21.4f, -5f, 180f); k.Put("pump", 24f, -5f, 176f); k.Box(new Vector3(22.7f, 0.06f, -5f), new Vector3(4.6f, 0.12f, 1.2f), "grey"); k.Put("tractor", 28f, -4f, 220f); k.Put("board_pizza", 25.4f, 0.8f, 180f, 3f, false, 0.6f);

        // Car park
        for (int i = 0; i < 9; i++) { k.Ground(-20f + i * 3.2f, -8.6f, -19.88f + i * 3.2f, -3.8f, "cream", 0.02f); }
        k.Put("car_navy", -18.4f, -6.1f, 0f); k.Put("van", -12f, -6.3f, 180f); k.Put("car_cream", -8.8f, -6.1f, 3f); k.Put("car_taxi", 4f, -6.1f, 180f); k.Put("scooter", 7.4f, -4.6f, 20f); k.Put("scooter", 8.6f, -4.5f, 10f); k.Put("bicycle", -11.6f, -1.2f, 90f);
        k.Put("food_truck", -14.4f, -15f, 75f); k.Put("picnic", -9.6f, -14.6f, 20f); k.Put("beach_umbrella", -9.6f, -14.6f, 0f, 0f, false);
        k.Put("price_sign", 12.4f, -20.2f, 180f); k.Put("mailbox", 17.6f, -21.6f, 180f); k.Streetlamp(-1f, -12.4f, 180f, C(1f, 0.78f, 0.5f), 14f); k.Streetlamp(18f, -8f, -90f, C(1f, 0.78f, 0.5f), 14f); k.Streetlamp(-21f, -16.6f, 60f, C(1f, 0.78f, 0.5f), 14f);
        k.Put("bench", -4.4f, -0.75f, 180f); k.Put("bench", 6.6f, -0.75f, 180f); k.Put("bin", 2.2f, -0.7f); k.Put("topiary", -1.9f, -0.8f); k.Put("board_popcorn", -13.18f, 8.6f, -90f, 2.2f, false, 0.8f); k.Put("board_donut", 13.18f, 8f, 90f, 3.3f, false, 0.7f);

        // The yard behind
        k.Put("dumpster", -11.4f, 14.7f, 0f); k.Put("pipes", -5.1f, 13.6f, 0f, 0f, false, 0.9f); k.Put("dumpster", 0.4f, 14.7f, 5f); k.Hide(-1.6f, 14.8f, 1.5f, 1.5f, false); k.Put("barrel_blue", -2.9f, 14.4f); k.Put("crate", 2.4f, 14.4f, 10f); k.Put("crate", 2.5f, 15.3f, 25f); k.Put("picnic", -8f, 21f, 15f); k.Put("campfire", -3.4f, 21.6f, 0f, 0f, false); k.Put("log_seat", -3.4f, 23.4f, 0f); k.Put("log_seat", -1.4f, 21.8f, 80f);
        k.Put("container_orange", 18f, 21f, 20f); k.Fort(11.4f, 20f, 160f); k.Put("moving_boxes", 12.4f, 14.6f, 20f); k.Put("silo", -29f, 16f, 0f, 0f, true, 0.8f); k.Put("scarecrow", 23f, 15.6f, 200f); for (int i = 0; i < 6; i++) k.Put("chicken", 20f + i * 37f % 7f, 14f + i * 23f % 5f, i * 71f, 0f, false);
        k.Fence(-34f, 25.6f, 32f, 25.6f, "fence", 3f);
        k.Bush(-19.6f, 1.2f, 80f); k.Bush(-15.4f, 10.6f, 90f); k.Bush(15.4f, 2.4f, 90f); k.Bush(15.3f, 12f, 85f); k.Bush(-20.6f, 12.8f, 10f); k.Bush(19f, -16.4f, 0f); k.Bush(5f, 20.6f, 30f); k.Bush(26f, -10f, 20f); k.Bush(-26f, -17f, 10f);
        foreach (Vector2 g in new[] { new Vector2(-14.8f, 22.6f), new Vector2(17.6f, 6.4f), new Vector2(-22.6f, 17.6f), new Vector2(31.4f, 13f) }) { k.Put("grass_tall", g.x, g.y, g.x * 30f, 0f, false, 1.4f); k.Hide(g.x, g.y, 2.4f, 1.8f, false); }
        foreach (Vector3 t in new[] { new Vector3(-6f, -21.7f, 0.5f), new Vector3(16.4f, 14.6f, 0.45f), new Vector3(24f, -18.6f, 0.55f), new Vector3(-20f, 8f, 0.4f), new Vector3(-38f, 2f, 0.6f), new Vector3(40f, -14f, 0.6f) }) k.Put("hay_round", t.x, t.y, t.x * 20f, 0f, false, t.z);
        k.Wild(71, 40, -34f, -22f, 32f, 25f, "grass_tall", "flowers", "grass_tall"); k.Wild(72, 40, -64f, -56f, 64f, 60f, "grass_tall", "bush", "grass_tall");
        k.Lawn(-50f, -46f, 50f, 46f, 0.2f, "straw", "tan"); k.Sky(new Rect(-40f, -34f, 78f, 66f), false, false, Weather.EKind.Breezy, Weather.EKind.Sunny, Weather.EKind.Cloudy, Weather.EKind.Storm, Weather.EKind.Fog);
        Getaway car = k.Vehicle("car_red", 6.5f, -16.6f, 90f, new Vector3(0f, 2.5f, -5f), "Drive off", "Take the red car in the car park and hit Route 9.", 14f);
        End(k, "Diner", car, k.Point("Checkout", 0.6f, 3.4f, 0f), k.Point("Exit", -6f, -24f, 0f), null, k.Area(0f, 3f, 20f, 2.2f), k.Area(-5f, 11.9f, 12f, 2f), k.Area(5f, 9.8f, 3f, 5f), k.Area(0f, -10.6f, 30f, 7f), k.Area(-5f, 18f, 24f, 4f), k.Area(-24.2f, -2f, 1.4f, 20f), k.Area(-27.2f, 7.4f, 2.4f, 4f), k.Area(26.4f, 6f, 3f, 7f));
    }
}
