using System.Collections.Generic;
using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- the pier the storm broke in two
    public static void FishingPier()
    {
        PlaceKit k = Begin("FishingPier", -9f, -23.6f, 40f);
        Sky("FishingPier", 13f, 222f, C(1f, 0.79f, 0.58f), 1.35f, C(0.56f, 0.55f, 0.68f), C(0.60f, 0.51f, 0.50f), C(0.32f, 0.33f, 0.38f), C(0.34f, 0.46f, 0.72f), C(0.98f, 0.76f, 0.62f), 0f, C(0.94f, 0.80f, 0.73f), 40f, 150f);
        const float sea = -1.15f;
        k.Ground(-160f, -160f, 160f, -16f, "grass"); k.Ground(-160f, -16f, 160f, 170f, "teal", sea);
        k.Bounds(-27f, -27.5f, 27f, 33f);
        k.Road(-160f, 160f, -31.5f, 7f); k.Tiles(-46f, -28f, 46f, -16f, 2f, "tile_a", "tile_b", 0.012f);
        k.Box(new Vector3(0f, -0.62f, -15.94f), new Vector3(320f, 1.24f, 0.2f), "grey"); k.Box(new Vector3(0f, 0.03f, -16f), new Vector3(320f, 0.1f, 0.7f), "steel");

        // The middle of the pier fell into the sea, so everybody walks round: bait shop on the left, fish market on the right
        float[][] decks =
        {
            new[] { -3f, -16f, 3f, 8f }, new[] { -7f, -3f, -3f, 0.5f }, new[] { -23f, -7f, -7f, 8f }, new[] { -15.5f, 8f, -12.5f, 13.5f }, new[] { -14f, 12.5f, -11f, 18.5f }, new[] { -13f, 17.5f, -8f, 20.5f },
            new[] { -8f, 18f, 8f, 31f }, new[] { 3f, 2.5f, 9f, 6f }, new[] { 9f, 0f, 25f, 15f }, new[] { 15f, 15f, 18f, 19.5f }, new[] { 13f, 18.5f, 16.5f, 23f }, new[] { 8f, 22f, 14.5f, 25f },
        };
        FishingPierDecks(k, decks, -27f, -16f, 27f, 33f, sea, new Vector2(8f, 28.4f));
        for (int i = 0; i < 44; i++) { float x = -90f + i * 47f % 180f, z = i % 4 == 0 ? 9f + i * 7 % 9 : 36f + i * 31f % 80f; if (z > 33f || Mathf.Abs(x) < 5f) k.Box(new Vector3(x, sea + 0.03f, z), new Vector3(2.4f + i % 4, 0.03f, 0.2f), i % 3 == 0 ? "cream" : "white"); }
        for (int i = 0; i < 9; i++) k.Box(new Vector3(-1.4f + i % 3 * 1.4f, -1f, 9.2f + i * 1.0f), new Vector3(0.28f, 2.2f + i * 5 % 4 * 0.45f, 0.28f), "wood_dark", Quaternion.Euler(i * 7 % 5 * 4f - 8f, 0f, i * 11 % 7 * 3f - 9f));
        for (int i = 0; i < 5; i++) k.Box(new Vector3(-2f + i * 1.0f, -0.65f, 8.9f + i % 2 * 0.5f), new Vector3(0.7f, 0.1f, 2.6f), i % 2 == 0 ? "wood" : "card", Quaternion.Euler(34f + i * 4f, i * 9f - 15f, i * 5f - 9f));
        k.Put("canoe", 1.2f, 13.6f, 38f, sea - 0.32f, false); k.Put("barrel_blue", -2.2f, 15.4f, 20f, sea - 0.45f, false); k.Put("pier_gull", -1.4f, 11.2f, 100f, 0.62f, false);
        foreach (float x in new[] { -1.4f, 1.4f }) k.Put("barrier", x, 7.3f, 0f); k.Put("board_wanted", 0f, 6.95f, 180f, 1.15f, false, 0.4f);

        // The promenade
        foreach (float x in new[] { -3.5f, 3.5f }) { k.Box(new Vector3(x, 2.4f, -15.4f), new Vector3(0.45f, 4.8f, 0.45f), "white", null, true); k.Box(new Vector3(x, 4.95f, -15.4f), new Vector3(0.65f, 0.2f, 0.65f), "navy"); k.Put("pier_gull", x, -15.4f, x * 30f, 5.05f, false); }
        k.Put("sign_pier", 0f, -15.3f, 180f, 4.05f, false); k.Put("bunting", 0f, -12f, 0f, 0.6f, false); k.Put("lights_string", 0f, -6f, 0f, 0f, false);
        foreach (float x in new[] { -21f, 14f }) k.Streetlamp(x, -17.4f, 180f, C(1f, 0.80f, 0.55f), 9f);
        for (int i = 0; i < 9; i++) { float x = -25f + i * 6.2f; if (Mathf.Abs(x) < 4f) continue; k.Box(new Vector3(x, 0.35f, -16.7f), new Vector3(0.3f, 0.7f, 0.3f), "charcoal", null, true); k.Box(new Vector3(x, 0.72f, -16.7f), new Vector3(0.4f, 0.1f, 0.4f), "charcoal"); }
        k.Put("bench", -16f, -17.8f, 0f); k.Put("bench", 9f, -17.8f, 0f); k.Put("bin", 11f, -17.8f); k.Put("bin", -5.4f, -17.2f); k.Put("mailbox", 5.6f, -26.6f, 180f); k.Put("bicycle", -12.4f, -17.9f, 85f);
        k.Put("ice_chest", 16.6f, -17.8f, 180f); k.Put("van", 21.6f, -23.4f, 60f); k.Put("lobster_pots", 24.4f, -18.6f, -60f); k.Put("moving_boxes", 18.4f, -21.4f, 20f); k.Put("car_navy", -20f, -30f, 90f); k.Put("car_cream", 10f, -33f, -90f);
        k.Put("bell_buoy", -21.6f, -23f, 0f); k.Box(new Vector3(-21.6f, 0.06f, -23f), new Vector3(3.2f, 0.12f, 3.2f), "steel"); foreach (int i in new[] { 0, 1, 2, 3 }) k.Put("flowers", -21.6f + (i % 2 * 2 - 1) * 1.7f, -23f + (i / 2 * 2 - 1) * 1.7f, i * 80f, 0f, false);
        k.Table("table_plain", 3.6f, -21.4f, 160f, true, I("Crisps"), I("Soda")); k.Put("beach_umbrella", 3.6f, -21.4f, 0f, 0f, false);
        k.Bush(-15f, -22.4f, 20f); k.Bush(-3.6f, -25.4f, 80f); k.Bush(10.4f, -22.8f, -20f); k.Bush(15f, -26f, 10f); k.Bush(-25.2f, -18.6f, 80f);

        // The bait shop has its corner cut off for a porch
        k.Wall(-20.5f, -3.5f, -14.5f, -3.5f, 3.2f, "shirt_blue", "cream", false, PlaceKit.Window(1.4f, 4.6f, 1f, 2.4f)); k.Wall(-14.5f, -3.5f, -11.5f, -0.5f, 3.2f, "shirt_blue", "cream", false, PlaceKit.Door(1.2f, 3f, 2.4f));
        k.Wall(-11.5f, -0.5f, -11.5f, 5f, 3.2f, "shirt_blue", "cream", false, PlaceKit.Window(1.4f, 4.2f, 1f, 2.4f)); k.Wall(-11.5f, 5f, -20.5f, 5f, 3.2f, "shirt_blue", "cream", false, PlaceKit.Door(1.6f, 3.3f, 2.4f), PlaceKit.Window(5f, 7.4f, 1.2f, 2.4f));
        k.Wall(-20.5f, 5f, -20.5f, -3.5f, 3.2f, "shirt_blue", "cream", false, PlaceKit.Window(3f, 5.4f, 1.1f, 2.4f));
        k.Slab(-20.4f, -3.4f, -11.6f, 4.9f, 3.06f, 0.1f, "cream"); k.Gable(-20.5f, -3.5f, -11.5f, 5f, 3.3f, 2.1f, "red", "shirt_blue"); k.Tiles(-20.4f, -3.4f, -11.6f, 4.9f, 0.9f, "card", "wood", 0.052f);
        k.Box(new Vector3(-11.6f, 1.6f, -3.4f), new Vector3(0.18f, 3.2f, 0.18f), "white", null, true); k.Put("fish", -13.1f, -2.1f, 45f, 2.62f, false, 3.4f);
        k.Counter(-18.3f, 1.4f, 90f, 3.6f, 0.9f, 1f, "teal", "wood", false, I("Fish"), I("Soda"), I("Fish")); k.Put("radio", -18.4f, 3.05f, 60f, 1f, false); k.LowShelf(-15f, 0.4f, 25f, I("Can"), I("Crisps"), I("Soda"));
        k.Put("fridge_soda", -18.9f, -2.9f, 0f); k.Coats(-12.8f, 2.6f, 10f); k.Put("cork_board", -20.34f, 3.4f, 90f, 1.8f, false, 0.8f); k.Put("barrel_red", -19.9f, 4.3f); k.Put("stool", -19.6f, 0.8f); k.Put("kitty_grey", -18.3f, -0.05f, 70f, 1f, false);
        k.Lamp(-16f, 3.02f, 1f, 5f, 9f, C(1f, 0.84f, 0.6f));
        k.Put("net_rack", -17f, -5.6f, 0f, 0f, false); k.Hide(-17f, -5.6f, 2.4f, 1.1f, false); k.Put("lobster_pots", -21.9f, -4.6f, 80f); k.Put("lobster_pots", -8.6f, 5.2f, 200f); k.Put("crate", -8.4f, 6.9f, 12f); k.Put("tyres", -21.9f, 6.9f); k.Put("bench", -9.9f, 2.6f, 90f);
        k.Put("net_rack", -9f, -5.4f, 90f, 0f, false); k.Hide(-9f, -5.4f, 2.4f, 1.1f, false, 90f); k.Put("surfboards", -11.2f, 3.6f, 90f); k.Put("pier_gull", -14.2f, 7.6f, 10f, 0.05f, false); k.Put("board_cup", -16f, 5.18f, 0f, 2.75f, false, 0.4f);

        // The fish market: a roof on posts and slabs of ice in a pinwheel
        foreach (float x in new[] { 11.2f, 17f, 22.8f }) foreach (float z in new[] { 2f, 12.6f }) { k.Box(new Vector3(x, 1.8f, z), new Vector3(0.22f, 3.6f, 0.22f), "white", null, true); k.Box(new Vector3(x, 3.3f, z), new Vector3(1.2f, 0.12f, 0.12f), "white"); }
        k.Gable(10.8f, 1.6f, 23.2f, 13f, 3.6f, 1.9f, "teal", "cream"); foreach (float z in new[] { 2f, 12.6f }) k.Box(new Vector3(17f, 3.55f, z), new Vector3(12.2f, 0.2f, 0.2f), "white");
        k.Stand("fish_slab", 14f, 5.4f, 180f, 0.9f, 2.2f, 0.22f, false, 1.2f, I("Fish")); k.Stand("fish_slab", 21.4f, 5.4f, -90f, 0.9f, 2.2f, 0.22f, false, 1.2f, I("Fish"), I("Can")); k.Stand("fish_slab", 20f, 10.6f, 0f, 0.9f, 2.2f, 0.22f, false, 1.2f, I("Fish")); k.Stand("fish_slab", 12.8f, 9.8f, 90f, 0.9f, 2.2f, 0.22f, false, 1.2f, I("Fish"), I("Soda"));
        k.Counter(17f, 8f, 0f, 2.6f, 0.9f, 1f, "navy", "steel", true, I("Can"), I("Crisps")); k.Put("cooler", 23.6f, 8.8f, 90f); k.Put("crate", 24.2f, 2.4f, 8f); k.Put("crate", 24.2f, 3.3f, -10f); k.Put("crate", 24.2f, 2.8f, 30f, 0.8f); k.Put("barrel_blue", 10f, 13.8f); k.Put("barrel_blue", 10.7f, 14.3f);
        k.Put("trolley", 18.9f, 3.4f, 40f); k.Put("lobster_pots", 23.6f, 14f, 175f); k.Put("net_rack", 12.6f, 1.25f, 0f, 0f, false); k.Hide(12.6f, 1.25f, 2.4f, 1.1f, false); k.Put("net_rack", 24f, 10.6f, 90f, 0f, false); k.Hide(24f, 10.6f, 2.4f, 1.1f, false, 90f); k.Put("bin", 9.7f, 7f);
        k.Lamp(17f, 3.5f, 5f, 4f, 8f, C(1f, 0.92f, 0.78f)); k.Lamp(17f, 3.5f, 10.4f, 4f, 8f, C(1f, 0.92f, 0.78f)); k.Camera(22.5f, 3.2f, 12.2f, 225f);
        foreach (Vector4 c in new[] { new Vector4(15.8f, 4.0f, 200f, 0.05f), new Vector4(18.6f, 12.3f, 150f, 0.05f), new Vector4(11.4f, 7.8f, 80f, 0.05f), new Vector4(-6f, 1.9f, 260f, 0.05f), new Vector4(5f, 28.4f, 30f, 0.05f) }) k.Put("kitty_ginger", c.x, c.y, c.z, c.w, false);
        foreach (Vector4 g in new[] { new Vector4(13f, 7f, 40f, 5.0f), new Vector4(17f, 3f, 80f, 5.62f), new Vector4(17f, 9f, -60f, 5.62f), new Vector4(-16f, 1f, 20f, 5.62f), new Vector4(-5.2f, 24.8f, 200f, 0.05f), new Vector4(19.6f, 0.9f, 170f, 0.05f), new Vector4(-1.8f, 4f, 120f, 0.05f), new Vector4(2.1f, -4f, -70f, 0.05f), new Vector4(14.4f, 20.2f, 10f, 0.05f) }) k.Put("pier_gull", g.x, g.y, g.z, g.w == 5.0f ? 4.35f : g.w, false);

        // Along the way out
        k.Put("bench", -2.2f, -8.4f, 90f); k.Put("lobster_pots", 1.9f, -11f, 95f); k.Put("net_rack", 1.9f, -0.8f, 90f, 0f, false); k.Hide(1.9f, -0.8f, 2.4f, 1.1f, false, 90f); k.Put("cooler", -2.4f, 2.6f, 90f); k.Put("crate", -2.4f, 5.4f, 10f); k.Put("stool", -1.7f, 1.4f);
        void Rod(float x, float z, float turn) { Quaternion q = Quaternion.Euler(0f, turn, 0f); k.Box(new Vector3(x, 1.5f, z) + q * new Vector3(0f, 0f, 0.9f), new Vector3(0.035f, 0.035f, 2.8f), "wood_dark", q * Quaternion.Euler(-32f, 0f, 0f)); k.Box(new Vector3(x, 0.55f, z) + q * new Vector3(0f, 0f, 2.05f), new Vector3(0.012f, 3.4f, 0.012f), "white"); }
        Rod(-3f, 2.6f, -90f); Rod(3f, -6f, 90f); Rod(-4f, 31f, 0f); Rod(2.6f, 31f, 0f); Rod(4.4f, 31f, 0f); Rod(-15.5f, 10.6f, -90f);

        // The head of the pier: today is the fishing contest
        k.Wall(-6.6f, 27f, -2.6f, 27f, 2.8f, "wood_dark", "wood", false, PlaceKit.Door(1.1f, 2.8f, 2.3f)); k.Wall(-2.6f, 27f, -2.6f, 30f, 2.8f, "wood_dark", "wood", false, PlaceKit.Door(0.7f, 2.3f, 2.3f)); k.Wall(-2.6f, 30f, -6.6f, 30f, 2.8f, "wood_dark", "wood", false); k.Wall(-6.6f, 30f, -6.6f, 27f, 2.8f, "wood_dark", "wood", false, PlaceKit.Window(0.8f, 2.2f, 1.2f, 2.2f));
        k.Gable(-6.6f, 27f, -2.6f, 30f, 2.9f, 1.3f, "charcoal", "wood_dark"); k.Counter(-5.9f, 29.4f, 180f, 1.2f, 0.7f, 0.9f, "wood", "card", false, I("Fish")); k.Lamp(-4.6f, 2.7f, 28.6f, 4f, 6f, C(1f, 0.66f, 0.36f), false);
        for (int i = 0; i < 5; i++) k.Put("fish", -6f + i * 0.62f, 28.4f, 90f, 2.25f, false, 1.3f);
        k.Table("table_farm", 1.8f, 24.6f, 180f, true, I("Fish"), I("Soda")); k.Put("tent_teal", 1.8f, 24.6f, 0f, 0f, false);
        k.Box(new Vector3(5.4f, 1.2f, 20.4f), new Vector3(0.14f, 2.4f, 0.14f), "wood_dark", null, true); k.Box(new Vector3(5.4f, 2.4f, 20.4f), new Vector3(2.2f, 0.12f, 0.12f), "brass", Quaternion.Euler(0f, 20f, 9f)); k.Put("fish", 4.5f, 20.1f, 20f, 1.62f, false, 2.6f); k.Put("bag", 6.35f, 20.72f, 20f, 1.9f, false, 0.8f);
        k.Put("trophy", 1.8f, 19.2f, 0f, 0.96f, false, 1.6f); k.Put("pedestal", 1.8f, 19.2f, 180f); k.Put("bench", -4.6f, 21.4f, 70f); k.Put("bench", -1.6f, 19.4f, 0f); k.Put("net_rack", -5.2f, 24.6f, 20f, 0f, false); k.Hide(-5.2f, 24.6f, 2.4f, 1.1f, false, 20f); k.Put("lobster_pots", 6.6f, 30f, 180f); k.Put("barrel_red", 0.6f, 30.2f); k.Put("crate", 3.4f, 30.2f, 20f); k.Put("lights_string", 1f, 26.8f, 0f, 0f, false); k.Fort(6.2f, 25.6f, 90f);
        k.Put("barrel_blue", 9f, 22.8f); k.Put("crate", -8.8f, 18.2f, 8f); k.Put("lobster_pots", -11.7f, 14.4f, -90f);

        // The town, the far shore and other boats
        string[] wall = { "cream", "shirt_blue", "tan", "white", "teal", "mustard", "cream" };
        for (int i = 0; i < 9; i++) { k.Tower(-46f + i * 11.5f, -43f - i % 2 * 3f, 8.6f, 9f, 7f + i * 5 % 4 * 1.6f, wall[i % 7], i % 2 == 0 ? "red" : "maroon", false); k.Gable(-50.3f + i * 11.5f, -47.5f - i % 2 * 3f, -41.7f + i * 11.5f, -38.5f - i % 2 * 3f, 7.4f + i * 5 % 4 * 1.6f, 2.6f, i % 2 == 0 ? "red" : "maroon", wall[i % 7]); }
        for (int i = 0; i < 5; i++) k.Hill(-110f + i * 55f, -112f, 40f, 14f + i % 3 * 5f, i % 2 == 0 ? "leaf_dark" : "grass"); k.Hill(-104f, 90f, 40f, 15f, "leaf_dark"); k.Hill(-72f, 118f, 30f, 9f, "olive"); k.Hill(112f, 104f, 34f, 12f, "leaf_dark");
        k.Put("pier_boat", 42f, 46f, -60f, sea - 0.4f, false); k.Put("pier_boat", -34f, 62f, 110f, sea - 0.4f, false); k.Put("pier_boat", -30f, 12f, 175f, sea - 0.4f, false); k.Put("bell_buoy", 22f, 40f, 0f, sea - 0.45f, false); k.Put("bell_buoy", -14f, 44f, 0f, sea - 0.45f, false);
        k.Wild(71, 24, -60f, -58f, 60f, -36f, "flowers", "grass_tall", "bush"); k.Lawn(-60f, -58f, 60f, -35.4f);
        k.Sky(new Rect(-32f, -32f, 64f, 68f), false, false, Weather.EKind.Breezy, Weather.EKind.Fog, Weather.EKind.Sunny, Weather.EKind.Rain, Weather.EKind.Cloudy);
        Getaway boat = k.Vehicle("pier_boat", 9.7f, 28.7f, 0f, new Vector3(0f, 4.6f, -6.6f), "Start the fishing boat", "Take the little fishing boat tied up at the end of the pier.", 3f, 0f, 0f, true, 11f);
        boat.transform.position += Vector3.down * 1.5f;
        End(k, "FishingPier", boat, k.Point("Checkout", 17f, 6.6f, 180f), k.Point("Exit", 0f, -25.4f, 0f), null, k.Area(0f, -21f, 40f, 6f), k.Area(0f, -4f, 3f, 18f), k.Area(17f, 7f, 10f, 9f), k.Area(0.6f, 22f, 10f, 5f), k.Area(-14.6f, 2.4f, 4f, 3f), k.Area(-9.5f, 0f, 2f, 8f));
    }

    /// <summary>Planks, piles and rails for a pier made of overlapping rectangles, and the sea everywhere else.</summary>
    private static void FishingPierDecks(PlaceKit k, float[][] decks, float x0, float z0, float x1, float z1, float sea, Vector2 gangway)
    {
        const float cell = 0.5f;
        int w = Mathf.RoundToInt((x1 - x0) / cell), h = Mathf.RoundToInt((z1 - z0) / cell);
        bool Dry(float x, float z) { if (z < z0) return true; foreach (float[] d in decks) if (x > d[0] && z > d[1] && x < d[2] && z < d[3]) return true; return false; }
        var wet = new bool[w, h];
        for (int i = 0; i < w; i++) for (int j = 0; j < h; j++) wet[i, j] = !Dry(x0 + (i + 0.5f) * cell, z0 + (j + 0.5f) * cell);
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                if (!wet[i, j]) continue;
                int a = i, b = j + 1;
                while (a < w && wet[a, j]) a++;
                for (bool more = true; more && b < h; ) { for (int q = i; q < a; q++) if (!wet[q, b]) more = false; if (more) b++; }
                for (int p = i; p < a; p++) for (int q = j; q < b; q++) wet[p, q] = false;
                k.Collider(new Vector3(x0 + (i + a) * cell / 2f, 1f, z0 + (j + b) * cell / 2f), new Vector3((a - i) * cell, 4f, (b - j) * cell), Quaternion.identity, 2);
            }

        for (int n = 0; n < decks.Length; n++)
        {
            float[] d = decks[n]; float sx = d[2] - d[0], sz = d[3] - d[1], top = 0.045f - n % 3 * 0.004f; bool alongZ = sz > sx; int count = Mathf.RoundToInt((alongZ ? sz : sx) / 0.62f); float step = (alongZ ? sz : sx) / count;
            k.NoGrass(d[0], d[1], d[2], d[3]);
            for (int i = 0; i < count; i++)
            {
                float o = (i + 0.5f) * step; string color = (i * 5 + n) % 9 == 0 ? "wood_dark" : (i * 7 + n) % 4 == 0 ? "tan" : (i + n) % 3 == 0 ? "card" : "wood";
                k.Box(alongZ ? new Vector3(d[0] + sx / 2, top - 0.05f, d[1] + o) : new Vector3(d[0] + o, top - 0.05f, d[1] + sz / 2), alongZ ? new Vector3(sx, 0.1f, step - 0.035f) : new Vector3(step - 0.035f, 0.1f, sz), color);
            }
            k.Box(new Vector3(d[0] + sx / 2, -0.17f, d[1] + sz / 2), new Vector3(sx - 0.1f, 0.2f, sz - 0.1f), "wood_dark");
            // Piles and rails, only where there is water next to the edge
            for (int side = 0; side < 4; side++)
            {
                bool vertical = side < 2; float edge = side == 0 ? d[0] : side == 1 ? d[2] : side == 2 ? d[1] : d[3], sign = side % 2 == 0 ? -1f : 1f, from = vertical ? d[1] : d[0], to = vertical ? d[3] : d[2], start = from;
                for (float t = from; t <= to + 0.01f; t += cell)
                {
                    float m = t + cell / 2; Vector2 p = vertical ? new Vector2(edge + sign * 0.2f, m) : new Vector2(m, edge + sign * 0.2f);
                    bool open = t < to - 0.01f && !Dry(p.x, p.y) && (p - gangway).magnitude > 1.5f;
                    if (open) continue;
                    if (t - start > 0.6f)
                    {
                        float mid = (start + t) / 2, length = t - start; int posts = Mathf.Max(1, Mathf.RoundToInt(length / 2.4f));
                        Vector3 At(float u, float y) => vertical ? new Vector3(edge - sign * 0.09f, y, u) : new Vector3(u, y, edge - sign * 0.09f);
                        foreach (float y in new[] { 0.55f, 1.02f }) k.Box(At(mid, y), vertical ? new Vector3(0.07f, 0.09f, length) : new Vector3(length, 0.09f, 0.07f), y > 1f ? "white" : "wood");
                        for (int i = 0; i <= posts; i++) { float u = Mathf.Lerp(start + 0.1f, t - 0.1f, i / (float)posts); k.Box(At(u, (1.12f + sea - 1f) / 2), new Vector3(0.17f, 1.12f - sea + 1f, 0.17f), i % 3 == 1 ? "wood_dark" : "wood"); k.Box(At(u, 1.15f), new Vector3(0.21f, 0.06f, 0.21f), "white"); }
                    }
                    start = t + cell;
                }
            }
        }
    }
}
