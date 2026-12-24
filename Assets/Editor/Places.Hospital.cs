using System.Linq;
using UnityEngine;

public static partial class Places
{
    /// <summary>A flat face with any outline, seen from above and/or from below. Corners go counter-clockwise seen from above.</summary>
    private static void HospitalPoly(PlaceKit k, float y, string above, string below, params Vector2[] p)
    {
        Vector3[] down = p.Select(c => new Vector3(c.x, y, c.y)).ToArray(), up = down.Reverse().ToArray();
        if (above != null) k.Face(above, up);
        if (below != null) k.Face(below, down);
    }

    /// <summary>A bed with its head at the back, and the meal trolley at its foot.</summary>
    private static void HospitalBed(PlaceKit k, float x, float z, float turn, params Item[] meal)
    {
        k.Put("hosp_bed", x, z, turn); Vector3 foot = new Vector3(x, 0f, z) + Quaternion.Euler(0f, turn, 0f) * Vector3.forward * 1.62f;
        if (meal.Length > 0) k.Counter(foot.x, foot.z, turn, 1f, 0.5f, 0.9f, "steel", "white", false, meal);
    }

    /// <summary>A curtain with room to stand on both sides of it.</summary>
    private static void HospitalCurtain(PlaceKit k, float x, float z, float turn, float room = 1.6f) { k.Put("hosp_curtain", x, z, turn); k.Hide(x, z, 2f, room, true, turn); }

    // ---------------------------------------------------------------- Saint Biscuit's, on a fresh spring morning
    public static void Hospital()
    {
        PlaceKit k = Begin("Hospital", -9.5f, -29.6f, 35f);
        Sky("Hospital", 30f, -48f, C(1f, 0.93f, 0.80f), 1.35f, C(0.60f, 0.72f, 0.74f), C(0.62f, 0.66f, 0.60f), C(0.42f, 0.46f, 0.38f), C(0.24f, 0.58f, 0.74f), C(0.72f, 0.90f, 0.88f), 0f, C(0.86f, 0.95f, 0.90f), 60f, 180f);
        Color clean = C(0.86f, 1f, 0.95f), warm = C(1f, 0.90f, 0.72f);
        k.Ground(-130f, -130f, 130f, 130f, "grass"); k.Bounds(-34f, -32f, 34f, 34f); k.Road(-130f, 130f, -36.4f, 7f);
        PlaceKit.Gap D(float a, float b, float t = 2.6f) => PlaceKit.Door(a, b, t);
        PlaceKit.Gap G(float a, float b, float lo = 0.9f, float hi = 2.8f) => PlaceKit.Window(a, b, lo, hi);
        const float h = 3.8f, c = 3.5f; string mint = "glass";

        // The rotunda in the middle of the cross, with the nurses' station under a skylight
        Vector2[] o = { new Vector2(-6f, -9f), new Vector2(6f, -9f), new Vector2(9f, -6f), new Vector2(9f, 6f), new Vector2(6f, 9f), new Vector2(-6f, 9f), new Vector2(-9f, 6f), new Vector2(-9f, -6f) };
        PlaceKit.Gap[][] ways = { new[] { D(4f, 8f, 3f) }, new[] { D(1.1f, 3.1f) }, new[] { D(1.2f, 3.2f), D(8.6f, 10.6f) }, new[] { G(0.6f, 3.6f, 0.6f, 3.4f) }, new[] { D(4.2f, 7.8f, 3f) }, new[] { D(1.1f, 3.1f) }, new[] { D(4.4f, 7.6f, 3f) }, new[] { G(0.6f, 3.6f, 0.6f, 3.4f) } };
        for (int i = 0; i < 8; i++) { Vector2 a = o[i], b = o[(i + 1) % 8]; k.Wall(a.x, a.y, b.x, b.y, 5.2f, "white", mint, true, ways[i]); }
        k.NoGrass(-9f, -9f, 9f, 9f); HospitalPoly(k, 0.02f, "tile_b", null, o); HospitalPoly(k, 0.026f, "white", null, o.Select(v => v * 0.93f).ToArray()); k.Disc(0f, 0f, 5.2f, 5.2f, "teal", 0.032f, 0f); k.Disc(0f, 0f, 4.95f, 4.95f, "cream", 0.038f, 0f); k.Disc(0f, 0f, 2.2f, 2.2f, "teal", 0.044f, 0f);
        Vector3 R(int i, float s, float y) => new Vector3(o[i % 8].x * s, y, o[i % 8].y * s);
        for (int i = 0; i < 8; i++)
        {
            k.Face("teal", R(i, 1.05f, 5.34f), R(i, 0.5f, 6.7f), R(i + 1, 0.5f, 6.7f), R(i + 1, 1.05f, 5.34f)); k.Face("white", R(i + 1, 1f, 5.2f), R(i + 1, 0.5f, 6.5f), R(i, 0.5f, 6.5f), R(i, 1f, 5.2f)); k.Face(null, R(i, 0.5f, 6.7f), Vector3.up * 8.4f, R(i + 1, 0.5f, 6.7f)); k.Face(null, R(i + 1, 0.5f, 6.7f), Vector3.up * 8.4f, R(i, 0.5f, 6.7f));
            foreach (float y in new[] { 6.6f }) { Vector3 a = R(i, 0.5f, y), b = R(i + 1, 0.5f, y), d = b - a; k.Box((a + b) / 2f, new Vector3(0.22f, 0.26f, d.magnitude + 0.1f), "white", Quaternion.LookRotation(d)); }
            Vector3 u = R(i, 0.5f, 6.7f), w = Vector3.up * 8.4f - u; k.Box(u + w / 2f, new Vector3(0.1f, 0.1f, w.magnitude), "white", Quaternion.LookRotation(w));
        }
        k.Collider(new Vector3(0f, 5.4f, 0f), new Vector3(17.6f, 0.1f, 17.6f), Quaternion.identity);
        for (int i = 0; i < 8; i++)        // the desk, open at the back
        {
            if (i == 0) continue; float a = i * 45f; Vector3 p = Quaternion.Euler(0f, a, 0f) * Vector3.forward * 2.75f;
            Item[] tray = i == 2 ? new[] { I("Jelly"), I("Banana") } : i == 6 ? new[] { I("Jelly"), I("Donuts") } : i == 4 ? new[] { I("Jelly"), I("Jelly"), I("Candy") } : new Item[0];
            k.Counter(p.x, p.z, a, 2.28f, 0.72f, 1.05f, i % 2 == 0 ? "teal" : "white", "cream", false, tray);
        }
        k.Hide(0f, 0f, 3.6f, 3.6f, false); k.Put("office_chair", 1.5f, 0.2f, 240f); k.Put("office_chair", -1.5f, -0.2f, 100f); k.Put("laptop", 1.95f, -1.95f, 315f, 1.05f, false); k.Put("laptop", -1.95f, -1.95f, 45f, 1.05f, false); k.Put("copier", 0f, -1.6f, 0f, 0f, true, 0.8f);
        k.Put("plant", 6.9f, 5.1f); k.Put("plant", -5.3f, -8.1f, 90f); k.Put("wheelchair", -5.2f, 7.3f, 150f); k.Put("wheelchair", 7.6f, 0.3f, -90f); k.Put("wheelchair", 7.5f, -1f, -95f); k.Put("water_cooler", 4.6f, 8.4f, 180f); HospitalCurtain(k, 5f, -7.6f, 0f, 1.5f); HospitalCurtain(k, -7.4f, -3.6f, 90f, 1.5f);
        for (int i = 0; i < 4; i++) { float a = i * 90f; Quaternion q = Quaternion.Euler(0f, a, 0f); k.Box(new Vector3(0f, 4.1f, 0f) + q * Vector3.forward * 1.3f, new Vector3(2.4f, 0.62f, 0.10f), "teal", q); k.Box(new Vector3(0f, 4.1f, 0f) + q * Vector3.forward * 1.37f, new Vector3(0.9f, 0.16f, 0.05f), "cream", q); k.Box(new Vector3(0f, 4.1f, 0f) + q * Vector3.forward * 1.375f, new Vector3(0.16f, 0.5f, 0.05f), "cream", q); k.Box(new Vector3(0f, 5.5f, 0f) + q * new Vector3(1.1f, 0f, 1.2f), new Vector3(0.05f, 2.2f, 0.05f), "steel"); }
        k.Lamp(0f, 4.6f, -5.6f, 9f, 12f, clean, false); k.Lamp(0f, 4.6f, 5.6f, 9f, 12f, clean, false);

        // South: the waiting room, where people have been since Tuesday
        k.Wall(-6f, -9f, -6f, -20f, h, "white", "cream", true, G(0.8f, 3.4f), D(4.6f, 6.4f), G(7.6f, 10.2f)); k.Wall(-6f, -20f, -3f, -23.5f, h, "white", "cream", true, G(0.7f, 3.9f, 0.5f)); k.Wall(-3f, -23.5f, 3f, -23.5f, h, "white", "cream", true, D(1.5f, 4.5f, 2.8f)); k.Wall(3f, -23.5f, 6f, -20f, h, "white", "cream", true, G(0.7f, 3.9f, 0.5f)); k.Wall(6f, -20f, 6f, -9f, h, "white", "cream", true, G(0.8f, 3.2f));
        k.Room(-6f, -20f, 6f, -9f, c, 1f, "tile_a", "white", "white", "steel"); Vector2[] nose = { new Vector2(-6f, -20f), new Vector2(-3f, -23.5f), new Vector2(3f, -23.5f), new Vector2(6f, -20f) }; HospitalPoly(k, 0.02f, "teal", null, nose); HospitalPoly(k, c, null, "white", nose); HospitalPoly(k, c + 0.47f, "steel", null, nose); k.NoGrass(-6f, -23.5f, 6f, -20f); k.Collider(new Vector3(0f, c, -21.6f), new Vector3(9f, 0.1f, 3.4f), Quaternion.identity);
        k.Counter(3.5f, -12.6f, -90f, 4.4f, 0.8f, 1.05f, "teal", "cream", false, I("Banana"), I("Candy"), I("Jelly")); k.Hide(4.9f, -12.6f, 1.8f, 3.8f, false); k.Put("laptop", 3.7f, -13.8f, 90f, 1.05f, false); k.Put("office_chair", 5f, -15.2f, 250f);
        k.Row("chair", -5.45f, -19.2f, 90f, 4, 0f, 0.72f); k.Row("chair_red", 5.45f, -19.2f, -90f, 3, 0f, 0.72f); k.Put("bench", -2.66f, -17.2f, -90f); k.Put("bench", -2.02f, -17.2f, 90f); k.Put("plant", -2.4f, -19.4f, 40f); k.Put("vending", 5.4f, -16.4f, -90f); k.Put("teddy", -4.9f, -16f, 70f, 0f, true, 3.4f); k.Put("water_cooler", 5.5f, -9.8f, -90f);
        k.Table("stall_counter", -4.9f, -10.4f, 90f, false, I("Banana"), I("Teddy"), I("ChocolateBar")); k.Put("balloons", 2.7f, -10f, 0f, 0f, false, 0.7f); k.Put("board_wanted", 5.84f, -12.6f, -90f, 2.5f, false, 0.6f); k.Lamp(0f, c - 0.02f, -12.6f, 7f, 10f, clean); k.Lamp(0f, c - 0.02f, -18.6f, 7f, 10f, clean);

        // West: the ward, and the professor's office at its end
        k.Wall(-9f, 6f, -27f, 6f, h, "white", mint, true, G(0.8f, 3.4f), G(4.8f, 7.2f), G(8.6f, 11.2f), D(14.4f, 16.2f)); k.Wall(-27f, 6f, -27f, -6f, h, "white", "wood", true, G(1.2f, 4.4f), G(7.6f, 10.8f)); k.Wall(-27f, -6f, -9f, -6f, h, "white", mint, true, G(1.6f, 4.6f), D(9.2f, 11f), G(12.6f, 16.4f)); k.Wall(-21f, -6f, -21f, 6f, c, "wood", mint, true, D(5f, 6.8f));
        k.Room(-27f, -6f, -21f, 6f, c, 1f, "wood", "tan", "cream", "steel"); k.Room(-21f, -6f, -9f, 6f, c, 1f, "white", "tile_a", "white", "steel"); k.Ground(-20.8f, -1.1f, -9.2f, -0.9f, "teal", 0.028f); k.Ground(-20.8f, 0.9f, -9.2f, 1.1f, "teal", 0.028f);
        Item[] meal = { I("Jelly"), I("Jelly"), I("Banana") };
        HospitalBed(k, -19.4f, 4.7f, 180f, meal); HospitalBed(k, -15.4f, 4.7f, 180f, I("Jelly"), I("Soda")); HospitalBed(k, -11.4f, 4.7f, 180f, meal); HospitalCurtain(k, -17.4f, 4.6f, 90f, 1.7f); HospitalCurtain(k, -13.4f, 4.6f, 90f, 1.7f);
        HospitalBed(k, -19.7f, -4.7f, 0f, I("Jelly"), I("Banana")); HospitalBed(k, -14.4f, -4.7f, 0f, meal); HospitalBed(k, -10.4f, -4.7f, 0f, I("Jelly"), I("Pie")); HospitalCurtain(k, -12.4f, -4.6f, 90f, 1.7f);
        k.Put("wheelchair", -18.2f, 0.1f, 80f); k.Put("laundry_cart", -12.4f, 0.1f, 90f); k.Put("balloons", -9.6f, 5.2f, 0f, 0f, false); k.Put("teddy", -14.4f, -4.7f, 10f, 0.69f, false, 1.6f); k.Put("board_cone", -15.4f, 5.86f, 180f, 3.05f, false, 0.4f); k.Lamp(-15f, c - 0.02f, 0f, 9f, 12f, clean);
        k.Put("desk", -24.6f, -1.6f, 90f); BagPickup bag = k.Bag(-24.6f, 1f, -1.1f); k.Put("office_chair", -25.9f, -1.7f, 90f); k.Put("bookshelf", -26.7f, 0.9f, 90f); k.Put("globe_floor", -22f, -5.2f); k.Put("bookshelf", -26.7f, -5f, 90f); k.Coats(-22.4f, 4.7f, 0f); k.Hide(-26.1f, -3.3f, 1.4f, 1.4f, false); k.Put("plant", -26.2f, 5.1f); k.Put("rug", -24f, 2f, 0f, 0.03f, false); k.Put("sofa", -24.6f, -5.3f, 0f); k.Lamp(-24f, c - 0.02f, 0f, 7f, 9f, warm);

        // East: first the pictures, then the operating theatre
        k.Wall(9f, -6f, 27f, -6f, h, "white", mint, true, G(0.8f, 2.6f), D(11f, 13.8f)); k.Wall(27f, -6f, 27f, 6f, h, "white", mint, true, G(4.4f, 8f, 1.2f)); k.Wall(27f, 6f, 9f, 6f, h, "white", mint, true, G(1.4f, 3f, 1.4f), D(12.6f, 14.4f)); k.Wall(17.5f, -6f, 17.5f, 6f, c, mint, mint, true, D(8.6f, 10.6f));
        k.Room(9f, -6f, 17.5f, 6f, c, 1f, "tile_b", "steel", "white", "steel"); k.Room(17.5f, -6f, 27f, 6f, c, 1f, mint, "white", "white", "steel");
        k.Put("hosp_xray", 16.3f, -1.2f, -90f); k.Put("mission_console", 14.4f, -5.3f, 0f, 0f, true, 0.85f); k.Box(new Vector3(14f, 1.1f, -3.7f), new Vector3(2.6f, 2.2f, 0.12f), "steel", null, true); k.Box(new Vector3(14f, 1.55f, -3.7f), new Vector3(1.1f, 0.6f, 0.14f), "iris_blue"); k.Hide(14f, -4.3f, 2.4f, 1f, false); k.Coats(10.4f, 0.2f, 0f);
        k.Counter(10.7f, 5.4f, 180f, 2.4f, 0.7f, 0.92f, "white", "teal", false, I("Banana"), I("Donuts")); k.Put("board_donut", 10.7f, 5.86f, 180f, 2.5f, false, 0.5f); k.Put("lockers", 16.4f, 5.4f - 0.02f, 180f, 0f, true, 0.9f); k.Lamp(13f, c - 0.02f, 0f, 6f, 9f, C(0.62f, 0.84f, 1f));
        k.Put("hosp_bed", 23f, 1.1f, 90f); k.Put("teddy", 23.3f, 1.1f, 90f, 0.69f, false, 3f); k.Box(new Vector3(23f, 3.1f, 1.1f), new Vector3(0.08f, 0.8f, 0.08f), "steel"); foreach (float a in new[] { 0f, 60f, 120f }) k.Box(new Vector3(23f, 2.66f, 1.1f), new Vector3(1.5f, 0.14f + a * 0.0002f, 0.6f), "steel", Quaternion.Euler(0f, a, 0f)); for (int i = 0; i < 6; i++) k.Box(new Vector3(23f, 2.57f, 1.1f) + Quaternion.Euler(0f, i * 60f + 90f, 0f) * Vector3.forward * 0.5f, new Vector3(0.26f, 0.05f, 0.26f), "white", Quaternion.Euler(0f, i * 60f, 0f));
        k.Counter(22.4f, 5.35f, 180f, 3.4f, 0.8f, 0.92f, "teal", "white", false, I("Jelly"), I("Jelly"), I("Honey")); HospitalCurtain(k, 20.2f, 0.6f, 90f, 1.7f); k.Coats(18.9f, -4.5f, 0f); k.Counter(26.3f, 1f, -90f, 1.8f, 0.7f, 0.92f, "steel", "white", false, I("Jelly"), I("Candy")); k.Put("barrel_blue", 26.4f, 3f); k.Put("barrel_blue", 26.4f, 3.7f); k.Lamp(22.8f, 2.9f, 1.1f, 8f, 11f, clean, false); k.Lamp(24f, c - 0.02f, -3f, 5f, 8f, clean);

        // North: canteen, kitchen and laundry in a crossbar
        k.Wall(6f, 9f, 6f, 17f, h, "white", "mustard", true, G(1f, 3.6f), G(4.6f, 7.2f)); k.Wall(6f, 17f, 13f, 17f, h, "white", mint, true, G(2f, 5f, 1.4f)); k.Wall(13f, 17f, 13f, 27f, h, "white", mint, true, D(6f, 8f)); k.Wall(13f, 27f, -13f, 27f, h, "white", "cream", true, G(6.6f, 8.6f, 1.5f), G(11.4f, 14.4f, 1.5f), G(21.4f, 24.4f, 1.5f)); k.Wall(-13f, 27f, -13f, 17f, h, "white", "cream", true, D(1.8f, 3.6f)); k.Wall(-13f, 17f, -6f, 17f, h, "white", "cream", true, G(1.2f, 4.2f)); k.Wall(-6f, 17f, -6f, 9f, h, "white", "mustard", true, D(3f, 4.8f));
        k.Wall(-6f, 17f, 6f, 17f, c, "mustard", "cream", true, D(1f, 2.8f), D(4.2f, 8.4f, 2.3f), D(9.8f, 11.6f)); k.Wall(3f, 17f, 3f, 27f, c, mint, "cream", true, D(6.4f, 8.2f));
        k.Room(-6f, 9f, 6f, 17f, c, 1f, "cream", "mustard", "white", "steel"); k.Room(-13f, 17f, 3f, 27f, c, 0.8f, "white", "tile_b", "white", "steel"); k.Room(3f, 17f, 13f, 27f, c, 1f, mint, "tile_a", "white", "steel");
        k.Counter(0.3f, 17f, 180f, 4.1f, 0.9f, 1f, "teal", "steel", true, I("Jelly"), I("Banana"), I("Jelly")); k.Put("cafe_table_teal", -3.4f, 10.9f, 0f); k.Put("cafe_table", 3.7f, 11.1f, 0f); k.Put("cafe_table_teal", 3.7f, 14.4f, 0f); k.Put("vending", -5.4f, 15.9f, 90f); k.Put("plant", 5.2f, 9.8f); k.Put("board_cup", -5.86f, 10.8f, 90f, 2.6f, false, 0.45f); k.Lamp(0f, c - 0.02f, 13f, 8f, 10f, warm);
        k.Put("giant_jelly", -8.6f, 21.4f, 0f); k.Put("kitchen", -10.6f, 26.5f, 180f); k.Put("fridge_home", -8.5f, 26.5f, 180f); k.Put("kitchen", -5.8f, 26.5f, 180f); k.Put("ice_chest", -3f, 26.4f, 180f); k.Counter(-3.4f, 21.4f, 0f, 4f, 1f, 0.92f, "teal", "wood", true, I("Jelly"), I("Jelly"), I("Banana")); k.Counter(-12.3f, 19.4f, 90f, 3f, 0.8f, 0.92f, "teal", "white", false, I("Jelly"), I("Banana"), I("Pie"));
        k.Put("mixer", 1.6f, 26f, 200f, 0f, true, 0.9f); k.Coats(1.7f, 20.2f, 0f); k.Put("vat", -11.6f, 22.8f - 0.2f, 90f, 0f, true, 0.6f); k.Hide(-6.9f, 18.1f, 1.8f, 1.3f, false); k.Put("stock_bags", -8.5f, 17.7f, 0f, 0f, true, 0.8f); k.Put("crate", -5.6f, 17.7f); k.Lamp(-9f, c - 0.02f, 22f, 8f, 10f, warm); k.Lamp(-1.6f, c - 0.02f, 22f, 7f, 10f, warm);
        k.Put("washers", 5.4f, 26.4f, 180f); k.Put("washers", 7.7f, 26.4f, 180f); k.Put("dryer_bank", 10.9f, 26.1f, 180f); k.Table("table_plain", 8f, 21.4f, 0f, true, I("Sneakers"), I("Teddy"), I("Banana")); k.Put("laundry_cart", 11.9f, 20.8f, 5f); k.Put("laundry_cart", 10f, 18.2f, 90f); k.Hide(12f, 18.4f, 1.6f, 1.8f, false); k.Put("laundry_basket", 5.6f, 24.2f); k.Coats(7.4f, 18.4f, 0f); k.Lamp(8f, c - 0.02f, 22f, 8f, 11f, clean);

        // Forecourt
        k.Tiles(-4f, -32.7f, 4f, -23.7f, 2f, "tile_b", "cream", 0.014f); k.Slab(-4.4f, -27.4f, 4.4f, -23.7f, 3.2f, 0.28f, "teal"); foreach (float x in new[] { -4f, 4f }) k.Box(new Vector3(x, 1.6f, -27f), new Vector3(0.24f, 3.2f, 0.24f), "white", null, true); k.Put("sign_hospital", 0f, -23.75f, 180f, 4.9f, false); k.Box(new Vector3(0f, 4.6f, -23.5f), new Vector3(8.6f, 1.5f, 0.3f), "white");
        k.Put("bench", -5.2f, -26f, 90f); k.Put("wheelchair", 5.4f, -25.4f, 200f); k.Put("bin", -5.2f, -27.6f); k.Bush(6.8f, -28.4f, 0f); k.Bush(-7.6f, -24.6f, 40f); k.Put("topiary", -4.9f, -30.2f); k.Put("topiary", 4.9f, -30.2f); k.Put("car_teal", 11.8f, -28.8f, 90f); k.Put("car_cream", 17.8f, -28.7f, 88f);
        k.Junction(20.4f, -34f, 26.6f, -30.4f); k.Ground(20.6f, -33f, 26.6f, -30.6f, "charcoal", 0.013f); k.Ground(8.6f, -30.6f, 27f, -26.8f, "charcoal", 0.012f); for (int i = 0; i < 4; i++) k.Ground(8.8f + i * 6f, -30.6f, 8.92f + i * 6f, -26.9f, "white", 0.022f);

        // South east: the ambulance bay. The driveway leaves to the east
        k.Ground(9f, -21f, 120f, -8.6f, "charcoal", 0.016f); k.Ground(18.8f, -8.6f, 24f, -6.1f, "tile_b", 0.018f); for (int i = 0; i < 8; i++) k.Ground(30f + i * 5f, -14.7f, 32.4f + i * 5f, -14.5f, "cream", 0.026f); for (int i = 0; i < 3; i++) k.Ground(10f, -20.6f + i * 4.6f, 17f, -20.4f + i * 4.6f, "mustard", 0.026f);
        k.Slab(18.4f, -10.4f, 24.4f, -6.2f, 3.3f, 0.24f, "red"); foreach (float x in new[] { 18.7f, 24.1f }) k.Box(new Vector3(x, 1.65f, -10f), new Vector3(0.22f, 3.3f, 0.22f), "white", null, true); k.Box(new Vector3(21.4f, 3.75f, -10.4f), new Vector3(3.6f, 0.6f, 0.12f), "white"); k.Box(new Vector3(21.4f, 3.75f, -10.47f), new Vector3(1.2f, 0.16f, 0.05f), "teal"); k.Box(new Vector3(21.4f, 3.75f, -10.475f), new Vector3(0.16f, 0.46f, 0.05f), "teal");
        k.Put("ambulance", 13.4f, -18f, 90f); k.Put("hosp_bed", 15.4f, -9.9f, 100f); k.Put("wheelchair", 12.6f, -9.8f, 150f); k.Fort(29.6f, -8.2f, 180f); k.Put("con_cone", 25.6f, -18.6f); k.Put("con_cone", 23.8f, -18.8f); k.Bush(10.2f, -23.6f, 10f); k.Bush(20f, -23f, 0f); k.Bush(30f, -20.8f, 0f); k.Put("bench", 7f, -15.4f, 90f); k.Bush(8f, -10.6f, 60f, 0.95f);

        // South west: the therapy garden
        k.Path("straw", 1.9f, new Vector2(-7f, -14.4f), new Vector2(-12.6f, -14.6f), new Vector2(-16.8f, -9.6f), new Vector2(-16.9f, -7f)); k.Path("straw", 1.9f, new Vector2(-12.6f, -14.6f), new Vector2(-16f, -21.6f), new Vector2(-13f, -27.4f), new Vector2(-4.6f, -28.6f)); k.Path("straw", 1.9f, new Vector2(-16f, -21.6f), new Vector2(-24.6f, -22.6f), new Vector2(-29.6f, -15f), new Vector2(-29.8f, 2f), new Vector2(-27f, 10f), new Vector2(-24.4f, 7.2f));
        k.Disc(-22.4f, -15.4f, 4.3f, 3.5f, "tan", 0.018f); k.Disc(-22.4f, -15.4f, 3.7f, 2.9f, "teal", 0.028f); k.Collider(new Vector3(-22.4f, 0.5f, -15.4f), new Vector3(6f, 1f, 4.6f), Quaternion.identity, 2); k.Put("pool_duck", -22.8f, -15.2f, 130f, 0f, false, 0.5f); k.Put("flowers", -20f, -11.8f, 0f, 0f, false); k.Put("flowers", -25.6f, -18.4f, 60f, 0f, false);
        k.Put("garden_bench", -18.4f, -18.8f, 200f); k.Put("garden_bench", -26.8f, -11.4f, 110f); k.Put("gnome_wave", -13.8f, -18f, 70f); k.Put("gnome_fish", -18.8f, -13.4f, -110f); k.Put("wheelchair", -14.6f, -11f, 40f); k.Bush(-20.6f, -8.6f, 0f); k.Bush(-10.4f, -18.6f, 80f); k.Bush(-19.6f, -25.8f, 20f); k.Bush(-31.4f, -20.4f, 90f); k.Bush(-9f, -11f, 0f, 1f); k.Bush(-31.9f, -4f, 90f);
        foreach (Vector2 t in new[] { new Vector2(-26.4f, -26f), new Vector2(-10.4f, -22f), new Vector2(-31.6f, -10.4f), new Vector2(-19f, -29f), new Vector2(-24.4f, -8.8f) }) k.Tree("cherry_tree", t.x, t.y, 0.95f);

        // North west: the Grandad Grand Prix
        k.Disc(-22.6f, 19.6f, 7f, 8.4f, "charcoal", 0.018f, 0f); k.Disc(-22.6f, 19.6f, 6.85f, 8.25f, "white", 0.022f, 0f); k.Disc(-22.6f, 19.6f, 6.65f, 8.05f, "red_dark", 0.026f, 0f); k.Disc(-22.6f, 19.6f, 3.9f, 5.3f, "white", 0.030f, 0f); k.Disc(-22.6f, 19.6f, 3.7f, 5.1f, "grass", 0.034f, 0f);
        for (int i = 0; i < 10; i++) for (int j = 0; j < 2; j++) k.Ground(-18.8f + i * 0.28f, 19.2f + j * 0.28f, -18.52f + i * 0.28f, 19.48f + j * 0.28f, (i + j) % 2 == 0 ? "white" : "ink", 0.038f);
        k.Put("wheelchair", -17.9f, 18.3f, 0f); k.Put("wheelchair", -16.9f, 18f, 0f); k.Put("wheelchair", -20.6f, 26.4f, -70f); k.Put("wheelchair", -27.8f, 17.6f, 175f); for (int i = 0; i < 6; i++) { float a = i * 60f * Mathf.Deg2Rad; k.Put("con_cone", -22.6f + Mathf.Sin(a) * 4.3f, 19.6f + Mathf.Cos(a) * 5.7f); }
        foreach (int s in new[] { -1, 1 }) k.Box(new Vector3(-17.4f + s * 1.9f, 1.6f, 19.5f), new Vector3(0.14f, 3.2f, 0.14f), "white", null, true); k.Box(new Vector3(-17.4f, 3.1f, 19.5f), new Vector3(4f, 0.7f, 0.12f), "red"); for (int i = 0; i < 8; i++) k.Box(new Vector3(-19.1f + i * 0.48f, 3.1f + (i % 2 == 0 ? 0.16f : -0.16f), 19.5f), new Vector3(0.46f, 0.3f, 0.16f), "white");
        k.Put("trophy", -22.6f, 18.4f, 180f, 0.96f, false, 1.6f); k.Put("pedestal", -22.6f, 18.4f, 0f); k.Bush(-22.8f, 21.8f, 0f); k.Put("hay", -30.6f, 13.4f, 60f); k.Put("hay", -30.8f, 25.8f, 110f); k.Put("bench", -13.9f, 13.4f, -90f); k.Bush(-11.8f, 9.6f, 30f); k.Bush(-14.6f, 30.2f, 0f); k.Bush(-30.4f, 30f, 30f); k.Put("picnic", -9.8f, 13.6f, 20f); k.Put("umbrella_teal", -9.8f, 13.6f, 0f, 0f, false); k.Put("cooler", -14.6f, 24f - 0.2f, 90f);

        // North east: deliveries in, sheets out
        k.Ground(13.4f, 6.4f, 33f, 33f, "grey", 0.012f); k.Ground(9.4f, 9.4f, 13.4f, 16.6f, "tile_b", 0.013f); k.Ground(12.4f, 6.2f, 14.6f, 9.4f, "tile_b", 0.014f); k.Put("van", 26.4f, 25.6f, 200f); k.Put("washing_line", 19.6f, 14.6f, 90f); k.Put("washing_line", 23f, 14.6f, 90f); k.Hide(21.3f, 14.6f, 2.4f, 5f, true); k.Put("dumpster", 15.4f, 28.8f, 90f); k.Put("dumpster", 15.4f, 31.2f, 90f); k.Fort(20.6f, 30.6f, 0f); k.Put("laundry_cart", 16.6f, 20.4f, 40f); k.Put("laundry_cart", 17.6f, 22.6f, 100f);
        k.Rack(29.8f, 13f, 90f, I("Banana"), I("Soda"), I("Jelly")); k.Fort(30.4f, 19f, -90f); k.Put("barrel_blue", 15.1f, 12f); k.Put("barrel_blue", 15.7f, 11.6f); k.Put("vat", 11.2f, 14.4f, 0f, 0f, true, 0.8f); k.Put("vat", 11.2f, 11.6f, 0f, 0f, true, 0.8f); k.Bush(8.2f, 30f, 0f); k.Put("bicycle", 8f, 16.2f, 90f); k.Bush(31.4f, 2f, 90f); k.Bush(30.6f, -3f, 80f); k.Bush(7.6f, 11f, 90f, 0.9f); k.Bush(-3f, 30.4f, 0f);
        k.Path("straw", 1.8f, new Vector2(14f, 30.6f), new Vector2(0f, 31f), new Vector2(-15.4f, 27.8f)); k.Path("straw", 1.8f, new Vector2(29.8f, 6.4f), new Vector2(30f, -8.4f));
        k.Tree("cherry_tree", 31.4f, 6.4f, 0.9f); k.Tree("tree", 3f, 32.2f, 0.9f); k.Tree("tree", -9f, 32f, 0.9f);

        k.Camera(-5.7f, 3.2f, -19.6f, 30f); k.Camera(-9.3f, 3.1f, 5.6f, 235f); k.Camera(17.2f, 3.1f, 5.7f, 215f); k.Camera(26.7f, 3.1f, 5.6f, 225f); k.Camera(-12.7f, 3.1f, 17.4f, 40f); k.Camera(18.3f, 3.6f, -6.3f, 160f); k.Camera(-21.3f, 3.1f, 5.7f, 215f);
        k.Fence(-33.7f, -31f, -33.7f, 33.6f, "hedge", 2.7f); k.Fence(-33.7f, 33.7f, 33.7f, 33.7f, "hedge", 2.7f); k.Fence(33.7f, 33.6f, 33.7f, -8f, "hedge", 2.7f); k.Fence(33.7f, -21.6f, 33.7f, -31f, "hedge", 2.7f);

        k.Tower(-52f, 14f, 14f, 20f, 15f, "cream", "teal", false); k.Tower(-50f, -14f, 14f, 16f, 12f, "tan", "red_dark", false); k.Tower(-26f, 52f, 18f, 12f, 14f, "white", "charcoal", false); k.Tower(4f, 54f, 22f, 12f, 18f, "cream", "teal", false); k.Tower(34f, 52f, 16f, 12f, 12f, "tan", "red_dark", false); k.Tower(54f, 14f, 14f, 24f, 16f, "white", "teal", false); k.Tower(-30f, -52f, 20f, 12f, 13f, "tan", "charcoal", false); k.Tower(0f, -53f, 18f, 12f, 17f, "maroon", "charcoal", false); k.Tower(30f, -52f, 20f, 12f, 12f, "cream", "red_dark", false); k.Tower(58f, -30f + 0.5f, 12f, 10f, 11f, "maroon", "charcoal", false);
        foreach (Vector2 t in new[] { new Vector2(-41f, 30f), new Vector2(-38f, 40f), new Vector2(-12f, 41f), new Vector2(-6f, 45f), new Vector2(18f, 42f), new Vector2(23f, 46f), new Vector2(42f, 36f), new Vector2(40f, 4f), new Vector2(43f, -3f), new Vector2(-40f, 2f), new Vector2(-41f, -8f), new Vector2(-40f, -25f), new Vector2(41f, -27f), new Vector2(-12f, -47f), new Vector2(15f, -46f) }) k.Tree(t.x < 0f ? "tree" : "cherry_tree", t.x, t.y, 1.2f); k.Wild(51, 34, -33f, -31f, 33f, 33f, "flowers", "grass_tall"); k.Lawn(-34f, -32f, 34f, 34f, 0.16f);
        k.Sky(new Rect(-36f, -34f, 72f, 70f), false, false, Weather.EKind.Sunny, Weather.EKind.Breezy, Weather.EKind.Rain, Weather.EKind.Cloudy, Weather.EKind.Fog);
        Getaway nino = k.Vehicle("ambulance", 25.6f, -14.6f, 90f, new Vector3(0f, 3.9f, -6.8f), "Nee-naw, nee-naw", "An ambulance waits in the bay on the right, engine running.");
        End(k, "Hospital", nino, k.Point("Checkout", 2f, -12.6f, 90f), k.Point("Exit", 0f, -29.6f, 180f), bag, k.Area(0f, -6f, 8f, 1.6f), k.Area(0f, 6f, 8f, 1.6f), k.Area(0f, -15f, 3f, 6f), k.Area(-15f, -1.8f, 8f, 1f), k.Area(-23.4f, 1.8f, 3f, 2f), k.Area(13f, 1.6f, 3f, 2f), k.Area(23f, -3f, 5f, 2f), k.Area(0f, 13f, 3f, 5f), k.Area(-6f, 23.8f, 8f, 1.4f), k.Area(8f, 24f, 6f, 1.2f), k.Area(-22.6f, 26f, 6f, 1.4f), k.Area(22f, 21f, 8f, 3f), k.Area(20f, -13f, 5f, 3f), k.Area(-13f, -16f, 3f, 5f));
    }
}
