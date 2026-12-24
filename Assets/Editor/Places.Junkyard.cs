using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- Rusty's scrapyard: a maze of squashed cars at sundown
    /// <summary>A fence of whatever was lying about: sheets of old metal, no two alike. Gaps are metres along it.</summary>
    private static void JunkyardFence(PlaceKit k, float ax, float az, float bx, float bz, params Vector2[] gaps)
    {
        string[] paint = { "orange", "steel", "red_dark", "tan", "teal", "grey", "brown", "mustard", "card_dark", "steel", "olive" };
        Vector3 a = new Vector3(ax, 0f, az), d = new Vector3(bx - ax, 0f, bz - az);
        float length = d.magnitude, at = 0f;
        d = d / length;
        Vector3 side = new Vector3(-d.z, 0f, d.x);
        Quaternion q = Quaternion.LookRotation(side);
        int n = Mathf.RoundToInt(Mathf.Abs(ax * 3f + az * 7f));
        for (int g = 0; g <= gaps.Length; g++)
        {
            float to = g < gaps.Length ? gaps[g].x : length, run = to - at;
            k.Collider(a + d * (at + to) / 2f + Vector3.up * 1.4f, new Vector3(run, 2.8f, 0.24f), q);
            int sheets = Mathf.Max(1, Mathf.RoundToInt(run / 1.9f));
            float w = run / sheets;
            for (int i = 0; i < sheets; i++, n++)
            {
                float high = 2.2f + n * 37 % 7 * 0.11f, u = at + (i + 0.5f) * w;
                Vector3 p = a + d * u + side * (n % 2 == 0 ? 0.05f : -0.05f);
                k.Box(p + Vector3.up * high / 2f, new Vector3(w + 0.08f, high, 0.05f), paint[n * 5 % paint.Length], q);
                foreach (float r in new[] { -0.32f, 0f, 0.32f }) k.Box(p + d * r * w + Vector3.up * high / 2f, new Vector3(0.09f, high - 0.12f, 0.10f), paint[(n * 5 + (n % 3 == 0 ? 6 : 0)) % paint.Length], q);
                if (n % 4 == 1) k.Box(p + side * (n % 2 == 0 ? 0.06f : -0.06f) + Vector3.up * 1.2f, new Vector3(0.9f, 0.7f, 0.06f), "brown", q * Quaternion.Euler(0f, 0f, 7f));
                k.Box(a + d * (u - w / 2f) + Vector3.up * 1.35f, new Vector3(0.13f, 2.7f, 0.30f), "wood_dark", q);
            }
            k.Box(a + d * to + Vector3.up * 1.36f, new Vector3(0.15f, 2.72f, 0.32f), "wood_dark", q);
            if (g < gaps.Length) at = gaps[g].y;
        }
    }

    /// <summary>The office in the old bus: solid sides, glass you see through, a door in front and one in the back.</summary>
    private static void JunkyardBus(PlaceKit k, float x, float z)
    {
        k.Put("bus_office", x, z, 180f, 0f, false);
        k.NoGrass(x - 4.6f, z - 1.8f, x + 6f, z + 1.8f);
        void Side(float x0, float x1, float at)
        {
            Vector3 m = new Vector3((x0 + x1) / 2f, 0f, at);
            k.Collider(m + Vector3.up * 0.51f, new Vector3(x1 - x0, 1.02f, 0.14f), Quaternion.identity);
            k.Collider(m + Vector3.up * 1.54f, new Vector3(x1 - x0, 1.04f, 0.10f), Quaternion.identity, 2);
            k.Box(m + Vector3.up * 1.54f, new Vector3(x1 - x0 - 0.1f, 1.02f, 0.02f), null);
        }
        Side(x - 4.45f, x + 1.9f, z - 1.57f); Side(x + 3.5f, x + 4.45f, z - 1.57f); Side(x - 4.45f, x + 4.45f, z + 1.57f);
        foreach (int s in new[] { -1, 1 }) { k.Collider(new Vector3(x, 2.35f, z + s * 1.57f), new Vector3(8.9f, 0.58f, 0.14f), Quaternion.identity); k.Collider(new Vector3(x - 4.44f, 1.3f, z + s * 1.2f), new Vector3(0.14f, 2.6f, 0.8f), Quaternion.identity); }
        k.Collider(new Vector3(x + 4.44f, 1.3f, z), new Vector3(0.14f, 2.6f, 3.2f), Quaternion.identity, 2); k.Box(new Vector3(x + 4.44f, 1.72f, z), new Vector3(0.02f, 1.08f, 3f), null);
        k.Collider(new Vector3(x + 5.15f, 0.6f, z), new Vector3(1.3f, 1.2f, 2.7f), Quaternion.identity); k.Collider(new Vector3(x, 2.8f, z), new Vector3(9.1f, 0.3f, 3.3f), Quaternion.identity);
    }

    public static void Junkyard()
    {
        PlaceKit k = Begin("Junkyard", -22f, -21.4f, 60f);
        Sky("Junkyard", 11f, -58f, C(1f, 0.52f, 0.24f), 1.3f, C(0.46f, 0.36f, 0.44f), C(0.60f, 0.40f, 0.30f), C(0.40f, 0.27f, 0.19f), C(0.24f, 0.22f, 0.42f), C(0.92f, 0.46f, 0.28f), 0.05f, C(0.90f, 0.54f, 0.34f), 38f, 165f);
        Color warm = C(1f, 0.78f, 0.48f), flood = C(1f, 0.90f, 0.70f), red = C(1f, 0.45f, 0.30f);
        k.Ground(-125f, -125f, 125f, 125f, "soil"); k.Bounds(-33f, -31f, 33f, 32f); k.Road(-125f, 125f, -27.5f, 7f);

        // The fence cuts every corner; the gate is in front, the holes are not on the map
        JunkyardFence(k, -30f, -19f, 20f, -19f, new Vector2(27f, 33f)); JunkyardFence(k, 20f, -19f, 30f, -9f); JunkyardFence(k, 30f, -9f, 30f, 22f, new Vector2(15f, 20f)); JunkyardFence(k, 30f, 22f, 22f, 29f);
        JunkyardFence(k, 22f, 29f, -20f, 29f, new Vector2(16f, 18f)); JunkyardFence(k, -20f, 29f, -30f, 19f); JunkyardFence(k, -30f, 19f, -30f, -19f, new Vector2(14f, 16f));
        foreach (int s in new[] { -1, 1 }) { k.Box(new Vector3(s * 3.3f, 2.6f, -19f), new Vector3(0.4f, 5.2f, 0.4f), "charcoal", null, true); k.Put("tyres", s * 4.3f, -20.3f); k.Put("con_cone", s * 3f, -21.6f, s * 20f); }
        k.Box(new Vector3(0f, 5.1f, -19f), new Vector3(7.6f, 0.25f, 0.3f), "charcoal"); k.Put("sign_scrapyard", 0f, -19.18f, 180f, 4.3f, false); k.Put("tyres", 0f, -19f, 0f, 5.24f, false);

        // Oil, rust and wheel tracks
        k.Path("card_dark", 4.4f, new Vector2(0f, -23f), new Vector2(0f, -9f), new Vector2(3f, -1f), new Vector2(18f, 1f), new Vector2(24f, 8.4f), new Vector2(36f, 8.6f));
        k.Path("brown", 2.6f, new Vector2(-1f, -8f), new Vector2(-9f, 1f), new Vector2(-9f, 16f), new Vector2(-24f, 17.4f)); k.Disc(3f, 6.4f, 9.6f, 8.6f, "card_dark", 0.022f, 0.08f);
        foreach (Vector4 o in new[] { new Vector4(-1.4f, -13f, 1.3f, 0.9f), new Vector4(-7f, 6f, 1.6f, 1.2f), new Vector4(8f, 1f, 1.2f, 1.7f), new Vector4(-22f, -11.8f, 1.2f, 0.7f), new Vector4(17f, 11f, 1.8f, 1.2f), new Vector4(-18f, 14.8f, 1f, 0.7f), new Vector4(13f, -10.4f, 0.8f, 1.4f) }) k.Disc(o.x, o.y, o.z, o.w, "charcoal", 0.03f, 0.12f);
        k.Box(new Vector3(0f, 0.045f, -14f), new Vector3(3.6f, 0.05f, 5f), "steel"); k.Box(new Vector3(0f, 0.06f, -14f), new Vector3(3.2f, 0.04f, 4.6f), "grey"); k.Put("price_sign", 4.2f, -16.6f, 180f, 0f, true, 0.6f);

        // The heart: the press, and the crane that feeds it
        k.Put("car_crusher", 1.2f, 6f, 180f); k.Put("magnet_crane", 9.8f, 12.2f, 232f, 0f, false); k.Collider(new Vector3(9.8f, 1.6f, 12.2f), new Vector3(3f, 3.2f, 4f), Quaternion.Euler(0f, 232f, 0f)); k.NoGrass(7f, 9f, 13f, 15f);
        k.Put("scrap_cubes", -4.6f, 8.8f, 78f); k.Put("scrap_cubes", 2.4f, 12.4f, 4f); k.Hide(-3.4f, 6.4f, 1.3f, 1.8f, false); k.Put("barrier", 5.6f, 3.2f, 20f); k.Put("con_cone", -1.8f, 3.6f); k.Put("con_cone", 4.2f, 3.6f, 40f);

        // The maze, west: rows of wrecks with squeezes between them
        void Stack(float x, float z, float turn, int kind) => k.Put(kind == 0 ? "scrap_stack" : kind == 1 ? "scrap_stack_red" : "scrap_stack_rust", x, z, turn + x * 7f % 4f);
        Stack(-25f, -14.4f, 90f, 1); Stack(-20.2f, -14.5f, 270f, 0); Stack(-14f, -14.4f, 90f, 2); Stack(-9.2f, -14.4f, 90f, 1); k.Hide(-17.1f, -14.4f, 1.5f, 1.9f, false);
        k.Put("container_orange", -26.6f, -9.2f, 0f); k.Put("scrap_cubes", -20f, -9.2f, 0f); Stack(-13.4f, -9f, 90f, 0); Stack(-8.4f, -8.6f, 60f, 2); k.Hide(-17.1f, -9.1f, 1.5f, 1.6f, false);
        Stack(-24.6f, -4f, 90f, 2); Stack(-19.8f, -4f, 270f, 1); k.Put("scrap_cubes", -12.6f, -3.8f, 6f); k.Put("washers", -16f, -4.6f, 0f); k.Put("fridge_home", -16.6f, -3.3f, 170f);
        Stack(-24.2f, 1.2f, 0f, 0); Stack(-19.6f, 3.4f, 90f, 2); Stack(-14.8f, 3.4f, 270f, 1); k.Put("tyres", -21.6f, 1f); k.Put("tyres", -22.2f, 0.2f); Stack(-24.4f, 9.6f, 90f, 1); k.Put("container_teal", -26.6f, 13f, 0f); k.Hide(-28.6f, 9.6f, 1.6f, 2f, false);
        Item[] wagon = { I("Radio"), I("Sneakers"), I("Can") };
        k.Boxcar(-14f, 9.4f, 0f, wagon); k.Put("crate", -8.3f, 10.6f, 20f); k.Put("castle_tub", -20.4f, 9f, 30f);

        // East: things nobody wanted, sorted by Rusty's own system
        Item[] lunch = { I("HotDog"), I("Soda"), I("HotDog") }, toys = { I("Console"), I("ToyRobot"), I("Headphones") };
        Stack(9.4f, -14.8f, 0f, 2); Stack(9.2f, -8.6f, 0f, 1); k.Hide(9.3f, -11.7f, 1.8f, 1.4f, false); Stack(14.6f, -13f, 0f, 0); k.Put("scrap_cubes", 14.8f, -8.2f, 90f); Stack(20f, -12f, 0f, 1); Stack(19.6f, -5.2f, 0f, 2); k.Hide(20f, -8.6f, 1.7f, 1.6f, false);
        k.Put("container_orange", 13.4f, -3.6f, 0f); Stack(25f, -8f, 0f, 0); k.Put("washers", 23.4f, -3.4f, 0f); k.Put("washers", 26f, -3.2f, 6f); k.Put("arcade", 28.6f, -5f, -90f); k.Put("arcade", 28.6f, -3.8f, -80f); k.Put("vending", 28.9f, -1.6f, -90f); k.Put("con_pipe", 14.6f, 4.4f, 10f); k.Put("con_pipe", 18.6f, 5.2f, 90f);
        k.Stand("spool_table", 12.2f, -17f, 0f, 0.74f, 1f, 0.36f, true, 1f, toys); k.Put("jukebox", 17.4f, -17.2f, 0f); k.Put("lamp_floor", 13.6f, -18.2f);
        Stack(5.6f, -5.8f, 90f, 1); k.Bush(2.4f, -6.4f, 80f, 1f); Stack(-2f, 23.8f, 90f, 2); k.Fort(9.4f, 4.2f, 180f); k.Stand("spool_table", 23.2f, -12.4f, 30f, 0.74f, 1f, 0.36f, true, 1f, I("HotDog"), I("Console")); k.Put("stool", 24.6f, -11.8f); k.Bush(-11.4f, 6.4f, 0f, 1f); k.Bush(-6.6f, 14.4f, 70f, 1f);
        // The lunch corner, under a stolen umbrella
        k.Table("table_farm", -6f, -3.4f, 200f, true, lunch); k.Put("beach_umbrella", -4.2f, -2.2f, 0f, 0f, false); k.Put("tyres", -7.6f, -1.4f); k.Put("log_seat", -3.6f, -4.6f, 60f); k.Put("bbq_grill", -2.6f, -2f, 220f);
        k.Put("stadium_cart", 25.4f, 2.6f, 120f); k.Put("con_bricks", 28.6f, 1.6f);

        // The parts counter by the gate
        k.Counter(6f, -13.4f, -90f, 3.4f, 0.8f, 1.02f, "teal", "steel", false, I("HotDog"), I("Radio"), I("ChocolateBar")); k.Hide(7.2f, -13.4f, 1.3f, 2.6f, false); k.Box(new Vector3(6.5f, 2.6f, -13.4f), new Vector3(2.4f, 0.1f, 4f), "orange", Quaternion.Euler(0f, 0f, -7f));
        foreach (int s in new[] { -1, 1 }) foreach (float x in new[] { 5.5f, 7.5f }) k.Box(new Vector3(x, 1.25f, -13.4f + s * 1.85f), new Vector3(0.1f, 2.5f, 0.1f), "wood_dark", null, true); k.Put("board_wanted", 5.24f, -13.4f, -90f, 2.62f, false, 0.7f);

        // The office. Rusty sleeps badly; Fluffy sleeps well
        JunkyardBus(k, -16f, 22f);
        k.Counter(-17.5f, 23.1f, 180f, 1.8f, 0.66f, 0.8f, "leather", "wood", false); BagPickup bag = k.Bag(-17.9f, 0.81f, 23.05f); k.Put("laptop", -17f, 23.1f, 170f, 0.81f, false); k.Put("office_chair", -17.3f, 21.9f, 20f); k.Put("bookshelf", -19.4f, 23.25f, 180f); k.Put("water_cooler", -16.2f, 23.2f, 180f);
        k.Counter(-14.4f, 23.1f, 180f, 2.6f, 0.66f, 0.95f, "wood_dark", "cream", false, I("Radio"), I("Console"), I("Cookies")); k.Put("chair_red", -12.3f, 21.2f, 90f); k.Lamp(-16f, 2.48f, 21.8f, 6f, 8f, warm, false);
        k.Put("dog_kennel", -8.6f, 21.6f, 200f); k.Put("rug", -13.4f, 18.8f, 0f, 0.02f, false, 0.7f); k.Put("plant", -11.4f, 19.2f); k.Put("lounger", -15.6f, 18.2f, 120f); k.Put("umbrella_teal", -16.8f, 19f, 0f, 0f, false); k.Put("gnome_wave", -12.4f, 17.5f, 170f); k.Put("clothes_line", -22.6f, 19.6f, 45f); k.Fort(-24f, 16.4f, 225f); k.Put("fridge_home", -10.2f, 25.2f, 180f);
        Stack(-14f, 27f, 90f, 0); Stack(-9.2f, 27.2f, 90f, 2); k.Put("tyres", -4.4f, 27.6f); k.Put("tyres", -3.4f, 27.8f); k.Hide(-6f, 27.2f, 1.6f, 1.6f, false); k.Put("scrap_cubes", 1.6f, 21f, 90f); Stack(-2.6f, 18f, 90f, 1); k.Hide(0.7f, 18.2f, 1.6f, 1.6f, false); Stack(5.4f, 18.4f, 0f, 0);

        // The workshop
        const float h = 4.2f;
        k.Wall(11f, 17f, 23f, 17f, h, "tan", "steel", false, PlaceKit.Window(0.8f, 2.4f, 1.2f, 2.8f), PlaceKit.Door(3.4f, 7.4f, 3.4f), PlaceKit.Window(8.6f, 11f, 1.2f, 2.8f)); k.Wall(23f, 17f, 23f, 25f, h, "tan", "steel", false, PlaceKit.Window(2.4f, 5.6f, 1.6f, 2.8f)); k.Wall(23f, 25f, 11f, 25f, h, "tan", "steel", false, PlaceKit.Door(1.2f, 3f), PlaceKit.Window(5f, 8f, 1.6f, 2.8f)); k.Wall(11f, 25f, 11f, 17f, h, "tan", "steel", false, PlaceKit.Door(3.6f, 5.4f));
        k.Room(11f, 17f, 23f, 25f, h, 2f, "grey", "steel", "charcoal", "brown"); k.Box(new Vector3(17f, 4.95f, 21f), new Vector3(12.8f, 0.12f, 8.8f), "red_dark"); for (int i = 0; i < 7; i++) k.Box(new Vector3(11.4f + i * 1.87f, 5.06f, 21f), new Vector3(0.12f, 0.12f, 8.8f), "brown"); k.Put("sign_scrapyard", 16.4f, 16.84f, 180f, 3.86f, false, 0.55f);
        k.Rack(13.6f, 23.2f, 0f, I("Radio"), I("HotDog"), I("Can")); k.Counter(22.2f, 20.6f, -90f, 5.4f, 0.8f, 0.95f, "wood_dark", "wood", false, I("Console"), I("Radio"), I("Headphones")); k.Put("car_cream", 17.2f, 21f, 8f); k.Put("tyres", 22.2f, 24.2f); k.Put("barrel_red", 20.6f, 17.6f); k.Put("barrel_blue", 19.8f, 17.7f); k.Coats(12.4f, 18.3f, 0f);
        k.Lamp(17f, 4.1f, 19.2f, 9f, 11f, flood); k.Lamp(17f, 4.1f, 23f, 8f, 10f, flood); k.Put("tyres", 10.2f, 17.4f); k.Put("dumpster", 9.6f, 23.8f, 90f); k.Put("crate", 24.2f, 18f, 15f); k.Put("crate", 24.4f, 19.15f, -8f); k.Put("barrel_red", 24.2f, 24f); k.Bush(26.8f, 22f, 0f);

        // The way out, and what is left over
        k.Put("portaloo", 27.6f, 14.6f, -90f); Stack(26.4f, 18f, 0f, 1); k.Fort(20.6f, 13.2f, 90f); k.Put("crate", 27.8f, 4.6f, 25f); k.Put("barrel_blue", 28.6f, 12.6f); k.Put("barrel_red", 28.2f, 11.9f); k.Put("fence", 24.8f, 12.4f, 0f, 0f, false);
        k.Put("bench", -13f, -21.4f, 180f); k.Put("mailbox", 5.4f, -20.4f, 180f); k.Bush(-28f, -21f, 0f); k.Bush(9f, -20.6f, 10f); k.Bush(26f, -20.2f, 30f); k.Bush(31.6f, 1f, 90f); k.Bush(-31.6f, 9f, 90f); k.Bush(-31.6f, -11f, 90f); k.Bush(6f, 30.6f, 0f); k.Bush(-14f, 30.6f, 5f); k.Put("kitty_ginger", -9.2f, -17.6f, 40f, 0f, false); k.Put("kitty_grey", 3.6f, 16f, 200f, 0f, false); k.Put("trolley", -11f, -11.8f, 70f);
        k.Streetlamp(-4.6f, -11.4f, 60f, warm); k.Streetlamp(-22.4f, -11.6f, 0f, warm); k.Streetlamp(-10.4f, 14.4f, 220f, warm); k.Streetlamp(17f, -1f, 180f, warm); k.Streetlamp(22.4f, 14.8f, 160f, warm); k.Streetlamp(-10f, -23f, 180f, warm); k.Streetlamp(16f, -23f, 180f, warm);
        k.Lamp(1.2f, 4.9f, 6f, 10f, 11f, red, false); k.Lamp(6f, 3.2f, -13.4f, 6f, 8f, warm, false); k.Lamp(-22f, 3f, 0f, 6f, 9f, red, false); k.Lamp(9f, 5f, 26f, 7f, 10f, warm, false); k.Lamp(26f, 4f, -4f, 7f, 9f, warm, false); k.Put("lights_string", -13f, 19.9f, 0f, 0f, false);
        k.Camera(-11.5f, 2.5f, 20.25f, 200f); k.Camera(10.7f, 4f, 16.7f, 215f); k.Camera(22.6f, 3.8f, 24.6f, 225f); k.Camera(3.3f, 5.6f, -18.6f, 0f);

        // Beyond the fence there is more of it
        foreach (Vector4 m in new[] { new Vector4(-16f, 52f, 17f, 8f), new Vector4(12f, 58f, 20f, 11f), new Vector4(-58f, 10f, 20f, 9f), new Vector4(60f, 34f, 16f, 7f), new Vector4(-54f, -14f, 14f, 6f) }) k.Hill(m.x, m.y, m.z, m.w, m.x > 0f ? "card_dark" : "brown");
        foreach (Vector3 s in new[] { new Vector3(-5f, 37f, 20f), new Vector3(2f, 40f, 80f), new Vector3(24f, 38f, 130f), new Vector3(-26f, 38f, 60f), new Vector3(-40f, 4f, 10f), new Vector3(-41f, -8f, 95f), new Vector3(42f, 20f, 160f), new Vector3(43f, -8f, 30f) }) Stack(s.x, s.y, s.z, Mathf.RoundToInt(Mathf.Abs(s.x)) % 3);
        k.Put("con_crane", -44f, 40f, 140f, 0f, false); k.Put("silo", 52f, -12f); k.Put("silo", 56.4f, -11f); k.Tower(-30f, -46f, 24f, 14f, 9f, "tan", "red_dark", false); k.Tower(6f, -47f, 20f, 14f, 12f, "maroon", "charcoal", false); k.Tower(40f, -46f, 26f, 14f, 8f, "steel", "brown", false);
        k.Wild(51, 34, -32f, -31f, 32f, 31f, "grass_tall", "grass_tall", "flowers"); k.Lawn(-46f, -23f, 46f, 44f, 0.2f, "straw", "olive");
        k.Sky(new Rect(-36f, -34f, 72f, 69f), false, false, Weather.EKind.Cloudy, Weather.EKind.Breezy, Weather.EKind.Fog, Weather.EKind.Rain, Weather.EKind.Storm);
        Getaway buggy = k.Vehicle("scrap_buggy", 25.6f, 8.5f, 90f, new Vector3(0f, 1.6f, -0.35f), "Start the buggy", "Take the bathtub buggy by the east gate. It nearly works.", 0f, 0f, 0f, false, 12f);
        End(k, "Junkyard", buggy, k.Point("Checkout", 3.6f, -11f, 0f), k.Point("Exit", 0f, -21.8f, 0f), bag, k.Area(-1f, -13f, 5f, 7f), k.Area(-7f, 2f, 5f, 4f), k.Area(7f, 0f, 9f, 3f), k.Area(-20f, -11.7f, 12f, 1.4f), k.Area(-19f, -1f, 6f, 2f), k.Area(-15f, 14.4f, 14f, 3f), k.Area(15.5f, 14.5f, 4f, 2.4f), k.Area(12f, -11f, 1.6f, 9f), k.Area(22.6f, -8f, 1.6f, 6f), k.Area(24.6f, 5.4f, 4f, 1.6f), k.Area(5f, 25.6f, 6f, 3f), k.Area(17f, 18.2f, 5f, 1f));
    }
}
