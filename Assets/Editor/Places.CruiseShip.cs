using System.Collections.Generic;
using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- a cruise ship at midnight, with nothing but sea all round
    public static void CruiseShip()
    {
        PlaceKit k = Begin("CruiseShip", -8.6f, -31.6f, 40f);
        Sky("CruiseShip", 38f, 320f, C(0.62f, 0.72f, 1f), 0.45f, C(0.19f, 0.22f, 0.37f), C(0.18f, 0.19f, 0.31f), C(0.12f, 0.13f, 0.20f), C(0.02f, 0.03f, 0.11f), C(0.09f, 0.13f, 0.28f), 1f, C(0.05f, 0.08f, 0.17f), 50f, 190f);
        const float sea = -10.5f;
        Color warm = C(1f, 0.84f, 0.60f), white = C(0.92f, 0.96f, 1f), blue = C(0.42f, 0.80f, 1f), pink = C(1f, 0.50f, 0.66f);
        k.Ground(-200f, -200f, 200f, 200f, "navy_dark", sea); k.Bounds(-15f, -38f, 15f, 38.5f);
        for (int i = 0; i < 70; i++) { float a = i * 2.4f, r = 22f + i * 23 % 130; k.Box(new Vector3(Mathf.Sin(a) * r, sea + 0.05f, Mathf.Cos(a) * (r + 30f)), new Vector3(2.4f + i % 5, 0.04f, 0.2f), i % 4 == 0 ? "steel" : "denim"); }
        for (int i = 0; i < 26; i++) foreach (int s in new[] { -1, 1 }) k.Box(new Vector3(s * (4f + i * 0.9f + i % 3 * 0.5f), sea + 0.06f, 36f - i * 4.4f), new Vector3(0.5f, 0.05f, 4.2f), i % 4 == 3 ? "steel" : "white", Quaternion.Euler(0f, -s * 11f, 0f));

        // The hull: a deck with a pointed bow, white sides with portholes, dark blue below
        Vector2[] half = { new Vector2(8f, -36.5f), new Vector2(11f, -33f), new Vector2(12f, -28f), new Vector2(12f, 18f), new Vector2(11.2f, 23f), new Vector2(9.2f, 28f), new Vector2(6.2f, 32.5f), new Vector2(2.8f, 36f) };
        var edge = new List<Vector2>(); foreach (Vector2 p in half) edge.Add(new Vector2(-p.x, p.y)); edge.Add(new Vector2(0f, 37.4f)); for (int i = half.Length - 1; i >= 0; i--) edge.Add(half[i]);
        Vector3 H(Vector2 p, float y, float k0) => new Vector3(p.x * k0, y, p.y * (0.5f + k0 * 0.5f));
        for (int i = 0; i < edge.Count; i++)
        {
            Vector2 a = edge[i], b = edge[(i + 1) % edge.Count], along = (b - a).normalized, inward = new Vector2(along.y, -along.x); float length = (b - a).magnitude; Quaternion q = Quaternion.LookRotation(new Vector3(along.x, 0f, along.y));
            k.Face("wood", new Vector3(0f, 0f, 0f), H(a, 0f, 1f), H(b, 0f, 1f)); k.Face("white", H(b, -4.6f, 0.97f), H(b, 0f, 1f), H(a, 0f, 1f), H(a, -4.6f, 0.97f)); k.Face("navy", H(b, -9.4f, 0.88f), H(b, -4.6f, 0.97f), H(a, -4.6f, 0.97f), H(a, -9.4f, 0.88f)); k.Face("red_dark", H(b, sea, 0.85f), H(b, -9.4f, 0.88f), H(a, -9.4f, 0.88f), H(a, sea, 0.85f));
            Vector2 m = (a + b) / 2f; k.Collider(new Vector3(m.x, 1.5f, m.y) + new Vector3(inward.x, 0f, inward.y) * 0.05f, new Vector3(0.3f, 5f, length + 0.3f), q, 2); k.Box(new Vector3(m.x, 0f, m.y), new Vector3(0.3f, 0.16f, length + 0.1f), "white", q);
            int holes = Mathf.FloorToInt(length / 2.3f); for (int j = 0; j < holes; j++) { Vector2 p = Vector2.Lerp(a, b, (j + 0.5f) / holes) * 0.99f; k.Box(new Vector3(p.x, -2.2f, p.y), new Vector3(0.12f, 0.7f, 0.7f), (i * 3 + j * 5) % 3 == 0 ? "navy" : "mustard", q); }
            int rails = Mathf.RoundToInt(length / 3f);
            for (int j = 0; j < rails; j++)
            {
                Vector2 p = Vector2.Lerp(a, b, (j + 0.5f) / rails) + inward * 0.12f;
                if (p.x > 11f && p.y > 8f && p.y < 13f) continue;       // the gate to the lifeboat
                k.Put("deck_rail", p.x, p.y, q.eulerAngles.y + 90f, 0f, false);
            }
        }
        for (int i = 0; i < 24; i++) { float x = -11.5f + i, z0 = Mathf.Abs(x) > 8f ? -36f + (Mathf.Abs(x) - 8f) * 1.2f : -36.4f, z1 = 37f - Mathf.Pow(Mathf.Abs(x) / 11.5f, 2.2f) * 17f; k.Ground(x - 0.02f, z0, x + 0.02f, z1, "wood_dark", 0.008f); }
        foreach (float z in new[] { 8.6f, 13f }) k.Box(new Vector3(11.85f, 0.6f, z), new Vector3(0.16f, 1.2f, 0.16f), "red", null, true); k.Ground(10.4f, 8.8f, 11.8f, 12.8f, "mustard", 0.012f);

        // The house on deck: glass behind the pool, a bridge with bevelled corners in front
        const float h = 3.3f;
        k.Wall(-8.6f, -14f, -5f, -18.5f, h, "white", "maroon", true, PlaceKit.Window(0.6f, 5.1f, 0.4f, 2.8f)); k.Wall(-5f, -18.5f, 5f, -18.5f, h, "white", "maroon", true, PlaceKit.Window(0.3f, 3.2f, 0.4f, 2.8f), PlaceKit.Door(3.8f, 6.2f, 2.8f), PlaceKit.Window(6.8f, 9.7f, 0.4f, 2.8f)); k.Wall(5f, -18.5f, 8.6f, -14f, h, "white", "maroon", true, PlaceKit.Window(0.6f, 5.1f, 0.4f, 2.8f));
        k.Wall(8.6f, -14f, 8.6f, 16f, h, "white", "wall", false, PlaceKit.Window(0.8f, 3f, 0.8f, 2.6f), PlaceKit.Door(5.4f, 7.2f, 2.5f), PlaceKit.Window(12.4f, 15.6f, 0.8f, 2.6f), PlaceKit.Window(20f, 21.4f, 1f, 2.3f), PlaceKit.Door(22.5f, 24f, 2.4f), PlaceKit.Window(26f, 27.3f, 1f, 2.3f), PlaceKit.Door(28.3f, 29.8f, 2.4f));
        k.Wall(8.6f, 16f, 6f, 20.5f, h, "white", "wall", false, PlaceKit.Window(0.4f, 4.8f, 1.1f, 2.8f)); k.Wall(6f, 20.5f, -6f, 20.5f, h, "white", "wall", false, PlaceKit.Window(0.3f, 11.7f, 1.1f, 2.8f)); k.Wall(-6f, 20.5f, -8.6f, 16f, h, "white", "wall", false, PlaceKit.Window(0.4f, 4.8f, 1.1f, 2.8f));
        k.Wall(-8.6f, 16f, -8.6f, -14f, h, "white", "wall", false, PlaceKit.Door(0.2f, 1.7f, 2.4f), PlaceKit.Window(3.4f, 5f, 1f, 2.3f), PlaceKit.Door(8f, 9.6f, 2.4f), PlaceKit.Door(13.6f, 15.3f, 2.4f), PlaceKit.Window(16.6f, 18.2f, 1.3f, 2.3f), PlaceKit.Window(21f, 23.4f, 0.8f, 2.6f), PlaceKit.Door(24.6f, 26.4f, 2.5f));
        // Buffet hall | galley and lounge | suites and cabins | bridge
        k.Wall(-8.6f, -3f, 8.6f, -3f, h, "wall", "maroon", false, PlaceKit.Door(2f, 3.8f, 2.5f), PlaceKit.Door(7.7f, 9.5f, 2.6f), PlaceKit.Door(13.2f, 15f, 2.6f)); k.Wall(-1.4f, -3f, -1.4f, 5f, h, "tile_a", "wall", false, PlaceKit.Door(4.8f, 6.4f, 2.4f)); k.Wall(1.4f, 5f, 1.4f, -3f, h, "navy", "wall", false, PlaceKit.Door(1.2f, 2.9f, 2.4f));
        k.Wall(-8.6f, 5f, 1f, 5f, h, "wall", "wall", false, PlaceKit.Door(7.7f, 9.1f, 2.4f)); k.Wall(3.4f, 5f, 8.6f, 5f, h, "wall", "wall", false); k.Wall(1.4f, 5f, 3.4f, 5f, h, "wall", "wall", false, PlaceKit.Door(0.2f, 1.8f, 2.4f));
        k.Wall(1f, 14f, 1f, 5f, h, "teal", "wall", false, PlaceKit.Door(1.6f, 3.1f, 2.4f), PlaceKit.Door(5.2f, 6.7f, 2.4f)); k.Wall(3.4f, 5f, 3.4f, 14f, h, "wall", "wall", false, PlaceKit.Door(0.7f, 2.2f, 2.4f), PlaceKit.Door(3.8f, 5.3f, 2.4f), PlaceKit.Door(6.8f, 8.3f, 2.4f));
        k.Wall(-8.6f, 9.5f, 1f, 9.5f, h, "wall", "wall", false, PlaceKit.Door(1f, 2.5f, 2.4f)); foreach (float z in new[] { 8f, 11f }) k.Wall(3.4f, z, 8.6f, z, h, "wall", "wall", false); k.Wall(-8.6f, 14f, 8.6f, 14f, h, "wall", "wall", false, PlaceKit.Door(3f, 4.6f, 2.4f), PlaceKit.Door(10f, 11.7f, 2.5f));
        k.Tiles(-8.5f, -18.4f, 8.5f, -3f, 1.2f, "maroon", "red_dark"); k.Ground(-1.7f, -18.4f, 1.7f, -3f, "mustard", 0.024f); k.Ground(-1.5f, -18.4f, 1.5f, -3f, "maroon", 0.026f); k.Tiles(-8.5f, -3f, -1.4f, 5f, 0.6f, "white", "steel"); k.Tiles(1.4f, -3f, 8.5f, 5f, 0.8f, "navy", "navy_dark"); k.Ground(-1.4f, -3f, 1.4f, 5f, "maroon", 0.02f); k.Ground(1f, 5f, 3.4f, 14f, "maroon", 0.02f); k.Tiles(-8.5f, 5f, 1f, 14f, 0.9f, "tan", "card"); k.Tiles(3.4f, 5f, 8.5f, 14f, 0.9f, "tile_a", "tile_b"); k.Tiles(-8.5f, 14f, 8.5f, 20.4f, 1f, "charcoal", "grey");
        k.Slab(-8.5f, -14f, 8.5f, 16f, h - 0.15f, 0.1f, "cream"); k.Slab(-5f, -18.4f, 5f, -14f, h - 0.15f, 0.1f, "cream"); k.Slab(-6f, 16f, 6f, 20.4f, h - 0.15f, 0.1f, "cream"); foreach (int s in new[] { -1, 1 }) { k.Slab(s < 0 ? -8.4f : 5f, -16.2f, s < 0 ? -5f : 8.4f, -14f, h - 0.15f, 0.1f, "cream"); k.Slab(s < 0 ? -8.4f : 6f, 16f, s < 0 ? -6f : 8.4f, 18.2f, h - 0.15f, 0.1f, "cream"); }
        k.Face("wood", new Vector3(-8.7f, 0.034f, -18.6f), new Vector3(-8.7f, 0.034f, -14f), new Vector3(-5f, 0.034f, -18.6f)); k.Face("wood", new Vector3(8.7f, 0.034f, -14f), new Vector3(8.7f, 0.034f, -18.6f), new Vector3(5f, 0.034f, -18.6f)); k.Face("wood", new Vector3(-8.7f, 0.034f, 16f), new Vector3(-8.7f, 0.034f, 20.6f), new Vector3(-6f, 0.034f, 20.6f)); k.Face("wood", new Vector3(8.7f, 0.034f, 20.6f), new Vector3(8.7f, 0.034f, 16f), new Vector3(6f, 0.034f, 20.6f));
        // Upper decks are only for looking at
        void Storey(float x, float z0, float z1, float y, float tall) { k.Box(new Vector3(0f, y + tall / 2f, (z0 + z1) / 2f), new Vector3(x * 2f, tall, z1 - z0), "white"); k.Box(new Vector3(0f, y, (z0 + z1) / 2f), new Vector3(x * 2f + 1.4f, 0.24f, z1 - z0 + 1.4f), "steel"); for (int i = 0; i < Mathf.FloorToInt((z1 - z0 - 1f) / 2.2f); i++) foreach (int s in new[] { -1, 1 }) k.Box(new Vector3(s * x, y + tall * 0.55f, z0 + 1.6f + i * 2.2f), new Vector3(0.1f, 1.2f, 1.4f), (i * 5 + (s > 0 ? 1 : 0) + Mathf.RoundToInt(y)) % 3 == 0 ? "navy" : "mustard"); for (int i = 0; i < Mathf.FloorToInt((x * 2f - 1f) / 2.2f); i++) k.Box(new Vector3(-x + 1.6f + i * 2.2f, y + tall * 0.55f, z0), new Vector3(1.4f, 1.2f, 0.1f), i % 3 == 0 ? "navy" : "mustard"); }
        Storey(8.8f, -15.6f, 17.6f, h + 0.25f, 2.7f); Storey(7f, -10f, 14f, h + 3.1f, 2.6f); Storey(4.8f, 4f, 13f, h + 5.8f, 2.3f); k.Put("ship_funnel", 0f, -3f, 0f, h + 5.7f, false, 1.15f); k.Box(new Vector3(0f, h + 11f, 9f), new Vector3(0.3f, 6f, 0.3f), "white"); k.Box(new Vector3(0f, h + 11.6f, 9f), new Vector3(3.6f, 0.2f, 0.4f), "red"); for (int i = 0; i < 4; i++) k.Put("lights_string", 0f, -21f - i * 4f, 0f, 0.3f, false);
        k.Put("sign_buffet", 0f, -18.75f, 180f, 4.4f, false); k.Box(new Vector3(0f, 4.4f, -17.4f), new Vector3(5.2f, 0.7f, 2.6f), "white");

        // The midnight buffet round its chocolate fountain
        k.Put("choc_fountain", 0f, -11f); k.Stand("banquet", -4f, -13.6f, 90f, 0.79f, 3.2f, 0.36f, true, 1.1f, I("Cake"), I("Cupcake")); k.Stand("banquet", 4f, -13.6f, 90f, 0.79f, 3.2f, 0.36f, true, 1.1f, I("Sushi"), I("Cheese")); k.Stand("banquet", -4.6f, -7.4f, 0f, 0.79f, 3.2f, 0.36f, true, 1.1f, I("Sushi"), I("Cake")); k.Stand("banquet", 4.8f, -7.4f, 0f, 0.79f, 3.2f, 0.36f, true, 1.1f, I("Cupcake"), I("Pineapple"), I("Cake"));
        foreach (int s in new[] { -1, 1 }) { k.Put("column", s * 2.5f, -16.6f, 0f, 0f, true, 0.85f); k.Put("column", s * 2.5f, -4.4f, 0f, 0f, true, 0.85f); k.Put("topiary", s * 6.9f, -14.6f, 0f, 0f, true, 0.85f); }
        k.Coats(7.4f, -11.6f, 90f); k.Coats(-7.4f, -4.4f, 0f); k.Put("booth", -7.6f, -10.4f, 0f, 0f, true, 0.9f); k.Put("board_cup", 0f, -3.16f, 180f, 2.75f, false, 0.3f); k.Put("poster_donut", -8.44f, -6.8f, 90f, -0.9f, false, 0.9f); k.Put("plant", 7.8f, -4f); k.Put("popcorn_machine", 7.9f, -9.6f, -90f, 0f, true, 0.9f);
        foreach (Vector2 l in new[] { new Vector2(-4.4f, -13.4f), new Vector2(4.4f, -13.4f), new Vector2(0f, -8f) }) k.Lamp(l.x, h - 0.2f, l.y, 6f, 9f, warm, false); k.Camera(-8.3f, 2.9f, -3.4f, 135f);

        // Galley
        k.Counter(-4.6f, 1f, 90f, 3.6f, 1f, 0.95f, "steel", "white", true, I("Cake"), I("Sushi")); k.Put("kitchen", -5.75f, 4.55f, 180f); k.Rack(-7.6f, 0.4f, 90f, I("Sushi"), I("Can"), I("Cake")); k.Put("mixer", -2.3f, -2f, -45f, 0f, true, 0.9f); k.Put("fridge_milk", -3.1f, 4.4f, 180f, 0f, true, 0.8f); k.Put("crate", -8f, -2.4f, 10f); k.Put("crate", -8.05f, 4.3f, 4f); k.Lamp(-5f, h - 0.2f, 0.8f, 5f, 8f, white);
        // Lounge: arcade machines and a tiny stage
        for (int i = 0; i < 3; i++) k.Put("arcade", 2.6f + i * 1.0f, 4.45f, 180f); k.Put("jukebox", 8.1f, 0.4f, -90f); k.Put("sofa", 5f, -0.4f, 0f); k.Put("coffee_table", 5f, 1.1f, 0f); k.Counter(6.4f, 3.4f, 200f, 2.2f, 0.7f, 1.05f, "maroon", "gold", false, I("Soda"), I("Cupcake"), I("Sushi")); k.Put("stool", 3.4f, 1.6f); k.Coats(2.6f, -1.7f, 0f); k.Lamp(5f, h - 0.2f, 1f, 5f, 8f, pink, false); k.Put("rug", 5f, 0.6f, 0f, 0.01f, false, 0.9f); k.Put("poster_popcorn", 6.6f, 4.85f, 180f, -0.9f, false, 0.9f);
        k.Lamp(0f, h - 0.2f, 1f, 3f, 7f, warm); k.Lamp(2.2f, h - 0.2f, 9.6f, 4f, 8f, warm); k.Put("plant", -0.8f, -2.3f, 0f, 0f, true, 0.7f); k.Put("trolley", 1.5f, 6.7f, 175f, 0f, false); k.Camera(3.1f, 2.9f, 13.6f, 195f);
        // Two suites on the left, three cabins on the right
        k.Put("bed", -4.7f, 6.35f, 0f); k.Put("wardrobe", -2.9f, 5.5f, 0f, 0f, true, 0.9f); k.Put("sofa", -2.6f, 8.8f, 180f); k.Table("table_plain", -7.6f, 7.2f, 90f, false, I("Cupcake"), I("Cake")); k.Put("rug", -3f, 7f, 0f, 0.01f, false, 0.8f); k.Put("lamp_floor", -0.1f, 9f); k.Lamp(-4f, h - 0.2f, 7.4f, 3.6f, 8f, warm);
        k.Put("bed", -6.6f, 12.6f, 90f); k.Put("office_desk", -2.6f, 13.4f, 180f); k.Coats(-0.2f, 10.7f, 0f); k.Put("tv", -4.4f, 10f, 0f, 0f, true, 0.9f); k.Put("chair_red", -2.6f, 12.4f, 0f); k.Put("moving_boxes", -7.7f, 10.6f, 90f); k.Lamp(-3.6f, h - 0.2f, 11.8f, 3.6f, 8f, warm);
        for (int i = 0; i < 3; i++) { float z = 5f + i * 3f; k.Put("bed", 7.3f, z + 0.95f, -90f, 0f, true, 0.85f); if (i == 1) k.Stand("pedestal", 4.4f, z + 0.6f, 0f, 0.96f, 0.62f, 0f, false, 1f, I("Cupcake")); else k.Put(i == 0 ? "chair" : "backpack", 4.6f, z + (i == 0 ? 0.6f : 0.5f), 20f, i == 0 ? 0f : 0.22f, false); k.Put(i == 1 ? "poster_yum" : "poster_cone", 5.6f, z + 0.15f, 0f, -0.9f, false, 0.8f); }
        k.Lamp(6f, h - 0.2f, 9.5f, 3f, 6f, warm, false); k.Hide(5f, 13.2f, 1.6f, 1.2f, false); k.Put("clothes_rack", 5f, 13.2f, 90f, 0f, false, 0.7f); k.Lamp(6f, h - 0.2f, 12.6f, 2.5f, 5f, blue, false);

        // Bridge
        k.Put("ship_helm", 0f, 18.7f, 0f); foreach (int s in new[] { -1, 1 }) { k.Put("office_desk", s * 3.6f, 19f, s * 6f); k.Put("office_chair", s * 3.4f, 17.7f, 0f); k.Lamp(s * 4f, h - 0.2f, 16.8f, 3.5f, 7f, blue, false); } k.Table("table_plain", -4.6f, 14.75f, 0f, false, I("Cupcake"), I("Sushi")); k.Put("bookshelf", 5.2f, 14.35f, 0f); k.Put("sign_staff", 0f, 14.2f, 0f, 2.75f, false, 0.6f); k.Put("water_cooler", 7f, 14.5f, 0f); k.Put("stool", 0f, 17f); k.Camera(-8.2f, 2.9f, 14.4f, 45f); k.Coats(6.8f, 17f, 60f);

        // Pool deck
        k.Box(new Vector3(0f, 0.2f, -26.4f), new Vector3(9.4f, 0.4f, 5.4f), "tile_a"); k.Box(new Vector3(0f, 0.36f, -26.4f), new Vector3(8.4f, 0.12f, 4.4f), "teal"); k.Collider(new Vector3(0f, 0.6f, -26.4f), new Vector3(9.4f, 1.2f, 5.4f), Quaternion.identity); for (int i = 0; i < 9; i++) k.Box(new Vector3(-3.6f + i * 0.9f, 0.43f, -26.4f + Mathf.Sin(i * 2f) * 1.3f), new Vector3(0.7f, 0.01f, 0.06f), "white");
        k.Lamp(0f, 1.6f, -26.4f, 7f, 9f, blue, false); k.Put("dino", 0.4f, -26.6f, 160f, -0.9f, false, 0.6f); foreach (float x in new[] { -3.9f, 3.9f }) foreach (float dz in new[] { -0.2f, 0.2f }) k.Box(new Vector3(x + dz * 1.2f, 0.75f, -23.7f), new Vector3(0.05f, 0.9f, 0.05f), "steel");
        for (int i = 0; i < 4; i++) foreach (int s in new[] { -1, 1 }) k.Put("lounger", s * 6.6f, -29f + i * 1.5f, s * 90f + i * 3f); for (int i = 0; i < 4; i++) k.Put("lounger", -3.6f + i * 2.2f, -31.2f, 180f + i * 4f); k.Put("beach_umbrella", -8.2f, -27.4f, 0f, 0f, false); k.Put("umbrella_teal", 8.2f, -27.4f, 0f, 0f, false); k.Put("umbrella_teal", -1.4f, -32.4f, 0f, 0f, false);
        k.Counter(5.4f, -20.8f, 180f, 4f, 0.9f, 1.05f, "teal", "white", true, I("Sushi"), I("Soda"), I("Cupcake")); k.Row("stool", 5.1f, -22f, 0f, 2, 2.2f, 0f); foreach (float x in new[] { 3.3f, 7.5f }) k.Box(new Vector3(x, 1.4f, -20.4f), new Vector3(0.14f, 2.8f, 0.14f), "wood", null, true); k.Box(new Vector3(5.4f, 2.85f, -20.4f), new Vector3(5f, 0.12f, 2f), "straw", Quaternion.Euler(-7f, 0f, 0f)); k.Lamp(5.4f, 2.7f, -20.6f, 5f, 8f, warm, false);
        k.Put("palm", -8.6f, -21.4f, 30f, 0f, false, 0.8f); k.Box(new Vector3(-8.6f, 0.3f, -21.4f), new Vector3(1.2f, 0.6f, 1.2f), "tile_b", null, true); k.Table("stall_counter", -5f, -20.6f, 180f, false, I("Cake"), I("Soda")); k.Put("ice_chest", -2.4f, -19.4f, 180f); k.Put("cooler", 3.6f, -34.6f, 180f); k.Put("bench", 0f, -35.4f, 180f);
        void Towels(float x, float z, float t) { Quaternion q = Quaternion.Euler(0f, t, 0f); Vector3 c = new Vector3(x, 0f, z); foreach (int s in new[] { -1, 1 }) k.Box(c + q * new Vector3(s * 1.1f, 0.8f, 0f), new Vector3(0.08f, 1.6f, 0.08f), "white", q, true); k.Box(c + Vector3.up * 1.56f, new Vector3(2.3f, 0.06f, 0.06f), "white", q); for (int i = 0; i < 4; i++) foreach (int s in new[] { -1, 1 }) k.Box(c + q * new Vector3(-0.8f + i * 0.54f, 0.92f, s * 0.05f), new Vector3(0.5f, 1.3f, 0.04f), (i + (s > 0 ? 1 : 0)) % 2 == 0 ? "red" : "cream", q * Quaternion.Euler(s * -4f, 0f, 0f)); k.Hide(x, z, 2f, 1.3f, false, t); }
        Towels(-9.6f, -29.6f, 80f); Towels(9.4f, -31.4f, 100f); Towels(-5.4f, -33.8f, 15f); Towels(9.6f, -22.6f, 90f); Towels(-9.9f, 24f, 75f); Towels(5.8f, 29.4f, -50f);

        // Promenades with lifeboats in their davits
        foreach (int s in new[] { -1, 1 })
            foreach (float z in new[] { -11f, 0f, 11f })
            {
                foreach (float d in new[] { -2.05f, 2.05f }) k.Put("boat_davit", s * 11.55f, z + d, s * 90f);
                if (s < 0 || z < 10f) k.Put("lifeboat", s * 13.35f, z, 0f, 0f, true);
            }
        foreach (int s in new[] { -1, 1 }) { foreach (float z in new[] { -15.6f, -5.5f, 5.5f, 16.6f }) { k.Box(new Vector3(s * 8.85f, 2.5f, z), new Vector3(0.3f, 0.24f, 0.3f), "brass"); if (z != 5.5f) k.Lamp(s * 9.4f, 3f, z, 4f, 8f, warm, false); } }
        Towels(-9.7f, -5.6f, 90f); k.Put("bench", 9.1f, -3f, 90f); k.Put("bench", -9.1f, 2.4f, 90f); Towels(9.7f, 4.6f, 90f); k.Put("crate", 9.2f, 13.9f, 10f); k.Put("bicycle", -9.1f, 13f, 5f); Towels(-10.2f, 18.6f, 90f);

        // Bow: a tiny golf course, winches and a landing pad for gulls
        k.Path("leaf", 3.4f, new Vector2(-4.4f, 23.4f), new Vector2(1.4f, 24.2f), new Vector2(4.4f, 22.8f)); k.Disc(4.6f, 23.2f, 2.6f, 2.1f, "leaf_dark", 0.02f, 0.06f); k.Box(new Vector3(4.8f, 0.9f, 23.4f), new Vector3(0.04f, 1.8f, 0.04f), "white"); k.Box(new Vector3(5.1f, 1.62f, 23.4f), new Vector3(0.6f, 0.36f, 0.03f), "red"); k.Box(new Vector3(-0.8f, 0.25f, 24f), new Vector3(0.5f, 0.5f, 2f), "wood", Quaternion.Euler(0f, 12f, 0f), true); k.Put("giant_donut", 1.8f, 25.8f, 100f, 0f, true, 0.55f);
        k.Put("golf_cart", -6.8f, 22.4f, 100f); k.Put("flowers", -2.4f, 25.6f, 0f, 0f, false); k.Put("plant", -6.4f, 26.4f); k.Put("topiary", 8.4f, 21.6f, 0f, 0f, true, 0.8f); k.Put("topiary", -8f, 28f, 0f, 0f, true, 0.8f); k.Disc(0f, 30.2f, 2.8f, 2.8f, "grey", 0.012f, 0f); k.Disc(0f, 30.2f, 2.5f, 2.5f, "charcoal", 0.014f, 0f); foreach (float x in new[] { -0.7f, 0.7f }) k.Ground(x - 0.16f, 29f, x + 0.16f, 31.4f, "mustard", 0.02f); k.Ground(-0.6f, 30.04f, 0.6f, 30.36f, "mustard", 0.02f);
        foreach (int s in new[] { -1, 1 }) { k.Box(new Vector3(s * 2.2f, 0.4f, 34f), new Vector3(0.9f, 0.8f, 0.9f), "steel", null, true); k.Box(new Vector3(s * 2.2f, 0.9f, 34f), new Vector3(1.2f, 0.16f, 0.5f), "red", Quaternion.Euler(0f, s * 30f, 0f)); } k.Put("pier_gull", 0.5f, 30.6f, 60f, 0.02f, false); k.Put("pier_gull", -0.8f, 29.6f, 200f, 0.02f, false); k.Put("bench", -4.8f, 30.4f, 135f); k.Put("kitty_black", -4.6f, 30.2f, 100f, 0.45f, false);
        k.Streetlamp(-5.6f, 24.6f, 90f, warm, 9f); k.Streetlamp(3.2f, 33f, 200f, warm, 9f); k.Streetlamp(-8.9f, -24.4f, 90f, warm, 9f);
        // Another ship passes far away
        k.Box(new Vector3(120f, sea + 3f, 70f), new Vector3(10f, 7f, 50f), "white", Quaternion.Euler(0f, 30f, 0f)); for (int i = 0; i < 12; i++) k.Box(new Vector3(120f, sea + 5f, 70f) + Quaternion.Euler(0f, 30f, 0f) * new Vector3(-5.1f, 0f, -21f + i * 3.8f), new Vector3(0.2f, 1.2f, 2f), "mustard", Quaternion.Euler(0f, 30f, 0f)); k.Hill(-150f, 90f, 40f, 9f, "navy_dark");

        k.Sky(new Rect(-18f, -42f, 36f, 84f), true, false, Weather.EKind.Breezy, Weather.EKind.Cloudy, Weather.EKind.Storm, Weather.EKind.Fog, Weather.EKind.Rain);
        Getaway boat = k.Vehicle("lifeboat", 13.35f, 11f, 0f, new Vector3(0f, 3.9f, -6.2f), "Launch the lifeboat", "Launch the orange lifeboat by the yellow gate on the starboard side.", 6f, -3.6f, 0f, true, 9f);
        End(k, "CruiseShip", boat, k.Point("Checkout", 1.7f, -13.4f, 180f), k.Point("Exit", -7.4f, -33f, 0f), k.Bag(-2.05f, 0.76f, 13.3f), k.Area(2.5f, -10.6f, 10f, 11f), k.Area(0f, -22.6f, 15f, 1.6f), k.Area(0f, -29.8f, 18f, 1.4f), k.Area(10f, -8f, 1.4f, 14f), k.Area(-10f, 8f, 1.4f, 14f), k.Area(0f, 27f, 9f, 9f), k.Area(0f, 16f, 11f, 2f), k.Area(3.5f, 0.9f, 3f, 4f), k.Area(-3f, 1f, 2f, 5f), k.Area(2.2f, 9.5f, 1.4f, 7f));
    }
}
