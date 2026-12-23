using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- the ninth tower, half built, after sundown
    public static void ConstructionSite()
    {
        PlaceKit k = Begin("ConstructionSite", -17.5f, -28.4f, 5f);
        Sky("ConstructionSite", 8f, -65f, C(1f, 0.52f, 0.42f), 0.7f, C(0.31f, 0.28f, 0.46f), C(0.38f, 0.28f, 0.37f), C(0.20f, 0.17f, 0.20f), C(0.08f, 0.08f, 0.27f), C(0.40f, 0.25f, 0.46f), 0.45f, C(0.80f, 0.42f, 0.46f), 42f, 155f);
        k.Ground(-120f, -120f, 120f, 120f, "soil");
        k.Bounds(-33f, -31f, 33f, 34f);
        k.Road(-120f, 120f, -37f, 8f); k.Ground(-120f, -33f, 120f, -25.4f, "grey", 0.012f);
        Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        Vector2 P(float x, float z) => new Vector2(x, z);
        Color halogen = C(0.92f, 0.95f, 1f), amber = C(1f, 0.72f, 0.38f), warm = C(1f, 0.86f, 0.64f);
        PlaceKit.Gap Hole(float from, float to, float bottom, float top) => new PlaceKit.Gap { From = from, To = to, Bottom = bottom, Top = top };

        // Tyre tracks, puddles and the haul road
        k.Path("card_dark", 4.6f, P(-17.6f, -26f), P(-17f, -20f), P(-12f, -12f), P(-14f, 4f), P(-15f, 21f)); k.Path("card_dark", 6.6f, P(28f, -33f), P(28f, 14f), P(22f, 26f), P(-4f, 26.5f)); k.Path("card_dark", 3f, P(-12f, -14f), P(4f, -15f), P(10f, -20f));
        foreach (Vector3 w in new[] { V(-9f, 1.5f, -18f), V(24.6f, 1.1f, 3f), V(-20f, 1.2f, 8.6f), V(12f, 1.3f, 24f) }) k.Disc(w.x, w.z, w.y, w.y, "denim", 0.03f, 0.14f);

        // Hoarding along the street, with a gate for people and a gate for lorries
        void Hoarding(float ax, float az, float bx, float bz)
        {
            Vector3 a = V(ax, 0f, az), d = V(bx - ax, 0f, bz - az); int n = Mathf.Max(1, Mathf.RoundToInt(d.magnitude / 2.4f)); Quaternion turn = Quaternion.LookRotation(V(-d.z, 0f, d.x));
            for (int i = 0; i < n; i++)
            {
                Vector3 p = a + d * ((i + 0.5f) / n);
                k.Box(p + Vector3.up * 1.15f, V(d.magnitude / n - 0.05f, 2.2f, 0.10f), i % 4 == 2 ? "mustard" : "teal", turn); k.Box(p + Vector3.up * 2.28f, V(d.magnitude / n, 0.10f, 0.18f), "cream", turn);
            }
            k.Collider((a + a + d) / 2f + Vector3.up * 1.2f, V(d.magnitude, 2.4f, 0.2f), turn);
        }
        Hoarding(-32.6f, -25f, -20.4f, -25f); Hoarding(-14.6f, -25f, 23.6f, -25f); Hoarding(32f, -25f, 33f, -25f); Hoarding(-32.6f, 33.4f, -32.6f, -25f); Hoarding(32.6f, -25f, 32.6f, 33.4f); Hoarding(32.6f, 33.4f, -32.6f, 33.4f);
        k.Put("board_wanted", -26f, -25.12f, 180f, 1.35f, false, 0.6f); k.Put("board_donut", -4f, -25.12f, 180f, 1.35f, false, 0.6f); k.Put("board_camera", 8f, -25.12f, 180f, 1.35f, false, 0.6f); k.Put("board_pizza", 18f, -25.12f, 180f, 1.35f, false, 0.6f);
        k.Put("sign_tower9", -12.6f, -26.4f, 190f); k.Put("bin", -21.4f, -26f); k.Put("con_cone", -20f, -26.2f); k.Put("con_cone", -15f, -26.4f, 20f); k.Put("con_cone", 24.2f, -26.2f); k.Put("con_cone", 31.6f, -26.2f, 40f); k.Put("barrier", 26f, -24.2f, 12f); k.Put("car_navy", 4f, -34.4f, 90f); k.Put("van", -28f, -34.4f, 90f);
        k.Streetlamp(-24f, -31.4f, 0f, amber, 14f); k.Streetlamp(14f, -31.4f, 0f, amber, 14f);

        // The tower stands askew on its plot. Everything in it is placed in its own directions: u to the right, v to the back.
        const float skew = 25f;
        Quaternion q = Quaternion.Euler(0f, skew, 0f);
        Vector3 T(float u, float y, float v) => V(3f, 0f, 6f) + q * V(u, y, v);
        void Wall(float u0, float v0, float u1, float v1, float height, string outside, string inside, params PlaceKit.Gap[] gaps) { Vector3 a = T(u0, 0f, v0), b = T(u1, 0f, v1); k.Wall(a.x, a.z, b.x, b.z, height, outside, inside, false, gaps); }
        void Put(string model, float u, float v, float turn, float y = 0f, bool solid = true, float scale = 1f) { Vector3 p = T(u, 0f, v); k.Put(model, p.x, p.z, skew + turn, y, solid, scale); }
        void Slab(float u0, float v0, float u1, float v1, float y, float thick, string color) => k.Box(T((u0 + u1) / 2f, y + thick / 2f, (v0 + v1) / 2f), V(u1 - u0, thick, v1 - v0), color, q, true);
        void Light(float u, float y, float v, float power, float range, Color color) { Vector3 p = T(u, y, v); k.Box(p, V(0.34f, 0.2f, 0.34f), "white", q); k.Box(p + Vector3.up * 0.16f, V(0.4f, 0.12f, 0.4f), "ink", q); k.Lamp(p.x, y + 0.4f, p.z, power, range, color, false); }

        k.Face("steel", T(-12.6f, 0.03f, -10.6f), T(-12.6f, 0.03f, 10.6f), T(12.6f, 0.03f, 10.6f), T(12.6f, 0.03f, -10.6f));
        for (int i = 1; i < 6; i++) k.Face("grey", T(-12.6f + i * 4.2f, 0.034f, -10.6f), T(-12.6f + i * 4.2f, 0.034f, 10.6f), T(-12.5f + i * 4.2f, 0.034f, 10.6f), T(-12.5f + i * 4.2f, 0.034f, -10.6f));
        // Columns, with the steel for the next floor sticking out of the top
        foreach (float u in new[] { -11.5f, -6f, 0f, 6f, 11.5f })
            foreach (float v in new[] { -9.5f, -4.5f, 0.5f, 5f, 9.5f })
            {
                if (u == 0f && v > 0f && v < 9f || u == -6f && v == 5f) continue;
                bool two = u < 5f && v > -5f; float top = two ? 8.2f : 4.5f;
                k.Box(T(u, two ? 3.5f : 1.75f, v), V(0.6f, two ? 7f : 3.5f, 0.6f), "steel", q, true); k.Box(T(u, 0.45f, v), V(0.63f, 0.16f, 0.63f), "mustard", q);
                foreach (int s in new[] { -1, 1 }) foreach (int t in new[] { -1, 1 }) k.Box(T(u + s * 0.2f, top - 0.5f, v + t * 0.2f), V(0.04f, 1.3f, 0.04f), "hair_ginger", q);
            }
        // Two floors, with a hole where the crane lowers its loads. The second one covers only the back half.
        Slab(-12.2f, -10.2f, 6.6f, 10.2f, 3.5f, 0.3f, "steel"); Slab(11f, -10.2f, 12.2f, 10.2f, 3.5f, 0.3f, "steel"); Slab(6.6f, -10.2f, 11f, -8.6f, 3.5f, 0.3f, "steel"); Slab(6.6f, -2.4f, 11f, 10.2f, 3.5f, 0.3f, "steel"); Slab(-12.2f, -5.2f, 3f, 10.2f, 7f, 0.3f, "steel");
        Slab(-1.7f, -2.2f, 4.7f, 4.2f, 10.4f, 0.3f, "grey");
        foreach (float y in new[] { 4.4f, 4.85f }) { k.Box(T(-2.8f, y, -10.1f), V(18.6f, 0.07f, 0.07f), "orange", q); k.Box(T(-12.1f, y, 0f), V(0.07f, 0.07f, 20.2f), "orange", q); k.Box(T(6.7f, y, -5.5f), V(0.07f, 0.07f, 6f), "orange", q); }
        Put("con_bricks", -8f, -7.6f, 10f, 3.8f, false); Put("con_mixer", -3.4f, -8.4f, 160f, 3.8f, false); Put("con_bricks", -4f, 8.6f, 80f, 7.3f, false); Put("portaloo", -10.6f, 3f, 90f, 7.3f, false);

        // The lift core, where the night crew has its microwave
        Wall(-1.5f, -2f, 4.5f, -2f, 10.4f, "grey", "steel", PlaceKit.Door(2f, 3.6f, 2.4f)); Wall(4.5f, -2f, 4.5f, 4f, 10.4f, "grey", "steel", Hole(1f, 2.8f, 1.1f, 2.2f)); Wall(4.5f, 4f, -1.5f, 4f, 10.4f, "grey", "steel", PlaceKit.Door(3f, 4.6f, 2.4f)); Wall(-1.5f, 4f, -1.5f, -2f, 10.4f, "grey", "steel");
        void Counter(float u, float v, float turn, float length, float depth, float height, string body, string top, bool both, params Item[] items) { Vector3 p = T(u, 0f, v); k.Counter(p.x, p.z, skew + turn, length, depth, height, body, top, both, items); }
        Item taco = I("Taco"), radio = I("Radio"), donuts = I("Donuts");
        Counter(3.9f, 1.8f, -90f, 3.2f, 0.7f, 0.9f, "wood_dark", "cream", false, taco, I("Soda")); Put("poster_wanted", -1.34f, 1f, 90f, -0.5f, false); Put("stool", 0.2f, -1.2f, 0f); Put("stool", -0.7f, 2.4f, 0f); Put("water_cooler", 4.1f, -1.5f, -90f);
        Light(1.5f, 3.1f, 1f, 7f, 8f, warm);

        // The show flat: one finished room in an unfinished building
        Wall(-4f, 3f, -4f, 10f, 3.5f, "red_dark", "wall", PlaceKit.Door(4.2f, 5.8f, 2.4f)); Wall(2.4f, 10f, -12f, 10f, 3.5f, "red_dark", "wall", PlaceKit.Door(1.6f, 4f, 2.6f), PlaceKit.Window(8.6f, 12f, 1f, 2.6f)); Wall(-12f, 10f, -12f, -4f, 3.5f, "red_dark", "wall", PlaceKit.Window(2.2f, 4.8f, 1f, 2.6f), PlaceKit.Door(9.4f, 11.2f, 2.6f)); Wall(-12f, 3f, -4f, 3f, 3.5f, "red_dark", "wall", PlaceKit.Door(2.2f, 3.8f, 2.4f));
        k.Face("wood", T(-11.8f, 0.045f, 3.2f), T(-11.8f, 0.045f, 9.8f), T(-4.2f, 0.045f, 9.8f), T(-4.2f, 0.045f, 3.2f));
        Put("sofa", -8.9f, 9.2f, 180f); Put("rug", -8f, 6.4f, 0f, 0.05f, false); Put("tv", -4.7f, 4.2f, -90f, 0f, true, 0.9f); Put("plant", -6.3f, 3.7f, 0f); Put("lamp_floor", -4.6f, 9.4f, 0f); Put("board_cup", -11.84f, 4.6f, 90f, 2f, false, 0.6f);
        { Vector3 p = T(-10.9f, 0f, 7.1f); k.Table("table_plain", p.x, p.z, skew + 90f, false, donuts, taco); }
        Light(-8f, 3.1f, 6.4f, 6f, 8f, warm);

        // Block walls at the open end, and stacks to creep between
        Wall(12f, -1.6f, 12f, 7f, 3.5f, "tile_b", "tile_b", Hole(0.8f, 2.6f, 1f, 2.4f), PlaceKit.Door(4f, 6.2f, 2.6f)); k.Box(T(8.6f, 0.6f, 5f), V(4.4f, 1.2f, 0.24f), "tile_b", q, true); k.Box(T(8.3f, 1.3f, 5f), V(2.6f, 0.3f, 0.24f), "tile_b", q, true); k.Box(T(-8.4f, 0.55f, -4.5f), V(4f, 1.1f, 0.24f), "tile_b", q, true);
        void Bricks(float u, float v, float turn) => Put("con_bricks", u, v, turn);
        Bricks(-9.8f, -8f, 8f); Bricks(-8.3f, -8.2f, -4f); Bricks(-3f, -6.6f, 80f); Bricks(7.6f, 8.8f, 0f); Bricks(9.1f, 8.6f, 12f); Bricks(3f, -8.4f, 15f); Put("con_mixer", 7.4f, 2.8f, 200f); Put("barrel_blue", 10.8f, 6.2f, 0f); Put("barrel_red", 10.2f, 9.4f, 0f); Put("moving_boxes", -2.6f, 1.6f, 0f); Put("crate", 3.4f, 9f, 10f); Put("trolley", -2.9f, 8.4f, 0f); Put("pallet_boxes", -10.8f, -1.3f, 90f);
        { Vector3 p = T(-4.6f, 0f, -2.4f); k.Table("table_plain", p.x, p.z, skew + 12f, true, radio, taco); p = T(9f, 0f, -0.9f); k.Table("table_plain", p.x, p.z, skew + 180f, true, radio, I("Crisps")); }
        void Fort(float u, float v, float turn) { Vector3 p = T(u, 0f, v); k.Fort(p.x, p.z, skew + turn); }
        Fort(-7.8f, -1f, 90f); Fort(8.8f, -6.4f, 0f); Fort(2.6f, 6.8f, 180f); k.Hide(T(9.2f, 0f, 6.1f).x, T(9.2f, 0f, 6.1f).z, 3f, 1.4f, false, skew);
        Light(-6f, 3.1f, -7f, 9f, 11f, halogen); Light(3f, 3.1f, -6f, 9f, 11f, halogen); Light(8.5f, 3.1f, 2f, 9f, 10f, halogen); Light(0f, 3.1f, 7f, 7f, 9f, halogen);

        // Scaffolding round the outside; the nets hide whoever crouches behind them
        void Scaffold(float u, float v, float turn, bool net)
        {
            Put(net ? "con_scaffold_net" : "con_scaffold", u, v, turn, 0f, false); Quaternion r = Quaternion.Euler(0f, skew + turn, 0f); Vector3 at = T(u, 0f, v);
            foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) k.Collider(at + r * V(x * 1.45f, 2.5f, z * 0.6f), V(0.14f, 5f, 0.14f), r);
            k.Collider(at + r * V(0f, 2.2f, 0f), V(3.1f, 0.1f, 1.3f), r); if (net) { k.Collider(at + r * V(0f, 2.4f, -0.71f), V(3f, 4.7f, 0.06f), r); k.Hide(at.x, at.z, 2.7f, 1.2f, true, skew + turn); }
        }
        Scaffold(-13.2f, 4.6f, 90f, true); Scaffold(-13.2f, 7.8f, 90f, false); Scaffold(-7f, 11.2f, 180f, true); Scaffold(-10.2f, 11.2f, 180f, false); Scaffold(13.2f, 5f, 90f, false); Scaffold(-9.4f, -11.2f, 0f, true); Scaffold(3.4f, -11.2f, 180f, false);

        // The crane. LUNCH hangs in the air where nobody can get at it
        k.Put("con_crane", -4.3f, -7.4f, 158.3f, 0f, false); k.Collider(V(-4.3f, 0.3f, -7.4f), V(4.4f, 0.6f, 4.4f), Quaternion.Euler(0f, 158.3f, 0f)); k.Collider(V(-4.3f, 4f, -7.4f), V(1.9f, 8f, 1.9f), Quaternion.Euler(0f, 158.3f, 0f));
        k.Lamp(-4.3f, 21f, -7.4f, 12f, 16f, C(1f, 0.3f, 0.2f), false); k.Camera(-5.2f, 4.4f, -8.3f, 215f);
        k.Lamp(8f, 6.8f, -3f, 10f, 11f, amber, false);

        // Foundations: a maze of formwork, chest high, with somebody's taco in the middle
        const float cell = 2.5f, mx = 10.8f, mz = -23.4f;
        void Form(int i0, int j0, int i1, int j1)
        {
            Vector3 a = V(mx + i0 * cell, 0f, mz + j0 * cell), b = V(mx + i1 * cell, 0f, mz + j1 * cell), size = V(Mathf.Abs(b.x - a.x) + 0.3f, 1.45f, Mathf.Abs(b.z - a.z) + 0.3f); bool alongX = j0 == j1;
            k.Box((a + b) / 2f + Vector3.up * 0.725f, size, "steel", null, true); foreach (int s in new[] { -1, 1 }) k.Box((a + b) / 2f + (alongX ? V(0f, 0.6f, s * 0.17f) : V(s * 0.17f, 0.6f, 0f)), alongX ? V(size.x - 0.2f, 1.1f, 0.05f) : V(0.05f, 1.1f, size.z - 0.2f), "wood");
            int n = Mathf.RoundToInt((b - a).magnitude / 1.25f); for (int i = 0; i <= n; i++) k.Box(Vector3.Lerp(a, b, i / (float)n) + Vector3.up * 1.7f, V(0.04f, 0.6f, 0.04f), "hair_ginger");
        }
        k.Ground(mx - 0.4f, mz - 0.4f, mx + 5f * cell + 0.4f, mz + 5f * cell + 0.4f, "brown", 0.02f);
        Form(0, 0, 5, 0); Form(0, 5, 2, 5); Form(3, 5, 5, 5); Form(0, 0, 0, 1); Form(0, 2, 0, 5); Form(5, 0, 5, 3); Form(5, 4, 5, 5);
        Form(1, 1, 3, 1); Form(1, 1, 1, 2); Form(4, 0, 4, 2); Form(2, 2, 4, 2); Form(1, 3, 2, 3); Form(2, 3, 2, 4); Form(3, 3, 5, 3); Form(3, 3, 3, 4); Form(1, 4, 1, 5); Form(4, 4, 4, 5);
        k.Counter(mx + 1.5f * cell, mz + 2.81f * cell, 180f, 1.6f, 0.6f, 0.85f, "card", "wood", false, taco); k.Counter(mx + 4.5f * cell, mz + 0.35f * cell, 0f, 1.6f, 0.6f, 0.85f, "card", "wood", false, radio, taco); k.Hide(mx + 3.45f * cell, mz + 1.5f * cell, 1.6f, 1.7f, false); k.Hide(mx + 0.5f * cell, mz + 4.5f * cell, 1.7f, 1.7f, false); k.Put("con_cone", mx + 4.7f * cell, mz + 4.7f * cell, 10f); k.Put("barrel_blue", mx + 0.3f * cell, mz + 0.3f * cell);
        k.Lamp(17f, 4.6f, -16.8f, 11f, 13f, amber, false); k.Put("streetlamp", 24.4f, -9.4f, 225f);

        // Drain pipes: crawl from the gate to the huts without being seen
        void Pipe(float x, float z, float turn, float y = 0f)
        {
            k.Put("con_pipe", x, z, turn, y, false); Quaternion r = Quaternion.Euler(0f, turn, 0f); Vector3 at = V(x, y, z);
            foreach (int s in new[] { -1, 1 }) k.Collider(at + r * V(0f, 0.9f, s * 0.98f), V(3f, 1.8f, 0.2f), r);
            k.Collider(at + r * V(0f, 1.72f, 0f), V(3f, 0.26f, 1.9f), r); if (y < 0.1f) k.Hide(x, z, 2.9f, 1.5f, false, turn);
        }
        foreach (float z in new[] { -18f, -14.8f, -11.6f }) Pipe(-29.4f, z, 90f); Pipe(-27.6f, -7.6f, 35f); Pipe(-22.6f, -2.8f, 90f); Pipe(-22.6f, 0.4f, 90f); Pipe(-22.6f, 3.6f, 90f); Pipe(-26f, 8.6f, 0f);
        foreach (float z in new[] { -19.6f, -17.3f, -15f }) Pipe(-23.8f, z, 4f); foreach (float z in new[] { -18.45f, -16.15f }) Pipe(-23.7f, z, 4f, 1.72f);
        k.Put("con_bricks", -30.8f, -1f, 85f); k.Put("con_bricks", -30.6f, 1.2f, 95f); k.Put("container_orange", -29.4f, 5.4f, 90f); k.Put("tyres", -26.4f, 2.2f); k.Put("crate", -26.2f, -11.4f, 20f); k.Put("con_mixer", -17.4f, -9.4f, 60f); k.Put("con_cone", -19.6f, -6.2f); k.Put("con_cone", -19.4f, 5.8f); k.Put("barrier", -8.4f, -13f, 65f); k.Put("barrier", 0f, -12.6f, 100f);
        k.Table("table_plain", -11.4f, -18.6f, 20f, true, radio, I("Soda")); k.Put("log_seat", -11.8f, -20.2f, 10f); k.Put("barrel_red", -9.4f, -18.9f); k.Fort(-5.6f, -20.4f, 0f); k.Put("container_teal", 3.4f, -20.6f, 8f); k.Put("container_orange", 3.2f, -20.4f, 3f, 2.62f); k.Put("con_bricks", 6.6f, -13.6f, 25f); k.Put("con_bricks", 7.9f, -12.8f, 30f);
        k.Lamp(-14f, 5f, -16f, 11f, 13f, halogen, false); k.Put("streetlamp", -13.6f, -22.4f, 0f); k.Lamp(-24f, 4f, -8f, 7f, 11f, amber, false);

        // Three huts round a muddy yard: office, canteen, lockers
        k.Wall(-31f, 12f, -21f, 12f, 2.9f, "mustard", "wall", true, PlaceKit.Window(1f, 3f, 1f, 2.2f), PlaceKit.Window(6.6f, 9f, 1f, 2.2f)); k.Wall(-21f, 12f, -21f, 17f, 2.9f, "mustard", "wall", true, PlaceKit.Door(2.4f, 4f, 2.3f)); k.Wall(-21f, 17f, -31f, 17f, 2.9f, "mustard", "wall", true, PlaceKit.Window(1f, 3f, 1f, 2.2f), PlaceKit.Door(5.4f, 7f, 2.3f)); k.Wall(-31f, 17f, -31f, 12f, 2.9f, "mustard", "wall", true); k.Room(-31f, 12f, -21f, 17f, 2.5f, 1f, "tile_b", "grey", "white", "cream");
        k.Wall(-31f, 20.6f, -25f, 20.6f, 2.9f, "teal", "wall", true, PlaceKit.Door(3.6f, 5.2f, 2.3f)); k.Wall(-25f, 20.6f, -25f, 31.4f, 2.9f, "teal", "wall", true, PlaceKit.Window(1.4f, 4f, 1f, 2.2f), PlaceKit.Door(6.6f, 8.2f, 2.3f)); k.Wall(-25f, 31.4f, -31f, 31.4f, 2.9f, "teal", "wall", true); k.Wall(-31f, 31.4f, -31f, 20.6f, 2.9f, "teal", "wall", true, PlaceKit.Window(3f, 5.4f, 1f, 2.2f)); k.Room(-31f, 20.6f, -25f, 31.4f, 2.5f, 1f, "white", "tile_b", "white", "cream");
        k.Wall(-20f, 26f, -10f, 26f, 2.9f, "maroon", "wall", true, PlaceKit.Door(1.4f, 3f, 2.3f), PlaceKit.Window(4.6f, 7.4f, 1.4f, 2.2f)); k.Wall(-10f, 26f, -10f, 31.4f, 2.9f, "maroon", "wall", true, PlaceKit.Door(1f, 2.6f, 2.3f)); k.Wall(-10f, 31.4f, -20f, 31.4f, 2.9f, "maroon", "wall", true); k.Wall(-20f, 31.4f, -20f, 26f, 2.9f, "maroon", "wall", true); k.Room(-20f, 26f, -10f, 31.4f, 2.5f, 1f, "grey", "tile_b", "white", "cream");
        // Office
        k.Put("office_desk", -29f, 12.7f, 0f); k.Put("office_chair", -29f, 14f, 170f); BagPickup bag = k.Bag(-29.3f, 0.75f, 12.8f); k.Stand("office_desk", -23.4f, 12.7f, 0f, 0.75f, 0.62f, 0.2f, false, 1f, donuts); k.Put("cork_board", -28.4f, 16.86f, 180f, 1.7f, false, 0.7f); k.Put("copier", -30.4f, 16.2f, 90f); k.Coats(-26.2f, 13.2f, 90f); k.Put("board_wanted", -30.86f, 14.4f, 90f, 1.7f, false, 0.45f); k.Lamp(-26f, 2.45f, 14.5f, 6f, 9f, halogen);
        // Canteen
        k.Counter(-30.4f, 24.6f, 90f, 4.4f, 0.8f, 0.92f, "wood_dark", "cream", false, taco, donuts, I("Soda")); k.Put("fridge_home", -30.4f, 28f, 90f); k.Put("table_plain", -27.6f, 30.2f, 0f); k.Put("chair", -28.2f, 29.2f, 0f); k.Put("chair_red", -27f, 29.3f, 0f); k.Put("vending", -26f, 25.4f + 0.2f, -90f); k.Put("poster_chili", -25.14f, 30.4f, -90f, -0.7f, false, 0.85f); k.Lamp(-28f, 2.45f, 26f, 6f, 9f, warm, true, 90f);
        // Lockers
        for (int i = 0; i < 4; i++) k.Put("wardrobe", -14.6f + i * 1.42f - 1.4f, 30.9f, 180f); k.Coats(-18.8f, 30f, 0f); k.Counter(-14.6f, 28.2f, 0f, 2.6f, 0.6f, 0.5f, "wood_dark", "wood", false); k.Put("sneakers", -14.2f, 28.2f, 30f, 0.5f, false); k.Put("radio", -15.4f, 28.2f, 10f, 0.5f, false); k.Put("water_cooler", -10.6f, 30.6f, -90f); k.Lamp(-15f, 2.45f, 28.6f, 6f, 9f, halogen);
        // Yard between them
        k.Put("picnic", -16.4f, 20.4f, 25f); k.Put("campfire", -20.4f, 21.6f); k.Lamp(-20.4f, 1.8f, 21.6f, 7f, 8f, C(1f, 0.55f, 0.24f), false); k.Put("log_seat", -20.6f, 23.4f, 5f); k.Put("log_seat", -22.4f, 21.4f, 95f); k.Put("barrel_blue", -23.9f, 19f); k.Put("con_cone", -13f, 23.4f, 0f, 0.0f); k.Put("bicycle", -12.4f, 25.2f, 88f); k.Bush(-18.6f, 14.6f, 85f, 1f);
        k.Camera(-20.6f, 2.8f, 17.3f, 60f);

        // North yard: sand, cement and four unhappy portaloos
        foreach (Vector3 h in new[] { V(2.6f, 1.7f, 28.6f), V(7.4f, 1.3f, 30.6f), V(-6.4f, 1.2f, 31f) }) { k.Hill(h.x, h.z, h.y * 1.9f, h.y + 0.2f, h.x > 5f ? "steel" : "straw"); k.Collider(V(h.x, 0.6f, h.z), V(h.y * 2f, 1.2f, h.y * 2f), Quaternion.Euler(0f, 45f, 0f)); }
        for (int i = 0; i < 3; i++) k.Put("portaloo", 16.4f + i * 1.5f, 32f, 180f); k.Put("con_mixer", 11.6f, 29.4f, 150f); k.Put("con_mixer", 13.6f, 28.6f, 110f); k.Put("forklift", 10.4f, 22f, 70f); k.Put("con_bricks", 14.6f, 22.4f, 20f); k.Put("con_bricks", 16.2f, 21.6f, 32f); k.Put("con_bricks", 15.4f, 22f, 26f, 0.98f); k.Put("stock_bags", 0.2f, 24.6f, 10f, 0f, false); k.Fort(20.8f, 20.4f, 200f); k.Put("silo", 27.6f, 28.6f); k.Fort(-1f, 30.9f, 0f); k.Fort(12.6f, 31.6f - 0.4f, 0f); k.Bush(23.6f, 31.8f, 10f, 1f); k.Bush(31f, -13.6f, 90f, 1f); k.Put("con_bricks", -18.4f, -1.6f, 15f); k.Put("pallet_boxes", -18.6f, 0.2f, 70f); k.Put("con_bricks", -9.6f, 9.4f, 80f); k.Put("trolley", -9.6f, -4.6f, 130f);
        k.Table("table_plain", 4.4f, 24.4f, -20f, true, donuts, I("Can")); k.Streetlamp(22f, 27f, 200f, halogen, 16f); k.Lamp(2f, 4.6f, 25.6f, 9f, 12f, amber, false); k.Put("tyres", 23.4f, 14.8f); k.Put("con_cone", 24f, 12.6f); k.Put("con_cone", 24f, 5f, 30f); k.Put("con_cone", 24f, -2f, 0f); k.Put("barrier", 22.6f, 9f, 85f); k.Put("con_bricks", 20.4f, 0.4f, 60f); k.Put("con_bricks", 20f, -2f, 95f); k.Hide(21.8f, -0.8f, 1.4f, 1.6f, false); k.Put("container_teal", 20.4f, -6.4f, 14f);
        k.Lamp(28f, 5f, 4f, 11f, 13f, amber, false); k.Camera(23.4f, 3.4f, -11f, 25f);
        k.Bush(-31f, 10f, 0f, 1f); k.Bush(-9.4f, -27f, 0f); k.Bush(-30.4f, -22f, 20f, 1f); k.Bush(1f, -26.8f, 0f); k.Bush(20f, -26.8f, 10f); k.Bush(30.6f, 19.4f, 80f); k.Bush(-5f, -14.6f, 40f, 1f);

        // A city that has already got eight of these
        for (int i = 0; i < 9; i++) { float a = (-100f + i * 25f) * Mathf.Deg2Rad; k.Tower(Mathf.Sin(a) * (58f + i % 3 * 8f), 4f + Mathf.Cos(a) * (56f + i % 2 * 9f), 14f + i % 3 * 4f, 13f, 14f + i * 7 % 5 * 6f, i % 3 == 0 ? "tan" : i % 3 == 1 ? "maroon" : "steel", "charcoal", true); }
        foreach (float x in new[] { -46f, -24f, 0f, 22f, 44f }) k.Tower(x, -52f, 16f, 11f, 10f + Mathf.Abs(x * 0.37f) % 9f, x > 0f ? "cream" : "maroon", "red_dark", true);
        k.Forest(16, 0f, 2f, 42f, 44f, -80f, 80f, "tree", "pine", "tree");
        k.Wild(201, 34, -32f, -24f, 32f, 33f, "grass_tall", "flowers", "grass_tall"); k.Sky(new Rect(-38f, -36f, 76f, 76f), true, false, Weather.EKind.Sunny, Weather.EKind.Breezy, Weather.EKind.Cloudy, Weather.EKind.Rain, Weather.EKind.Fog);
        Getaway truck = k.Vehicle("con_dumper", 28.2f, 8.4f, 180f, new Vector3(0f, 4.3f, -7.4f), "Drive the dumper", "Take the yellow dumper on the haul road, behind the tower on the right.", 0f, 0f, 0f, false, 11f);
        Vector3 door = T(-3f, 0f, -4.2f);
        End(k, "ConstructionSite", truck, k.Point("Checkout", door.x, door.z, 0f), k.Point("Exit", -17.4f, -23.4f, 0f), bag, k.Area(12f, 4f, 9f, 10f), k.Area(-4f, 4f, 7f, 12f), k.Area(-1f, -1f, 9f, 6f), k.Area(17f, -17f, 11f, 11f), k.Area(-15.4f, 22.8f, 10f, 4.4f), k.Area(-26f, 14.6f, 8f, 3.6f), k.Area(-27.6f, 26f, 3f, 9f), k.Area(8f, 26f, 20f, 7f), k.Area(-15f, -8f, 8f, 22f));
    }
}
