using UnityEngine;

public static partial class Places
{
    // The building is a pizza. Angles go counter-clockwise from the south, seen from above; i counts corners, 15 degrees each.
    private static Vector3 TvStationAt(float angle, float r, float x = 0f, float y = 0f) { float a = angle * Mathf.PI / 180f; return new Vector3(Mathf.Sin(a) * r + Mathf.Cos(a) * x, y, -Mathf.Cos(a) * r + Mathf.Sin(a) * x); }

    /// <summary>A piece of the round floor, the ceiling over it and the roof on top, from corner i to corner j.</summary>
    private static void TvStationSlice(PlaceKit k, int i, int j, float r0, float r1, float ceiling, string even, string odd, string under, string roof)
    {
        for (; i < j; i++)
        {
            Vector3 P(int c, float r, float y) => TvStationAt(c * 15f, r, 0f, y); float mid = (r0 + r1) / 2f;
            foreach (int half in new[] { 0, 1 }) { float a = half == 0 ? r0 : mid, b = half == 0 ? mid : r1; k.Face((i + half) % 2 == 0 ? even : odd, P(i + 1, a, 0.02f), P(i + 1, b, 0.02f), P(i, b, 0.02f), P(i, a, 0.02f)); }
            k.Face(under, P(i, r0, ceiling), P(i, r1, ceiling), P(i + 1, r1, ceiling), P(i + 1, r0, ceiling)); k.Face(roof, P(i + 1, r0, ceiling + 0.25f), P(i + 1, r1, ceiling + 0.25f), P(i, r1, ceiling + 0.25f), P(i, r0, ceiling + 0.25f));
        }
    }

    // ---------------------------------------------------------------- Channel 9, live at nine
    public static void TvStation()
    {
        PlaceKit k = Begin("TvStation", 4.6f, -29.6f, -10f);
        Sky("TvStation", 38f, 140f, C(0.62f, 0.70f, 1f), 0.42f, C(0.17f, 0.20f, 0.33f), C(0.20f, 0.18f, 0.30f), C(0.13f, 0.12f, 0.16f), C(0.015f, 0.02f, 0.07f), C(0.16f, 0.09f, 0.26f), 1f, C(0.10f, 0.08f, 0.18f), 55f, 190f);
        Color warm = C(1f, 0.82f, 0.58f), cold = C(0.70f, 0.86f, 1f), pink = C(1f, 0.55f, 0.80f), mint = C(0.60f, 1f, 0.86f), gold = C(1f, 0.76f, 0.40f);
        k.Ground(-130f, -130f, 130f, 130f, "grass"); k.Bounds(-34f, -33f, 34f, 34f); k.Road(-130f, 130f, -37.4f, 7f);
        PlaceKit.Gap D(float a, float b, float t = 2.6f) => PlaceKit.Door(a, b, t);
        PlaceKit.Gap G(float a, float b, float lo = 0.8f, float hi = 2.9f) => PlaceKit.Window(a, b, lo, hi);
        Vector3 At(float a, float r, float x = 0f, float y = 0f) => TvStationAt(a, r, x, y);
        GameObject Put(string model, float a, float x, float r, float turn = 0f, float y = 0f, bool solid = true, float scale = 1f) { Vector3 p = At(a, r, x); return k.Put(model, p.x, p.z, turn - a, y, solid, scale); }
        void Box(float a, float x, float y, float r, Vector3 size, string color, bool solid = false, float tilt = 0f) => k.Box(At(a, r, x, y), size, color, Quaternion.Euler(tilt, -a, 0f), solid);
        void Hide(float a, float x, float r, float sx, float sz, bool tall) { Vector3 p = At(a, r, x); k.Hide(p.x, p.z, sx, sz, tall, -a); }
        void Coats(float a, float x, float r) { Vector3 p = At(a, r, x); k.Coats(p.x, p.z, -a); }
        void Lamp(float a, float x, float y, float r, float power, float range, Color c) { Vector3 p = At(a, r, x); k.Lamp(p.x, y, p.z, power, range, c, false); }
        void Bench(float a, float x, float r, float turn, float length, string body, string top, bool both, params Item[] items) { Vector3 p = At(a, r, x); k.Counter(p.x, p.z, turn - a, length, 0.8f, 0.95f, body, top, both, items); }
        const float hub = 6.2f, mid = 17.5f, outer = 21.6f, low = 3.4f, high = 5.2f;

        // Walls: the rim, the ring corridor, six slices, and the control room where the olives go
        for (int i = 0; i < 24; i++)
        {
            Vector3 a = At(i * 15f, outer), b = At(i * 15f + 15f, outer); k.Wall(a.x, a.z, b.x, b.z, low + 0.3f, i % 2 == 0 ? "navy" : "navy_dark", "white", true, i == 0 || i == 23 || i == 6 || i == 11 || i == 17 ? D(1.8f, 3.8f) : G(0.7f, 4.9f));
            a = At(i * 15f, mid); b = At(i * 15f + 15f, mid); int w = (i + 2) % 24 / 4, s = (i + 2) % 4; string inside = new[] { "maroon", "cream", "mustard", "navy", "iris_blue", "teal" }[w];
            k.Wall(a.x, a.z, b.x, b.z, high + 0.3f, new[] { "red", "teal", "mustard", "navy", "iris_blue", "leaf" }[w], inside, true, s == 0 || s == 3 ? new[] { D(1.3f, 3.2f) } : new PlaceKit.Gap[0]);
        }
        for (int i = 0; i < 12; i++) { Vector3 a = At(i * 30f, hub), b = At(i * 30f + 30f, hub); k.Wall(a.x, a.z, b.x, b.z, high + 0.3f, "charcoal", "navy_dark", true, i == 2 || i == 6 || i == 10 ? new[] { D(0.75f, 2.45f) } : i == 0 || i == 11 ? new PlaceKit.Gap[0] : new[] { G(0.4f, 2.8f, 1.1f, 2.5f) }); }
        string[] ink = { "maroon", "cream", "mustard", "navy", "iris_blue", "teal" };
        for (int w = 0; w < 6; w++) { Vector3 a = At(w * 60f + 30f, hub + 0.16f), b = At(w * 60f + 30f, mid - 0.16f); k.Wall(a.x, a.z, b.x, b.z, high + 0.2f, ink[(w + 1) % 6], ink[w], true, w == 1 ? new[] { G(5.2f, 8.2f, 1f, 2.6f) } : new[] { D(5.8f, 7.6f) }); }
        k.NoGrass(-21f, -21f, 21f, 21f); TvStationSlice(k, 0, 24, mid - 0.05f, outer, low, "white", "tile_b", "white", "steel");
        string[] floorA = { "maroon", "tile_a", "straw", "navy", "charcoal", "wood" }, floorB = { "red_dark", "white", "tan", "navy_dark", "ink", "wood_dark" }; for (int w = 0; w < 6; w++) TvStationSlice(k, w * 4 - 2, w * 4 + 2, hub - 0.24f, mid, high, floorA[w], floorB[w], w == 1 || w == 5 ? "white" : "ink", "charcoal");
        k.Disc(0f, 0f, 6f, 6f, "denim", 0.03f, 0f); k.Disc(0f, 0f, 2.6f, 2.6f, "mustard", 0.036f, 0f); k.Disc(0f, 0f, 2.35f, 2.35f, "navy", 0.042f, 0f); var lid = new Vector3[12]; for (int i = 0; i < 12; i++) lid[i] = At(i * 30f, hub, 0f, high - 0.04f); k.Face("ink", lid); var cap = new Vector3[12]; for (int i = 0; i < 12; i++) cap[i] = At(-i * 30f, hub + 0.2f, 0f, high + 0.27f); k.Face("steel", cap);
        for (int i = 0; i < 6; i++) k.Collider(new Vector3(0f, high + 0.12f, 0f), new Vector3(34f, 0.1f, 9f), Quaternion.Euler(0f, i * 30f, 0f));
        foreach (int i in new[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 }) { Box(i * 30f + 7.5f, 0f, low + 0.45f, outer * 0.9914f + 0.04f, new Vector3(5.7f, 0.12f, 0.12f), i % 2 == 0 ? "red" : "mustard"); Box(i * 30f + 22.5f, 0f, low + 0.45f, outer * 0.9914f + 0.04f, new Vector3(5.7f, 0.12f, 0.12f), i % 2 == 0 ? "mustard" : "red"); }

        // Lighting bars over the studios
        foreach (float a in new[] { 0f, 180f, 240f, 60f }) foreach (float r in new[] { 10.4f, 13.6f }) { Box(a, 0f, 4.5f, r, new Vector3(r * 0.8f, 0.09f, 0.09f), "steel"); for (int i = -2; i <= 2; i++) { Box(a, i * r * 0.17f, 4.24f, r, new Vector3(0.3f, 0.34f, 0.42f), "charcoal", false, 24f); Box(a, i * r * 0.17f, 4.12f, r + 0.2f, new Vector3(0.22f, 0.22f, 0.06f), "white", false, 24f); } foreach (int s in new[] { -1, 1 }) Box(a, s * r * 0.36f, 4.86f, r, new Vector3(0.05f, 0.7f, 0.05f), "steel"); }

        // South: the quiz. Wrong answers get soup
        Put("quiz_wheel", 0f, 0f, 16.05f); Put("quiz_podium_red", 0f, -2.4f, 13.2f, 8f); Put("quiz_podium_teal", 0f, 0f, 13.5f); Put("quiz_podium_mustard", 0f, 2.4f, 13.2f, -8f); foreach (float x in new[] { -1.4f, 1.4f }) Put("cinema_seats", 0f, x, 8f, 180f); Put("film_camera", 0f, -3.9f, 10.2f, 160f); Hide(0f, 2.7f, 16.2f, 1.6f, 1.4f, true);
        { Vector3 p = At(0f, 15.2f, -4.4f); k.Stand("pedestal", p.x, p.z, 0f, 0.96f, 0.62f, 0f, true, 1f, I("Trophy")); p = At(0f, 14.4f, 5f); k.Stand("pedestal", p.x, p.z, 0f, 0.96f, 0.62f, 0f, true, 1f, I("Laptop")); } k.Disc(0f, -13.4f, 4f, 1.5f, "mustard", 0.03f, 0f); k.Disc(0f, -13.4f, 3.8f, 1.32f, "red", 0.036f, 0f); Lamp(0f, 0f, 4f, 13f, 12f, 12f, gold); Lamp(0f, 0f, 3.8f, 8.6f, 5f, 8f, pink);

        // South east: Cooking with Crumbs
        Put("kitchen", 60f, -1.6f, 16.4f); Put("fridge_home", 60f, 0.5f, 16.4f); Put("kitchen", 60f, 2.6f, 16.2f); Bench(60f, 0f, 12.9f, 0f, 4.6f, "teal", "wood", false, I("Donuts"), I("Pie"), I("Donuts")); Bench(60f, 6.3f, 13.3f, -120f, 2.6f, "red", "white", false, I("Donuts"), I("Baguette"), I("Cheese")); Put("choc_fountain", 60f, 3.7f, 10.4f, 0f); Put("film_camera", 60f, -1.6f, 9.6f, 170f); Put("film_camera", 60f, 0.9f, 9f, 190f); Put("film_light", 60f, -5.2f, 15.4f, 40f); Coats(60f, -4f, 10.2f); Hide(60f, 0f, 14.4f, 4f, 1.6f, false); Lamp(60f, 0f, 4f, 13.6f, 12f, 12f, warm);

        // North east: wigs, powder and a hundred costumes
        foreach (float x in new[] { -2.3f, 2.3f }) Put("dressing_table", 120f, x, 16.4f); Put("wardrobe", 120f, -6f, 12f, 120f); Put("wardrobe", 120f, 5f, 10.3f, -120f); Coats(120f, -3f, 13.2f); Coats(120f, 3.2f, 13.2f); Coats(120f, 0f, 8.4f); { Vector3 p = At(120f, 11.4f, 0f); k.Rack(p.x, p.z, 60f, I("Sneakers"), I("Headphones"), I("Teddy")); p = At(120f, 9.4f, -4.3f); k.Table("table_plain", p.x, p.z, 0f, false, I("Donuts"), I("Lollipop")); } Lamp(120f, 0f, 4f, 14.6f, 9f, 11f, pink); Lamp(120f, 0f, 3.8f, 9.4f, 5f, 8f, warm);

        // North: the news
        { Vector3 p = At(180f, 13.2f); k.Stand("news_desk", p.x, p.z, -180f, 0.80f, 3f, 0.12f, false, 1.4f, I("Laptop"), I("Donuts"), I("Laptop")); } Put("office_chair", 180f, -0.8f, 14.5f); Put("office_chair", 180f, 0.8f, 14.5f); Put("monitor_wall", 180f, 0f, 16.6f); Hide(180f, 0f, 14.7f, 3.6f, 1.4f, false); k.Disc(0f, 13.2f, 3.3f, 2.2f, "iris_blue", 0.03f, 0f); k.Disc(0f, 13.2f, 3.1f, 2f, "white", 0.036f, 0f); foreach (float x in new[] { -2.4f, 0f, 2.4f }) Put("film_camera", 180f, x, 9.9f, 180f - x * 6f); Put("film_chair", 180f, -3.4f, 8.6f, 170f); Put("film_light", 180f, -5f, 12.6f, 140f); Put("globe_floor", 180f, 4f, 15.6f); Coats(180f, 4.2f, 10.6f); Lamp(180f, 0f, 4f, 13f, 13f, 12f, cold); Lamp(180f, 0f, 3.8f, 8.6f, 4f, 8f, cold);

        // North west: the weather, which is made here
        Put("weather_wall", 240f, 0f, 15.2f); Hide(240f, 0f, 16.4f, 4.2f, 1.1f, true); Put("film_camera", 240f, 0f, 10.4f, 180f); Put("film_light", 240f, -3.6f, 11.8f, 150f); Put("film_light", 240f, 3.6f, 11.8f, 210f); Put("jelly_tank", 240f, 4.6f, 14.6f, 0f, 0f, true, 0.8f); { Vector3 p = At(240f, 9.2f, 4.1f); k.Table("table_plain", p.x, p.z, -360f, false, I("Laptop"), I("Radio")); p = At(240f, 13.2f, -5f); k.Stand("pedestal", p.x, p.z, 0f, 0.96f, 0.62f, 0f, true, 1f, I("Trophy")); } foreach (float x in new[] { -5.4f, -2f, 2.6f }) { Box(240f, x, 4.1f, 13.2f, new Vector3(1.5f, 0.4f, 0.7f), "white"); Box(240f, x + 0.1f, 4.4f, 13.2f, new Vector3(0.8f, 0.3f, 0.6f), "white"); Box(240f, x, 4.9f, 13.2f, new Vector3(0.03f, 0.7f, 0.03f), "steel"); } Lamp(240f, 0f, 3.7f, 12.6f, 12f, 12f, mint); Lamp(240f, 0f, 3.8f, 8.6f, 4f, 8f, cold);

        // South west: the producer's office and the green room, which is green
        Vector3 office = At(300f, 14.4f, 4.4f); k.Put("desk", office.x, office.z, -300f); BagPickup bag = k.Bag(office.x, 1f, office.z); Put("office_chair", 300f, 4.4f, 15.7f); { Vector3 p = At(300f, 15f, -4.4f); k.Stand("pedestal", p.x, p.z, 0f, 0.96f, 0.62f, 0f, true, 1f, I("Trophy")); p = At(300f, 10.2f, 0f); k.Table("table_farm", p.x, p.z, -300f, true, I("Donuts"), I("Laptop"), I("Soda")); } Put("sofa", 300f, 0f, 16.4f); Put("coffee_table", 300f, 0f, 15.1f); Put("rug", 300f, 0f, 14.6f, 0f, 0.03f, false); Put("bookshelf", 300f, 4.7f, 9.8f, -120f); Put("vending", 300f, -5f, 10.3f, 120f); Put("plant", 300f, 2.2f, 16.2f); Coats(300f, -2.6f, 12.6f); Put("water_cooler", 300f, -3.7f, 8f, 120f); Hide(300f, 2.6f, 7.8f, 1.3f, 1.2f, false); Lamp(300f, 0f, 4f, 13.6f, 10f, 12f, mint); Lamp(300f, 0f, 3.8f, 9f, 4f, 8f, warm);

        // The middle: every button in town
        Put("monitor_wall", 0f, 0f, 4.98f); foreach (float a in new[] { 105f, 255f }) Put("mission_console", a, 0f, 4.7f, 0f, 0f, true, 0.85f); { Vector3 p = At(0f, 2.6f); k.Counter(p.x, p.z, 0f, 3.2f, 0.8f, 0.95f, "steel", "charcoal", false, I("Laptop"), I("Donuts")); } k.Put("office_chair", 0f, -0.9f, 180f); k.Put("office_chair", -3f, 0.5f, -90f); k.Put("office_chair", 3f, 0.5f, 90f); Hide(0f, 0f, 4.1f, 3f, 1.4f, false); Lamp(0f, 0f, 4.2f, 0f, 10f, 10f, cold);

        // The ring
        foreach (float a in new[] { 30f, 90f, 150f, 210f, 270f, 330f }) { Lamp(a, 0f, 3f, 19.5f, 6f, 10f, warm); Box(a, 0f, low - 0.08f, 19.5f, new Vector3(1.4f, 0.1f, 0.3f), "white"); }
        foreach (float a in new[] { 60f, 180f, 240f, 0f }) { Box(a, 0f, 3.1f, mid + 0.14f, new Vector3(1.7f, 0.5f, 0.14f), "red"); Box(a, 0f, 3.1f, mid + 0.22f, new Vector3(1.4f, 0.12f, 0.04f), "white"); }        // on air
        { Vector3 p = At(28f, 20.7f); k.Counter(p.x, p.z, -28f, 2.6f, 0.7f, 0.95f, "mustard", "white", false, I("Donuts"), I("Soda")); p = At(150f, 20.7f); k.Rack(p.x, p.z, -150f, I("Laptop"), I("Headphones"), I("Radio")); p = At(217f, 18.6f); k.Counter(p.x, p.z, -217f + 180f, 2.6f, 0.7f, 0.95f, "teal", "white", false, I("Donuts"), I("ChocolateBar")); }
        Coats(68f, 0f, 20.15f); Coats(128f, 0f, 20.15f); Coats(196f, 0f, 20.15f); Coats(270f, 0f, 20.15f); Coats(322f, 0f, 20.15f); Put("plant", 45f, 0f, 20.5f); Put("sofa", 112f, 0f, 20.55f); Put("vending", 235f, 0f, 20.5f); Put("plant", 285f, 0f, 20.5f); Put("copier", 300f, 0f, 20.7f); Put("lockers", 88f, 0f, 18.1f, 180f); Put("film_chair", 60f, 0f, 18.3f, 180f); Put("stock_bags", 181f, 0f, 20.8f, 0f, 0f, true, 0.8f); Hide(183.6f, 0.3f, 20.7f, 1.2f, 1.1f, false); Put("bench", 336f, 0f, 20.5f);

        // In front
        k.Ground(-5f, -33.8f, 5f, -20.9f, "maroon", 0.014f); k.Ground(-4.6f, -33.8f, 4.6f, -20.9f, "red", 0.018f); foreach (float z in new[] { -24.4f, -27.2f, -30f }) foreach (int s in new[] { -1, 1 }) k.Put("rope_post", s * 5.3f, z, 90f); Put("sign_channel9", 0f, 0f, 21.7f, 180f, 4.6f, false); Box(0f, 0f, 4.55f, 21.5f, new Vector3(8.7f, 1.6f, 0.3f), "navy_dark"); k.Put("big_nine", 9.6f, -28.4f, 170f); k.Bush(12.6f, -26.4f, 0f); k.Bush(-7.4f, -24.4f, 20f); k.Bush(7.4f, -23.4f, 340f); k.Streetlamp(-7f, -31.6f, 0f, warm); k.Streetlamp(14f, -31.8f, 0f, warm); k.Put("bench", -7.6f, -28.4f, 90f);
        // South west: the car park
        k.Junction(-25.4f, -34f, -19.4f, -31f); k.Ground(-33.2f, -34f, -13f, -20.6f, "charcoal", 0.012f); for (int i = 0; i < 5; i++) k.Ground(-32.6f + i * 3.6f, -25.6f, -32.48f + i * 3.6f, -20.8f, "white", 0.02f); k.Put("car_cream", -30.7f, -23.2f, 0f); k.Put("car_teal", -27.1f, -23.2f, 180f); k.Put("car_red", -19.9f, -23.6f, 0f); k.Hide(-23.4f, -23f, 2f, 3f, false); k.Streetlamp(-31.6f, -31.6f, 0f, cold); k.Put("scooter", -14.6f, -24.6f, 30f); k.Bush(-15.4f, -29.4f, 40f); k.Bush(-30.4f, -17.4f, 70f);
        // South east: vans, and an ear the size of a house
        k.Ground(15f, -34f, 33.2f, -13f, "grey", 0.012f); k.Junction(26f, -34f, 32f, -31f); k.Put("news_van", 22.4f, -21.4f, 25f); k.Put("news_van", 21.8f, -28.4f, 90f); k.Put("moon_dish", 28.6f, -17.6f, 135f, 0f, true, 1.7f); k.Rack(30.6f, -25.6f, -90f, I("Laptop"), I("Radio"), I("Headphones")); k.Fort(18f, -24.8f, 0f); k.Put("con_cone", 25.6f, -24.6f); k.Put("con_cone", 25.6f, -29.6f); k.Streetlamp(32f, -31.6f, 0f, warm); k.Bush(29f, -10.4f, 90f);
        // North east: the pad on which the news stands
        k.Disc(25f, 25f, 6.2f, 6.2f, "charcoal", 0.016f, 0f); k.Disc(25f, 25f, 5.8f, 5.8f, "mustard", 0.022f, 0f); k.Disc(25f, 25f, 5.5f, 5.5f, "charcoal", 0.028f, 0f); Quaternion pad = Quaternion.Euler(0f, 45f, 0f); foreach (int s in new[] { -1, 1 }) k.Box(new Vector3(25f, 0.02f, 25f) + pad * new Vector3(s * 1.5f, 0f, 0f), new Vector3(0.6f, 0.05f, 4.4f), "white", pad); k.Box(new Vector3(25f, 0.02f, 25f), new Vector3(2.4f, 0.046f, 0.6f), "white", pad); for (int i = 0; i < 12; i++) { float a = i * 30f * Mathf.Deg2Rad; k.Box(new Vector3(25f + Mathf.Sin(a) * 6f, 0.1f, 25f + Mathf.Cos(a) * 6f), new Vector3(0.24f, 0.2f, 0.24f), i % 2 == 0 ? "red" : "mustard"); }
        k.Path("tile_b", 2f, new Vector2(5.4f, 20.6f), new Vector2(8.4f, 26.4f), new Vector2(19f, 26f)); k.Fort(12.4f, 29f, 0f); k.Bush(31.8f, 14.6f, 90f); k.Bush(16.4f, 31.6f, 0f); k.Streetlamp(17.6f, 20f, 45f, cold); k.Put("barrel_blue", 31.6f, 18.4f); k.Put("barrel_blue", 32.2f, 19f); k.Bush(28.4f, 8.6f, 60f);
        // North west: where the presenters practise smiling
        k.Path("tile_b", 1.8f, new Vector2(7.6f, 26.4f), new Vector2(-4f, 26.6f), new Vector2(-18f, 22.6f), new Vector2(-26.6f, 12f), new Vector2(-26.8f, 4f), new Vector2(-21f, 2.6f)); k.Disc(-24.6f, 25.4f, 4.4f, 4.4f, "tile_b", 0.02f, 0f); k.Put("fountain", -24.6f, 25.4f, 0f); foreach (Vector2 t in new[] { new Vector2(-29.6f, 21f), new Vector2(-19.4f, 30f) }) k.Put("topiary", t.x, t.y); k.Put("garden_bench", -29.8f, 27f, 110f); k.Put("film_camera", -20.6f, 23f, 310f); k.Bush(-30.8f, 15f, 90f); k.Bush(-13.4f, 29.6f, 10f); k.Bush(-3f, 30.4f, 0f); k.Bush(-31.4f, 5.4f, 90f); k.Bush(-29.4f, -6f, 80f); k.Bush(-17.4f, 18.4f, 45f); k.Streetlamp(-18.6f, 27f, 135f, cold); k.Streetlamp(-29.6f, 0f, 90f, warm);
        k.Path("tile_b", 1.8f, new Vector2(21f, 2.8f), new Vector2(27f, 3f), new Vector2(26.6f, -12f)); k.Bush(31.4f, -2f, 90f); k.Put("picnic", 30.4f, 5.4f, 80f); foreach (Vector2 t in new[] { new Vector2(-31.6f, 31.4f), new Vector2(3f, 32f), new Vector2(-8f, 32f), new Vector2(32f, 10f), new Vector2(-32f, 10f), new Vector2(-31.6f, -12f), new Vector2(32f, -6f), new Vector2(26f, 14.6f) }) k.Tree("cherry_tree", t.x, t.y, 0.95f);

        // The mast on the roof
        for (int i = 0; i < 4; i++) { Vector3 a = Quaternion.Euler(0f, i * 90f + 45f, 0f) * new Vector3(0f, 0f, 2.1f) + Vector3.up * (high + 0.2f), b = Vector3.up * 24f, d = b - a; k.Box((a + b) / 2f, new Vector3(0.18f, 0.18f, d.magnitude), "red", Quaternion.LookRotation(d)); }
        for (int n = 0; n < 6; n++) { float t = (n + 0.5f) / 7f, w = 2.97f * (1f - t), y = high + 0.2f + (24f - high - 0.2f) * t; for (int i = 0; i < 4; i++) { Quaternion q = Quaternion.Euler(0f, i * 90f, 0f); k.Box(Vector3.up * y + q * new Vector3(0f, 0f, w / 2f), new Vector3(w, 0.1f, 0.1f), "white", q); } }
        k.Box(new Vector3(0f, 25f, 0f), new Vector3(0.12f, 2.4f, 0.12f), "white"); k.Box(new Vector3(0f, 26.3f, 0f), new Vector3(0.4f, 0.4f, 0.4f), "red"); k.Put("moon_dish", -8.6f, 6.4f, 250f, high + 0.26f, false, 0.9f); k.Put("moon_dish", 8.8f, 5.6f, 110f, high + 0.26f, false, 0.8f);

        k.Camera(-3.6f, 3.1f, -20.6f, 40f); foreach (float a in new[] { 90f, 205f, 290f }) { Vector3 p = At(a, 21f); k.Camera(p.x, 3f, p.z, -a + 65f); } foreach (float a in new[] { 6f, 186f, 306f, 66f }) { Vector3 p = At(a, 16.9f); k.Camera(p.x, 3.7f, p.z, -a + 15f); }
        k.Fence(-33.7f, -32f, -33.7f, 33.6f, "hedge", 2.7f); k.Fence(-33.7f, 33.7f, 33.7f, 33.7f, "hedge", 2.7f); k.Fence(33.7f, 33.6f, 33.7f, -32f, "hedge", 2.7f);
        k.Tower(-52f, 18f, 14f, 22f, 26f, "navy", "charcoal", true); k.Tower(-52f, -12f, 14f, 18f, 18f, "maroon", "charcoal", true); k.Tower(-26f, 54f, 20f, 12f, 22f, "navy_dark", "charcoal", true); k.Tower(2f, 55f, 18f, 12f, 30f, "maroon", "charcoal", true); k.Tower(54f, 0f, 14f, 22f, 24f, "navy", "charcoal", true); k.Tower(56f, -26f, 14f, 12f, 16f, "navy_dark", "charcoal", true); k.Tower(-34f, -54f, 20f, 12f, 20f, "maroon", "charcoal", true); k.Tower(-6f, -55f, 18f, 12f, 28f, "navy", "charcoal", true); k.Tower(22f, -54f, 20f, 12f, 18f, "navy_dark", "charcoal", true); k.Tower(46f, -55f, 14f, 12f, 25f, "maroon", "charcoal", true);
        k.Wild(99, 24, -33f, -20f, 33f, 33f, "flowers", "grass_tall"); k.Lawn(-34f, -33f, 34f, 34f, 0.14f);
        k.Sky(new Rect(-36f, -35f, 72f, 71f), true, false, Weather.EKind.Cloudy, Weather.EKind.Rain, Weather.EKind.Storm, Weather.EKind.Breezy, Weather.EKind.Fog);
        Getaway chopper = k.Vehicle("news_chopper", 25f, 25f, 45f, new Vector3(0f, 4.4f, -8.6f), "Now over to the sky", "The news helicopter is warming up on the pad, far right at the back.", 0f, 6f, 0f, false, 13f);
        BoxCollider body = chopper.GetComponent<BoxCollider>(); body.center = new Vector3(0f, 1.2f, -0.9f); body.size = new Vector3(2.1f, 2.4f, 7.4f);
        Vector3 S(float a, float r) => At(a, r);
        Vector3 q0 = S(60f, 11.4f), q1 = S(120f, 14.6f), q2 = S(240f, 12.6f), q3 = S(300f, 12.6f);
        End(k, "TvStation", chopper, k.Point("Checkout", 1.6f, -19.4f, 0f), k.Point("Exit", 0f, -29.4f, 180f), bag, k.Area(0f, -19.4f, 7f, 1.6f), k.Area(0f, 19.4f, 7f, 1.4f), k.Area(19.4f, 0f, 1.6f, 7f), k.Area(-19.4f, 0f, 1.6f, 7f), k.Area(0f, -10.8f, 5f, 1.4f), k.Area(0f, 11.6f, 5f, 1.2f), k.Area(q0.x, q0.z, 2f, 2f), k.Area(q1.x, q1.z, 2f, 2f), k.Area(q2.x, q2.z, 2f, 2f), k.Area(q3.x, q3.z, 2f, 2f), k.Area(0f, 2.4f, 4f, 2f), k.Area(0f, -26f, 5f, 4f), k.Area(12f, 25.6f, 6f, 2f), k.Area(25f, -26f, 3f, 4f), k.Area(-26.6f, 8f, 1.4f, 5f));
    }
}
