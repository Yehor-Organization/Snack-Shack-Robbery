using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- Station Zero, built like a snowflake, in the polar night
    public static void ArcticBase()
    {
        PlaceKit k = Begin("ArcticBase", -2f, -28.6f, 8f);
        Sky("ArcticBase", 34f, 160f, C(0.50f, 0.78f, 0.86f), 0.42f, C(0.17f, 0.27f, 0.34f), C(0.15f, 0.24f, 0.33f), C(0.13f, 0.19f, 0.28f), C(0.02f, 0.05f, 0.16f), C(0.10f, 0.44f, 0.36f), 1f, C(0.11f, 0.26f, 0.32f), 24f, 100f);
        k.Ground(-120f, -120f, 120f, 120f, "white");
        k.Bounds(-34f, -32f, 34f, 33f);
        Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        Vector2 P(float x, float z) => new Vector2(x, z);
        Color warm = C(1f, 0.80f, 0.52f), cold = C(0.78f, 0.92f, 1f), aurora = C(0.36f, 1f, 0.72f), grow = C(1f, 0.46f, 0.92f), alarm = C(1f, 0.34f, 0.26f);
        foreach (Vector3 m in new[] { V(-84f, 30f, 60f), V(-40f, 38f, 96f), V(20f, 44f, 104f), V(78f, 32f, 74f), V(96f, 26f, -20f), V(-98f, 24f, -10f) }) { k.Hill(m.x, m.z, m.y * 1.1f, m.y, "shirt_blue"); k.Hill(m.x + 14f, m.z - 9f, m.y * 0.8f, m.y * 0.6f, "white"); }

        // Everything in the station is placed from the middle outwards: d is the arm, v metres from the centre, u to the right when you look outwards
        Vector3 hub = V(0f, 0f, 4f);
        Vector3 At(float d, float u, float v, float y = 0f) => hub + Quaternion.Euler(0f, d, 0f) * V(u, y, v);
        void Wall(float d, float u0, float v0, float u1, float v1, float h, string outside, string inside, params PlaceKit.Gap[] gaps) { Vector3 a = At(d, u0, v0), b = At(d, u1, v1); k.Wall(a.x, a.z, b.x, b.z, h, outside, inside, true, gaps); }
        void Put(float d, string model, float u, float v, float turn = 0f, float y = 0f, bool solid = true, float scale = 1f) { Vector3 p = At(d, u, v); k.Put(model, p.x, p.z, d + turn, y, solid, scale); }
        void Bar(float d, float u, float v, float turn, float length, float height, string body, string top, bool both, params Item[] items) { Vector3 p = At(d, u, v); k.Counter(p.x, p.z, d + turn, length, 0.75f, height, body, top, both, items); }
        void Coat(float d, float u, float v, float turn) { Vector3 p = At(d, u, v); k.Coats(p.x, p.z, d + turn); }
        void Lamp(float d, float u, float v, float power, float range, Color color) { Vector3 p = At(d, u, v); k.Lamp(p.x, 2.95f, p.z, power, range, color, true, d); }
        void Eye(float d, float u, float v, float yaw) { Vector3 p = At(d, u, v); k.Camera(p.x, 2.7f, p.z, d + yaw); }
        void Beam(float d, float u, float v, float y, Vector3 size, string color, float roll = 0f) => k.Box(At(d, u, v, y), size, color, Quaternion.Euler(0f, d, 0f) * Quaternion.Euler(0f, 0f, roll));
        void Deck(string color, float y, bool up, params Vector3[] c) { if (!up) System.Array.Reverse(c); for (int i = 0; i < c.Length; i++) c[i].y = y; k.Face(color, c); }
        PlaceKit.Gap Door(float middle) => PlaceKit.Door(middle - 0.85f, middle + 0.85f, 2.3f);
        PlaceKit.Gap Port(float middle, float half = 0.6f) => PlaceKit.Window(middle - half, middle + half, 1.1f, 2.1f);

        // The hub: six sides, a door in every one of them
        const float r = 6.06f;
        Vector3 Corner(int i) => At(i * 60f + 30f, 0f, 7f);
        var ring = new Vector3[6]; for (int i = 0; i < 6; i++) ring[i] = Corner(i); Deck("steel", 0.02f, true, (Vector3[])ring.Clone()); Deck("white", 3.1f, false, (Vector3[])ring.Clone());
        for (int i = 0; i < 6; i++)
        {
            float d = i * 60f; Wall(d, 3.5f, r, -3.5f, r, 3.2f, "red", "cream", Door(3.5f)); Beam(d, 0f, r + 0.1f, 2.75f, V(7f, 0.35f, 0.12f), "white"); Beam(d, 0f, r - 0.5f, 3.4f, V(7.2f, 0.5f, 1.5f), "red_dark");
            Beam(d, 0f, 2.4f, 3.6f + i * 0.003f, V(6.2f, 0.7f, 5.4f), "red"); Vector3 c = Corner(i); k.Box(V(c.x, 1.6f, c.z), V(0.55f, 3.3f, 0.55f), "white", Quaternion.Euler(0f, d + 30f, 0f)); k.Face("teal", At(d + 30f, 0f, 5.2f, 0.035f), At(d + 90f, 0f, 5.2f, 0.035f), At(d + 90f, 0f, 4.9f, 0.035f), At(d + 30f, 0f, 4.9f, 0.035f));
        }
        k.Box(hub + V(0f, 4.4f, 0f), V(1.6f, 1.2f, 1.6f), "white"); k.Box(hub + V(0f, 7f, 0f), V(0.14f, 5f, 0.14f), "steel"); k.Lamp(hub.x, 9.8f, hub.z, 9f, 22f, alarm, false);
        // Mission control in the middle: a round desk with a globe nobody may touch
        for (int i = 0; i < 6; i++) if (i != 3) { float d = i * 60f + 30f; k.Box(At(d, 0f, 1.75f, 0.45f), V(1.7f, 0.9f, 0.7f), "white", Quaternion.Euler(0f, d, 0f), true); k.Box(At(d, 0f, 1.75f, 0.93f), V(1.85f, 0.07f, 0.8f), "teal", Quaternion.Euler(0f, d, 0f)); k.Box(At(d, 0f, 1.6f, 1.25f), V(0.8f, 0.5f, 0.06f), "ink", Quaternion.Euler(0f, d, 0f)); k.Box(At(d, 0f, 1.56f, 1.25f), V(0.7f, 0.4f, 0.02f), "teal", Quaternion.Euler(0f, d, 0f)); }
        k.Hide(hub.x, hub.z, 1.9f, 1.9f, false, 30f); Put(210f, "office_chair", 0f, 1.5f, 200f, 0f, false);
        k.Lamp(hub.x, 2.9f, hub.z, 9f, 11f, cold); Put(30f, "water_cooler", 0f, 5.9f, 180f); Put(90f, "plant", 0f, 5.9f, 180f); Put(270f, "cork_board", 0f, 6.1f, 180f, 1.7f, false, 0.6f); { Vector3 p = At(330f, 0f, 5.6f); k.Stand("pedestal", p.x, p.z, 150f, 0.96f, 0.62f, 0f, false, 1f, I("MoonCheese")); } Eye(150f, 0f, 5.8f, 180f);

        // Tubes: narrow, round, and no place to meet a guard
        void Tube(float d, float to, string color)
        {
            Wall(d, 1.25f, r, 1.25f, to, 2.6f, "white", "steel", Port((to - r) / 2f)); Wall(d, -1.25f, to, -1.25f, r, 2.6f, "white", "steel", Port((to - r) / 2f)); float m = (r + to) / 2f, l = to - r;
            Beam(d, 0f, m, 2.68f, V(1.7f, 0.14f, l), "white"); foreach (int s in new[] { -1, 1 }) Beam(d, s * 1.05f, m, 2.5f, V(0.75f, 0.14f, l), "white", -s * 38f); for (float v = r + 0.5f; v < to; v += 1.2f) { Beam(d, 0f, v, 2.74f, V(1.9f, 0.14f, 0.26f), color); foreach (int s in new[] { -1, 1 }) Beam(d, s * 1.36f, v, 1.25f, V(0.1f, 2.5f, 0.26f), color); }
            Deck("grey", 0.02f, true, At(d, -1.2f, r), At(d, -1.2f, to), At(d, 1.2f, to), At(d, 1.2f, r));
        }
        // Modules: long huts with cut corners. near, right, far and left are the holes in their walls
        void Module(float d, float w, float v0, float v1, string color, string light, string floorA, string floorB, PlaceKit.Gap[] near, PlaceKit.Gap[] right, PlaceKit.Gap[] far, PlaceKit.Gap[] left)
        {
            const float c = 1.3f; float m = (v0 + v1) / 2f, l = v1 - v0;
            Wall(d, -w + c, v0, w - c, v0, 3f, color, light, near); Wall(d, w - c, v0, w, v0 + c, 3f, "white", light); Wall(d, w, v0 + c, w, v1 - c, 3f, color, light, right); Wall(d, w, v1 - c, w - c, v1, 3f, "white", light);
            Wall(d, w - c, v1, -w + c, v1, 3f, color, light, far); Wall(d, -w + c, v1, -w, v1 - c, 3f, "white", light); Wall(d, -w, v1 - c, -w, v0 + c, 3f, color, light, left); Wall(d, -w, v0 + c, -w + c, v0, 3f, "white", light);
            Vector3[] Shape(float g) => new[] { At(d, -w + c, v0 - g), At(d, -w - g, v0 + c), At(d, -w - g, v1 - c), At(d, -w + c, v1 + g), At(d, w - c, v1 + g), At(d, w + g, v1 - c), At(d, w + g, v0 + c), At(d, w - c, v0 - g) };
            Deck(floorA, 0.02f, true, Shape(0f)); for (float v = v0 + c; v < v1 - 0.8f; v += 1.8f) Deck(floorB, 0.026f, true, At(d, -w + 0.1f, v), At(d, -w + 0.1f, v + 0.9f), At(d, w - 0.1f, v + 0.9f), At(d, w - 0.1f, v));
            Deck("white", 3.02f, false, Shape(0f)); Deck(color, 3.1f, true, Shape(0.3f)); Deck(color, 3.02f, false, Shape(0.3f)); Beam(d, 0f, m, 3.3f, V(w * 1.5f, 0.45f, l - 1.6f), color); Beam(d, 0f, m, 3.55f, V(w * 0.9f, 0.4f, l - 2.6f), "white"); Beam(d, w * 0.4f, m - l * 0.2f, 3.9f, V(0.9f, 0.8f, 0.9f), "steel");
            foreach (int s in new[] { -1, 1 }) for (float v = v0 + c + 0.2f; v < v1 - c; v += 2.6f) Beam(d, s * (w + 0.1f), v, 0.22f, V(0.16f, 0.44f, 1.2f), "white");
        }
        PlaceKit.Gap[] G(params PlaceKit.Gap[] g) => g;
        Item noodles = I("Noodles"), ice = I("IceCream");

        // South: the airlock, with every coat in the world
        Tube(180f, 10.2f, "red"); foreach (int s in new[] { -1, 1 }) { Beam(180f, s * 1.45f, 10.3f, 1.4f, V(0.4f, 2.8f, 0.5f), "red"); } Beam(180f, 0f, 10.3f, 2.86f, V(3.3f, 0.4f, 0.6f), "red"); Put(180f, "sign_zero", 0f, 10.62f, 0f, 3.1f, false, 0.72f); k.Lamp(0f, 2.3f, -4.2f, 6f, 8f, warm, false);

        // South-west: bunks and bathroom, mustard
        const float A = 240f; Tube(A, 10f, "mustard");
        Module(A, 4f, 10f, 23f, "mustard", "cream", "wood", "tan", G(Door(2.7f)), G(Port(2.4f), Port(7.6f)), G(Door(2.7f)), G(Port(2.6f), Port(8f)));
        Wall(A, -4f, 15.4f, 4f, 15.4f, 3f, "cream", "cream", Door(3.2f)); Wall(A, 0.7f, 15.4f, 0.7f, 20.4f, 3f, "cream", "shirt_blue", Door(3.4f));
        foreach (float v in new[] { 17.2f, 20f }) { Put(A, "bed", -3f, v, 90f, 0f, true, 0.85f); Put(A, "bed", 3f, v - 0.1f, -90f, 0f, true, 0.85f); } Put(A, "wardrobe", -2.2f, 22.3f, 180f); Coat(A, 2.2f, 22f, 180f); Coat(A, -2.7f, 14.6f, 180f); Put(A, "rug", 0f, 12.6f, 90f, 0.03f, false); Put(A, "sofa", -3.1f, 12.4f, 90f, 0f, true, 0.9f); Put(A, "tv", 3.3f, 12.4f, -90f, 0f, true, 0.8f); { Vector3 p = At(A, 2.6f, 14.5f); k.Table("table_plain", p.x, p.z, A + 180f, false, noodles, I("Radio")); }
        Put(A, "poster_banana", -3.86f, 18.6f, 90f, -0.3f, false, 0.85f); Put(A, "teddy", -3.2f, 18.6f, 60f, 0f, false, 1.4f); Lamp(A, 0f, 12.6f, 6f, 9f, warm); Lamp(A, -1.6f, 18.6f, 5f, 8f, warm);

        // South-east: the laboratory, teal, where the ice cream is studied very closely
        const float B = 120f; Tube(B, 10f, "teal");
        Module(B, 6f, 10f, 18f, "teal", "tile_a", "white", "tile_b", G(Door(4.7f)), G(Port(2.7f, 1.2f)), G(Port(1.8f), Door(4.7f), Port(7.4f)), G(Door(2.4f)));
        Bar(B, -2.4f, 14f, 0f, 3.6f, 0.95f, "white", "teal", true, ice, I("Can")); Bar(B, 3f, 12.4f, 0f, 2.8f, 0.95f, "white", "teal", true, I("Honey"), ice); Put(B, "vat", 4.4f, 16.4f, -90f, 0f, true, 0.6f); Put(B, "fridge_ice", -4.2f, 17.3f, 180f, 0f, true, 0.85f); Put(B, "copier", 5.2f, 13.5f, -90f); Coat(B, -4.6f, 11.8f, 45f); Put(B, "office_chair", 0.6f, 16.2f, 160f); { Vector3 p = At(B, 2.1f, 17.3f); k.Stand("office_desk", p.x, p.z, B + 180f, 0.75f, 0.62f, 0.2f, false, 1f, I("Laptop")); }
        Lamp(B, -2.6f, 14f, 7f, 9f, cold); Lamp(B, 3f, 14f, 7f, 9f, cold); Eye(B, 5.5f, 16.4f, 235f);

        // North-west: galley and mess, orange. The only warm noodles for nine hundred kilometres
        const float D = 300f; Tube(D, 10f, "orange");
        Module(D, 4.4f, 10f, 22.6f, "orange", "cream", "tile_b", "tan", G(Door(3.1f)), G(Door(2f), Port(7f, 1.2f)), G(Port(3.1f, 1.2f)), G(Port(3f, 1.2f), Door(8f)));
        Wall(D, -4.4f, 17.4f, 4.4f, 17.4f, 3f, "cream", "tile_a", Door(1.6f), new PlaceKit.Gap { From = 3.6f, To = 7.4f, Bottom = 1.1f, Top = 2.3f });
        { Vector3 p = At(D, 1.2f, 13.6f); k.Stand("banquet", p.x, p.z, D + 90f, 0.79f, 3.2f, 0.36f, true, 1.1f, noodles, I("Pie")); } foreach (float v in new[] { 12.6f, 14.6f }) { Put(D, "stool", -0.1f, v); Put(D, "chair_red", 2.7f, v, -90f); } Put(D, "jukebox", -3.7f, 13f, 90f, 0f, true, 0.85f); Put(D, "fridge_soda", 3f, 16.8f, 180f, 0f, true, 0.7f); Put(D, "kitchen", 1.6f, 21.9f, 180f); Bar(D, -0.6f, 19.5f, 0f, 2.6f, 0.92f, "orange", "cream", true, noodles, ice, I("Eggs")); Put(D, "fridge_home", 3.8f, 18.6f, -90f); Coat(D, -3.5f, 16.3f, 90f); Put(D, "crate", -3.4f, 21f, 20f); Put(D, "poster_chili", -4.26f, 15f, 90f, -0.5f, false, 0.7f);
        Lamp(D, 0f, 13.8f, 7f, 9f, warm); Lamp(D, 0f, 19.6f, 7f, 8f, warm); Eye(D, 3.9f, 17f, 215f);

        // North: the cold store, navy. Nobody needed a freezer, they just left the heating off
        Tube(0f, 11f, "navy"); Module(0f, 4.4f, 11f, 18f, "navy", "shirt_blue", "steel", "tile_b", G(Door(3.1f)), G(Door(2.2f)), G(Port(3.1f, 1f)), G(Port(2.2f, 1f)));
        k.Rack(-2.2f, 21.1f, 180f, ice, I("Fish"), noodles); k.Put("stock_crates", 2.4f, 21f, 180f, 0f, false); k.Put("ice_chest", -3.6f, 17.6f, 90f); k.Put("crate", 3.4f, 16.4f, 10f); k.Fort(-0.2f, 18.6f, 0f); k.Put("zoo_penguin", 2.6f, 20f, 160f, 0f, false); k.Lamp(0f, 2.95f, 18f, 6f, 9f, cold);

        // North-east: tomatoes under glass
        const float E = 60f, far = 16f; Tube(E, 10.2f, "leaf"); Vector3 dome = At(E, 0f, far); k.Put("ice_dome", dome.x, dome.z, E + 180f, 0f, false);
        Vector3 Glass(int row, float i) { float t = (i + 0.5f + row % 2 * 0.5f) * 30f + E + 180f, up = new[] { 0f, 0.42f, 0.84f, 1.24f }[row]; return dome + Quaternion.Euler(0f, t, 0f) * V(0f, 0.5f + 4.7f * Mathf.Sin(up), 5.48f * Mathf.Cos(up)); }
        for (int i = 0; i < 12; i++)
        {
            for (int row = 0; row < 3; row++) { int o = row % 2; if (row > 0 || i != 11) k.Face(null, Glass(row, i + 1), Glass(row + 1, i + o), Glass(row, i)); if (row > 0 || i < 10) k.Face(null, Glass(row + 1, i + 1), Glass(row + 1, i), Glass(row, i + 1 - o)); }
            k.Face(null, Glass(3, i + 1), dome + V(0f, 5.2f, 0f), Glass(3, i)); if (i == 11) continue;
            Vector3 a = Glass(0, i), b = Glass(0, i + 1), m = (a + b) / 2f; Quaternion q = Quaternion.LookRotation(V(m.x - dome.x, 0f, m.z - dome.z)); k.Collider(V(m.x, 0.25f, m.z), V(2.9f, 0.5f, 0.3f), q); k.Collider(V(m.x, 1.5f, m.z), V(2.9f, 2f, 0.3f), q, 2);
        }
        k.Disc(dome.x, dome.z, 5.3f, 5.3f, "soil", 0.016f, 0f); for (int i = 0; i < 6; i++) k.Path("steel", 1.2f, P(dome.x, dome.z), P(dome.x + Mathf.Sin((i * 60f + E) * Mathf.Deg2Rad) * 4.6f, dome.z + Mathf.Cos((i * 60f + E) * Mathf.Deg2Rad) * 4.6f));
        void Green(string model, float u, float v, float scale, bool solid = false) { Vector3 p = dome + Quaternion.Euler(0f, E, 0f) * V(u, 0f, v); k.Put(model, p.x, p.z, u * 50f, 0f, solid, scale); }
        { Vector3 p = dome + Quaternion.Euler(0f, E, 0f) * V(-2.3f, 0f, 1.6f); k.Table("table_farm", p.x, p.z, E + 70f, true, I("Banana"), noodles); p = dome + Quaternion.Euler(0f, E, 0f) * V(2.6f, 0f, 1.4f); k.Table("table_farm", p.x, p.z, E - 70f, false, ice, I("Pumpkin")); p = dome + Quaternion.Euler(0f, E, 0f) * V(0f, 0f, 3.6f); k.Hide(p.x, p.z, 3.4f, 1.6f, true, E); p = dome + Quaternion.Euler(0f, E, 0f) * V(-3.2f, 0f, -1.9f); k.Hide(p.x, p.z, 1.7f, 1.7f, true, E); }
        foreach (Vector3 g in new[] { V(-1.2f, 0.9f, 3.7f), V(0f, 1f, 3.9f), V(1.2f, 0.9f, 3.6f), V(-3.4f, 0.9f, -1.6f), V(-2.8f, 0.8f, -2.4f) }) Green("corn", g.x, g.z, g.y); Green("palm", 3.4f, -1.8f, 0.62f, true); Green("jun_fern", 2.2f, -3.2f, 0.7f); Green("jun_fern", 3.9f, -0.7f, 0.6f); Green("flowers", -4.4f, 0.4f, 0.8f); Green("grass_tall", 0.8f, 4.3f, 0.8f); k.Lamp(dome.x, 3.6f, dome.z, 14f, 11f, grow, false); k.Lamp(dome.x, 1.2f, dome.z, 4f, 7f, warm, false);

        // The crevasse. Two bridges, both watched
        Vector2[] crack = { P(-40f, -15f), P(-30f, -16.4f), P(-21f, -14.6f), P(-13f, -17.4f), P(-4f, -15.4f), P(5f, -17.6f), P(14f, -15.2f), P(23f, -17.4f), P(31f, -15f), P(40f, -16f) };
        k.Path("shirt_blue", 3.6f, crack); k.Path("denim", 2.5f, crack); k.Path("navy_dark", 1.5f, crack);
        void Bridge(float x, float z, float turn) { Quaternion q = Quaternion.Euler(0f, turn, 0f); for (int i = 0; i < 9; i++) k.Box(V(x, 0.05f, z) + q * V(0f, 0f, -2f + i * 0.5f), V(2.3f, 0.09f, 0.42f), i % 2 == 0 ? "wood" : "wood_dark", q); foreach (int s in new[] { -1, 1 }) { k.Box(V(x, 0.95f, z) + q * V(s * 1.2f, 0f, 0f), V(0.05f, 0.05f, 4.2f), "orange", q); foreach (int t in new[] { -1, 1 }) k.Box(V(x, 0.5f, z) + q * V(s * 1.2f, 0f, t * 2.05f), V(0.12f, 1.05f, 0.12f), "orange", q, true); } }
        Bridge(-17f, -16f, -20f); Bridge(9.4f, -16.4f, 18f);
        void Drop(float x0, float z0, float x1, float z1) { Vector3 a = V(x0, 0f, z0), d = V(x1 - x0, 0f, z1 - z0); k.Collider(a + d / 2f + Vector3.up, V(d.magnitude, 2f, 1.7f), Quaternion.LookRotation(V(-d.z, 0f, d.x)), 2); }
        Drop(-36f, -15.6f, -30f, -16.4f); Drop(-30f, -16.4f, -21f, -14.6f); Drop(-21f, -14.6f, -18.4f, -15.5f); Drop(-15.6f, -16.5f, -13f, -17.4f); Drop(-13f, -17.4f, -4f, -15.4f); Drop(-4f, -15.4f, 5f, -17.6f); Drop(5f, -17.6f, 8f, -16.8f); Drop(10.8f, -16f, 14f, -15.2f); Drop(14f, -15.2f, 23f, -17.4f); Drop(23f, -17.4f, 31f, -15f); Drop(31f, -15f, 36f, -15.6f);
        // Ice walls. The wind has carved them into corridors
        void Ice(params float[] xz) { for (int i = 0; i + 3 < xz.Length; i += 2) { Vector3 a = V(xz[i], 0f, xz[i + 1]), d = V(xz[i + 2], 0f, xz[i + 3]) - a; int n = Mathf.Max(1, Mathf.RoundToInt(d.magnitude / 3f)); float turn = Quaternion.LookRotation(V(-d.z, 0f, d.x)).eulerAngles.y; for (int j = 0; j < n; j++) { Vector3 p = a + d * ((j + 0.5f) / n); k.Put("ice_spire", p.x, p.z, turn + (j % 2) * 180f, 0f, false, 0.86f + (i + j) % 3 * 0.10f); } k.Collider(a + d / 2f + Vector3.up * 1.5f, V(d.magnitude, 3f, 1.2f), Quaternion.Euler(0f, turn, 0f)); } }
        Ice(-33f, -27f, -26f, -24f, -24f, -19.6f); Ice(-20f, -28f, -14f, -26.4f); Ice(-19.6f, -21.4f, -11f, -20.8f); Ice(6f, -21f, 14f, -20.6f); Ice(15f, -27.6f, 21f, -24.6f); Ice(26f, -22f, 32f, -20.6f); Ice(-25f, -11f, -32f, -8.6f); Ice(24f, -11.6f, 30.6f, -9.6f); Ice(-31f, 9f, -25.6f, 5.6f); Ice(-10f, 27f, -4f, 29.6f); Ice(8f, 26.6f, 14f, 25f); Ice(-30f, 28.6f, -23f, 30.6f); Ice(21.6f, 23.6f, 24f, 28.8f);

        // Igloos: hollow, dark, and the best beds in the house
        void Igloo(float x, float z, float turn, float scale = 1f)
        {
            Quaternion q = Quaternion.Euler(0f, turn, 0f); k.Put("ice_igloo", x, z, turn, 0f, false, scale); for (int i = 1; i < 10; i++) { Quaternion w = q * Quaternion.Euler(0f, i * 36f, 0f); k.Collider(V(x, 0.9f, z) + w * V(0f, 0f, 2.32f * scale), V(1.55f * scale, 1.8f, 0.3f), w); }
            foreach (int s in new[] { -1, 1 }) k.Collider(V(x, 0.7f, z) + q * V(s * 1f * scale, 0f, 2.8f * scale), V(0.28f, 1.4f, 1.3f * scale), q); k.Hide(x, z, 2.6f * scale, 2.6f * scale, true, turn);
        }
        Igloo(-7f, -23.6f, 160f); Igloo(25.6f, -4.4f, -60f); Igloo(-19.6f, 24.6f, 130f); Igloo(22.6f, -27.8f, -20f); { Vector3 p = V(25.6f, 0f, -4.4f) + Quaternion.Euler(0f, -60f, 0f) * V(0f, 0f, -1.35f); k.Counter(p.x, p.z, -60f, 1.5f, 0.6f, 0.7f, "white", "shirt_blue", false, ice); }

        // Radar, helicopter pad, fuel, and dog sleds without dogs
        k.Put("ice_radar", -27.6f, -2f, 40f, 0f, false); k.Collider(V(-27.6f, 1.6f, -2f), V(2.4f, 3.2f, 2.4f), Quaternion.Euler(0f, 40f, 0f)); k.Lamp(-27.6f, 7.4f, -2f, 8f, 13f, alarm, false);
        k.Disc(-25f, 15.6f, 4.6f, 4.6f, "charcoal", 0.012f, 0f); k.Disc(-25f, 15.6f, 4.2f, 4.2f, "mustard", 0.018f, 0f); k.Disc(-25f, 15.6f, 3.9f, 3.9f, "charcoal", 0.024f, 0f); foreach (int s in new[] { -1, 1 }) k.Ground(-25f + s * 1.1f - 0.25f, 13.8f, -25f + s * 1.1f + 0.25f, 17.4f, "white", 0.03f); k.Ground(-25.9f, 15.3f, -24.1f, 15.9f, "white", 0.03f); k.Put("pallet_boxes", -24.6f, 18.4f, 20f); k.Put("con_cone", -29.6f, 13f); k.Put("con_cone", -29.4f, 18.4f); k.Put("con_cone", -21f, 19.8f);
        k.Put("ski_sled", -11.6f, -11.6f, 100f); k.Put("container_orange", 12f, -12.4f, 14f); k.Put("container_teal", -12.4f, 25f, 60f); k.Put("barrel_red", 20.6f, 5f); k.Put("barrel_red", 21.4f, 5.4f); k.Put("barrel_blue", 20.9f, 4.2f); k.Put("pallet_boxes", 7.6f, 15.8f, 20f); k.Put("stock_crates", 7.2f, 22.6f, 0f, 0f, false); k.Put("tyres", 25f, 9.4f); k.Put("crate", 24.2f, 11.4f, 15f); k.Put("con_bricks", 25.6f, 13.6f, 80f); k.Put("ski_snowman", 3.4f, -8.6f, 200f); k.Put("moving_boxes", -2.6f, -8.4f, 20f); k.Put("forklift", 11.4f, 21.4f, 200f, 0f, true, 0.9f);
        foreach (Vector3 g in new[] { V(-1.6f, 60f, -20.6f), V(-0.4f, 20f, -21.4f), V(0.8f, 300f, -20.4f), V(-0.8f, 150f, -22.4f), V(29.6f, 200f, -24f), V(28.4f, 100f, -25f), V(30.2f, 260f, -25.6f), V(-28.4f, 100f, 2.6f) }) k.Put("zoo_penguin", g.x, g.z, g.y, 0f, false);
        // Research tent on the wrong side of the crack, with the bag the last scientist forgot
        k.Put("tent_camp", 30.4f, -29f, -50f); k.Put("office_desk", 27f, -28.6f, 200f); BagPickup bag = k.Bag(27f, 0.75f, -28.6f); k.Table("table_plain", 5f, -26f, 20f, true, I("Can"), noodles);

        // Drifts to crouch behind and floodlights to stay out of
        void Drift(float x, float z, float turn) { Quaternion q = Quaternion.Euler(0f, turn, 0f); for (int i = -1; i < 2; i++) k.Hill(x + (q * V(i * 1.2f, 0f, 0f)).x, z + (q * V(i * 1.2f, 0f, 0f)).z, 1.05f, i == 0 ? 1.25f : 1.05f, i == 0 ? "white" : "shirt_blue"); k.Collider(V(x, 0.5f, z), V(3.4f, 1f, 0.7f), q); k.Hide(x + (q * V(0f, 0f, -1.1f)).x, z + (q * V(0f, 0f, -1.1f)).z, 3f, 1.3f, false, turn); }
        Drift(2.6f, -13f, 10f); Drift(-20.4f, -11.6f, 160f); Drift(18.6f, -12.6f, 200f); Drift(-20f, 2.6f, 80f); Drift(-10.4f, 4.4f, 90f); Drift(9.8f, 5.6f, 270f); Drift(1.4f, 26.4f, 180f); Drift(27f, 2.6f, 60f); Drift(-29f, 24f, 20f); Drift(17.6f, 27.4f, 190f); Drift(12.6f, -24.6f, 20f);
        foreach (Vector3 l in new[] { V(-14.6f, 30f, -12.4f), V(6.4f, 200f, -12.6f), V(23f, 260f, -1f), V(-17.6f, 130f, 19.6f), V(6.6f, 200f, 24f) }) k.Streetlamp(l.x, l.z, l.y, l.x > 10f ? cold : aurora, 16f); k.Lamp(-26f, 4.6f, -26f, 9f, 14f, aurora, false); k.Lamp(18f, 4.6f, -22f, 9f, 14f, aurora, false);
        k.Camera(-14f, 3.6f, -12.8f, 200f); k.Camera(6.8f, 3.6f, -13f, 160f); k.Box(V(-14f, 1.8f, -12.6f), V(0.14f, 3.6f, 0.14f), "steel", null, true); k.Box(V(6.8f, 1.8f, -12.8f), V(0.14f, 3.6f, 0.14f), "steel", null, true);
        // Snowcat shelter, open at both ends
        foreach (int s in new[] { -1, 1 }) { k.Box(V(29.5f + s * 2.4f, 1.9f, 9f), V(0.18f, 3.8f, 6.4f), "maroon", null, true); k.Box(V(29.5f + s * 1.3f, 4.1f, 9f), V(2.9f, 0.16f, 6.8f), "red_dark", Quaternion.Euler(0f, 0f, -s * 16f)); } k.Lamp(29.5f, 3.6f, 9f, 8f, 9f, warm, false); k.Path("shirt_blue", 0.7f, P(28.7f, 12f), P(28.6f, 24f), P(29f, 60f)); k.Path("shirt_blue", 0.7f, P(30.3f, 12f), P(30.2f, 24f), P(30.6f, 60f));

        for (int i = 0; i < 26; i++) { float a = i * 13.85f * Mathf.Deg2Rad, away = 41f + i % 4 * 5f; if (Mathf.Abs(Mathf.Sin(a) * away - 29.5f) > 8f || Mathf.Cos(a) < 0f) k.Put("ice_spire", Mathf.Sin(a) * away, Mathf.Cos(a) * away, i * 13.85f, 0f, false, 1.6f + i % 3 * 0.7f); }
        k.Sky(new Rect(-38f, -36f, 76f, 74f), true, false, Weather.EKind.Snow, Weather.EKind.Snow, Weather.EKind.Snow, Weather.EKind.Fog, Weather.EKind.Breezy);
        Getaway cat = k.Vehicle("ice_snowcat", 29.5f, 9f, 0f, V(0f, 3.4f, -6.6f), "Drive the snowcat", "Take the snowcat in the red shelter, east of the greenhouse.", 0f, 0f, 0f, false, 12f);
        Area[] rooms = { k.Area(0f, 4f, 9f, 9f), k.Area(At(A, 0f, 12.8f).x, At(A, 0f, 12.8f).z, 4f, 4f), k.Area(At(A, -1f, 18.6f).x, At(A, -1f, 18.6f).z, 3f, 3f), k.Area(At(B, 0f, 15.2f).x, At(B, 0f, 15.2f).z, 6f, 6f), k.Area(At(D, -1.6f, 14f).x, At(D, -1.6f, 14f).z, 4f, 4f), k.Area(At(D, -1f, 18.4f).x, At(D, -1f, 18.4f).z, 3f, 2.6f), k.Area(1.6f, 18.4f, 4f, 3f), k.Area(dome.x, dome.z, 6f, 6f), k.Area(0f, -10.6f, 24f, 4f), k.Area(-22f, 14f, 8f, 12f), k.Area(24f, 6f, 5f, 12f), k.Area(0f, -24f, 14f, 8f) };
        End(k, "ArcticBase", cat, k.Point("Checkout", 0f, 0f, 0f), k.Point("Exit", 0f, -28f, 0f), bag, rooms);
    }
}
