using System;
using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- Maple Lane: a round street, and the kids' stall in the middle of it
    public static void LemonadeLane()
    {
        PlaceKit k = Begin("LemonadeLane", -9.4f, -20.4f, 28f);
        Sky("LemonadeLane", 58f, 24f, C(1f, 0.96f, 0.84f), 1.6f, C(0.62f, 0.70f, 0.80f), C(0.62f, 0.60f, 0.50f), C(0.42f, 0.42f, 0.30f), C(0.12f, 0.46f, 0.86f), C(0.46f, 0.78f, 0.96f), 0f, C(0.86f, 0.95f, 0.98f), 55f, 170f);
        k.Ground(-120f, -120f, 120f, 120f, "grass"); k.Bounds(-34f, -23.5f, 34f, 37f); Hills(k, "grass", 116f);
        const float cz = 4f;
        Vector2 V(float x, float z) => new Vector2(x, z);
        Vector3 Polar(float bearing, float radius) => new Vector3(Mathf.Sin(bearing * Mathf.Deg2Rad) * radius, 0f, cz + Mathf.Cos(bearing * Mathf.Deg2Rad) * radius);

        // Lollipop-shaped street: a stem from the south, a round end, and a green island
        k.Disc(0f, cz, 12.2f, 12.2f, "tile_b", 0.010f, 0f); k.Ground(-5.4f, -90f, 5.4f, -6f, "tile_b", 0.008f); k.Disc(0f, cz, 10.2f, 10.2f, "charcoal", 0.022f, 0f); k.Ground(-3.4f, -90f, 3.4f, -4.6f, "charcoal", 0.020f);
        k.Road(-110f, 110f, -31f, 6f); k.Junction(-5.6f, -37f, 5.6f, -25f); k.Lane(0f, 6.8f, -90f, -35f); k.Lane(0f, 6.8f, -27f, -9f); for (int i = 0; i < 20; i++) if (i < 11 || i > 13) k.Ground(-0.07f, -76f + i * 3.6f, 0.07f, -74.2f + i * 3.6f, "cream", 0.03f);
        k.Disc(0f, cz, 3.9f, 3.9f, "cream", 0.030f, 0f); k.Disc(0f, cz, 3.6f, 3.6f, "grass", 0.036f, 0f);
        for (int i = 0; i < 5; i++) { k.Ground(-2.8f + i * 1.2f, -8.6f, -2.2f + i * 1.2f, -6.2f, "cream", 0.031f); k.Disc(6.3f + i % 2 * 0.5f, 1.2f + i * 0.9f, 0.32f, 0.32f, new[] { "red", "mustard", "lip1", "shirt_blue", "cream" }[i], 0.032f, 0.1f); }        // a crossing, and chalk drawings

        // Four houses look at the island, two more line the stem. Every garage by the island has a back door
        var west = LemonadeLaneHouse(k, Polar(-97f, 21.4f), 83f, "shirt_blue", "navy", "red", true, true);
        var northWest = LemonadeLaneHouse(k, Polar(-39f, 21.4f), 141f, "lip1", "maroon", "teal", false, true);
        var northEast = LemonadeLaneHouse(k, Polar(39f, 21.4f), 219f, "mustard", "red_dark", "navy", true, true);
        var east = LemonadeLaneHouse(k, Polar(97f, 21.4f), 277f, "cream", "teal", "orange", false, true);
        LemonadeLaneHouse(k, new Vector3(-20.6f, 0f, -14.4f), 90f, "leaf", "wood_dark", "cream", true, false); LemonadeLaneHouse(k, new Vector3(20.6f, 0f, -14.4f), -90f, "tile_a", "leaf_dark", "red", false, false);
        void At(Func<float, float, Vector3> house, float turn, string model, float x, float z, float more = 0f, float y = 0f, bool solid = true, float scale = 1f) { Vector3 p = house(x, z); k.Put(model, p.x, p.z, turn + more, y, solid, scale); }
        foreach (float b in new[] { -97f, -39f, 39f, 97f }) { Vector3 a = Polar(b, 11.4f), c = Polar(b, 17.6f); k.Path("tan", 1.6f, V(a.x, a.z), V(c.x, c.z)); }

        // The island: the stall, its staff's chairs, and a maple for shade
        k.Stand("lemonade_stand", 0.3f, 3.1f, 180f, 0.90f, 2.2f, 0.2f, false, 1f, I("Lemonade"));
        k.Tree("tree", -1.2f, 6.1f, 0.95f); k.Put("chair_red", 1.0f, 4.6f, 170f, 0f, true, 0.8f); k.Put("chair", -0.2f, 4.7f, 200f, 0f, true, 0.8f); k.Put("teddy", -0.2f, 4.7f, 200f, 0.38f, false, 1.1f); k.Put("cooler", 2.1f, 4.2f, 60f); k.Put("crate", -1.9f, 3.4f, 14f); k.Put("lemonade", -1.9f, 3.4f, 0f, 0.8f, false); k.Bush(1.4f, 6.4f, 20f, 0.9f); k.Put("flowers", -2.6f, 4.8f, 0f, 0f, false); k.Put("flowers", 2.7f, 5.6f, 70f, 0f, false); k.Put("balloons", 2.0f, 2.4f, 0f, 0f, false);

        // West: the pool, with the towels still warm. The garage is where the lemonade comes from
        Vector3 g = west(-4.7f - 1.35f, -0.4f); k.Table("table_farm", g.x, g.z, 83f + 90f, false, I("Lemonade"), I("Soda"));
        At(west, 83f, "crate", -3.1f, -2.7f, 8f); At(west, 83f, "crate", -3.1f, 2.2f, -6f); At(west, 83f, "barrel_blue", -6.3f, 2.4f);
        k.Put("paddling_pool", -29.6f, 9.4f, 20f); k.Put("lounger", -30.8f, 13.0f, 200f); k.Put("lounger", -29.0f, 13.2f, 185f); k.Put("beach_umbrella", -29.9f, 13.3f, 0f, 0f, false); k.Put("cooler", -27.6f, 12.4f, 30f);
        k.Table("table_plain", -29.4f, -4.6f, 20f, true, I("Cookies"), I("IceCream")); k.Put("chair", -30.8f, -3.0f, 160f); k.Bush(-32.2f, 5.2f, 90f); k.Bush(-27.4f, -8.2f, 10f);

        // North-west: a trampoline, and cookies cooling behind the kitchen
        k.Put("trampoline", -20.4f, 31.2f, 0f, 0f, false); foreach (int i in new[] { 0, 1, 2, 3, 4, 5 }) { Vector3 leg = Quaternion.Euler(0f, 90f + i * 60f, 0f) * Vector3.forward * 1.68f; k.Collider(new Vector3(-20.4f + leg.x, 1.2f, 31.2f + leg.z), new Vector3(0.12f, 2.4f, 0.12f), Quaternion.identity); }
        k.KeepOut(k.Point("Trampoline", -20.4f, 31.2f, 0f), Vector3.up, new Vector3(3.6f, 2.4f, 3.6f));
        g = northWest(-1.6f, -4.05f); k.Counter(g.x, g.z, 141f + 180f, 2.8f, 0.7f, 0.95f, "wood", "white", false, I("Cookies"));
        At(northWest, 141f, "fridge_home", 6.2f, 2.4f, -90f); At(northWest, 141f, "moving_boxes", 6.0f, -2.6f, 0f); g = northWest(3.45f, 0.2f); k.Coats(g.x, g.z, 141f); At(northWest, 141f, "bicycle", 6.3f, 0f, 4f);
        k.Put("picnic", -25.6f, 25.6f, 40f); k.Put("umbrella_teal", -25.6f, 25.6f, 0f, 0f, false); k.Bush(-30.6f, 30.6f, 50f); k.Bush(-13.4f, 29.4f, 20f); k.Put("log_seat", -14.4f, 34.2f, 15f);

        // North-east: somebody's barbecue
        k.Put("bbq_grill", 15.2f, 31.6f, 200f); k.Stand("picnic", 20.4f, 31.0f, 15f, 0.76f, 1.6f, 0.2f, true, 1.1f, I("Lemonade"), I("Burger")); k.Table("table_farm", 25.0f, 26.6f, 230f, true, I("Cookies"), I("Lemonade"), I("Pie")); k.Put("lights_string", 19.4f, 34.4f, 4f, 0f, false); k.Put("bunting", 24.6f, 30.8f, 60f, 0f, false);
        k.Put("chair_red", 17.4f, 33.6f, 160f); k.Put("chair", 22.8f, 33.4f, 215f); k.Put("cooler", 13.4f, 32.4f, 10f); k.Put("radio", 13.4f, 32.4f, 170f, 0.46f, false); k.Bush(28.8f, 32.4f, 40f); k.Bush(12.2f, 28.4f, 0f); k.Put("kitty_ginger", 22.4f, 27.8f, 200f, 0f, false);
        At(northEast, 219f, "tyres", -6.2f, 2.5f); At(northEast, 219f, "scooter", -5.9f, 0f, 8f); At(northEast, 219f, "barrel_red", -6.4f, -2.8f); At(northEast, 219f, "crate", -3.2f, 0.6f, 10f); At(northEast, 219f, "crate", -3.2f, 0.6f, 30f, 0.8f);

        // East: a vegetable patch as tall as a burglar, watched by nobody with a brain
        for (int i = 0; i < 6; i++) k.Put("corn", 29.4f + i % 2 * 2f, 6.6f + i / 2 * 1.5f, i * 90f % 180f, 0f, false); k.Hide(30.4f, 8.1f, 4f, 4.5f, true);
        k.Put("scarecrow", 27.8f, 12.6f, 250f); k.Ground(28f, -7f, 32f, -3f, "soil", 0.02f); for (int i = 0; i < 9; i++) k.Put("pumpkin", 28.7f + i % 3 * 1.3f, -6.2f + i / 3 * 1.2f, i * 50f, 0f, false, 1f + i % 4 * 0.35f); k.Put("barrel_blue", 27.2f, -3.2f); k.Bush(31.4f, 1.2f, 90f);
        g = east(6.2f, 0.5f); k.Table("table_plain", g.x, g.z, 277f - 90f, false, I("Cookies"), I("Candy"), I("Lemonade")); At(east, 277f, "wardrobe", 3.1f, -1.4f, 90f, 0f, true, 0.8f); At(east, 277f, "surfboards", 3.2f, 1.6f, 90f, 0f, true, 0.8f);

        // North path between the gardens, with a chicken problem
        k.Path("tan", 2f, V(0f, 15f), V(1.4f, 22f), V(-1f, 29f), V(0f, 35f)); k.Bush(-3.8f, 22f, 80f); k.Bush(4.6f, 25.6f, 100f); k.Put("bench", -3.6f, 32.4f, 80f); k.Tree("tree", 4.4f, 32f, 1.1f); k.Tree("tree", -5.6f, 27.4f, 0.8f); for (int i = 0; i < 5; i++) k.Put("chicken", 1f + i * 37f % 4f, 26f + i * 23f % 6f, i * 71f, 0f, false);
        k.Fence(-9.2f, 36.2f, 9.2f, 36.2f); k.Fence(-33.2f, 36.2f, -9.2f, 36.2f, "hedge", 2.7f); k.Fence(9.2f, 36.2f, 33.2f, 36.2f, "hedge", 2.7f); foreach (int s in new[] { -1, 1 }) { k.Fence(s * 33.2f, -22f, s * 33.2f, 36.2f, "hedge", 2.7f); k.Fence(s * 9f, 30.6f, s * 9f, 36f); k.Fence(s * 27.2f, 17.4f, s * 33f, 19.8f); }

        // The round street belongs to the kids: a soapbox slalom, a hoop, hopscotch, and boxes that are clearly a castle
        k.Put("soapbox_cart", -7.6f, 6.4f, 160f); foreach (Vector3 p in new[] { new Vector3(-6.4f, 0f, 2.6f), new Vector3(-7.9f, 0f, 0.2f), new Vector3(-5.6f, 0f, -1.6f) }) k.Put("con_cone", p.x, p.z, p.z * 30f, 0f, false, 0.7f);
        k.Put("hoop_stand", 0.6f, 12.6f, 180f); k.Put("moving_boxes", 7.6f, 8.6f, 235f); k.Put("moving_boxes", 5.9f, 10.0f, 200f); k.Put("scooter", 8.6f, 3.4f, 60f, 0f, false);
        for (int i = 0; i < 8; i++) if (i % 3 == 1) { k.Ground(-5.05f, 9.2f + i * 0.46f, -4.63f, 9.62f + i * 0.46f, "lip1", 0.031f); k.Ground(-4.55f, 9.2f + i * 0.46f, -4.13f, 9.62f + i * 0.46f, "mustard", 0.031f); } else k.Ground(-4.8f, 9.2f + i * 0.46f, -4.38f, 9.62f + i * 0.46f, i % 2 == 0 ? "cream" : "shirt_blue", 0.031f);
        k.Put("gnome_wave", -14.9f, 7.4f, 100f, 0f, false); k.Put("gnome_fish", -28.0f, 8.0f, 60f, 0f, false); k.Put("gnome_thief", 14.8f, 0.8f, 260f, 0f, false); k.Put("garden_mower", 17.6f, -2.6f, 120f); k.Put("garden_can", 27.4f, -7.4f, 30f, 0f, false);
        k.Put("dog_kennel", -13.8f, 19.4f, 140f); k.Put("play_slide", 28.6f, 18.4f, 250f); k.Put("washing_line", -29.4f, -13.8f, 0f, 0f, false); k.Put("zoo_flamingo_bow", 10.6f, 18.0f, 200f, 0f, false, 0.6f); k.Put("topiary", -10.2f, 17.6f, 0f);

        // Front gardens and the stem
        foreach (float b in new[] { -116f, -68f, -22f, 22f, 68f, 116f }) { Vector3 p = Polar(b, 14.6f); k.Bush(p.x, p.z, b, 1f); }
        foreach (float b in new[] { -88f, -30f, 30f, 88f }) { Vector3 p = Polar(b, 12.9f); k.Put("mailbox", p.x, p.z, b + 180f); p = Polar(b - 17f, 13.4f); k.Put("flowers", p.x, p.z, b, 0f, false); }
        k.Put("car_navy", -7.2f, -14.8f, 178f); k.Put("bin", -8.2f, -11.8f); k.Put("bin", -8.9f, -11.9f, 30f); k.Put("car_cream", 11.6f, -8.8f, -96f); k.Put("sign_lane", 6.6f, -21.4f, 200f); k.Put("food_truck", 9.4f, -17.6f, -84f, 0f, true, 0.8f);
        k.Bush(-13.6f, -9.0f, 80f); k.Bush(-7.2f, -18.2f, 0f, 1f); k.Bush(7.0f, -13.2f, 80f, 1f); k.Bush(27.4f, -20.4f, 0f); k.Bush(-27.4f, -20.2f, 0f); k.Bush(26.6f, 21.6f, 60f); k.Bush(13.4f, -21.2f, 20f); k.Tree("tree", -12.6f, -20.8f, 1f); k.Tree("tree", 14.0f, -4.4f, 0.8f); k.Tree("tree", -13.4f, -4.6f, 0.9f); k.Streetlamp(-5.8f, -10.4f, 90f, C(1f, 0.9f, 0.7f), 0.1f); k.Put("streetlamp", 9.6f, 13.8f, 220f); k.Put("topiary", -7.0f, -21.6f);
        foreach (Vector3 t in new[] { new Vector3(-31.4f, 22.6f, 1.1f), new Vector3(31f, 22.4f, 1.2f), new Vector3(-31.6f, -11f, 1f), new Vector3(31.6f, -12f, 1.1f), new Vector3(-28.4f, 17.0f, 0.8f), new Vector3(10.8f, 34.6f, 0.9f) }) k.Tree("tree", t.x, t.y, t.z);

        // The rest of the suburb
        string[] walls = { "cream", "lip1", "shirt_blue", "mustard", "leaf" }, roofs = { "red_dark", "navy", "teal", "maroon", "wood_dark" };
        for (int i = 0; i < 9; i++) { float a = -112f + i * 28f; Vector3 p = Polar(a, 57f + i % 3 * 5f); k.Box(p + Vector3.up * 1.7f, new Vector3(11f, 3.4f, 8f), walls[i % 5], Quaternion.Euler(0f, 0f, 0f)); k.Gable(p.x - 5.5f, p.z - 4f, p.x + 5.5f, p.z + 4f, 3.4f, 3f, roofs[(i * 2) % 5], walls[i % 5]); k.Dress(p.x, p.z, 11f, 8f, 3.4f, walls[i % 5], i * 7 + 1, false); }
        k.Forest(34, 0f, 4f, 40f, 40f, -128f, 128f, "tree", "tree", "pine"); k.Wild(231, 60, -33f, -23f, 33f, 36f, "flowers", "grass_tall", "flowers"); k.Wild(232, 24, -60f, -58f, 60f, -36f, "flowers", "bush");
        k.Lawn(-48f, -46f, 48f, 50f, 0.17f); k.Sky(new Rect(-40f, -28f, 80f, 70f), false, false, Weather.EKind.Sunny, Weather.EKind.Breezy, Weather.EKind.Cloudy, Weather.EKind.Rain);
        Getaway car = k.Vehicle("pedal_car", 4.5f, -9.6f, 180f, new Vector3(0f, 1.45f, -1.7f), "Pedal off", "Take the little red pedal car at the bottom of the round street.", 0f, 0f, 0f, false, 6f);
        End(k, "LemonadeLane", car, k.Point("Checkout", 0.3f, 0.4f, 0f), k.Point("Exit", -1.6f, -21f, 0f), null, k.Area(0f, -2f, 13f, 6f), k.Area(0f, 11f, 11f, 5f), k.Area(0f, 30f, 7f, 7f), k.Area(20f, 28.8f, 13f, 8f), k.Area(-19f, 27f, 9f, 3f), k.Area(-29.4f, 1f, 5f, 10f), k.Area(0f, -14f, 9f, 12f));
    }

    /// <summary>A closed bungalow with a pitched roof and a garage on one side, turned any way. Gives back a function from house to world places.</summary>
    private static Func<float, float, Vector3> LemonadeLaneHouse(PlaceKit k, Vector3 at, float turn, string wall, string roof, string door, bool left, bool open)
    {
        Quaternion q = Quaternion.Euler(0f, turn, 0f);
        Vector3 P(float x, float z) => at + q * new Vector3(x, 0f, z);
        Vector3 U(float x, float y, float z) => at + q * new Vector3(x, y, z);
        void W(float ax, float az, float bx, float bz, string inside, params PlaceKit.Gap[] gaps) { Vector3 a = P(ax, az), b = P(bx, bz); k.Wall(a.x, a.z, b.x, b.z, 3.1f, wall, inside, false, gaps); }
        float b0 = left ? -2.5f : -5.5f, b1 = left ? 5.5f : 2.5f, g0 = left ? -6.9f : 2.5f, g1 = left ? -2.5f : 6.9f, mid = (b0 + b1) / 2f, gm = (g0 + g1) / 2f;
        W(b0, -3.5f, b1, -3.5f, "wall"); W(b1, -3.5f, b1, 3.5f, "wall"); W(b1, 3.5f, b0, 3.5f, "wall"); W(b0, 3.5f, b0, -3.5f, "wall");
        PlaceKit.Gap[] none = new PlaceKit.Gap[0], front = open ? new[] { PlaceKit.Door(0.5f, 3.9f, 2.5f) } : none, rear = open ? new[] { PlaceKit.Door(1.4f, 3f, 2.3f) } : none;
        W(g0, -3.5f, g1, -3.5f, "grey", rear); W(g1, 3.5f, g0, 3.5f, "grey", front); if (left) W(g0, 3.5f, g0, -3.5f, "grey"); else W(g1, -3.5f, g1, 3.5f, "grey");
        Vector3 f0 = U(g0, 0.03f, -3.5f), f1 = U(g0, 0.03f, 3.5f), f2 = U(g1, 0.03f, 3.5f), f3 = U(g1, 0.03f, -3.5f); k.Face("grey", f0, f1, f2, f3);
        float low = Mathf.Min(b0, g0) + 1.4f, high = Mathf.Max(b1, g1) - 1.4f;        // no lawn indoors
        foreach (float z in new[] { -2.1f, 0f, 2.1f }) { Vector3 a = P(low, z), b = P(high, z); k.Path("grey", 2.8f, new Vector2(a.x, a.z), new Vector2(b.x, b.z)); }
        Vector3 d0 = P(gm, 4.2f), d1 = P(gm, 9f); k.Path("grey", 3.2f, new Vector2(d0.x, d0.z), new Vector2(d1.x, d1.z));
        if (open) { k.Box(U(gm, 2.42f, 2.6f), new Vector3(3.3f, 0.08f, 1.6f), "white", q); Vector3 l = P(gm, 0f); k.Lamp(l.x, 2.98f, l.z, 5f, 8f, C(1f, 0.93f, 0.8f), true, turn); }
        else for (int i = 0; i < 4; i++) k.Box(U(gm, 0.34f + i * 0.6f, 3.66f), new Vector3(3.4f, 0.56f, 0.08f), i % 2 == 0 ? "white" : "cream", q);

        // Ceiling, roof, gables and chimney
        k.Box(U(0f + (g0 + b1 + b0 + g1) / 4f, 3.12f, 0f), new Vector3(12.4f, 0.12f, 7f), "wall", q, true);
        float middle = (Mathf.Min(b0, g0) + Mathf.Max(b1, g1)) / 2f, slope = Mathf.Atan2(2.3f, 3.5f) * Mathf.Rad2Deg;
        foreach (int s in new[] { -1, 1 })
        {
            k.Box(U(middle, 4.32f, s * 1.95f), new Vector3(13.2f, 0.16f, 4.75f), roof, q * Quaternion.Euler(s * slope, 0f, 0f), true);
            Vector3 a = U(middle + s * 6.2f, 3.1f, -3.5f), t = U(middle + s * 6.2f, 5.4f, 0f), c = U(middle + s * 6.2f, 3.1f, 3.5f); k.Face(wall, a, t, c); k.Face(wall, c, t, a);
        }
        k.Box(U(middle, 5.62f, 0f), new Vector3(13.3f, 0.14f, 0.3f), roof, q); k.Box(U(mid + 2.2f, 5.4f, -1.2f), new Vector3(0.9f, 2.2f, 0.8f), "red_dark", q); k.Box(U(mid + 2.2f, 6.55f, -1.2f), new Vector3(1.1f, 0.14f, 1f), "charcoal", q);

        // Front door under a little porch, windows with shutters all round
        k.Box(U(mid, 1.1f, 3.66f), new Vector3(1.05f, 2.2f, 0.1f), door, q); k.Box(U(mid, 1.12f, 3.63f), new Vector3(1.3f, 2.36f, 0.1f), "white", q); k.Box(U(mid + 0.38f, 1.05f, 3.74f), new Vector3(0.08f, 0.08f, 0.08f), "gold", q); k.Box(U(mid, 1.75f, 3.72f), new Vector3(0.6f, 0.4f, 0.03f), "iris_blue", q);
        k.Box(U(mid, 0.07f, 4.2f), new Vector3(2.2f, 0.14f, 1.2f), "tan", q, true); k.Box(U(mid, 2.62f, 4.15f), new Vector3(2.5f, 0.12f, 1.3f), roof, q); foreach (int s in new[] { -1, 1 }) k.Box(U(mid + s * 1.05f, 1.3f, 4.65f), new Vector3(0.12f, 2.6f, 0.12f), "white", q, true);
        void Pane(float x, float y, float z, float more, float wide)
        {
            Quaternion r = q * Quaternion.Euler(0f, more, 0f); Vector3 c = U(x, y, z), o = r * Vector3.forward, e = r * Vector3.right;
            k.Box(c + o * 0.02f, new Vector3(wide + 0.24f, 1.44f, 0.08f), "white", r); k.Box(c + o * 0.05f, new Vector3(wide, 1.2f, 0.06f), "iris_blue", r); k.Box(c + o * 0.08f, new Vector3(0.06f, 1.2f, 0.04f), "white", r); k.Box(c + o * 0.08f, new Vector3(wide, 0.06f, 0.04f), "white", r);
            foreach (int s in new[] { -1, 1 }) k.Box(c + o * 0.03f + e * s * (wide / 2f + 0.36f), new Vector3(0.42f, 1.5f, 0.07f), roof, r); k.Box(c + o * 0.16f + Vector3.down * 0.8f, new Vector3(wide + 0.3f, 0.22f, 0.3f), "wood", r); k.Box(c + o * 0.16f + Vector3.down * 0.66f, new Vector3(wide + 0.1f, 0.12f, 0.2f), "leaf", r);
        }
        foreach (int s in new[] { -1, 1 }) { Pane(mid + s * 2.5f, 1.65f, 3.63f, 0f, 1.5f); Pane(mid + s * 2.6f, 1.75f, -3.63f, 180f, 1.3f); }
        Pane(left ? 5.63f : -5.63f, 1.65f, 0f, left ? 90f : -90f, 1.8f);
        return P;
    }
}
