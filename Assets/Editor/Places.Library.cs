using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- the City Library: a fan of bookshelves round a glass court with one golden tree
    public static void Library()
    {
        PlaceKit k = Begin("Library", 25f, 31f, 222f);
        Sky("Library", 24f, -128f, C(1f, 0.78f, 0.52f), 1.15f, C(0.54f, 0.54f, 0.64f), C(0.60f, 0.50f, 0.42f), C(0.36f, 0.28f, 0.22f), C(0.26f, 0.42f, 0.68f), C(0.94f, 0.74f, 0.54f), 0f, C(0.92f, 0.78f, 0.62f), 55f, 165f);
        k.Ground(-130f, -130f, 130f, 130f, "olive"); k.Bounds(-32f, -20f, 32f, 36f); Hills(k, "olive", 112f);
        const float h = 3.6f, hall = 5.2f, R = 18f, cz = 8f, yard = 15f;
        Vector2 V(float x, float z) => new Vector2(x, z); Vector3 T(float x, float y, float z) => new Vector3(x, y, z);
        Vector3 Fan(float bearing, float radius) => new Vector3(Mathf.Sin(bearing * Mathf.Deg2Rad) * radius, 0f, cz + Mathf.Cos(bearing * Mathf.Deg2Rad) * radius);
        Vector3 Court(float bearing, float radius) => new Vector3(Mathf.Sin(bearing * Mathf.Deg2Rad) * radius, 0f, yard + Mathf.Cos(bearing * Mathf.Deg2Rad) * radius);

        k.Road(-140f, 140f, -14f); k.Ground(-60f, -10.4f, 60f, -8.6f, "tile_b", 0.03f); k.Path("tile_b", 5f, V(0f, -9f), V(0f, 0f));
        var walk = new Vector2[13]; for (int i = 0; i < 13; i++) { Vector3 p = Fan(-90f + i * 15f, 22.4f); walk[i] = V(p.x, p.z); } k.Path("tan", 1.8f, walk); foreach (int s in new[] { -1, 1 }) k.Path("tan", 1.8f, V(s * 22.4f, 8f), V(s * 23.4f, 0f), V(s * 23.4f, -9f)); k.Path("tan", 1.8f, V(25f, 31f), V(18f, 21.4f));

        // The front wing: foyer in the middle, children on the left, archive on the right
        k.Wall(-21f, 0f, 21f, 0f, h, "leather", "cream", false, PlaceKit.Window(2f, 6.4f, 0.9f, 2.9f), PlaceKit.Window(8f, 12.4f, 0.9f, 2.9f), PlaceKit.Door(19.4f, 22.6f, 2.8f), PlaceKit.Window(28.6f, 31f, 1.9f, 2.9f), PlaceKit.Window(33f, 35.4f, 1.9f, 2.9f));
        k.Wall(21f, 0f, 21f, 8f, h, "leather", "maroon", false, PlaceKit.Door(3.2f, 4.8f, 2.4f)); k.Wall(21f, 8f, 18f, 8f, h, "leather", "maroon", false); k.Wall(-18f, 8f, -21f, 8f, h, "leather", "cream", false); k.Wall(-21f, 8f, -21f, 0f, h, "leather", "mustard", false, PlaceKit.Window(2.4f, 5.6f, 0.9f, 2.9f));
        k.Wall(18f, 8f, -18f, 8f, hall, "cream", "cream", false, PlaceKit.Door(4.6f, 6.4f, 2.5f), PlaceKit.Door(14.8f, 21.2f, 3f), PlaceKit.Door(29.6f, 31.4f, 2.5f));
        k.Wall(-5f, 0f, -5f, 8f, h, "cream", "mustard", false, PlaceKit.Door(3.4f, 5.2f, 2.5f)); k.Wall(5f, 0f, 5f, 8f, h, "maroon", "cream", false, PlaceKit.Door(3.4f, 5.2f, 2.5f));
        // The fan
        for (int i = 0; i < 9; i++)
        {
            Vector3 a = Fan(90f - i * 20f, R), b = Fan(70f - i * 20f, R);
            PlaceKit.Gap[] gaps = i == 1 || i == 7 ? new[] { PlaceKit.Door(2.3f, 3.95f, 2.5f) } : new[] { PlaceKit.Window(0.9f, 2.75f, 0.8f, 4.4f), PlaceKit.Window(3.5f, 5.35f, 0.8f, 4.4f) };
            k.Wall(a.x, a.z, b.x, b.z, hall, "leather", "cream", false, gaps); Vector3 o = (a - T(0f, 0f, cz)).normalized; k.Box(a + o * 0.2f + Vector3.up * 2.7f, T(0.7f, 5.4f, 0.7f), "cream", Quaternion.Euler(0f, 90f - i * 20f, 0f), true);
        }
        // The glass court. Two ways in
        for (int i = 0; i < 8; i++) { Vector3 a = Court(i * 45f - 22.5f, 3.7f), b = Court(i * 45f + 22.5f, 3.7f); k.Wall(a.x, a.z, b.x, b.z, hall, "wood", "wood", false, i == 4 || i == 0 ? PlaceKit.Door(0.55f, 2.28f, 2.6f) : PlaceKit.Window(0.25f, 2.58f, 0.4f, 4.4f)); }

        // Roof: rays of copper running from the court to the rim, on top of a white ceiling
        float Rim(float b) { float s = Mathf.Sin(b * Mathf.Deg2Rad), c = Mathf.Cos(b * Mathf.Deg2Rad), g = yard - cz, far = -g * c + Mathf.Sqrt(g * g * c * c + R * R - g * g); return c < -0.01f ? Mathf.Min(far, g / -c) : far; }
        for (int i = 0; i < 72; i++)
        {
            float b0 = i * 5f, b1 = b0 + 5f; Vector3 i0 = Court(b0, 3.5f), i1 = Court(b1, 3.5f), o0 = Court(b0, Rim(b0) + 0.25f), o1 = Court(b1, Rim(b1) + 0.25f); Vector3 Up(Vector3 p, float y) => p + Vector3.up * y;
            k.Face("white", Up(i1, 5.21f), Up(o1, 5.21f), Up(o0, 5.21f), Up(i0, 5.21f)); k.Face(i / 2 % 2 == 0 ? "teal" : "leaf_dark", Up(i0, 6.6f), Up(o0, 5.42f), Up(o1, 5.42f), Up(i1, 6.6f)); k.Face("cream", Up(i1, 5.2f), Up(i1, 6.7f), Up(i0, 6.7f), Up(i0, 5.2f)); k.Face("cream", Up(i0, 5.2f), Up(i0, 6.7f), Up(i1, 6.7f), Up(i1, 5.2f)); k.Face("cream", Up(o0, 5.1f), Up(o0, 5.46f), Up(o1, 5.46f), Up(o1, 5.1f)); k.Face("cream", Up(o1, 5.1f), Up(o1, 5.46f), Up(o0, 5.46f), Up(o0, 5.1f));
        }
        for (int i = 0; i < 9; i++)
        {
            float z = 9f + i * 2f, far = Mathf.Sqrt(R * R - (z - cz) * (z - cz)), near = Mathf.Abs(z - yard) < 3.6f ? 3.4f : 0f;
            foreach (int s in new[] { -1, 1 }) k.Collider(T(s * (far + near) / 2f, 5.32f, z), T(far - near, 0.18f, 2f), Quaternion.identity);
        }
        k.Slab(-21f, 0f, 21f, 8f, h, 0.12f, "white"); k.Slab(-21.4f, -0.4f, 21.4f, 7.8f, 3.85f, 0.2f, "teal"); k.Box(T(0f, 3.8f, -0.3f), T(42.8f, 0.4f, 0.18f), "cream"); foreach (int s in new[] { -1, 1 }) k.Box(T(s * 21.3f, 3.8f, 3.8f), T(0.18f, 0.4f, 8.2f), "cream");
        foreach (float x in new[] { -4.4f, -2.4f, 2.4f, 4.4f }) k.Put("column", x, -1.8f, 0f); k.Box(T(0f, 3.95f, -1.4f), T(11f, 0.5f, 2.8f), "cream"); foreach (float z in new[] { -2.8f, 0f }) { Vector3 l = T(-5.6f, 4.2f, z), t = T(0f, 6.2f, z), r = T(5.6f, 4.2f, z); k.Face("leather", l, t, r); k.Face("leather", r, t, l); } k.Face("teal", T(-5.8f, 4.18f, -3f), T(-5.8f, 4.18f, 0.2f), T(0f, 6.3f, 0.2f), T(0f, 6.3f, -3f)); k.Face("teal", T(0f, 6.3f, -3f), T(0f, 6.3f, 0.2f), T(5.8f, 4.18f, 0.2f), T(5.8f, 4.18f, -3f));
        k.Put("sign_library", 0f, -2.92f, 180f, 4.75f, false, 0.72f);

        // Floors
        k.Disc(0f, cz, 17.8f, 17.8f, "wood", 0.016f, 0f); k.Tiles(-18.7f, -10.2f, 18.7f, -0.1f, 1.7f, "tile_b", "tan", 0.022f); k.Disc(0f, yard, 7.4f, 6.8f, "maroon", 0.019f, 0f); k.Disc(0f, yard, 6.9f, 6.4f, "red_dark", 0.021f, 0f); k.Tiles(-5f, 0.1f, 5f, 8f, 1f, "cream", "tan", 0.024f); k.Tiles(-20.9f, 0.1f, -5f, 7.9f, 1.4f, "mustard", "orange", 0.024f); k.Tiles(5f, 0.1f, 20.9f, 7.9f, 1.2f, "wood_dark", "brown", 0.024f); k.Disc(0f, yard, 3.5f, 3.5f, "tile_b", 0.027f, 0f); k.Disc(0f, yard, 1.7f, 1.7f, "soil", 0.032f, 0.04f);

        // Shelf aisles bend with the building: an outer ring of five groups and an inner ring of two
        void Shelves(float bearing, float radius, int count, string model) { float step = 2 * Mathf.Asin(1.06f / radius) * Mathf.Rad2Deg; for (int i = 0; i < count; i++) { float b = bearing + (i - (count - 1) / 2f) * step; Vector3 p = Fan(b, radius); k.Put(model, p.x, p.z, b); } }
        foreach (int s in new[] { -1, 1 }) { Shelves(s * 66f, 13.6f, 3, "library_shelf"); Shelves(s * 30f, 13.6f, 3, "library_shelf_dark"); Shelves(s * 63f, 9f, 2, "library_shelf_dark"); } Shelves(0f, 13.6f, 2, "library_shelf");
        foreach (int s in new[] { -1, 1 }) { Vector3 p = Fan(s * 34f, 10.5f); k.Stand("reading_table", p.x, p.z, s * 34f, 0.77f, 2.4f, 0.38f, true, 1f, I("Headphones"), I("Cookies"), I("Laptop")); p = Fan(s * 48f, 16.6f); k.Put("globe_floor", p.x, p.z, s * 40f); p = Fan(s * 20f, 16.3f); k.Coats(p.x, p.z, s * 20f); p = Fan(s * 80f, 16.4f); k.Put("sofa", p.x, p.z, s * 80f + 180f); }
        k.Put("card_catalog", 6.2f, 8.65f, 0f); k.Stand("card_catalog", -6.2f, 8.65f, 0f, 1.12f, 1.2f, 0f, false, 1.1f, I("Cookies")); { Vector3 p = Fan(0f, 16.9f); k.Counter(p.x, p.z, 180f, 2.6f, 0.8f, 0.92f, "wood_dark", "leather", false, I("Headphones"), I("Radio")); }

        // The court: a golden tree, a bench and somebody's tea
        k.Tree("tree", 0f, yard, 0.75f); for (int i = 0; i < 22; i++) { Vector3 p = Court(i * 47f, 0.9f + i * 7 % 10 * 0.23f); k.Box(T(p.x, 0.045f, p.z), T(0.17f, 0.012f, 0.12f), new[] { "mustard", "orange", "red" }[i % 3], Quaternion.Euler(0f, i * 53f, 0f)); } k.Put("bench", 2.55f, yard, -90f); k.Put("flowers", -2.6f, 14f, 0f, 0f, false); k.Put("flowers", -2.2f, 16.0f, 70f, 0f, false);

        // Foyer: the issue desk. Children's corner: a tent made of books. Archive: rows of maroon shelves
        k.Counter(-3.9f, 1.75f, 90f, 2.6f, 0.9f, 0.96f, "wood_dark", "leather", false, I("Cookies"), I("Candy")); k.Coats(3.5f, 1.3f, 0f); k.Put("bench", 4.35f, 6.6f, -90f); k.Put("cork_board", 4.84f, 2.4f, -90f, 1.7f, false, 0.6f);
        k.Put("book_fort", -18.4f, 5.9f, 150f, 0f, false); { Quaternion q = Quaternion.Euler(0f, 150f, 0f); foreach (int s in new[] { -1, 1 }) k.Collider(T(-18.4f, 0.5f, 5.9f) + q * T(s * 0.8f, 0f, 0f), T(0.35f, 1f, 1.7f), q); k.Collider(T(-18.4f, 0.5f, 5.9f) + q * T(-1.65f, 0f, 0f), T(0.9f, 1f, 1.2f), q); } k.Hide(-18.4f, 5.9f, 1.1f, 1.7f, false, 150f);
        k.LowShelf(-9.6f, 2.2f, 0f, I("Teddy"), I("ToyRobot"), I("Cookies")); k.Table("table_farm", -14.6f, 2.0f, 0f, true, I("Cookies"), I("Lemonade")); k.Put("rug", -13.4f, 5.6f, 0f, 0.03f, false); k.Put("teddy", -13.4f, 6.8f, 180f, 0f, true, 2.6f); k.Put("balloons", -20.2f, 0.9f, 0f, 0f, false); k.Put("chair_red", -19.4f, 2f, 60f, 0f, true, 0.7f); k.Put("bunting", -12.6f, 7.6f, 0f, 0f, false); k.Bush(-24.8f, 14.6f, 60f, 1f);
        foreach (float z in new[] { 0.6f, 7.4f }) foreach (float x in new[] { 7.6f, 9.7f }) k.Put("library_shelf_dark", x, z, z < 4f ? 0f : 180f); foreach (float x in new[] { 15.6f, 17.7f }) k.Put("library_shelf_dark", x, 0.6f, 0f); k.Stand("reading_table", 13f, 3.3f, 90f, 0.77f, 2.4f, 0.38f, true, 1f, I("Headphones"), I("Cookies")); k.Put("moving_boxes", 19.6f, 6.9f, 180f); k.Coats(16.4f, 6.6f, 0f); k.Put("lamp_floor", 6f, 6.6f, 0f);

        // The garden in October
        foreach (Vector4 b in new[] { new Vector4(20.6f, 20.2f, 45f, 1f), new Vector4(-20.6f, 20.2f, -45f, 1f), new Vector4(8f, 28.2f, 15f, 1f), new Vector4(-8f, 28.2f, -15f, 1f), new Vector4(25.6f, 12f, 80f, 1f), new Vector4(28.6f, 26f, 30f, 1.1f), new Vector4(-27f, 26f, 30f, 1.1f), new Vector4(-28.6f, 5f, 90f, 1.1f), new Vector4(28.6f, 3f, 90f, 1.1f), new Vector4(-14f, -2.2f, 0f, 1f), new Vector4(14f, -2.2f, 0f, 1f), new Vector4(-26.6f, -5f, 0f, 1f), new Vector4(26.8f, -5f, 0f, 1f), new Vector4(0f, 33.6f, 0f, 1f), new Vector4(-18f, -18.8f, 0f, 1f), new Vector4(-4f, -18.8f, 0f, 1f), new Vector4(10f, -18.8f, 0f, 1f), new Vector4(24f, -18.8f, 0f, 1f) }) k.Bush(b.x, b.y, b.z, b.w);
        k.Stand("picnic", -14.4f, 31.4f, 25f, 0.76f, 1.6f, 0.2f, true, 1.1f, I("Cookies"), I("Soda")); k.Put("hay", 14f, 32.6f, 20f); k.Put("bench", 15.6f, 28.6f, 210f); k.Put("bench", -26f, 18f, 80f); k.Put("bicycle", 8.6f, -1.4f, 85f); k.Put("bicycle", 8.7f, -2.2f, 92f); k.Put("bin", 6.6f, -3f); foreach (int s in new[] { -1, 1 }) { k.Put("topiary", s * 6.8f, -5.6f, 0f); k.Put("topiary", s * 3.6f, -7f, 0f); k.Put("streetlamp", s * 12f, -7.9f, 180f); k.Tree("tree", s * 18f, -5.6f, 1.1f); k.Tree("tree", s * 29.4f, 14.6f, 1.2f); k.Tree("tree", s * 21.6f, 32.4f, 1f); k.Fence(s * 31.4f, -8.4f, s * 31.4f, 35.4f, "hedge", 2.7f); }
        k.Fence(-31.4f, 35.4f, 31.4f, 35.4f, "hedge", 2.7f); k.Fence(-31.4f, -7.8f, -25f, -7.8f, "hedge", 2.7f); k.Fence(25f, -7.8f, 31.4f, -7.8f, "hedge", 2.7f);
        for (int i = 0; i < 90; i++) { float a = i * 137.5f, r = 24f + i * 11 % 60 * 0.2f; Vector3 p = Fan(a % 200f - 100f, r); if (p.z > -7f) k.Box(T(p.x, 0.05f, p.z), T(0.3f, 0.02f, 0.2f), new[] { "mustard", "orange", "red" }[i % 3], Quaternion.Euler(0f, a, 0f)); }

        // Lamps, eyes, town
        Color glow = C(1f, 0.80f, 0.52f); foreach (float b in new[] { -72f, -36f, 0f, 36f, 72f }) { Vector3 p = Fan(b, 15.8f); k.Lamp(p.x, 4.9f, p.z, 10f, 11f, glow); } foreach (float b in new[] { -78f, -40f, 40f, 78f }) { Vector3 p = Fan(b, 9.6f); k.Lamp(p.x, 4.9f, p.z, 10f, 11f, glow); } foreach (float x in new[] { -17f, -9.6f, 0f, 9f, 17f }) k.Lamp(x, 3.45f, 4f, 6f, 9f, glow);
        k.Camera(4.7f, 3.2f, 7.5f, 225f); { Vector3 p = Fan(-24f, 17.3f); k.Camera(p.x, 3.4f, p.z, 100f); p = Fan(84f, 17.2f); k.Camera(p.x, 3.4f, p.z, -60f); }
        for (int i = 0; i < 7; i++) k.Tower(-66f + i * 22f, -29f - i % 2 * 2f, 16f, 11f, 9f + i * 5 % 4 * 3f, new[] { "leather", "cream", "maroon", "tan" }[i % 4], new[] { "teal", "charcoal" }[i % 2], false);
        k.Forest(32, 0f, 10f, 42f, 36f, -110f, 110f, "tree", "tree", "pine"); k.Wild(261, 45, -31f, -7f, 31f, 35f, "flowers", "grass_tall"); k.Lawn(-48f, -8f, 48f, 48f, 0.16f, "olive", "leaf_dark");
        k.Sky(new Rect(-38f, -24f, 76f, 66f), false, false, Weather.EKind.Breezy, Weather.EKind.Sunny, Weather.EKind.Cloudy, Weather.EKind.Rain, Weather.EKind.Fog);
        Getaway van = k.Vehicle("book_van", -8f, -13.4f, 90f, new Vector3(0f, 3.5f, -6.8f), "Drive the book van", "Take the green book van in front of the library.", 0f, 0f, 0f, false, 12f);
        End(k, "Library", van, k.Point("Checkout", -2.2f, 1.75f, 90f), k.Point("Exit", 0f, -7.6f, 0f), null, k.Area(0f, 5.6f, 6f, 3f), k.Area(0f, 9.8f, 10f, 1.2f), k.Area(0f, 23.2f, 9f, 1.4f), k.Area(12.4f, 15f, 3f, 5f), k.Area(-12.4f, 15f, 3f, 5f), k.Area(-13f, 5f, 6f, 1.6f), k.Area(9f, 4f, 4f, 3f), k.Area(0f, -5f, 5f, 4f));
    }
}
