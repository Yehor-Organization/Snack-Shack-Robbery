using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static partial class Places
{
    // ---------------------------------------------------------------- 10. the freight yard, on a foggy night
    public static void FreightYard()
    {
        PlaceKit k = Begin("FreightYard", -31f, -22.5f, 45f);
        Sky("FreightYard", 34f, 150f, C(0.58f, 0.68f, 1f), 0.36f, C(0.18f, 0.21f, 0.33f), C(0.19f, 0.21f, 0.29f), C(0.13f, 0.13f, 0.16f), C(0.03f, 0.05f, 0.11f), C(0.08f, 0.11f, 0.19f), 0.4f, C(0.15f, 0.19f, 0.28f), 16f, 95f);
        k.Ground(-120f, -120f, 120f, 120f, "leaf_dark");
        k.Bounds(-36f, -31.8f, 36f, 34f);
        k.Road(-120f, 120f, -28.6f, 6f);
        k.Ground(-35.5f, -12f, 35.5f, 33.6f, "soil", 0.010f);
        k.Ground(9f, -25.4f, 35.5f, -12f, "charcoal", 0.012f);
        k.Ground(-24f, -25.4f, 9f, -12f, "grey", 0.012f);
        k.Ground(-2f, 13.4f, 27f, 17f, "charcoal", 0.014f);
        Color warm = C(1f, 0.80f, 0.52f), cold = C(0.76f, 0.88f, 1f);
        const float rail = 0.24f;       // the trains stand this high, on the rails

        // Four tracks. The last one is empty to the east: that is the way out.
        const float t1 = -5.4f, t2 = 0.2f, t3 = 5.8f, t4 = 11.4f;
        void Track(float z, float from, int pieces)
        {
            for (int i = 0; i < pieces; i++) k.Put("rails", from + i * 10f, z, 0f, -0.12f, false);
            k.NoGrass(from - 5f, z - 1.9f, from + pieces * 10f - 5f, z + 1.9f);
        }
        Track(t1, -55f, 12); Track(t2, -50f, 9); Track(t3, -55f, 12); Track(t4, -75f, 18);
        foreach (float s in new[] { -0.72f, 0.72f }) k.Box(new Vector3(34.4f, 0.6f, t2 + s), new Vector3(0.3f, 1.2f, 0.3f), "charcoal");
        k.Box(new Vector3(34.3f, 1.15f, t2), new Vector3(0.35f, 0.4f, 2.5f), "red", null, true);

        GameObject Wagon(float x, float z, bool north, params Item[] goods)
        {
            GameObject made = k.Boxcar(x, z, north ? 0f : 180f, goods);
            made.transform.position += Vector3.up * rail;
            return made;
        }
        void Flat(float x, float z)
        {
            k.Box(new Vector3(x, 0.94f, z), new Vector3(9.4f, 0.22f, 2.6f), "wood_dark"); k.Box(new Vector3(x, 0.80f, z), new Vector3(9.3f, 0.18f, 2.3f), "charcoal");
            k.Collider(new Vector3(x, 0.55f, z), new Vector3(9.4f, 1f, 2.7f), Quaternion.identity);
            foreach (float o in new[] { -3.4f, -2.4f, 2.4f, 3.4f })
                foreach (float s in new[] { -0.72f, 0.72f })
                    foreach (float turn in new[] { 0f, 45f }) k.Box(new Vector3(x + o, 0.62f, z + s), new Vector3(0.72f, 0.72f, 0.12f), "steel", Quaternion.Euler(0f, 0f, turn));
            foreach (int s in new[] { -1, 1 }) k.Box(new Vector3(x + s * 4.85f, 0.92f, z), new Vector3(0.4f, 0.2f, 0.22f), "ink");
            k.KeepOut(k.Point("Flat Wagon", x, z, 0f), Vector3.up, new Vector3(9.8f, 2.4f, 3f));
        }
        Item cereal = I("Cereal"), candy = I("Candy"), shoes = I("Sneakers"), radio = I("Radio");
        Wagon(-27f, t1, false, cereal, candy); Wagon(-12.5f, t1, true); Wagon(2f, t1, false, shoes, candy); Wagon(22f, t1, true, cereal, shoes);
        Wagon(-20f, t2, true, shoes, cereal); Wagon(10.5f, t2, false, candy, cereal); Wagon(27f, t2, false, shoes, radio);
        Wagon(-28f, t3, true, candy, cereal); Wagon(-1.4f, t3, false, cereal, shoes); Wagon(16.5f, t3, true, candy, shoes);
        // A container wagon, and one full of coal
        Flat(-7f, t2); k.Put("container_orange", -7f, t2, 0f, 1.05f);
        k.Put("crate", -11.1f, t2 + 0.4f, 12f, 1.05f, false);
        Flat(-14.6f, t3);
        foreach (int s in new[] { -1, 1 }) { k.Box(new Vector3(-14.6f, 1.75f, t3 + s * 1.25f), new Vector3(9f, 1.4f, 0.12f), "navy"); k.Box(new Vector3(-14.6f + s * 4.44f, 1.75f, t3), new Vector3(0.12f, 1.4f, 2.5f), "navy"); }
        for (int i = -3; i <= 3; i++) k.Box(new Vector3(-14.6f + i * 1.2f, 1.75f, t3), new Vector3(0.1f, 1.44f, 2.66f), "navy_dark");
        k.Box(new Vector3(-14.6f, 1.7f, t3), new Vector3(8.8f, 1.2f, 2.4f), "black"); k.Collider(new Vector3(-14.6f, 1.9f, t3), new Vector3(9f, 1.9f, 2.6f), Quaternion.identity);
        for (int i = 0; i < 16; i++) k.Box(new Vector3(-18.4f + i * 0.5f, 2.3f + i * 5 % 4 * 0.05f, t3 + Mathf.Sin(i * 2.3f) * 0.6f), Vector3.one * (0.6f + i % 3 * 0.16f), i % 2 == 0 ? "black" : "ink", Quaternion.Euler(i * 31f, i * 57f, 20f));

        // Station: waiting room with a pitched roof, office wing beside it, platform behind
        const float h = 4f;
        k.Wall(-16f, -21f, -2f, -21f, h, "maroon", "wall", true, PlaceKit.Window(1f, 4f), PlaceKit.Door(6f, 8f), PlaceKit.Window(10f, 13f));
        k.Wall(-2f, -21f, -2f, -12f, h, "maroon", "wall", true, PlaceKit.Door(4.5f, 6f, 2.4f));
        k.Wall(-2f, -12f, -16f, -12f, h, "maroon", "wall", true, PlaceKit.Window(1f, 4f), PlaceKit.Door(5.8f, 8.2f), PlaceKit.Window(10f, 13f));
        k.Wall(-16f, -12f, -16f, -21f, h, "maroon", "wall", true, PlaceKit.Window(3f, 6f, 1.3f, 2.8f));
        k.Wall(-2f, -19.5f, 7f, -19.5f, h, "cream", "wall", false, PlaceKit.Window(2.4f, 5.4f, 1.1f, 2.5f));
        k.Wall(7f, -19.5f, 7f, -12f, h, "cream", "wall", false, PlaceKit.Door(3f, 4.5f, 2.4f));
        k.Wall(7f, -12f, -2f, -12f, h, "cream", "wall", false, PlaceKit.Window(3.4f, 6.4f, 1.1f, 2.5f));
        k.Tiles(-15.9f, -20.9f, -2.1f, -12.1f, 1f, "tile_a", "tile_b"); k.Tiles(-1.9f, -19.4f, 6.9f, -12.1f, 1f, "wood", "wood_dark");
        k.Slab(-15.9f, -20.9f, -2.1f, -12.1f, 3.6f, 0.1f, "wall"); k.Slab(-1.9f, -19.4f, 6.9f, -12.1f, 3.6f, 0.1f, "wall"); k.Slab(-1.9f, -19.4f, 6.9f, -12.1f, 3.9f, 0.12f, "charcoal");
        k.Gable(-16f, -21f, -2f, -12f, 4.1f, 2.8f, "charcoal", "maroon");
        k.Box(new Vector3(-5.2f, 6.2f, -18f), new Vector3(0.9f, 2.6f, 0.9f), "maroon"); k.Box(new Vector3(-5.2f, 7.55f, -18f), new Vector3(1.1f, 0.2f, 1.1f), "cream");
        k.Put("sign_station", -9f, -21.15f, 180f, 3.36f, false); k.Put("sign_station", -9f, -11.85f, 0f, 3.18f, false);
        k.Lamp(-12f, 3.56f, -16.5f, 6f, 10f, C(1f, 0.9f, 0.72f)); k.Lamp(-5.5f, 3.56f, -16.5f, 6f, 9f, C(1f, 0.9f, 0.72f)); k.Lamp(2.6f, 3.56f, -15.8f, 6f, 9f, C(1f, 0.88f, 0.68f));
        k.LowShelf(-12.6f, -14.7f, 0f, cereal, candy, I("Crisps"));
        k.Counter(-4.7f, -18.9f, -90f, 3f, 0.7f, 1.1f, "teal", "wood", false); k.Hide(-3.2f, -19.3f, 1.5f, 2f, false);
        k.Box(new Vector3(-4.7f, 2.0f, -20.2f), new Vector3(0.08f, 1.8f, 0.1f), "mustard"); k.Box(new Vector3(-4.7f, 2.0f, -17.6f), new Vector3(0.08f, 1.8f, 0.1f), "mustard"); k.Box(new Vector3(-4.7f, 2.85f, -18.9f), new Vector3(0.1f, 0.3f, 2.8f), "mustard");
        k.Put("bench", -13f, -17.3f, 0f); k.Put("bench", -13f, -18.1f, 180f); k.Put("vending", -15.45f, -19.6f, 90f); k.Put("arcade", -6.9f, -12.65f, 180f); k.Put("plant", -15f, -13f, 40f); k.Put("bin", -10.9f, -20.4f);
        k.Put("cork_board", -2.18f, -13.6f, -90f, 1.9f, false, 0.8f); k.Put("moving_boxes", -7.2f, -20.2f, 10f); k.Put("poster_wanted", -15.84f, -14f, 90f, -0.5f, false, 0.9f); k.Put("kitty_grey", -13.2f, -17.25f, 20f, 0.47f, false);
        // The office: lost bags, one of which is about to be lost again
        k.Put("desk", 2.4f, -17.2f, 0f); BagPickup bag = k.Bag(2.7f, 1.0f, -17.2f);
        k.Stand("office_desk", 5.3f, -12.7f, 180f, 0.75f, 0.62f, 0.2f, false, 1f, candy); k.Put("office_chair", 6.2f, -13.9f, 20f);
        k.Put("bookshelf", -1.66f, -17.8f, 90f); k.Put("copier", 5.8f, -18.9f, 0f); k.Put("water_cooler", -1.6f, -14.2f, 90f); k.Put("box", 0.6f, -18.8f, 15f, 0.4f, false); k.Put("box", 1.5f, -18.9f, 40f, 0.32f, false, 0.8f); k.Put("backpack", 0.6f, -18.8f, 200f, 1.01f, false);
        k.Put("board_wanted", 6.84f, -13.4f, -90f, 2.4f, false, 0.45f);

        // Platform with a roof on posts
        k.Tiles(-24f, -11.9f, 13f, -7.7f, 1.2f, "tile_b", "grey", 0.03f); k.Ground(-24f, -7.9f, 13f, -7.7f, "mustard", 0.04f);
        k.Slab(-22f, -11.7f, 12f, -7.9f, 3.72f, 0.12f, "navy_dark"); k.Box(new Vector3(-5f, 3.68f, -7.86f), new Vector3(34.2f, 0.34f, 0.1f), "mustard");
        foreach (float x in new[] { -21f, -15f, -9f, -3f, 6f, 11.4f }) { k.Box(new Vector3(x, 1.86f, -8.4f), new Vector3(0.2f, 3.72f, 0.2f), "teal", null, true); k.Box(new Vector3(x, 3.35f, -8.9f), new Vector3(0.1f, 0.1f, 1.2f), "teal", Quaternion.Euler(-35f, 0f, 0f)); }
        foreach (float x in new[] { -18f, -9f, 6.6f }) k.Lamp(x, 3.66f, -9.8f, 7f, 9f, warm);
        k.Put("bench", -13.4f, -11.4f, 0f); k.Put("bench", -4.4f, -11.4f, 0f); k.Put("bench", -20f, -11.3f, 0f); k.Put("bin", -6.4f, -11.4f); k.Put("trolley", 1.2f, -11.1f, 80f); k.Put("moving_boxes", 2.6f, -11.3f, 0f); k.Put("board_cup", -11.0f, -11.86f, 0f, 1.7f, false, 0.35f);
        k.Put("board_camera", 5.4f, -11.86f, 0f, 1.9f, false, 0.5f); k.Coats(9.6f, -10.6f, 20f);

        // In front of the station
        k.Fence(-35f, -12f, -21f, -12f); k.Fence(10f, -12f, 19f, -12f); k.Fence(22.5f, -12f, 35f, -12f); k.Fence(-35.4f, -12f, -35.4f, -4f); k.Fence(35.4f, -12f, 35.4f, -4f);
        k.Put("van", 1f, -24f, 90f); k.Put("bicycle", -13.6f, -21.7f, 90f); k.Put("mailbox", -6.4f, -21.9f, 180f); k.Put("car_navy", 14.4f, -16.4f, 0f); k.Put("car_cream", 17.6f, -16.8f, 180f); k.Put("container_orange", 29.4f, -14.4f, 0f); k.Put("food_truck", 28.6f, -20.8f, 0f); k.Put("picnic", 23f, -19.6f, 15f); k.Put("portaloo", 34.3f, -10.4f, -90f);
        for (int i = 0; i < 4; i++) k.Ground(12.6f + i * 3.2f, -19.4f, 12.72f + i * 3.2f, -14f, "cream", 0.02f);
        k.Streetlamp(-21f, -25f, 0f, warm); k.Streetlamp(10.4f, -24.6f, 0f, warm); k.Put("bench", -20f, -22.6f, 0f);
        k.Bush(-26.5f, -14.4f, 0f); k.Bush(-18.6f, -17.4f, 90f); k.Bush(9.6f, -19.4f, 90f); k.Bush(33.6f, -18.6f, 90f); k.Tree("tree", -31f, -16f, 1.1f); k.Tree("tree", -23.4f, -18.6f, 0.9f);

        // Weeds between the wagons, tall enough to crouch in
        foreach (Vector2 g in new[] { new Vector2(10f, t1), new Vector2(0.9f, t2 - 0.1f), new Vector2(19f, t2), new Vector2(8f, t3 - 0.1f), new Vector2(-29.5f, t2), new Vector2(28.5f, t3) })
        {
            k.Put("grass_tall", g.x, g.y - 0.35f, g.x * 9f, 0f, false, 1.4f); k.Put("grass_tall", g.x + 0.3f, g.y + 0.6f, g.x * 23f, 0f, false, 1.15f);
            k.Hide(g.x, g.y, 2.6f, 2f, false);
        }
        k.Bush(-33.6f, -2.6f, 0f); k.Bush(33.4f, 3.1f, 0f); k.Fort(30.4f, -9.4f, 180f);
        k.Put("signal", 14.6f, -2.6f, 90f); k.Put("signal", 4.8f, 1.9f, -90f); k.Put("signal", 23.6f, 8.7f, -90f); k.Put("signal", 33f, 13.8f, -90f); k.Put("signal", -23.4f, -8.2f, 90f);
        k.Put("tyres", 30.6f, -2.4f); k.Put("barrel_red", 10.6f, 4.6f); k.Put("barrel_blue", 10.9f, 5.3f); k.Put("crate", -34.4f, 3.2f, 20f); k.Put("crate", -34.2f, 4.2f, 50f); k.Put("pallet_boxes", 24.6f, 3.2f, 12f); k.Put("crate", 13.2f, -9f, 30f); k.Put("barrel_red", -33.8f, 8.8f); k.Put("stool", -8.7f, 26.2f); k.Put("crate", -8.8f, 27.9f, 8f); k.Put("radio", -8.8f, 27.9f, 200f, 0.8f, false);

        // Loading shed with a saw-tooth roof and a lower canteen on the left
        const float s1 = 5.4f, s2 = 3.7f;
        k.Wall(2f, 17f, 26f, 17f, s1, "teal", "grey", false, PlaceKit.Door(3f, 7.5f, 3.6f), PlaceKit.Window(9f, 13f, 2.6f, 4f), PlaceKit.Door(14.5f, 19f, 3.6f));
        k.Wall(26f, 17f, 26f, 29f, s1, "teal", "grey", false, PlaceKit.Window(1.5f, 5.5f, 2.6f, 4f), PlaceKit.Door(7f, 8.6f, 2.4f));
        k.Wall(26f, 29f, 2f, 29f, s1, "teal", "grey", false, PlaceKit.Window(2f, 9f, 3f, 4.4f), PlaceKit.Window(12f, 19f, 3f, 4.4f));
        k.Wall(2f, 29f, 2f, 17f, s1, "teal", "grey", false, PlaceKit.Door(2.4f, 5.6f, 3f));
        k.Wall(2f, 29f, -6f, 29f, s2, "teal", "wall", false, PlaceKit.Door(4.2f, 5.8f, 2.4f));
        k.Wall(-6f, 29f, -6f, 21f, s2, "teal", "wall", false, PlaceKit.Door(2.5f, 4.1f, 2.4f));
        k.Wall(-6f, 21f, 2f, 21f, s2, "teal", "wall", false, PlaceKit.Window(2f, 6f, 1.1f, 2.6f));
        k.Tiles(2.1f, 17.05f, 25.9f, 28.9f, 3f, "grey", "tile_b"); k.Tiles(-5.9f, 21.1f, 2f, 28.9f, 1f, "cream", "teal");
        k.Slab(2f, 17f, 26f, 29f, 5.15f, 0.14f, "navy_dark"); k.Slab(-5.9f, 21.1f, 1.9f, 28.9f, 3.4f, 0.12f, "wall"); k.Slab(-6.2f, 20.8f, 1.9f, 29.2f, 3.72f, 0.12f, "charcoal");
        for (int i = 0; i < 3; i++)
        {
            k.Box(new Vector3(6f + i * 8f, 6.4f, 23f), new Vector3(8.18f, 0.14f, 12.4f), "red_dark", Quaternion.Euler(0f, 0f, 12f));
            k.Box(new Vector3(9.9f + i * 8f, 6.35f, 23f), new Vector3(0.1f, 1.7f, 12.2f), i == 1 ? "mustard" : "navy");
        }
        for (float x = 6f; x < 26f; x += 4f) k.Box(new Vector3(x, 5f, 23f), new Vector3(0.18f, 0.3f, 11.7f), "navy");
        foreach (float x in new[] { 7f, 14.5f, 21.5f }) k.Lamp(x, 4.9f, 23f, 18f, 12f, warm);
        Item[] all = { cereal, candy, shoes, radio, I("Can") };
        k.Rack(6.6f, 27.8f, 0f, all); k.Rack(9.7f, 27.8f, 0f, all); k.Rack(14f, 25.4f, 90f, all); k.Rack(18f, 25.0f, 90f, all); k.Rack(22f, 25.2f, 82f, all);
        k.Stand("conveyor", 11.4f, 20.6f, 0f, 0.90f, 3.6f, 0.15f, true, 1.1f, shoes, cereal); k.Put("conveyor", 15.45f, 20.6f, 0f); k.Put("moving_boxes", 15.2f, 20.6f, 0f, 0.94f, false, 0.6f); k.Put("box", 16.7f, 20.6f, 20f, 1.24f, false, 0.75f);
        k.Fort(23.6f, 19.6f, 0f); k.Put("forklift", 6.4f, 23.4f, 205f); k.Put("pallet_boxes", 3f, 18.6f, 90f); k.Put("crate", 10.6f, 17.8f, 5f); k.Put("crate", 11.6f, 17.8f, 20f); k.Put("crate", 11.1f, 17.8f, 12f, 0.8f); k.Put("board_cone", 25.84f, 27.3f, -90f, 3.2f, false, 0.7f); k.Put("poster_banana", 2.16f, 21.4f, 90f, 0f, false);
        // Canteen
        k.Table("table_plain", -1.6f, 22.1f, 0f, false, candy, I("Donuts"), cereal); k.Coats(-4.6f, 22.5f, 90f); k.Put("vending", -5.45f, 28.1f, 90f); k.Put("wardrobe", 0.9f, 28.4f, 180f); k.Put("sofa", -0.7f, 25.2f, -90f, 0f, true, 0.9f); k.Put("rug", -3f, 25.6f, 0f, 0.02f, false); k.Put("cork_board", 1.84f, 22.1f, -90f, 1.8f, false, 0.6f);
        k.Lamp(-2f, 3.36f, 25f, 5f, 8f, C(1f, 0.9f, 0.72f));
        k.Put("pallet_boxes", 12.6f, 16f, 5f); k.Put("pallet_boxes", 14f, 16f, 95f); k.Put("barrel_blue", 3.4f, 16.2f); k.Put("forklift", 23.6f, 15.6f, 80f); k.Fort(-3f, 16.2f, 180f);

        // Signal box: brick below, windows all round above, and levers nobody should touch
        k.Wall(-14f, 15.4f, -9f, 15.4f, 5.2f, "maroon", "wall", false, PlaceKit.Window(0.7f, 4.3f, 3f, 4.6f));
        k.Wall(-9f, 15.4f, -9f, 20.4f, 5.2f, "maroon", "wall", false, PlaceKit.Door(0.7f, 2.3f, 2.4f), PlaceKit.Window(2.7f, 4.4f, 3f, 4.6f));
        k.Wall(-9f, 20.4f, -14f, 20.4f, 5.2f, "maroon", "wall", false, PlaceKit.Window(0.7f, 4.3f, 3f, 4.6f));
        k.Wall(-14f, 20.4f, -14f, 15.4f, 5.2f, "maroon", "wall", false, PlaceKit.Window(0.6f, 2.3f, 3f, 4.6f), PlaceKit.Door(2.7f, 4.3f, 2.4f));
        k.Tiles(-13.9f, 15.5f, -9.1f, 20.3f, 0.8f, "wood", "wood_dark"); k.Gable(-14f, 15.4f, -9f, 20.4f, 5.3f, 1.5f, "charcoal", "cream");
        k.Table("table_farm", -11.5f, 19.7f, 180f, false, shoes, candy); k.Lamp(-11.5f, 4.7f, 17.9f, 9f, 9f, warm, false);
        k.Box(new Vector3(-11.5f, 0.3f, 15.82f), new Vector3(2.6f, 0.6f, 0.36f), "charcoal", null, true);
        for (int i = 0; i < 8; i++) k.Box(new Vector3(-12.6f + i * 0.31f, 0.95f, 15.85f), new Vector3(0.06f, 0.9f, 0.06f), new[] { "red", "mustard", "steel" }[i % 3], Quaternion.Euler(i % 3 == 0 ? 16f : -6f, 0f, 0f));

        // Water tower and a small maze of containers
        foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) k.Box(new Vector3(-31f + x * 1.5f, 2.6f, 29.6f + z * 1.5f), new Vector3(0.3f, 5.2f, 0.3f), "wood_dark", null, true);
        foreach (float y in new[] { 1.9f, 3.9f }) foreach (int s in new[] { -1, 1 }) { k.Box(new Vector3(-31f, y, 29.6f + s * 1.5f), new Vector3(3.2f, 0.14f, 0.14f), "wood", Quaternion.Euler(0f, 0f, s * 18f)); k.Box(new Vector3(-31f + s * 1.5f, y, 29.6f), new Vector3(0.14f, 0.14f, 3.2f), "wood", Quaternion.Euler(s * 18f, 0f, 0f)); }
        foreach (float turn in new[] { 0f, 22.5f, 45f, 67.5f })
        {
            Quaternion q = Quaternion.Euler(0f, turn, 0f);
            k.Box(new Vector3(-31f, 5.3f, 29.6f), new Vector3(3.3f, 0.2f, 3.3f), "wood_dark", q); k.Box(new Vector3(-31f, 6.8f, 29.6f), new Vector3(3f, 2.8f, 3f), "maroon", q);
            foreach (float y in new[] { 5.9f, 7.7f }) k.Box(new Vector3(-31f, y, 29.6f), new Vector3(3.08f, 0.12f, 3.08f), "steel", q);
            k.Box(new Vector3(-31f, 8.3f, 29.6f), new Vector3(3.3f, 0.2f, 3.3f), "charcoal", q); k.Box(new Vector3(-31f, 8.55f, 29.6f), new Vector3(1.9f, 0.3f, 1.9f), "charcoal", q);
        }
        k.Box(new Vector3(-28.6f, 5.6f, 29.6f), new Vector3(1.6f, 0.2f, 0.2f), "steel"); k.Box(new Vector3(-27.9f, 4.9f, 29.6f), new Vector3(0.2f, 1.4f, 0.2f), "steel"); k.Disc(-27.6f, 29.6f, 1.5f, 1.1f, "navy", 0.02f, 0.1f);
        k.Put("container_teal", -27f, 17.4f, 0f); k.Put("container_orange", -27.2f, 17.4f, 0f, 2.62f); k.Put("container_orange", -20.4f, 20f, 90f); k.Put("container_teal", -27.4f, 23.2f, 20f); k.Put("container_teal", -18.6f, 28f, 0f); k.Put("container_orange", -18.2f, 28.1f, 6f, 2.62f);
        k.Put("container_teal", 31.4f, 20f, 90f); k.Put("container_orange", 31.4f, 20f, 90f, 2.62f); k.Put("container_orange", 31f, 28f, 60f); k.Put("dumpster", 27f, 19.4f, 90f); k.Put("tyres", 27f, 22f);
        k.Fort(-15.6f, 23.8f, 0f); k.Bush(-33.6f, 20f, 90f); k.Bush(-24f, 27.6f, 30f); k.Bush(-9f, 30.6f, 0f); k.Bush(8f, 31.4f, 0f); k.Bush(20f, 31.6f, 10f); k.Bush(34f, 17f, 90f);
        k.Put("crate", -23.6f, 20f, 15f); k.Put("barrel_blue", -23.4f, 21f); k.Put("log_seat", -11f, 25.6f, 30f); k.Put("barrel_red", -12.2f, 27.2f); k.Put("campfire", -10f, 27.2f, 0f, 0f, false); k.Put("grass_tall", -31f, 13.8f, 0f, 0f, false); k.Put("flowers", -8.2f, 16f, 0f, 0f, false); k.Put("flowers", -14.8f, 18f, 60f, 0f, false);

        // Floodlights on masts: pools of light in the fog
        foreach (Vector3 p in new[] { new Vector3(-19.8f, -7.3f, 0f), new Vector3(18.6f, 2.1f, -40f), new Vector3(29f, -8f, -20f), new Vector3(-31.6f, 14.6f, 60f), new Vector3(1.2f, 14.2f, 180f), new Vector3(28.4f, 15.6f, 200f), new Vector3(-13.8f, 26.2f, 150f) })
        {
            Quaternion q = Quaternion.Euler(0f, p.z, 0f);
            Vector3 at = new Vector3(p.x, 0f, p.y), light = at + q * Vector3.forward * 1.6f;
            k.Box(at + Vector3.up * 4f, new Vector3(0.2f, 8f, 0.2f), "steel", q, true); k.Box(at + Vector3.up * 0.2f, new Vector3(0.55f, 0.4f, 0.55f), "grey", q);
            foreach (float o in new[] { -0.55f, 0.55f }) { k.Box(at + Vector3.up * 8f + q * new Vector3(o, 0f, 0.15f), new Vector3(0.85f, 0.6f, 0.3f), "charcoal", q * Quaternion.Euler(35f, 0f, 0f)); k.Box(at + Vector3.up * 7.92f + q * new Vector3(o, 0f, 0.27f), new Vector3(0.7f, 0.46f, 0.12f), "white", q * Quaternion.Euler(35f, 0f, 0f)); }
            k.Lamp(light.x, 7.4f, light.z, 26f, 16f, cold, false);
        }
        k.Camera(6.7f, 3.3f, -11.75f, -72f); k.Camera(6.75f, 3.2f, -19.25f, -45f); k.Camera(25.7f, 4.4f, 17.3f, -45f);

        // The town behind the street, pines behind the shed
        string[] walls = { "maroon", "steel", "brown", "navy" };
        for (int i = 0; i < 6; i++) k.Tower(-52f + i * 21f, -44f - i % 2 * 5f, 14f, 11f, 9f + i * 7 % 4 * 4f, walls[i % 4], "charcoal", true);
        k.Put("silo", -44f, 34f); k.Put("silo", -48.4f, 34f); k.Put("silo", 46f, 30f); k.Tower(46f, 42f, 16f, 12f, 12f, "maroon", "charcoal", true);
        k.Hill(0f, 112f, 44f, 15f, "leaf_dark"); k.Hill(-70f, 92f, 40f, 12f, "leaf_dark"); k.Hill(66f, 96f, 42f, 13f, "leaf_dark");
        k.Forest(30, 0f, 6f, 44f, 34f, -58f, 58f, "pine", "pine", "tree");
        k.Wild(101, 40, -60f, 14f, 60f, 44f, "grass_tall", "flowers", "bush"); k.Wild(102, 20, -35f, -25f, -17f, -13f, "flowers", "grass_tall"); k.Wild(103, 24, -60f, -24f, 60f, 10f, "grass_tall");
        k.Lawn(-54f, -48f, 54f, 52f, 0.22f, "leaf_dark", "olive");
        k.Sky(new Rect(-40f, -36f, 80f, 74f), true, false, Weather.EKind.Fog, Weather.EKind.Rain, Weather.EKind.Cloudy, Weather.EKind.Storm, Weather.EKind.Snow);

        Getaway train = k.Vehicle("locomotive", -6f, t4, 0f, new Vector3(-1.5f, 4.8f, 0f), "Drive the train", "Take the green engine on the far track, north of the wagons.", 0f, 0f, 90f, false, 11f);
        train.transform.position += Vector3.up * rail;
        GameObject[] wagons = { Wagon(-15.2f, t4, false), Wagon(-25.2f, t4, true) };
        var so = new SerializedObject(train);
        SerializedProperty towed = so.FindProperty("towed");
        towed.arraySize = wagons.Length;
        for (int i = 0; i < wagons.Length; i++) towed.GetArrayElementAtIndex(i).objectReferenceValue = wagons[i].transform;
        so.ApplyModifiedPropertiesWithoutUndo();

        End(k, "FreightYard", train, k.Point("Checkout", -6.4f, -18.9f, 90f), k.Point("Exit", -9f, -24f, 0f), bag,
            k.Area(1f, -2.6f, 60f, 3f), k.Area(1.4f, 3f, 56f, 3f), k.Area(6f, 8.7f, 50f, 3f), k.Area(16f, 23f, 18f, 10f), k.Area(-16.6f, 14.2f, 32f, 2.6f), k.Area(-3f, -9.8f, 30f, 3f), k.Area(-9f, -16.6f, 11f, 7f));
    }
}
