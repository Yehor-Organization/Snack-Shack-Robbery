using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- Piazza Mozzarella: a round square with lanes like the cuts in a pizza
    public static void PizzaPlace()
    {
        PlaceKit k = Begin("PizzaPlace", -3.4f, -27.4f, 8f);
        Sky("PizzaPlace", 17f, 128f, C(1f, 0.70f, 0.38f), 1.5f, C(0.52f, 0.50f, 0.66f), C(0.66f, 0.50f, 0.42f), C(0.40f, 0.31f, 0.25f), C(0.34f, 0.42f, 0.72f), C(0.97f, 0.72f, 0.56f), 0f, C(1f, 0.82f, 0.62f), 50f, 170f);
        k.Ground(-140f, -140f, 140f, 140f, "grass");
        k.Bounds(-30f, -30f, 30f, 30f);
        Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        Quaternion Q(float turn) => Quaternion.Euler(0f, turn, 0f);
        Color lamp = C(1f, 0.76f, 0.44f);
        Item pizza = I("Pizza"), soda = I("Soda"), cheese = I("Cheese"), ice = I("IceCream"), lemonade = I("Lemonade"), cookies = I("Cookies");

        // ------------------------------------------------ paving: a brick shell with white cuts, like a pizza in nine slices
        k.Tiles(-31f, -26f, 31f, 31f, 1.4f, "tile_b", "tan", 0.01f); k.Disc(0f, 0f, 14.4f, 14.4f, "cream", 0.016f, 0f); k.Disc(0f, 0f, 13.9f, 13.9f, "card", 0.020f, 0f); k.Disc(0f, 0f, 9.2f, 9.2f, "tan", 0.024f, 0f); k.Disc(0f, 0f, 8.9f, 8.9f, "card", 0.028f, 0f); k.Disc(0f, 0f, 3.4f, 3.4f, "cream", 0.036f, 0f);
        for (int i = 0; i < 9; i++) { Quaternion q = Q(i * 40f + 20f); k.Face("cream", q * V(-0.16f, 0.032f, 3f), q * V(-0.16f, 0.032f, 14.1f), q * V(0.16f, 0.032f, 14.1f), q * V(0.16f, 0.032f, 3f)); }
        k.Ground(-7f, -60f, 7f, -14f, "tile_b", 0.013f); k.Road(-140f, 140f, -34.5f, 7f); k.Junction(-7.2f, -42f, 7.2f, -28f);
        for (int i = 0; i < 12; i++) foreach (int s in new[] { -1, 1 }) k.Box(V(s * 6.9f, 0.1f, -15.5f - i * 1.3f), V(0.4f, 0.2f, 1.2f), "cream");

        // ------------------------------------------------ the houses: warm plaster, green shutters, washing between them
        void Front(Vector3 foot, float turn, float width, float height, string shutter, string door)
        {
            Quaternion q = Q(turn); void B(float u, float y, float d, float sx, float sy, float sz, string color) => k.Box(foot + q * V(u, y, d), V(sx, sy, sz), color, q);
            int n = Mathf.Max(1, Mathf.FloorToInt((width - 1f) / 2.6f));
            for (int f = 0; f < (int)(height / 3.2f); f++)
                for (int i = 0; i < n; i++)
                {
                    float u = (i - (n - 1) * 0.5f) * 2.6f, y = 1.8f + f * 3.2f;
                    if (f == 0 && i == n / 2) { B(u, 1.25f, 0.03f, 1.5f, 2.5f, 0.12f, "cream"); B(u, 1.15f, 0.07f, 1.1f, 2.3f, 0.10f, door); B(u, 1.15f, 0.13f, 0.05f, 2.2f, 0.04f, "ink"); B(u + 0.14f, 1.1f, 0.15f, 0.07f, 0.07f, 0.07f, "gold"); B(u, 0.08f, 0.3f, 1.6f, 0.16f, 0.6f, "tile_a"); continue; }
                    B(u, y, 0.03f, 1.15f, 1.6f, 0.08f, "cream"); B(u, y, 0.06f, 0.95f, 1.4f, 0.08f, "navy"); B(u, y, 0.08f, 0.05f, 1.4f, 0.08f, "cream"); B(u, y + 0.88f, 0.08f, 1.4f, 0.12f, 0.16f, "tile_a");
                    foreach (int s in new[] { -1, 1 }) { B(u + s * 0.79f, y, 0.06f, 0.44f, 1.5f, 0.07f, shutter); B(u + s * 0.79f, y + 0.36f, 0.09f, 0.34f, 0.54f, 0.05f, "leaf_dark"); B(u + s * 0.79f, y - 0.36f, 0.09f, 0.34f, 0.54f, 0.05f, "leaf_dark"); }
                    if ((i * 3 + f + (int)width) % 2 == 0) { B(u, y - 0.86f, 0.22f, 1.2f, 0.22f, 0.3f, "orange"); B(u, y - 0.68f, 0.24f, 1.1f, 0.2f, 0.28f, "leaf"); for (int j = 0; j < 4; j++) B(u - 0.4f + j * 0.27f, y - 0.57f, 0.27f + j % 2 * 0.06f, 0.14f, 0.12f, 0.14f, j % 2 == 0 ? "red" : "lip1"); }
                }
        }
        void Casa(float x, float z, float turn, float w, float d, float height, string wall, string shutter, string door, string sides)
        {
            Quaternion q = Q(turn); Vector3 at = V(x, 0f, z);
            k.Box(at + V(0f, height / 2f, 0f), V(w, height, d), wall, q, true); k.Box(at + V(0f, 0.3f, 0f), V(w + 0.1f, 0.6f, d + 0.1f), "tile_b", q); k.Box(at + V(0f, 3.35f, 0f), V(w + 0.08f, 0.14f, d + 0.08f), "cream", q); k.Box(at + V(0f, height + 0.08f, 0f), V(w + 0.5f, 0.2f, d + 0.5f), "cream", q);
            float slope = 17f, run = (d / 2f + 0.6f) / Mathf.Cos(slope * Mathf.Deg2Rad), rise = Mathf.Tan(slope * Mathf.Deg2Rad) * d / 2f;
            foreach (int s in new[] { -1, 1 })
            {
                Quaternion r = q * Quaternion.Euler(s * slope, 0f, 0f); Vector3 c = at + V(0f, height + 0.25f + rise, 0f) + r * V(0f, 0f, s * run / 2f);
                k.Box(c, V(w + 0.9f, 0.14f, run), "red_dark", r); for (float u = -w / 2f; u <= w / 2f; u += 0.75f) k.Box(c + r * V(u, 0.09f, 0f), V(0.22f, 0.08f, run), "orange", r);
                k.Face(wall, at + q * V(s * w / 2f, height + 0.15f, -s * d / 2f), at + q * V(s * w / 2f, height + 0.15f + rise, 0f), at + q * V(s * w / 2f, height + 0.15f, s * d / 2f));
            }
            k.Box(at + V(0f, height + rise + 0.6f, 0f) + q * V(w * 0.28f, 0f, d * 0.2f), V(0.8f, 1.4f, 0.8f), wall, q); k.Box(at + V(0f, height + rise + 1.35f, 0f) + q * V(w * 0.28f, 0f, d * 0.2f), V(1f, 0.14f, 1f), "red_dark", q);
            foreach (char c in sides) { float a = c == 'N' ? 0f : c == 'E' ? 90f : c == 'S' ? 180f : -90f; bool wide = c == 'N' || c == 'S'; Front(at + q * (Q(a) * V(0f, 0f, wide ? d / 2f : w / 2f)), turn + a, wide ? w : d, height, shutter, door); }
        }
        Casa(15.2f, 15.2f, 45f, 9f, 7f, 7.2f, "skin2", "leaf", "maroon", "NESW"); Casa(-15.2f, 15.2f, -45f, 9f, 7f, 8.6f, "mustard", "teal", "leaf_dark", "NESW"); Casa(15.2f, -15.2f, 135f, 9f, 7f, 8.2f, "orange", "leaf", "navy", "NESW"); Casa(-15.2f, -15.2f, 225f, 9f, 7f, 7f, "cream", "leaf", "red_dark", "NESW");
        // The outer ring, just past the back lane
        string[] plaster = { "tan", "skin1", "mustard", "cream", "skin2", "orange" };
        for (int i = 0; i < 6; i++) { Casa(-27.5f + i * 11f, 34.2f, 180f, 10.8f, 7.6f, 6.8f + i * 5 % 4 * 0.9f, plaster[i], i % 2 == 0 ? "leaf" : "teal", "wood_dark", "N"); if (i > 0) foreach (int s in new[] { -1, 1 }) Casa(s * 34.2f, -29.4f + i * 10.6f - 2f, s * -90f, 10.4f, 7.6f, 6.8f + (i * 3 + s + 1) % 4 * 0.8f, plaster[(i * 2 + s + 1) % 6], i % 2 == 0 ? "teal" : "leaf", "maroon", "N"); }
        k.Put("washing_line", 9.9f, 19.2f, 0f, 0f, false); k.Put("washing_line", -9.9f, 19.2f, 180f, 0.4f, false); k.Put("washing_line", 19f, 9.9f, 90f, 0f, false); k.Put("washing_line", -19.4f, 9.9f, 90f, 0.5f, false); k.Put("washing_line", 19.2f, -9.9f, -90f, 0.3f, false);

        // ------------------------------------------------ Mamma Mozza: dining room, kitchen and pantry
        const float h = 4.6f;
        k.Wall(-7.2f, 13.6f, 7.2f, 13.6f, h, "orange", "cream", false, PlaceKit.Door(1.4f, 3.2f), PlaceKit.Window(4.2f, 6.8f, 0.7f, 2.7f), PlaceKit.Window(7.6f, 10.2f, 0.7f, 2.7f), PlaceKit.Door(11.2f, 13f)); k.Wall(7.2f, 13.6f, 7.2f, 26f, h, "orange", "cream", false, PlaceKit.Window(2f, 4f, 1f, 2.6f), PlaceKit.Door(9.6f, 11.2f, 2.4f));
        k.Wall(7.2f, 26f, -7.2f, 26f, h, "orange", "white", false, PlaceKit.Door(10.8f, 12.6f, 2.4f)); k.Wall(-7.2f, 26f, -7.2f, 13.6f, h, "orange", "cream", false, PlaceKit.Window(2f, 4f, 1.4f, 2.6f), PlaceKit.Door(9.2f, 10.8f, 2.4f));
        k.Wall(-7.2f, 19.6f, 7.2f, 19.6f, 4f, "cream", "white", false, PlaceKit.Door(1f, 2.7f, 2.5f), PlaceKit.Door(5.4f, 10.2f, 2.6f)); k.Wall(3.4f, 26f, 3.4f, 19.6f, 4f, "wall", "white", false, PlaceKit.Door(2f, 3.6f, 2.4f));
        k.Tiles(-7.1f, 13.7f, 7.1f, 19.6f, 0.8f, "red_dark", "cream", 0.03f); k.Tiles(-7.1f, 19.6f, 7.1f, 25.9f, 0.7f, "white", "tile_b", 0.03f); k.Slab(-7.1f, 13.7f, 7.1f, 25.9f, 3.9f, 0.12f, "wood"); for (int i = 0; i < 9; i++) k.Box(V(-6.4f + i * 1.6f, 3.8f, 19.8f), V(0.2f, 0.22f, 12.2f), "wood_dark");
        k.Gable(-7.2f, 13.6f, 7.2f, 26f, 4.7f, 2.4f, "red_dark", "orange"); k.Put("sign_pizzeria", 0f, 13.44f, 180f, 3.75f, false); foreach (float x in new[] { -4.9f, 4.9f }) k.Put("awning", x, 13.44f, 180f, 3.1f, false, 0.36f);
        k.Lamp(-3.6f, 3.85f, 16.6f, 5f, 8f, lamp, false); k.Lamp(3.6f, 3.85f, 16.6f, 5f, 8f, lamp, false); k.Lamp(-2f, 3.85f, 22.6f, 5f, 9f, C(1f, 0.9f, 0.7f)); k.Lamp(5.3f, 3.85f, 22.8f, 3.5f, 7f, lamp); k.Lamp(-0.4f, 2f, 22.9f, 6f, 6f, C(1f, 0.5f, 0.2f), false);
        k.Counter(0.6f, 19.6f, 180f, 4.6f, 0.9f, 1f, "red", "white", true, pizza, pizza, soda); k.Put("pizza_oven", -0.4f, 24.6f, 180f); k.Counter(-1f, 21.9f, 0f, 2.8f, 0.8f, 0.92f, "steel", "white", false); k.Put("stock_jars", -1f, 21.9f, 0f, 0.92f, false, 0.8f);
        k.Stand("office_desk", -6.6f, 24.2f, 90f, 0.75f, 0.62f, 0.2f, false, 1f, cheese); k.Put("mixer", -6.4f, 21.4f, 90f); k.Counter(2.8f, 24.8f, -90f, 1.8f, 0.9f, 0.92f, "steel", "wood", false, pizza);
        k.Table("table_plain", 6.55f, 21.4f, -90f, false, soda, cheese, pizza); k.Put("stock_bags", 4.4f, 25.3f, 0f, 0f, true, 0.7f); k.Put("barrel_red", 6.6f, 25.4f); k.Hide(4.4f, 20.6f, 1.6f, 1.4f, false); k.Put("crate", 4.2f, 20.4f, 8f, 0f, false); k.Put("stock_crates", 4.4f, 20.5f, 90f, 0.8f, false, 0.6f);
        k.Put("cafe_table", -2.2f, 16.6f, 90f); k.Put("cafe_table_teal", 2.2f, 16.4f, 70f); k.Put("jukebox", 6.7f, 18.4f, -90f); k.Put("bookshelf", -6.9f, 17.9f, 90f); k.Put("stock_bottles", -6.9f, 17.9f, 90f, 2.05f, false, 0.6f); k.Put("board_pizza", 7.05f, 14.8f, -90f, 2.4f, false, 0.55f); k.Put("poster_pizza", -5.2f, 19.44f, 180f, -0.6f, false, 0.7f); k.Camera(6.9f, 3.3f, 13.9f, -40f);

        // ------------------------------------------------ the gelato bar in the east
        k.Wall(13.6f, -7.2f, 25f, -7.2f, h, "skin1", "shirt_blue", true, PlaceKit.Window(1.4f, 4f, 0.9f, 2.6f), PlaceKit.Door(7.4f, 9f, 2.4f)); k.Wall(25f, -7.2f, 25f, 7.2f, h, "skin1", "shirt_blue", true, PlaceKit.Door(5f, 6.7f, 2.4f), PlaceKit.Window(10.8f, 12.8f, 1.3f, 2.6f));
        k.Wall(25f, 7.2f, 13.6f, 7.2f, h, "skin1", "shirt_blue", true, PlaceKit.Door(1.2f, 2.8f, 2.4f), PlaceKit.Window(6f, 9f, 0.9f, 2.6f)); k.Wall(13.6f, 7.2f, 13.6f, -7.2f, h, "skin1", "shirt_blue", true, PlaceKit.Window(0.8f, 3f, 0.6f, 2.7f), PlaceKit.Door(4f, 5.8f), PlaceKit.Window(6.6f, 9.4f, 0.6f, 2.7f), PlaceKit.Door(10.4f, 12.2f));
        k.Wall(25f, 2.4f, 19.8f, 2.4f, 4f, "wall", "wall", false, PlaceKit.Door(2.6f, 4.2f, 2.4f)); k.Wall(19.8f, 2.4f, 19.8f, 7.2f, 4f, "wall", "wall", false);
        k.Room(13.7f, -7.1f, 24.9f, 7.1f, 3.8f, 0.8f, "white", "teal", "cream", "red_dark"); k.Box(V(19.3f, 4.7f, 0f), V(11.8f, 0.2f, 14.8f), "cream"); for (int i = 0; i < 8; i++) k.Box(V(13.7f, 5f, -6.4f + i * 1.83f), V(0.3f, 0.7f, 0.8f), "skin1");
        k.Put("awning", 13.44f, 0f, -90f, 3.2f, false, 0.62f); k.Put("icecream", 13.9f, 5.8f, -90f, 5.2f, false, 6f); k.Put("board_cone", 13.44f, -5.6f, -90f, 3.7f, false, 0.55f);
        k.Lamp(16.6f, 3.75f, -3.6f, 4.5f, 8f, C(1f, 0.92f, 0.78f)); k.Lamp(21.8f, 3.75f, -3.6f, 4.5f, 8f, C(1f, 0.92f, 0.78f)); k.Lamp(16.6f, 3.75f, 3.8f, 4.5f, 8f, C(1f, 0.92f, 0.78f)); k.Lamp(22.4f, 3.75f, 5f, 3.5f, 6f, lamp);
        k.Counter(20.2f, -1.6f, 180f, 4.4f, 0.9f, 1f, "red", "white", true, ice, soda, lemonade); k.Put("fridge_ice", 21.3f, 1.7f, 180f); k.Row("stool", 18.6f, -2.75f, 0f, 3, 1.5f, 0f); k.LowShelf(16.7f, 4.7f, 90f, soda, cookies, lemonade); k.Put("cafe_table_teal", 16.4f, -4.9f, 20f); k.Coats(23.6f, -5.9f, 10f); k.Put("arcade", 14.4f, 0.2f, 90f);
        k.Table("table_plain", 20.45f, 5.4f, 90f, false, soda, pizza); k.Put("moving_boxes", 23.2f, 3.4f, 0f); k.Put("fridge_soda", 14.3f, 2.9f, 90f); k.Put("poster_cone", 24.86f, -3.6f, -90f, -0.5f, false, 0.8f); k.Camera(24.7f, 3.3f, 2.1f, 235f);

        // ------------------------------------------------ the loggia in the west: a market under arches
        void Arch(Vector3 a, Vector3 b, float top)
        {
            Vector3 d = b - a; float len = d.magnitude; Quaternion q = Quaternion.LookRotation(d); const int n = 10; k.Box(a + V(0f, top / 2f, 0f), V(0.7f, top, 0.7f), "tile_a", q, true); k.Box(a + V(0f, 2.3f, 0f), V(0.86f, 0.18f, 0.86f), "cream", q); k.Box(a + V(0f, 0.2f, 0f), V(0.86f, 0.4f, 0.86f), "tile_b", q);
            for (int i = 0; i < n; i++) { float t = (i + 0.5f) / n * 2f - 1f, y = 2.4f + 1.35f * Mathf.Sqrt(1f - t * t); k.Box(a + d * ((i + 0.5f) / n) + V(0f, (y + top) / 2f, 0f), V(0.5f, top - y, len / n + 0.01f), "skin2", q); }
        }
        for (int i = 0; i < 4; i++) Arch(V(-13.8f, 0f, -7.2f + i * 3.6f), V(-13.8f, 0f, -3.6f + i * 3.6f), 4.6f); for (int i = 0; i < 3; i++) { Arch(V(-13.8f - i * 3.7f, 0f, 7.2f), V(-17.5f - i * 3.7f, 0f, 7.2f), 4.6f); Arch(V(-24.9f + i * 3.7f, 0f, -7.2f), V(-21.2f + i * 3.7f, 0f, -7.2f), 4.6f); }
        k.Wall(-24.9f, 7.2f, -24.9f, -7.2f, h, "skin2", "cream", false, PlaceKit.Door(2f, 3.8f, 2.5f), PlaceKit.Door(10.4f, 12.2f, 2.5f)); k.Tiles(-24.8f, -7f, -14f, 7f, 1f, "tile_a", "red_dark", 0.03f); k.Slab(-25.2f, -7.6f, -13.4f, 7.6f, 4.62f, 0.2f, "cream"); k.Gable(-25.2f, -7.6f, -13.4f, 7.6f, 4.8f, 2f, "red_dark", "skin2");
        foreach (float z in new[] { -3.6f, 3.6f }) { k.Put("column", -19.4f, z, 0f, 0f, true, 1.22f); k.Lamp(-19.4f, 4.4f, z * 0.6f + 3f, 5f, 10f, lamp, false); }
        k.Table("table_farm", -16.6f, 0f, 90f, true, cheese, pizza); k.Table("table_plain", -22.2f, 0.2f, -90f, true, pizza, soda); k.Table("table_farm", -19.4f, 0.6f, 0f, true, soda, cheese); k.Table("stall_counter", -21.8f, 5.6f, 180f, false, cookies, soda); k.Put("produce", -16.4f, -4.9f, 0f, 0f, true, 0.85f); k.Put("produce_red", -21.4f, -4.8f, 0f, 0f, true, 0.85f); k.Coats(-23.5f, -2.5f, 90f); k.Coats(-15.6f, 5f, 0f);
        k.Put("crate", -24.2f, 0.6f, 5f); k.Put("crate", -24.2f, 0.6f, 25f, 0.8f, false, 0.8f); k.Put("barrel_blue", -24.3f, 6.6f); k.Put("stock_crates", -18.6f, 6.4f, 0f, 0f, true, 0.8f); k.Put("kitty_black", -15f, -1.8f, 40f, 0f, false);

        // ------------------------------------------------ the piazza
        k.Put("fountain", 0f, 0f);
        foreach (Vector3 t in new[] { V(-6.4f, 9.6f, 10f), V(-3.2f, 10.4f, 80f), V(3.4f, 10.2f, -20f), V(6.8f, 9.2f, 60f), V(9.8f, -3.4f, 70f), V(10.4f, 2.6f, 110f) }) { k.Put(t.x > 9f ? "cafe_table_teal" : "cafe_table", t.x, t.y, t.z); k.Put(t.x > 9f ? "umbrella_teal" : "beach_umbrella", t.x, t.y, t.z, 0.05f, false, 1.05f); }
        k.Table("table_farm", 0f, 8.6f, 180f, true, pizza, lemonade); k.Table("table_plain", -9.8f, -2.6f, 100f, true, soda, ice);
        foreach (Vector3 t in new[] { V(-8.6f, 11.6f, 30f), V(8.8f, 11.4f, -30f) }) k.Put("topiary", t.x, t.y, t.z); foreach (Vector3 b in new[] { V(-5.6f, 4.2f, 0f), V(6f, 4.6f, 30f), V(-6f, -5.4f, 40f), V(6.4f, -5.8f, -30f), V(0.4f, -9.4f, 0f) }) { k.Box(V(b.x, 0.22f, b.y), V(2.7f, 0.44f, 1.3f), "orange", Q(b.z)); k.Put("bush", b.x, b.y, b.z, 0.12f, false, 1.05f); k.Hide(b.x, b.y, 2.7f, 1.9f, false, b.z); }
        k.Put("bench", -2.4f, 4.4f, 200f); k.Put("bench", 3.6f, 3.4f, 230f); k.Put("bench", -4.4f, -2f, 60f); k.Put("bench", 4.2f, -2.4f, -60f); k.Put("scooter", -11.2f, 9.6f, 140f); k.Put("scooter", 11.6f, -8.2f, 40f); k.Put("bicycle", -10.6f, -9.4f, 60f); for (int i = 0; i < 9; i++) k.Put("chicken", Mathf.Sin(i * 2.4f) * 5.6f + 0.6f, Mathf.Cos(i * 2.4f) * 5.4f - 1f, i * 77f, 0f, false, 0.55f);
        foreach (Vector3 s in new[] { V(-12f, 5f, 90f), V(11.6f, 6.4f, -90f), V(-8f, -11.4f, 45f), V(8.6f, -11.2f, -45f) }) k.Streetlamp(s.x, s.y, s.z, lamp, 9f);
        for (int i = 0; i < 4; i++) { Quaternion q = Q(45f + i * 90f); Vector3 at = q * V(0f, 0f, 10.8f); k.Put("bunting", at.x, at.z, 45f + i * 90f, 1.1f, false, 1.15f); }

        // ------------------------------------------------ the back lane
        k.Put("dumpster", -8.6f, 27.4f, 90f); k.Put("crate", 2.6f, 26.8f, 10f); k.Put("crate", 3.5f, 26.9f, -8f); k.Put("crate", 3f, 26.8f, 24f, 0.8f, false); k.Hide(4.8f, 27f, 1.6f, 1.6f, false); k.Put("tyres", 5.9f, 27f); k.Put("bin", -1.4f, 26.6f); k.Put("car_red", 13.8f, 28.4f, 90f); k.Put("scooter", 22.6f, 23.6f, 200f);
        k.Fort(-21.6f, 21.6f, 135f); k.Fort(22.4f, 20.2f, -130f); k.Fort(-27.6f, -11.4f, 90f); k.Coats(27.6f, 6.4f, 0f); k.Fort(27.8f, -13f, -90f); k.Put("bench", -27.8f, 3f, 90f); k.Put("barrel_red", 26f, 0.8f); k.Put("barrel_red", 26.1f, 1.5f); k.Put("table_plain", 27.8f, -4.6f, 90f); k.Put("bicycle", -26f, 14.6f, 10f); k.Put("kitty_grey", -28.6f, 8.6f, 100f, 0f, false); k.Put("bin", -26f, 4.4f); k.Put("stock_crates", 28.8f, 14f, 90f, 0f, true); k.Put("moving_boxes", -14f, 27.2f, 20f); k.Put("water_cooler", 8f, 26.6f);
        k.Hide(-11.9f, 25.6f, 1.6f, 1.6f, false); k.Put("crate", -12.9f, 25.4f, 12f); k.Put("barrel_blue", -10.2f, 25f); k.Put("barrel_red", -11.2f, 24.6f); k.Put("crate", -10.3f, 23.6f, 30f); k.Lamp(0f, 4.2f, 27.6f, 5f, 10f, lamp, false); k.Lamp(27.4f, 4.4f, 0f, 5f, 10f, lamp, false); k.Lamp(-27.4f, 4.4f, 0f, 5f, 10f, lamp, false);

        // Corners: a kitchen garden, a wine yard, a flower stall and a quiet place for the pigeons
        for (int i = 0; i < 3; i++) { k.Ground(-28.4f, -24f + i * 2.6f, -21.4f, -22.9f + i * 2.6f, "soil", 0.03f); for (int j = 0; j < 5; j++) k.Put(i == 1 ? "corn" : "bush", -27.6f + j * 1.4f, -23.4f + i * 2.6f, j * 50f, 0f, false, i == 1 ? 0.7f : 0.42f); } k.Hide(-24.8f, -20.8f, 6f, 1.2f, true); k.Put("garden_can", -20.6f, -17.6f, 60f, 0f, true, 0.45f);
        k.Put("tent_red", 22.6f, -20.4f, -30f, 0f, false); k.Table("table_farm", 22.6f, -20.4f, -30f, true, cheese, soda); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) k.Collider(V(22.6f, 1.2f, -20.4f) + Q(-30f) * V(a * 1.45f, 0f, b * 1.45f), V(0.12f, 2.4f, 0.12f), Q(-30f)); k.Put("barrel_red", 25.4f, -18.4f); k.Put("barrel_red", 25.9f, -19.2f);
        k.Put("van", -22.4f, 28.2f, 90f); k.Put("fountain", 24.8f, 14.4f, 0f, 0f, true, 0.6f); k.Put("bench", 27.6f, 17f, -120f); k.Put("board_pizza", -30.2f, 13f, 90f, 2.6f, false, 0.8f);

        // ------------------------------------------------ the avenue out of town, with vineyards and the leaning tower behind
        for (int i = 0; i < 5; i++) foreach (int s in new[] { -1, 1 }) { k.Tree("cypress", s * 8.4f, -20.6f - i * 5.2f + (i > 1 ? -8f : 0f), 0.95f + i * 3 % 4 * 0.08f); }
        foreach (int s in new[] { -1, 1 }) { k.Box(V(s * 7.4f, 1.5f, -26f), V(1.1f, 3f, 1.1f), "tile_a", null, true); k.Box(V(s * 7.4f, 3.1f, -26f), V(1.4f, 0.2f, 1.4f), "cream"); k.Put("topiary", s * 7.4f, -26f, 0f, 3.2f, false, 0.5f); k.Box(V(s * 19f, 0.6f, -26f), V(22f, 1.2f, 0.5f), "tile_b", null, true); k.Box(V(s * 19f, 1.25f, -26f), V(22.2f, 0.12f, 0.7f), "cream"); k.Bush(s * 12.6f, -24.4f, 0f); k.Put("bench", s * 5.9f, -17.6f, -s * 90f); k.Put("hedge", s * 24.6f, -24.6f, 0f, 0f, true); k.Put("flowers", s * 10.4f, -21.8f, 0f, 0f, false, 1.5f); }
        k.Bush(-5.4f, -23.6f, 90f); k.Put("streetlamp", -8.6f, -28.6f, 0f); k.Put("price_sign", 12f, -29f, 180f, 0f, true, 0.6f); k.Tree("cypress", 24.2f, -21f, 1f); k.Tree("cypress", -23.4f, -22f, 1.1f); k.Tree("cypress", 26.8f, 24.6f, 0.9f); k.Tree("cypress", -26.6f, 25f, 1f);
        k.Put("pizza_tower", 13f, 52f, 200f, 0f, false, 1.5f); k.Tower(-20f, 50f, 6f, 6f, 17f, "skin2", "red_dark", false); for (int i = 0; i < 4; i++) { Quaternion q = Q(i * 90f); Vector3 c = V(-20f, 17.4f, 50f); k.Face("red_dark", c + q * V(-3.4f, 0f, -3.4f), c + V(0f, 4f, 0f), c + q * V(3.4f, 0f, -3.4f)); }
        for (int i = 0; i < 9; i++) for (int j = 0; j < 3; j++) k.Box(V(-52f + i * 13f + (i > 3 ? 8f : 0f), 0.6f, -46f - j * 4f), V(11f, 1.2f, 0.9f), j % 2 == 0 ? "leaf" : "leaf_dark");
        for (int i = 0; i < 9; i++) { k.Hill(-104f + i * 26f, -104f - i % 2 * 14f, 38f, 13f + i * 5 % 7 * 2f, i % 3 == 0 ? "grass" : i % 3 == 1 ? "straw" : "leaf"); k.Tree("cypress", -46f + i * 11f + (i > 3 ? 4f : 0f), -60f - i * 7 % 5 * 3f, 1.3f); } for (int i = 0; i < 5; i++) k.Hill(-100f + i * 50f, 116f, 40f, 20f + i % 2 * 9f, i % 2 == 0 ? "leaf" : "olive"); foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 3; i++) k.Hill(s * 108f, -40f + i * 48f, 36f, 15f + i * 4f, "straw");
        k.Wild(141, 24, -29f, -30f, 29f, -26.6f, "flowers", "grass_tall"); k.Wild(142, 26, -60f, -60f, 60f, -39f, "flowers", "grass_tall");
        k.Lawn(-60f, -70f, 60f, -26.4f, 0.22f, "straw", "grass"); k.Sky(new Rect(-34f, -34f, 68f, 68f), false, false, Weather.EKind.Sunny, Weather.EKind.Breezy, Weather.EKind.Cloudy, Weather.EKind.Rain, Weather.EKind.Storm);
        Getaway ape = k.Vehicle("pizza_ape", 3.4f, -13.2f, 180f, new Vector3(0f, 2.9f, -4.6f), "Deliver yourself", "Take the pizza van at the south end of the square and leave by the avenue.");
        End(k, "PizzaPlace", ape, k.Point("Checkout", 0.6f, 18.3f, 0f), k.Point("Exit", -2f, -28.6f, 0f), null, k.Area(0f, 6.6f, 18f, 2.4f), k.Area(0f, 15.2f, 11f, 1.6f), k.Area(-2.4f, 20.8f, 5f, 0.8f), k.Area(17.4f, -3.2f, 5f, 1.6f), k.Area(-19.4f, 2.4f, 9f, 2f), k.Area(-19.4f, -2f, 8f, 1.4f), k.Area(0f, -7.4f, 15f, 3f), k.Area(0f, 28.4f, 20f, 1.6f), k.Area(27.6f, 2f, 2.6f, 12f), k.Area(-26.6f, 5.6f, 1.6f, 14f));
    }
}
