using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- the aquarium: a round shark tank with a glass tunnel right through it
    public static void Aquarium()
    {
        PlaceKit k = Begin("Aquarium", -7f, -26.6f, 30f);
        Sky("Aquarium", 16f, 250f, C(0.66f, 0.66f, 0.94f), 0.55f, C(0.21f, 0.27f, 0.42f), C(0.17f, 0.24f, 0.36f), C(0.10f, 0.15f, 0.23f), C(0.08f, 0.12f, 0.32f), C(0.44f, 0.38f, 0.58f), 0.35f, C(0.24f, 0.27f, 0.42f), 45f, 160f);
        Color deep = C(0.26f, 0.62f, 1f), aqua = C(0.36f, 0.90f, 0.94f), pink = C(1f, 0.44f, 0.78f), violet = C(0.66f, 0.48f, 1f), warm = C(1f, 0.84f, 0.62f), cold = C(0.84f, 0.94f, 1f);
        k.Ground(-170f, -170f, 170f, 25f, "grass"); k.Ground(-170f, 25f, 170f, 170f, "navy", -0.5f); k.Bounds(-33f, -29.5f, 33f, 30f); k.Road(-170f, 170f, -33.5f, 7f); k.Tiles(-33f, -29.6f, 33f, -21f, 1.5f, "tile_a", "steel", 0.012f); k.Tiles(-33f, 20.6f, 33f, 25f, 1.5f, "grey", "steel", 0.012f);
        k.Box(new Vector3(0f, -0.5f, 25f), new Vector3(340f, 1.1f, 0.3f), "charcoal"); k.Collider(new Vector3(-15.6f, 1f, 25.3f), new Vector3(35f, 4f, 0.4f), Quaternion.identity, 2); k.Collider(new Vector3(20.4f, 1f, 25.3f), new Vector3(26f, 4f, 0.4f), Quaternion.identity, 2);

        Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        Vector2 Mid(Vector2[] p) { var c = new Vector2(0f, 0f); foreach (Vector2 a in p) c += a / p.Length; return c; }
        // Floor, ceiling and a pointed roof for a room of any shape. The corners go round against the clock.
        void Shell(Vector2[] p, float ceiling, float rise, string floor, string inside, string roof)
        {
            Vector2 c = Mid(p);
            for (int i = 0; i < p.Length; i++)
            {
                Vector2 a = p[i], b = p[(i + 1) % p.Length], ao = a + (a - c).normalized * 0.5f, bo = b + (b - c).normalized * 0.5f;
                if (floor != null) k.Face(floor, V(c.x, 0.022f, c.y), V(b.x, 0.022f, b.y), V(a.x, 0.022f, a.y)); k.Face(inside, V(c.x, ceiling, c.y), V(a.x, ceiling, a.y), V(b.x, ceiling, b.y));
                k.Face(roof, V(ao.x, ceiling + 0.35f, ao.y), V(c.x, ceiling + 0.35f + rise, c.y), V(bo.x, ceiling + 0.35f, bo.y)); k.Face("charcoal", V(ao.x, ceiling, ao.y), V(ao.x, ceiling + 0.35f, ao.y), V(bo.x, ceiling + 0.35f, bo.y), V(bo.x, ceiling, bo.y));
            }
            k.NoGrass(c.x - 8f, c.y - 6f, c.x + 8f, c.y + 6f);
        }
        void Walls(float height, string outside, string inside, params float[] p) { for (int i = 0; i + 3 < p.Length; i += 2) k.Wall(p[i], p[i + 1], p[i + 2], p[i + 3], height, outside, inside, false); }

        // ---- the round hall. Three wide openings, a staff door at the back, and little tanks in the walls between them
        const float apothem = 11.2f, high = 4.7f; float R = apothem / Mathf.Cos(15f * Mathf.Deg2Rad), side = 2f * apothem * Mathf.Tan(15f * Mathf.Deg2Rad);
        Vector2 Ring(float degrees, float r) => new Vector2(Mathf.Cos(degrees * Mathf.Deg2Rad) * r, Mathf.Sin(degrees * Mathf.Deg2Rad) * r);
        var ring = new Vector2[12]; for (int i = 0; i < 12; i++) ring[i] = Ring(i * 30f - 15f, R);
        for (int i = 0; i < 12; i++)
        {
            Vector2 a = ring[i], b = ring[(i + 1) % 12]; bool open = i == 0 || i == 6 || i == 9;
            k.Wall(a.x, a.y, b.x, b.y, high + 0.2f, i > 0 && i < 6 ? "grey" : "navy", "navy_dark", false, open ? new[] { PlaceKit.Door(0.7f, side - 0.7f, 3f) } : i == 3 ? new[] { PlaceKit.Door(side / 2f - 0.9f, side / 2f + 0.9f, 2.5f) } : new PlaceKit.Gap[0]);
            if (!open && i != 3) { Vector2 p = Ring(i * 30f, apothem - 0.5f); AquariumTank(k, p.x, p.y, 270f - i * 30f, 2.6f, i); }
        }
        Shell(ring, high, 3.4f, "navy_dark", "navy", "teal"); for (int i = 0; i < 12; i++) { Vector2 a = Ring(i * 30f, 9f); k.Disc(a.x, a.y, 0.34f, 0.34f, i % 2 == 0 ? "teal" : "iris_blue", 0.03f, 0f); }

        // ---- the shark tank: two halves with the tunnel between them
        const float half = 1.7f, tank = 7f; float from = Mathf.Asin(half / tank) * Mathf.Rad2Deg;
        foreach (int s in new[] { -1, 1 })
        {
            const int n = 8; Vector2 At(int i) { float a = Mathf.Lerp(from, 180f - from, i / (float)n) * Mathf.Deg2Rad; return new Vector2(s * Mathf.Sin(a) * tank, Mathf.Cos(a) * tank); }
            void Pane(Vector2 a, Vector2 b)
            {
                Vector2 m = (a + b) / 2f; float length = (b - a).magnitude; Quaternion q = Quaternion.LookRotation(new Vector3(b.x - a.x, 0f, b.y - a.y));
                k.Box(V(m.x, 0.28f, m.y), new Vector3(0.36f, 0.56f, length + 0.14f), "teal", q); k.Box(V(m.x, 0.58f, m.y), new Vector3(0.44f, 0.08f, length + 0.18f), "steel", q); k.Box(V(m.x, 2.6f, m.y), new Vector3(0.05f, 4f, length), null, q); k.Box(V(m.x, 4.5f, m.y), new Vector3(0.36f, 0.4f, length + 0.14f), "teal", q); k.Box(V(a.x, 2.4f, a.y), new Vector3(0.14f, 4.6f, 0.14f), "steel", q);
                k.Collider(V(m.x, 2.3f, m.y), new Vector3(0.36f, 4.6f, length + 0.1f), q, 2);
            }
            for (int i = 0; i < n; i++) { Vector2 a = At(i), b = At(i + 1); Pane(a, b); Vector3 c = V(s * 4f, 0.4f, 0f), u = V(a.x, 0.4f, a.y), w = V(b.x, 0.4f, b.y); k.Face("tan", c, s > 0 ? u : w, s > 0 ? w : u); }
            Pane(At(n), At(0)); k.Face("tan", V(s * 4f, 0.4f, 0f), s > 0 ? V(half, 0.4f, -6.8f) : V(-half, 0.4f, 6.8f), s > 0 ? V(half, 0.4f, 6.8f) : V(-half, 0.4f, -6.8f));
            k.Put("reef", s * 4.2f, 2.2f, s * 70f, 0.35f, false, 1.1f); k.Put("reef", s * 3.4f, -3.2f, s * 200f, 0.35f, false, 0.9f); k.Put("reef", s * 5.4f, -0.8f, s * 130f + 40f, 0.3f, false, 0.7f);
            for (int i = 0; i < 9; i++) k.Put("fish", s * (2.6f + i * 1.3f % 3.4f), -4.4f + i * 2.9f % 8.6f, i * 40f + s * 60f, 1.0f + i * 0.77f % 2.8f, false, 1f + i % 3 * 0.35f);
            k.Lamp(s * 4f, 4.9f, 1f, 11f, 10f, deep, false); k.Lamp(s * 4.2f, 2.0f, -3.4f, 4f, 7f, aqua, false);
        }
        k.Put("aqua_shark", 4.2f, 0.6f, 18f, 1.7f, false); k.Put("aqua_shark", 3.7f, -3.0f, 160f, 2.7f, false, 0.8f); k.Put("aqua_shark", -4.2f, -0.8f, 196f, 1.5f, false, 1.05f); k.Put("aqua_shark", -3.9f, 3.0f, -24f, 2.9f, false, 0.75f); k.Put("aqua_shark", 0f, 0.4f, 90f, 2.85f, false, 0.95f);
        k.Put("treasure_chest", 5.4f, 1.2f, -70f, 0.35f, false, 0.7f); k.Put("bell_buoy", -5.4f, 1.4f, 30f, 0.3f, false, 0.45f);
        // The tunnel's glass roof, with ribs. One shark is swimming over it.
        for (int i = 0; i < 7; i++) { float z = -6.3f + i * 2.1f; foreach (int s in new[] { -1, 1 }) { k.Box(V(s * 1.52f, 1.2f, z), new Vector3(0.12f, 2.4f, 0.16f), "steel"); k.Box(V(s * 0.8f, 2.56f, z), new Vector3(1.6f, 0.12f, 0.16f), "steel", Quaternion.Euler(0f, 0f, -s * 14f)); } }
        foreach (int s in new[] { -1, 1 }) k.Box(V(s * 0.8f, 2.615f, 0f), new Vector3(1.66f, 0.04f, 12.9f), null, Quaternion.Euler(0f, 0f, -s * 14f)); k.Ground(-1.5f, -6.9f, 1.5f, 6.9f, "teal", 0.03f); k.Ground(-1.2f, -6.9f, 1.2f, 6.9f, "navy", 0.034f);
        foreach (int s in new[] { -1, 1 }) { Vector2 l = Ring(s * 60f, 9.2f); k.Lamp(l.x, 4.2f, l.y, 4f, 9f, aqua, false); k.Lamp(-l.x, 4.2f, l.y, 4f, 9f, deep, false); }
        foreach (float a in new[] { 45f, 195f, 255f, 320f }) { Vector2 p = Ring(a, 7.95f); k.Put("bench", p.x, p.y, 90f - a); } foreach (float a in new[] { 28f, 152f, 207f, 333f }) { Vector2 p = Ring(a, 9.9f); AquariumKelp(k, p.x, p.y, 90f - a); }
        Vector2 cart = Ring(118f, 9.8f); k.Table("stall_counter", cart.x, cart.y, 152f, false, I("Sushi"), I("Teddy")); k.Camera(3.2f, 4.1f, 10.6f, 200f);

        // ---- entrance hall and tickets
        Vector2[] foyer = { new Vector2(-6f, -23f), new Vector2(6f, -23f), new Vector2(6f, -14f), new Vector2(3f, -11.2f), new Vector2(-3f, -11.2f), new Vector2(-6f, -14f) }; Shell(foyer, 3.6f, 1.2f, "steel", "white", "teal");
        k.Wall(-6f, -23f, 6f, -23f, 4f, "white", "shirt_blue", false, PlaceKit.Window(0.5f, 3.6f, 0.4f, 3f), PlaceKit.Door(4.6f, 7.4f, 2.9f), PlaceKit.Window(8.4f, 11.5f, 0.4f, 3f)); k.Wall(6f, -23f, 6f, -14f, 4f, "wall", "shirt_blue", false, PlaceKit.Door(4.6f, 6.8f, 2.6f)); k.Wall(-6f, -14f, -6f, -23f, 4f, "wall", "shirt_blue", false, PlaceKit.Door(2.2f, 4.4f, 2.6f)); Walls(4f, "navy", "shirt_blue", 6f, -14f, 3f, -11.2f); Walls(4f, "navy", "shirt_blue", -3f, -11.2f, -6f, -14f);
        k.Put("sign_aqua", 0f, -23.2f, 180f, 3.9f, false); k.Put("desk", 3.6f, -19.8f, -90f); k.Put("rope_post", -1.8f, -19.6f, 90f); k.Put("rope_post", 1.6f, -16.4f, 90f); k.Put("aqua_shark", 0f, -16.6f, 200f, 2.25f, false, 0.8f); k.Box(V(0f, 3.5f, -16.6f), new Vector3(0.03f, 0.6f, 0.03f), "ink"); k.Put("bin", 5.4f, -22.3f); k.Put("plant", -5.2f, -22.2f); k.Put("plant", 5.1f, -14.6f); k.Put("board_camera", -4.55f, -12.7f, 137f, 2.2f, false, 0.5f); k.Coats(-4.6f, -15f, 0f); k.Lamp(0f, 3.4f, -20f, 5f, 9f, cold); k.Lamp(0f, 3.4f, -14f, 3f, 7f, aqua, false);

        // ---- gift shop, with a door to the whale
        Shell(new[] { new Vector2(6f, -23f), new Vector2(18f, -23f), new Vector2(18f, -12f), new Vector2(6f, -12f) }, 3.4f, 1f, "cream", "white", "red"); k.Wall(6f, -23f, 18f, -23f, 3.6f, "white", "mustard", false, PlaceKit.Window(1f, 5f, 0.5f, 2.8f), PlaceKit.Window(6.4f, 10.8f, 0.5f, 2.8f)); k.Wall(18f, -23f, 18f, -12f, 3.6f, "white", "mustard", false, PlaceKit.Door(6.8f, 8.6f, 2.5f)); k.Wall(18f, -12f, 6f, -12f, 3.6f, "navy", "mustard", false, PlaceKit.Door(1f, 3.2f, 2.6f));
        k.LowShelf(9.6f, -19.6f, 65f, I("Teddy"), I("Candy"), I("Soda")); k.LowShelf(13.4f, -20.2f, 100f, I("Teddy"), I("ToyRobot"), I("Teddy")); k.Counter(8f, -13.6f, 180f, 3f, 0.9f, 1f, "teal", "white", false, I("Candy"), I("Teddy")); k.Coats(16.6f, -21.6f, 90f); k.Coats(16.9f, -13.2f, 90f); k.Put("teddy", 11.6f, -13.4f, 160f, 0f, false, 4.2f); k.Collider(V(11.6f, 0.8f, -13.4f), new Vector3(1.3f, 1.6f, 1.3f), Quaternion.identity); k.Put("balloons", 7f, -22f); k.Put("poster_yum", 6.18f, -21f, 90f, -0.6f, false, 0.9f); k.Put("rug", 11.6f, -17f, 0f, 0.01f, false); k.Lamp(9.6f, 3.2f, -17.6f, 5f, 8f, warm); k.Lamp(14.8f, 3.2f, -17f, 5f, 8f, warm);

        // ---- the sushi cafe. Best not to think about where the fish comes from.
        Shell(new[] { new Vector2(-18f, -23f), new Vector2(-6f, -23f), new Vector2(-6f, -12f), new Vector2(-18f, -12f) }, 3.4f, 1f, "tan", "white", "red"); k.Wall(-18f, -23f, -6f, -23f, 3.6f, "white", "wood", false, PlaceKit.Window(1f, 5f, 0.5f, 2.8f), PlaceKit.Window(6.4f, 10.8f, 0.5f, 2.8f)); k.Wall(-6f, -12f, -18f, -12f, 3.6f, "navy", "wood", false, PlaceKit.Door(7.2f, 9.2f, 2.6f)); k.Wall(-18f, -12f, -18f, -23f, 3.6f, "white", "wood", false, PlaceKit.Door(5.2f, 7f, 2.5f));
        k.Stand("conveyor", -11.6f, -17.6f, 0f, 0.9f, 3.6f, 0.15f, true, 1.2f, I("Sushi"), I("Soda"), I("Sushi")); foreach (float x in new[] { -13.8f, -9.4f }) k.Box(V(x, 0.45f, -17.6f), new Vector3(0.4f, 0.94f, 1.2f), "red", null, true); k.Counter(-9.6f, -13.4f, 180f, 2.6f, 0.8f, 1f, "wood_dark", "wood", false, I("Sushi"), I("Noodles")); k.Put("fridge_soda", -16.4f, -12.7f, 180f, 0f, true, 0.9f); k.Put("booth", -15.6f, -21.2f, 90f, 0f, true, 0.95f); k.Put("booth", -9f, -21.4f, 90f, 0f, true, 0.95f); k.Put("fish", -11.6f, -17.6f, 90f, 2.2f, false, 4f); k.Box(V(-11.6f, 3.2f, -17.6f), new Vector3(0.03f, 0.9f, 0.03f), "ink"); k.Coats(-7.2f, -13.4f, 90f);
        k.Row("stool", -13f, -15.6f, 0f, 2, 3.1f, 0f); k.Put("plant", -17.2f, -22.2f); k.Lamp(-11.6f, 3.2f, -15f, 4f, 8f, warm); k.Lamp(-12f, 3.2f, -20.4f, 4f, 8f, warm); k.Put("poster_chili", -6.2f, -21.4f, -90f, -0.6f, false, 0.9f);

        // ---- jellyfish room: dark, pink and violet
        Vector2[] jelly = { new Vector2(-17f, -12f), new Vector2(-12.4f, -12f), new Vector2(-11.2f, -3f), new Vector2(-11.2f, 3f), new Vector2(-15f, 8.5f), new Vector2(-23f, 9f), new Vector2(-28f, 2f), new Vector2(-26f, -8f) }; Shell(jelly, 3.7f, 1.6f, "black", "navy_dark", "teal");
        k.Wall(-12.4f, -12f, -11.2f, -3f, 3.9f, "charcoal", "navy_dark", false); k.Wall(-11.2f, 3f, -15f, 8.5f, 3.9f, "grey", "navy_dark", false, PlaceKit.Door(3f, 4.7f, 2.4f)); k.Wall(-15f, 8.5f, -23f, 9f, 3.9f, "white", "navy_dark", false); k.Wall(-23f, 9f, -28f, 2f, 3.9f, "white", "navy_dark", false); k.Wall(-28f, 2f, -26f, -8f, 3.9f, "white", "navy_dark", false, PlaceKit.Door(5f, 6.8f, 2.4f)); k.Wall(-26f, -8f, -17f, -12f, 3.9f, "white", "navy_dark", false);
        int count = 0; foreach (Vector3 j in new[] { new Vector3(-15.6f, -3f, 1f), new Vector3(-20f, 1.4f, 1.15f), new Vector3(-16.2f, 4f, 0.9f), new Vector3(-22.6f, -5f, 1f), new Vector3(-24.4f, 4f, 0.95f), new Vector3(-17.6f, -8f, 0.9f) }) { k.Put("jelly_tank", j.x, j.y, j.x * 50f, 0f, true, j.z); for (int i = 0; i < 2; i++) k.Box(V(j.x, 1.64f * j.z, j.y), new Vector3(1.38f * j.z, 1.98f * j.z, 1.38f * j.z), null, Quaternion.Euler(0f, i * 45f, 0f)); if (count % 3 != 2) k.Lamp(j.x + 1.6f, 2.6f, j.y - 0.8f, 5f, 7f, count % 2 == 0 ? pink : violet, false); count++; }
        AquariumKelp(k, -24.4f, -0.8f, 80f); AquariumKelp(k, -14.6f, 0.2f, 0f); AquariumKelp(k, -20.6f, 7f, 0f); AquariumKelp(k, -20.4f, -9f, -24f); k.Put("bench", -19f, -2.2f, 200f); k.Put("bench", -13.4f, -9.4f, 97f); k.Camera(-22.6f, 3.3f, 8.4f, 150f);

        // ---- the whale hall
        Vector2[] whale = { new Vector2(11.2f, -3f), new Vector2(13f, -12f), new Vector2(28f, -12f), new Vector2(29.4f, 7f), new Vector2(15f, 9f), new Vector2(11.2f, 3f) }; Shell(whale, 6.4f, 1.6f, "tile_a", "navy", "teal");
        k.Wall(11.2f, -3f, 13f, -12f, 6.6f, "charcoal", "denim", false); k.Wall(18f, -12f, 28f, -12f, 6.6f, "white", "denim", false, PlaceKit.Window(2f, 4.6f, 1f, 4.8f), PlaceKit.Window(5.8f, 8.4f, 1f, 4.8f)); k.Box(V(15.5f, 5f, -12f), new Vector3(5.2f, 3.2f, 0.24f), "denim", null, true); k.Wall(28f, -12f, 29.4f, 7f, 6.6f, "white", "denim", false, PlaceKit.Window(2f, 5f, 1f, 4.8f), PlaceKit.Door(7.6f, 9.6f, 2.8f), PlaceKit.Window(12f, 15f, 1f, 4.8f)); k.Wall(29.4f, 7f, 15f, 9f, 6.6f, "white", "denim", false, PlaceKit.Window(3f, 5.4f, 1.4f, 4.8f)); k.Wall(15f, 9f, 11.2f, 3f, 6.6f, "grey", "denim", false, PlaceKit.Door(2.2f, 3.9f, 2.4f));
        k.Put("whale_bones", 20.8f, -1.6f, -115f, 2.75f, false, 1.05f); k.Disc(20.8f, -1.6f, 5.6f, 3f, "navy", 0.032f, 0f); k.Disc(20.8f, -1.6f, 5.3f, 2.7f, "teal", 0.036f, 0f); k.Put("reef", 21.4f, -1.4f, 30f); k.Put("reef", 18.6f, -2.2f, 170f, 0f, true, 0.7f);
        k.Stand("pedestal", 15f, -8.6f, 20f, 0.96f, 0.62f, 0f, false, 1f, I("Teddy")); k.Table("table_plain", 25.6f, 4.6f, 190f, true, I("Teddy"), I("Cookies")); k.Table("stall_counter", 24.8f, -9.6f, -20f, false, I("Sushi"), I("Teddy")); k.Put("column", 13.8f, -4.6f, 0f, 0f, true, 1f); k.Put("column", 16f, 6.4f, 0f, 0f, true, 1f); AquariumKelp(k, 21.6f, -10.6f, 0f); AquariumKelp(k, 26.6f, -2.6f, 94f); AquariumKelp(k, 20.4f, 6.4f, 8f); AquariumTank(k, 13.4f, -9f, 101f, 2.4f, 3);
        k.Put("bench", 19.8f, 2.6f, 10f); k.Put("bench", 17.4f, -6.4f, 190f); k.Put("vending", 27.7f, 5.4f, -100f); k.Put("rope_post", 24.8f, 1.2f, 60f); k.Put("fog_horn", 23.4f, -6.6f, 200f, 0f, true, 0.7f); k.Lamp(18f, 5.6f, -6f, 9f, 11f, cold, false); k.Lamp(24f, 5.6f, 2.6f, 9f, 11f, deep, false); k.Lamp(20.8f, 0.9f, -2.4f, 4f, 6f, aqua, false);

        // ---- behind the scenes: pumps, pipes and an office. It curves round the back of the hall.
        k.Wall(15f, 9f, 15f, 20.5f, 3.8f, "white", "grey", false, PlaceKit.Door(5.4f, 7.2f, 2.5f)); k.Wall(15f, 20.5f, -15f, 20.5f, 3.8f, "white", "grey", false, PlaceKit.Door(4f, 6f, 2.6f), PlaceKit.Window(9.6f, 12.6f, 1.2f, 2.6f), PlaceKit.Door(17.6f, 20.4f, 3f), PlaceKit.Window(24f, 27f, 1.2f, 2.6f)); k.Wall(-15f, 20.5f, -15f, 8.5f, 3.8f, "white", "grey", false, PlaceKit.Door(7.6f, 9.4f, 2.5f));
        k.Tiles(-14.9f, 3f, 14.9f, 20.4f, 1.5f, "charcoal", "grey", 0.006f); k.Slab(-14.9f, 11.4f, 14.9f, 20.4f, 3.5f, 0.1f, "steel"); k.Slab(-14.9f, 11.4f, 14.9f, 20.4f, 3.9f, 0.14f, "charcoal"); foreach (int s in new[] { -1, 1 }) { k.Slab(s < 0 ? -14.9f : 6.2f, 6f, s < 0 ? -6.2f : 14.9f, 11.4f, 3.5f, 0.1f, "steel"); k.Slab(s < 0 ? -14.9f : 6.2f, 6f, s < 0 ? -6.2f : 14.9f, 11.4f, 3.9f, 0.14f, "charcoal"); }
        k.Wall(-9f, 20.5f, -9f, 14f, 3.5f, "grey", "wall", false); k.Wall(-9f, 14f, -15f, 14f, 3.5f, "grey", "wall", false, PlaceKit.Door(1f, 2.7f, 2.4f));
        k.Put("pump_unit", 4.4f, 13.2f, 0f); k.Put("pump_unit", 8.6f, 14.4f, 100f); k.Put("pump_unit", -4.8f, 13.4f, 0f); k.Put("vat", 12.8f, 17.6f, 40f, 0f, true, 0.9f); k.Put("pipes", 3.6f, 20.2f, 180f, 0f, false, 0.9f); k.Put("pipes", -7f, 20.2f, 180f, 0f, false, 0.9f); foreach (float z in new[] { 15.2f, 18.2f }) k.Box(V(3f, 3.1f, z), new Vector3(23.6f, 0.26f, 0.26f), z > 16f ? "teal" : "red_dark");
        k.Rack(6.6f, 18.4f, 0f, I("Sushi"), I("Can"), I("Teddy")); k.Table("table_plain", -5f, 17f, 90f, true, I("Sushi"), I("Soda")); k.Put("barrel_blue", 13.9f, 9.9f); k.Put("barrel_blue", 13f, 10.4f); k.Put("crate", 10.8f, 9.4f, 20f); k.Fort(10.9f, 11.6f, 200f); k.Coats(-8f, 11.6f, 30f); k.Put("fish", 6.4f, 12.9f, 0f, 1.1f, false, 0.6f); k.Put("lobster_pots", -13.4f, 11.6f, 90f);
        k.Put("office_desk", -13.6f, 16f, 90f); k.Put("office_chair", -12.4f, 16f, -80f); k.Put("cork_board", -14.84f, 18.4f, 90f, 1.9f, false, 0.8f); k.Put("bookshelf", -9.35f, 18.6f, -90f); k.Put("sofa", -11.6f, 19.7f, 180f, 0f, true, 0.85f); k.Put("kitty_grey", -11.2f, 19.5f, 200f, 0.42f, false); k.Lamp(-12f, 3.3f, 17f, 4f, 7f, warm); k.Lamp(0f, 3.3f, 16.4f, 5f, 9f, cold); k.Lamp(10.4f, 3.3f, 14f, 5f, 9f, cold);

        // ---- the dock, and gardens down both sides
        foreach (float x in new[] { -26f, -14f, -6f, 10f, 22f }) { k.Box(V(x, 0.35f, 24.4f), new Vector3(0.34f, 0.7f, 0.34f), "charcoal", null, true); k.Box(V(x, 0.72f, 24.4f), new Vector3(0.46f, 0.1f, 0.46f), "mustard"); } k.Ground(-0.6f, 23.6f, 6.6f, 24.8f, "mustard", 0.02f); k.Ground(-0.4f, 23.8f, 6.4f, 24.6f, "charcoal", 0.024f);
        k.Box(V(6.6f, 2f, 24.2f), new Vector3(0.3f, 4f, 0.3f), "red", null, true); k.Box(V(5f, 3.9f, 25f), new Vector3(3.8f, 0.24f, 0.24f), "red", Quaternion.Euler(0f, 26f, 8f)); k.Put("container_teal", -20f, 22.6f, 0f); k.Fort(-10.4f, 22.6f, 0f); k.Put("lobster_pots", 11.4f, 21.6f, 180f); k.Put("forklift", 18f, 22.6f, 70f); k.Fort(24.6f, 22.4f, 0f); k.Put("staff_sign", -3.9f, 20.72f, 0f, 3.2f, false, 0.7f); k.Streetlamp(-3f, 21.4f, 0f, cold, 10f); k.Streetlamp(29f, 12f, -90f, warm, 9f); k.Streetlamp(-29f, 12f, 90f, warm, 9f);
        k.Path("tan", 2f, new Vector2(-19.4f, -17f), new Vector2(-27f, -13f), new Vector2(-30.4f, -5f), new Vector2(-30.4f, 5f), new Vector2(-26f, 13f), new Vector2(-20f, 20.4f)); k.Path("tan", 2f, new Vector2(19.4f, -15.4f), new Vector2(26f, -15f), new Vector2(31f, -10f), new Vector2(31.2f, 8f), new Vector2(24f, 14f), new Vector2(18f, 20.4f)); k.Path("tan", 1.8f, new Vector2(16f, 15.2f), new Vector2(24f, 14f)); k.Path("tan", 1.8f, new Vector2(-16f, 12f), new Vector2(-26f, 13f));
        k.Bush(-22f, -18.4f, 20f); k.Bush(-23f, -14.2f, -20f); k.Bush(22.6f, -18.6f, 0f); k.Bush(-20.4f, 16f, 40f); k.Bush(20.4f, 11.4f, 10f); k.Bush(-30.6f, 17f, 80f); k.Bush(30f, 17.4f, 90f); k.Bush(-10.4f, -25.4f, 0f); k.Bush(12f, -25f, 0f); k.Bush(-28f, -22f, 40f); k.Bush(28f, -21.6f, 40f);
        k.Put("bench", -3.6f, -28.4f, 0f); k.Put("bench", 5f, -28.4f, 0f); k.Put("fountain", 21.6f, -25f); k.Put("bin", 7.4f, -24.2f); k.Put("reef", -20.4f, -25.4f, 20f); k.Put("aqua_shark", -20.4f, -25.4f, 60f, 1.25f, false, 1.2f); k.Put("car_navy", -12f, -32f, 90f); k.Put("van", 14f, -35.2f, -90f); k.Streetlamp(-8.6f, -28.6f, 0f, warm, 9f); k.Streetlamp(9.6f, -28.6f, 0f, warm, 9f); k.Put("bicycle", 9.4f, -23.9f, 90f);

        for (int i = 0; i < 6; i++) k.Tower(-62f + i * 25f, -54f - i % 2 * 9f, 14f, 11f, 13f + i * 7 % 5 * 4f, new[] { "tan", "denim", "grey", "maroon", "cream", "shirt_blue" }[i], "charcoal", true); for (int i = 0; i < 5; i++) k.Hill(-120f + i * 60f, 142f, 40f, 12f + i % 3 * 5f, "navy_dark"); k.Hill(-96f, 6f, 40f, 12f, "leaf_dark"); k.Hill(98f, 10f, 40f, 13f, "leaf_dark");
        foreach (Vector3 t in new[] { new Vector3(-29.6f, -17f, 1.1f), new Vector3(29.4f, -17.6f, 1.1f), new Vector3(-24.4f, 17.6f, 1f), new Vector3(27.6f, 13f, 1f) }) k.Tree("tree", t.x, t.y, t.z); k.Forest(12, 0f, -6f, 42f, 24f, 60f, 110f, "tree", "pine"); k.Forest(12, 0f, -6f, 42f, 24f, 250f, 300f, "pine", "tree");
        for (int i = 0; i < 24; i++) k.Box(V(-80f + i * 41f % 160f, -0.46f, 32f + i * 17f % 70f), new Vector3(3f + i % 4, 0.04f, 0.2f), "denim"); k.Put("bell_buoy", 14f, 38f, 0f, -0.9f, false); k.Put("pier_boat", -22f, 34f, 70f, -0.9f, false);
        k.Wild(311, 36, -32f, -20f, 32f, 20f, "flowers", "grass_tall", "flowers"); k.Lawn(-60f, -21f, -19f, 20.4f); k.Lawn(19f, -21f, 60f, 20.4f); k.Lawn(-60f, -56f, 60f, -38f);
        k.Sky(new Rect(-38f, -34f, 76f, 68f), true, false, Weather.EKind.Cloudy, Weather.EKind.Breezy, Weather.EKind.Rain, Weather.EKind.Fog, Weather.EKind.Storm);
        Getaway sub = k.Vehicle("mini_sub", 4.6f, 27.4f, 0f, new Vector3(0f, 3.5f, -5.6f), "Dive, dive, dive", "Take the yellow submarine at the dock behind the pump room.", 0f, -0.55f, 0f, true, 9f); sub.transform.position += Vector3.down * 0.75f;
        End(k, "Aquarium", sub, k.Point("Checkout", 8f, -15.4f, 0f), k.Point("Exit", 0f, -25.6f, 0f), k.Bag(-13.75f, 0.76f, 16.65f), k.Area(0f, 0f, 2.4f, 18f), k.Area(0f, -17.6f, 7f, 7f), k.Area(12f, -16.6f, 9f, 3f), k.Area(-12f, -16f, 8f, 2f), k.Area(-19f, -1f, 11f, 11f), k.Area(20f, -5f, 11f, 5f), k.Area(0f, 16.4f, 14f, 3f), k.Area(9f, 0f, 1.8f, 9f), k.Area(-9f, 0f, 1.8f, 9f), k.Area(4f, 22.6f, 18f, 2.4f));
    }

    /// <summary>A small lit tank against a wall: sand, coral and a few fish behind glass.</summary>
    private static void AquariumTank(PlaceKit k, float x, float z, float turn, float width, int seed)
    {
        Quaternion q = Quaternion.Euler(0f, turn, 0f); Vector3 P(float a, float b, float c) => new Vector3(x, 0f, z) + q * new Vector3(a, b, c);
        k.Box(P(0f, 0.45f, 0f), new Vector3(width, 0.9f, 0.8f), "teal", q, true); k.Box(P(0f, 2.45f, 0f), new Vector3(width, 0.4f, 0.8f), "teal", q, true); k.Box(P(0f, 1.6f, -0.32f), new Vector3(width, 1.5f, 0.1f), seed % 2 == 0 ? "iris_blue" : "denim", q); k.Box(P(0f, 0.95f, 0f), new Vector3(width - 0.1f, 0.12f, 0.7f), "tan", q);
        foreach (int s in new[] { -1, 1 }) k.Box(P(s * (width / 2f - 0.06f), 1.6f, 0f), new Vector3(0.12f, 1.5f, 0.8f), "steel", q); k.Box(P(0f, 1.6f, 0.34f), new Vector3(width - 0.2f, 1.4f, 0.03f), null, q); k.Collider(P(0f, 1.6f, 0f), new Vector3(width, 1.5f, 0.8f), q, 2);
        Vector3 r = P(-0.5f + seed % 3 * 0.45f, 0f, -0.05f); k.Put("reef", r.x, r.z, turn + seed * 20f % 40f, 0.98f, false, 0.3f);
        for (int i = 0; i < 4; i++) { Vector3 f = P(-width * 0.32f + i * width * 0.2f, 0f, 0.05f); k.Put("fish", f.x, f.z, turn + (i % 2 == 0 ? 10f : 172f), 1.45f + (i * 3 + seed) % 4 * 0.17f, false, 0.6f + (i + seed) % 3 * 0.2f); }
    }

    /// <summary>A bed of kelp, tall enough to crouch in.</summary>
    private static void AquariumKelp(PlaceKit k, float x, float z, float turn)
    {
        Quaternion q = Quaternion.Euler(0f, turn, 0f); foreach (int s in new[] { -1, 1 }) { k.Box(new Vector3(x, 0.09f, z) + q * new Vector3(0f, 0f, s * 0.72f), new Vector3(2.3f, 0.18f, 0.12f), "steel", q); k.Box(new Vector3(x, 0.09f, z) + q * new Vector3(s * 1.1f, 0f, 0f), new Vector3(0.12f, 0.18f, 1.4f), "steel", q); }
        k.Box(new Vector3(x, 0.03f, z), new Vector3(2.1f, 0.06f, 1.4f), "tan", q); k.Put("grass_tall", x, z, turn, 0.04f, false, 1.15f); Vector3 a = new Vector3(x, 0f, z) + q * new Vector3(0.5f, 0f, 0.2f); k.Put("grass_tall", a.x, a.z, turn + 160f, 0.04f, false, 0.9f); k.Hide(x, z, 2.1f, 1.4f, false, turn);
    }
}
