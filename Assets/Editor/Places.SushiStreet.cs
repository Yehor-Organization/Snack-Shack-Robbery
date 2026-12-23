using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- Lantern Street: three wet night-market streets, back alleys and a shrine garden
    public static void SushiStreet()
    {
        PlaceKit k = Begin("SushiStreet", -30.6f, -17f, 78f);
        Sky("SushiStreet", 52f, -140f, C(0.66f, 0.56f, 0.92f), 0.38f, C(0.25f, 0.20f, 0.38f), C(0.27f, 0.19f, 0.27f), C(0.17f, 0.12f, 0.15f), C(0.04f, 0.02f, 0.10f), C(0.20f, 0.09f, 0.22f), 0.15f, C(0.19f, 0.12f, 0.24f), 26f, 100f);
        k.Ground(-120f, -120f, 120f, 120f, "charcoal");
        k.Bounds(-34f, -21f, 35f, 25.4f);
        Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        Vector2 P(float x, float z) => new Vector2(x, z);
        Quaternion Q(float turn) => Quaternion.Euler(0f, turn, 0f);
        Color red = C(1f, 0.46f, 0.26f), gold = C(1f, 0.76f, 0.42f), pink = C(1f, 0.42f, 0.66f), blue = C(0.40f, 0.78f, 1f);
        Item sushi = I("Sushi"), noodles = I("Noodles"), fish = I("Fish"), soda = I("Soda"), lolly = I("Lollipop"), toy = I("ToyRobot"), cookies = I("Cookies");

        // ------------------------------------------------ wet paving
        k.Tiles(-34f, -20.4f, 18f, -13.6f, 1.5f, "grey", "black", 0.012f); k.Tiles(-34f, 1.6f, 18f, 8.4f, 1.5f, "grey", "black", 0.012f); k.Tiles(-34f, 17.6f, 35f, 25.4f, 1.5f, "grey", "black", 0.012f); k.Tiles(-34f, -13.6f, -26.4f, 17.6f, 1.5f, "grey", "black", 0.011f);
        for (int i = 0; i < 26; i++) { float x = -31f + i * 7 % 26 * 1.86f, z = i % 3 == 0 ? -17f : i % 3 == 1 ? 5f : 21f; k.Disc(x, z + Mathf.Sin(i * 1.7f) * 2.4f, 0.7f + i % 4 * 0.25f, 0.4f + i % 3 * 0.15f, i % 4 == 0 ? "maroon" : i % 4 == 1 ? "navy" : "navy_dark", 0.018f + i * 0.0002f, 0.16f); }

        // ------------------------------------------------ houses: dark timber, paper windows, deep tiled roofs. Lit windows are cream.
        void House(float x0, float z0, float x1, float z1, float height, string wall, string cloth, string sides, bool solid = true)
        {
            float cx = (x0 + x1) / 2f, cz = (z0 + z1) / 2f; if (solid) k.Box(V(cx, height / 2f, cz), V(x1 - x0, height, z1 - z0), wall, null, true);
            foreach (char c in sides)
            {
                float turn = c == 'N' ? 0f : c == 'E' ? 90f : c == 'S' ? 180f : 270f, w = c == 'N' || c == 'S' ? x1 - x0 : z1 - z0, deep = (c == 'N' || c == 'S' ? z1 - z0 : x1 - x0) / 2f; Quaternion q = Q(turn); Vector3 foot = V(cx, 0f, cz) + q * V(0f, 0f, deep);
                void B(float u, float y, float d, float sx, float sy, float sz, string color) => k.Box(foot + q * V(u, y, d), V(sx, sy, sz), color, q);
                int n = Mathf.Max(1, (int)(w / 2f)); float step = w / n; for (int i = 0; i <= n; i++) B(-w / 2f + i * step, height / 2f, 0.03f, 0.18f, height, 0.14f, "wood_dark");
                for (int f = solid ? 0 : 1; f < (int)(height / 3f); f++)
                {
                    B(0f, f * 3f + 0.35f, 0.02f, w, 0.7f, 0.1f, "wood_dark"); B(0f, f * 3f + 2.72f, 0.04f, w, 0.16f, 0.14f, "wood_dark");
                    for (int i = 0; i < n; i++)
                    {
                        float u = -w / 2f + (i + 0.5f) * step; bool lit = (i * 5 + f * 3 + (int)(cx + 60f)) % 3 != 0; B(u, f * 3f + 1.68f, 0.02f, step - 0.3f, 1.8f, 0.06f, lit ? f == 0 ? "cream" : "mustard" : "navy_dark");
                        B(u, f * 3f + 1.68f, 0.06f, 0.05f, 1.8f, 0.05f, "wood_dark"); foreach (float y in new[] { 1.15f, 1.7f, 2.25f }) B(u, f * 3f + y, 0.06f, step - 0.3f, 0.05f, 0.05f, "wood_dark");
                    }
                }
                if (w > 3f) { k.Box(foot + q * V(0f, 3.05f, 0.55f), V(w + 0.2f, 0.1f, 1.25f), "black", q * Quaternion.Euler(16f, 0f, 0f)); for (int i = 0; i < 3; i++) B(-0.85f + i * 0.85f, 2.35f, 0.24f, 0.78f, 0.75f, 0.04f, cloth); B(0f, 2.75f, 0.24f, 2.7f, 0.07f, 0.07f, "wood"); }
                // A tall shop sign that hangs out over the street
                if (w > 4f) { float u = w / 2f - 0.7f; B(u, height - 1.5f, 0.75f, 0.24f, 2.3f, 0.86f, cloth); B(u, height - 1.5f, 0.75f, 0.28f, 2.1f, 0.66f, "cream"); for (int i = 0; i < 3; i++) { B(u, height - 0.85f - i * 0.65f, 0.75f, 0.32f, 0.10f, 0.42f, "ink"); B(u, height - 1.03f - i * 0.65f, 0.75f, 0.32f, 0.22f, 0.10f, "ink"); } }
            }
            // The roof: two tiled slopes with a kick at the eaves
            bool along = x1 - x0 >= z1 - z0; float half = (along ? z1 - z0 : x1 - x0) / 2f + 0.55f, len = (along ? x1 - x0 : z1 - z0) + 0.8f, rise = half * 0.55f; Quaternion r = Q(along ? 0f : 90f); Vector3 o = V(cx, height, cz);
            foreach (int s in new[] { -1, 1 })
            {
                Vector3 e0 = o + r * V(-len / 2f, 0.12f, s * half), e1 = o + r * V(len / 2f, 0.12f, s * half), m0 = o + r * V(-len / 2f, rise * 0.42f, s * half * 0.62f), m1 = o + r * V(len / 2f, rise * 0.42f, s * half * 0.62f), t0 = o + r * V(-len / 2f, rise, 0f), t1 = o + r * V(len / 2f, rise, 0f);
                if (s < 0) { k.Face("navy_dark", e0, m0, m1, e1); k.Face("navy", m0, t0, t1, m1); } else { k.Face("navy_dark", e1, m1, m0, e0); k.Face("navy", m1, t1, t0, m0); }
                Vector3 g = r * V(s * (len / 2f - 0.4f), 0f, 0f); k.Face(wall, o + g + r * V(0f, 0f, -s * half), o + g + V(0f, rise, 0f), o + g + r * V(0f, 0f, s * half)); k.Box((e0 + e1) / 2f - V(0f, 0.04f, 0f), V(len, 0.12f, 0.14f), "black", r);
            }
            k.Box(o + V(0f, rise + 0.08f, 0f), V(len + 0.3f, 0.26f, 0.34f), "black", r); k.Box(o + V(0f, -0.02f, 0f), V(x1 - x0 + 0.7f, 0.1f, z1 - z0 + 0.7f), "wood_dark");
        }
        // South side of the lower street and north side of the upper street close the town off
        string[] cloths = { "red", "teal", "navy", "maroon", "mustard", "leaf" }, plaster = { "wood", "brown", "card", "grey", "leather" };
        for (int i = 0; i < 9; i++) { House(-34.4f + i * 7.8f, -28f, -26.9f + i * 7.8f, -21f, i * 2 % 3 == 0 ? 6.4f : 9.2f, plaster[i % 5], cloths[i % 6], "N"); House(-34.4f + i * 7.8f, 25.4f, -26.9f + i * 7.8f, 32f, i % 3 == 0 ? 9.2f : 6.4f, plaster[(i + 2) % 5], cloths[(i + 3) % 6], "S"); }
        for (int i = 0; i < 6; i++) House(-41f, -21f + i * 7.8f, -34f, -13.5f + i * 7.8f, i % 2 == 0 ? 6.4f : 9.2f, plaster[(i + 1) % 5], cloths[(i + 1) % 6], "E");

        // ------------------------------------------------ the lower block: solid houses, crossed by alleys two metres wide
        House(-26.2f, -13.4f, -20.4f, -7.4f, 6.4f, "brown", "teal", "SWE"); House(-26.2f, -5.2f, -20.4f, 1.4f, 9.2f, "card", "red", "NWE"); House(-18.2f, -13.4f, -12.6f, -9f, 6.4f, "wood", "mustard", "SW"); House(-18.2f, -6.6f, -14.4f, 1.4f, 6.4f, "leather", "navy", "NW"); House(8.6f, -13.4f, 15.8f, -7f, 6.4f, "card", "maroon", "SEW"); House(8.6f, -4.6f, 15.8f, 1.4f, 9.2f, "brown", "leaf", "NEW");

        // The sushi bar: two doors on the lower street, one on the middle street, one from the alley
        const float h = 4.2f;
        k.Wall(-10.4f, -13.4f, 6.4f, -13.4f, h, "wood_dark", "cream", false, PlaceKit.Door(1.4f, 3.2f, 2.5f), PlaceKit.Window(4.2f, 7.8f, 0.8f, 2.6f), PlaceKit.Window(8.6f, 12.2f, 0.8f, 2.6f), PlaceKit.Door(13.4f, 15.2f, 2.5f)); k.Wall(6.4f, -13.4f, 6.4f, 1.4f, h, "wood_dark", "cream", false, PlaceKit.Window(1.6f, 3.6f, 1f, 2.6f), PlaceKit.Door(6.8f, 8.4f, 2.4f));
        k.Wall(6.4f, 1.4f, -10.4f, 1.4f, h, "wood_dark", "cream", false, PlaceKit.Window(1.4f, 4.4f, 0.8f, 2.6f), PlaceKit.Door(5.4f, 7.2f, 2.5f), PlaceKit.Door(13.4f, 15f, 2.4f)); k.Wall(-10.4f, 1.4f, -10.4f, -13.4f, h, "wood_dark", "cream", false, PlaceKit.Door(5.8f, 7.4f, 2.4f), PlaceKit.Window(10.8f, 12.8f, 1f, 2.6f));
        k.Wall(-10.4f, -4.8f, -2.4f, -4.8f, 4f, "wall", "white", false, PlaceKit.Door(5.4f, 7f, 2.4f)); k.Wall(-2.4f, -4.8f, -2.4f, 1.4f, 4f, "wall", "white", false, PlaceKit.Door(3.4f, 5f, 2.4f));
        k.Tiles(-10.3f, -13.3f, 6.3f, 1.3f, 1f, "wood", "leather", 0.03f); k.Tiles(-10.3f, -4.7f, -2.5f, 1.3f, 0.7f, "white", "tile_b", 0.034f); k.Slab(-10.3f, -13.3f, 6.3f, 1.3f, 3.9f, 0.12f, "wood_dark"); House(-10.6f, -13.6f, 6.6f, 1.6f, 4.4f, "wood", "red", "SN", false);
        k.Put("sign_sushi", -2f, -14.7f, 180f, 3.5f, false); foreach (float x in new[] { -7.4f, 3.4f }) k.Put("big_lantern", x < 0f ? x - 1.9f : x + 1.9f, -14.6f, 180f, 3.4f, false, 0.8f);
        k.Stand("sushi_belt", -3.8f, -8.2f, 0f, 0.95f, 3.4f, 0.25f, false, 1f, sushi, fish, sushi); k.Stand("sushi_belt", -0.1f, -8.2f, 0f, 0.95f, 3.4f, 0.25f, false, 1f, sushi, sushi); k.Stand("sushi_belt", -3.8f, -9.25f, 180f, 0.95f, 3.4f, 0.25f, false, 1f, sushi, noodles); k.Stand("sushi_belt", -0.1f, -9.25f, 180f, 0.95f, 3.4f, 0.25f, false, 1f, fish, sushi);
        for (int i = 0; i < 4; i++) k.Put("stool", -4.8f + i * 1.9f, -10.9f, 0f); k.Counter(4.4f, -9.2f, -90f, 2.6f, 0.8f, 1f, "red_dark", "wood", false, noodles, sushi); k.Put("lucky_cat", 5.2f, -12.4f, -30f, 0f, true, 0.5f); k.Put("fish", 6.2f, -10.6f, -90f, 2.2f, false, 2.4f); k.Put("plant", -9.6f, -12.6f, 40f); k.LowShelf(-8f, -7f, 0f, sushi, noodles, cookies); k.Coats(-9.1f, -9.4f, 90f);
        k.Table("table_plain", 1.6f, -3f, 0f, true, sushi, noodles); k.Put("chair_red", 3.6f, -2.8f, -100f); k.Put("rug", 1.6f, -3f, 0f, 0.035f, false); k.Hide(5.3f, 0.3f, 1.5f, 1.4f, false); k.Put("moving_boxes", 5.3f, 0.4f, 80f, 0f, false); k.Put("barrel_red", 4.4f, 0.9f); k.Put("wardrobe", -1.8f, -1.2f, 90f, 0f, true, 0.8f);
        k.Counter(-6.8f, -2.2f, 0f, 3f, 0.8f, 0.92f, "steel", "white", false, fish, sushi); k.Put("fridge_ice", -9.7f, -1.4f, 90f); k.Put("kitchen", -8.7f, 0.4f, 180f, 0f, true, 0.7f); k.Table("table_plain", -3.05f, -3.1f, -90f, false, noodles, fish, soda); k.Put("ice_chest", -9.4f, -3.7f, 90f, 0f, true, 0.8f); k.Camera(6.1f, 3.1f, -4.4f, 235f);
        k.Lamp(-2f, 3.8f, -8.6f, 5f, 10f, gold, false); k.Lamp(4.2f, 3.8f, -11f, 3f, 6f, red, false); k.Lamp(2f, 3.8f, -2.6f, 4f, 7f, gold, false); k.Lamp(-6.4f, 3.8f, -2f, 4f, 8f, C(0.85f, 0.95f, 1f)); k.Put("star_lamp", -8f, -9f, 0f, 3.8f, false, 0.6f);

        // ------------------------------------------------ the upper block: a noodle shop, a toy shop and houses
        House(-26.2f, 8.6f, -20f, 17.4f, 6.4f, "leather", "leaf", "NSWE"); House(-17.8f, 8.6f, -11.4f, 12.2f, 9.2f, "wood", "teal", "SW"); House(-17.8f, 14.2f, -11.4f, 17.4f, 6.4f, "card", "red", "NW"); House(12f, 8.6f, 17.4f, 17.4f, 9.2f, "brown", "mustard", "NSE");
        k.Wall(-9.2f, 8.6f, 9.8f, 8.6f, h, "brown", "cream", false, PlaceKit.Window(0.8f, 3.4f, 0.8f, 2.6f), PlaceKit.Door(4.2f, 5.9f, 2.5f), PlaceKit.Window(8.6f, 11.4f, 0.8f, 2.6f), PlaceKit.Door(12.6f, 14.4f, 2.5f), PlaceKit.Window(15.2f, 18f, 0.8f, 2.6f)); k.Wall(9.8f, 8.6f, 9.8f, 17.4f, h, "brown", "cream", false, PlaceKit.Door(3.6f, 5.2f, 2.4f));
        k.Wall(9.8f, 17.4f, -9.2f, 17.4f, h, "brown", "cream", false, PlaceKit.Window(1.4f, 4f, 0.8f, 2.6f), PlaceKit.Door(5.2f, 7f, 2.5f), PlaceKit.Door(13.6f, 15.3f, 2.5f)); k.Wall(-9.2f, 17.4f, -9.2f, 8.6f, h, "brown", "cream", false, PlaceKit.Door(3.8f, 5.4f, 2.4f)); k.Wall(-1.4f, 8.6f, -1.4f, 17.4f, 4f, "wall", "shirt_blue", false, PlaceKit.Door(4f, 5.6f, 2.4f));
        k.Tiles(-9.1f, 8.7f, -1.4f, 17.3f, 0.9f, "navy", "shirt_blue", 0.03f); k.Tiles(-1.4f, 8.7f, 9.7f, 17.3f, 1f, "wood", "brown", 0.03f); k.Slab(-9.1f, 8.7f, 9.7f, 17.3f, 3.9f, 0.12f, "wood_dark"); House(-9.4f, 8.4f, 10f, 17.6f, 4.4f, "wood", "teal", "SN", false);
        k.Counter(3.8f, 13.2f, 0f, 5f, 0.9f, 1f, "red_dark", "wood", true, noodles, noodles, soda); foreach (float x in new[] { 0.6f, 7f }) k.Put("stool", x, 13.5f); k.Put("vat", -0.2f, 9.5f, 40f, 0f, true, 0.45f); k.Put("fridge_soda", -0.6f, 15.9f, 90f); k.LowShelf(8f, 15.4f, 90f, soda, noodles, cookies); k.Put("cafe_table", 2.6f, 10.4f, 10f); k.Put("board_cup", 9.65f, 10.6f, -90f, 2.4f, false, 0.5f); k.Coats(7.9f, 9.9f, 0f);
        k.LowShelf(-6.6f, 11.6f, 0f, toy, lolly, toy); k.LowShelf(-6.6f, 14.8f, 0f, toy, lolly, cookies); k.Table("table_plain", -2.05f, 15.8f, -90f, false, toy, lolly, soda); k.Put("arcade", -2.2f, 9.8f, -90f); k.Put("arcade", -2.2f, 11f, -90f); k.Put("teddy", -8.4f, 9.7f, 40f, 0f, true, 3f); k.Put("lucky_cat", -8.3f, 16.4f, 130f, 0f, true, 0.55f); k.Camera(-8.9f, 3.1f, 16.9f, 130f);
        k.Lamp(4f, 3.8f, 13f, 5f, 9f, gold, false); k.Lamp(-5.4f, 3.8f, 13f, 5f, 9f, pink, false);

        // ------------------------------------------------ the streets: stalls under lanterns
        foreach (float x in new[] { -29f, -21f, -13f, 9.6f }) k.Put("lantern_row", x, -17.2f, 0f, 1.5f, false, 1.1f); foreach (float x in new[] { -23f, -15f, -6f, 2f, 10f }) { k.Put("lantern_row", x, 5f, x * 3f % 20f, 1.4f, false, 1.1f); k.Put("lantern_row", x + 2f, 21.4f, 8f, 1.6f, false, 1.1f); }
        for (int i = 0; i < 4; i++) k.Put("lantern_row", -30.2f, -9f + i * 7.4f, 90f, 1.5f, false, 1f); k.Put("lantern_row", 7.5f, -9f, 90f, 1.2f, false); k.Put("lantern_row", -19.3f, -4f, 90f, 1.4f, false);
        void Stall(float x, float z, float turn, params Item[] goods) => k.Stand("noodle_stall", x, z, turn, 0.98f, 2.2f, 0.3f, false, 1f, goods);
        Stall(-22.6f, -19.4f, 0f, noodles, soda); Stall(-14f, -19.4f, 0f, sushi, fish); Stall(-23.4f, 2.8f, 0f, noodles, noodles); Stall(-10.6f, 7f, 180f, sushi, lolly); Stall(8.8f, 7f, 180f, fish, sushi); Stall(-32.4f, -3.4f, 90f, lolly, soda); Stall(-32.4f, 11.4f, 90f, noodles, sushi); Stall(-8f, 23.9f, 180f, fish, noodles); Stall(6.4f, 23.9f, 180f, noodles, cookies); Stall(-21f, 23.9f, 180f, sushi, soda);
        k.Table("stall_counter", 1.6f, 3f, 0f, true, soda, fish); k.Table("stall_counter", 10.4f, -19f, 0f, false, toy, lolly);
        k.Lamp(-25f, 3.7f, -17f, 6f, 13f, red, false); k.Lamp(-10f, 3.7f, -17.2f, 7f, 14f, red, false); k.Lamp(8f, 3.7f, -17f, 6f, 13f, pink, false); k.Lamp(-30f, 3.7f, -1f, 6f, 14f, gold, false); k.Lamp(-17f, 3.7f, 5f, 6f, 14f, red, false); k.Lamp(1f, 3.7f, 5f, 6f, 14f, gold, false); k.Lamp(13f, 3.7f, 5f, 5f, 11f, blue, false); k.Lamp(-28f, 3.7f, 19f, 6f, 13f, pink, false); k.Lamp(-10f, 3.7f, 21f, 6f, 14f, red, false); k.Lamp(7f, 3.7f, 21f, 6f, 14f, gold, false); k.Lamp(7.5f, 3.4f, -5.8f, 4f, 8f, blue, false); k.Lamp(-19.3f, 3.4f, -6f, 4f, 9f, pink, false); k.Lamp(-10.3f, 3.4f, 13.2f, 3f, 7f, blue, false);
        k.Put("vending", -27f, -11.6f, -90f); k.Put("vending", -27f, -10.3f, -90f); k.Put("vending", 16.3f, -4f, 90f); k.Put("vending", 11.4f, 18f, 0f); k.Put("bicycle", -4.4f, 2.6f, 100f); k.Put("bicycle", -2f, -20f, 80f); k.Put("scooter", 13.4f, 2.4f, 80f); k.Put("lucky_cat", 1.8f, -19.4f, 0f, 0f, true, 0.9f); k.Put("price_sign", -28f, -20.2f, 20f, 0f, true, 0.55f); k.Put("bench", -28.2f, 3.8f, 0f); k.Put("bench", 0f, 19.2f, 0f); k.Put("rope_post", -4.6f, -15f); k.Put("rope_post", 0.6f, -15f); k.Put("umbrella_teal", -18f, 19.6f, 0f, 0f, false); k.Put("cafe_table", -18f, 19.6f, 0f); k.Put("umbrella_teal", 5.8f, 3.4f, 0f, 0f, false); k.Put("cafe_table_teal", 5.8f, 3.4f, 0f);

        // Hiding places in the alleys and between the stalls
        void Boxes(float x, float z, float turn) { k.Hide(x, z, 1.5f, 1.4f, false, turn); k.Put("moving_boxes", x, z, turn, 0f, false); k.Put("crate", x + 0.1f, z, turn + 20f, 0.88f, false, 0.7f); }
        Boxes(-11.6f, -7.8f, 0f); Boxes(-19.6f, -0.2f, 90f); Boxes(7.5f, 0.2f, 90f); Boxes(-10.4f, 9.6f, 90f); Boxes(-18.2f, -19.7f, 0f); Boxes(5.6f, -19.8f, 0f); Boxes(-14.4f, 24.3f, 0f); Boxes(0f, 24.3f, 0f); Boxes(-14.4f, 3f, 0f); k.Bush(-33f, 6f, 90f); k.Bush(-33f, -11f, 90f); k.Coats(-32.8f, 18f, 90f);
        k.Put("dumpster", -13.4f, -3.4f, 90f); k.Put("dumpster", 11f, -5.8f, 90f, 0f, true, 0.75f); k.Put("barrel_blue", -14f, 13.2f); k.Put("bin", -20.9f, -6.3f); k.Put("bin", 10.8f, 9.4f); k.Put("kitty_grey", -25f, -6.3f, 80f, 0f, false); k.Put("kitty_ginger", 11f, 15.6f, 20f, 0f, false);

        // ------------------------------------------------ the shrine garden in the east: gravel, a red gate, a pond and cherry trees
        k.Ground(17.8f, -20.6f, 35f, 17.6f, "leaf_dark", 0.014f); k.Path("tile_b", 3f, P(18f, -17f), P(26f, -16.4f), P(26f, 4f)); k.Path("tile_b", 2.4f, P(17.8f, 5f), P(33f, 4.6f)); k.Path("tile_b", 2.4f, P(20f, 5f), P(20.4f, 18f)); k.Path("tile_b", 2f, P(31.8f, 5f), P(32f, 18f));
        foreach (float z in new[] { -12.6f, -7.2f, -1.8f }) { k.Put("torii", 26f, z, 0f, 0f, false, z < -10f ? 1f : 0.86f); foreach (int s in new[] { -1, 1 }) k.Collider(V(26f + s * (z < -10f ? 1.7f : 1.46f), 1.5f, z), V(0.34f, 3f, 0.34f), Quaternion.identity); }
        // The shrine stands open to the south
        k.Box(V(26f, 0.03f, 11.8f), V(8.6f, 0.06f, 7f), "tile_a"); k.Wall(29.6f, 9.4f, 29.6f, 15f, 3.4f, "red_dark", "wood", false, PlaceKit.Door(1.8f, 3.4f, 2.4f)); k.Wall(29.6f, 15f, 22.4f, 15f, 3.4f, "red_dark", "wood", false); k.Wall(22.4f, 15f, 22.4f, 9.4f, 3.4f, "red_dark", "wood", false, PlaceKit.Door(2.2f, 3.8f, 2.4f)); foreach (float x in new[] { 22.4f, 24.5f, 27.5f, 29.6f }) k.Box(V(x, 1.7f, 9.2f), V(0.3f, 3.4f, 0.3f), "red", null, true);
        k.Box(V(26f, 3.2f, 9.2f), V(7.6f, 0.3f, 0.3f), "red"); k.Slab(22f, 8.8f, 30f, 15.2f, 3.4f, 0.12f, "wood_dark"); House(21.8f, 8.6f, 30.2f, 15.4f, 3.6f, "red_dark", "red", "", false); k.Stand("banquet", 26f, 13.9f, 180f, 0.79f, 3.2f, 0.36f, false, 1.1f, sushi, sushi, noodles); k.Put("lucky_cat", 28.7f, 14.1f, 215f, 0f, true, 0.6f); k.Put("big_lantern", 26f, 9f, 180f, 3.05f, false, 0.7f); k.Lamp(26f, 3.2f, 12f, 5f, 9f, gold, false); k.Camera(22.8f, 2.9f, 14.6f, 130f);
        k.Disc(31.2f, -5.6f, 2.9f, 5.2f, "grey", 0.024f); k.Disc(31.2f, -5.6f, 2.5f, 4.8f, "navy", 0.034f); k.Collider(V(31.2f, 0.8f, -5.6f), V(3.6f, 1.6f, 8f), Quaternion.identity, 2); for (int i = 0; i < 5; i++) { k.Disc(30.4f + i % 2 * 1.6f, -8.6f + i * 1.5f, 0.4f, 0.4f, "leaf", 0.045f); if (i % 2 == 0) k.Put("flowers", 30.4f, -8.6f + i * 1.5f, 0f, 0f, false, 0.3f); k.Box(V(33.6f - i * 0.1f, 0.2f, -9f + i * 1.8f), V(0.8f, 0.4f, 0.9f), "grey", Q(i * 30f)); }
        foreach (Vector3 t in new[] { V(20.6f, -10f, 1.1f), V(21.6f, 0.4f, 1.2f), V(33f, 0.8f, 1.15f), V(30.6f, -14.2f, 1.1f), V(20.8f, -19f, 0.9f), V(33.4f, 9.4f, 1f), V(28.6f, -19.6f, 1f) }) k.Tree("cherry_tree", t.x, t.y, t.z); for (int i = 0; i < 40; i++) k.Disc(18.6f + i * 11 % 40 * 0.4f, -19.6f + i * 7 % 37, 0.09f + i % 3 * 0.03f, 0.07f, "lip1", 0.04f, 0.2f);
        foreach (Vector2 t in new[] { P(23.8f, -15f), P(28.2f, -10f), P(23.8f, -4.6f), P(28.4f, 2.6f), P(18.9f, 7.4f), P(33.6f, 16f) }) k.Put("stone_lantern", t.x, t.y, 0f); k.Lamp(24.4f, 2.6f, -9.6f, 5f, 12f, gold, false); k.Lamp(28f, 2.8f, 1.6f, 4f, 10f, pink, false);
        k.Bush(19.4f, -14.2f, 90f); k.Bush(23.2f, 6.9f, 0f); k.Bush(19.2f, -4.4f, 90f); k.Bush(28.6f, -4f, 90f); k.Bush(18.8f, 14f, 90f); k.Put("bench", 28.6f, -12f, -90f); k.Bush(33f, -15.8f, 90f); k.Bush(22.8f, 24f, 0f); k.Put("table_farm", 27.4f, 24f, 0f); k.Put("baskets", 27.4f, 24f, 0f, 0.86f, false, 1.4f); k.Hide(33f, 13f, 1.6f, 3f, true); for (int i = 0; i < 3; i++) k.Put("grass_tall", 33f, 12f + i, i * 60f, 0f, false, 1.4f); for (int i = 0; i < 4; i++) k.Put("grass_tall", 21.4f + i * 3f, -20.2f, i * 70f, 0f, false, 1.2f);
        for (int i = 0; i < 6; i++) { k.Box(V(35.2f, 1.3f, -17.6f + i * 6f), V(0.4f, 2.6f, 5.8f), "cream", null, true); k.Box(V(35.2f, 2.7f, -17.6f + i * 6f), V(1f, 0.2f, 6f), "navy_dark"); k.Box(V(35.2f, 1.3f, -14.6f + i * 6f), V(0.5f, 2.7f, 0.3f), "wood_dark"); }

        // ------------------------------------------------ the town beyond, and the hill temple
        for (int i = 0; i < 9; i++) { k.Tower(-52f + i * 13f, 52f + i % 2 * 9f, 9f, 9f, 13f + i * 7 % 5 * 3f, "navy", "ink", true); k.Tower(-52f + i * 13f, -50f - i % 2 * 8f, 9f, 9f, 13f + i * 3 % 5 * 3f, "navy_dark", "ink", true); } for (int i = 0; i < 4; i++) { k.Tower(-60f - i % 2 * 8f, -30f + i * 19f, 9f, 9f, 14f + i * 3f, "navy", "ink", true); } k.Hill(72f, 6f, 34f, 15f, "leaf_dark"); k.Hill(60f, -34f, 24f, 9f, "leaf_dark"); k.Hill(64f, 44f, 26f, 11f, "leaf_dark");
        for (int i = 0; i < 4; i++) { float w = 9f - i * 1.7f, y = 13f + i * 4f; k.Box(V(66f, y + 1.6f, 6f), V(w, 3.4f, w), "red_dark"); for (int j = 0; j < 4; j++) k.Box(V(66f, y + 1.7f, 6f) + Q(j * 90f) * V(0f, 0f, w / 2f), V(w * 0.6f, 1.4f, 0.1f), "mustard", Q(j * 90f)); k.Box(V(66f, y + 3.5f, 6f), V(w + 3f, 0.4f, w + 3f), "navy_dark"); k.Box(V(66f, y + 3.9f, 6f), V(w + 1f, 0.5f, w + 1f), "navy"); } k.Box(V(66f, 31f, 6f), V(0.3f, 5f, 0.3f), "gold");
        k.Forest(20, 52f, 0f, 9f, 28f, -110f, 110f, "cherry_tree", "pine"); k.Wild(151, 22, 18.4f, -20f, 34f, 17f, "grass_tall", "flowers");
        k.Sky(new Rect(-42f, -30f, 80f, 64f), true, false, Weather.EKind.Rain, Weather.EKind.Storm, Weather.EKind.Fog, Weather.EKind.Cloudy, Weather.EKind.Sunny);
        Getaway cart = k.Vehicle("rickshaw", 13.6f, 21.4f, -90f, new Vector3(0f, 2.6f, -3.4f), "Take the rickshaw", "A rickshaw waits at the east end of the upper street. You pull.", 0f, 0f, 0f, false, 9f);
        End(k, "SushiStreet", cart, k.Point("Checkout", 3.1f, -9.2f, 90f), k.Point("Exit", -32f, -18.6f, 0f), k.Bag(-8.1f, 1.02f, -2.2f), k.Area(-18f, -16.6f, 26f, 2.4f), k.Area(6f, -16.6f, 18f, 2.4f), k.Area(-30f, 0f, 2.6f, 26f), k.Area(-14f, 5f, 24f, 2f), k.Area(10f, 5f, 12f, 1.8f), k.Area(-14f, 21f, 24f, 2f), k.Area(-2f, -6.6f, 12f, 1.4f), k.Area(3f, 15.2f, 5f, 0.8f), k.Area(26f, -6f, 2f, 20f), k.Area(26f, 6.6f, 12f, 2f));
    }
}
