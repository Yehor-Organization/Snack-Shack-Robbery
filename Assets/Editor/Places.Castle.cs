using System.Linq;
using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- Castle Crumpet, on the day of the royal feast
    /// <summary>A flat floor with straight sides. Corners go clockwise seen from above.</summary>
    private static void CastleFloor(PlaceKit k, float y, string color, params Vector2[] corners) => k.Face(color, corners.Select(p => new Vector3(p.x, y, p.y)).ToArray());

    /// <summary>An iron ring full of candles.</summary>
    private static void CastleCandles(PlaceKit k, float x, float y, float z, float radius, float chain, float power, Color glow)
    {
        k.Box(new Vector3(x, y + chain / 2f, z), new Vector3(0.05f, chain, 0.05f), "ink");
        for (int i = 0; i < 10; i++)
        {
            Quaternion q = Quaternion.Euler(0f, i * 36f, 0f); Vector3 p = new Vector3(x, y, z) + q * Vector3.forward * radius;
            k.Box(p, new Vector3(radius * 0.66f, 0.10f, 0.08f), "charcoal", q); k.Box(p + Vector3.up * 0.16f, new Vector3(0.07f, 0.24f, 0.07f), "cream"); k.Box(p + Vector3.up * 0.33f, new Vector3(0.05f, 0.10f, 0.05f), "mustard");
            if (i < 5) k.Box(new Vector3(x, y, z), new Vector3(0.05f, 0.05f, radius * 2f), "charcoal", q);
        }
        k.Lamp(x, y + 0.4f, z, power, 13f, glow, false);
    }

    public static void Castle()
    {
        PlaceKit k = Begin("Castle", 25f, -27f, -45f);
        Sky("Castle", 48f, -40f, C(1f, 0.95f, 0.84f), 1.55f, C(0.56f, 0.64f, 0.76f), C(0.58f, 0.56f, 0.50f), C(0.40f, 0.36f, 0.28f), C(0.16f, 0.40f, 0.80f), C(0.56f, 0.76f, 0.94f), 0f, C(0.86f, 0.91f, 0.95f), 55f, 170f);
        k.Ground(-130f, -130f, 130f, 130f, "grass");
        k.Bounds(-34f, -32f, 34f, 36f);
        Hills(k, "grass", 118f);
        Color candle = C(1f, 0.74f, 0.42f), day = C(1f, 0.90f, 0.72f);

        // A five-sided castle in a five-sided moat. Corner 0 points north, the gate is in the flat south side, the postern in the east side.
        const float h = 5.2f, size = 20f, moat = 27f, inner = 16.18f, outer = 21.84f, side = 23.51f;
        Vector2 V(int i, float r) => new Vector2(Mathf.Sin(i * 72f * Mathf.Deg2Rad) * r, 12f + Mathf.Cos(i * 72f * Mathf.Deg2Rad) * r);
        Vector3 On(int edge, float along, float away, float y)       // along the wall between corners edge and edge + 1, seen from outside
        {
            Quaternion q = Quaternion.Euler(0f, edge * 72f + 36f, 0f);
            return new Vector3(0f, y, 12f) + q * new Vector3(along, 0f, away);
        }
        CastleFloor(k, 0.03f, "teal", V(0, moat), V(1, moat), V(2, moat), V(3, moat), V(4, moat));
        CastleFloor(k, 0.04f, "tan", V(0, 20.5f), V(1, 20.5f), V(2, 20.5f), V(3, 20.5f), V(4, 20.5f));
        k.NoGrass(-15.6f, -10f, 15.6f, 33f); k.NoGrass(-20f, 2f, 20f, 27f); k.NoGrass(-24f, 13f, 24f, 22f); k.NoGrass(-8f, 30f, 8f, 37f); k.NoGrass(-17.8f, -4f, 17.8f, 28f); k.NoGrass(-22f, 8f, 22f, 24f);
        for (int e = 0; e < 5; e++)
        {
            Quaternion q = Quaternion.Euler(0f, e * 72f + 36f, 0f);
            float gap = e == 2 ? 1.9f : e == 1 ? 1.3f : 0f, half = 15.87f;
            foreach (int s in new[] { -1, 1 })
            {
                k.Collider(On(e, s * (gap + half) / 2f, 19.2f, 1f), new Vector3(half - gap, 4f, 5.2f), q, 2);
                k.Box(On(e, s * (gap + half) / 2f, outer + 0.1f, 0.10f), new Vector3(half - gap, 0.24f, 0.5f), "tile_b", q);
            }
            for (int i = 0; i < 16; i++) { float u = -10.2f + i * 1.36f; k.Box(On(e, u, inner, h + 0.5f), new Vector3(0.78f, 0.75f, 0.46f), i % 3 == 1 ? "tile_b" : "tile_a", q); }
            for (int i = 0; i < 9; i++) { float u = -9f + (i * 7 % 9) * 2.2f; if (e == 2 && Mathf.Abs(u) < 3.4f || e == 1 && Mathf.Abs(u) < 2f) continue; k.Box(On(e, u, inner + 0.13f, 0.9f + i * 0.44f), new Vector3(0.9f, 0.30f, 0.05f), i % 2 == 0 ? "card" : "tile_a", q); k.Box(On(e, u * 0.93f, inner - 0.13f, 4.6f - i * 0.40f), new Vector3(0.8f, 0.28f, 0.05f), i % 2 == 0 ? "tan" : "tile_b", q); }
            if (e != 2) foreach (float u in new[] { -5.6f, 5.6f }) { k.Box(On(e, u, inner + 0.2f, 3.2f), new Vector3(1.3f, 2.8f, 0.05f), e % 2 == 0 ? "red" : "navy", q); k.Box(On(e, u, inner + 0.24f, 3.4f), new Vector3(0.6f, 0.6f, 0.05f), "gold", q * Quaternion.Euler(0f, 0f, 45f)); k.Box(On(e, u, inner + 0.2f, 4.65f), new Vector3(1.6f, 0.10f, 0.10f), "wood_dark", q); }
            Vector2 a = V(e + 1, size), b = V(e, size);
            if (e == 2) k.Wall(a.x, a.y, b.x, b.y, h, "tile_b", "tile_a", false, PlaceKit.Door(side / 2f - 1.8f, side / 2f + 1.8f, 3.9f));
            else if (e == 1) k.Wall(a.x, a.y, b.x, b.y, h, "tile_b", "tile_a", false, PlaceKit.Door(side / 2f - 1f, side / 2f + 1f, 2.7f));
            else k.Wall(a.x, a.y, b.x, b.y, h, "tile_b", "tile_a", false);
            k.Put("castle_tower", b.x, b.y, e * 72f, 0f, false);
            foreach (float t in new[] { 0f, 45f }) k.Collider(new Vector3(b.x, 4f, b.y), new Vector3(4.8f, 8f, 4.8f), Quaternion.Euler(0f, t, 0f));
        }
        // Drawbridge, portcullis and gatehouse
        for (int i = 0; i < 12; i++) k.Box(new Vector3(0f, 0.03f, -10.1f + i * 0.5f), new Vector3(3.7f, 0.06f, 0.46f), i % 2 == 0 ? "wood" : "wood_dark");
        for (int i = 0; i < 12; i++) k.Box(On(1, 0f, 16.2f + i * 0.5f, 0.03f), new Vector3(2.5f, 0.06f, 0.46f), i % 2 == 0 ? "wood" : "wood_dark", Quaternion.Euler(0f, 108f, 0f));
        foreach (int s in new[] { -1, 1 })
        {
            k.Put("castle_tower", s * 4.1f, -4.4f, 40f, 0f, false, 0.62f); k.Collider(new Vector3(s * 4.1f, 3f, -4.4f), new Vector3(3.2f, 6f, 3.2f), Quaternion.identity);
            k.Box(new Vector3(s * 1.75f, 2.2f, -7.3f), new Vector3(0.07f, 0.07f, 7.2f), "charcoal", Quaternion.Euler(-36f, 0f, 0f));
            foreach (float z in new[] { -9.9f, -7.6f, -5.4f }) k.Box(new Vector3(s * 1.78f, 0.5f, z), new Vector3(0.12f, 1f, 0.12f), "wood_dark");
            k.Box(new Vector3(s * 1.78f, 0.95f, -7.6f), new Vector3(0.09f, 0.09f, 4.8f), "wood"); k.Collider(new Vector3(s * 1.9f, 1f, -7.6f), new Vector3(0.1f, 2f, 5.2f), Quaternion.identity, 2);
            foreach (float a in new[] { -1f, 1f }) { Vector3 p = On(1, a * 1.25f, 19.2f, 0.5f); k.Box(p, new Vector3(0.10f, 1f, 5.2f), "wood_dark", Quaternion.Euler(0f, 108f, 0f)); }
        }
        k.Box(new Vector3(0f, 5.9f, -4.2f), new Vector3(5.2f, 1.6f, 1f), "tile_b"); k.Box(new Vector3(0f, 5.8f, -4.74f), new Vector3(2.4f, 1.1f, 0.08f), "navy"); k.Put("trophy", 0f, -4.86f, 180f, 5.42f, false, 2.2f);
        for (int i = 0; i < 7; i++) k.Box(new Vector3(-1.5f + i * 0.5f, 3.35f, -4.2f), new Vector3(0.09f, 1.3f, 0.09f), "ink");
        foreach (float y in new[] { 3.05f, 3.6f }) k.Box(new Vector3(0f, y, -4.2f), new Vector3(3.4f, 0.08f, 0.08f), "ink");

        // Great hall, kitchen and larder in a row along the north and west, a chapel by the gate
        k.Wall(-8f, 12f, 8f, 12f, 5f, "tile_a", "wall", false, PlaceKit.Window(1.2f, 3.6f, 1.6f, 4f), PlaceKit.Door(6.8f, 9.2f, 3.4f), PlaceKit.Window(12.4f, 14.8f, 1.6f, 4f)); k.Wall(8f, 12f, 8f, 21f, 5f, "tile_a", "wall", false, PlaceKit.Window(1.4f, 4f, 1.6f, 4f), PlaceKit.Door(5.8f, 7.5f, 2.8f));
        k.Wall(8f, 21f, -8f, 21f, 5f, "tile_a", "wall", false, PlaceKit.Door(1.6f, 3.4f, 2.8f), PlaceKit.Window(12.2f, 14.6f, 1.6f, 4f)); k.Wall(-8f, 21f, -8f, 12f, 5f, "tile_b", "wall", false, PlaceKit.Door(3.4f, 5.2f, 2.8f));
        k.Wall(-15.4f, 12f, -8f, 12f, 4.2f, "tan", "tile_a", false, PlaceKit.Door(4.5f, 6.2f)); k.Wall(-8f, 20f, -15.4f, 20f, 4.2f, "tile_a", "tile_a", false, PlaceKit.Door(1.3f, 3f)); k.Wall(-15.4f, 20f, -15.4f, 12f, 4.2f, "tile_a", "tile_a", false);
        k.Wall(-14f, 4.6f, -8f, 4.6f, 4.2f, "tile_a", "tan", false, PlaceKit.Window(2f, 4f, 1.6f, 2.8f)); k.Wall(-8f, 4.6f, -8f, 12f, 4.2f, "tile_a", "tan", false, PlaceKit.Door(2.6f, 4.4f)); k.Wall(-14f, 12f, -14f, 4.6f, 4.2f, "tile_a", "tan", false);
        k.Wall(5f, -1.6f, 12f, -1.6f, 5f, "white", "cream", false); k.Wall(12f, -1.6f, 12f, 6f, 5f, "white", "cream", false, PlaceKit.Window(2.4f, 5.2f, 1.4f, 4.4f)); k.Wall(12f, 6f, 5f, 6f, 5f, "white", "cream", false, PlaceKit.Door(1.2f, 2.9f, 2.8f), PlaceKit.Window(4.4f, 5.8f, 1.6f, 4f)); k.Wall(5f, 6f, 5f, -1.6f, 5f, "white", "cream", false, PlaceKit.Door(2.9f, 4.7f, 3f));
        k.Tiles(-7.9f, 12.1f, 7.9f, 20.9f, 1f, "steel", "tile_b", 0.05f); k.Tiles(-15.3f, 12.1f, -8f, 19.9f, 0.8f, "card", "tan", 0.05f); k.Tiles(-13.9f, 4.7f, -8f, 12f, 0.9f, "card_dark", "card", 0.05f); k.Tiles(5.1f, -1.5f, 11.9f, 5.9f, 0.8f, "white", "steel", 0.05f);
        k.Slab(-8f, 12f, 8f, 21f, 4.9f, 0.12f, "wood_dark"); k.Slab(-15.4f, 12f, -8f, 20f, 4.1f, 0.12f, "wall"); k.Slab(-14f, 4.6f, -8f, 12f, 4.1f, 0.12f, "wood"); k.Slab(5f, -1.6f, 12f, 6f, 4.9f, 0.12f, "navy");
        k.Gable(-8f, 12f, 8f, 21f, 5.1f, 4.2f, "navy", "tile_a"); k.Gable(-15.4f, 12f, -8f, 20f, 4.3f, 2f, "red_dark", "tile_a"); k.Gable(-14f, 4.6f, -8f, 12f, 4.3f, 1.8f, "red_dark", "tile_a"); k.Gable(5f, -1.6f, 12f, 6f, 5.1f, 4.4f, "navy", "white");
        for (int i = 0; i < 4; i++) k.Box(new Vector3(0f, 4.7f, 13.4f + i * 2.2f), new Vector3(15.8f, 0.28f, 0.28f), "wood");
        k.Box(new Vector3(-13f, 6.8f, 18f), new Vector3(1.2f, 4.4f, 1.2f), "card", null, true); k.Box(new Vector3(-13f, 9.1f, 18f), new Vector3(1.5f, 0.3f, 1.5f), "charcoal");
        k.Box(new Vector3(8.5f, 10.2f, 0.4f), new Vector3(1.8f, 2.4f, 1.8f), "white"); k.Box(new Vector3(8.5f, 11.9f, 0.4f), new Vector3(1.4f, 1.4f, 1.4f), "navy", Quaternion.Euler(0f, 45f, 0f)); k.Box(new Vector3(8.5f, 13.2f, 0.4f), new Vector3(0.12f, 1.4f, 0.12f), "gold");

        // Great hall: two long tables, a high table on a dais with the bag, and nobody watching the king's cheese
        k.Ground(-1f, 12.1f, 1f, 18.4f, "red", 0.056f); k.Box(new Vector3(0f, 0.06f, 19.7f), new Vector3(6.4f, 0.08f, 2.3f), "maroon");
        k.Put("castle_throne", 0f, 19.9f, 180f, 0.1f); k.Counter(0f, 17.2f, 180f, 4.6f, 1f, 0.86f, "wood_dark", "wood", true, I("Pie"), I("Cheese")); BagPickup bag = k.Bag(1.7f, 0.86f, 17.25f); k.Put("chair_red", -2.2f, 19.4f, 170f, 0.1f); k.Put("chair_red", 2.4f, 19.3f, 195f, 0.1f);
        k.Stand("banquet", -4.2f, 14.6f, 90f, 0.79f, 3.2f, 0.36f, true, 1f, I("Pie"), I("Pretzel"), I("Cheese")); k.Stand("banquet", 4.2f, 14.6f, 90f, 0.79f, 3.2f, 0.36f, true, 1f, I("Cheese"), I("Pie"), I("Cake"));
        k.Put("barrel_red", 7.4f, 12.7f); k.Put("log_seat", 6.9f, 15.6f, 90f);
        foreach (Vector2 p in new[] { new Vector2(-7.4f, 19.6f), new Vector2(3.9f, 20.3f), new Vector2(-3.9f, 20.3f), new Vector2(-2f, 12.7f), new Vector2(2.2f, 12.7f) }) k.Put("castle_armour", p.x, p.y, p.y < 13f ? 0f : p.x < -7f ? 90f : 180f, 0f, true, 0.95f);
        for (int i = 0; i < 4; i++) { float x = new[] { -5.4f, -2.2f, 2.2f, 7f }[i]; k.Box(new Vector3(x, 3.4f, 20.84f), new Vector3(1.1f, 2.4f, 0.05f), i % 2 == 0 ? "red" : "navy"); k.Box(new Vector3(x, 3.5f, 20.80f), new Vector3(0.5f, 0.5f, 0.05f), "gold", Quaternion.Euler(0f, 0f, 45f)); }
        k.Coats(-6.8f, 13.2f, 0f); k.Hide(0f, 18.4f, 3.4f, 1.1f, false); CastleCandles(k, -4f, 3.6f, 16f, 1.1f, 1.2f, 12f, candle); CastleCandles(k, 4f, 3.6f, 16f, 1.1f, 1.2f, 12f, candle);

        // Kitchen with an open fire, and the larder behind it
        k.Box(new Vector3(-13f, 1.6f, 19.5f), new Vector3(3f, 3.2f, 0.9f), "card", null, true); k.Box(new Vector3(-13f, 0.8f, 19.02f), new Vector3(1.9f, 1.5f, 0.1f), "ink"); k.Put("castle_brazier", -13f, 18.7f, 0f, -0.35f, false, 0.8f); k.Box(new Vector3(-13f, 1.9f, 19f), new Vector3(3.3f, 0.2f, 0.3f), "wood_dark"); k.Lamp(-13f, 1.9f, 18f, 7f, 9f, C(1f, 0.6f, 0.3f), false);
        k.Counter(-11.9f, 15.6f, 90f, 3f, 1.1f, 0.92f, "wood_dark", "wood", true, I("Pie"), I("Pretzel"), I("Eggs")); k.Counter(-14.9f, 14.6f, 90f, 3.4f, 0.7f, 0.92f, "wood", "tile_a", false, I("Cheese"), I("Pie")); k.Put("barrel_red", -8.5f, 14.4f); k.Put("barrel_blue", -8.5f, 13.7f); k.Put("vat", -14.2f, 17.4f, 0f, 0f, true, 0.42f);
        for (int i = 0; i < 6; i++) k.Box(new Vector3(-15.22f, 2.2f + i % 2 * 0.1f, 13.4f + i * 0.5f), new Vector3(0.05f, 0.34f, 0.26f), i % 2 == 0 ? "steel" : "brass"); k.Lamp(-11.8f, 3.7f, 14f, 8f, 9f, day, false);
        k.LowShelf(-13f, 8.4f, 90f, I("Cheese"), I("Pie"), I("Honey")); k.Rack(-10.3f, 5.6f, 0f, I("Cheese"), I("Pretzel"), I("Pumpkin")); k.Put("hay", -8.8f, 11.4f, 10f); k.Coats(-12.9f, 10.9f, 0f); k.Put("crate", -13.4f, 5.2f, 8f); k.Put("crate", -13.4f, 6.1f, -6f); k.Put("pumpkin", -13.4f, 5.2f, 30f, 0.8f, false, 1.3f); k.Lamp(-10.8f, 3.7f, 8.6f, 8f, 9f, day, false);

        // Chapel of Saint Crumb
        k.Stand("pedestal", 9.6f, 0.2f, 0f, 0.96f, 0.62f, 0f, false, 1f, I("Cheese")); k.Put("bench", 6.6f, 4.6f, 180f); k.Put("bench", 10.9f, 4.3f, 180f); k.Put("bench", 10.9f, 2.6f, 180f); k.Put("castle_armour", 10.6f, -0.9f, -20f); k.Put("lamp_floor", 5.6f, -1f); k.Hide(7.2f, -0.6f, 1.8f, 1.1f, false); k.Box(new Vector3(7.2f, 1.1f, 0.05f), new Vector3(2.1f, 2.2f, 0.1f), "maroon", null, true); k.Box(new Vector3(7.2f, 2.25f, 0.05f), new Vector3(2.2f, 0.1f, 0.14f), "gold");
        for (int i = 0; i < 12; i++) k.Box(new Vector3(8.2f + i % 4 * 0.72f, 2.3f + i / 4 * 0.75f, -1.40f), new Vector3(0.66f, 0.69f, 0.05f), new[] { "red", "mustard", "teal", "navy", "orange", "leaf", "maroon" }[i * 5 % 7]); k.Lamp(8.5f, 4f, 2.4f, 9f, 10f, C(1f, 0.84f, 0.62f), false);

        // Courtyard: a fountain, market tents, the smith's corner, and hay everywhere
        for (int i = 0; i < 90; i++) { float x = -11.6f + i * 7.31f % 27f, z = -3.2f + i * 5.17f % 32f; k.Ground(x, z, x + 0.7f, z + 0.5f, i % 3 == 0 ? "card" : i % 3 == 1 ? "tile_b" : "straw", 0.043f); }
        k.Put("fountain", -2f, 4.2f); k.Put("tent_red", -6f, 0f, 90f, 0f, false); k.Table("table_farm", -5.8f, 0f, 90f, true, I("Pretzel"), I("Pie")); k.Put("tent_navy", 3.2f, 9.9f, 180f, 0f, false); k.Table("stall_counter", 3.2f, 9.3f, 180f, false, I("Cheese"), I("Honey"), I("Pretzel"));
        foreach (Vector2 p in new[] { new Vector2(-6f, 0f), new Vector2(3.2f, 9.9f) }) foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) k.Collider(new Vector3(p.x + x * 1.45f, 1.2f, p.y + z * 1.45f), new Vector3(0.12f, 2.4f, 0.12f), Quaternion.identity);
        k.Put("bunting", -1f, 2.4f, 12f, 1.2f, false); k.Put("bunting", -4f, 8f, 70f, 1.2f, false); k.Put("castle_brazier", -2.8f, -2.4f); k.Put("castle_brazier", 5.6f, 8f); k.Put("castle_brazier", -2.8f, 11.1f);
        k.Put("bicycle", -8.6f, -1.2f, 20f); k.Put("hay", -7.6f, -3.1f, 0f); k.Put("hay", -7.6f, -3.1f, 6f, 0.56f, false); k.Fort(-9.8f, 1.6f, -90f); k.Put("barrel_red", -6.9f, 3.9f); k.Put("crate", 4.2f, 5.4f, 12f); k.Bush(13.2f, 5.4f, 108f, 0.75f); k.Bush(7f, -2.9f, 0f, 0.8f); k.Put("kitty_ginger", -7.3f, 6.2f, 90f, 0.04f, false);
        // Stable of wooden horses, open to the west
        k.Box(new Vector3(14.6f, 3.2f, 16.2f), new Vector3(4.8f, 0.2f, 7.4f), "straw", Quaternion.Euler(0f, 0f, 10f), true); k.Box(new Vector3(16.9f, 1.5f, 16.2f), new Vector3(0.14f, 3f, 6.8f), "wood_dark", null, true);
        foreach (float z in new[] { 12.8f, 15.1f, 17.4f, 19.5f }) { k.Box(new Vector3(12.7f, 1.4f, z), new Vector3(0.2f, 2.8f, 0.2f), "wood", null, true); k.Box(new Vector3(14.8f, 0.9f, z), new Vector3(4.1f, 0.14f, 0.10f), "wood"); k.Box(new Vector3(14.8f, 0.45f, z), new Vector3(4.1f, 0.14f, 0.10f), "wood"); k.Collider(new Vector3(14.8f, 0.6f, z), new Vector3(4.1f, 1.2f, 0.12f), Quaternion.identity); }
        k.Put("castle_horse", 14.4f, 13.95f, -88f); k.Put("hay", 16f, 16.1f, 90f); k.Hide(14.4f, 16.25f, 2.2f, 1.9f, false); k.Put("grass_tall", 14.5f, 16.2f, 30f, 0f, false, 0.9f); k.Put("castle_horse", 14.2f, 18.4f, -90f); k.Lamp(13.6f, 2.8f, 16.2f, 5f, 8f, day, false);

        // North yard: herbs, washing, and a catapult that needs a volunteer
        k.Put("catapult", 3.5f, 25.4f, 36f); Getaway tub = k.Vehicle("castle_tub", 2.06f, 23.42f, 36f, new Vector3(0f, 1.75f, 0f), "Launch yourself", "Get to the catapult behind the great hall.", 0f, 7f, 0f, false, 15f);
        for (int i = 0; i < 3; i++) { k.Ground(-9.6f + i * 2.4f, 22.3f, -8f + i * 2.4f, 24.2f, "soil", 0.05f); k.Put("flowers", -8.8f + i * 2.4f, 23.2f, i * 50f, 0f, false); }
        k.Bush(-3.6f, 26.4f, 40f, 0.95f); k.Coats(9.8f, 22.6f, -36f); k.Put("moving_boxes", 6.9f, 26f, 40f); k.Put("barrel_blue", 7.6f, 22f); k.Put("crate", -1.2f, 28.4f, 20f); k.Put("pumpkin", -1.2f, 28.4f, 0f, 0.8f, false, 1.4f); k.Put("pumpkin", 4.9f, 23.2f, 60f, 0.02f, false, 1.4f); k.Put("pumpkin", 5.3f, 23.6f, 0f, 0.02f, false, 1.2f);

        k.Camera(7.6f, 4.2f, 20.6f, -140f); k.Camera(-8.4f, 3.6f, 5f, -40f); k.Camera(4.7f, 4.2f, 6.5f, -30f); k.Camera(-15f, 3.6f, 12.4f, 45f);

        // Jousting field in the west, tents and the road in the middle, the woods in the east
        k.Path("tan", 4f, new Vector2(0f, -34f), new Vector2(0f, -10f)); k.Path("tan", 2.4f, On2(1, 22f), new Vector2(26f, -3f), new Vector2(17f, -16f), new Vector2(1f, -19f)); k.Path("tan", 2.4f, new Vector2(-1f, -17f), new Vector2(-10f, -16.4f), new Vector2(-29f, -16.4f), new Vector2(-30.5f, -21f), new Vector2(-29f, -25.6f), new Vector2(-1f, -25.6f));
        Vector2 On2(int e, float away) { Vector3 p = On(e, 0f, away, 0f); return new Vector2(p.x, p.z); }
        k.Ground(-28f, -23.4f, -7.4f, -18.6f, "soil", 0.012f);
        for (int i = 0; i < 10; i++) k.Box(new Vector3(-24.5f + i * 1.5f, 0.6f, -21f), new Vector3(1.5f, 1.2f, 0.16f), i % 2 == 0 ? "red" : "cream", null, true); k.Box(new Vector3(-17.75f, 1.24f, -21f), new Vector3(15.2f, 0.1f, 0.28f), "gold");
        k.Put("castle_horse", -26.6f, -19.8f, 90f); k.Put("castle_horse", -8.6f, -22.3f, -90f); k.Put("tent_mustard", -24f, -29.2f, 0f, 0f, false); k.Table("table_farm", -24f, -28.8f, 0f, true, I("Pretzel"), I("Pie")); k.Put("tent_red", -13f, -29.2f, 0f, 0f, false); k.Table("stall_counter", -13f, -28.6f, 0f, false, I("Cheese"), I("Popcorn"), I("Pretzel"));
        foreach (float x in new[] { -24f, -13f }) foreach (int s in new[] { -1, 1 }) foreach (int t in new[] { -1, 1 }) k.Collider(new Vector3(x + s * 1.45f, 1.2f, -29.2f + t * 1.45f), new Vector3(0.12f, 2.4f, 0.12f), Quaternion.identity);
        k.Row("bench", -20.4f, -27.6f, 0f, 3, 2f, 0f); k.Row("bench", -20f, -29.4f, 0f, 2, 2.2f, 0f); k.Put("bunting", -18.4f, -30.4f, 0f, 0.4f, false); k.Put("bunting", -20f, -14.6f, 0f, 0f, false); k.Bush(-28f, -13f, 20f); k.Bush(-14f, -13.2f, 0f); k.Bush(-31f, -28f, 70f); k.Fort(-6.6f, -29.4f, 160f);
        foreach (Vector2 p in new[] { new Vector2(-4f, -14.6f), new Vector2(4f, -14.6f), new Vector2(-4f, -26f), new Vector2(4f, -26f) }) { k.Box(new Vector3(p.x, 2.2f, p.y), new Vector3(0.12f, 4.4f, 0.12f), "wood_dark", null, true); k.Box(new Vector3(p.x + 0.55f, 3.5f, p.y), new Vector3(1f, 1.6f, 0.04f), p.x < 0f ? "red" : "navy"); k.Box(new Vector3(p.x + 0.55f, 3.6f, p.y), new Vector3(0.4f, 0.4f, 0.07f), "gold", Quaternion.Euler(0f, 0f, 45f)); }
        k.Put("sign_castle", 5f, -29.5f, 170f); k.Put("tent_navy", 10.6f, -23.6f, -20f, 0f, false); k.Put("castle_armour", 10.2f, -23.4f, -30f); k.Put("crate", 11.6f, -24.4f, 10f); k.Put("tent_mustard", 15.6f, -26.6f, 15f, 0f, false); k.Put("bed", 15.6f, -26.6f, 15f, 0f, true, 0.9f); k.Put("campfire", 13.2f, -21f); k.Put("log_seat", 15f, -20.6f, 80f); k.Put("log_seat", 12.4f, -19.2f, 10f); k.Lamp(13.2f, 1.6f, -21f, 4f, 7f, candle, false);
        k.Bush(20.4f, -22.4f, 30f); k.Bush(10f, -13.6f, 0f); k.Bush(23f, -12f, 60f); k.Bush(28.6f, 2f, 80f); k.Bush(28.6f, 15f, 100f); k.Bush(-28f, 12f, 70f); k.Bush(-24.6f, 27f, 40f); k.Bush(9f, -26.6f, 90f, 0.9f); k.Bush(29.4f, -18f, 20f); k.Put("hay_round", 21f, -17.4f, 40f); k.Put("hay_round", 22.6f, -16f, 100f); k.Put("scarecrow", 27f, -8.6f, 230f); k.Put("bicycle", 6.6f, -30.4f, 70f);
        foreach (Vector2 p in new[] { new Vector2(30f, 10f), new Vector2(31.5f, 24f), new Vector2(28.4f, 29f), new Vector2(-30f, 6f), new Vector2(-29f, 27f), new Vector2(-31.4f, -4f), new Vector2(-26f, -5f), new Vector2(31f, -9f), new Vector2(18f, 33f), new Vector2(-18f, 33.4f) }) k.Tree(p.y > 0f ? "tree" : "pine", p.x, p.y, 1.1f);
        k.Forest(34, 0f, 4f, 46f, 48f, -140f, 140f, "tree", "pine", "tree");
        k.Tower(-70f, 92f, 7f, 7f, 20f, "tile_b", "navy", false); k.Tower(-60f, 95f, 12f, 6f, 11f, "tile_b", "navy", false);
        k.Wild(28, 60, -33f, -31f, 33f, 35f, "flowers", "grass_tall", "flowers"); k.Wild(29, 26, -60f, -60f, 60f, -34f, "bush", "grass_tall");
        k.Lawn(-48f, -46f, 48f, 48f); k.Sky(new Rect(-35f, -33f, 70f, 70f), false, false, Weather.EKind.Breezy, Weather.EKind.Sunny, Weather.EKind.Cloudy, Weather.EKind.Rain);
        End(k, "Castle", tub, k.Point("Checkout", 3.2f, 7.4f, 0f), k.Point("Exit", 0f, -29.5f, 0f), bag,
            k.Area(0f, 15.6f, 5f, 6f), k.Area(-2.6f, 1.6f, 4f, 7f), k.Area(0f, 9.6f, 12f, 2.6f), k.Area(10.4f, 14f, 3f, 12f), k.Area(-10f, 17f, 2.4f, 5f), k.Area(-10.6f, 8.4f, 3f, 3f), k.Area(-18f, -26f, 22f, 2f), k.Area(0f, -20f, 5f, 16f), k.Area(8f, 3.4f, 1.4f, 3f), k.Area(0f, 22.4f, 12f, 1.6f), k.Area(18f, -18f, 14f, 6f));
    }
}
