using System.Linq;
using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- Precinct 12, on the night shift
    private static void PoliceStationFloor(PlaceKit k, float y, string color, params Vector2[] p) => k.Face(color, p.Select(c => new Vector3(c.x, y, c.y)).ToArray());

    public static void PoliceStation()
    {
        PlaceKit k = Begin("PoliceStation", -30.5f, -20.5f, 60f);
        Sky("PoliceStation", 34f, 200f, C(0.56f, 0.68f, 1f), 0.36f, C(0.17f, 0.20f, 0.34f), C(0.17f, 0.20f, 0.31f), C(0.11f, 0.12f, 0.17f), C(0.02f, 0.03f, 0.09f), C(0.06f, 0.10f, 0.21f), 0.8f, C(0.11f, 0.16f, 0.28f), 34f, 125f);
        k.Ground(-130f, -130f, 130f, 130f, "charcoal");
        k.Bounds(-34f, -31f, 34f, 33f);
        k.Road(-130f, 130f, -27.4f, 7f);
        k.Ground(-34f, -23.8f, 34f, -6f, "grey", 0.012f); k.Ground(-34f, -6f, -26f, 33f, "leaf_dark", 0.012f); k.Ground(-14f, -9f, 34f, 33f, "ink", 0.014f); k.Ground(-26f, 26f, -14f, 33f, "ink", 0.014f);
        Color cold = C(0.80f, 0.90f, 1f), warm = C(1f, 0.82f, 0.56f), red = C(1f, 0.30f, 0.26f), blue = C(0.34f, 0.50f, 1f), street = C(1f, 0.76f, 0.46f);

        // Two wings with a slanted lobby across the street corner, and the impound yard in the crook between them
        const float h = 4.2f;
        Vector2 a = new Vector2(-26f, -6f), b = new Vector2(-14f, -6f), c = new Vector2(-6f, -9f), d = new Vector2(-6f, -20f);
        k.Wall(a.x, a.y, d.x, d.y, 5.4f, "steel", "wall", true, PlaceKit.Window(2f, 5f, 1.2f, 3f), PlaceKit.Window(6.2f, 9.2f, 1.2f, 3f), PlaceKit.Door(10.9f, 13.5f, 3f), PlaceKit.Window(15.2f, 18.2f, 1.2f, 3f), PlaceKit.Window(19.4f, 22.4f, 1.2f, 3f)); k.Wall(c.x, c.y, b.x, b.y, 5.4f, "steel", "wall", true, PlaceKit.Door(3.3f, 5.1f));
        // West wing: donut lounge, cells, evidence. The hole at 10 metres is not on the drawings
        k.Wall(-26f, -6f, -14f, -6f, 5.4f, "wall", "teal", false, PlaceKit.Door(8.2f, 10f)); k.Wall(-14f, -6f, -14f, 26f, h, "steel", "wall", false, PlaceKit.Door(5f, 6.8f), PlaceKit.Window(13f, 15f, 2.2f, 3.2f), PlaceKit.Window(18.6f, 20.6f, 2.2f, 3.2f), PlaceKit.Door(27.4f, 29.2f)); k.Wall(-14f, 26f, -26f, 26f, h, "steel", "wall", false);
        k.Wall(-26f, 26f, -26f, -6f, h, "steel", "wall", false, PlaceKit.Door(10.2f, 11.9f, 1.95f), PlaceKit.Window(14.2f, 15.4f, 2.6f, 3.4f), PlaceKit.Window(18.4f, 19.6f, 2.6f, 3.4f), PlaceKit.Window(23f, 26f, 1.2f, 3f)); k.Wall(-26f, 5f, -14f, 5f, h, "teal", "grey", false, PlaceKit.Door(8.4f, 10.2f)); k.Wall(-26f, 17f, -14f, 17f, h, "grey", "navy", false, PlaceKit.Door(8.4f, 10.2f));
        foreach (float z in new[] { 9f, 13f }) k.Wall(-26f, z, -19f, z, h, "grey", "grey", false);
        // South wing: open office, the chief, lockers
        k.Wall(-6f, -20f, 26f, -20f, h, "steel", "wall", true, PlaceKit.Window(1.6f, 5.4f, 1.2f, 3f), PlaceKit.Window(7f, 10.8f, 1.2f, 3f), PlaceKit.Window(12.4f, 16.2f, 1.2f, 3f), PlaceKit.Window(20f, 23f, 1.2f, 3f)); k.Wall(26f, -20f, 26f, -9f, h, "steel", "teal", false, PlaceKit.Door(6.6f, 8.3f)); k.Wall(26f, -9f, -6f, -9f, h, "steel", "wall", true, PlaceKit.Door(3.2f, 4.9f), PlaceKit.Window(8.6f, 11.6f, 1.2f, 3f), PlaceKit.Window(15.8f, 18.8f, 1.2f, 3f), PlaceKit.Door(21f, 22.8f), PlaceKit.Window(25f, 28f, 1.2f, 3f)); k.Wall(-6f, -9f, -6f, -20f, 5.4f, "wall", "wall", true, PlaceKit.Door(2.4f, 4.2f));
        k.Wall(12f, -9f, 12f, -20f, h, "wall", "wall", false, PlaceKit.Door(2f, 3.7f), PlaceKit.Window(5f, 8.6f, 1.1f, 2.8f)); k.Wall(19f, -9f, 19f, -20f, h, "wall", "teal", false, PlaceKit.Door(7.2f, 8.9f));
        k.Room(-26f, -6f, -14f, 5f, 4f, 0.9f, "white", "teal", "white", "charcoal"); k.Room(-26f, 5f, -14f, 17f, 4f, 1.5f, "grey", "steel", "grey", "charcoal"); k.Room(-26f, 17f, -14f, 26f, 4f, 1.5f, "card_dark", "card", "white", "charcoal"); k.Room(-6f, -20f, 12f, -9f, 4f, 1.4f, "tile_a", "tile_b", "white", "charcoal"); k.Room(12f, -20f, 19f, -9f, 4f, 1f, "wood", "wood_dark", "cream", "charcoal"); k.Room(19f, -20f, 26f, -9f, 4f, 0.8f, "tile_b", "teal", "white", "charcoal");
        PoliceStationFloor(k, 0.02f, "tile_a", a, b, c, d); k.NoGrass(-26f, -20f, -6f, -6f); PoliceStationFloor(k, 5.6f, "charcoal", a, b, c, d); PoliceStationFloor(k, 5.3f, "white", d, c, b, a);
        for (int i = 0; i < 14; i++) { float z = -19.5f + i, left = -6f - (z + 20f) / 0.7f, right = z < -9f ? -6f : -6f - (z + 9f) * 2.667f; k.Collider(new Vector3((left + right) / 2f, 5.45f, z), new Vector3(right - left, 0.2f, 1f), Quaternion.identity); }

        // Lobby: a long desk, a longer wait
        Quaternion slant = Quaternion.Euler(0f, 215f, 0f);
        k.Put("police_desk", -11.4f, -11f, 215f); k.Put("office_chair", -10.4f, -9.6f, 200f); k.Hide(-10.9f, -9.95f, 1.8f, 1f, false, 35f); k.Disc(-14.4f, -12.6f, 1.7f, 1.7f, "navy", 0.026f, 0f); k.Disc(-14.4f, -12.6f, 1.4f, 1.4f, "gold", 0.030f, 0f); k.Disc(-14.4f, -12.6f, 1.1f, 1.1f, "navy", 0.034f, 0f);
        k.Put("bench", -20.8f, -8.4f, 35f); k.Put("bench", -18.6f, -10f, 35f); k.Put("bench", -7f, -17.6f, -90f); k.Put("vending", -20.6f, -6.6f, 180f); k.Put("water_cooler", -23.3f, -6.5f, 180f); k.Put("plant", -7f, -15f); k.Put("board_wanted", -12.6f, -6.8f, 200f, 3.7f, false, 0.7f); k.Put("board_camera", -6.16f, -16.6f, -90f, 2.6f, false, 0.7f); k.Lamp(-17f, 4.9f, -9f, 10f, 12f, cold); k.Lamp(-9.4f, 4.9f, -13.6f, 10f, 12f, cold);

        // Donut lounge: where the real work happens
        k.Put("giant_donut", -23.7f, 3.4f, 150f, 0f, true, 0.62f); k.Counter(-20.4f, -5.1f, 0f, 3.6f, 0.8f, 0.95f, "navy", "cream", false, I("Donuts"), I("Soda")); k.Counter(-20f, 0.4f, 0f, 3f, 1.1f, 0.86f, "maroon", "white", true, I("Donuts"), I("Pretzel")); k.Put("stool", -21.2f, 1.7f); k.Put("stool", -19f, -1f); k.Put("fridge_home", -25.4f, -5.2f, 45f); k.Put("jukebox", -25.4f, -1.6f, 90f); k.Coats(-15.4f, 3.7f, 0f); k.Put("arcade", -14.6f, -3.2f, -90f); k.Put("bin", -18.2f, 4.4f); k.Put("board_donut", -20.8f, 4.84f, 180f, 2.7f, false, 0.75f); k.Put("board_cup", -22f, -5.84f, 0f, 2.7f, false, 0.6f); k.Lamp(-20f, 3.6f, 0f, 10f, 12f, warm);

        // Three cells, all doors open: the lock budget went on donuts. The last guest dug his own way out
        for (int i = 0; i < 3; i++)
        {
            float z = 5f + i * 4f; k.Put("cell_bars", -19f, z + 1.04f, 90f, 0f, false); k.Collider(new Vector3(-19f, 1.6f, z + 1f), new Vector3(0.16f, 3.2f, 2.1f), Quaternion.identity, 2);
            k.Put("cell_door", -19f, z + 2.96f, 90f, 0f, false); k.Collider(new Vector3(-18.2f, 1.2f, z + 2.12f), new Vector3(1.5f, 2.4f, 0.08f), Quaternion.identity, 2); k.Collider(new Vector3(-19f, 1.6f, z + 3.9f), new Vector3(0.16f, 3.2f, 0.2f), Quaternion.identity, 2); k.Box(new Vector3(-19f, 3.7f, z + 2f), new Vector3(0.2f, 1f, 4f), "charcoal");
            k.Box(new Vector3(-24.6f, 0.45f, z + 0.75f), new Vector3(2.2f, 0.14f, 0.9f), "steel", null, true); k.Box(new Vector3(-24.6f, 0.60f, z + 0.75f), new Vector3(2.1f, 0.18f, 0.84f), i == 1 ? "maroon" : "denim"); k.Box(new Vector3(-25.4f, 0.75f, z + 0.75f), new Vector3(0.4f, 0.14f, 0.6f), "white"); k.Lamp(-22.6f, 3.6f, z + 2f, 5f, 7f, cold, false);
            for (int n = 0; n < 7; n++) k.Box(new Vector3(-23.6f + n * 0.13f, 1.8f, z + 0.15f), new Vector3(0.03f, 0.34f, 0.03f), "white", Quaternion.Euler(0f, 0f, n == 6 ? 70f : 0f));
        }
        k.Hide(-22f, 6f, 1.6f, 1.2f, false); k.Box(new Vector3(-22f, 1f, 5.2f), new Vector3(1.8f, 1.6f, 0.06f), "denim"); k.Put("teddy", -24f, 9.8f, 60f, 0.68f, false); k.Coats(-24.6f, 12f, 0f);
        for (int i = 0; i < 6; i++) k.Box(new Vector3(-26.4f + i * 0.16f, 0.1f, 14f + i % 2 * 1.9f), new Vector3(0.4f, 0.24f, 0.3f), i % 2 == 0 ? "steel" : "grey", Quaternion.Euler(10f, i * 40f, 0f)); k.Box(new Vector3(-25.3f, 1.2f, 16.3f), new Vector3(1.3f, 2.1f, 0.05f), "maroon", Quaternion.Euler(0f, -30f, 8f)); k.Put("rug", -22f, 15f, 0f, 0.02f, false, 0.8f);
        k.Put("board_wanted", -14.16f, 10.8f, -90f, 1.9f, false, 0.5f); k.Put("bench", -14.7f, 14.6f, -90f); k.Put("office_chair", -14.9f, 6.2f, -60f); k.Lamp(-16.4f, 3.6f, 11f, 8f, 11f, cold);

        // Evidence: everything ever confiscated, which is mostly radios and donuts
        k.Rack(-24.4f, 20.6f, 90f, I("Radio"), I("Donuts"), I("Laptop")); k.Rack(-20.6f, 21.6f, 90f, I("Radio"), I("Donuts"), I("Sneakers")); k.LowShelf(-16.4f, 25.2f, 180f, I("Radio"), I("Teddy"), I("Headphones")); k.Put("crate", -24.8f, 24.8f, 10f); k.Put("moving_boxes", -14.8f, 18.4f, 80f); k.Coats(-18.9f, 24.9f, 0f); k.Put("golden_donut", -20.2f, 17.6f, 0f, 1.02f, false); k.Box(new Vector3(-20.2f, 0.5f, 17.7f), new Vector3(1f, 1f, 0.7f), "navy", null, true); k.Put("bicycle", -14.7f, 20.7f, 0f); k.Lamp(-18.4f, 3.6f, 21.6f, 9f, 12f, cold);

        // Open office
        foreach (Vector3 p in new[] { new Vector3(-2.6f, -12.4f, 0f), new Vector3(1.8f, -14.4f, 180f), new Vector3(6.2f, -12.6f, 0f), new Vector3(-2.4f, -17.2f, 180f), new Vector3(6.4f, -17.2f, 180f) })
        {
            float s = p.z == 0f ? 1f : -1f; k.Stand("office_desk", p.x, p.y, p.z, 0.75f, 0.62f, 0.2f, false, 1f, p.x < 0f ? I("Donuts") : p.x < 3f ? I("Radio") : I("Donuts"), I("Laptop")); k.Put("office_chair", p.x + 1.05f, p.y + s * 0.7f, p.z + 150f);
        }
        k.Put("clue_board", 1.6f, -19.8f, 0f, 1.9f, false, 0.92f); k.Put("copier", 9.6f, -9.6f, 180f); k.Put("water_cooler", 11.5f, -14f, -90f); k.Coats(-4.6f, -10.2f, 0f); k.Coats(10.6f, -18.6f, 0f); k.Put("bin", -5.4f, -14.4f); k.Put("plant", 2.2f, -18.9f); k.Put("board_pizza", -4.6f, -19.84f, 0f, 3.5f, false, 0.4f); k.Hide(1.8f, -13.1f, 1.4f, 1f, false); foreach (float x in new[] { -1.8f, 6.6f }) k.Lamp(x, 3.6f, -14.6f, 9f, 11f, cold);
        // The chief's office, with the bag on the desk
        k.Counter(15.6f, -17f, 0f, 2.6f, 1.1f, 0.8f, "wood_dark", "leather", false); BagPickup bag = k.Bag(15f, 0.8f, -17f); k.Put("laptop", 16.3f, -17f, 180f, 0.8f, false); k.Put("office_chair", 15.6f, -18.6f, 0f); k.Stand("pedestal", 18.2f, -10f, -135f, 0.96f, 0.62f, 0f, false, 1f, I("Radio")); k.Stand("pedestal", 12.9f, -19f, 45f, 0.96f, 0.62f, 0f, false, 1f, I("Donuts")); k.Put("bookshelf", 15.4f, -9.4f, 180f); k.Coats(17.8f, -18.7f, 0f); k.Put("lamp_floor", 18.5f, -14.8f); k.Put("board_donut", 15.8f, -19.84f, 0f, 3.5f, false, 0.4f); k.Lamp(15.6f, 3.4f, -14.4f, 7f, 10f, warm, false);
        // Lockers
        k.Put("police_lockers", 20.4f, -19.5f, 0f); k.Put("police_lockers", 22.1f, -19.5f, 0f); k.Put("police_lockers", 23.8f, -19.5f, 0f); k.Put("bench", 22.2f, -16.6f, 180f); k.Coats(24.6f, -10.4f, 0f); k.Counter(20f, -10.6f, 90f, 2f, 0.8f, 0.86f, "navy", "steel", false, I("Donuts"), I("Radio")); k.Put("barrel_blue", 25.4f, -15.4f); k.Lamp(22.4f, 3.6f, -14.6f, 7f, 10f, cold);

        // Garage with two bays
        k.Wall(8f, 17f, 25f, 17f, 4.4f, "navy", "grey", false, PlaceKit.Door(1.4f, 6.6f, 3.5f), PlaceKit.Door(9.6f, 14.8f, 3.5f)); k.Wall(25f, 17f, 25f, 27f, 4.4f, "navy", "grey", false); k.Wall(25f, 27f, 8f, 27f, 4.4f, "navy", "grey", false, PlaceKit.Window(3f, 6f, 1.8f, 3.2f)); k.Wall(8f, 27f, 8f, 17f, 4.4f, "navy", "grey", false, PlaceKit.Door(3.6f, 5.4f)); k.Room(8f, 17f, 25f, 27f, 4.2f, 2f, "grey", "charcoal", "steel", "charcoal");
        k.Put("police_car", 12f, 23f, 180f); k.Put("car_cream", 20.4f, 21.2f, 180f); k.Rack(16.2f, 26.2f, 180f, I("Donuts"), I("Radio"), I("Can")); k.Counter(24.3f, 22.6f, -90f, 3.4f, 0.8f, 0.92f, "red_dark", "steel", false, I("Donuts"), I("Soda")); k.Put("tyres", 9f, 25.9f); k.Put("tyres", 23.9f, 26f); k.Put("barrel_red", 19f, 26.3f); k.Fort(16.2f, 21f, 0f); k.Lamp(12f, 3.9f, 21f, 8f, 11f, warm); k.Lamp(20.6f, 3.9f, 21f, 8f, 11f, warm);

        // The impound yard. The keys are in the patrol car, as always
        Getaway car = k.Vehicle("police_car", 10f, 4.4f, 90f, new Vector3(0.36f, 1.34f, -0.1f), "Borrow the police car", "Get to the police car in the yard behind the station.");
        for (int i = 0; i < 7; i++) k.Ground(-12f + i * 3.2f, -6.8f, -11.9f + i * 3.2f, -1.8f, "cream", 0.03f); k.Ground(-6f, 1.4f, 36f, 1.5f, "mustard", 0.03f); k.Ground(-6f, 7.4f, 36f, 7.5f, "mustard", 0.03f);
        k.Put("car_red", -0.8f, -4.2f, 4f); k.Put("car_teal", 5.6f, -4.4f, 180f); k.Put("food_truck", 12.4f, -4.8f, 0f, 0f, true, 0.9f); k.Put("scooter", 18.4f, -6f, 30f); k.Put("bicycle", 20f, -5.8f, 10f); k.Put("golf_cart", 23.6f, -5f, 200f); k.Put("container_orange", -8f, 13.6f, 90f); k.Put("container_teal", -4.6f, 20.6f, 0f); k.Put("tractor", 1.4f, 13f, 160f); k.Put("speedboat", 28.6f, 16.4f, 10f); k.Put("car_navy", -10.6f, 5.2f, 178f); k.Put("tyres", -5.8f, 9.6f); k.Put("dumpster", 5.6f, 20f, -90f); k.Put("arcade", -11.2f, 24.4f, 170f); k.Put("moving_boxes", 4f, 9.4f, 40f);
        k.Fort(3.4f, 16.8f, 90f); k.Fort(1.6f, 3.2f, 0f); k.Fort(15.6f, 9f, 180f); k.Coats(-12.2f, 10.2f, 90f); k.Bush(-9.4f, -4f, 80f, 0.9f); k.Fort(28.8f, -3f, -90f); k.Put("grass_tall", 29f, 11.4f, 0f, 0f, false, 1.2f); k.Hide(29f, 11.4f, 2.2f, 1.6f, false); k.Put("barrel_blue", 8.8f, 10.6f); k.Put("board_cone", 25.2f, 25f, 90f, 2.2f, false, 0.6f);
        k.Fence(32f, -20f, 32f, 0.4f, "barrier", 2.3f); k.Fence(32f, 8.4f, 32f, 28.6f, "barrier", 2.3f); k.Fence(32f, 28.6f, 3f, 28.6f, "barrier", 2.3f); k.Fence(-0.4f, 28.6f, -14f, 28.6f, "barrier", 2.3f); foreach (float z in new[] { 0.2f, 8.6f }) { k.Box(new Vector3(32f, 1.4f, z), new Vector3(0.5f, 2.8f, 0.5f), "mustard", null, true); k.Box(new Vector3(32f, 2f, z), new Vector3(0.54f, 0.4f, 0.54f), "ink"); } k.Box(new Vector3(32f, 3f, 9f), new Vector3(0.12f, 4.4f, 0.12f), "red", Quaternion.Euler(12f, 0f, 0f));
        k.Streetlamp(-11f, 1.4f, 90f, cold, 16f); k.Streetlamp(17f, 11.6f, 180f, cold, 16f); k.Streetlamp(30.6f, -8.4f, -90f, cold, 14f);

        k.Camera(-13f, 4.6f, -7.2f, -145f); k.Camera(-14.6f, 3.6f, 16.4f, -160f); k.Camera(-25.4f, 3.6f, 17.6f, 45f); k.Camera(11.5f, 3.6f, -19.4f, -45f); k.Camera(18.5f, 3.6f, -19.4f, -35f); k.Camera(-13.7f, 3.8f, 25f, 130f); k.Camera(24.6f, 3.8f, 16.6f, -170f);

        // The corner front: blue lamps, a big sign and two flags
        Vector3 F(float along, float away, float y) => new Vector3(-16f, y, -13f) + slant * new Vector3(along, 0f, away);
        k.Put("sign_precinct", F(0f, 0.2f, 0f).x, F(0f, 0.2f, 0f).z, 215f, 4.3f, false, 0.95f); k.Box(F(0f, 1.1f, 3.35f), new Vector3(4.4f, 0.22f, 2.2f), "navy", slant, true); k.Box(F(0f, -1f, 7.2f), new Vector3(3f, 3.4f, 2f), "steel", slant); k.Box(F(0f, 0.05f, 7.3f), new Vector3(1.9f, 1.9f, 0.1f), "navy", slant * Quaternion.Euler(0f, 0f, 45f)); k.Box(F(0f, 0.12f, 7.3f), new Vector3(1.3f, 1.3f, 0.1f), "gold", slant); k.Box(F(0f, 0.14f, 7.3f), new Vector3(1.3f, 1.3f, 0.1f), "gold", slant * Quaternion.Euler(0f, 0f, 45f)); k.Box(F(0f, -1f, 9f), new Vector3(3.3f, 0.3f, 2.3f), "charcoal", slant);
        foreach (int s in new[] { -1, 1 })
        {
            Vector3 p = F(s * 2.5f, 1f, 0f); k.Box(p + Vector3.up * 1.2f, new Vector3(0.14f, 2.4f, 0.14f), "ink", slant, true); k.Box(p + Vector3.up * 2.6f, new Vector3(0.42f, 0.5f, 0.42f), s < 0 ? "iris_blue" : "red", slant); k.Lamp(p.x, 3.4f, p.z, 7f, 9f, s < 0 ? blue : red, false);
            Vector3 g = F(s * 7f, 1.6f, 0f); k.Box(g + Vector3.up * 3.4f, new Vector3(0.10f, 6.8f, 0.10f), "steel", null, true); k.Box(g + new Vector3(0.75f, 6f, 0f), new Vector3(1.4f, 0.9f, 0.04f), s < 0 ? "navy" : "maroon"); k.Box(g + new Vector3(0.75f, 6f, 0f), new Vector3(0.4f, 0.4f, 0.07f), "gold", Quaternion.Euler(0f, 0f, 45f));
        }
        k.Put("police_car", -14f, -25.3f, 90f); k.Put("police_car", 3f, -25.3f, 90f); k.Put("car_taxi", 14f, -29.4f, -90f); k.Put("bench", -0.6f, -20.9f, 180f); k.Put("bin", -4f, -21f); k.Put("mailbox", 9f, -21.6f, 180f); k.Streetlamp(-24f, -23f, 0f, street); k.Streetlamp(8f, -23f, 0f, street); k.Streetlamp(24f, -23f, 0f, street, 14f); k.Row("topiary", 1.4f, -20.8f, 0f, 3, 3.6f, 0f);
        k.Bush(-25f, -14.6f, 55f); k.Bush(-29.6f, -10f, 80f); k.Bush(-28f, 3f, 90f, 0.9f); k.Bush(-28.6f, 11.4f, 60f); k.Bush(-28.6f, 19f, 100f); k.Bush(-24f, 29.4f, 0f); k.Bush(28.8f, -21.6f, 0f, 0.9f); k.Bush(-6f, 31f, 0f, 0.9f); k.Tree("tree", -31.4f, -2f, 1.1f); k.Tree("tree", -31.6f, 15f); k.Tree("tree", -30.6f, 26f, 1.2f); k.Tree("tree", -30f, 6.6f, 0.9f); k.Path("tan", 2f, new Vector2(-31f, -9f), new Vector2(-29.8f, 0f), new Vector2(-28f, 7f), new Vector2(-27f, 15f)); k.Put("flowers", -27.4f, 8f, 20f, 0f, false); k.Put("kitty_black", -28f, 16.6f, 120f, 0f, false); k.Put("bin", 1.4f, 30f); k.Put("crate", 6f, 30.4f, 12f); k.Lamp(-28f, 2.8f, 15f, 4f, 7f, street, false);

        k.Tower(-48f, 12f, 20f, 26f, 18f, "leather", "ink", true); k.Tower(-44f, 46f, 22f, 18f, 13f, "navy", "ink", true); k.Tower(-14f, 46f, 26f, 18f, 21f, "maroon", "ink", true); k.Tower(16f, 45f, 24f, 16f, 15f, "card_dark", "ink", true); k.Tower(50f, 34f, 18f, 28f, 19f, "leather", "ink", true); k.Tower(52f, -14f, 20f, 18f, 14f, "maroon", "ink", true); for (int i = 0; i < 6; i++) k.Tower(-55f + i * 22f, -44f, 20f, 16f, 12f + i * 5 % 4 * 3f, new[] { "navy", "card_dark", "leather", "maroon" }[i % 4], "ink", true);
        k.Sky(new Rect(-35f, -32f, 70f, 66f), true, false, Weather.EKind.Cloudy, Weather.EKind.Rain, Weather.EKind.Sunny, Weather.EKind.Fog, Weather.EKind.Storm);
        End(k, "PoliceStation", car, k.Point("Checkout", -14.2f, -12.4f, 35f), k.Point("Exit", -19.2f, -17.6f, 0f), bag,
            k.Area(-14.6f, -11f, 4f, 4f), k.Area(-20f, -2.6f, 8f, 1.6f), k.Area(-16f, 11f, 2f, 9f), k.Area(-18f, 20.6f, 2f, 5f), k.Area(4f, -10.6f, 12f, 1.6f), k.Area(9f, -15f, 2f, 5f), k.Area(15.4f, -13f, 4f, 3f), k.Area(22.6f, -13.4f, 4f, 3f), k.Area(2f, 7.6f, 14f, 3f), k.Area(20f, 9.6f, 10f, 3f), k.Area(20f, -1f, 10f, 2f), k.Area(12f, 19f, 6f, 1.6f), k.Area(0f, -22.4f, 40f, 1.6f));
    }
}
