using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- Circus Fantastico: after the evening show
    private const float CircusX = 0f, CircusZ = 5f;
    /// <summary>A point on a circle round the middle of the ring. 0 degrees is east, 90 north.</summary>
    private static Vector3 CircusAt(float degrees, float radius, float y = 0f) => new Vector3(CircusX + Mathf.Cos(degrees * Mathf.Deg2Rad) * radius, y, CircusZ + Mathf.Sin(degrees * Mathf.Deg2Rad) * radius);
    /// <summary>Which way something at this angle has to be turned to look at the middle.</summary>
    private static float CircusIn(float degrees) => 270f - degrees;

    /// <summary>Striped canvas over the big top, seen from both sides, with a frill round the edge.</summary>
    private static void CircusRoof(PlaceKit k)
    {
        float[] radius = { 14.9f, 11.2f, 7.4f, 3.6f, 0.5f }, high = { 4.15f, 6.1f, 8.6f, 10.4f, 12.6f };
        const int n = 32;
        for (int i = 0; i < n; i++)
        {
            float a = (i + 0.5f) * 360f / n - 360f / n, b = a + 360f / n;
            string cloth = i % 2 == 0 ? "red" : "cream";
            for (int r = 0; r + 1 < radius.Length; r++)
            {
                Vector3 p = CircusAt(a, radius[r], high[r]), q = CircusAt(b, radius[r], high[r]), s = CircusAt(b, radius[r + 1], high[r + 1]), t = CircusAt(a, radius[r + 1], high[r + 1]), down = Vector3.down * 0.05f;
                k.Face(cloth, p, t, s, q); k.Face(i % 2 == 0 ? "red_dark" : "tan", q + down, s + down, t + down, p + down);
            }
            Vector3 e = CircusAt(a, 14.92f, 4.15f), f = CircusAt(b, 14.92f, 4.15f), low = Vector3.down * 0.42f, tip = (e + f) / 2f + Vector3.down * 0.75f;
            string frill = i % 2 == 0 ? "gold" : "teal";
            k.Face(frill, e, f, f + low, tip, e + low); k.Face(frill, e + low, tip, f + low, f, e);
        }
        k.Box(new Vector3(CircusX, 12.9f, CircusZ), new Vector3(0.9f, 0.7f, 0.9f), "gold"); k.Box(new Vector3(CircusX, 14.4f, CircusZ), new Vector3(0.12f, 2.6f, 0.12f), "gold"); k.Box(new Vector3(CircusX + 1f, 15.2f, CircusZ), new Vector3(1.9f, 0.9f, 0.05f), "teal");
        k.Collider(new Vector3(CircusX, 7f, CircusZ), new Vector3(26f, 0.2f, 11f), Quaternion.identity); k.Collider(new Vector3(CircusX, 7.05f, CircusZ), new Vector3(11f, 0.2f, 26f), Quaternion.identity); k.Collider(new Vector3(CircusX, 7.1f, CircusZ), new Vector3(20f, 0.2f, 20f), Quaternion.identity);
    }

    public static void Circus()
    {
        PlaceKit k = Begin("Circus", -28f, -27f, 42f);
        Sky("Circus", 12f, -118f, C(0.96f, 0.56f, 0.56f), 0.55f, C(0.38f, 0.33f, 0.54f), C(0.45f, 0.33f, 0.46f), C(0.30f, 0.23f, 0.28f), C(0.07f, 0.06f, 0.24f), C(0.46f, 0.20f, 0.42f), 0.45f, C(0.44f, 0.24f, 0.40f), 40f, 150f);
        Color bulb = C(1f, 0.80f, 0.50f), rose = C(1f, 0.52f, 0.46f), blue = C(0.52f, 0.64f, 1f), white = C(1f, 0.92f, 0.80f);
        k.Ground(-125f, -125f, 125f, 125f, "grass"); k.Bounds(-35f, -33f, 35f, 34f);
        k.Path("tan", 7f, new Vector2(0f, -44f), new Vector2(0f, -8f)); k.Path("soil", 3.4f, new Vector2(0f, -14f), new Vector2(-14f, -10f), new Vector2(-18f, 4f), new Vector2(-14f, 17f), new Vector2(0f, 21f), new Vector2(14f, 17f), new Vector2(18f, 4f), new Vector2(13f, -12f), new Vector2(0f, -14f)); k.Path("soil", 3f, new Vector2(13f, -12f), new Vector2(17f, -19f), new Vector2(50f, -19f)); k.Path("soil", 2.4f, new Vector2(18f, 6f), new Vector2(27f, 8f)); k.Path("soil", 2.6f, new Vector2(-0.6f, 21f), new Vector2(-0.6f, 33f));

        // The big top: sixteen walls in a ring, a way in on every side
        const float side = 5.462f;
        for (int i = 0; i < 16; i++)
        {
            Vector3 a = CircusAt((i - 0.5f) * 22.5f, 14f), b = CircusAt((i + 0.5f) * 22.5f, 14f);
            string cloth = i % 2 == 0 ? "red" : "cream";
            if (i % 4 == 0) k.Wall(a.x, a.z, b.x, b.z, 4f, cloth, "maroon", false, PlaceKit.Door(side / 2f - (i == 12 ? 1.6f : 1.1f), side / 2f + (i == 12 ? 1.6f : 1.1f), i == 12 ? 3.1f : 2.7f));
            else k.Wall(a.x, a.z, b.x, b.z, 4f, cloth, i % 2 == 0 ? "maroon" : "red_dark", false);
            k.Box(CircusAt((i - 0.5f) * 22.5f, 14.02f, 2.15f), new Vector3(0.34f, 4.3f, 0.34f), "gold", Quaternion.Euler(0f, CircusIn((i - 0.5f) * 22.5f), 0f));
        }
        CircusRoof(k);
        k.Disc(CircusX, CircusZ, 13.85f, 13.85f, "card_dark", 0.02f, 0f); k.Disc(CircusX, CircusZ, 8.7f, 8.7f, "soil", 0.027f, 0f); k.Disc(CircusX, CircusZ, 5f, 5f, "straw", 0.034f, 0f); k.Disc(CircusX, CircusZ, 1.7f, 1.7f, "red", 0.041f, 0f); k.Disc(CircusX, CircusZ, 1.4f, 1.4f, "cream", 0.048f, 0f);
        k.Ground(-1.2f, -8.9f, 1.2f, -0.2f, "red_dark", 0.041f); k.Ground(-1f, 10.2f, 1f, 18.7f, "red_dark", 0.041f);
        for (int i = 0; i < 24; i++)
        {
            float a = (i + 0.5f) * 15f; if (Mathf.Abs(Mathf.Repeat(a, 180f) - 90f) < 15f || a < 8f || a > 352f || Mathf.Abs(a - 180f) < 8f) continue;
            k.Box(CircusAt(a, 5.15f, 0.21f), new Vector3(1.33f, 0.42f, 0.42f), i % 2 == 0 ? "red" : "white", Quaternion.Euler(0f, CircusIn(a), 0f), true); k.Box(CircusAt(a, 5.15f, 0.45f), new Vector3(1.36f, 0.07f, 0.52f), "gold", Quaternion.Euler(0f, CircusIn(a), 0f));
        }
        foreach (float q in new[] { 45f, 135f, 225f, 315f })
        {
            foreach (int s in new[] { -1, 1 }) { Vector3 p = CircusAt(q + s * 16.6f, 10f); k.Put("circus_stands", p.x, p.z, CircusIn(q + s * 16.6f)); }
            Vector3 gap = CircusAt(q, 10.5f), pole = CircusAt(q, 7.5f); k.Hide(gap.x, gap.z, 1.2f, 2.2f, false, CircusIn(q));
            for (int i = 0; i < 6; i++) k.Box(pole + Vector3.up * (0.7f + i * 1.36f), new Vector3(0.28f, 1.36f, 0.28f), i % 2 == 0 ? "gold" : "red", Quaternion.Euler(0f, q, 0f), i < 2); k.Lamp(pole.x, 5.6f, pole.z, 9f, 11f, q < 180f ? rose : bulb, false);
        }
        k.Lamp(CircusX, 7.6f, CircusZ, 20f, 22f, white, false);
        // In the ring: everything for tomorrow's show
        k.Put("circus_cannon", -1.7f, 6.1f, 62f, 0f, true, 0.85f); k.Put("circus_podium", 2.6f, 7.4f, 20f); k.Put("circus_podium", 3.3f, 2.8f, 50f, 0f, true, 0.8f); k.Put("circus_dumbbell", -2.6f, 2.4f, 210f);
        Item[] puff = { I("CottonCandy"), I("CottonCandy"), I("Lollipop") }, corn = { I("Popcorn"), I("Popcorn"), I("Soda") };
        k.Table("stall_counter", 10.2f, 6.2f, 180f, false, corn); k.Put("popcorn_machine", 12.6f, 2.2f, 0f); k.Hide(10.4f, 7.2f, 2.2f, 1f, false); k.Table("stall_counter", -10.4f, 3.8f, 0f, false, puff); k.Hide(-10.6f, 2.8f, 2.2f, 1f, false); k.Put("balloons", -8.6f, 3.8f);
        k.Put("crate", 6.2f, -6.4f, 30f); k.Put("circus_podium", -6.3f, -6.5f, 0f, 0f, true, 0.7f); k.Put("crate", -6f, 16.6f, 12f); k.Put("crate", -5f, 16.9f, -20f);

        // The midway: arch, tickets, sugar
        foreach (int s in new[] { -1, 1 }) { for (int i = 0; i < 5; i++) k.Box(new Vector3(s * 5.4f, 0.55f + i * 1.1f, -25f), new Vector3(0.5f, 1.1f, 0.5f), i % 2 == 0 ? "red" : "cream", null, true); k.Box(new Vector3(s * 5.4f, 5.75f, -25f), new Vector3(0.8f, 0.5f, 0.8f), "gold", Quaternion.Euler(0f, 45f, 0f)); k.Put("topiary", s * 6.8f, -25.6f); k.Fence(s * 7.8f, -25f, s * 22.8f, -25f, "fence"); }
        k.Box(new Vector3(0f, 4.5f, -25f), new Vector3(10.4f, 0.26f, 0.36f), "gold"); k.Put("sign_circus", 0f, -25.18f, 180f, 5.16f, false, 1.05f);
        k.Counter(5.6f, -20.6f, -90f, 2.4f, 0.8f, 1.05f, "teal", "gold", false); foreach (int s in new[] { -1, 1 }) foreach (float x in new[] { 5.3f, 7.3f }) k.Box(new Vector3(x, 1.3f, -20.6f + s * 1.3f), new Vector3(0.12f, 2.6f, 0.12f), "gold", null, true); k.Box(new Vector3(6.3f, 2.75f, -20.6f), new Vector3(2.7f, 0.3f, 3.2f), "red"); k.Box(new Vector3(6.3f, 3f, -20.6f), new Vector3(1.8f, 0.24f, 2.2f), "cream"); k.Put("sign_tickets", 4.93f, -20.6f, -90f, 2.8f, false, 0.8f); k.Hide(6.7f, -20.6f, 1.2f, 2.2f, false); k.Put("rope_post", 3.6f, -18.4f, 90f);
        k.Table("stall_counter", -7.6f, -17.4f, 90f, false, puff); k.Put("tent_red", -8.2f, -17.4f, 90f, 0f, false); k.Hide(-9f, -17.4f, 1.1f, 2.2f, false); k.Table("stall_counter", 8.6f, -14.2f, -90f, false, corn); k.Put("tent_teal", 9.2f, -14.2f, -90f, 0f, false); k.Hide(10f, -14.2f, 1.1f, 2.2f, false); k.Put("popcorn_machine", 8.4f, -11.8f, -90f);
        k.Table("stall_counter", -13.4f, -20.4f, 0f, false, I("Teddy"), I("ToyRobot"), I("Candy")); k.Put("tent_mustard", -13.4f, -21f, 0f, 0f, false); k.Put("hoop_stand", -16.8f, -20.6f, 40f); k.Put("teddy", -10.8f, -22.6f, -20f, 0f, true, 3f); k.Put("circus_dumbbell", -13f, -14.6f, 150f); k.Put("bench", -5f, -11.6f, 90f); k.Put("bench", 5f, -10.6f, -90f); k.Put("bin", -5f, -10f); k.Put("bin", 5.2f, -17f); k.Put("balloons", 6.4f, -23.4f);
        for (int i = 0; i < 2; i++) foreach (int s in new[] { -1, 1 }) k.Put("lights_string", s * 4.4f, -21.4f + i * 6f, 90f, 0f, false);

        // Where they live: the wagons in a crescent round a fire
        string[] wagons = { "circus_wagon", "circus_wagon_green", "circus_wagon_blue", "circus_wagon" };
        for (int i = 0; i < 4; i++) { float a = 150f + i * 21.5f; Vector3 p = CircusAt(a, 25f); k.Put(wagons[i], p.x, p.z, CircusIn(a)); }
        for (int i = 0; i < 3; i++) { Vector3 p = CircusAt(160.7f + i * 21.5f, 25.4f); k.Hide(p.x, p.z, 1.5f, 2f, false, CircusIn(160.7f + i * 21.5f)); k.Put("crate", CircusAt(160.7f + i * 21.5f, 27f).x, CircusAt(160.7f + i * 21.5f, 27f).z, i * 25f); }
        k.Put("campfire", -20f, 5.4f); k.Put("log_seat", -20.4f, 7.4f, 10f); k.Put("log_seat", -21.8f, 4.4f, 70f); k.Put("film_chair", -18.6f, 3.4f, -40f); k.Lamp(-20f, 1.9f, 5.4f, 7f, 9f, C(1f, 0.56f, 0.26f), false); k.Put("clothes_line", -17.4f, 11.8f, 60f); k.Table("table_farm", -19f, -2.4f, 120f, true, I("Popcorn"), I("Pie"), I("CottonCandy")); k.Put("big_jar", -17.4f, -0.4f); k.Put("trampoline", -17.4f, -14f, 0f, 0f, true, 0.9f); k.Put("kitty_black", -20.8f, 1.4f, 80f, 0f, false);
        k.Bush(-32.6f, 8f, 90f); k.Bush(-32.4f, -8f, 90f); k.Bush(-31.6f, 18f, 60f); k.Bush(-24.6f, -21f, 10f); k.Bush(-14f, -29.6f, 0f); k.Bush(-7f, -31f, 0f); k.Bush(-31.6f, -17.6f, 90f);

        // Backstage left: the dressing tent, full of sequins and one good hat
        const float h = 3.3f;
        k.Wall(-20f, 22.6f, -8f, 22.6f, h, "teal", "tan", false, PlaceKit.Door(7.4f, 9.4f, 2.5f)); k.Wall(-8f, 22.6f, -8f, 32f, h, "cream", "tan", false, PlaceKit.Door(5.4f, 7.2f, 2.4f)); k.Wall(-8f, 32f, -20f, 32f, h, "teal", "tan", false); k.Wall(-20f, 32f, -20f, 22.6f, h, "cream", "tan", false, PlaceKit.Door(5.8f, 7.4f, 2.4f));
        k.Room(-20f, 22.6f, -8f, 32f, h, 1.2f, "wood", "card", "cream", "teal"); k.Gable(-20f, 22.6f, -8f, 32f, 3.8f, 2.8f, "teal", "cream");
        for (int i = 0; i < 3; i++) k.Put("dressing_table", -18.6f + i * 2f, 23.2f, 0f); k.Coats(-18.4f, 30.6f, 0f); k.Coats(-10f, 30.4f, 0f); k.Put("wardrobe", -12.2f, 31.5f, 180f); k.Put("circus_podium", -18.8f, 27.6f, 0f, 0f, true, 0.7f); k.Put("rug", -14.4f, 27.4f, 0f, 0.024f, false, 1.2f); k.Put("sofa", -10.2f, 25.2f, -90f); k.Table("table_plain", -14.2f, 27.6f, 0f, true, I("Cupcake"), I("CottonCandy"), I("Popcorn")); k.Lamp(-14f, 3.2f, 28.4f, 9f, 10f, bulb); k.Lamp(-15f, 3.2f, 24.6f, 7f, 8f, rose);

        // Backstage right: the ringmaster's tent, with the takings
        k.Wall(5f, 23.4f, 17f, 23.4f, h, "mustard", "red_dark", false, PlaceKit.Door(1.6f, 3.6f, 2.5f)); k.Wall(17f, 23.4f, 17f, 32f, h, "cream", "red_dark", false, PlaceKit.Door(1.6f, 3.4f, 2.4f)); k.Wall(17f, 32f, 5f, 32f, h, "mustard", "red_dark", false); k.Wall(5f, 32f, 5f, 23.4f, h, "cream", "red_dark", false, PlaceKit.Door(2.4f, 4.2f, 2.4f));
        k.Room(5f, 23.4f, 17f, 32f, h, 1.2f, "maroon", "red_dark", "cream", "mustard"); k.Gable(5f, 23.4f, 17f, 32f, 3.8f, 2.8f, "mustard", "cream");
        k.Counter(12f, 29.4f, 180f, 2.8f, 1f, 0.82f, "wood_dark", "leather", false); BagPickup bag = k.Bag(11.4f, 0.83f, 29.4f); k.Put("radio", 12.9f, 29.5f, 180f, 0.83f, false); k.Put("office_chair", 13.2f, 30.8f, 200f); k.Hide(11.4f, 30.8f, 2.2f, 1.4f, false); k.Put("bookshelf", 8f, 31.6f, 180f); k.Put("stage_flat_castle", 15f, 30.9f, 180f, 0f, true, 0.7f); k.Put("treasure_chest", 6.6f, 25.2f, 60f, 0f, true, 0.8f); k.Counter(13f, 24.2f, 0f, 3f, 0.8f, 0.9f, "navy", "gold", false, I("CottonCandy"), I("Trophy"), I("Popcorn")); k.Put("rug", 11f, 26.8f, 0f, 0.024f, false, 1.1f); k.Put("lamp_floor", 16.2f, 28.4f); k.Lamp(11f, 3.2f, 27.6f, 9f, 11f, bulb);
        k.Put("bowl_pin_big", 2.6f, 30.4f, 10f, 0f, true, 0.6f); k.Put("crate", -3.6f, 30.8f, 14f); k.Put("crate", -4.6f, 30.5f, -9f); k.Fort(-4.6f, 24.6f, 90f); k.Put("barrel_blue", 3.6f, 24.4f); k.Put("lights_string", 1f, 26.6f, 0f, 0f, false); k.Bush(20.4f, 31.6f, 0f); k.Bush(-24f, 30f, 40f);

        // East: the animals, most of them asleep
        k.Put("lion_cage", 24.6f, 14f, -110f); k.Put("circus_wagon_green", 25f, 22.6f, -160f); k.Hide(24.8f, 18.6f, 2f, 1.6f, false); k.Fence(21f, -8.6f, 33f, -8.6f); k.Fence(33f, -8.6f, 33f, 3.6f); k.Fence(33f, 3.6f, 21f, 3.6f); k.Fence(21f, 3.6f, 21f, -8.6f); k.Put("zoo_elephant", 26.4f, 0f, 240f); k.Put("horse", 24.4f, -5.6f, 200f); k.Put("horse_grey", 29.8f, -4.6f, 160f); k.Put("hay_round", 31f, 1f, 30f); k.Put("hay", 22.6f, 2.2f, 10f); k.Put("hay", 22.4f, -7.4f, 80f); k.Ground(21.2f, -8.4f, 32.8f, 3.4f, "straw", 0.013f);
        k.Put("hay", 21f, 10.8f, 20f); k.Put("hay", 21.1f, 10.8f, 22f, 0.56f); k.Put("cooler", 28.8f, 10.4f, 30f); k.Bush(33f, 8.4f, 90f); k.Bush(32.6f, 27f, 80f); k.Bush(17.4f, -7.6f, 70f, 1f);

        // The way out
        k.Put("circus_wagon_green", 14.8f, -28f, 180f); k.Fort(10.6f, -19.4f, 0f); k.Bush(20f, -28.6f, 0f); k.Bush(31.6f, -12.8f, 0f); k.Bush(28f, -23f, 20f); k.Put("con_cone", 21.4f, -17.4f); k.Put("con_cone", 21.4f, -20.6f); k.Put("tyres", 15.2f, -16.6f); k.Put("crate", 16.4f, -16.2f, 20f);
        k.Streetlamp(-4.6f, -29f, 60f, bulb, 14f); k.Streetlamp(14f, -20.6f, 30f, bulb, 14f); k.Streetlamp(-18.6f, -8.4f, 40f, bulb, 14f); k.Streetlamp(19.6f, 6f, 90f, bulb, 14f); k.Streetlamp(20.4f, 25.6f, -60f, blue, 14f); k.Streetlamp(-22.6f, 25.4f, 140f, blue, 14f);
        k.Lamp(-8f, 2.7f, -17.4f, 6f, 8f, rose, false); k.Lamp(9f, 2.7f, -14.2f, 6f, 8f, blue, false); k.Lamp(0f, 3.6f, -22f, 7f, 10f, bulb, false); k.Lamp(0f, 3.6f, 22.4f, 6f, 10f, bulb, false); k.Lamp(-13.4f, 2.7f, -19.8f, 5f, 7f, bulb, false);
        k.Camera(1.9f, 3.4f, -9.1f, 170f); k.Camera(-1.6f, 3.3f, 18.5f, 180f); k.Camera(16.6f, 3f, 31.6f, 215f); k.Camera(-19.6f, 3f, 31.6f, 145f); k.Camera(5.3f, 4.2f, -24.7f, 0f);

        // The town the circus came to
        k.Forest(30, 0f, 0f, 50f, 48f, 20f, 160f, "tree", "pine", "tree"); k.Forest(18, 0f, 0f, 50f, 48f, 205f, 330f, "tree", "tree", "pine");
        k.Tower(-52f, -62f, 16f, 12f, 12f, "tan", "red_dark", true); k.Tower(-24f, -64f, 14f, 12f, 16f, "maroon", "charcoal", true); k.Tower(22f, -64f, 18f, 12f, 11f, "cream", "leaf_dark", true); k.Tower(62f, -44f, 14f, 14f, 15f, "tan", "charcoal", true); Hills(k, "leaf_dark", 118f);
        k.Wild(53, 50, -34f, -32f, 34f, 33f, "grass_tall", "flowers", "grass_tall"); k.Lawn(-48f, -46f, 48f, 48f);
        k.Sky(new Rect(-37f, -35f, 74f, 71f), true, false, Weather.EKind.Sunny, Weather.EKind.Breezy, Weather.EKind.Fog, Weather.EKind.Rain, Weather.EKind.Storm);
        Getaway car = k.Vehicle("clown_car", 18.4f, -19f, 90f, new Vector3(0f, 1.55f, -0.12f), "Squeeze into the clown car", "Take the clown car behind the ticket booth. Honk if you must.", 0f, 0f, 0f, false, 12f);
        End(k, "Circus", car, k.Point("Checkout", 3f, -20.6f, -90f), k.Point("Exit", 0f, -29f, 0f), bag, k.Area(0f, -16f, 6f, 10f), k.Area(0f, -4f, 3.4f, 7f), k.Area(0f, 13.6f, 3f, 7f), k.Area(9.6f, 4.6f, 6f, 1.8f), k.Area(-9.6f, 5.6f, 6f, 2f), k.Area(-18f, 8f, 2.4f, 4f), k.Area(-14f, -10.6f, 6f, 2.4f), k.Area(-0.4f, 26f, 4f, 9f), k.Area(-13f, 25.4f, 3f, 1.4f), k.Area(10f, 27f, 5f, 1.6f), k.Area(18.4f, 13f, 2f, 7f), k.Area(27f, 9.2f, 5f, 1f));
    }
}
