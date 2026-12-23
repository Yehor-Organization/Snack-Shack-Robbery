using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- Bubbles: a flatiron building on a wet corner, with sweets in the dryers
    public static void Laundromat()
    {
        PlaceKit k = Begin("Laundromat", -8f, 28f, 200f);
        Sky("Laundromat", 38f, -40f, C(0.52f, 0.62f, 0.95f), 0.32f, C(0.18f, 0.21f, 0.35f), C(0.19f, 0.19f, 0.30f), C(0.12f, 0.12f, 0.18f), C(0.03f, 0.05f, 0.13f), C(0.20f, 0.17f, 0.32f), 0.1f, C(0.14f, 0.15f, 0.25f), 24f, 105f);
        k.Ground(-130f, -130f, 130f, 130f, "grey"); k.Bounds(-31f, -17f, 33f, 33f);
        Color white = C(0.86f, 0.96f, 1f), warm = C(1f, 0.80f, 0.52f), pink = C(1f, 0.42f, 0.62f), blue = C(0.36f, 0.72f, 1f);
        const float h = 3.4f, up = 10.6f;
        Vector2 V(float x, float z) => new Vector2(x, z); Vector3 T(float x, float y, float z) => new Vector3(x, y, z);

        // Two streets that meet at a sharp angle, shining with rain
        k.Road(-140f, 140f, -10f); k.Path("charcoal", 7f, V(44f, -13.8f), V(-70f, 100.2f)); for (int i = 0; i < 16; i++) k.Path("cream", 0.14f, V(33f - i * 4f, -2.8f + i * 4f), V(31.4f - i * 4f, -1.2f + i * 4f));
        k.Ground(-18f, 0f, -12f, 20f, "charcoal", 0.012f); k.Ground(-31f, 20f, 0.5f, 25f, "charcoal", 0.012f); k.Ground(-31f, 25f, -9f, 33f, "soil", 0.011f); for (int i = 0; i < 5; i++) k.Ground(11f + i * 1.2f, -13f, 11.6f + i * 1.2f, -7f, "cream", 0.032f);
        foreach (Vector4 p in new[] { new Vector4(-6f, -8.2f, 1.6f, 0.7f), new Vector4(20f, -3f, 1.3f, 0.8f), new Vector4(-15.4f, 4.4f, 1f, 1.5f), new Vector4(-14f, 15f, 0.9f, 1.2f), new Vector4(-20f, 22.4f, 1.7f, 0.8f), new Vector4(18f, 10.6f, 1.1f, 1.1f), new Vector4(-24f, -11.6f, 1.8f, 0.6f), new Vector4(4f, -3.6f, 1.2f, 0.5f) }) { k.Disc(p.x, p.y, p.z, p.w, "navy", 0.036f, 0.12f); k.Disc(p.x + 0.15f, p.y + 0.1f, p.z * 0.55f, p.w * 0.45f, "shirt_blue", 0.038f, 0.15f); }

        // The flatiron: a wedge of glass, its door in the cut-off point
        k.Wall(-12f, 0f, 15f, 0f, h, "teal", "white", true, PlaceKit.Window(1.4f, 4f, 1.2f, 2.6f), PlaceKit.Window(6f, 9f, 1.2f, 2.6f), PlaceKit.Window(12f, 17.6f, 0.7f, 2.8f), PlaceKit.Window(18.6f, 25.4f, 0.7f, 2.8f));
        k.Wall(15f, 0f, 18f, 3f, h, "teal", "white", true, PlaceKit.Door(1f, 3.24f, 2.6f));
        k.Wall(18f, 3f, 1f, 20f, h, "teal", "white", true, PlaceKit.Window(1f, 5.6f, 0.7f, 2.8f), PlaceKit.Window(6.6f, 11.2f, 0.7f, 2.8f), PlaceKit.Window(12.2f, 15.8f, 0.7f, 2.8f));
        k.Wall(1f, 20f, -12f, 20f, h, "teal", "wall", false, PlaceKit.Door(8f, 9.6f, 2.4f)); k.Wall(-12f, 20f, -12f, 0f, h, "teal", "wall", false, PlaceKit.Window(3f, 5f, 1.8f, 2.6f), PlaceKit.Door(8.4f, 10f, 2.4f), PlaceKit.Window(15.4f, 17.6f, 1.6f, 2.6f));
        k.Wall(-1f, 20f, -1f, 0f, h, "white", "wall", true, PlaceKit.Door(2f, 3.6f, 2.4f), PlaceKit.Door(9f, 10.6f, 2.4f), PlaceKit.Door(16.4f, 18f, 2.4f));
        k.Wall(-12f, 6.5f, -1f, 6.5f, h, "wall", "cream", false, PlaceKit.Door(4.8f, 6.4f, 2.4f)); k.Wall(-12f, 13.4f, -1f, 13.4f, h, "cream", "wall", false, PlaceKit.Door(6.8f, 8.4f, 2.4f));
        Vector2[] shape = { V(-12f, 0f), V(15f, 0f), V(18f, 3f), V(1f, 20f), V(-12f, 20f) };
        Vector3[] Ring(float y, bool down) { var ring = new Vector3[5]; for (int i = 0; i < 5; i++) { Vector2 p = shape[down ? i : 4 - i]; ring[i] = T(p.x, y, p.y); } return ring; }
        k.Face("white", Ring(3.3f, true)); k.Face("ink", Ring(up, false));
        for (int i = 0; i < 5; i++)        // two floors of flats above, somebody always awake
        {
            Vector2 a = shape[i], b = shape[(i + 1) % 5], d = (b - a).normalized; Vector3 along = T(d.x, 0f, d.y), outward = T(d.y, 0f, -d.x); Quaternion q = Quaternion.LookRotation(outward); float length = (b - a).magnitude; Vector3 from = T(a.x, 0f, a.y), middle = from + along * length / 2f;
            k.Box(middle + outward * -0.1f + Vector3.up * (h + up + 0.1f) / 2f, T(length, up - h - 0.1f, 0.3f), "leather", q, true);
            foreach (float y in new[] { 3.72f, 7.05f, up }) k.Box(middle + outward * 0.14f + Vector3.up * y, T(length + 0.3f, y == up ? 0.5f : 0.22f, 0.3f), "cream", q);
            int n = Mathf.FloorToInt(length / 2.9f); for (int f = 0; f < 2; f++) for (int j = 0; j < n; j++) { Vector3 p = from + along * (length * (j + 0.5f) / n) + outward * 0.08f + Vector3.up * (5.4f + f * 3.4f); k.Box(p, T(1.5f, 1.8f, 0.08f), "cream", q); k.Box(p + outward * 0.03f, T(1.24f, 1.54f, 0.08f), (i * 3 + j * 5 + f * 7) % 4 == 0 ? "mustard" : "navy", q); k.Box(p + outward * 0.07f, T(0.07f, 1.54f, 0.06f), "cream", q); }
        }
        k.Slab(-12f, 0f, -1f, 20f, 3.31f, 0.08f, "wall"); for (int z = 0; z < 20; z++) { float x = Mathf.Min(17f, 20.4f - z); k.Collider(T((x - 1f) / 2f, 3.42f, z + 0.5f), T(x + 1f, 0.16f, 1f), Quaternion.identity); }
        k.Box(T(-7f, 11.7f, 14f), T(2.6f, 2.2f, 2.6f), "wood_dark"); k.Box(T(-7f, 12.9f, 14f), T(3f, 0.2f, 3f), "charcoal"); k.Box(T(-2f, 11.4f, 5f), T(0.8f, 1.7f, 0.8f), "red_dark");
        k.Tiles(-1f, 0.1f, 6f, 15f, 0.75f, "white", "teal", 0.022f); k.Tiles(6f, 0.1f, 11.2f, 9.7f, 0.75f, "white", "teal", 0.022f); k.Tiles(11.2f, 0.1f, 14.95f, 5.9f, 0.75f, "white", "teal", 0.022f); k.Face("teal", T(-1f, 0.018f, 0f), T(-1f, 0.018f, 20f), T(1f, 0.018f, 20f), T(18f, 0.018f, 3f), T(15f, 0.018f, 0f));
        k.Tiles(-11.9f, 0.1f, -1.1f, 6.5f, 1.2f, "wood", "tan", 0.022f); k.Tiles(-11.9f, 6.5f, -1.1f, 13.4f, 0.8f, "cream", "shirt_blue", 0.022f); k.Ground(-11.9f, 13.4f, -1.1f, 19.9f, "charcoal", 0.022f);
        k.Put("sign_bubbles", 4.8f, -0.32f, 180f, 4.05f, false); k.Put("sign_bubbles", 10.1f, 11.4f, 45f, 4.05f, false); for (int i = 0; i < 7; i++) { float s = 0.35f + i * 3 % 4 * 0.2f; k.Box(T(16.9f + i % 3 * 0.45f - 0.4f, 4.3f + i * 0.72f, 1.1f - i % 3 * 0.45f + 0.4f), Vector3.one * s, i % 2 == 0 ? "shirt_blue" : "lip1", Quaternion.Euler(35f, i * 33f, 45f)); }
        k.Box(T(16.95f, 2.95f, 1.05f), T(4.6f, 0.14f, 1.4f), "lip1", Quaternion.Euler(0f, 135f, 0f)); k.Lamp(17.6f, 2.7f, 0.4f, 9f, 9f, pink, false); k.Lamp(4.8f, 4f, -2f, 8f, 11f, blue, false); k.Lamp(11.6f, 4f, 12.8f, 8f, 11f, blue, false);

        // The hall: dryers with open drums on the left, washing machines in the middle
        LaundromatDryer(k, -0.42f, 6.4f, 90f, I("Candy")); LaundromatDryer(k, -0.42f, 13.4f, 90f, I("Candy")); LaundromatDryer(k, -11.4f, 11.3f, 90f, I("Candy"));
        foreach (float x in new[] { 5.2f, 7.35f, 9.5f }) { k.Put("washers", x, 4.0f, 180f); k.Put("washers", x, 4.8f, 0f); if (x < 9f) { k.Put("washers", x, 9.2f, 180f); k.Put("washers", x, 10f, 0f); } }
        k.Counter(2.6f, 16f, 180f, 2.6f, 0.9f, 0.95f, "lip1", "white", false, I("Soda"), I("Candy")); k.Put("bench", 5.6f, 0.75f, 0f); k.Put("bench", 8f, 0.75f, 0f); k.Put("vending", 2.8f, 0.65f, 0f); k.Put("plant", 0.2f, 0.9f, 0f, 0f, true, 0.8f); k.Coats(12.4f, 5f, 45f); k.Coats(11.6f, 1.5f, 0f); k.Put("laundry_basket", 2.6f, 8.2f, 20f); k.Put("laundry_basket", 9.2f, 7.4f, 70f); k.Put("laundry_basket", 0.6f, 11.4f, 40f); k.Put("kitty_black", 9.9f, 4.8f, 120f, 1.2f, false); k.Put("tv", 0.1f, 19.2f, 180f, 0f, true, 0.7f);
        // Office: lost property, a nap, a radio. Folding room. Boiler room
        k.Stand("office_desk", -9.4f, 2f, 0f, 0.75f, 0.62f, 0.2f, false, 1f, I("Headphones")); k.Put("sofa", -4.6f, 0.95f, 0f); k.Put("coffee_table", -4.6f, 2.6f, 0f); k.Put("wardrobe", -11.4f, 5.5f, 90f, 0f, true, 0.9f); k.Coats(-2.6f, 5f, 0f); k.Put("cork_board", -10f, 6.34f, 180f, 1.7f, false); k.Counter(-11.4f, 3.2f, 90f, 2.2f, 0.8f, 0.9f, "wood_dark", "wood", false, I("Sneakers"), I("Radio"));
        k.Counter(-5.6f, 9.9f, 0f, 3.4f, 1.1f, 0.9f, "white", "tan", true, I("Sneakers"), I("Candy"), I("Teddy")); k.Coats(-2.4f, 12f, 90f); k.Put("laundry_basket", -8f, 12.8f, 10f); k.Put("laundry_basket", -2.2f, 7.3f, 50f); k.Put("rug", -8.9f, 9.2f, 0f, 0.024f, false, 0.6f);
        k.Put("pipes", -8.8f, 19.9f, 180f, 0f, false, 0.85f); k.Put("vat", -10.8f, 18.7f, 0f, 0f, true, 0.7f); k.Put("barrel_blue", -8.6f, 19.2f); k.Fort(-9.4f, 15.5f, 180f); k.Put("stock_bottles", -2.4f, 14.2f, 0f); k.Put("wardrobe", -1.7f, 19f, -90f, 0f, true, 0.8f); k.Table("table_farm", -5.4f, 16.6f, 90f, true, I("Candy"), I("Cookies"));

        // Next door: second-hand shoes, open late
        k.Wall(-29f, 0f, -18f, 0f, h, "maroon", "straw", true, PlaceKit.Window(0.8f, 4f, 0.7f, 2.7f), PlaceKit.Door(4.8f, 6.8f, 2.6f), PlaceKit.Window(7.6f, 10.4f, 0.7f, 2.7f)); k.Wall(-18f, 0f, -18f, 12f, h, "maroon", "straw", true, PlaceKit.Door(8.6f, 10.2f, 2.4f)); k.Wall(-18f, 12f, -29f, 12f, h, "maroon", "straw", true, PlaceKit.Door(6.6f, 8.2f, 2.4f)); k.Wall(-29f, 12f, -29f, 0f, h, "maroon", "straw", true);
        k.Room(-29f, 0f, -18f, 12f, h, 1f, "wood", "tan", "cream", "charcoal"); k.Put("awning", -23.4f, -0.14f, 180f, 3.3f, false); k.Put("board_wanted", -20.4f, -0.2f, 180f, 4.5f, false, 0.8f); k.Put("sneakers", -23.4f, 0.4f, 200f, 3.88f, false, 9f);
        k.LowShelf(-25.6f, 4.4f, 90f, I("Sneakers"), I("Sneakers"), I("Teddy")); k.Table("table_plain", -21.4f, 4.8f, 90f, true, I("Sneakers"), I("Radio")); k.Counter(-27.4f, 9.6f, 90f, 2.6f, 0.8f, 0.95f, "maroon", "wood", false, I("Headphones"), I("Sneakers")); k.Put("chair_red", -19f, 1.2f, -90f); k.Coats(-19.6f, 6.8f, 90f); k.Coats(-27.7f, 1.6f, 0f);

        // The alley with its washing, and the yards behind
        void Line(float x, float z, float turn) { k.Put("clothes_line", x, z, turn, 0f, false); Vector3 e = Quaternion.Euler(0f, turn, 0f) * Vector3.right * 2.3f; foreach (int s in new[] { -1, 1 }) k.Collider(T(x + e.x * s, 1f, z + e.z * s), T(0.2f, 2f, 0.2f), Quaternion.identity); k.Hide(x, z, 3.8f, 1.6f, false, turn); }
        Line(-14.6f, 18.4f, 90f); Line(-20f, 27f, 0f); Line(-27f, 27.6f, 12f); Line(-20.6f, 31f, 0f); Line(-13f, 29.4f, 80f);
        k.Put("dumpster", -13f, 3.2f, -90f); k.Put("dumpster", -13f, 14f, -90f); k.Put("bin", -17.3f, 2.4f); k.Put("crate", -17.2f, 14.6f, 12f); k.Put("crate", -17.2f, 15.8f, -8f); k.Put("moving_boxes", -28f, 21.6f, 0f); k.Stand("picnic", -24f, 17f, 20f, 0.76f, 1.6f, 0.2f, true, 1.1f, I("Sneakers"), I("Candy")); k.Put("kitty_grey", -17.2f, 14.6f, 80f, 0.8f, false); k.Fort(-27.6f, 15.8f, 90f); k.Put("bicycle", -2f, 21f, 88f); k.Bush(-28.4f, 31.2f, 0f, 1f); k.Bush(-16.4f, 24f, 0f, 1f);
        for (int i = 0; i < 4; i++) { float z = 3f + i * 4.6f; k.Box(T(-15f, 5.2f, z), T(5.8f, 0.03f, 0.03f), "ink"); for (int j = 0; j < 5; j++) k.Box(T(-17f + j * 1.02f, 4.78f, z), T(0.62f, 0.8f, 0.03f), new[] { "red", "cream", "shirt_blue", "mustard", "lip1" }[(i + j * 2) % 5]); }        // strung across, too high to touch
        k.Fence(-30.4f, 32.6f, -9f, 32.6f); k.Fence(-30.4f, 12.6f, -30.4f, 32.6f);

        // Street things
        k.Put("car_navy", -20f, -11.8f, 90f); k.Put("car_taxi", 24.6f, 8.4f, -45f); k.Put("car_cream", -23.6f, -8f, -90f); k.Put("mailbox", 12f, -5.4f, 180f); k.Put("bin", 0f, -1f); k.Put("bench", -7f, -1.2f, 180f); k.Put("umbrella_teal", 20.4f, -4.4f, 0f, 0f, false); k.Bush(-3f, -1.6f, 0f, 1f); k.Bush(9f, -1.6f, 0f, 1f); k.Bush(-15f, -4.6f, 0f, 1f); k.Bush(25.4f, 1.4f, 45f, 1f); k.Bush(7f, 17f, -45f, 1f); k.Bush(4f, 26.4f, -45f, 1f); k.Bush(-4f, -15.4f, 0f, 1f); k.Bush(18f, -15.4f, 0f, 1f); k.Bush(-20f, -15.4f, 0f, 1f); k.Bush(26.6f, 13f, 45f, 1f); k.Bush(19f, 23.6f, 45f, 1f); k.Bush(29f, -15.4f, 0f, 1f);
        k.Streetlamp(-10f, -5.6f, 180f, warm); k.Streetlamp(12.6f, -5.8f, 180f, warm); k.Streetlamp(15.4f, 9.8f, 45f, warm); k.Streetlamp(0.6f, 24.4f, 45f, warm); k.Streetlamp(-28f, -5.6f, 180f, warm);
        foreach (float z in new[] { 3f, 10f, 16.4f }) k.Lamp(2.6f, 3.2f, z, 8f, 9f, white); foreach (float x in new[] { 7.4f, 12.6f }) k.Lamp(x, 3.2f, 3f, 8f, 9f, white); k.Lamp(7.2f, 3.2f, 8f, 7f, 8f, white); k.Lamp(-6.4f, 3.2f, 3.2f, 6f, 9f, warm); k.Lamp(-6.4f, 3.2f, 10f, 7f, 9f, white); k.Lamp(-6.4f, 3.2f, 16.8f, 5f, 9f, pink); foreach (float z in new[] { 3f, 9f }) k.Lamp(-23.5f, 3.2f, z, 6f, 9f, warm); k.Lamp(-15f, 3.4f, 11f, 6f, 10f, warm, false); k.Lamp(-22f, 3.4f, 23f, 7f, 12f, warm, false);
        k.Camera(-0.7f, 3.0f, 0.5f, 55f);
        k.Tower(30.4f, 24.6f, 12f, 12f, 15f, "maroon", "ink", true); k.Tower(14f, 41f, 14f, 13f, 18f, "navy", "ink", true); k.Tower(42f, 10f, 11f, 13f, 13f, "leather", "ink", true); k.Tower(-7f, 58f, 16f, 12f, 17f, "card_dark", "ink", true); for (int i = 0; i < 6; i++) k.Tower(-50f + i * 19f, -24f - i % 2 * 2f, 16f, 11f, 12f + i * 7 % 4 * 3f, new[] { "maroon", "navy", "leather", "teal" }[i % 4], "ink", true); k.Tower(-40f, 8f, 13f, 18f, 13f, "teal", "ink", true); k.Tower(-40f, 32f, 14f, 16f, 17f, "leather", "ink", true); k.Tower(-23f, 42f, 15f, 12f, 12f, "maroon", "ink", true); k.Tower(62f, -8f, 14f, 14f, 19f, "navy", "ink", true); k.Tower(52f, 34f, 16f, 16f, 23f, "card_dark", "ink", true);
        k.Sky(new Rect(-37f, -22f, 76f, 62f), true, false, Weather.EKind.Rain, Weather.EKind.Storm, Weather.EKind.Cloudy, Weather.EKind.Fog, Weather.EKind.Breezy);
        Getaway cart = k.Vehicle("laundry_cart", 8f, -8.2f, -90f, new Vector3(0f, 1.6f, -1.9f), "Roll away", "Jump on the laundry cart standing in the street in front of Bubbles.", 0f, 0f, 0f, false, 8f);
        End(k, "Laundromat", cart, k.Point("Checkout", 2.6f, 14.6f, 0f), k.Point("Exit", 19.4f, -1.6f, -45f), null, k.Area(2.6f, 7f, 1.6f, 11f), k.Area(8f, 7f, 5f, 2f), k.Area(13.6f, 2.6f, 2f, 3f), k.Area(-23.4f, 3f, 2f, 4f), k.Area(-15.2f, 9f, 3f, 8f), k.Area(2f, -3.4f, 20f, 2f), k.Area(-22f, 22f, 12f, 2f), k.Area(-6f, 8f, 5f, 1.4f));
    }

    /// <summary>A wall of dryers. Three drums stand open, and each of them can have something in it.</summary>
    private static void LaundromatDryer(PlaceKit k, float x, float z, float turn, params Item[] sweets)
    {
        Quaternion q = Quaternion.Euler(0f, turn, 0f); Vector3 at = new Vector3(x, 0f, z);
        GameObject made = k.Put("dryer_bank", x, z, turn, 0f, false); k.KeepOut(made.transform, new Vector3(0f, 1f, 0.2f), new Vector3(2.8f, 2.4f, 1.5f));
        void Solid(float cx, float cy, float cz, float sx, float sy, float sz) => k.Collider(at + q * new Vector3(cx, cy, cz), new Vector3(sx, sy, sz), q);
        Solid(0f, 1.1f, -0.38f, 2.5f, 2.2f, 0.12f); Solid(0f, 0.2f, 0f, 2.5f, 0.4f, 0.8f); Solid(0f, 2.12f, 0f, 2.5f, 0.14f, 0.8f); Solid(0f, 1.2f, 0f, 2.5f, 0.16f, 0.8f); foreach (float s in new[] { -1.2f, -0.4f, 0.4f, 1.2f }) Solid(s, 1.1f, 0f, 0.1f, 2.2f, 0.8f);
        Solid(0.8f, 0.8f, 0f, 0.8f, 0.8f, 0.8f); Solid(-0.8f, 0.8f, 0f, 0.8f, 0.8f, 0.8f); Solid(0f, 1.65f, 0f, 0.8f, 0.9f, 0.8f);
        foreach (int c in new[] { -1, 0, 1 }) { Vector3 p = at + q * new Vector3(c * 0.8f, 0f, 0f); k.Goods(k.Point("Drum", p.x, p.z, turn), 0.62f, new[] { c == 0 ? 0.445f : 1.325f }, 0.12f, true, false, 1.45f, sweets); }
    }
}
