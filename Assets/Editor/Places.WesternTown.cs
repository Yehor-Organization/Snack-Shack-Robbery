using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- Dusty Gulch: one street, two rows of false fronts, a mine through the red rock
    public static void WesternTown()
    {
        PlaceKit k = Begin("WesternTown", 1.4f, -26.4f, -3f);
        Sky("WesternTown", 9f, 62f, C(1f, 0.50f, 0.26f), 1.35f, C(0.44f, 0.34f, 0.52f), C(0.62f, 0.38f, 0.32f), C(0.42f, 0.26f, 0.18f), C(0.20f, 0.18f, 0.46f), C(0.93f, 0.40f, 0.34f), 0.1f, C(0.95f, 0.52f, 0.36f), 45f, 185f);
        k.Ground(-160f, -160f, 160f, 160f, "skin2");
        k.Bounds(-30f, -30f, 31f, 32f);
        Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        Vector2 P(float x, float z) => new Vector2(x, z);
        Quaternion Q(float turn) => Quaternion.Euler(0f, turn, 0f);
        Color oil = C(1f, 0.70f, 0.36f);
        Item taco = I("Taco"), lemonade = I("Lemonade"), honey = I("Honey"), eggs = I("Eggs"), cookies = I("Cookies"), pie = I("Pie"), can = I("Can");

        // ------------------------------------------------ dust, wheel ruts and the trails behind the houses
        k.Path("tan", 10.6f, P(0f, -60f), P(0f, 13f)); k.Path("tan", 4f, P(0f, -5f), P(24f, -4.6f)); k.Path("tan", 4f, P(0f, 13f), P(0f, 19f)); k.Path("tan", 3.4f, P(-24f, -24f), P(-24.4f, 16f), P(-4f, 14f)); k.Path("tan", 3f, P(-2f, -11f), P(-24f, -11f)); k.Path("tan", 3.4f, P(23f, -23f), P(22.4f, 22f));
        foreach (float x in new[] { -1.9f, -0.9f, 1.2f, 2.2f }) k.Path("soil", 0.16f, P(x, -50f), P(x + 0.3f, -20f), P(x - 0.25f, 0f), P(x * 0.8f, 18f));
        for (int i = 0; i < 26; i++) k.Disc(-28f + i * 17 % 58, -28f + i * 23 % 57, 0.8f + i % 4 * 0.5f, 0.5f + i % 3 * 0.3f, i % 2 == 0 ? "tan" : "orange", 0.008f + i * 0.0001f, 0.2f);

        // ------------------------------------------------ red rock: stacked blocks, each a bit smaller and turned, with pale bands
        void Mesa(float x, float z, float r, float height, int seed, bool solid = true)
        {
            string[] bands = { "leather", "leather", "orange", "leather", "red_dark", "orange" }; int layers = Mathf.Max(3, (int)(height / 2.2f)); float y = 0f;
            for (int l = 0; l < layers; l++)
            {
                float t = height / layers; const int n = 14; var lo = new Vector3[n]; var hi = new Vector3[n];
                // One rock face from foot to rim, steeper in the hard pale bands, and rubble widening the foot.
                Vector3 Rim(int i, int level) { float a = i * 6.2832f / n, up = level / (float)layers, bump = 1f + 0.10f * Mathf.Sin(i * 1.7f + seed) + 0.07f * Mathf.Sin(i * 3.1f + seed * 2.3f) + 0.025f * Mathf.Sin(level * 1.9f + i * 2.7f), wide = r * (0.80f + 0.30f * (1f - up) * (1f - up)) * bump; return V(x + Mathf.Sin(a) * wide, height * up, z + Mathf.Cos(a) * wide); }
                for (int i = 0; i < n; i++) { lo[i] = Rim(i, l); hi[i] = Rim(i, l + 1); }
                for (int i = 0; i < n; i++) { int j = (i + 1) % n; k.Face(bands[(l + seed) % 6], lo[j], hi[j], hi[i], lo[i]); k.Face(bands[(l + seed + 3) % 6], V(x, y + t, z), V(x, y + t, z), hi[i], hi[j]); } y += t;
            }
            if (solid) foreach (float a in new[] { 0f, 30f, 60f }) k.Collider(V(x, height / 2f, z), V(r * 1.5f, height, r * 1.5f), Q(a));
        }

        // ------------------------------------------------ buildings: plank walls, a false front with a cornice, and a porch
        void Boards(float x0, float z0, float x1, float z1, float height, string line)
        {
            for (float x = x0 + 0.6f; x < x1; x += 1.2f) { k.Box(V(x, height - 0.3f, z0 - 0.17f), V(0.07f, 0.6f, 0.05f), line); k.Box(V(x, height - 0.3f, z1 + 0.17f), V(0.07f, 0.6f, 0.05f), line); }
            foreach (float x in new[] { x0, x1 }) foreach (float z in new[] { z0, z1 }) k.Box(V(x, height / 2f, z), V(0.42f, height, 0.42f), line); k.Slab(x0 + 0.1f, z0 + 0.1f, x1 - 0.1f, z1 - 0.1f, height, 0.14f, "wood_dark");
        }
        // side is +1 when the street lies east of the wall, -1 when it lies west
        void Facade(float x, float z0, float z1, float from, float top, int side, string wall, string trim, string sign, float gap0 = 0f, float gap1 = 0f)
        {
            float cz = (z0 + z1) / 2f, w = z1 - z0, turn = side * 90f; k.Box(V(x, (from + top) / 2f, cz), V(0.3f, top - from, w + 0.3f), wall); k.Box(V(x + side * 0.12f, top + 0.12f, cz), V(0.7f, 0.26f, w + 0.8f), trim); k.Box(V(x, top + 0.75f, cz), V(0.3f, 1.1f, w * 0.5f), wall); k.Box(V(x + side * 0.1f, top + 1.36f, cz), V(0.6f, 0.2f, w * 0.56f), trim);
            for (float z = z0 + 0.5f; z < z1; z += 1.1f) k.Box(V(x + side * 0.24f, top - 0.24f, z), V(0.3f, 0.4f, 0.16f), trim); k.Put(sign, x + side * 0.2f, cz, turn, (from + top) / 2f + 0.15f, false);
            float px = x + side * 2.3f; k.Box(V(x + side * 1.2f, 3.08f, cz), V(2.7f, 0.12f, w + 0.4f), "wood_dark", Quaternion.Euler(0f, 0f, side * -7f)); k.Box(V(px, 2.86f, cz), V(0.18f, 0.2f, w + 0.3f), trim); k.Box(V(x + side * 1.25f, 0.03f, cz), V(2.5f, 0.05f, w + 0.4f), "wood");
            for (float z = z0; z < z1 + 0.2f; z += 0.6f) k.Box(V(x + side * 1.25f, 0.058f, z), V(2.5f, 0.012f, 0.05f), "wood_dark"); int posts = Mathf.Max(2, (int)(w / 3.2f)); for (int i = 0; i <= posts; i++) { float z = z0 + w * i / posts; k.Box(V(px, 1.42f, z), V(0.18f, 2.84f, 0.18f), trim, null, true); foreach (int s in new[] { -1, 1 }) k.Box(V(px, 2.56f, z + s * 0.24f), V(0.1f, 0.1f, 0.6f), trim, Quaternion.Euler(s * -45f, 0f, 0f)); if (i < posts && i % 2 == 0 && (z + w / posts < gap0 || z > gap1)) k.Box(V(px, 0.9f, z + w / posts / 2f), V(0.1f, 0.1f, w / posts), trim); }
        }
        const float h = 4f;

        // The saloon: long bar, piano, card tables and a kitchen full of tacos
        k.Wall(-20f, -8f, -8f, -8f, h, "maroon", "wood", false, PlaceKit.Window(1.4f, 3.4f, 1f, 2.6f), PlaceKit.Door(5f, 6.6f, 2.5f), PlaceKit.Window(8f, 10.6f, 1f, 2.6f)); k.Wall(-8f, -8f, -8f, 6f, h, "maroon", "wood", false, PlaceKit.Window(0.8f, 3.4f, 0.8f, 2.6f), PlaceKit.Door(5.8f, 8.2f, 2.7f), PlaceKit.Window(10.2f, 13f, 0.8f, 2.6f));
        k.Wall(-8f, 6f, -20f, 6f, h, "maroon", "wood", false, PlaceKit.Window(1.4f, 4f, 1f, 2.6f), PlaceKit.Door(8.4f, 10f, 2.4f)); k.Wall(-20f, 6f, -20f, -8f, h, "maroon", "wood", false, PlaceKit.Door(3f, 4.6f, 2.4f), PlaceKit.Window(8f, 10f, 1.2f, 2.6f)); k.Wall(-15.4f, 6f, -15.4f, -2.6f, 3.9f, "wood", "tan", false, PlaceKit.Door(1.4f, 3f, 2.4f), PlaceKit.Door(6.2f, 7.8f, 2.4f)); k.Wall(-15.4f, -2.6f, -20f, -2.6f, 3.9f, "wood", "tan", false);
        k.Tiles(-19.9f, -7.9f, -8.1f, 5.9f, 1f, "brown", "leather", 0.03f); k.Slab(-19.9f, -7.9f, -8.1f, 5.9f, 3.8f, 0.1f, "wood_dark"); Boards(-20f, -8f, -8f, 6f, h, "wood_dark"); Facade(-7.9f, -8f, 6f, 3.3f, 6.6f, 1, "maroon", "gold", "sign_saloon", -3f, 1f);
        k.Counter(-13.6f, 0.4f, 90f, 5.6f, 0.9f, 1.05f, "red_dark", "wood", false, taco, lemonade, taco); foreach (float z in new[] { -1.6f, 0.4f, 2.4f }) k.Put("stool", -12.2f, z + 0.9f, 90f); k.Put("saloon_piano", -10.4f, 5.4f, 180f); k.Put("stool", -10.4f, 4.3f); k.Table("table_plain", -11.6f, -5.8f, 0f, true, taco, lemonade); k.Put("cafe_table", -9.6f, -2.8f, 80f); k.LowShelf(-16.8f, -5.6f, 90f, lemonade, taco, can); k.Coats(-19.2f, -7.1f, 0f);
        k.Put("kitchen", -19.4f, 1.6f, 90f, 0f, true, 0.8f); k.Counter(-17.8f, -1.4f, 0f, 2.6f, 0.8f, 0.92f, "wood_dark", "steel", false, taco, taco); k.Put("barrel_red", -19.4f, 5.4f); k.Put("barrel_red", -18.5f, 5.5f); k.Put("barrel_red", -19f, 5.4f, 20f, 1.1f, false); k.Hide(-16.2f, -0.2f, 1.2f, 1.2f, false); k.Put("stock_bags", -16f, 0f, -90f, 0f, false, 0.7f); k.Camera(-8.4f, 3f, -7.6f, -50f);
        for (int i = 0; i < 3; i++) { k.Box(V(-11.6f, 3.4f, -5.4f + i * 4.4f), V(1.9f, 0.1f, 0.12f), "wood"); k.Box(V(-11.6f, 3.4f, -5.4f + i * 4.4f), V(0.12f, 0.1f, 1.9f), "wood"); k.Box(V(-11.6f, 3.6f, -5.4f + i * 4.4f), V(0.06f, 0.4f, 0.06f), "ink"); } k.Lamp(-11.6f, 3.7f, -4.6f, 5f, 9f, oil, false); k.Lamp(-11.4f, 3.7f, 2.4f, 5f, 9f, oil, false); k.Lamp(-17.8f, 3.6f, 2f, 5f, 8f, oil);

        // The jail: the sheriff's desk and two cells. One cell has a loose wall.
        k.Wall(-17f, -23f, -8f, -23f, h, "tile_a", "wood", false, PlaceKit.Window(1.4f, 2.8f, 1.5f, 2.6f), PlaceKit.Window(5.6f, 7.4f, 1f, 2.6f)); k.Wall(-8f, -23f, -8f, -14f, h, "tile_a", "wood", false, PlaceKit.Window(0.8f, 2.6f, 1f, 2.6f), PlaceKit.Door(3.8f, 5.6f, 2.6f), PlaceKit.Window(6.6f, 8.2f, 1f, 2.6f)); k.Wall(-8f, -14f, -17f, -14f, h, "tile_a", "wood", false, PlaceKit.Door(1.2f, 2.8f, 2.4f)); k.Wall(-17f, -14f, -17f, -23f, h, "tile_a", "wood", false, PlaceKit.Door(1.2f, 2.8f, 2.2f), PlaceKit.Window(6f, 7.2f, 1.6f, 2.5f));
        k.Tiles(-16.9f, -22.9f, -8.1f, -14.1f, 1f, "grey", "tile_b", 0.03f); k.Slab(-16.9f, -22.9f, -8.1f, -14.1f, 3.8f, 0.1f, "wood_dark"); Boards(-17f, -23f, -8f, -14f, h, "wood_dark"); Facade(-7.9f, -23f, -14f, 3.3f, 5.8f, 1, "tile_b", "wood_dark", "sign_jail", -20f, -16.4f);
        void Bars(float ax, float az, float bx, float bz) { Vector3 a = V(ax, 0f, az), b = V(bx, 0f, bz), d = b - a; float len = d.magnitude; for (int i = 0; i <= (int)(len / 0.24f); i++) k.Box(a + d * (i * 0.24f / len) + V(0f, 1.5f, 0f), V(0.05f, 3f, 0.05f), "charcoal"); foreach (float y in new[] { 0.3f, 1.6f, 2.9f }) k.Box((a + b) / 2f + V(0f, y, 0f), V(0.09f, 0.09f, len), "ink", Quaternion.LookRotation(d)); k.Collider((a + b) / 2f + V(0f, 1.5f, 0f), V(0.14f, 3f, len), Quaternion.LookRotation(d), 2); }
        Bars(-13f, -22.9f, -13f, -21f); Bars(-13f, -19.4f, -13f, -16.6f); Bars(-13f, -15.1f, -13f, -14.1f); Bars(-16.9f, -18.6f, -13f, -18.6f); k.Put("bed", -15.8f, -21.4f, 0f, 0f, true, 0.6f); k.Put("log_seat", -15.8f, -17.8f, 0f, 0f, true, 0.7f); k.Hide(-14f, -17.6f, 1.4f, 1.2f, false); k.Put("stock_crates", -14f, -17.7f, 0f, 0f, false, 0.6f);
        k.Stand("office_desk", -10.4f, -21f, 0f, 0.75f, 0.62f, 0.2f, false, 1f, cookies); k.Put("chair", -10.4f, -22.2f, 0f); k.Put("board_wanted", -9.4f, -14.16f, 180f, 2.1f, false, 0.6f); k.Put("board_wanted", -12f, -22.84f, 0f, 2.1f, false, 0.6f); k.Table("table_farm", -10.8f, -17.6f, 90f, true, taco, lemonade); k.Lamp(-10.6f, 3.6f, -18.4f, 5f, 8f, oil); k.Lamp(-15f, 3.6f, -18.6f, 3f, 6f, oil, false); k.Camera(-8.4f, 3f, -22.6f, -45f);

        // The general store
        k.Wall(8f, -21f, 19f, -21f, h, "teal", "cream", false, PlaceKit.Window(1.4f, 4f, 1f, 2.6f), PlaceKit.Window(7f, 9.6f, 1f, 2.6f)); k.Wall(19f, -21f, 19f, -8f, h, "teal", "cream", false, PlaceKit.Door(1.4f, 3f, 2.4f), PlaceKit.Window(6f, 8.4f, 1f, 2.6f)); k.Wall(19f, -8f, 8f, -8f, h, "teal", "cream", false, PlaceKit.Window(1f, 3.4f, 1f, 2.6f), PlaceKit.Door(5f, 6.8f, 2.4f)); k.Wall(8f, -8f, 8f, -21f, h, "teal", "cream", false, PlaceKit.Window(0.8f, 4f, 0.7f, 2.6f), PlaceKit.Door(5.4f, 7.4f, 2.6f), PlaceKit.Window(8.8f, 12f, 0.7f, 2.6f));
        k.Tiles(8.1f, -20.9f, 18.9f, -8.1f, 1f, "wood", "tan", 0.03f); k.Slab(8.1f, -20.9f, 18.9f, -8.1f, 3.8f, 0.1f, "wood_dark"); Boards(8f, -21f, 19f, -8f, h, "navy_dark"); Facade(7.9f, -21f, -8f, 3.3f, 6.2f, -1, "teal", "cream", "sign_general", -15.8f, -13f);
        k.Counter(16.4f, -11f, -90f, 4f, 0.9f, 1f, "wood_dark", "wood", false, cookies, honey); k.Put("bookshelf", 18.7f, -10f, -90f); k.LowShelf(11.6f, -17.4f, 90f, taco, honey, can); k.LowShelf(14.8f, -17.4f, 90f, lemonade, eggs, can); k.Table("table_farm", 11f, -10.4f, 90f, true, pie, taco); k.Put("stock_jars", 18.7f, -10f, -90f, 1.05f, false, 0.6f); k.Put("produce", 9f, -20.2f, 0f, 0f, true, 0.8f); k.Put("stock_bags", 18.4f, -15.4f, -90f, 0f, true, 0.8f); k.Coats(13.6f, -20.2f, 0f); k.Put("barrel_blue", 9f, -8.8f); k.Lamp(11.4f, 3.6f, -11.4f, 5f, 8f, oil); k.Lamp(13.4f, 3.6f, -17.4f, 5f, 8f, oil); k.Camera(18.6f, 3f, -20.6f, -30f);

        // The stable: a long barn with stalls, open at both ends
        k.Wall(8f, 1f, 20f, 1f, h, "red", "wood", false, PlaceKit.Window(1.4f, 3.4f, 1.2f, 2.4f), PlaceKit.Window(8.6f, 10.6f, 1.2f, 2.4f)); k.Wall(20f, 1f, 20f, 13f, h, "red", "wood", false, PlaceKit.Door(4.4f, 7.6f, 3f)); k.Wall(20f, 13f, 8f, 13f, h, "red", "wood", false, PlaceKit.Window(1.4f, 3.4f, 1.2f, 2.4f), PlaceKit.Window(8.6f, 10.6f, 1.2f, 2.4f)); k.Wall(8f, 13f, 8f, 1f, h, "red", "wood", false, PlaceKit.Door(4.2f, 7.8f, 3f));
        k.Ground(8.1f, 1.1f, 19.9f, 12.9f, "straw", 0.03f); k.Path("tan", 3.4f, P(8f, 7f), P(20f, 7f)); foreach (int s in new[] { -1, 1 }) { float z = 7f + s * 6.6f; k.Face("wood_dark", V(7.6f, 3.7f, z), V(7.6f, 7.2f, 7f), V(20.4f, 7.2f, 7f), V(20.4f, 3.7f, z)); k.Face("wood_dark", V(20.4f, 3.7f, z), V(20.4f, 7.2f, 7f), V(7.6f, 7.2f, 7f), V(7.6f, 3.7f, z)); }
        foreach (float x in new[] { 8f, 20f }) { k.Face("red", V(x, 3.9f, 0.8f), V(x, 7.1f, 7f), V(x, 3.9f, 13.2f)); k.Face("red", V(x, 3.9f, 13.2f), V(x, 7.1f, 7f), V(x, 3.9f, 0.8f)); } k.Slab(8.1f, 1.1f, 19.9f, 12.9f, 3.96f, 0.05f, "wood"); foreach (int s in new[] { -1, 1 }) { k.Box(V(7.8f, 5f, 7f), V(0.12f, 0.16f, 2.6f), "cream", Quaternion.Euler(s * 45f, 0f, 0f)); k.Box(V(7.8f, 1.5f, 7f + s * 2.9f), V(0.14f, 3f, 1.9f), "red_dark"); k.Box(V(7.7f, 1.5f, 7f + s * 2.9f), V(0.1f, 0.14f, 2.9f), "cream", Quaternion.Euler(s * 58f, 0f, 0f)); } k.Box(V(7.8f, 5f, 7f), V(0.08f, 1.5f, 1.5f), "ink");
        foreach (float x in new[] { 11f, 14f, 17f }) foreach (int s in new[] { -1, 1 }) { k.Box(V(x, 0.7f, 7f + s * 4.4f), V(0.14f, 1.4f, 3f), "wood_dark", null, true); k.Box(V(x, 1.9f, 7f + s * 2.9f), V(0.24f, 3.8f, 0.24f), "wood_dark", null, true); } k.Put("horse", 9.5f, 2.9f, 10f); k.Put("horse_grey", 15.5f, 2.9f, -6f); k.Put("horse", 18.4f, 11f, 176f); k.Put("horse_grey", 9.5f, 11f, 186f); k.Put("hay", 12.5f, 2.1f, 0f); k.Put("hay", 12.5f, 2.1f, 20f, 0.8f, false, 0.8f); k.Hide(12.5f, 3.9f, 1.9f, 1.4f, false); k.Hide(15.5f, 11.4f, 2.2f, 1.8f, false); k.Put("hay", 15.5f, 12.2f, 0f); k.Put("hay", 15.2f, 11.2f, 80f, 0f, false, 0.8f);
        k.Table("table_farm", 12.5f, 11.4f, 180f, false, eggs, taco); k.Table("table_farm", 18.6f, 2.6f, 0f, false, eggs, honey); k.Lamp(11.5f, 3.7f, 7f, 5f, 9f, oil); k.Lamp(17f, 3.7f, 7f, 5f, 9f, oil); for (int i = 0; i < 4; i++) k.Put("chicken", 21.6f + i % 2 * 1.1f, 11f + i * 0.9f, i * 80f, 0f, false);

        // ------------------------------------------------ the mine: a tunnel under the mesa, bending from the street to the railway
        Mesa(-9.6f, 25.4f, 7.6f, 13f, 1); Mesa(12f, 33.4f, 8.4f, 15f, 3); Mesa(0f, 36.6f, 8f, 17f, 5); Mesa(-21f, 27f, 6.4f, 9f, 2); Mesa(25.6f, 34.4f, 5.6f, 8f, 4); Mesa(12.4f, 19.6f, 4.6f, 8f, 2, false);
        void Rock(float x0, float z0, float x1, float z1) => k.Box(V((x0 + x1) / 2f, 2.2f, (z0 + z1) / 2f), V(x1 - x0, 4.4f, z1 - z0), "leather", null, true);
        Rock(-4.6f, 17f, -2.6f, 28.4f); Rock(-4.6f, 28.4f, 20f, 30f); Rock(2.6f, 17f, 19.4f, 17.8f); Rock(2.6f, 17.8f, 8f, 21.6f); Rock(8f, 17.8f, 9f, 18.8f); Rock(15f, 17.8f, 19.4f, 21.6f); k.Box(V(7.7f, 4.7f, 23.4f), V(24.6f, 0.7f, 13.2f), "red_dark", null, true); k.Box(V(7f, 6f, 23.6f), V(20f, 2.2f, 10f), "leather", Q(4f)); k.Box(V(6f, 7.6f, 24.4f), V(15f, 1.6f, 7f), "orange", Q(-6f)); k.Box(V(5f, 9f, 25f), V(10f, 1.6f, 5f), "red_dark", Q(8f));
        k.Ground(-2.6f, 16.6f, 20.4f, 28.4f, "brown", 0.02f); void Prop(float x, float z, float turn) { Quaternion q = Q(turn); foreach (int s in new[] { -1, 1 }) k.Box(V(x, 1.9f, z) + q * V(s * 2.35f, 0f, 0f), V(0.4f, 3.8f, 0.4f), "wood", q, true); k.Box(V(x, 3.75f, z), V(5.5f, 0.45f, 0.45f), "wood_dark", q); }
        Prop(0f, 16.8f, 0f); Prop(0f, 20.6f, 0f); Prop(7.2f, 25f, 90f); foreach (int s in new[] { -1, 1 }) { k.Box(V(19.8f, 1.9f, 25f + s * 3.1f), V(0.45f, 3.8f, 0.45f), "wood", null, true); } k.Box(V(19.8f, 3.8f, 25f), V(0.5f, 0.5f, 7f), "wood_dark"); k.Put("sign_mine", 0f, 16.5f, 180f, 4.5f, false); k.Put("sign_mine", 20.2f, 25f, 90f, 4.5f, false);
        foreach (int s in new[] { -1, 1 }) { k.Box(V(0f + s * 0.5f, 0.06f, 20.6f), V(0.08f, 0.08f, 9f), "steel"); k.Box(V(11.4f, 0.06f, 25.6f + s * 0.5f), V(17f, 0.08f, 0.08f), "steel"); } for (int i = 0; i < 8; i++) k.Box(V(0f, 0.035f, 16.6f + i * 1.1f), V(1.6f, 0.04f, 0.26f), "wood_dark"); for (int i = 0; i < 15; i++) k.Box(V(3.4f + i * 1.15f, 0.035f, 25.6f), V(0.26f, 0.04f, 1.6f), "wood_dark");
        k.Put("mine_cart_old", 13f, 25.6f, 90f, -0.26f); k.Put("mine_cart_old", 4.6f, 14.6f, 30f, -0.26f); k.Hide(11.8f, 20.6f, 1.8f, 1.8f, true); k.Put("stock_crates", 11.7f, 20f, 0f, 0f, false, 0.8f); k.Put("barrel_red", 10.9f, 21.4f, 0f, 0f, false); k.Table("table_farm", 13.8f, 22.4f, -90f, true, can, taco); k.Table("table_plain", 2.4f, 27.4f, 180f, false, lemonade, taco); for (int i = 0; i < 9; i++) k.Box(V(-2.4f + i * 13 % 9 * 0.03f, 0.7f + i % 4 * 0.7f, 17.6f + i * 1.1f), V(0.5f, 0.3f, 0.4f), i % 2 == 0 ? "gold" : "teal", Quaternion.Euler(i * 40f, i * 70f, 20f));
        k.Lamp(0f, 3.5f, 23.6f, 5f, 9f, oil, false); k.Lamp(8.6f, 3.5f, 24.4f, 4f, 8f, oil, false); k.Lamp(16.4f, 3.5f, 25f, 4f, 8f, oil, false);

        // ------------------------------------------------ the railway with a halt, and the water tower
        for (int i = 0; i < 16; i++) k.Put("rails", 26.4f, -75f + i * 10f, 90f, -0.12f, false); k.Path("tile_a", 3f, P(26.4f, -90f), P(26.4f, 90f)); k.Put("water_tower_west", 23f, 16.4f, 90f, 0f, true, 0.85f);
        k.Box(V(22.6f, 0.03f, -13.4f), V(3f, 0.05f, 7f), "wood"); k.Put("bench", 21.6f, -14.4f, 90f); k.Table("table_farm", 21.6f, -11.4f, 90f, false, lemonade, pie); k.Slab(20.9f, -17f, 24.4f, -9.8f, 3f, 0.12f, "red_dark"); foreach (float z in new[] { -16.7f, -10.1f }) k.Box(V(24.1f, 1.5f, z), V(0.18f, 3f, 0.18f), "wood_dark", null, true); k.Put("sign_staff", 24.45f, -13.4f, 90f, 2.7f, false, 0.6f); k.Put("moving_boxes", 23.6f, -17.8f, 0f);

        // ------------------------------------------------ the street
        k.Put("covered_wagon", 3.4f, 3.2f, 8f); k.Put("covered_wagon", -24.6f, -17.4f, 175f); k.Table("stall_counter", -3f, 9.8f, 90f, true, taco, lemonade); k.Table("stall_counter", 2.4f, -7f, -90f, true, taco, taco); k.Put("umbrella_teal", 2.4f, -7f, 0f, 0f, false); k.Put("tent_mustard", -3f, 9.8f, 0f, 0f, false); foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) k.Collider(V(-3f + x * 1.45f, 1.2f, 9.8f + z * 1.45f), V(0.12f, 2.4f, 0.12f), Quaternion.identity);
        foreach (Vector3 t in new[] { V(-4.4f, -4.6f, 90f), V(-4.4f, 3.6f, 90f), V(4.6f, -18f, -90f) }) { foreach (int s in new[] { -1, 1 }) k.Box(V(t.x, 0.55f, t.y + s * 1.2f), V(0.14f, 1.1f, 0.14f), "wood_dark", null, true); k.Box(V(t.x, 0.95f, t.y), V(0.12f, 0.12f, 2.8f), "wood", null, true); k.Put(t.y > 0f ? "horse_grey" : "horse", t.x + (t.x < 0f ? 1.7f : -1.7f), t.y, t.x < 0f ? -90f : 90f); }
        void Barrels(float x, float z) { k.Hide(x, z, 1.7f, 1.7f, false); k.Put("barrel_red", x - 0.7f, z - 0.4f, 0f, 0f, false); k.Put("barrel_red", x + 0.6f, z - 0.7f, 0f, 0f, false); k.Put("crate", x + 0.5f, z + 0.6f, 15f, 0f, false, 0.9f); }
        Barrels(-4.2f, -12f); Barrels(4.4f, -0.8f); Barrels(-21.8f, -4f); Barrels(21.4f, -20.4f); Barrels(21.6f, 3f); k.Fort(-26f, 3.4f, 90f); k.Fort(4.9f, 11.4f, -90f);
        for (int i = 0; i < 3; i++) { k.Put("hay_round", -27f + i * 0.4f, 8f + i * 2.6f, 30f + i * 40f, 0f, true, 0.8f); } k.Hide(-25f, 9.4f, 1.8f, 2.6f, false); k.Hide(-10.4f, -11f, 2.2f, 1.7f, false); k.Put("hay", -10.4f, -11f, 0f, 0f, false); k.Put("hay", -10.4f, -11f, 15f, 0.8f, false, 0.7f); k.Put("log_seat", -5.2f, -26f, 30f); k.Put("campfire", -3.4f, -27.4f, 0f, 0f, false, 0.7f);
        foreach (Vector3 s in new[] { V(-4.9f, -9.4f, 0f), V(4.9f, -10f, 0f), V(5.4f, 14.6f, 0f), V(-5f, 14.4f, 0f) }) { k.Box(V(s.x, 1.5f, s.y), V(0.18f, 3f, 0.18f), "wood_dark", null, true); k.Box(V(s.x, 3f, s.y), V(0.36f, 0.5f, 0.36f), "gold"); k.Box(V(s.x, 3.3f, s.y), V(0.5f, 0.1f, 0.5f), "ink"); k.Lamp(s.x, 3.9f, s.y, 5f, 10f, oil, false); }

        // The corral, the privy and the little graveyard behind the town
        k.Fence(-21f, 11f, -11f, 11f); k.Fence(-21f, 11f, -21f, 18f); k.Fence(-11f, 11f, -11f, 18f); k.Put("horse", -17.4f, 14.6f, 70f); k.Put("horse_grey", -14f, 15.8f, 200f); k.Put("hay", -19.4f, 16.6f, 0f); k.Put("portaloo", -28f, -5f, 90f); k.Hide(-28.2f, -8f, 1.8f, 1.8f, true); k.Put("grass_tall", -28.2f, -8f, 0f, 0f, false, 1.5f); k.Put("bush", -28.4f, -8.4f, 0f, 0f, false);
        for (int i = 0; i < 6; i++) { float x = -28.4f + i % 3 * 2f, z = -26.8f + i / 3 * 2.6f; k.Box(V(x, 0.5f, z), V(0.8f, 1f, 0.2f), "tile_b", Quaternion.Euler(0f, i * 13f - 30f, i * 7 % 11 - 5f)); k.Collider(V(x, 0.5f, z), V(0.8f, 1f, 0.3f), Quaternion.identity); k.Disc(x, z - 0.9f, 0.5f, 0.8f, "soil", 0.02f, 0.1f); }
        k.Put("garden_barrow", 21.8f, -4.4f, 40f); k.Put("bicycle", 21f, 0f, 170f); k.Put("kitty_grey", -9.4f, 1.6f, 90f, 0f, false);
        foreach (Vector3 c in new[] { V(-28f, 0f, 1f), V(-22.4f, -27f, 1.1f), V(-28.6f, 18f, 1.2f), V(28.8f, -8f, 1f), V(29.2f, 8f, 0.9f), V(29f, 21f, 1.2f), V(7.6f, -26.6f, 1.15f), V(18f, -26f, 0.9f), V(14.4f, -3.4f, 0.9f), V(-23f, 20.6f, 0.8f), V(28.6f, -25f, 1.2f) }) k.Put("cactus", c.x, c.y, c.x * 31f, 0f, true, c.z);
        // The gate into town
        foreach (int s in new[] { -1, 1 }) k.Box(V(s * 6.2f, 2.7f, -24.2f), V(0.5f, 5.4f, 0.5f), "wood_dark", null, true); k.Box(V(0f, 5.2f, -24.2f), V(14f, 0.4f, 0.4f), "wood"); k.Box(V(0f, 4.4f, -24.2f), V(12.4f, 0.24f, 0.3f), "wood"); k.Put("board_wanted", 0f, -24.45f, 180f, 4.3f, false, 0.8f); k.Fence(-29.6f, -24.2f, -6.8f, -24.2f); k.Fence(6.8f, -24.2f, 24f, -24.2f);

        // ------------------------------------------------ the desert: buttes against the sunset
        for (int i = 0; i < 14; i++) { float a = i * 0.4488f + 0.2f, d = 92f + i * 7 % 5 * 9f; Mesa(Mathf.Sin(a) * d, Mathf.Cos(a) * d, 9f + i * 3 % 4 * 4f, 16f + i * 5 % 7 * 4f, i, false); } for (int i = 0; i < 8; i++) k.Hill(Mathf.Sin(i * 0.785f) * 74f, Mathf.Cos(i * 0.785f) * 74f, 22f, 5f + i % 3 * 2f, i % 2 == 0 ? "skin2" : "orange");
        k.Forest(26, 0f, 0f, 38f, 38f, -72f, 72f, "cactus", "cactus", "bush"); k.Wild(161, 34, -30f, -29f, 30f, 14f, "grass_tall"); k.Wild(162, 30, -64f, -64f, 64f, -32f, "grass_tall", "bush");
        k.Sky(new Rect(-34f, -34f, 68f, 68f), false, false, Weather.EKind.Sunny, Weather.EKind.Breezy, Weather.EKind.Fog, Weather.EKind.Storm);
        Getaway hand = k.Vehicle("handcar", 26.4f, 11f, 180f, new Vector3(0f, 3f, -3.6f), "Pump the handcar", "A handcar stands on the rails by the water tower. Pump!", 0f, 0f, 0f, false, 11f);
        End(k, "WesternTown", hand, k.Point("Checkout", 15.2f, -11f, 90f), k.Point("Exit", -1.4f, -28.6f, 0f), k.Bag(-10.4f, 1.1f, -21f), k.Area(0f, -14f, 5f, 16f), k.Area(0f, 1.6f, 3f, 6f), k.Area(-10.6f, 0f, 2f, 5f), k.Area(-24.4f, 0f, 2f, 20f), k.Area(13f, -14f, 6f, 1.4f), k.Area(14f, 7f, 9f, 2f), k.Area(-6.7f, -18.4f, 1.4f, 7f), k.Area(24.4f, -3f, 2.6f, 12f), k.Area(0f, 23.4f, 2f, 5f), k.Area(8f, 14.9f, 16f, 1f));
    }
}
