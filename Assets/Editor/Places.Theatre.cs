using System.Linq;
using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- the Grand Velvet Theatre, on opening night in the rain
    private static void TheatreFloor(PlaceKit k, float y, string color, params Vector2[] p) => k.Face(color, p.Select(c => new Vector3(c.x, y, c.y)).ToArray());

    /// <summary>Ceiling and roof over a room with slanted walls. Corners go clockwise seen from above.</summary>
    private static void TheatreRoof(PlaceKit k, float y, string inside, string roof, params Vector2[] p)
    {
        TheatreFloor(k, y + 0.3f, roof, p); TheatreFloor(k, y, inside, p.Reverse().ToArray());
        float low = p.Min(c => c.y), high = p.Max(c => c.y);
        for (float z = low; z < high - 0.05f; z += 1f)
        {
            float at = Mathf.Min(z + 0.5f, high - 0.02f), left = 999f, right = -999f;
            for (int i = 0; i < p.Length; i++)
            {
                Vector2 a = p[i], b = p[(i + 1) % p.Length];
                if (a.y > at == b.y > at) continue;
                float x = a.x + (b.x - a.x) * (at - a.y) / (b.y - a.y); left = Mathf.Min(left, x); right = Mathf.Max(right, x);
            }
            if (right > left) k.Collider(new Vector3((left + right) / 2f, y + 0.15f, z + 0.5f), new Vector3(right - left, 0.2f, 1f), Quaternion.identity);
        }
    }

    public static void Theatre()
    {
        PlaceKit k = Begin("Theatre", -28.5f, -17.5f, 60f);
        Sky("Theatre", 26f, 140f, C(0.62f, 0.60f, 1f), 0.36f, C(0.21f, 0.19f, 0.34f), C(0.25f, 0.18f, 0.29f), C(0.15f, 0.12f, 0.17f), C(0.03f, 0.02f, 0.11f), C(0.20f, 0.09f, 0.24f), 0.25f, C(0.24f, 0.14f, 0.26f), 34f, 125f);
        k.Ground(-130f, -130f, 130f, 130f, "charcoal");
        k.Bounds(-34f, -31f, 34f, 34f);
        k.Road(-130f, 130f, -26.5f, 7f);
        k.Tiles(-34f, -23f, 34f, -16.2f, 1.7f, "grey", "steel", 0.025f); k.Tiles(-34f, -31f, 34f, -30f, 1f, "grey", "steel", 0.025f);
        Color gold = C(1f, 0.76f, 0.46f), rose = C(1f, 0.56f, 0.50f), white = C(1f, 0.93f, 0.84f), street = C(1f, 0.74f, 0.46f), blue = C(0.56f, 0.66f, 1f);

        // The house is a fan: every seat looks at the stage. The foyer wraps round it, dressing rooms left, props right
        const float hall = 8f, foyer = 5.4f, side = 4.3f, fly = 11f;
        Vector2 a = new Vector2(-7f, 8f), b = new Vector2(-13.5f, -2f), c = new Vector2(-9f, -9f), d = new Vector2(9f, -9f), e = new Vector2(13.5f, -2f), f = new Vector2(7f, 8f);
        Vector2 p1 = new Vector2(-22f, -2f), p2 = new Vector2(-13f, -16f), p3 = new Vector2(13f, -16f), p4 = new Vector2(22f, -2f);
        k.Wall(c.x, c.y, d.x, d.y, hall, "cream", "maroon", false, PlaceKit.Door(2.4f, 4.6f, 3f), PlaceKit.Door(13.4f, 15.6f, 3f)); k.Wall(d.x, d.y, e.x, e.y, hall, "cream", "maroon", false); k.Wall(e.x, e.y, f.x, f.y, hall, "tile_a", "maroon", false, PlaceKit.Door(4.6f, 6.3f));
        k.Wall(f.x, f.y, a.x, a.y, hall, "ink", "maroon", false, PlaceKit.Door(1f, 13f, 5.4f)); k.Wall(a.x, a.y, b.x, b.y, hall, "tile_a", "maroon", false, PlaceKit.Door(5.6f, 7.3f)); k.Wall(b.x, b.y, c.x, c.y, hall, "cream", "maroon", false);
        k.Wall(p2.x, p2.y, p3.x, p3.y, foyer, "cream", "red_dark", false, PlaceKit.Window(1.2f, 4.4f, 0.8f, 4.2f), PlaceKit.Door(6.6f, 8.8f, 3f), PlaceKit.Door(11.9f, 14.1f, 3f), PlaceKit.Door(17.2f, 19.4f, 3f), PlaceKit.Window(21.6f, 24.8f, 0.8f, 4.2f));
        k.Wall(p3.x, p3.y, p4.x, p4.y, foyer, "cream", "red_dark", false, PlaceKit.Window(2.4f, 4.4f, 0.8f, 4.2f), PlaceKit.Window(7f, 9f, 0.8f, 4.2f), PlaceKit.Window(12f, 14f, 0.8f, 4.2f)); k.Wall(p1.x, p1.y, p2.x, p2.y, foyer, "cream", "red_dark", false, PlaceKit.Window(2.6f, 4.6f, 0.8f, 4.2f), PlaceKit.Door(7f, 8.8f, 2.8f), PlaceKit.Window(11.6f, 13.6f, 0.8f, 4.2f));
        k.Wall(b.x, -2f, p1.x, -2f, foyer, "teal", "red_dark", false, PlaceKit.Door(2.6f, 4.4f)); k.Wall(p4.x, -2f, e.x, -2f, foyer, "navy", "red_dark", false, PlaceKit.Door(4.1f, 5.9f));
        k.Wall(-22f, 22f, -22f, -2f, side, "maroon", "teal", false, PlaceKit.Window(2f, 4.4f, 1.3f, 3f), PlaceKit.Door(11.4f, 13.1f), PlaceKit.Window(18.4f, 21f, 1.3f, 3f)); k.Wall(-13.5f, 22f, -22f, 22f, side, "maroon", "teal", false); k.Wall(-13.5f, -2f, -13.5f, 8f, side, "tile_a", "teal", false, PlaceKit.Door(3.8f, 5.6f));
        k.Wall(22f, -2f, 22f, 22f, side, "maroon", "navy", false, PlaceKit.Window(3f, 6f, 1.6f, 3.2f), PlaceKit.Door(16f, 20.6f, 3.7f)); k.Wall(22f, 22f, 13.5f, 22f, side, "maroon", "navy", false); k.Wall(13.5f, 8f, 13.5f, -2f, side, "tile_a", "navy", false, PlaceKit.Door(4.4f, 6.2f));
        // Stage house
        k.Wall(13.5f, 8f, 13.5f, 22f, fly, "maroon", "ink", false, PlaceKit.Door(5f, 9.4f, 3.7f)); k.Wall(13.5f, 22f, -13.5f, 22f, fly, "maroon", "ink", false, PlaceKit.Door(3f, 4.8f)); k.Wall(-13.5f, 22f, -13.5f, 8f, fly, "maroon", "ink", false, PlaceKit.Door(3.4f, 5.2f), PlaceKit.Door(10f, 11.8f)); k.Wall(-13.5f, 8f, -7f, 8f, fly, "tile_a", "ink", false); k.Wall(7f, 8f, 13.5f, 8f, fly, "tile_a", "ink", false); k.Box(new Vector3(0f, 9.6f, 8f), new Vector3(14.2f, 3f, 0.25f), "maroon");
        k.Wall(-22f, 5.6f, -13.5f, 5.6f, side, "teal", "teal", false, PlaceKit.Door(5.2f, 6.9f)); k.Wall(-22f, 13.8f, -13.5f, 13.8f, side, "teal", "teal", false, PlaceKit.Door(1.6f, 3.3f)); k.Wall(13.5f, 9.6f, 22f, 9.6f, side, "navy", "navy", false, PlaceKit.Door(1.8f, 4.4f, 3.2f));

        TheatreFloor(k, 0.03f, "tile_a", p1, b, c, p2); TheatreFloor(k, 0.03f, "tile_a", p3, d, e, p4); k.Tiles(-13f, -15.9f, 13f, -9.1f, 1.3f, "cream", "tile_b", 0.034f); TheatreFloor(k, 0.036f, "red", new Vector2(-6.6f, -9.1f), new Vector2(-4.4f, -9.1f), new Vector2(-1.1f, -15.9f), new Vector2(-4f, -15.9f)); TheatreFloor(k, 0.036f, "red", new Vector2(4.4f, -9.1f), new Vector2(6.6f, -9.1f), new Vector2(4f, -15.9f), new Vector2(1.1f, -15.9f));
        TheatreFloor(k, 0.03f, "red_dark", a, f, e, d, c, b); k.Ground(-0.9f, -8.9f, 0.9f, 5.2f, "maroon", 0.034f); k.NoGrass(-22f, -16f, 22f, 22f);
        TheatreFloor(k, 0.03f, "wood_dark", new Vector2(-13.5f, 8f), new Vector2(-7f, 8f), b); TheatreFloor(k, 0.03f, "card_dark", new Vector2(7f, 8f), new Vector2(13.5f, 8f), e);
        for (int i = 0; i < 18; i++) k.Ground(-13.4f + i * 1.489f, 8.1f, -13.4f + (i + 1) * 1.489f, 21.9f, i % 2 == 0 ? "wood" : "tan", 0.03f); k.Tiles(-21.9f, -1.9f, -13.6f, 21.9f, 0.9f, "tile_b", "teal", 0.03f); k.Tiles(13.6f, -1.9f, 21.9f, 21.9f, 1.4f, "grey", "charcoal", 0.03f);
        TheatreRoof(k, foyer, "cream", "ink", p1, b, c, p2); TheatreRoof(k, foyer, "cream", "ink", p2, c, d, p3); TheatreRoof(k, foyer, "cream", "ink", p3, d, e, p4); TheatreRoof(k, hall, "red_dark", "ink", a, f, e, d, c, b); TheatreRoof(k, side, "cream", "ink", new Vector2(-13.5f, 8f), a, b); TheatreRoof(k, side, "cream", "ink", f, new Vector2(13.5f, 8f), e);
        k.Slab(-13.5f, 8f, 13.5f, 22f, fly - 0.1f, 0.2f, "ink"); k.Slab(-22f, -2f, -13.5f, 22f, side, 0.2f, "ink"); k.Slab(13.5f, -2f, 22f, 22f, side, 0.2f, "ink"); k.Slab(-21.8f, -1.9f, -13.6f, 21.8f, side - 0.12f, 0.1f, "white"); k.Slab(13.6f, -1.9f, 21.8f, 21.8f, side - 0.12f, 0.1f, "steel");

        // Curved rows, all turned to the stage
        foreach (int row in new[] { 0, 1, 2, 3 }) for (int i = 0; i < (row == 0 ? 2 : 3); i++) foreach (int s in new[] { -1, 1 })
        {
            float radius = 10.3f + row * 2.55f, t = (2.25f + i * 2.55f) / radius * s;
            k.Put("cinema_seats", Mathf.Sin(t) * radius, 12.6f - Mathf.Cos(t) * radius, -t * Mathf.Rad2Deg);
        }
        // Gilded boxes nobody can get up to
        for (int s = -1; s <= 1; s += 2) for (int i = 0; i < 2; i++)
        {
            Quaternion q = Quaternion.Euler(0f, s * -57f, 0f); Vector3 p = new Vector3(s * (12.2f - i * 2.7f), 4.4f, -0.1f + i * 4.2f);
            k.Box(p, new Vector3(3.2f, 1.1f, 1f), "gold", q); k.Box(p + Vector3.down * 0.05f + q * Vector3.forward * 0.52f, new Vector3(2.7f, 0.7f, 0.06f), "maroon", q); k.Box(p + Vector3.down * 0.75f, new Vector3(2.4f, 0.4f, 0.6f), "brass", q); k.Box(p + Vector3.up * 1.4f, new Vector3(2.7f, 1.9f, 0.2f), "ink", q); k.Box(p + Vector3.up * 2.4f + q * Vector3.forward * 0.3f, new Vector3(3.2f, 0.5f, 0.5f), "red", q);
            foreach (float o in new[] { -1.35f, 1.35f }) k.Box(p + Vector3.up * 1.4f + q * new Vector3(o, 0f, 0.2f), new Vector3(0.5f, 2f, 0.3f), "red", q);
        }
        k.Put("stage_chandelier", 0f, -1f, 0f, 3.95f, false, 1.2f); k.Lamp(0f, 6.2f, -1f, 14f, 17f, gold, false); k.Lamp(0f, 4f, -7f, 6f, 9f, rose, false);
        k.Stand("pedestal", -2.6f, -8.2f, 0f, 0.96f, 0.62f, 0f, false, 1f, I("ChocolateBar"), I("Popcorn")); k.Stand("pedestal", 2.6f, -8.2f, 0f, 0.96f, 0.62f, 0f, false, 1f, I("ChocolateBar"), I("Candy")); k.Coats(10.4f, -4.6f, -57f); k.Coats(-10.4f, -4.6f, 57f); k.Put("lamp_floor", 8.4f, -8.3f); k.Put("lamp_floor", -8.4f, -8.3f);
        // Orchestra pit
        foreach (int s in new[] { -1, 1 }) { k.Box(new Vector3(s * 1.95f, 0.45f, 4.9f), new Vector3(2.3f, 0.9f, 0.14f), "wood_dark", null, true); k.Box(new Vector3(s * 1.95f, 0.93f, 4.9f), new Vector3(2.4f, 0.08f, 0.24f), "gold"); k.Box(new Vector3(s * 3.1f, 0.45f, 5.6f), new Vector3(0.14f, 0.9f, 1.5f), "wood_dark", null, true); }
        k.Ground(-3.1f, 4.9f, 3.1f, 7.8f, "ink", 0.036f); k.Put("grand_piano", 1.35f, 6.95f, 90f, 0f, true, 0.72f); k.Put("chair", -1.4f, 5.9f, 20f); k.Put("chair", -2.4f, 6.9f, 40f); k.Box(new Vector3(-2f, 0.95f, 7.6f), new Vector3(0.5f, 0.34f, 0.04f), "white", Quaternion.Euler(-20f, 0f, 0f)); k.Box(new Vector3(-2f, 0.42f, 7.64f), new Vector3(0.05f, 0.84f, 0.05f), "ink"); k.Hide(-0.55f, 7.1f, 1.1f, 1.1f, false); k.Lamp(0f, 1.9f, 6.4f, 4f, 6f, gold, false);

        // On stage: act two of The Swan and the Sandwich
        k.Box(new Vector3(0f, 0.09f, 8.05f), new Vector3(11.8f, 0.12f, 0.24f), "gold"); k.Box(new Vector3(0f, 5.2f, 7.8f), new Vector3(12.6f, 1.3f, 0.3f), "red"); k.Box(new Vector3(0f, 4.55f, 7.78f), new Vector3(12.6f, 0.14f, 0.34f), "gold"); for (int i = 0; i < 7; i++) k.Box(new Vector3(-5.4f + i * 1.8f, 5.05f, 7.62f), new Vector3(1.2f, 0.9f, 0.1f), "red_dark", Quaternion.Euler(0f, 0f, 45f));
        foreach (int s in new[] { -1, 1 }) { k.Put("stage_curtain", s * 6.5f, 8.75f, 0f, 0f, true); k.Put("stage_curtain", s * 8.4f, 12.2f, s * 8f, 0f, true); k.Put("stage_curtain", s * 9f, 16f, s * -6f, 0f, true); k.Hide(s * 8.5f, 13.2f, 2.2f, 1.4f, true); k.Hide(s * 9.1f, 17f, 2.2f, 1.4f, true); }
        k.Box(new Vector3(0f, 4.4f, 21.6f), new Vector3(17f, 8.8f, 0.12f), "iris_blue"); k.Box(new Vector3(0f, 1.2f, 21.5f), new Vector3(17f, 2.4f, 0.1f), "leaf_dark"); for (int i = 0; i < 6; i++) k.Box(new Vector3(4.6f, 5.8f, 21.48f), new Vector3(1.9f, 1.9f, 0.05f), "cream", Quaternion.Euler(0f, 0f, i * 15f)); for (int i = 0; i < 16; i++) k.Box(new Vector3(-7.8f + i * 5.3f % 15.6f, 4.4f + i * 2.9f % 4f, 21.5f), new Vector3(0.14f, 0.14f, 0.05f), "white", Quaternion.Euler(0f, 0f, 45f));
        k.Put("stage_flat_forest", -5.2f, 17.6f, 190f); k.Put("stage_flat_forest", -2.2f, 19f, 176f); k.Put("stage_flat_castle", 3.4f, 18.4f, 170f); k.Put("stage_flat_forest", 6f, 15.2f, 195f); k.Stand("banquet", -1.4f, 13.6f, 14f, 0.79f, 3.2f, 0.36f, true, 1f, I("Trophy"), I("Cake"), I("ChocolateBar")); k.Put("chair_red", -4f, 13.2f, 80f); k.Put("campfire", 3.2f, 12.4f); k.Put("log_seat", 4.4f, 11f, 30f); k.Put("topiary", -5.4f, 11.4f);
        foreach (float x in new[] { -4f, 0f, 4f }) { k.Box(new Vector3(x, 6.6f, 9.6f), new Vector3(0.4f, 0.5f, 0.5f), "charcoal", Quaternion.Euler(30f, 0f, 0f)); k.Box(new Vector3(x, 6.36f, 9.78f), new Vector3(0.3f, 0.08f, 0.3f), x == 0f ? "white" : "mustard", Quaternion.Euler(30f, 0f, 0f)); } k.Box(new Vector3(0f, 6.9f, 9.5f), new Vector3(13f, 0.1f, 0.1f), "steel");
        k.Lamp(-3f, 5.4f, 12.4f, 12f, 12f, rose, false); k.Lamp(3.6f, 5.4f, 13.4f, 12f, 12f, blue, false); k.Lamp(-10.4f, 3.6f, 18.6f, 5f, 9f, blue, false); k.Lamp(11f, 3.6f, 18.6f, 5f, 9f, blue, false); k.Put("crate", -11.8f, 20.6f, 8f); k.Put("crate", -12.7f, 20.8f, -5f); k.Put("moving_boxes", 6.4f, 20.6f, 160f); k.Put("rope_post", -11.4f, 9f, 0f); k.Put("lamp_floor", 11.6f, 9.4f);

        // Foyer: tickets, sweets, and prizes for the best ham
        k.Counter(0f, -10.1f, 180f, 4f, 0.9f, 1.02f, "maroon", "gold", false, I("ChocolateBar"), I("Popcorn")); k.Put("popcorn_machine", -2.9f, -9.75f, 180f); k.Put("board_popcorn", 0f, -9.2f, 180f, 3.1f, false, 0.8f);
        k.Counter(16.2f, -7.9f, -57f, 4.4f, 0.9f, 1.02f, "wood_dark", "cream", true, I("ChocolateBar"), I("Soda"), I("Candy")); k.Put("fridge_soda", 13.1f, -5.1f, 123f, 0f, true, 0.8f); k.Counter(-16.2f, -7.9f, 57f, 4f, 0.9f, 1.02f, "maroon", "cream", false, I("ChocolateBar"), I("Popcorn")); k.Coats(-12.9f, -5f, 57f); k.Coats(-19.4f, -3.2f, 0f);
        k.Stand("pedestal", -9.4f, -14.9f, 0f, 0.96f, 0.62f, 0f, false, 1f, I("Trophy")); k.Stand("pedestal", 9.4f, -14.9f, 0f, 0.96f, 0.62f, 0f, false, 1f, I("Trophy")); foreach (float x in new[] { -8.6f, 8.6f }) { k.Put("column", x, -11.6f, 0f, 0f, true, 1.45f); k.Put("plant", x * 1.29f, -13.6f, x * 10f); } k.Put("rope_post", -2.6f, -11.9f, 90f); k.Put("rope_post", 2.6f, -11.9f, 90f); k.Put("sofa", 11.6f, -10.8f, 80f); k.Put("sofa", 18.9f, -3.6f, 180f, 0f, true, 0.9f); k.Coats(18.4f, -5.8f, 30f);
        k.Put("board_cup", -11.42f, -5.55f, 237f, 3f, false, 0.6f); k.Put("board_donut", 11.42f, -5.55f, 123f, 3.2f, false, 0.6f); k.Put("staff_sign", -17f, -2.16f, 180f, 3.1f, false, 0.5f); k.Put("staff_sign", 17f, -2.16f, 180f, 3.1f, false, 0.5f);
        foreach (Vector2 q in new[] { new Vector2(0f, -12.6f), new Vector2(-15f, -7f), new Vector2(15f, -7f) }) { k.Put("stage_chandelier", q.x, q.y, 0f, 2.85f, false, 0.75f); k.Lamp(q.x, 4.3f, q.y, 11f, 13f, gold, false); }

        // Dressing rooms on the left, wardrobe first
        k.Coats(-20.6f, 0.4f, 90f); k.Coats(-18.4f, 0.6f, 90f); k.Coats(-15.2f, 0.2f, 90f); k.Coats(-20.6f, 3.9f, 90f); k.Put("wardrobe", -18f, 5.1f, 180f); k.Put("lounger", -14.4f, 4.7f, 180f, 0f, true, 0.8f); k.Lamp(-17.8f, 3.6f, 2f, 7f, 10f, white, false);
        k.Put("dressing_table", -19.6f, 6.05f, 0f); k.Put("dressing_table", -20.4f, 13.35f, 180f, 0f, true, 0.98f); k.Put("dressing_table", -14.4f, 13.35f, 180f); k.Counter(-16.9f, 13.3f, 180f, 1.8f, 0.7f, 0.86f, "teal", "white", false, I("ChocolateBar"), I("Lollipop")); k.Put("rug", -17.6f, 9.6f, 0f, 0.034f, false); k.Put("sofa", -14.4f, 7.2f, -90f, 0f, true, 0.9f); k.Lamp(-17.8f, 3.6f, 10f, 8f, 10f, white, false);
        k.Put("dressing_table", -17.8f, 21.55f, 180f); k.Counter(-21.4f, 16.6f, 90f, 2.2f, 0.8f, 0.82f, "maroon", "gold", false, I("Trophy"), I("ChocolateBar")); k.Counter(-15f, 21.3f, 180f, 1.6f, 0.8f, 0.8f, "maroon", "gold", false); BagPickup bag = k.Bag(-15f, 0.8f, 21.3f); k.Put("teddy", -14.4f, 21.4f, 200f, 0.8f, false); k.Put("sofa", -20.4f, 20.4f, 130f); k.Coats(-14.9f, 15.4f, 0f); k.Put("flowers", -20.9f, 15.2f, 0f, 0.7f, false, 0.7f); k.Put("crate", -20.9f, 15f, 0f, 0f, true, 0.86f); k.Put("rug", -17.6f, 18f, 0f, 0.034f, false); k.Put("board_wanted", -17.6f, 14.02f, 0f, 2.6f, false, 0.5f); k.Lamp(-17.8f, 3.6f, 18f, 8f, 10f, rose, false);
        // Cloakroom and the lighting cupboard, the two slivers beside the house
        k.Coats(-10f, 6.7f, 0f); k.Put("clothes_rack", -12.5f, 6.9f, 0f, 0f, false, 0.9f); k.Put("crate", 12.7f, 7.2f, 5f); k.Hide(10f, 7f, 1.6f, 1.3f, false); k.Put("film_light", 8.9f, 7.2f, 200f); k.Lamp(-11.8f, 3.4f, 4.6f, 4f, 7f, gold, false); k.Lamp(11.8f, 3.4f, 4.6f, 4f, 7f, white, false);

        // Prop store and scene dock, with the swan ready to go on
        k.Rack(20.9f, 1.6f, -90f, I("Trophy"), I("Radio"), I("Teddy")); k.Rack(20.9f, 6.4f, -90f, I("Trophy"), I("Pumpkin"), I("ChocolateBar")); k.Rack(17.3f, 3f, 90f, I("Teddy"), I("Trophy"), I("Radio")); k.Put("castle_armour", 14.3f, 8.8f, 130f, 0f, true, 0.95f); k.Put("castle_throne", 17.6f, 8.7f, 180f, 0f, true, 0.85f); k.Put("column", 14.3f, -1.3f, 0f, 0f, true, 0.8f); k.Put("surfboards", 20.6f, -1.6f, 0f, 0f, true, 0.8f); k.Lamp(17.6f, 3.6f, 3.6f, 7f, 11f, white, false);
        Getaway swan = k.Vehicle("swan_boat", 17.4f, 16.3f, 90f, new Vector3(0f, 1.75f, -0.55f), "Exit, pursued by a swan", "Get to the swan boat in the scene dock, right of the stage.");
        k.Put("stage_flat_castle", 18.4f, 20.9f, 180f, 0f, true, 0.9f); k.Put("stage_flat_forest", 15.2f, 20.9f, 180f, 0f, true, 0.88f); k.Put("film_light", 20.8f, 10.6f, -120f); k.Put("moving_boxes", 14.5f, 10.7f, 60f); k.Hide(20.6f, 12.2f, 1.3f, 1.3f, false); k.Put("crate", 21.3f, 13.4f, 3f); k.Put("crate", 19.4f, 10.5f, 12f); k.Lamp(17.6f, 3.6f, 15.4f, 9f, 11f, white, false);

        k.Camera(12.4f, 4.4f, -15.2f, -40f); k.Camera(-20f, 4.4f, -2.6f, 150f); k.Camera(-8.2f, 5f, -8.4f, 40f); k.Camera(21.5f, 3.8f, -1.4f, -45f); k.Camera(-14f, 3.8f, 14.2f, -40f); k.Camera(12.9f, 4.6f, 21.4f, -130f);

        // Outside: a marquee, a red carpet, posters, and the alley at the back
        k.Box(new Vector3(0f, 4.5f, -18f), new Vector3(17f, 0.5f, 3.6f), "ink", null, true); k.Box(new Vector3(0f, 4.22f, -18f), new Vector3(16.6f, 0.06f, 3.2f), "mustard"); for (int i = 0; i < 17; i++) k.Box(new Vector3(-8f + i, 4.5f, -19.84f), new Vector3(0.16f, 0.16f, 0.08f), "cream"); k.Put("sign_theatre", 0f, -19.7f, 180f, 5.3f, false); foreach (float x in new[] { -7.8f, 7.8f }) k.Put("column", x, -19.2f, 0f, 0f, true, 1.15f); k.Lamp(0f, 3.9f, -18.4f, 12f, 12f, gold, false);
        k.Ground(-1.7f, -23f, 1.7f, -16.1f, "red", 0.035f); foreach (float z in new[] { -21.8f, -19.4f }) foreach (int s in new[] { -1, 1 }) k.Put("rope_post", s * 2.3f, z, 90f); foreach (int s in new[] { -1, 1 }) { k.Put("poster_popcorn", s * 10.8f, -16.2f, 180f, 0f, false); k.Put("topiary", s * 5.2f, -16.9f); k.Streetlamp(s * 16f, -22.4f, 0f, street); k.Put("bench", s * 12f, -17.4f, 180f); }
        k.Put("car_taxi", 12f, -24.8f, 90f); k.Put("car_navy", -10f, -28.2f, -90f); k.Put("board_cone", -17.76f, -9.2f, 237f, 2.4f, false, 0.7f); k.Bush(-20.4f, -13.4f, 60f); k.Bush(20.4f, -13.4f, -60f); k.Bush(-27f, -6f, 80f); k.Put("bin", 9f, -20.8f); k.Put("mailbox", -13.6f, -20.8f, 180f);
        k.Tiles(-34f, 22.2f, 34f, 34f, 2f, "charcoal", "ink", 0.02f); k.Tiles(22.2f, 11f, 34f, 22f, 2f, "grey", "charcoal", 0.022f); k.Ground(-34f, -16f, -22.6f, 20f, "leaf_dark", 0.02f); k.Path("tile_b", 2.4f, new Vector2(-27f, -17f), new Vector2(-28f, -5f), new Vector2(-27.6f, 8f), new Vector2(-23f, 9.8f)); k.Path("tile_b", 2.2f, new Vector2(-28f, 8f), new Vector2(-28f, 23f));
        k.Put("fountain", -30.4f, 2f, 0f, 0f, true, 0.7f); k.Put("bench", -25f, 2f, 90f); k.Bush(-24.6f, 5.4f, 90f); k.Bush(-31.4f, 13f, 90f); k.Bush(-24.2f, 16f, 90f); k.Streetlamp(-31f, -7f, 90f, street, 14f); foreach (Vector2 q in new[] { new Vector2(-32f, 18f), new Vector2(-31.6f, -2.4f), new Vector2(-24.6f, 19.4f), new Vector2(-32f, 8f) }) k.Tree("tree", q.x, q.y); for (int i = 0; i < 9; i++) k.Put("flowers", -31.6f + i % 3 * 3.9f, -13f + i * 3.9f, i * 70f, 0f, false); k.Row("topiary", -25.4f, -9.4f, 0f, 2, 0f, 3.4f);
        k.Put("dumpster", -4f, 24.2f, 0f); k.Put("dumpster", 16f, 24f, 0f); k.Fort(4f, 26.4f, 180f); k.Fort(-15f, 25f, 0f); k.Put("sign_staff", 9.6f, 22.2f, 0f, 3.2f, false, 0.8f); k.Put("bin", 7.4f, 23f); k.Put("crate", -9f, 23.4f, 10f); k.Put("crate", -9.2f, 24.4f, -6f); k.Put("stage_flat_forest", -20.6f, 23.6f, 8f, 0f, true, 0.9f); k.Put("pallet_boxes", 11f, 28.4f, 30f); k.Put("lights_string", 9f, 24.4f, 0f, 0f, false); k.Put("kitty_black", 5.6f, 23.2f, 160f, 0f, false); k.Put("barrel_blue", -24.4f, 23.4f); k.Put("tyres", 20.8f, 23.4f); k.Put("van", 27f, 26.6f, 100f); k.Put("bicycle", 12.4f, 22.8f, 90f); k.Lamp(9.6f, 3f, 23.2f, 5f, 8f, street, false); k.Streetlamp(-6f, 32.4f, 180f, street, 14f); k.Put("roller_door", 22.12f, 16.3f, 90f, 3.2f, false, 1.15f); k.Lamp(25f, 3.8f, 16f, 7f, 10f, street, false); k.Put("pallet_boxes", 25f, 21.4f, 10f); k.Bush(28f, 8.4f, 0f); k.Bush(26f, -3f, 80f); k.Put("container_teal", 30f, -8f, 90f);
        k.Tower(-46f, 2f, 18f, 24f, 17f, "maroon", "ink", true); k.Tower(-45f, 30f, 18f, 20f, 13f, "card_dark", "ink", true); k.Tower(-18f, 45f, 26f, 16f, 18f, "navy", "ink", true); k.Tower(12f, 44f, 22f, 14f, 13f, "leather", "ink", true); k.Tower(42f, 42f, 20f, 18f, 21f, "maroon", "ink", true); k.Tower(52f, -4f, 14f, 22f, 15f, "card_dark", "ink", true); for (int i = 0; i < 6; i++) k.Tower(-55f + i * 22f, -42f, 19f, 15f, 12f + i * 5 % 4 * 3f, new[] { "leather", "navy", "maroon", "card_dark" }[i % 4], "ink", true);
        k.Sky(new Rect(-35f, -32f, 70f, 67f), true, false, Weather.EKind.Rain, Weather.EKind.Cloudy, Weather.EKind.Storm, Weather.EKind.Sunny, Weather.EKind.Fog);
        End(k, "Theatre", swan, k.Point("Checkout", 0f, -12.2f, 0f), k.Point("Exit", 0f, -21.6f, 0f), bag,
            k.Area(0f, -13.6f, 16f, 2.4f), k.Area(14.4f, -10f, 2f, 3f), k.Area(-15.6f, -4.6f, 4f, 3f), k.Area(0f, -7f, 15f, 1.4f), k.Area(0f, -2f, 1.6f, 11f), k.Area(0f, 10.6f, 9f, 2.4f), k.Area(-10.8f, 14f, 2f, 11f), k.Area(11.6f, 13f, 2f, 7f), k.Area(-17.4f, 9.8f, 4f, 3f), k.Area(-17.4f, 17.8f, 3f, 4f), k.Area(15.2f, 4f, 1.4f, 6f), k.Area(19f, 3.4f, 1.2f, 7f), k.Area(0f, -20.4f, 40f, 2.6f), k.Area(0f, 29f, 40f, 3f));
    }
}
