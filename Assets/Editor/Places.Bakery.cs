using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- the old town bakery, in the morning
    public static void Bakery()
    {
        PlaceKit k = Begin("Bakery", -8f, -25.4f, 35f);
        Sky("Bakery", 32f, -42f, C(1f, 0.90f, 0.72f), 1.45f, C(0.58f, 0.64f, 0.74f), C(0.58f, 0.54f, 0.49f), C(0.40f, 0.36f, 0.30f), C(0.24f, 0.52f, 0.80f), C(0.62f, 0.78f, 0.88f), 0f, C(0.97f, 0.89f, 0.76f), 45f, 150f);
        k.Ground(-120f, -120f, 120f, 120f, "grass");
        k.Bounds(-30f, -27.4f, 30f, 27f);
        k.Road(-120f, 120f, -20f);
        k.Tiles(-30f, -16.4f, 30f, 8f, 1.5f, "tile_b", "tile_a", 0.012f); k.Tiles(-2f, 8f, 30f, 27f, 1.5f, "tile_b", "tile_a", 0.012f); k.Tiles(-30f, -27.4f, 30f, -23.6f, 1.3f, "tile_a", "tile_b", 0.012f);
        k.Ground(-60f, -16.55f, 60f, -16.35f, "steel", 0.035f); k.Ground(-60f, -23.65f, 60f, -23.45f, "steel", 0.035f);
        for (int i = 0; i < 5; i++) k.Ground(-2.6f + i * 0.95f, -23.2f, -2.1f + i * 0.95f, -16.8f, "cream", 0.034f);
        Hills(k, "grass", 112f);
        Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        // ------------------------------------------------ the neighbours: closed, but somebody waters the flowers
        void Front(Vector3 foot, float turn, float width, float height, string shutter, string door, bool shop)
        {
            Quaternion q = Quaternion.Euler(0f, turn, 0f);
            void B(float u, float y, float d, float sx, float sy, float sz, string color) => k.Box(foot + q * V(u, y, d), V(sx, sy, sz), color, q);
            int n = Mathf.Max(1, Mathf.FloorToInt((width - 0.6f) / 2.4f)), floors = Mathf.Max(1, Mathf.FloorToInt((height - 0.6f) / 2.9f));
            for (int f = 0; f < floors; f++)
                for (int i = 0; i < n; i++)
                {
                    float u = (i - (n - 1) * 0.5f) * 2.4f, y = 1.75f + f * 2.9f;
                    if (f == 0 && i == n / 2)
                    {
                        B(u, 1.15f, 0.03f, 1.4f, 2.3f, 0.10f, "white"); B(u, 1.08f, 0.06f, 1.1f, 2.16f, 0.12f, door); B(u, 1.65f, 0.09f, 0.6f, 0.6f, 0.10f, "navy"); B(u + 0.4f, 1.05f, 0.15f, 0.08f, 0.08f, 0.08f, "gold"); B(u, 0.05f, 0.3f, 1.5f, 0.10f, 0.6f, "steel");
                    }
                    else if (f == 0 && shop)
                    {
                        B(u, 1.5f, 0.03f, 2.1f, 2.0f, 0.10f, shutter); B(u, 1.5f, 0.06f, 1.85f, 1.75f, 0.10f, "navy"); B(u, 1.5f, 0.09f, 0.06f, 1.75f, 0.08f, shutter);
                        B(u - 0.5f, 0.85f, 0.10f, 0.4f, 0.34f, 0.06f, "mustard"); B(u + 0.4f, 0.80f, 0.10f, 0.6f, 0.24f, 0.06f, "orange");
                    }
                    else
                    {
                        B(u, y, 0.03f, 1.25f, 1.45f, 0.10f, "white"); B(u, y, 0.06f, 1.02f, 1.22f, 0.10f, "navy"); B(u, y, 0.09f, 0.06f, 1.22f, 0.08f, "white"); B(u, y + 0.15f, 0.09f, 1.02f, 0.06f, 0.08f, "white");
                        B(u - 0.84f, y, 0.05f, 0.38f, 1.45f, 0.08f, shutter); B(u + 0.84f, y, 0.05f, 0.38f, 1.45f, 0.08f, shutter);
                        if ((i + f) % 2 == 0) { B(u, y - 0.85f, 0.2f, 1.25f, 0.2f, 0.3f, "wood_dark"); B(u, y - 0.70f, 0.2f, 1.15f, 0.16f, 0.26f, "leaf"); B(u - 0.3f, y - 0.60f, 0.24f, 0.2f, 0.14f, 0.16f, "red"); B(u + 0.25f, y - 0.60f, 0.2f, 0.24f, 0.14f, 0.16f, "mustard"); }
                    }
                }
            if (shop) { Vector3 p = foot + q * V(0f, 0f, 0.02f); k.Put("awning", p.x, p.z, turn, 3.05f, false, 0.5f); }
        }
        void House(float x0, float z0, float x1, float z1, float height, string wall, string roof, string shutter, string door, string sides, bool shop = false)
        {
            float x = (x0 + x1) / 2f, z = (z0 + z1) / 2f;
            k.Box(V(x, height / 2f, z), V(x1 - x0, height, z1 - z0), wall, null, true);
            k.Box(V(x, 0.2f, z), V(x1 - x0 + 0.08f, 0.4f, z1 - z0 + 0.08f), "charcoal");
            k.Gable(x0, z0, x1, z1, height, 2.4f + (x1 - x0) * 0.1f, roof, wall);
            foreach (char side in sides)
            {
                bool alongX = side == 'N' || side == 'S';
                Vector3 foot = side == 'N' ? V(x, 0f, z1) : side == 'S' ? V(x, 0f, z0) : side == 'E' ? V(x1, 0f, z) : V(x0, 0f, z);
                float turn = side == 'N' ? 0f : side == 'S' ? 180f : side == 'E' ? 90f : -90f;
                Front(foot, turn, alongX ? x1 - x0 : z1 - z0, height, shutter, door, shop);
                if (!alongX) continue;
                Quaternion q = Quaternion.Euler(0f, turn, 0f);
                k.Box(foot + V(0f, height + 1f, 0f) + q * V(0f, 0f, 0.13f), V(1f, 1f, 0.12f), "white", q); k.Box(foot + V(0f, height + 1f, 0f) + q * V(0f, 0f, 0.16f), V(0.78f, 0.78f, 0.12f), "navy", q);
            }
        }
        // South side of the street
        House(-31f, -36f, -21f, -27.5f, 6.7f, "tan", "red_dark", "leaf_dark", "maroon", "N"); House(-20.8f, -36f, -12f, -27.5f, 7.6f, "wall", "maroon", "teal", "teal", "N", true); House(-11.8f, -36f, -2.4f, -27.5f, 6.9f, "shirt_blue", "charcoal", "white", "red", "N");
        House(-2.2f, -36f, 8f, -27.5f, 9.6f, "cream", "red_dark", "maroon", "navy", "N", true); House(8.2f, -36f, 18.6f, -27.5f, 7.2f, "mustard", "brown", "leaf_dark", "leaf_dark", "N"); House(18.8f, -36f, 31f, -27.5f, 6.8f, "maroon", "charcoal", "cream", "teal", "N", true);
        // West of the square, then the north row and the east side
        House(-38f, -13.6f, -30f, -2.6f, 7.4f, "orange", "red_dark", "cream", "leaf_dark", "ES", true); House(-38f, -2.4f, -30f, 9f, 9.7f, "wall", "charcoal", "denim", "navy", "E"); House(-38f, 9.2f, -30f, 27f, 6.8f, "olive", "brown", "cream", "red", "E");
        House(-31f, 27.1f, -20f, 35f, 7.1f, "cream", "maroon", "leaf_dark", "teal", "S"); House(-19.8f, 27.1f, -9f, 35f, 9.6f, "tan", "red_dark", "white", "navy", "S"); House(-8.8f, 27.1f, 3f, 35f, 6.8f, "steel", "charcoal", "maroon", "maroon", "S"); House(3.2f, 27.1f, 16f, 35f, 7.6f, "wall", "red_dark", "teal", "red", "S"); House(16.2f, 27.1f, 31f, 35f, 7f, "orange", "brown", "cream", "leaf_dark", "S");
        House(22f, -14f, 31f, -4.1f, 7.4f, "teal", "red_dark", "cream", "mustard", "SW", true); House(22f, -3.9f, 31f, 5.6f, 6.7f, "cream", "charcoal", "red_dark", "navy", "WN"); House(30.2f, 5.8f, 38f, 12f, 9.6f, "tan", "maroon", "leaf_dark", "teal", "W"); House(23f, 12.2f, 31f, 26.9f, 6.9f, "shirt_blue", "brown", "white", "red", "WS");
        // Two old houses back to back with the alley
        House(0f, 11.6f, 9.4f, 19f, 7.3f, "mustard", "red_dark", "teal", "maroon", "SNW"); House(9.6f, 11.6f, 19.6f, 19f, 6.8f, "wall", "brown", "maroon", "leaf_dark", "SNE");
        // Further off: more town along the road, and a church
        k.Tower(-46f, -30f, 13f, 9f, 8f, "cream", "red_dark", false); k.Tower(-46f, -9f, 13f, 9f, 9.6f, "tan", "maroon", false); k.Tower(46f, -30f, 14f, 9f, 9.6f, "wall", "red_dark", false); k.Tower(45f, -9f, 12f, 9f, 8f, "mustard", "charcoal", false); k.Tower(64f, -31f, 14f, 9f, 8f, "tan", "brown", false); k.Tower(-64f, -31f, 14f, 9f, 9.6f, "shirt_blue", "charcoal", false);
        k.Tower(-12f, 45f, 6.4f, 6.4f, 17f, "steel", "charcoal", false);
        for (int i = 0; i < 4; i++) { Quaternion q = Quaternion.Euler(0f, i * 90f, 0f); Vector3 c = V(-12f, 17.4f, 45f); k.Face("teal", c + q * V(-3.6f, 0f, -3.6f), c + V(0f, 9f, 0f), c + q * V(3.6f, 0f, -3.6f)); }
        k.Box(V(-12f, 15.2f, 41.72f), V(2.6f, 2.6f, 0.2f), "white"); k.Box(V(-12f, 15.6f, 41.6f), V(0.16f, 1f, 0.1f), "ink"); k.Box(V(-11.7f, 15.2f, 41.6f), V(0.7f, 0.16f, 0.1f), "ink");

        // ------------------------------------------------ the bakery on the corner: shop, tea room, kitchen, pantry
        PlaceKit.Gap D(float from, float to, float top = 2.5f) => PlaceKit.Door(from, to, top);
        PlaceKit.Gap W(float from, float to, float bottom = 0.5f, float top = 2.95f) => PlaceKit.Window(from, to, bottom, top);
        const float h = 4.2f;
        k.Wall(0f, -12f, 16f, -12f, h, "cream", "wall", true, W(0.6f, 4.6f), D(5.2f, 7.2f, 2.7f), W(7.8f, 10f), W(11.2f, 15.4f));
        k.Wall(16f, -12f, 16f, -2f, h, "cream", "wall", true, W(1f, 5f), D(6.2f, 7.8f));
        k.Wall(16f, -2f, 16f, 6f, h, "red_dark", "white", false);
        k.Wall(16f, 6f, 4f, 6f, h, "red_dark", "white", false, D(2.4f, 4.1f), W(5f, 7f, 1.2f, 2.6f));
        k.Wall(4f, 6f, 4f, -2f, h, "red_dark", "white", false, D(5.2f, 6.8f));
        k.Wall(4f, -2f, 0f, -2f, h, "red_dark", "wall", true);
        k.Wall(0f, -2f, 0f, -12f, h, "cream", "wall", true, D(2.4f, 4.2f, 2.7f), W(5.2f, 9.2f));
        k.Wall(16f, -2f, 4f, -2f, h, "white", "wall", false, W(2f, 4.6f, 1.15f, 2.3f), D(6.2f, 7.8f));
        k.Wall(10.5f, -12f, 10.5f, -2f, 3.65f, "wall", "wall", false, D(3.4f, 6.6f, 2.9f));
        k.Wall(7.6f, -2f, 7.6f, 6f, 3.65f, "white", "white", false, D(4.6f, 6.2f));
        k.Tiles(0.1f, -11.9f, 10.5f, -2.1f, 0.8f, "white", "maroon", 0.03f); k.Tiles(10.5f, -11.9f, 15.9f, -2.1f, 0.9f, "wood", "tan", 0.03f); k.Tiles(4.1f, -2.1f, 15.9f, 5.9f, 1f, "tile_a", "steel", 0.03f);
        k.Slab(0f, -12f, 16f, -2f, 3.6f, 0.12f, "wall"); k.Slab(4f, -2f, 16f, 6f, 3.6f, 0.12f, "white");
        k.Gable(0f, -12f, 16f, -2f, 4.32f, 3.2f, "red_dark", "cream"); k.Gable(4f, -2f, 16f, 6f, 4.32f, 2.2f, "red_dark", "red_dark");
        k.Box(V(14.4f, 6.2f, 0.4f), V(1.1f, 3.6f, 1.1f), "red_dark"); k.Box(V(14.4f, 8.05f, 0.4f), V(1.3f, 0.16f, 1.3f), "charcoal");
        k.Put("giant_donut", 8f, -11f, 180f, 7.25f, false, 0.75f);
        k.Put("sign_bakery", 6.2f, -12.14f, 180f, 3.6f, false); k.Put("sign_bakery", -0.14f, -6.6f, -90f, 3.6f, false);
        k.Put("awning", 2.6f, -12.14f, 180f, 3.05f, false, 0.42f); k.Put("awning", 13.3f, -12.14f, 180f, 3.4f, false, 0.46f); k.Put("awning", -0.14f, -9.2f, -90f, 3.05f, false, 0.42f);
        foreach (Vector2 l in new[] { new Vector2(3f, -9f), new Vector2(7.6f, -9f), new Vector2(5.4f, -4f), new Vector2(13.2f, -9.6f), new Vector2(13.2f, -4.6f), new Vector2(11.4f, 0f), new Vector2(11.4f, 4f), new Vector2(5.8f, 2f) }) k.Lamp(l.x, 3.55f, l.y, 6f, 8f, C(1f, 0.87f, 0.66f));

        Item donuts = I("Donuts"), pie = I("Pie");
        // A baker's trolley: posts and trays, with bread nobody wants to steal at the top and bottom
        void Trays(float x, float z, float turn)
        {
            Quaternion q = Quaternion.Euler(0f, turn, 0f);
            void B(float u, float y, float d, float sx, float sy, float sz, string color, bool solid = false) => k.Box(V(x, 0f, z) + q * V(u, y, d), V(sx, sy, sz), color, q, solid);
            foreach (float u in new[] { -0.66f, 0.66f }) foreach (float d in new[] { -0.27f, 0.27f }) B(u, 0.98f, d, 0.05f, 1.9f, 0.05f, "steel");
            foreach (float y in new[] { 0.12f, 0.50f, 0.95f, 1.40f, 1.85f }) B(0f, y - 0.02f, 0f, 1.3f, 0.04f, 0.58f, "grey", true);
            for (int i = 0; i < 5; i++) { B(-0.5f + i * 0.25f, 0.18f, 0f, 0.17f, 0.12f, 0.44f, i % 2 == 0 ? "tan" : "card"); B(-0.5f + i * 0.25f, 1.91f, 0f, 0.17f, 0.12f, 0.44f, i % 2 == 0 ? "wood" : "tan"); }
            Transform on = k.Point("Trays", x, z, turn);
            k.KeepOut(on, Vector3.up, V(1.6f, 2.4f, 0.9f));
            k.Goods(on, 1.25f, new[] { 0.50f, 0.95f, 1.40f }, 0.08f, true, false, 1.05f, donuts, pie);
        }
        // A small table with two chairs, inside or out
        void Cafe(float x, float z, float turn, string chair, string umbrella, params Item[] on)
        {
            Quaternion q = Quaternion.Euler(0f, turn, 0f);
            k.Box(V(x, 0.735f, z), V(0.95f, 0.05f, 0.95f), "white", q); k.Box(V(x, 0.70f, z), V(0.99f, 0.05f, 0.99f), "red", q); k.Box(V(x, 0.36f, z), V(0.09f, 0.7f, 0.09f), "charcoal", q); k.Box(V(x, 0.03f, z), V(0.5f, 0.05f, 0.5f), "charcoal", q);
            k.Collider(V(x, 0.38f, z), V(0.95f, 0.76f, 0.95f), q);
            Transform spot = k.Point("Cafe Table", x, z, turn);
            k.KeepOut(spot, Vector3.up, V(1.1f, 2.4f, 1.1f));
            foreach (int s in new[] { -1, 1 }) { Vector3 p = q * V(s * 0.82f, 0f, 0f); k.Put(chair, x + p.x, z + p.z, turn - s * 90f); }
            if (umbrella != null) k.Put(umbrella, x, z, turn, 0f, false);
            if (on.Length > 0) k.Goods(spot, 0.9f, new[] { 0.76f }, 0.22f, true, true, 1.1f, on);
            else { k.Box(V(x + 0.15f, 0.80f, z - 0.1f), V(0.10f, 0.09f, 0.10f), "teal"); k.Box(V(x - 0.2f, 0.80f, z + 0.12f), V(0.10f, 0.09f, 0.10f), "mustard"); }
        }

        // Shop
        k.Counter(5.1f, -4.9f, 180f, 4f, 0.8f, 0.95f, "maroon", "white", false, donuts, pie);
        k.Counter(7.85f, -4.9f, 180f, 1.5f, 0.8f, 1.0f, "maroon", "white", false);
        k.Box(V(7.8f, 1.12f, -4.8f), V(0.46f, 0.24f, 0.4f), "charcoal"); k.Box(V(7.8f, 1.34f, -4.7f), V(0.36f, 0.22f, 0.08f), "brass", Quaternion.Euler(18f, 0f, 0f)); k.Put("candy", 8.35f, -5.0f, 0f, 1f, false);
        k.Counter(5.8f, -2.5f, 180f, 3.6f, 0.65f, 0.9f, "wood_dark", "wood", false, pie, donuts);
        k.Table("table_plain", 2.7f, -9.4f, 90f, true, donuts, I("ChocolateBar"));
        k.Table("table_farm", 8.4f, -9.6f, 90f, true, pie, I("Honey"), I("Eggs"));
        k.Stand("pedestal", 0.9f, -3f, 135f, 0.96f, 0.62f, 0f, false, 1f, I("Cake"));
        k.Put("board_donut", 2.3f, -2.13f, 180f, 2.5f, false, 0.5f); k.Put("sign_treats", 5.7f, -2.14f, 180f, 3.0f, false); k.Put("sign_staff", 9f, -2.14f, 180f, 3.05f, false, 0.9f);
        k.Put("baskets", 4.7f, -11.4f, 10f); k.Put("plant", 9.8f, -11.3f, 50f); k.Put("poster_cone", 10.36f, -10.4f, -90f, -0.6f, false, 0.8f); k.Ground(5.3f, -11.8f, 7.1f, -10.7f, "charcoal", 0.036f);
        k.Camera(10.1f, 3.2f, -2.5f, 225f);

        // Tea room
        k.Counter(13.2f, -2.5f, 180f, 2.8f, 0.65f, 0.9f, "teal", "white", false, donuts, pie, I("Cake"));
        Cafe(14.3f, -10.6f, 10f, "chair", null); Cafe(12.1f, -9.7f, 80f, "chair_red", null, pie);
        k.Put("sofa", 15.2f, -8.2f, -90f); k.Put("rug", 13f, -6.6f, 0f, 0.035f, false); k.Put("bookshelf", 10.85f, -4.1f, 90f); k.Put("kitty_ginger", 15.1f, -8.1f, -80f, 0.5f, false); k.Put("plant", 15.2f, -3.3f, 120f); k.Put("board_cup", 10.64f, -10.2f, 90f, 2.3f, false, 0.5f);

        // Kitchen: ovens, mixers, a big worktable, trolleys full of loot
        foreach (float z in new[] { -1.0f, 0.6f })
        {
            k.Box(V(15.3f, 1.0f, z), V(1.1f, 2.0f, 1.5f), "steel", null, true); k.Box(V(14.73f, 0.45f, z), V(0.06f, 0.6f, 1.2f), "black"); k.Box(V(14.73f, 1.3f, z), V(0.06f, 0.6f, 1.2f), "black");
            k.Box(V(14.70f, 0.42f, z), V(0.04f, 0.3f, 0.9f), "orange"); k.Box(V(14.70f, 1.27f, z), V(0.04f, 0.3f, 0.9f), "orange"); k.Box(V(14.66f, 0.80f, z), V(0.06f, 0.05f, 1.1f), "white"); k.Box(V(14.66f, 1.65f, z), V(0.06f, 0.05f, 1.1f), "white");
            for (int i = 0; i < 3; i++) k.Box(V(14.73f, 1.85f, z - 0.4f + i * 0.4f), V(0.06f, 0.12f, 0.12f), i == 1 ? "red" : "charcoal");
            k.Box(V(15.3f, 2.8f, z), V(0.4f, 1.7f, 0.4f), "grey");
        }
        k.Lamp(14.2f, 1.6f, -0.2f, 3f, 4f, C(1f, 0.5f, 0.2f), false);
        k.Counter(11.2f, 1.7f, 0f, 2.8f, 1.1f, 0.9f, "steel", "white", true, donuts, pie);
        k.Put("mixer", 8.4f, 5.15f, 90f); k.Put("mixer", 10.2f, 5.2f, 180f); Trays(15.4f, 2.7f, -90f); Trays(15.4f, 4.4f, -90f);
        void Sack(float x, float z, float turn, float y = 0f) { k.Box(V(x, y + 0.2f, z), V(0.75f, 0.4f, 0.5f), "cream", Quaternion.Euler(0f, turn, 0f), true); k.Box(V(x, y + 0.2f, z), V(0.4f, 0.42f, 0.52f), "shirt_blue", Quaternion.Euler(0f, turn, 0f)); }
        Sack(8.2f, 0.9f, 85f); Sack(8.2f, 1.7f, 95f); Sack(8.2f, 1.3f, 88f, 0.4f); k.Put("poster_cup", 7.74f, -0.2f, 90f, -0.6f, false, 0.8f);

        // Pantry, with a side door to the yard
        Trays(5.2f, -1.5f, 0f); Trays(6.7f, -1.5f, 0f); k.Put("fridge_milk", 5.5f, 5.4f, 180f, 0f, true, 0.95f); k.Coats(5.2f, 2.8f, 15f);
        Sack(7.15f, 5.3f, 90f); Sack(7.15f, 5.3f, 84f, 0.4f); Sack(7.15f, 5.3f, 95f, 0.8f);

        // Yard and alley
        k.Put("dumpster", 1.3f, -1.1f, 0f); k.Fort(1.5f, 4.2f, 0f); k.Put("crate", 3.4f, 1.4f, 10f); k.Put("board_wanted", 9f, 6.14f, 0f, 3.35f, false, 0.45f);
        k.Put("dumpster", 9.4f, 6.95f, 0f); k.Hide(7.5f, 6.9f, 1.5f, 1.3f, false); k.Put("crate", 6.2f, 6.8f, 14f); k.Put("crate", 6.2f, 6.8f, 40f, 0.8f); k.Put("bin", 11f, 6.6f); k.Put("barrel_blue", 15.2f, 6.6f); k.Put("moving_boxes", 17.8f, 10.7f, 20f); k.Put("tyres", 1.6f, 10.8f); k.Put("crate", 6.8f, 10.9f, 5f);
        k.Put("chair_red", 14.4f, 6.6f, 30f); k.Put("lights_string", 8f, 9.9f, 0f, 0f, false); k.Fort(27.6f, 8.4f, -90f); k.Put("bin", 24.6f, 6.4f); k.Put("bench", 26.4f, 11.5f, 180f); k.Lamp(12.7f, 3.4f, 7f, 5f, 8f, C(1f, 0.85f, 0.6f), false);

        // East lane and the lane at the back
        foreach (float z in new[] { -10f, -2f, 4.6f }) k.Put("bunting", 19f, z, 0f, 0.4f, false);
        k.Bush(20.6f, -8.8f, 90f); k.Bush(17.5f, 1.2f, 90f); k.Put("bench", 21.4f, -5.2f, -90f); k.Put("topiary", 16.8f, -7.0f); k.Put("topiary", 16.8f, -3.2f); k.Put("bicycle", 21.4f, 1.2f, 4f);
        k.Put("bin", 22.5f, 13f); k.Put("crate", 22.2f, 17f, 12f); k.Bush(20.9f, 21.4f, 0f); k.Fort(8f, 24.6f, 180f); k.Put("car_navy", 14f, 24.8f, 90f); k.Put("barrel_red", 2f, 20f); k.Put("clothes_rack", 15.6f, 20.8f, 0f, 0f, false); k.Hide(15.6f, 20.8f, 1.5f, 1.5f, false); k.Put("table_plain", 12.4f, 20.2f, 0f); k.Put("moving_boxes", 4.6f, 20f, 0f);

        // ------------------------------------------------ the square
        k.Disc(-14f, -4f, 6.4f, 6.4f, "tan", 0.018f, 0f); k.Disc(-14f, -4f, 5.9f, 5.9f, "cream", 0.022f, 0f); k.Disc(-14f, -4f, 3f, 3f, "tan", 0.026f, 0f);
        k.Put("fountain", -14f, -4f);
        for (int i = 0; i < 4; i++) { float a = 45f + i * 90f; Vector3 p = Quaternion.Euler(0f, a, 0f) * Vector3.forward * 5.2f; k.Put("bench", -14f + p.x, -4f + p.z, a + 180f); }
        foreach (Vector3 t in new[] { V(-7.4f, 0.9f, 4.4f), V(-21.6f, 0.95f, -10.6f), V(-20.6f, 1f, 5f), V(-8.2f, 0.85f, -13f) })
        {
            k.Box(V(t.x, 0.22f, t.z), V(1.7f, 0.44f, 1.7f), "steel", null, true); k.Box(V(t.x, 0.45f, t.z), V(1.45f, 0.04f, 1.45f), "soil");
            k.Tree("tree", t.x, t.z, t.y); k.Put("flowers", t.x, t.z, t.x * 40f, 0.46f, false, 0.8f);
        }
        Cafe(-3f, -8.6f, 0f, "chair_red", "beach_umbrella", donuts); Cafe(-3.4f, -11.8f, 25f, "chair_red", "beach_umbrella"); Cafe(-3.2f, -2f, -15f, "chair", "umbrella_teal", pie); Cafe(-6.2f, -0.2f, 40f, "chair", "umbrella_teal");
        k.Put("tent_mustard", -23f, 0.6f, 90f, 0f, false);
        foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) k.Collider(V(-23f + x * 1.45f, 1.2f, 0.6f + z * 1.45f), V(0.12f, 2.4f, 0.12f), Quaternion.identity);
        k.Table("stall_counter", -22f, 0.6f, 90f, false, donuts, pie); k.Put("sign_treats", -21.36f, 0.6f, 90f, 2.72f, false, 0.8f); k.Put("stool", -23.6f, 0.9f);
        k.Put("produce", -23.6f, -5.4f, 90f); k.Put("produce_red", -23.4f, -8.4f, 82f); k.Coats(-24.4f, 4.6f, 20f); k.Put("popcorn_machine", -15.6f, 6.6f, 180f); k.Put("balloons", -14.4f, 6.6f, 0f, 0f, false); k.Put("kitty_black", -11.2f, -3f, 230f, 0f, false);
        for (int i = 0; i < 5; i++) k.Put("chicken", -16.5f + Mathf.Sin(i * 2.3f) * 1.3f, 1.6f + Mathf.Cos(i * 2.3f) * 1.1f, i * 80f, 0f, false, 0.7f);
        k.Put("bunting", -26f, 7f, 0f, 0.3f, false); k.Put("bunting", -20f, 7f, 0f, 0.3f, false);
        k.Bush(-24f, -12.8f, 0f); k.Bush(-27.6f, -1.6f, 90f); k.Bush(-8.8f, 6.4f, 5f); k.Bush(-1.5f, 1.2f, 90f);

        // Along the street
        k.Put("topiary", 4.7f, -12.9f); k.Put("topiary", 7.7f, -12.9f); k.Put("bench", 13.2f, -12.9f, 180f); k.Put("mailbox", -5.6f, -15.7f, 180f); k.Put("bin", 9.6f, -12.8f); k.Put("flowers", 2.6f, -12.7f, 0f, 0f, false); k.Put("vending", 23.4f, -14.6f, 180f);
        foreach (Vector3 p in new[] { V(-14f, 180f, -15.8f), V(0.6f, 180f, -15.8f), V(18.2f, 180f, -15.8f), V(-20f, 0f, -24.2f), V(10f, 0f, -24.2f), V(-28.4f, 90f, 6f) }) k.Put("streetlamp", p.x, p.z, p.y);
        k.Put("car_red", -9.5f, -17.8f, 90f); k.Put("car_cream", 10.4f, -17.8f, 90f); k.Put("van", 17f, -17.9f, 90f); k.Put("car_taxi", 6.4f, -22.2f, -90f); k.Put("car_teal", -16.4f, -22.2f, -90f);
        k.Row("barrier", 28.2f, -22.2f, 90f, 3, 0f, 2.3f); k.Put("tyres", 27.2f, -18.6f);
        k.Bush(-14f, -25.9f, 0f); k.Bush(14.6f, -25.9f, 0f); k.Put("bench", 3f, -26.4f, 0f); k.Put("bin", 1.4f, -26.6f); k.Put("topiary", -25.6f, -26.6f); k.Put("topiary", 21f, -26.6f); k.Put("bicycle", -11.4f, -26.6f, 86f);

        // ------------------------------------------------ a little park behind the square
        k.Path("tan", 2f, new Vector2(-15f, 7.6f), new Vector2(-15f, 16f), new Vector2(-9f, 21f), new Vector2(-1.4f, 22.4f)); k.Path("tan", 1.7f, new Vector2(-15f, 16f), new Vector2(-22f, 20.5f)); k.Disc(-23.4f, 21f, 2.8f, 2.8f, "tan", 0.013f);
        k.Row("hedge", -28.4f, 8.9f, 0f, 4, 2.75f, 0f); k.Row("hedge", -10.6f, 8.9f, 0f, 3, 2.75f, 0f); k.Row("hedge", -2.4f, 11.6f, 90f, 3, 0f, 2.75f);
        k.Stand("picnic", -8.2f, 15.4f, 25f, 0.76f, 1.6f, 0.2f, true, 1.1f, pie, donuts); k.Put("beach_umbrella", -8.2f, 15.4f, 0f, 0f, false);
        k.Put("dino", -23.6f, 21.4f, 160f, 0f, true, 0.55f); k.Put("bench", -19.4f, 16.2f, 30f); k.Put("bench", -12.4f, 13f, -90f); k.Put("streetlamp", -17f, 14f, 90f); k.Put("bin", -12.6f, 15f);
        k.Bush(-19.2f, 12.2f, 0f); k.Bush(-4.8f, 18.8f, 10f); k.Bush(-13.6f, 23.4f, 0f); k.Bush(-27.4f, 14.6f, 90f);
        foreach (Vector3 t in new[] { V(-25f, 1.1f, 12.6f), V(-28f, 1.2f, 24f), V(-18f, 1f, 24.6f), V(-6.4f, 1.1f, 24.8f), V(-4.6f, 0.95f, 12.4f), V(-20.6f, 0.9f, 17.6f) }) k.Tree("tree", t.x, t.z, t.y);
        for (int i = 0; i < 12; i++) k.Tree(i % 3 == 0 ? "pine" : "tree", -44f + i * 8f, 41f + i * 5 % 4 * 3f, 1.4f + i % 3 * 0.2f);
        k.Wild(41, 40, -29f, 10f, -3f, 26f, "flowers", "flowers", "grass_tall");
        k.Lawn(-30f, 8f, -2f, 27f); k.Sky(new Rect(-36f, -34f, 72f, 68f), false, false, Weather.EKind.Sunny, Weather.EKind.Breezy, Weather.EKind.Rain, Weather.EKind.Cloudy, Weather.EKind.Snow);
        Getaway scooter = k.Vehicle("scooter", 3.6f, 8.6f, 90f, new Vector3(0f, 1.6f, -0.35f), "Ride off", "Take the delivery scooter in the alley behind the bakery.");
        End(k, "Bakery", scooter, k.Point("Checkout", 7.6f, -6.2f, 0f), k.Point("Exit", -28f, -15.2f, 90f), null, k.Area(5.4f, -8f, 9f, 6.4f), k.Area(13.2f, -6.6f, 4f, 7f), k.Area(11f, 2f, 6f, 6.6f), k.Area(-13f, -4f, 20f, 20f), k.Area(12f, 8.8f, 18f, 2.4f));
    }
}
