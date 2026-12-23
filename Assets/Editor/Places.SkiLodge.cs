using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- a mountain lodge with open arms, late on a snowy afternoon
    public static void SkiLodge()
    {
        PlaceKit k = Begin("SkiLodge", -3f, -26f, 5f);
        Sky("SkiLodge", 16f, 118f, C(1f, 0.80f, 0.66f), 0.85f, C(0.50f, 0.55f, 0.74f), C(0.52f, 0.50f, 0.62f), C(0.44f, 0.46f, 0.58f), C(0.26f, 0.38f, 0.66f), C(0.93f, 0.74f, 0.74f), 0.12f, C(0.86f, 0.80f, 0.86f), 36f, 135f);
        k.Ground(-120f, -120f, 120f, 120f, "white");
        k.Bounds(-34f, -29f, 34f, 34f);
        Hills(k, "white", 105f); foreach (Vector3 m in new[] { V3(-70f, 46f, 112f), V3(-22f, 62f, 128f), V3(34f, 52f, 118f), V3(82f, 40f, 104f) }) { k.Hill(m.x, m.z, m.y * 0.95f, m.y, "steel"); k.Hill(m.x + 3f, m.z - 6f, m.y * 0.72f, m.y * 0.9f, "white"); }
        Vector3 V3(float x, float y, float z) => new Vector3(x, y, z);
        Vector2 P(float x, float z) => new Vector2(x, z);
        Color fire = C(1f, 0.58f, 0.26f), warm = C(1f, 0.82f, 0.56f), cold = C(0.80f, 0.90f, 1f);
        PlaceKit.Gap Door(float from, float to) => PlaceKit.Door(from, to, 2.6f);
        PlaceKit.Gap Win(float from, float to) => PlaceKit.Window(from, to, 0.9f, 2.7f);

        // Trodden paths, ski tracks and the road up from the valley
        k.Path("shirt_blue", 3.2f, P(0f, -34f), P(0f, -9f)); k.Path("shirt_blue", 2.2f, P(-2f, -14f), P(-14f, -19f), P(-27f, -13f), P(-29f, 0f), P(-24f, 8f), P(-15f, 14f), P(-5f, 17f)); k.Path("shirt_blue", 2.2f, P(2f, -14f), P(16f, -18f), P(27.6f, -10f), P(28f, 4f), P(23f, 13f), P(10f, 17f), P(-5f, 17f));
        foreach (float s in new[] { -0.32f, 0.32f }) { k.Path("steel", 0.12f, P(-30.6f + s, 40f), P(-31f + s, 20f), P(-30.4f + s, 0f), P(-31.4f + s, -20f), P(-30f + s, -44f)); k.Path("steel", 0.12f, P(12f + s, 40f), P(16f + s, 28f), P(14f + s, 19f), P(20f + s, 13f)); }
        k.Road(-120f, 120f, -34.6f, 7f); k.Ground(-24f, -31f, 26f, -24.6f, "steel", 0.012f); for (int i = 0; i < 9; i++) k.Ground(-23f + i * 3.4f + (i > 3 ? 12f : 0f), -30.6f, -22.86f + i * 3.4f + (i > 3 ? 12f : 0f), -26.4f, "white", 0.02f);
        k.Put("car_cream", -20.2f, -28f, 2f); k.Put("van", -13.4f, -28f, 181f); k.Put("car_teal", 14.4f, -28.2f, 178f); k.Put("car_red", 21f, -28f, 3f); k.Put("mailbox", 4.4f, -24f, 180f);
        foreach (float x in new[] { -33f, -27f, -21f, -15f, -9f, 9f, 15f, 21f, 27f }) k.Fence(x, -22.6f, x + 4.4f, -22.6f);
        k.Streetlamp(-5f, -23.4f, 180f, warm, 14f); k.Streetlamp(6f, -21.4f, 0f, warm, 14f);

        // The great hall. Its two wings reach forward like arms, and the fire can be seen from both sides
        const float h = 4f;
        k.Wall(-9f, -4f, 9f, -4f, h, "wood_dark", "wood", true, Win(1.2f, 4.4f), Door(7.2f, 10.8f), Win(13.6f, 16.8f));
        k.Wall(9f, -4f, 9f, 5.2f, h, "wood_dark", "wood", true, Door(3.4f, 5.8f)); k.Wall(9f, 5.2f, 9f, 12f, h, "wood_dark", "wood", true, Win(2f, 5.2f));
        k.Wall(9f, 12f, -9f, 12f, h, "wood_dark", "wood", true, Win(1.4f, 4.6f), Door(6.4f, 8.4f), Win(11f, 16f)); k.Wall(-9f, 12f, -9f, 5.2f, h, "wood_dark", "wood", true, Win(1.6f, 4.8f)); k.Wall(-9f, 5.2f, -9f, -4f, h, "wood_dark", "wood", true, Door(3.4f, 5.8f));
        for (int i = 0; i < 10; i++) k.Ground(-8.9f, -3.9f + i * 1.58f, 8.9f, -2.34f + i * 1.58f, i % 2 == 0 ? "wood" : "tan", 0.02f);
        k.Gable(-9f, -4f, 9f, 12f, h, 4.8f, "maroon", "wood_dark"); for (int i = 0; i < 4; i++) { float z = -1.6f + i * 3.8f; k.Box(V3(0f, h + 0.05f, z), V3(17.8f, 0.34f, 0.34f), "wood_dark"); k.Box(V3(0f, h + 2.4f, z), V3(0.3f, 4.6f, 0.3f), "wood_dark"); foreach (int s in new[] { -1, 1 }) k.Box(V3(s * 2.5f, h + 1.5f, z), V3(4.6f, 0.24f, 0.24f), "wood_dark", Quaternion.Euler(0f, 0f, s * 35f)); }
        k.Put("ski_fireplace", 0f, 4f, 0f); k.Box(V3(0f, 7.4f, 4f), V3(1.5f, 4.2f, 1.2f), "steel", null, true); k.Box(V3(0f, 9.5f, 4f), V3(1.8f, 0.24f, 1.5f), "charcoal");
        k.Lamp(0f, 1.1f, 2.4f, 9f, 9f, fire, false); k.Lamp(0f, 1.1f, 5.6f, 9f, 9f, fire, false); foreach (float x in new[] { -6f, 6f }) k.Lamp(x, 3.7f, 4f, 7f, 10f, warm);
        k.Put("sign_ski", 0f, -4.14f, 180f, 3.5f, false); k.Put("ski_moose", 0f, 11.86f, 180f, 3.1f, false); k.Put("ski_moose", -8.86f, 8.6f, 90f, 3.1f, false, 0.8f); k.Put("ski_moose", 8.86f, 8.6f, -90f, 3.1f, false, 0.8f);
        Item mallow = I("Marshmallows"), pretzel = I("Pretzel");
        k.Put("rug", 0f, 1f, 0f, 0.03f, false); k.Put("rug", 0f, 7.6f, 0f, 0.03f, false); k.Put("sofa", -3.6f, 1.2f, 90f); k.Put("sofa", 3.6f, 1.2f, -90f); k.Stand("coffee_table", 0f, 0.6f, 0f, 0.45f, 0.8f, 0f, true, 1f, mallow, I("Lemonade")); k.Put("sofa", -3.8f, 7.6f, 90f); k.Put("chair_red", 2.8f, 6.8f, -110f); k.Put("chair_red", 3f, 8.6f, -70f);
        k.Stand("banquet", -0.6f, 9.2f, 0f, 0.79f, 3.2f, 0.36f, true, 1.1f, mallow, I("Cake"), pretzel);
        k.Counter(6.4f, 9.7f, -90f, 3.6f, 0.8f, 1.05f, "wood_dark", "maroon", false, I("Cookies"), pretzel); k.Put("cork_board", 6.4f, 11.86f, 180f, 1.9f, false, 0.7f); k.Coats(-7.9f, -2.6f, 0f); k.Coats(-7.8f, 10.8f, 0f); k.Put("ski_rack", 6.4f, -3.42f, 0f); k.Put("lamp_floor", -4.4f, 3.4f, 0f); k.Put("lamp_floor", 4.6f, 5.6f, 0f); k.Put("bookshelf", -8.4f, 7f, 90f, 0f, true, 0.8f); k.Put("plant", 8.3f, 2.8f); k.Put("log_seat", 2.6f, 3.6f, 90f, 0f, true, 0.7f); k.Fort(6.6f, 5f, 0f);

        // One wing, drawn in its own directions: u outwards from the hall, v from the back of the wing to the front. side -1 is west, 1 is east
        void Wing(int side, string outer, string floorA, string floorB, PlaceKit.Gap[] front, PlaceKit.Gap[] end, PlaceKit.Gap[] back)
        {
            Vector2 a = P(side * 9f, -4f), b = P(side * 9f, 5.2f), c = P(side * 25.1f, -4.07f), d = P(side * 21.1f, -11f);
            if (side < 0) { k.Wall(d.x, d.y, a.x, a.y, 3.4f, outer, "wood", true, front); k.Wall(b.x, b.y, c.x, c.y, 3.4f, outer, "wood", true, back); k.Wall(c.x, c.y, d.x, d.y, 3.4f, outer, "wood", true, end); }
            else { k.Wall(a.x, a.y, d.x, d.y, 3.4f, outer, "wood", true, front); k.Wall(c.x, c.y, b.x, b.y, 3.4f, outer, "wood", true, back); k.Wall(d.x, d.y, c.x, c.y, 3.4f, outer, "wood", true, end); }
            void Quad(string color, float y, Vector2 p, Vector2 q, Vector2 r, Vector2 s, bool up) { if (side < 0 == up) k.Face(color, V3(p.x, y, p.y), V3(q.x, y, q.y), V3(r.x, y, r.y), V3(s.x, y, s.y)); else k.Face(color, V3(s.x, y, s.y), V3(r.x, y, r.y), V3(q.x, y, q.y), V3(p.x, y, p.y)); }
            // Boards, ceiling and roof; the roof leans back so the snow slides off behind
            for (int i = 0; i < 8; i++) Quad(i % 2 == 0 ? floorA : floorB, 0.02f, Vector2.Lerp(d, a, i / 8f), Vector2.Lerp(c, b, i / 8f), Vector2.Lerp(c, b, (i + 1) / 8f), Vector2.Lerp(d, a, (i + 1) / 8f), true);
            Quad("cream", 3.3f, d, c, b, a, false); Quaternion q0 = Quaternion.Euler(0f, side * 30f, 0f); Vector2 m = (a + b + c + d) / 4f;
            k.Box(V3(m.x, 3.56f, m.y) + q0 * V3(side * 0.5f, 0f, 0f), V3(17.4f, 0.2f, 9f), "maroon", q0); k.Box(V3(m.x, 3.86f, m.y) + q0 * V3(side * 1.4f, 0f, 0f), V3(14.6f, 0.44f, 5.4f), "maroon", q0);
            for (int i = 1; i < 6; i++) { Vector2 e = Vector2.Lerp(d, a, i / 6f); k.Box(V3(e.x, 1.7f, e.y - 0.16f), V3(0.24f, 3.4f, 0.24f), "wood_dark", q0); }
        }
        // West: ski and boot hire. East: the bar with a kitchen behind it
        Wing(-1, "wood_dark", "steel", "tile_b", new[] { Win(1.2f, 4f), Door(6f, 7.8f), Win(9.6f, 12.4f) }, new[] { Win(1.4f, 4f), Door(5f, 6.6f) }, new[] { Win(4f, 7f), Win(11f, 14.4f) });
        Wing(1, "wood_dark", "tan", "wood", new[] { Win(1.6f, 4.6f), Door(6.2f, 8f), Win(9.6f, 12.6f) }, new[] { Win(4.4f, 7f) }, new[] { Door(3.4f, 5f), Win(8f, 12f) });
        // Turned into the wing: u from the hall outwards, v from the middle of the wing towards the back
        Vector3 W(int side, float u, float v) => V3(side * 9f + side * 0.866f * u + side * 0.5f * v, 0f, 0f - 0.5f * u + 0.866f * v);
        void In(int side, string model, float u, float v, float turn, float y = 0f, bool solid = true, float scale = 1f) { Vector3 p = W(side, u, v); k.Put(model, p.x, p.z, side * 30f + turn, y, solid, scale); }
        void Bar(int side, float u, float v, float turn, float length, float height, string body, string top, bool both, params Item[] items) { Vector3 p = W(side, u, v); k.Counter(p.x, p.z, side * 30f + turn, length, 0.75f, height, body, top, both, items); }
        // Hire shop
        Bar(-1, 6.4f, 0.4f, 180f, 4f, 1f, "teal", "wood", false, I("Sneakers"), mallow); In(-1, "ski_rack", 5f, 4f, 180f); In(-1, "ski_rack", 7.6f, 4f, 180f); In(-1, "ski_rack", 14.4f, 4f, 180f); In(-1, "ski_rack", 13f, -3f, 0f); { Vector3 p = W(-1, 11.4f, 0.4f); k.LowShelf(p.x, p.z, 60f, I("Sneakers"), I("Headphones")); p = W(-1, 13.8f, -0.6f); k.Coats(p.x, p.z, -30f); p = W(-1, 2.6f, 2.6f); k.Coats(p.x, p.z, -30f); }
        In(-1, "bench", 4.2f, -2.8f, 0f); In(-1, "ski_snowman", 14.4f, 2f, 200f, 0f, true, 0.6f); In(-1, "poster_yum", 11.6f, 4.38f, 180f, -0.4f, false); In(-1, "trolley", 9.6f, 3f, 70f);
        foreach (float u in new[] { 4f, 11.6f }) { Vector3 p = W(-1, u, 0f); k.Lamp(p.x, 3.2f, p.z, 6f, 9f, cold, true, -30f); }
        // Bar and kitchen
        Bar(1, 4.6f, 0.6f, 180f, 4.4f, 1.05f, "maroon", "cream", false, pretzel, I("Lemonade"), mallow); foreach (float u in new[] { 3.2f, 4.6f, 6f }) In(1, "stool", u, -0.05f, 0f); In(1, "fridge_soda", 3.2f, 3.9f, 180f, 0f, true, 0.7f); In(1, "coffee_table", 3.8f, -2.5f, 0f); In(1, "coffee_table", 11.8f, -2.5f, 0f); In(1, "chair_red", 12.9f, -2.5f, -90f); In(1, "stool", 10.8f, -2.4f, 0f); { Vector3 p = W(1, 15f, -2.5f); k.Coats(p.x, p.z, 30f); }
        { Vector3 a = W(1, 9.4f, -0.2f), b = W(1, 16f, -0.2f), c = W(1, 9.4f, 4.5f); k.Wall(a.x, a.z, b.x, b.z, 3.3f, "wood", "tile_a", true, Door(3.6f, 5.2f)); k.Wall(c.x, c.z, a.x, a.z, 3.3f, "wood", "tile_a", true, Door(1.8f, 3.3f)); }
        In(1, "kitchen", 13.4f, 4f, 180f); Bar(1, 15f, 1.6f, -90f, 1.8f, 0.92f, "steel", "cream", false, pretzel, I("Pie"));
        { Vector3 p = W(1, 4.6f, 0f); k.Lamp(p.x, 3.2f, p.z, 6f, 9f, warm, true, 30f); p = W(1, 12.6f, 1.8f); k.Lamp(p.x, 3.2f, p.z, 6f, 7f, warm, true, 30f); p = W(1, 12.4f, -2.2f); k.Lamp(p.x, 3f, p.z, 4f, 7f, warm, false); k.Camera(W(1, 8.8f, 3.3f).x, 2.9f, W(1, 8.8f, 3.3f).z, 215f); }
        In(1, "board_cup", 5.6f, 4.38f, 180f, 2.3f, false, 0.5f); In(1, "jukebox", 7.4f, 3.9f, 180f);

        // Sun terrace between the arms: deck chairs, fire pit, and snow walls exactly as high as a crouching thief
        k.Path("wood", 1.7f, P(-8f, -6.2f), P(8f, -6.2f)); k.Put("campfire", -5.2f, -11f); k.Lamp(-5.2f, 1.3f, -11f, 9f, 9f, fire, false); foreach (Vector3 s in new[] { V3(-7.4f, 90f, -11f), V3(-5.2f, 0f, -13.2f), V3(-3.2f, 100f, -10.6f) }) k.Put("log_seat", s.x, s.z, s.y);
        k.Stand("picnic", 5.4f, -9.4f, 20f, 0.76f, 1.6f, 0.2f, true, 1.1f, pretzel, I("Cookies")); k.Put("umbrella_teal", 5.4f, -9.4f, 0f, 0f, false); k.Put("picnic", 9.4f, -13f, -15f); k.Put("beach_umbrella", 9.4f, -13f, 0f, 0f, false); foreach (float x in new[] { -11.4f, -13f, -14.6f }) k.Put("lounger", x, -12.6f + (x + 13f) * -0.5f, 200f);
        k.Put("ski_snowman", 3f, -15.6f, 190f); k.Put("ski_snowman", -2.8f, -20f, 150f, 0f, true, 0.75f);
        void SnowWall(float x0, float z0, float x1, float z1, float tall = 1.15f)
        {
            Vector3 a = V3(x0, 0f, z0), b = V3(x1, 0f, z1), d = b - a; int n = Mathf.Max(1, Mathf.RoundToInt(d.magnitude / 0.95f)); Quaternion q = Quaternion.LookRotation(V3(-d.z, 0f, d.x));
            for (int i = 0; i < n; i++) { float w = tall - i % 3 * 0.09f; k.Box(a + d * ((i + 0.5f) / n) + Vector3.up * w * 0.5f, V3(d.magnitude / n - 0.03f, w, 0.52f - i % 2 * 0.06f), i % 2 == 0 ? "white" : "shirt_blue", q); }
            k.Collider(a + d * 0.5f + Vector3.up * tall * 0.5f, V3(d.magnitude, tall, 0.52f), q);
        }
        // Snowball battlefield in the south-west
        SnowWall(-22f, -18f, -17.4f, -16.6f); SnowWall(-14.6f, -16f, -10f, -17.4f); SnowWall(-25.6f, -15.4f, -24.2f, -19.6f); SnowWall(-18.6f, -20.6f, -12.6f, -20.4f); k.Hide(-20f, -18.5f, 3.6f, 1.3f, false, 17f); k.Hide(-12.4f, -18f, 3.4f, 1.3f, false, -17f); k.Hide(-26f, -17.6f, 1.3f, 3.2f, false, -18f); foreach (Vector3 b in new[] { V3(-16f, 0.3f, -18.4f), V3(-15.6f, 0.24f, -18f), V3(-22.4f, 0.28f, -16.2f), V3(-11f, 0.26f, -15.4f) }) k.Hill(b.x, b.z, b.y, b.y * 1.6f, "white");
        // And a labyrinth of drifts in the south-east, where the ski school hides from its teacher
        SnowWall(12f, -19.6f, 18f, -19.6f); SnowWall(18f, -19.6f, 18f, -16.4f); SnowWall(14.6f, -16.4f, 14.6f, -14f); SnowWall(21f, -20.6f, 21f, -14.6f); SnowWall(21f, -14.6f, 24.6f, -14.6f); SnowWall(24.6f, -20.8f, 28.4f, -18.6f); k.Hide(16f, -18.4f, 3f, 1.5f, false); k.Hide(22.4f, -16f, 1.8f, 1.8f, false); k.Put("board_wanted", 12f, -20.2f, 180f, 1.3f, false, 0.4f);
        foreach (Vector3 c in new[] { V3(26.4f, 10f, -14.4f), V3(28.6f, 40f, -12f), V3(26.6f, 0f, -9f) }) k.Put("con_cone", c.x, c.z, c.y);

        // Sauna in the woods: hot room, cold room, and a tub that steams
        k.Wall(-24f, 14f, -14f, 14f, 3.2f, "brown", "wood", true, Door(2f, 3.6f), PlaceKit.Window(6.4f, 8.4f, 1.6f, 2.4f)); k.Wall(-14f, 14f, -14f, 20f, 3.2f, "brown", "wood", true, Door(2.2f, 3.8f)); k.Wall(-14f, 20f, -24f, 20f, 3.2f, "brown", "wood", true, PlaceKit.Window(1.4f, 3f, 1.6f, 2.4f)); k.Wall(-24f, 20f, -24f, 14f, 3.2f, "brown", "wood", true); k.Room(-24f, 14f, -14f, 20f, 2.8f, 1f, "wood", "tan", "wood", "maroon");
        k.Wall(-19f, 14f, -19f, 20f, 2.8f, "wood", "tan", true, Door(3.4f, 5f)); for (int i = 0; i < 9; i++) { k.Box(V3(-19f, 0.18f + i * 0.33f, 13.86f), V3(10.4f, 0.16f, 0.12f), i % 2 == 0 ? "wood_dark" : "wood"); }
        k.Box(V3(-15.6f, 0.25f, 19.2f), V3(3f, 0.5f, 1.4f), "tan", null, true); k.Box(V3(-15.6f, 0.75f, 19.6f), V3(3f, 0.5f, 0.6f), "tan", null, true); k.Box(V3(-18.2f, 0.45f, 14.8f), V3(0.9f, 0.9f, 0.9f), "charcoal", null, true); for (int i = 0; i < 9; i++) k.Hill(-18.5f + i % 3 * 0.3f, 14.5f + i / 3 * 0.3f, 0.16f, 1.02f + i % 2 * 0.05f, i % 2 == 0 ? "grey" : "steel"); k.Lamp(-17.6f, 1.6f, 15.8f, 7f, 6f, fire, false); k.Counter(-15.2f, 14.9f, 0f, 1.6f, 0.6f, 0.8f, "wood_dark", "tan", false, mallow);
        k.Coats(-22.8f, 18.9f, 180f); k.Put("bench", -20.4f, 19.4f, 180f); k.Put("wardrobe", -23.3f, 17f, 90f); k.Put("sneakers", -20.4f, 18.6f, 30f, 0.02f, false); k.Put("water_cooler", -19.6f, 14.6f, 0f); k.Lamp(-21.6f, 2.7f, 17f, 5f, 7f, warm);
        k.Disc(-10f, 20.6f, 2.6f, 2.6f, "wood", 0.02f, 0.02f); for (int i = 0; i < 14; i++) { float a = i * Mathf.PI / 7f; k.Box(V3(-10f + Mathf.Sin(a) * 1.7f, 0.5f, 20.6f + Mathf.Cos(a) * 1.7f), V3(0.78f, 1f, 0.14f), i % 2 == 0 ? "wood_dark" : "wood", Quaternion.Euler(0f, a * Mathf.Rad2Deg, 0f)); } k.Disc(-10f, 20.6f, 1.66f, 1.66f, "teal", 0.86f, 0.01f); k.Collider(V3(-10f, 0.5f, 20.6f), V3(3.2f, 1f, 3.2f), Quaternion.identity); k.Lamp(-10f, 1.7f, 20.6f, 6f, 7f, C(0.5f, 0.95f, 1f), false);
        k.Bush(-26f, 11.6f, 40f); k.Fort(-12f, 25.6f, 20f); k.Put("log_seat", -21f, 22f, 90f); foreach (float x in new[] { -23f, -21.6f }) k.Put("barrel_red", x, 21.4f);

        // Lift station: a hall open to the north, with one gondola that has been waiting for you since Tuesday
        k.Wall(16f, 17f, 29f, 17f, h, "red_dark", "cream", true, Win(1f, 4f), Door(5.4f, 7.8f), Win(9.4f, 12f)); k.Wall(29f, 17f, 29f, 26f, h, "red_dark", "cream", true, Door(3f, 4.6f)); k.Wall(16f, 26f, 16f, 17f, h, "red_dark", "cream", true, Win(1.4f, 3.6f), Door(5f, 6.8f)); foreach (float x in new[] { 16f, 20.4f, 24.8f, 29f }) k.Box(V3(x, 2f, 26f), V3(0.5f, 4f, 0.5f), "wood_dark", null, true);
        k.Tiles(16.1f, 17.1f, 28.9f, 25.9f, 1.3f, "steel", "grey"); k.Slab(15.4f, 16.4f, 29.6f, 19.6f, 4.1f, 0.2f, "maroon"); k.Slab(15.4f, 19.6f, 19f, 26.6f, 4.1f, 0.2f, "maroon"); k.Slab(27f, 19.6f, 29.6f, 26.6f, 4.1f, 0.2f, "maroon");
        const float liftX = 23f; k.Put("ski_gondola", liftX - 2.2f, 23.4f, 0f); k.Put("ski_gondola", liftX + 2.2f, 21.6f, 0f, 0.5f, false); k.Collider(V3(liftX + 2.2f, 1.4f, 21.6f), V3(1.7f, 2.8f, 1.7f), Quaternion.identity); for (int i = 0; i < 12; i++) { float a = i * Mathf.PI / 6f; k.Box(V3(liftX + Mathf.Sin(a) * 2.2f, 4.7f, 19.4f + Mathf.Cos(a) * 2.2f), V3(1.2f, 0.22f, 0.24f), "mustard", Quaternion.Euler(0f, a * Mathf.Rad2Deg, 0f)); k.Box(V3(liftX + Mathf.Sin(a) * 1.1f, 4.7f, 19.4f + Mathf.Cos(a) * 1.1f), V3(0.12f, 0.12f, 2.1f), "steel", Quaternion.Euler(0f, a * Mathf.Rad2Deg, 0f)); } k.Box(V3(liftX, 4.6f, 19.4f), V3(0.6f, 1f, 0.6f), "ink");
        void Cable(Vector3 a, Vector3 b) => k.Box((a + b) / 2f, V3(0.06f, 0.06f, (b - a).magnitude), "ink", Quaternion.LookRotation(b - a));
        foreach (int s in new[] { -1, 1 }) { float x = liftX + s * 2.2f; Cable(V3(x, 4.7f, 19.4f), V3(x, 8.7f, 40f)); Cable(V3(x, 8.7f, 40f), V3(x, 22f, 74f)); Cable(V3(x, 22f, 74f), V3(x, 40f, 112f)); }
        k.Put("ski_pylon", liftX, 40f, 0f); k.Put("ski_pylon", liftX, 74f, 0f, 13.3f, false); k.Box(V3(liftX, 6.6f, 74f), V3(1.2f, 14f, 1.2f), "steel"); k.Put("ski_gondola", liftX - 2.2f, 57f, 0f, 11.2f, false); k.Put("ski_gondola", liftX + 2.2f, 90f, 0f, 25.4f, false);
        k.Counter(18f, 19.6f, 90f, 2.6f, 0.7f, 1f, "red_dark", "cream", false, pretzel, I("Candy")); k.Put("ski_rack", 27.4f, 17.7f, 0f); k.Coats(27.8f, 24.4f, -90f); k.Put("vending", 28.4f, 22.8f, -90f); k.Put("rope_post", 21.2f, 19.8f); k.Put("rope_post", 23f, 19.8f); k.Put("board_camera", 26f, 16.86f, 180f, 2.9f, false, 0.5f); k.Lamp(18.4f, 3.7f, 21f, 7f, 9f, cold); k.Lamp(26f, 3.7f, 18.6f, 6f, 8f, cold); k.Camera(16.4f, 3.2f, 25.4f, 140f);

        // Ski patrol hut behind the hall: the bag hangs here, next to the marshmallow reserve
        k.Wall(1f, 21f, 9f, 21f, 3.2f, "red_dark", "wall", true, Door(1f, 2.6f), PlaceKit.Window(4.4f, 6.8f, 1f, 2.4f)); k.Wall(9f, 21f, 9f, 27f, 3.2f, "red_dark", "wall", true, Door(3f, 4.6f)); k.Wall(9f, 27f, 1f, 27f, 3.2f, "red_dark", "wall", true); k.Wall(1f, 27f, 1f, 21f, 3.2f, "red_dark", "wall", true, PlaceKit.Window(2f, 4f, 1f, 2.4f)); k.Room(1f, 21f, 9f, 27f, 2.8f, 1f, "tile_b", "steel", "white", "maroon"); k.Box(V3(5f, 3.9f, 20.9f), V3(0.36f, 1.2f, 0.1f), "white"); k.Box(V3(5f, 3.9f, 20.9f), V3(1.2f, 0.36f, 0.12f), "white");
        k.Put("desk", 5.4f, 25.8f, 180f); BagPickup bag = k.Bag(5.2f, 1f, 25.8f); k.Put("bed", 2.2f, 25.2f, 180f, 0f, true, 0.85f); k.Table("table_plain", 5.4f, 22.6f, 0f, false, mallow, I("Honey")); k.Coats(7.9f, 25.9f, 180f); k.Lamp(5f, 2.7f, 24f, 6f, 9f, warm);
        k.Put("ski_sled", -2.4f, 24.4f, 40f); k.Fort(-3.6f, 28.6f, -10f); k.Put("crate", 10.2f, 22f, 15f); k.Put("ski_rack", 5f, 27.6f, 0f);

        // Pistes with little gates, trees and lamps
        for (int i = 0; i < 6; i++) { float x = i % 2 == 0 ? -32.6f : -28.4f, z = 15f - i * 5.4f; k.Box(V3(x, 0.8f, z), V3(0.06f, 1.6f, 0.06f), "ink"); k.Box(V3(x + 0.4f, 1.3f, z), V3(0.8f, 0.5f, 0.04f), i % 2 == 0 ? "red" : "iris_blue"); }
        k.Box(V3(-30.6f, 3.1f, 26.6f), V3(5.4f, 0.8f, 0.14f), "red"); foreach (float x in new[] { -33.2f, -28f }) k.Box(V3(x, 1.75f, 26.6f), V3(0.2f, 3.5f, 0.2f), "wood_dark", null, true); for (int i = 0; i < 9; i++) k.Box(V3(-32.9f + i * 0.58f, 3.1f, 26.52f), V3(0.29f, 0.8f, 0.04f), "white");
        foreach (Vector3 t in new[] { V3(-32.6f, 1f, -20f), V3(-28f, 1.1f, 27.4f), V3(-25f, 0.9f, 24.6f), V3(-17f, 1.1f, 27f), V3(-10.6f, 1f, 15.4f), V3(-19f, 0.9f, 7f), V3(-23f, 0.8f, 3.4f), V3(-14.6f, 0.8f, 8f), V3(13.6f, 1f, 11f), V3(18f, 0.9f, 6.6f), V3(31.6f, 1.1f, 10f), V3(30.8f, 0.9f, -2f), V3(32f, 1f, -22f), V3(12f, 1f, 28f), V3(31.6f, 0.9f, 28f), V3(-4f, 0.9f, 31.6f), V3(24f, 0.7f, 3f), V3(29f, 0.8f, -7f) }) k.Tree("pine_snow", t.x, t.z, t.y);
        k.Streetlamp(-26.4f, -10f, 60f, warm, 14f); k.Streetlamp(12.4f, 15f, 200f, warm, 14f); k.Streetlamp(-12.4f, 11.6f, 160f, warm, 12f); k.Bush(13f, 20.6f, 90f, 1f); k.Bush(20.6f, 10f, 10f, 1f); k.Bush(-17f, 4.4f, 60f, 1f); k.Bush(28.4f, -16.4f, 0f, 1f); k.Bush(-31f, -8f, 90f, 1f); k.Bush(29.6f, 13.4f, 0f, 1f); k.Fort(31f, 5.6f, 80f); k.Put("bench", 25.8f, 6.6f, 100f); k.Bush(3.4f, -19.4f, 80f, 1f); k.Bush(-9.4f, -8.6f, 20f, 1f); k.Fort(12.4f, -9.8f, 30f); k.Bush(21.6f, 30.6f, 10f); k.Fort(-24.6f, 30.6f, 0f);
        k.Table("stall_counter", 25.8f, -0.6f, 100f, false, I("Donuts"), pretzel);

        k.Forest(45, 0f, 2f, 42f, 40f, -125f, 125f, "pine_snow", "pine_snow", "pine");
        k.Sky(new Rect(-38f, -34f, 76f, 72f), false, false, Weather.EKind.Snow, Weather.EKind.Snow, Weather.EKind.Cloudy, Weather.EKind.Sunny, Weather.EKind.Fog);
        Getaway sled = k.Vehicle("ski_sled", -30.6f, 23.6f, 180f, V3(0f, 2.3f, -4.6f), "Ride the sled", "Take the red sled at the start gate, behind the sauna.", 0f, 0f, 0f, false, 14f);
        End(k, "SkiLodge", sled, k.Point("Checkout", 0f, -1.6f, 180f), k.Point("Exit", 0f, -21f, 0f), bag, k.Area(0f, -0.4f, 14f, 6f), k.Area(0f, 8f, 13f, 6f), k.Area(0f, -10f, 14f, 8f), k.Area(-13.4f, -4.4f, 8f, 4f), k.Area(15f, -4.6f, 9f, 4f), k.Area(-21.4f, 16.4f, 3.6f, 3.2f), k.Area(-16.6f, 17.4f, 3f, 2.6f), k.Area(22f, 18.6f, 10f, 2.6f), k.Area(-3f, 17f, 20f, 5f), k.Area(27f, 0f, 6f, 16f), k.Area(-26f, 4f, 7f, 14f), k.Area(5f, 24f, 6f, 4f));
    }
}
