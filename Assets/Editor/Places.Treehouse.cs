using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- the Treehouse Club: a ring of planks round a very old tree, at firefly time
    public static void Treehouse()
    {
        PlaceKit k = Begin("Treehouse", -3.4f, -24.2f, 8f);
        Sky("Treehouse", 12f, 118f, C(1f, 0.66f, 0.62f), 0.75f, C(0.34f, 0.36f, 0.56f), C(0.38f, 0.34f, 0.44f), C(0.20f, 0.24f, 0.22f), C(0.10f, 0.14f, 0.36f), C(0.56f, 0.38f, 0.56f), 0.45f, C(0.62f, 0.50f, 0.62f), 30f, 125f);
        k.Ground(-120f, -120f, 120f, 120f, "leaf"); k.Bounds(-33f, -27f, 34f, 35f); Hills(k, "leaf_dark", 104f);
        Color lantern = C(1f, 0.74f, 0.40f), pink = C(1f, 0.58f, 0.55f);
        const float tz = 8f, R = 9f;
        Vector2 V(float x, float z) => new Vector2(x, z);
        Vector3 On(float angle, float radius, float y = 0f) => new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad) * radius, y, tz + Mathf.Sin(angle * Mathf.Deg2Rad) * radius);        // angle counted from the east, anticlockwise

        // The creek winds along the south side. Three ways over: a plank, a log bridge and stepping stones
        float Creek(float x) => -10.6f + 1.9f * Mathf.Sin(x * 0.13f + 0.5f) + 0.6f * Mathf.Sin(x * 0.37f);
        float[] crossings = { -18f, 0f, 18f };
        for (float x = -120f; x < 120f; x += 2f)
        {
            float a = Creek(x), b = Creek(x + 2f);
            void Strip(string color, float y, float half) => k.Face(color, new Vector3(x, y, a - half), new Vector3(x, y, a + half), new Vector3(x + 2f, y, b + half), new Vector3(x + 2f, y, b - half));
            Strip("soil", 0.012f, 2.5f); Strip("teal", 0.022f, 1.7f); Strip("shirt_blue", 0.026f, 0.5f + 0.35f * Mathf.Sin(x * 0.9f)); if (Mathf.Abs(x) < 50f) k.NoGrass(x, Mathf.Min(a, b) - 2f, x + 2f, Mathf.Max(a, b) + 2f);
            bool open = false; foreach (float c in crossings) open |= x + 1f > c - 2f && x + 1f < c + 2f;
            if (!open && Mathf.Abs(x) < 38f) k.Collider(new Vector3(x + 1f, 1f, (a + b) / 2f), new Vector3(2f, 4f, 3.2f), Quaternion.identity, 2);
        }
        foreach (float c in crossings)
        {
            float z = Creek(c);
            if (c > 10f) { for (int i = 0; i < 7; i++) k.Disc(c - 0.9f + i % 2 * 1.5f + i % 3 * 0.2f, z - 1.9f + i * 0.62f, 0.62f, 0.55f, i % 2 == 0 ? "grey" : "steel", 0.06f, 0.1f); continue; }
            for (int i = 0; i < 9; i++) k.Box(new Vector3(c + i % 2 * 0.08f, 0.05f, z - 2.2f + i * 0.55f), new Vector3(3.3f, 0.07f, 0.48f), i % 3 == 0 ? "tan" : "wood");
            foreach (int s in new[] { -1, 1 }) { foreach (int e in new[] { -1, 0, 1 }) k.Box(new Vector3(c + s * 1.75f, 0.55f, z + e * 2.1f), new Vector3(0.14f, 1.1f, 0.14f), "wood_dark", null, true); k.Box(new Vector3(c + s * 1.75f, 1.02f, z), new Vector3(0.09f, 0.09f, 4.4f), "tan"); }
        }

        // Paths through the ferns
        k.Path("soil", 2f, V(-2f, -30f), V(-3f, -20f), V(0f, -13f), V(0f, -3f)); k.Path("soil", 1.6f, V(-3f, -20f), V(-13f, -18f), V(-18f, -13f), V(-19f, -4f), V(-21f, 4f)); k.Path("soil", 1.6f, V(-3f, -20f), V(9f, -19.5f), V(18f, -14f), V(20f, -5f), V(21f, 0f));
        k.Path("soil", 1.6f, V(-21f, 4f), V(-10f, 11f)); k.Path("soil", 1.5f, V(-21f, 4f), V(-19f, 17f), V(-13f, 25f), V(0f, 25.6f), V(8f, 21f), V(15f, 23f)); k.Path("soil", 1.6f, V(5.4f, 15.4f), V(8f, 21f)); k.Path("soil", 1.6f, V(21f, 0f), V(22f, 11f), V(18f, 22f)); k.Path("tan", 3.2f, V(13f, 24f), V(26f, 22.4f), V(44f, 18f), V(96f, -2f));
        k.Disc(-22f, 4f, 5.6f, 5.6f, "soil", 0.011f, 0.06f); k.Disc(22f, 1f, 5.2f, 5.2f, "soil", 0.011f, 0.06f); k.Disc(0f, tz, R + 0.6f, R + 0.6f, "tan", 0.018f, 0f);

        // The tree itself
        k.Put("tree_giant", 0f, tz, 180f, 0f, false); foreach (float a in new[] { 0f, 45f }) k.Collider(new Vector3(0f, 3f, tz), new Vector3(3.7f, 6f, 3.7f), Quaternion.Euler(0f, a, 0f)); k.Collider(new Vector3(0f, 0.9f, tz - 1.9f), new Vector3(1.6f, 1.8f, 0.8f), Quaternion.identity);

        // The fort: ten crooked sides, four ways in, five bays round the trunk
        string[] paint = { "wood", "tan", "teal", "wood", "red", "tan", "wood", "mustard", "wood_dark", "tan" };
        for (int i = 0; i < 10; i++)
        {
            float a0 = i * 36f, high = 2.52f + i * 7 % 4 * 0.10f; Vector3 a = On(a0, R), b = On(a0 + 36f, R);
            PlaceKit.Gap[] gaps = i == 7 ? new[] { PlaceKit.Door(1.6f, 4f, 2.4f) } : i == 1 ? new[] { PlaceKit.Door(1.7f, 3.7f, 2.4f) } : i == 4 ? new[] { PlaceKit.Door(1.9f, 3.9f, 2.4f) } : i == 9 ? new[] { PlaceKit.Door(2.2f, 4.2f, 2.4f) } : new PlaceKit.Gap[0];
            k.Wall(a.x, a.z, b.x, b.z, high, "wood_dark", "wood", false, gaps);
            Vector3 along = (b - a).normalized, outward = (On(a0 + 18f, 1f) - On(a0 + 18f, 0f)); Quaternion q = Quaternion.LookRotation(outward);
            for (int j = 0; j < 14; j++)        // odd planks nailed on, some of them pointed
            {
                float u = 0.25f + j * 0.39f; bool gap = false; foreach (PlaceKit.Gap g in gaps) gap |= u > g.From - 0.15f && u < g.To + 0.15f; if (gap) continue;
                float tall = high + 0.1f + (i * 3 + j * 5) % 7 * 0.09f; k.Box(a + along * u + outward * 0.16f + Vector3.up * tall / 2f, new Vector3(0.36f, tall, 0.07f), (i * 5 + j * 3) % 11 == 0 ? paint[i] : (i + j) % 3 == 0 ? "tan" : "wood", q * Quaternion.Euler(0f, 0f, (i * 7 + j * 11) % 5 - 2f));
            }
            k.Box(a + Vector3.up * 1.6f, new Vector3(0.3f, 3.2f, 0.3f), "brown", Quaternion.Euler(0f, i * 20f, 0f)); k.Box(a + Vector3.up * 3.3f, new Vector3(0.36f, 0.3f, 0.36f), i % 2 == 0 ? "red" : "mustard", Quaternion.Euler(0f, i * 20f + 45f, 0f));
        }
        foreach (float a in new[] { 18f, 90f, 144f, 216f, 324f }) { Vector3 o = On(a, R - 0.1f), n = On(a, 5f); k.Wall(n.x, n.z, o.x, o.z, 2f, "wood", "tan", false); k.Box(n + Vector3.up * 1.2f, new Vector3(0.28f, 2.4f, 0.28f), "brown", Quaternion.Euler(0f, a, 0f)); }
        void Tarp(float angle, float radius, float wide, float deep, string color, float tilt) => k.Box(On(angle, radius, 2.72f), new Vector3(wide, 0.05f, deep), color, Quaternion.Euler(0f, 90f - angle, 0f) * Quaternion.Euler(tilt, 0f, 0f), true);
        Tarp(-9f, 7.1f, 6.2f, 4f, "teal", 5f); Tarp(117f, 7.1f, 6f, 4f, "red_dark", 4f); Tarp(54f, 7.4f, 4.6f, 2.8f, "mustard", 6f);

        // South bay, behind the main gate: the password desk and the first pillow fort
        Vector3 p = On(301f, 6.6f); k.Stand("spool_table", p.x, p.z, 20f, 0.74f, 1.0f, 0.36f, true, 1f, I("Candy"), I("Cookies"));
        p = On(236f, 6.9f); k.Put("pillow_fort", p.x, p.z, 30f, 0f, false, 0.95f); k.Hide(p.x, p.z, 1.6f, 2f, false, 30f);
        // East bay: the snack store, under the teal tarp
        p = On(-19f, 7.7f); k.Counter(p.x, p.z, 289f, 2.4f, 0.8f, 0.9f, "tan", "wood", false, I("Cookies"), I("Marshmallows")); p = On(3f, 7.8f); k.LowShelf(p.x, p.z, -93f, I("Crisps"), I("Cookies"), I("Soda"));
        // North-east bay: the garage, where the racing cart was built
        p = On(76f, 7.6f); k.Table("table_plain", p.x, p.z, 194f, false, I("ToyRobot"), I("Soda")); p = On(28f, 7.8f); k.Put("tyres", p.x, p.z); p = On(33f, 6.6f); k.Put("crate", p.x, p.z, 20f); k.Put("barrel_red", On(84f, 5.6f).x, On(84f, 5.6f).z);
        // North-west bay: comics and a second pillow fort; west bay: beds, sort of
        p = On(113f, 7.0f); k.Put("pillow_fort", p.x, p.z, 157f, 0f, false); k.Hide(p.x, p.z, 1.6f, 2f, false, 157f); p = On(136f, 7.9f); k.Put("bookshelf", p.x, p.z, 130f, 0f, true, 0.8f); p = On(97f, 5.2f); k.Put("rug", p.x, p.z, 0f, 0.025f, false, 0.7f);
        p = On(186f, 7.7f); k.Table("table_farm", p.x, p.z, 72f, false, I("Cookies"), I("ChocolateBar")); p = On(150f, 8f); k.Put("cooler", p.x, p.z, 60f); p = On(207f, 7.5f); k.Put("arcade", p.x, p.z, 63f, 0f, true, 0.8f);
        foreach (float a in new[] { 252f, 340f, 45f, 118f, 188f }) { Vector3 l = On(a, 5.4f, 2.3f); k.Lamp(l.x, 2.5f, l.z, 7f, 8f, a == 118f ? pink : lantern, false); k.Box(l, new Vector3(0.24f, 0.34f, 0.24f), "mustard", Quaternion.Euler(0f, a, 0f)); k.Box(l + Vector3.up * 0.55f, new Vector3(0.02f, 0.8f, 0.02f), "ink"); }
        k.Lamp(-1f, 6.4f, tz - 3.4f, 12f, 11f, lantern, false);        // the hut's window, high up

        // West clearing: swings. East clearing: a fire and a feast
        k.Put("tyre_swing", -23.4f, 6.2f, 75f, 0f, false); foreach (int s in new[] { -1, 1 }) { Vector3 q = new Vector3(-23.4f, 1f, 6.2f) + Quaternion.Euler(0f, 75f, 0f) * new Vector3(s * 1.55f, 0f, 0f); k.Collider(q, new Vector3(0.3f, 2f, 1.8f), Quaternion.Euler(0f, 75f, 0f)); } k.KeepOut(k.Point("Swing", -23.4f, 6.2f, 75f), Vector3.up, new Vector3(3.6f, 2.4f, 2.4f));
        k.Put("tyre_swing", -25.6f, -3.6f, 20f, 0f, false); foreach (int s in new[] { -1, 1 }) { Vector3 q = new Vector3(-25.6f, 1f, -3.6f) + Quaternion.Euler(0f, 20f, 0f) * new Vector3(s * 1.55f, 0f, 0f); k.Collider(q, new Vector3(0.3f, 2f, 1.8f), Quaternion.Euler(0f, 20f, 0f)); } k.KeepOut(k.Point("Swing", -25.6f, -3.6f, 20f), Vector3.up, new Vector3(3.6f, 2.4f, 2.4f));
        k.Stand("picnic", -18.4f, -0.4f, 60f, 0.76f, 1.6f, 0.2f, true, 1.1f, I("Cookies"), I("Lemonade")); k.Put("bunting", -20.4f, 9.4f, 25f, 0f, false); k.Put("teddy", -27.6f, 1.6f, 80f, 0f, true, 2.4f); k.Lamp(-21f, 3.4f, 3.4f, 8f, 11f, pink, false);
        k.Put("campfire", 22f, 1f, 0f); k.Lamp(22f, 1.9f, 1f, 9f, 10f, C(1f, 0.56f, 0.26f), false); foreach (float a in new[] { 20f, 118f, 205f, 290f }) { Vector3 q = Quaternion.Euler(0f, a, 0f) * Vector3.forward * 2.7f; k.Put("log_seat", 22f + q.x, 1f + q.z, a); }
        k.Table("table_farm", 26.6f, -3.8f, -48f, true, I("Marshmallows"), I("Cookies")); k.Put("tent_camp_teal", 28f, 5.6f, 236f); k.Put("lights_string", 21.6f, 7.4f, 10f, 0f, false); k.Put("cooler", 24.8f, 5.4f, 200f);

        // The way in: a hole in the garden fence, a warning, and the lookout's den
        k.Fence(-32.4f, -26.4f, -4f, -26.4f); k.Fence(0f, -26.4f, 33.4f, -26.4f); k.Put("sign_club", -3.6f, -14.6f, 172f); k.Put("bicycle", -7.6f, -22.6f, 70f); k.Put("bicycle", -8.4f, -21.4f, 95f); k.Put("crate", 3.6f, -24.6f, 20f); k.Put("lamp_floor", 0.8f, -25.2f, 0f, 0f, true, 1.1f); k.Lamp(0.8f, 2.4f, -24.4f, 6f, 9f, lantern, false);
        k.Put("sign_corn", 12.2f, 20.2f, 210f); k.Put("log_seat", -9.6f, 27.6f, 10f); k.Put("pillow_fort", -23.6f, 22.4f, 130f, 0f, false, 1.05f); k.Hide(-23.6f, 22.4f, 1.7f, 2.1f, false, 130f); k.Lamp(-22f, 2.6f, 20.8f, 6f, 9f, pink, false); k.Stand("spool_table", -19.2f, 25.6f, 0f, 0.74f, 1.0f, 0.36f, true, 1f, I("Cookies"), I("Crisps"));
        for (int i = 0; i < 6; i++) k.Put("hay", 27.4f + i * 1.25f, 25.6f - i * 0.3f, 14f); for (int i = 0; i < 6; i++) k.Put("hay", 25.6f + i * 1.25f, 19.0f - i * 0.3f, 14f); k.Put("bunting", 22.4f, 23f, 100f, 0f, false); k.Put("tyres", 12.2f, 26.8f); k.Put("tyres", 13.0f, 27.3f); k.Lamp(18f, 3.6f, 25.4f, 8f, 11f, lantern, false); k.Put("lights_string", 17.4f, 26.6f, -8f, 0f, false);

        // Ferns, bushes, trees
        foreach (Vector3 b in new[] { new Vector3(-6.4f, 20f, -17.2f), new Vector3(5.6f, 0f, -16.4f), new Vector3(-13.2f, 95f, -15.6f), new Vector3(13.6f, 40f, -14.6f), new Vector3(-5.6f, 10f, -5.0f), new Vector3(6.4f, 160f, -4.4f), new Vector3(-14.6f, 80f, -5.6f), new Vector3(14.4f, 90f, 3.4f), new Vector3(14.6f, 90f, -6.0f), new Vector3(-14.6f, 90f, 15.4f), new Vector3(3.4f, 0f, 28.6f), new Vector3(14.2f, 70f, 14.6f), new Vector3(26.4f, 20f, 13.4f), new Vector3(24.6f, 10f, -19.4f), new Vector3(-25.4f, 0f, -20.4f), new Vector3(-30.6f, 90f, -5.6f), new Vector3(22.6f, 0f, 28.6f), new Vector3(30.6f, 100f, 16.4f) }) k.Bush(b.x, b.z, b.y);
        void Ferns(float x, float z, float turn, bool tall) { for (int i = -1; i < 2; i++) { Vector3 q = Quaternion.Euler(0f, turn, 0f) * new Vector3(i * 1.2f, 0f, i % 2 * 0.35f); k.Put("grass_tall", x + q.x, z + q.z, turn + i * 80f, 0f, false, tall ? 1.8f : 1.3f); } k.Hide(x, z, 3.8f, 2f, tall, turn); }
        Ferns(-28.4f, 11.6f, 80f, true); Ferns(-5.4f, 22.2f, 10f, true); Ferns(29.4f, -7.6f, 8f, true); Ferns(9.8f, -23.4f, 5f, false); Ferns(-16f, -23.6f, -6f, false); Ferns(-29.4f, 28.8f, 40f, false); Ferns(10.6f, 30.6f, 0f, false);
        foreach (Vector3 t in new[] { new Vector3(-9.6f, 1.2f, -19.2f), new Vector3(8.2f, 1.1f, -5.4f), new Vector3(-9.4f, 1.3f, -7.8f), new Vector3(-28.8f, 1.2f, -13.4f), new Vector3(28.4f, 1.3f, -15.6f), new Vector3(-13.4f, 1f, 0.6f), new Vector3(15.6f, 1.2f, 9.4f), new Vector3(-28.6f, 1.3f, 18.4f), new Vector3(-16.4f, 1.1f, 29.8f), new Vector3(6.4f, 1.3f, 25.0f), new Vector3(29.8f, 1.1f, 30.6f), new Vector3(20f, 1.2f, 31f), new Vector3(16.4f, 1f, -22.6f), new Vector3(-20.6f, 1.2f, 11.8f) }) k.Tree((int)Mathf.Abs(t.x) % 3 == 0 ? "tree" : "pine", t.x, t.z, t.y);
        foreach (float x in new[] { -24f, -4f, 17f }) k.NoTrees(x - 8f, -50f, x + 8f, -36.5f);
        k.Forest(30, 0f, 4f, 37f, 34f, 116f, 424f, "pine", "tree", "pine");
        foreach (float x in new[] { -24f, -4f, 17f }) { k.Box(new Vector3(x, 1.7f, -43f), new Vector3(11f, 3.4f, 8f), "cream"); k.Gable(x - 5.5f, -47f, x + 5.5f, -39f, 3.4f, 3f, "maroon", "cream"); foreach (int s in new[] { -1, 1 }) k.Box(new Vector3(x + s * 2.8f, 1.7f, -38.95f), new Vector3(1.8f, 1.2f, 0.1f), "mustard"); }        // home, with the lights on
        k.Wild(241, 90, -32f, -26f, 33f, 34f, "grass_tall", "flowers", "grass_tall"); k.Wild(242, 25, -50f, 36f, 50f, 60f, "grass_tall", "bush");
        k.Lawn(-46f, -46f, 48f, 48f, 0.28f, "leaf", "leaf_dark"); k.Sky(new Rect(-39f, -33f, 80f, 74f), true, false, Weather.EKind.Sunny, Weather.EKind.Breezy, Weather.EKind.Fog, Weather.EKind.Rain);
        Getaway cart = k.Vehicle("soapbox_cart", 17.6f, 23.4f, 98f, new Vector3(0f, 1.75f, -2.3f), "Roll off", "Take the soapbox cart on the race track behind the fort.", 1.5f, 0f, 0f, false, 12f);
        End(k, "Treehouse", cart, k.Point("Checkout", 1.4f, 0.8f, 20f), k.Point("Exit", -2f, -23f, 0f), null, k.Area(0f, 2.8f, 7f, 2.6f), k.Area(-22f, 2f, 9f, 9f), k.Area(20.6f, -3.4f, 7f, 2f), k.Area(0f, -20f, 24f, 3f), k.Area(0f, 25.6f, 22f, 3f), k.Area(4.6f, 11.4f, 2f, 3f), k.Area(-5.4f, 9f, 2.4f, 6f));
    }
}
