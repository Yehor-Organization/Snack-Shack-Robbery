using UnityEngine;

public static partial class Places
{
    /// <summary>A tiled barrel vault, seen from below, with ribs. It runs along X or Z and springs from both long sides.</summary>
    private static void SubwayStationVault(PlaceKit k, bool alongX, float x0, float z0, float x1, float z1, float spring, float rise, int n, string a, string b, string rib, float every)
    {
        float from = alongX ? x0 : z0, to = alongX ? x1 : z1, side = alongX ? z0 : x0, half = ((alongX ? z1 : x1) - side) / 2f; int parts = Mathf.Max(1, Mathf.RoundToInt((to - from) / every));
        Vector3 At(int i, float u, float lift) { float t = Mathf.PI * i / n, v = side + half - Mathf.Cos(t) * (half + lift), y = spring + Mathf.Sin(t) * (rise + lift); return alongX ? new Vector3(u, y, v) : new Vector3(v, y, u); }
        for (int p = 0; p < parts; p++)
        {
            float u = Mathf.Lerp(from, to, p / (float)parts), w = Mathf.Lerp(from, to, (p + 1) / (float)parts);
            for (int i = 0; i < n; i++)
            {
                string color = i == 0 || i == n - 1 ? b : a; if (alongX) k.Face(color, At(i, u, 0f), At(i, w, 0f), At(i + 1, w, 0f), At(i + 1, u, 0f)); else k.Face(color, At(i, u, 0f), At(i + 1, u, 0f), At(i + 1, w, 0f), At(i, w, 0f));
                if (rib == null) continue; float r = p == 0 ? u + 0.2f : u; Vector3 c = At(i, r, -0.06f), d = At(i + 1, r, -0.06f), e = d - c; k.Box((c + d) / 2f, new Vector3(0.34f, 0.16f, e.magnitude + 0.05f), rib, Quaternion.LookRotation(e));
            }
        }
        k.Collider(new Vector3((x0 + x1) / 2f, spring + 0.12f, (z0 + z1) / 2f), new Vector3(x1 - x0, 0.1f, z1 - z0), Quaternion.identity);
    }

    /// <summary>The half circle that closes the end of the big vault. Looks along +X or -X.</summary>
    private static void SubwayStationEnd(PlaceKit k, float x, float z0, float z1, float spring, float rise, bool east, string color)
    {
        const int n = 12; var rim = new Vector3[n + 1]; float mid = (z0 + z1) / 2f, half = (z1 - z0) / 2f;
        for (int i = 0; i <= n; i++) { float t = Mathf.PI * i / n; rim[east ? i : n - i] = new Vector3(x, spring + Mathf.Sin(t) * rise, mid + Mathf.Cos(t) * half); }
        k.Face(color, rim);
    }

    /// <summary>A flat floor with any outline. Corners go counter-clockwise seen from above.</summary>
    private static void SubwayStationFloor(PlaceKit k, float y, string color, Vector2[] p)
    {
        var up = new Vector3[p.Length]; for (int i = 0; i < p.Length; i++) up[i] = new Vector3(p[p.Length - 1 - i].x, y, p[p.Length - 1 - i].y); k.Face(color, up);
    }

    /// <summary>A platform column with a tiled foot.</summary>
    private static void SubwayStationPillar(PlaceKit k, float x, float z, float high)
    {
        k.Box(new Vector3(x, high / 2f, z), new Vector3(0.5f, high, 0.5f), "cream", null, true); k.Box(new Vector3(x, 0.55f, z), new Vector3(0.62f, 1.1f, 0.62f), "teal"); k.Box(new Vector3(x, 1.14f, z), new Vector3(0.68f, 0.1f, 0.68f), "mustard"); k.Box(new Vector3(x, 0.1f, z), new Vector3(0.7f, 0.2f, 0.7f), "charcoal"); k.Box(new Vector3(x, high - 0.3f, z), new Vector3(0.8f, 0.26f, 0.8f), "teal");
    }

    // ---------------------------------------------------------------- Crumb Street, five minutes before the last train
    public static void SubwayStation()
    {
        PlaceKit k = Begin("SubwayStation", -10f, -31.8f, 0f);
        Sky("SubwayStation", 80f, 20f, C(0.80f, 0.84f, 1f), 0.02f, C(0.36f, 0.37f, 0.40f), C(0.40f, 0.38f, 0.35f), C(0.27f, 0.26f, 0.25f), C(0.01f, 0.01f, 0.02f), C(0.02f, 0.02f, 0.03f), 0f, C(0.10f, 0.10f, 0.12f), 34f, 120f);
        Color tube = C(1f, 0.94f, 0.80f), cold = C(0.78f, 0.92f, 1f), amber = C(1f, 0.70f, 0.36f), red = C(1f, 0.38f, 0.28f);
        k.Bounds(-34f, -36f, 35f, 23f);
        PlaceKit.Gap D(float a, float b, float t = 2.6f) => PlaceKit.Door(a, b, t);
        PlaceKit.Gap G(float a, float b, float lo = 0.9f, float hi = 2.8f) => PlaceKit.Window(a, b, lo, hi);
        k.Box(new Vector3(0.5f, 11.4f, -7f), new Vector3(78f, 0.4f, 66f), "ink");        // the street, as seen by a mole

        // The great tube: a platform on each side of two tracks, joined at the west end where the rails stop
        const float pit = 3.7f, spring = 4.2f, rise = 4.6f; const float end = -22.5f;
        k.Tiles(-30f, -12f, 33f, -pit, 1.5f, "tile_a", "tile_b", 0.02f); k.Tiles(-30f, pit, 33f, 12f, 1.5f, "tile_a", "tile_b", 0.02f); k.Tiles(-30f, -pit, end, pit, 1.5f, "tile_b", "tile_a", 0.02f);
        k.Ground(end, -pit, 120f, pit, "charcoal", -1.14f); foreach (int s in new[] { -1, 1 }) { k.Box(new Vector3(48.7f, -0.57f, s * (pit + 0.04f)), new Vector3(142.4f, 1.16f, 0.1f), "leather"); k.Ground(end, s > 0 ? 4.1f : -4.5f, 33f, s > 0 ? 4.5f : -4.1f, "mustard", 0.028f); for (int i = 0; i < 10; i++) k.Put("rails", -16.2f + i * 10f, s * 2f, 0f, -1.15f, false); }
        k.Box(new Vector3(end - 0.04f, -0.57f, 0f), new Vector3(0.1f, 1.16f, pit * 2f + 0.1f), "leather"); k.Ground(end - 0.8f, -pit, end - 0.4f, pit, "mustard", 0.028f); foreach (int s in new[] { -1, 1 }) { k.Box(new Vector3(end + 0.7f, 0.1f, s * 2f), new Vector3(0.4f, 0.5f, 2.4f), "red", null, true); k.Box(new Vector3(end + 0.45f, -0.6f, s * 2f), new Vector3(0.3f, 1.05f, 1.4f), "charcoal"); }
        void Pit(float x0, float x1) => k.Collider(new Vector3((x0 + x1) / 2f, 1.5f, 0f), new Vector3(x1 - x0, 3f, pit * 2f), Quaternion.identity, 2);
        const float c0 = 4.2f, c1 = 7f; Pit(end, c0); Pit(c1, 33f); for (int i = 0; i < 9; i++) k.Box(new Vector3(c0 + 0.17f + i * 0.31f, -0.05f, 0f), new Vector3(0.29f, 0.14f, pit * 2f + 0.4f), i % 3 == 1 ? "wood_dark" : "wood"); foreach (float x in new[] { c0 - 0.1f, c1 + 0.1f }) k.Box(new Vector3(x, -0.02f, 0f), new Vector3(0.14f, 0.2f, pit * 2f + 0.2f), "mustard");        // the crossing for the staff
        k.Wall(-30f, -12f, 33f, -12f, spring, "charcoal", "cream", true, D(1f, 4f, 2.9f), D(17.6f, 22.4f, 3.1f), D(34.6f, 36.4f), D(48.6f, 50.4f), D(54.4f, 57.6f, 2.9f)); k.Wall(33f, 12f, -30f, 12f, spring, "charcoal", "cream", true, D(5f, 6.8f), D(26f, 27.8f), G(29f, 31.6f, 1.1f, 2.6f), D(42.4f, 44.2f), D(58f, 59.8f)); k.Wall(-30f, 12f, -30f, -12f, spring, "charcoal", "cream", true);
        k.Wall(33f, -12f, 33f, 12f, spring, "charcoal", "cream", true, D(12f - pit - 0.3f, 12f + pit + 0.3f, 4f)); SubwayStationVault(k, true, -30f, -12f, 33f, 12f, spring + 0.1f, rise, 12, "cream", "teal", "teal", 7f); SubwayStationEnd(k, -29.9f, -12f, 12f, spring + 0.1f, rise, false, "tile_a"); SubwayStationEnd(k, 32.9f, -12f, 12f, spring + 0.1f, rise, true, "tile_a");
        // and the tunnel it goes into
        foreach (int s in new[] { -1, 1 }) k.Box(new Vector3(76.6f, 1.5f, s * (pit + 0.45f)), new Vector3(87f, 5.4f, 0.6f), "ink"); k.Box(new Vector3(76.6f, 4.3f, 0f), new Vector3(87f, 0.4f, 9f), "ink"); k.Box(new Vector3(120f, 1.5f, 0f), new Vector3(0.4f, 6f, 9f), "ink"); for (int i = 0; i < 9; i++) k.Box(new Vector3(37f + i * 8f, 2.6f, 3.8f), new Vector3(0.7f, 0.14f, 0.1f), "mustard"); k.Collider(new Vector3(33.4f, 1.5f, 0f), new Vector3(0.3f, 3f, 8f), Quaternion.identity, 2);
        k.Put("metro_train", -9f, -2f, -90f, 0f, false); k.Collider(new Vector3(-9f, 1.5f, -2f), new Vector3(11.2f, 3f, 2.9f), Quaternion.identity); k.Put("handcar", -9f, 2f, 90f, -0.8f, false); k.Put("signal", 32.2f, 4.4f, -90f, 0f, true, 0.9f);

        // Both platforms
        foreach (float x in new[] { -25f, -18f, -11f, -4f, 10f, 17f, 24f, 30.4f }) foreach (int s in new[] { -1, 1 }) SubwayStationPillar(k, x, s * 7.6f, 7.4f);
        foreach (float x in new[] { -15f, 16f }) { k.Put("metro_sign", x, 11.84f, 180f, 2.7f, false); k.Put("metro_sign", x + (x < 0f ? 0f : -4f), -11.84f, 0f, 2.7f, false); } k.Put("metro_sign", -29.84f, 0f, 90f, 2.8f, false); k.Put("metro_map", -17f, -11.86f, 0f, 1.9f, false); k.Put("metro_map", 10f, 11.86f, 180f, 1.9f, false); k.Put("metro_map", -29.86f, -7.6f, 90f, 1.9f, false, 0.9f);
        k.Stand("metro_kiosk", -5.4f, -9.9f, 0f, 0.95f, 2.8f, 0.55f, false, 1.15f, I("Pretzel"), I("Soda"), I("Crisps")); k.Hide(-5.4f, -11.3f, 3f, 1f, true);
        k.Put("bench", -14.4f, -11.3f, 0f); k.Put("bench", -25f, -6.4f, -90f); k.Put("bench", 14.4f, -11.2f, 0f); k.Put("vending", 21.4f, -11.4f, 0f); k.Put("vending", 22.5f, -11.4f, 0f); k.Hide(23.6f, -11.3f, 1f, 1.1f, true); k.Put("luggage_pile", 29.6f, -11f, 0f); k.Put("luggage_pile", 32f, -8.8f, -90f); k.Hide(31.4f, -10.6f, 1.6f, 1.4f, false); k.Put("bin", 17f, -6.8f); k.Put("bin", -18f, -6.8f); k.Fort(10f, -10.2f, 0f); k.Fort(-20.6f, -9.9f, 0f);
        k.Table("table_farm", 27.4f, -7.6f, 90f, true, I("Baguette"), I("Headphones"), I("ChocolateBar"));
        k.Stand("metro_kiosk", -20f, 9.9f, 180f, 0.95f, 2.8f, 0.55f, false, 1.15f, I("Pretzel"), I("Baguette"), I("Banana")); k.Hide(-20f, 11.3f, 3f, 1f, true); k.Put("bench", -11f, 6.4f, 180f); k.Put("bench", 20.6f, 11.3f, 180f); k.Put("bench", 13f, 11.3f, 180f); k.Put("arcade", -24.4f, 11.4f, 180f); k.Fort(-1.8f, 8.4f, 180f); k.Put("luggage_pile", 17f, 9.4f, 180f); k.Put("bin", 10f, 6.8f); k.Put("bin", -4f, 6.8f); k.Put("kitty_grey", 22.6f, 8f, 200f, 0f, false); k.Table("table_plain", 30.3f, 10.9f, 180f, false, I("Headphones"), I("Pretzel")); k.Coats(-28f, 5f, 90f); k.Put("plant", -29f, 10.8f); k.Put("plant", -29.1f, -3.4f); k.Hide(24.4f, 10.4f, 1.4f, 1.6f, false); k.Put("con_cone", 23.4f, 9.6f); k.Put("con_bricks", 25.5f, 10.7f, 20f); k.Put("barrier", 24.9f, 9.1f, 0f);
        k.Put("departure_board", -26.4f, 0f, 90f, 4.1f, false, 0.7f); foreach (float x in new[] { -23f, -7f, 9f, 25f }) foreach (int s in new[] { -1, 1 }) k.Lamp(x, 4.9f, s * 8.6f, 11f, 14f, s < 0 ? tube : cold, false); for (int i = 0; i < 8; i++) foreach (int s in new[] { -1, 1 }) { k.Box(new Vector3(-26f + i * 7.7f, 5.35f, s * 8.6f), new Vector3(3.6f, 0.12f, 0.3f), "white"); foreach (int e in new[] { -1, 1 }) k.Box(new Vector3(-26f + i * 7.7f + e * 1.5f, 6f, s * 8.6f), new Vector3(0.05f, 1.3f, 0.05f), "charcoal"); }

        // The ticket hall: twelve sides, a mosaic dome, and one fat column that everybody meets at
        const float hx = -10f, hz = -24.5f, r = 9.5f, hw = 4.1f; Vector3 H(float i, float radius, float y) { float a = (i - 0.5f) * Mathf.PI / 6f; return new Vector3(hx + Mathf.Sin(a) * radius, y, hz - Mathf.Cos(a) * radius); }
        for (int i = 0; i < 12; i++)
        {
            Vector3 a = H(i, r, 0f), b = H(i + 1, r, 0f); k.Wall(a.x, a.z, b.x, b.z, hw, "charcoal", "cream", true, i == 0 ? new[] { D(0.35f, 4.55f, 3.2f) } : i == 3 || i == 9 ? new[] { D(0.96f, 3.96f, 2.9f) } : i == 6 ? new[] { D(0.35f, 4.55f, 3.1f) } : new PlaceKit.Gap[0]);
            k.Face(i % 2 == 0 ? "teal" : "iris_blue", H(i, r, hw), H(i + 1, r, hw), H(i + 1, r * 0.72f, 6f), H(i, r * 0.72f, 6f)); k.Face(i % 2 == 0 ? "cream" : "mustard", H(i, r * 0.72f, 6f), H(i + 1, r * 0.72f, 6f), H(i + 1, r * 0.34f, 7.1f), H(i, r * 0.34f, 7.1f)); k.Face(i % 2 == 0 ? "teal" : "navy", H(i, r * 0.34f, 7.1f), H(i + 1, r * 0.34f, 7.1f), new Vector3(hx, 7.4f, hz));
            Vector3 u = H(i, r * 0.99f, hw + 0.05f), v = H(i, r * 0.72f, 5.94f), w = v - u; k.Box((u + v) / 2f, new Vector3(0.2f, 0.16f, w.magnitude + 0.1f), "gold", Quaternion.LookRotation(w)); u = v; v = H(i, r * 0.34f, 7.02f); w = v - u; k.Box((u + v) / 2f, new Vector3(0.16f, 0.14f, w.magnitude + 0.1f), "gold", Quaternion.LookRotation(w));
        }
        k.Collider(new Vector3(hx, 4.3f, hz), new Vector3(18f, 0.1f, 18f), Quaternion.identity); var twelve = new Vector2[12]; for (int i = 0; i < 12; i++) { Vector3 p = H(i, r, 0f); twelve[i] = new Vector2(p.x, p.z); } SubwayStationFloor(k, 0.02f, "tile_a", twelve);
        k.Disc(hx, hz, 7.6f, 7.6f, "teal", 0.026f, 0f); k.Disc(hx, hz, 7.3f, 7.3f, "tile_b", 0.032f, 0f); k.Disc(hx, hz, 4f, 4f, "mustard", 0.038f, 0f); k.Disc(hx, hz, 3.75f, 3.75f, "cream", 0.044f, 0f);
        foreach (float a in new[] { 0f, 30f, 60f }) { Quaternion q = Quaternion.Euler(0f, a, 0f); k.Box(new Vector3(hx, 3.6f, hz), new Vector3(1.5f, 7.2f, 0.42f), "cream", q, true); k.Box(new Vector3(hx, 3.6f, hz), new Vector3(0.42f, 7.2f, 1.5f), "cream", q, true); k.Box(new Vector3(hx, 0.25f, hz), new Vector3(3.2f, 0.5f, 0.86f), "wood", q, true); k.Box(new Vector3(hx, 0.25f, hz), new Vector3(0.86f, 0.5f, 3.2f), "wood", q, true); k.Box(new Vector3(hx, 1.2f, hz), new Vector3(1.6f, 0.3f, 0.45f), "teal", q); k.Box(new Vector3(hx, 1.2f, hz), new Vector3(0.45f, 0.3f, 1.6f), "teal", q); }
        for (int i = 0; i < 9; i++) k.Put("metro_gate", -17.4f + i * 1.85f, -27.5f, 180f); foreach (float x in new[] { -18.35f, -1.65f }) k.Box(new Vector3(x, 0.5f, -27.5f), new Vector3(1.1f, 1f, 0.16f), "steel", null, true);
        k.Put("metro_tickets", -14.3f, -31.6f, 29f); k.Put("metro_tickets", -5.5f, -31.5f, -30f); k.Put("metro_map", H(2.5f, 9f, 0f).x, H(2.5f, 9f, 0f).z, -60f, 2f, false, 0.7f);
        { Vector3 p = H(8f, 6f, 0f); k.Counter(p.x, p.z, 135f, 3.4f, 0.8f, 1.05f, "maroon", "gold", false, I("Pretzel"), I("Headphones"), I("Lollipop")); p = H(8f, 7.3f, 0f); k.Hide(p.x, p.z, 3.2f, 1.6f, false, 135f); } k.Table("stall_counter", -3.6f, -19.2f, 225f, false, I("Baguette"), I("Donuts"), I("Pretzel")); 
        k.Put("plant", -11.9f, -16.4f); k.Put("plant", -8.1f, -16.4f, 90f); k.Put("luggage_pile", -8f, -20.6f, 15f); k.Put("bin", -17.6f, -22f); k.Lamp(-14f, 4.6f, -25.4f, 10f, 13f, amber, false); k.Lamp(-6f, 4.6f, -25.4f, 10f, 13f, amber, false);
        // Up to the street: nobody is coming down any more
        for (int i = 0; i < 16; i++) k.Box(new Vector3(hx, 0.09f + i * 0.18f, -34.4f - i * 0.34f), new Vector3(4.6f, 0.18f + (i % 2) * 0.002f, 0.36f), i % 2 == 0 ? "tile_b" : "tile_a"); k.Collider(new Vector3(hx, 1.5f, -34.2f), new Vector3(5f, 3f, 0.3f), Quaternion.identity, 2); foreach (int s in new[] { -1, 1 }) k.Box(new Vector3(hx + s * 2.45f, 3f, -37.3f), new Vector3(0.3f, 6.4f, 7.1f), "teal"); k.Box(new Vector3(hx, 6.1f, -37.3f), new Vector3(5.2f, 0.3f, 7.1f), "cream"); k.Box(new Vector3(hx, 4.6f, -40.6f), new Vector3(4.6f, 3f, 0.2f), "iris_blue"); foreach (float x in new[] { -11.4f, -10f, -8.6f }) k.Box(new Vector3(x, 4.5f, -40.45f), new Vector3(0.08f, 3f, 0.08f), "charcoal"); k.Lamp(hx, 5.4f, -37.6f, 5f, 8f, cold, false);

        // Passages
        void Hall(float x0, float z0, float x1, float z1, bool alongX) { k.Tiles(x0, z0, x1, z1, 1f, "tile_b", "teal", 0.018f); SubwayStationVault(k, alongX, x0, z0, x1, z1, 2.8f, 1f, 6, "cream", "tile_a", "teal", 3.4f); }
        k.Wall(-12.3f, -12.14f, -12.3f, -15.3f, 2.9f, "charcoal", "cream", true); k.Wall(-7.7f, -15.3f, -7.7f, -12.14f, 2.9f, "charcoal", "cream", true); Hall(-12.3f, -15.3f, -7.7f, -12.1f, false);
        k.Wall(-29f, -26f, -19.3f, -26f, 2.9f, "charcoal", "cream", true); k.Wall(-19.3f, -23f, -26f, -23f, 2.9f, "charcoal", "cream", true); k.Wall(-26f, -23f, -26f, -12.14f, 2.9f, "charcoal", "cream", true); k.Wall(-29f, -12.14f, -29f, -26f, 2.9f, "charcoal", "cream", true, D(5f, 6.8f, 2.4f)); Hall(-26f, -26f, -19.2f, -23f, true); Hall(-29f, -26f, -26f, -12.1f, false);
        k.Put("metro_busker", -27.4f, -25f, 45f); k.Put("poster_banana", -26.14f, -16f, -90f, -1f, false); k.Put("poster_popcorn", -26.14f, -19f, -90f, -1f, false); k.Lamp(-27.5f, 3.3f, -15f, 4f, 7f, tube, false); k.Lamp(-24.6f, 3.3f, -24.5f, 5f, 8f, tube, false);
        k.Face("tile_a", new Vector3(-26f, 2.7f, -25.95f), new Vector3(-26f, 3.9f, -25.95f), new Vector3(-29f, 3.9f, -25.95f), new Vector3(-29f, 2.7f, -25.95f)); k.Face("mustard", new Vector3(24f, 3.6f, -12.2f), new Vector3(24f, 4.9f, -12.2f), new Vector3(28f, 4.9f, -12.2f), new Vector3(28f, 3.6f, -12.2f));
        // a cupboard the cleaners know
        k.Wall(-33f, -21.4f, -29f, -21.4f, 2.7f, "charcoal", "grey", false); k.Wall(-29f, -14.6f, -33f, -14.6f, 2.7f, "charcoal", "grey", false); k.Wall(-33f, -14.6f, -33f, -21.4f, 2.7f, "charcoal", "grey", false); k.Room(-33f, -21.4f, -29.14f, -14.6f, 2.6f, 1f, "grey", "steel", "grey", "ink"); k.Coats(-31.8f, -15.8f, 0f); k.Rack(-30.9f, -20.6f, 0f, I("Headphones"), I("Teddy"), I("Pretzel")); k.Put("barrel_blue", -32.5f, -18.4f); k.Put("water_cooler", -32.6f, -17.4f, 90f); k.Lamp(-31f, 2.5f, -17.8f, 3f, 6f, amber);

        // The arcade: kiosks, a photo queue, and the two shops that stay open
        k.Wall(-0.55f, -28f, 28f, -28f, 3.6f, "charcoal", "cream", true); k.Wall(28f, -28f, 28f, -12.14f, 3.6f, "charcoal", "cream", true, D(4f, 6f)); k.Wall(24f, -12.14f, 24f, -21f, 3.6f, "mustard", "cream", true, G(2.4f, 5f)); k.Wall(24f, -21f, -0.55f, -21f, 3.6f, "teal", "cream", true, G(1f, 4.4f, 0.7f), D(5.6f, 7.8f), G(9f, 11.4f, 0.7f), D(13.4f, 15.6f), G(17f, 22f, 0.7f)); k.Wall(-0.55f, -21f, -0.55f, -28f, 3.6f, "charcoal", "cream", true, D(2f, 5f, 2.9f));
        k.Tiles(-0.42f, -28f, 28f, -21f, 1.2f, "cream", "maroon", 0.02f); k.Tiles(24f, -21f, 28f, -12.1f, 1.2f, "maroon", "cream", 0.02f); SubwayStationVault(k, true, -0.42f, -28f, 28f, -21f, 3.6f, 1.7f, 8, "cream", "mustard", "maroon", 4.8f); SubwayStationVault(k, false, 24f, -21f, 28f, -12.1f, 3.6f, 1.2f, 6, "cream", "mustard", "maroon", 4.4f); k.Face("cream", new Vector3(27.86f, 3.6f, -21f), new Vector3(27.86f, 5.4f, -21f), new Vector3(27.86f, 5.4f, -28f), new Vector3(27.86f, 3.6f, -28f)); k.Face("cream", new Vector3(-0.4f, 3.6f, -28f), new Vector3(-0.4f, 5.4f, -28f), new Vector3(-0.4f, 5.4f, -21f), new Vector3(-0.4f, 3.6f, -21f));
        k.Stand("metro_kiosk", 5f, -26.85f, 0f, 0.95f, 2.8f, 0.55f, false, 1.15f, I("Pretzel"), I("Lollipop")); k.Stand("metro_kiosk", 17.8f, -26.85f, 0f, 0.95f, 2.8f, 0.55f, false, 1.15f, I("Baguette"), I("Pretzel"), I("Headphones")); k.Put("portaloo", 8.6f, -27.2f, 0f); k.Put("portaloo", 10f, -27.2f, 0f); k.Hide(7.4f, -27.3f, 0.9f, 1.1f, true); k.Coats(12.6f, -26.6f, 0f); k.Put("bench", 14.6f, -27.4f, 0f); k.Put("arcade", 21f, -27.3f, 0f); k.Put("arcade", 22f, -27.3f, 10f); k.Fort(25.4f, -26f, 180f); k.Put("plant", 1f, -27f); k.Put("rope_post", 9.4f, -25.4f, 0f); k.Put("luggage_pile", 27.2f, -19.4f, -90f); k.Put("board_pizza", 14.6f, -27.86f, 0f, 2.3f, false, 0.7f);
        k.Lamp(3f, 4.4f, -24.5f, 8f, 10f, amber, false); k.Lamp(13f, 4.4f, -24.5f, 8f, 10f, amber, false); k.Lamp(23.6f, 4.4f, -24f, 8f, 11f, amber, false); foreach (float x in new[] { 3f, 8f, 13f, 18f, 23.6f }) { k.Box(new Vector3(x, 4.7f, -24.5f), new Vector3(0.5f, 0.3f, 0.5f), "white"); k.Box(new Vector3(x, 5.05f, -24.5f), new Vector3(0.06f, 0.5f, 0.06f), "brass"); }
        // Shops
        k.Wall(1f, -12.14f, 1f, -21f, 3.5f, "charcoal", "mustard", true); k.Wall(12f, -21f, 12f, -12.14f, 3.4f, "wood", "mustard", true, G(3.4f, 6f, 1.2f, 2.5f)); k.Room(1f, -21f, 12f, -12.14f, 3.4f, 1f, "wood", "tan", "cream", "ink"); k.Room(12f, -21f, 24f, -12.14f, 3.4f, 1f, "navy", "denim", "white", "ink");
        k.Put("sign_bakery", 5.4f, -21.14f, 180f, 3.05f, false, 0.8f); k.Counter(8.8f, -15.4f, 180f, 5f, 0.8f, 1.05f, "wood_dark", "cream", false, I("Baguette"), I("Baguette"), I("Pretzel")); k.Hide(8.8f, -14.1f, 4.6f, 1.5f, false); k.LowShelf(4.4f, -17f, 90f, I("Baguette"), I("Pretzel"), I("Pie"), I("Donuts")); k.Put("pizza_oven", 2.6f, -13.8f, 135f, 0f, true, 0.8f); k.Put("fridge_home", 11.5f, -20.2f, -90f); k.Put("stock_bags", 6.4f, -20.2f, 0f, 0f, true, 0.8f); k.Lamp(6.4f, 3.36f, -17f, 8f, 10f, amber);
        k.Put("jukebox", 23.4f, -14f, -90f); k.LowShelf(19.8f, -17f, 0f, I("Headphones"), I("Radio"), I("Headphones"), I("Console")); k.LowShelf(14.6f, -15.6f, 90f, I("Headphones"), I("Laptop"), I("Radio")); k.Counter(22.4f, -19.4f, 0f, 2f, 0.8f, 1.05f, "iris_blue", "white", false, I("Headphones"), I("Radio")); k.Put("saloon_piano", 15.4f, -12.8f, 180f); k.Coats(21.6f, -13.4f, 0f); k.Coats(13.3f, -19.6f, 0f); k.Lamp(18f, 3.36f, -17f, 8f, 10f, cold);

        // Behind the north platform: pipes, damp and people who should be working
        const float s1 = 3f;
        k.Wall(-30f, 21.6f, -30f, 12.14f, s1, "charcoal", "grey", false); k.Wall(33f, 21.6f, -30f, 21.6f, s1, "charcoal", "grey", false); k.Wall(33f, 12.14f, 33f, 21.6f, s1, "charcoal", "grey", false); k.Wall(-30f, 15.3f, -6f, 15.3f, s1, "grey", "teal", false, D(2f, 3.8f), D(9.6f, 11.4f), D(16f, 17.8f)); k.Wall(-17f, 15.3f, -17f, 21.6f, s1, "teal", "teal", false); k.Wall(-6f, 15.3f, -6f, 21.6f, s1, "grey", "teal", false, D(3.4f, 5.2f)); k.Wall(-1f, 18.3f, -1f, 12.14f, s1, "grey", "mustard", false); k.Wall(33f, 18.3f, -1f, 18.3f, s1, "grey", "mustard", false, D(2f, 3.8f), D(17.4f, 19.2f), D(29.4f, 31.2f)); k.Wall(10f, 12.14f, 10f, 18.3f, s1, "mustard", "mustard", false); k.Wall(22f, 12.14f, 22f, 18.3f, s1, "mustard", "mustard", false, D(3f, 4.8f));
        k.Ground(-30f, 12.1f, 33f, 21.6f, "grey", 0.016f); k.Tiles(-30f, 15.3f, -17f, 21.6f, 1f, "tile_a", "cream", 0.024f); k.Tiles(-17f, 15.3f, -6f, 21.6f, 1f, "teal", "denim", 0.024f); k.Slab(-30f, 12.14f, 33f, 21.6f, s1 - 0.1f, 0.12f, "steel"); foreach (float z in new[] { 12.5f, 12.75f }) k.Box(new Vector3(-15.6f, 2.7f, z), new Vector3(28.6f, 0.13f, 0.13f), z < 12.6f ? "red_dark" : "teal"); foreach (float z in new[] { 21f, 21.25f }) k.Box(new Vector3(13.6f, 2.7f, z), new Vector3(38f, 0.13f, 0.13f), z < 21.1f ? "mustard" : "steel");
        // staff room
        k.Put("sofa", -28.8f, 19.4f, 90f); k.Put("tv", -24f, 20.8f, 180f); k.Table("table_farm", -21.8f, 17.6f, 90f, true, I("Pretzel"), I("Donuts"), I("Baguette")); k.Put("lockers", -18f, 20.9f, 180f); k.Put("lockers", -19.8f, 20.9f, 180f); k.Coats(-28.4f, 16.8f, 0f); k.Put("fridge_home", -26f, 21f, 180f); k.Lamp(-24f, 2.86f, 18.4f, 6f, 9f, amber);
        // signal room, with the bag on the desk
        k.Put("mission_console", -14.6f, 20.7f, 180f); k.Put("mission_console", -11.4f, 20.7f, 180f); k.Put("metro_map", -13f, 21.44f, 180f, 2.05f, false, 0.86f); k.Put("office_chair", -14.4f, 19.3f, 10f); k.Put("office_chair", -11.2f, 19.2f, 330f); k.Put("desk", -15.9f, 17.6f, 90f); BagPickup bag = k.Bag(-15.9f, 1f, 17.6f); k.Hide(-7.2f, 20.6f, 1.6f, 1.4f, false); k.Put("police_lockers", -9f, 20.98f, 180f); k.Lamp(-11.8f, 2.86f, 18f, 6f, 9f, cold);
        // lost property, with a hatch to the platform
        k.Rack(1.8f, 14.6f, 90f, I("Headphones"), I("Teddy"), I("Sneakers")); k.Rack(8.2f, 16.2f, 90f, I("Headphones"), I("Baguette"), I("Laptop")); k.Put("luggage_pile", 4.9f, 17.6f, 180f); k.Coats(8.9f, 13.3f, 0f); k.Put("surfboards", -0.6f, 16.9f, 90f); k.Lamp(5f, 2.86f, 15.4f, 5f, 8f, amber);
        // pumps, and the driver's workshop
        k.Put("pump_unit", 12.4f, 14f, 90f); k.Put("pump_unit", 17.6f, 13.2f, 0f); k.Put("vat", 20.4f, 16.6f, 0f, 0f, true, 0.8f); k.Put("vat", 11.6f, 17f, 0f, 0f, true, 0.6f); k.Hide(20.7f, 14.4f, 1.6f, 1.6f, false); k.Counter(16f, 16f, 0f, 2.4f, 0.7f, 0.92f, "red_dark", "steel", true, I("Soda"), I("Pretzel")); k.Lamp(16.4f, 2.86f, 14.6f, 5f, 9f, red);
        k.Counter(32.2f, 14.6f, -90f, 3.2f, 0.8f, 0.92f, "wood_dark", "steel", false, I("Radio"), I("Baguette"), I("Headphones")); k.Put("tyres", 23.2f, 12.9f); k.Put("moving_boxes", 23f, 17.6f, 20f); k.Put("con_pipe", 24.2f, 20.6f, 0f, 0f, true, 0.55f); k.Put("pallet_boxes", 7.2f, 20.6f, 10f); k.Put("pallet_boxes", 9.7f, 20.6f, 80f); k.Hide(8.45f, 20.8f, 1.1f, 1.2f, false); k.Coats(-3.4f, 20.2f, 0f); k.Put("laundry_cart", -2f, 14f, 10f); k.Hide(32f, 20.8f, 1.4f, 1.3f, false); k.Put("crate", 31f, 20.9f, 15f); k.Lamp(27.6f, 2.86f, 15.4f, 5f, 8f, amber); k.Lamp(-3.4f, 2.86f, 17f, 4f, 8f, red);

        k.Camera(-29.6f, 3.6f, 11.6f, 130f); k.Camera(32.6f, 3.6f, -11.6f, 300f); k.Camera(-17.6f, 3.7f, -21.6f, 130f); k.Camera(-0.2f, 3.3f, -21.4f, 130f); k.Camera(23.6f, 3.1f, -12.6f, 220f); k.Camera(-6.3f, 2.7f, 15.7f, 300f); k.Camera(11.6f, 3.1f, -12.6f, 220f);
        k.Sky(new Rect(-36f, -38f, 73f, 63f), true, true, Weather.EKind.Cloudy);
        Getaway last = k.Vehicle("metro_train", 14.4f, 2f, 90f, new Vector3(0f, 3.5f, -8f), "Mind the gap", "The last train stands at the far platform, beyond the wooden crossing.", 0f, 0f, 0f, false, 15f);
        End(k, "SubwayStation", last, k.Point("Checkout", 4f, -24f, 90f), k.Point("Exit", -10f, -32.4f, 180f), bag, k.Area(-10f, -29.8f, 8f, 1.6f), k.Area(-10f, -19.6f, 5f, 2f), k.Area(12f, -23f, 20f, 2f), k.Area(26f, -16f, 2f, 5f), k.Area(4f, -5.8f, 40f, 1.8f), k.Area(4f, 5.6f, 40f, 1.6f), k.Area(-26.4f, 0f, 3f, 6f), k.Area(7f, -18.2f, 1.6f, 3f), k.Area(17.4f, -19.4f, 5f, 1.4f), k.Area(-24.4f, 18f, 2f, 3f), k.Area(-11.4f, 17.4f, 5f, 1.6f), k.Area(12f, 19.8f, 5f, 1f), k.Area(27f, 15f, 5f, 3f));
    }
}
