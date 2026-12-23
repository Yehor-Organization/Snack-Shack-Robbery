using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- the pocket zoo, on a bright spring morning
    public static void Zoo()
    {
        PlaceKit k = Begin("Zoo", -5f, -27f, 12f);
        Sky("Zoo", 48f, -30f, C(1f, 0.95f, 0.80f), 1.5f, C(0.56f, 0.66f, 0.74f), C(0.55f, 0.57f, 0.46f), C(0.35f, 0.37f, 0.24f), C(0.14f, 0.46f, 0.80f), C(0.48f, 0.78f, 0.92f), 0f, C(0.82f, 0.94f, 0.92f), 50f, 165f);
        k.Ground(-120f, -120f, 120f, 120f, "grass");
        k.Bounds(-34f, -30f, 34f, 36.5f);
        Hills(k, "grass", 120f);
        Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        Vector2 P(float x, float z) => new Vector2(x, z);
        Color warm = C(1f, 0.90f, 0.72f), green = C(0.55f, 1f, 0.62f), red = C(1f, 0.45f, 0.30f);

        // Winding paths. All of them lead past something that bites
        k.Path("tan", 4.4f, P(0f, -40f), P(0f, -16f)); k.Disc(0f, -16f, 5.6f, 4.6f, "tan", 0.011f, 0.04f);
        k.Path("tan", 3f, P(0f, -16f), P(-7.6f, -13.4f), P(-11f, -7f), P(-11.4f, 0f), P(-9.4f, 7f), P(-10.6f, 14f), P(-11.4f, 19.4f), P(-6f, 23f), P(3f, 23.6f), P(10f, 21f), P(12.4f, 14f), P(12f, 6.6f), P(10.4f, 0f), P(11f, -8f), P(6.4f, -14f), P(0f, -16f));
        k.Path("tan", 2.4f, P(-10.6f, 1f), P(0f, 2.4f), P(11f, 1.4f)); k.Path("tan", 2.4f, P(-11.4f, 16.6f), P(-20f, 16.4f), P(-30.6f, 17.4f)); k.Path("tan", 2.2f, P(12f, 0.2f), P(20f, 0.6f), P(29.6f, 0.2f)); k.Path("tan", 2f, P(4f, 23.6f), P(4.6f, 28.6f));
        k.Path("card_dark", 2.6f, P(-12f, -18.9f), P(60f, -18.9f));

        // Hedge all round, and the gate
        void Hedge(float ax, float az, float bx, float bz) => k.Fence(ax, az, bx, bz, "hedge", 2.7f);
        Hedge(-33f, -21.4f, -4f, -21.4f); Hedge(4f, -21.4f, 33f, -21.4f); Hedge(-33.4f, -21f, -33.4f, 35.6f); Hedge(33.4f, -16.6f, 33.4f, 35.6f); Hedge(-33f, 35.8f, 33f, 35.8f);
        k.Put("sign_zoo", 0f, -21.8f, 180f, 0f, false); foreach (int s in new[] { -1, 1 }) k.Collider(V(s * 2.85f, 2f, -21.8f), V(0.6f, 4f, 0.6f), Quaternion.identity);
        k.Put("bench", -8f, -23.2f, 180f); k.Put("bin", -6.4f, -23f); k.Put("mailbox", 5.2f, -23.4f, 180f); k.Put("car_teal", 12f, -26.6f, 90f); k.Put("car_red", 19f, -26.8f, 86f); k.Put("van", -16f, -26.6f, 90f); k.Put("bicycle", -10.4f, -23.2f, 80f); k.Put("streetlamp", 7f, -23f, 180f); k.Ground(-120f, -30f, 120f, -24.6f, "grey", 0.012f); k.Road(-120f, 120f, -34f, 8f);
        // Tickets, pretzels, balloons
        k.Put("tent_mustard", 7.4f, -15.9f, -60f, 0f, false); k.Put("tent_teal", -8f, -17.4f, 45f, 0f, false);
        void Posts(float x, float z, float turn) { foreach (int s in new[] { -1, 1 }) foreach (int t in new[] { -1, 1 }) { Vector3 p = V(x, 1.2f, z) + Quaternion.Euler(0f, turn, 0f) * V(s * 1.45f, 0f, t * 1.45f); k.Collider(p, V(0.12f, 2.4f, 0.12f), Quaternion.Euler(0f, turn, 0f)); } }
        Posts(7.4f, -15.9f, -60f); Posts(-8f, -17.4f, 45f);
        Item banana = I("Banana"), pretzel = I("Pretzel");
        Vector3 F(float x, float z, float turn, float ahead) => V(x, 0f, z) + Quaternion.Euler(0f, turn, 0f) * V(0f, 0f, ahead);
        Vector3 c1 = F(-8f, -17.4f, 45f, 0.7f), c2 = F(7.4f, -15.9f, -60f, 0.7f); k.Table("stall_counter", c1.x, c1.z, 45f, false, pretzel, I("Lemonade")); k.Table("stall_counter", c2.x, c2.z, -60f, false, I("Popcorn"), I("Teddy"));
        k.Put("balloons", -3.6f, -18.4f, 0f, 0f, false); k.Put("balloons", 4.4f, -20.2f, 60f, 0f, false); k.Put("popcorn_machine", 9.6f, -13.6f, -70f); k.Put("bunting", 0f, -13.2f, 0f, 0.4f, false);

        // A pen: low stone wall with a wooden rail, any number of sides, gaps where gate says so
        void Pen(float cx, float cz, float rx, float rz, int n, string stone, params int[] gates)
        {
            Vector3 At(int i) { float a = i * 2f * Mathf.PI / n; return V(cx + Mathf.Sin(a) * rx, 0f, cz + Mathf.Cos(a) * rz); }
            for (int i = 0; i < n; i++)
            {
                Vector3 a = At(i), d = At(i + 1) - a; Quaternion turn = Quaternion.LookRotation(V(-d.z, 0f, d.x));
                k.Box(a + Vector3.up * 0.6f, V(0.42f, 1.2f, 0.42f), "wood_dark", turn, true); k.Box(a + Vector3.up * 1.24f, V(0.5f, 0.1f, 0.5f), "mustard", turn);
                if (System.Array.IndexOf(gates, i) >= 0) continue;
                Vector3 m = a + d / 2f;
                k.Box(m + Vector3.up * 0.38f, V(d.magnitude, 0.76f, 0.30f), i % 2 == 0 ? stone : "steel", turn); k.Box(m + Vector3.up * 0.80f, V(d.magnitude, 0.08f, 0.38f), "cream", turn); k.Box(m + Vector3.up * 1.08f, V(d.magnitude, 0.10f, 0.08f), "wood", turn);
                k.Collider(m + Vector3.up * 0.6f, V(d.magnitude, 1.2f, 0.34f), turn);
            }
        }
        // A sign with the animal's name on a board nobody reads
        void Notice(float x, float z, float turn, string color) { Quaternion q = Quaternion.Euler(0f, turn, 0f); k.Box(V(x, 0.55f, z), V(0.09f, 1.1f, 0.09f), "wood_dark", q, true); k.Box(V(x, 1.18f, z), V(0.9f, 0.6f, 0.06f), color, q * Quaternion.Euler(-20f, 0f, 0f)); k.Box(V(x, 1.18f, z) + q * V(0f, 0.01f, 0.036f), V(0.76f, 0.46f, 0.02f), "cream", q * Quaternion.Euler(-20f, 0f, 0f)); }

        // The savannah, out west: giraffes, elephants, and long grass right through the middle
        k.Disc(-23f, 1f, 8.6f, 12.6f, "straw", 0.016f, 0.03f); k.Disc(-24.4f, -4.4f, 3f, 2.4f, "soil", 0.022f, 0.10f);
        Pen(-23f, 1f, 8.8f, 13f, 18, "tan", 4, 13, 17);
        k.Put("zoo_elephant", -24.6f, -4f, 60f); k.Put("zoo_elephant", -27f, 0.4f, 110f, 0f, true, 0.55f); k.Put("zoo_giraffe", -20.8f, 6.8f, 150f); k.Put("zoo_giraffe", -26.6f, 8.6f, 60f, 0f, true, 0.8f);
        void Tall(float x, float z, float turn) { for (int i = -1; i < 2; i++) { Vector3 p = Quaternion.Euler(0f, turn, 0f) * V(i * 1.2f, 0f, 0f); k.Put("grass_tall", x + p.x, z + p.z, turn + i * 70f, 0f, false, 1.75f); } k.Hide(x, z, 3.8f, 2f, true, turn); }
        Tall(-18.8f, -3.4f, 70f); Tall(-22.4f, 2.4f, 10f); Tall(-28.4f, 4.4f, 90f); Tall(-21.2f, -7.2f, 20f); Tall(-23.4f, 10.4f, 0f); Tall(-17.6f, 2.6f, 90f);
        k.Tree("tree", -28.6f, -5.6f, 1.1f); k.Put("hay_round", -17.6f, 7.6f, 30f); k.Put("hay", -25.6f, 4f, 20f); k.Put("zoo_rock", -21.8f, -0.4f, 40f, 0f, true, 0.7f); k.Put("fountain", -26.4f, -7.5f, 0f, -0.9f, true, 0.7f);
        Notice(-13.4f, -5.4f, 100f, "mustard"); Notice(-13.6f, 6f, 85f, "orange"); k.Put("bench", -13.2f, -9.8f, 120f); k.Put("bin", -12.9f, 8f);

        // The flamingo lagoon in the middle
        k.Disc(0f, -6.4f, 7.2f, 5f, "leaf", 0.017f, 0.05f); k.Disc(0f, -6.4f, 6.2f, 4f, "teal", 0.03f, 0.06f); k.Disc(1f, -6.2f, 1.7f, 1.2f, "grass", 0.04f, 0.08f);
        k.Collider(V(0f, 1f, -6.4f), V(8.6f, 4f, 6f), Quaternion.identity, 2); k.Collider(V(0f, 1f, -6.4f), V(11.4f, 4f, 3.4f), Quaternion.identity, 2);
        for (int i = 0; i < 9; i++) k.Put(i % 3 == 1 ? "zoo_flamingo_bow" : "zoo_flamingo", Mathf.Sin(i * 2.4f) * (1.2f + i * 0.36f), -6.4f + Mathf.Cos(i * 2.4f) * (0.9f + i * 0.2f), i * 73f, 0.02f, false, 0.9f + i % 3 * 0.1f);
        k.Tree("palm", 1.2f, -6.2f, 0.9f); Tall(-5.8f, -3.2f, 30f); Tall(5.6f, -10f, 35f); k.Bush(6.4f, -3f, 40f); k.Bush(-6.2f, -9.8f, 150f, 1f); Notice(-3f, -11.9f, 180f, "red"); k.Put("bench", 3f, -0.6f, 0f); k.Put("bench", -3.6f, -0.6f, 0f);

        // Monkey hill: a climbing frame, tyres, and a banana buffet
        k.Disc(0.6f, 12.4f, 7f, 7f, "soil", 0.016f, 0.02f); Pen(0.6f, 12.4f, 7.2f, 7.2f, 14, "maroon", 4, 10);
        foreach (int s in new[] { -1, 1 }) foreach (int t in new[] { -1, 1 }) { k.Box(V(0.6f + s * 2.2f, 2.3f, 14.4f + t * 1.1f), V(0.2f, 4.6f, 0.2f), "wood_dark", null, true); k.Put("tyres", 0.6f + s * 4.6f, 12.6f + t * 2.4f, 0f, 0f, true, 0.8f); }
        k.Box(V(0.6f, 2.5f, 14.4f), V(4.8f, 0.14f, 2.5f), "wood"); k.Box(V(0.6f, 4.5f, 13.3f), V(4.7f, 0.16f, 0.16f), "wood"); k.Box(V(0.6f, 4.5f, 15.5f), V(4.7f, 0.16f, 0.16f), "wood"); k.Box(V(2.4f, 3.6f, 14.4f), V(1.2f, 0.12f, 2.4f), "tan");
        foreach (Vector3 r in new[] { V(-0.6f, 0f, 13.3f), V(1.4f, 0f, 13.3f) }) k.Box(V(r.x, 3.4f, r.z), V(0.05f, 2.2f, 0.05f), "cream");
        k.Put("zoo_monkey", -0.8f, 14.6f, 190f, 2.57f, false, 1.15f); k.Put("zoo_monkey_wave", 0.6f, 14.2f, 170f, 2.57f, false, 1.1f); k.Put("zoo_monkey_wave", 2.4f, 14.4f, 200f, 3.66f, false, 1.1f); k.Put("zoo_monkey", 5.2f, 10.2f, 240f, 1.28f, false); k.Put("zoo_monkey", -4f, 15f, 120f, 0.64f, false); k.Put("zoo_monkey_wave", 3.4f, 17.6f, 200f, 0f, false); k.Put("zoo_monkey", -3f, 8.4f, 40f, 0f, false, 0.7f);
        k.Table("table_plain", 0.6f, 11.6f, 0f, true, banana, I("Pineapple")); k.Fort(-3.2f, 12.6f, 90f); k.Tree("palm", 4.4f, 17f, 0.8f); k.Put("crate", 1.8f, 17.2f, 20f); k.Hide(0.6f, 14.4f, 3.8f, 1.8f, false); Notice(2.8f, 4.2f, 180f, "leaf_dark"); k.Put("jun_fern", -2.2f, 16.8f, 0f, 0f, false, 0.9f); k.Put("banana", 5.4f, 12f, 20f, 0.02f, false); k.Put("banana", -1.6f, 9.2f, 80f, 0.02f, false);

        // Penguins, who are not cold at all
        k.Disc(22.6f, -9f, 7.4f, 7f, "white", 0.016f, 0.03f); k.Disc(24.4f, -9.6f, 3.6f, 3.4f, "shirt_blue", 0.026f, 0.06f); k.Disc(24.4f, -9.6f, 3.1f, 2.9f, "teal", 0.034f, 0.06f); k.Collider(V(24.4f, 1f, -9.6f), V(5f, 4f, 4.4f), Quaternion.Euler(0f, 20f, 0f), 2); Pen(22.6f, -9f, 7.6f, 7.2f, 14, "shirt_blue", 9, 0);
        k.Put("zoo_rock", 25.7f, -4.7f, 10f, 0f, true, 1.1f); k.Put("zoo_rock", 28.2f, -7f, 80f, 0f, true, 0.7f); k.Box(V(22.4f, 0.55f, -4f), V(2.6f, 1.1f, 1.5f), "white", Quaternion.Euler(0f, 12f, 0f), true); k.Box(V(20.6f, 0.28f, -4.3f), V(1.4f, 0.56f, 1.3f), "white", Quaternion.Euler(0f, 5f, 0f), true);
        foreach (Vector3 g in new[] { V(19f, 40f, -7.4f), V(18.4f, 100f, -8.6f), V(20.2f, 20f, -14f), V(21.6f, 300f, -14.6f), V(18f, 160f, -12f), V(27.8f, 250f, -12.6f), V(20.4f, 80f, -6.4f), V(26.6f, 200f, -13.8f) }) k.Put("zoo_penguin", g.x, g.z, g.y, 0f, false); k.Put("zoo_penguin", 22.6f, -4f, 200f, 1.1f, false); k.Put("zoo_penguin", 20.6f, -4.2f, 220f, 0.56f, false, 0.8f); k.Put("zoo_penguin", 24.4f, -9.8f, 120f, -0.36f, false);
        k.Table("table_plain", 19.4f, -10.6f, 90f, true, I("Fish"), banana); k.Fort(22.6f, -13.4f, 0f); Notice(14.6f, -12f, 250f, "iris_blue"); Notice(14.4f, -5.4f, 280f, "iris_blue");
        k.Bush(16.6f, -2f, 30f); k.Put("bench", 13.6f, 2.8f, -80f);

        // The reptile house winds like what lives in it: three rooms, each a step to the side
        const float h = 3.8f;
        PlaceKit.Gap D(float from, float to) => PlaceKit.Door(from, to, 2.6f);
        k.Wall(16f, 3.4f, 26f, 3.4f, h, "olive", "leaf_dark", false, PlaceKit.Window(6f, 9f, 1.4f, 2.8f)); k.Wall(26f, 3.4f, 26f, 10.4f, h, "olive", "leaf_dark", false); k.Wall(26f, 10.4f, 31f, 10.4f, h, "olive", "leaf_dark", false, PlaceKit.Window(1.4f, 3.8f, 1.4f, 2.8f)); k.Wall(31f, 10.4f, 31f, 17.6f, h, "olive", "leaf_dark", false, D(4.6f, 6.4f)); k.Wall(31f, 17.6f, 27f, 17.6f, h, "olive", "leaf_dark", false); k.Wall(27f, 17.6f, 27f, 25f, h, "olive", "leaf_dark", false, PlaceKit.Window(2f, 5f, 1.4f, 2.8f)); k.Wall(27f, 25f, 15f, 25f, h, "olive", "leaf_dark", false, D(1.6f, 3.2f), PlaceKit.Window(6f, 10f, 1.4f, 2.8f)); k.Wall(15f, 25f, 15f, 17.6f, h, "olive", "leaf_dark", false, D(2.4f, 4.6f)); k.Wall(15f, 17.6f, 20f, 17.6f, h, "olive", "leaf_dark", false); k.Wall(20f, 17.6f, 20f, 10.4f, h, "olive", "leaf_dark", false); k.Wall(20f, 10.4f, 16f, 10.4f, h, "olive", "leaf_dark", false); k.Wall(16f, 10.4f, 16f, 3.4f, h, "olive", "leaf_dark", false, D(2.2f, 4.8f));
        k.Wall(20f, 10.4f, 26f, 10.4f, h, "leaf_dark", "leaf_dark", false, D(2.6f, 4.8f)); k.Wall(20f, 17.6f, 27f, 17.6f, h, "leaf_dark", "leaf_dark", false, D(2.4f, 4.6f));
        k.Room(16f, 3.4f, 26f, 10.4f, 3.4f, 1f, "olive", "leaf_dark", "charcoal", "leaf_dark"); k.Room(20f, 10.4f, 31f, 17.6f, 3.4f, 1f, "tan", "straw", "charcoal", "leaf_dark"); k.Room(15f, 17.6f, 27f, 25f, 3.4f, 1f, "olive", "leaf_dark", "charcoal", "leaf_dark");
        for (int i = 0; i < 9; i++) { k.Box(V(16.6f + i * 1.1f, 4.35f, 6.9f), V(0.7f, 0.5f, 7f - i % 2), i % 2 == 0 ? "leaf" : "mustard"); if (i < 8) k.Box(V(20.6f + i * 1.3f, 4.35f, 14f), V(0.8f, 0.5f, 7f - i % 2), i % 2 == 0 ? "leaf" : "mustard"); k.Box(V(15.6f + i * 1.3f, 4.35f, 21.3f), V(0.8f, 0.5f, 7f - i % 2), i % 2 == 0 ? "leaf" : "mustard"); }
        k.Put("sign_reptiles", 15.86f, 6.9f, -90f, 3.2f, false);
        // Glass cases: a warm lamp, a branch, and somebody asleep
        void Tank(float x, float z, float turn, float length, string model, float scale)
        {
            Quaternion q = Quaternion.Euler(0f, turn, 0f); k.Box(V(x, 0.35f, z), V(length, 0.7f, 1.3f), "wood_dark", q); k.Box(V(x, 0.72f, z), V(length - 0.1f, 0.06f, 1.2f), "straw", q); k.Box(V(x, 2.5f, z), V(length, 0.4f, 1.3f), "wood_dark", q);
            k.Box(V(x, 1.5f, z) + q * V(0f, 0f, 0.62f), V(length - 0.1f, 1.6f, 0.02f), null, q); foreach (int s in new[] { -1, 1 }) k.Box(V(x, 1.5f, z) + q * V(s * (length / 2f - 0.05f), 0f, 0f), V(0.1f, 1.7f, 1.3f), "wood_dark", q);
            k.Box(V(x, 1.5f, z) + q * V(0f, 0f, -0.6f), V(length, 1.7f, 0.06f), "leaf_dark", q); k.Collider(V(x, 1.35f, z), V(length, 2.7f, 1.3f), q);
            k.Put(model, x, z, turn + 20f, 0.74f, false, scale); Vector3 b = V(x, 0f, z) + q * V(length * 0.32f, 0f, -0.2f); k.Put("grass_tall", b.x, b.z, turn, 0.72f, false, 0.55f); k.Box(V(x, 1.2f, z) + q * V(-length * 0.25f, 0f, -0.3f), V(length * 0.4f, 0.1f, 0.1f), "brown", q * Quaternion.Euler(0f, 10f, 18f)); k.Box(V(x, 2.26f, z) + q * V(-length * 0.3f, 0f, 0f), V(0.3f, 0.12f, 0.3f), "orange", q);
        }
        Tank(20f, 4.3f, 0f, 3.2f, "zoo_snake", 1f); Tank(18.4f, 9.6f, 180f, 3.4f, "zoo_croc", 0.4f); Tank(30.2f, 12.4f, -90f, 3.2f, "zoo_snake", 1.15f); Tank(21f, 15f, 90f, 3f, "zoo_croc", 0.34f); Tank(20.6f, 24.1f, 180f, 4f, "zoo_snake", 0.9f);
        // The crocodile pit in the middle room, with a rail that is a little too low
        k.Disc(25.6f, 14.2f, 1.9f, 1.5f, "leaf_dark", 0.03f, 0.05f); k.Disc(25.6f, 14.2f, 1.6f, 1.2f, "teal", 0.036f, 0.05f); k.Put("zoo_croc", 25.6f, 14.2f, 75f, 0f, false, 0.95f); k.Collider(V(25.6f, 0.5f, 14.2f), V(4f, 1f, 3f), Quaternion.identity); foreach (int s in new[] { -1, 1 }) { k.Box(V(25.6f, 0.95f, 14.2f + s * 1.6f), V(4.2f, 0.08f, 0.08f), "gold"); k.Box(V(25.6f + s * 2.1f, 0.95f, 14.2f), V(0.08f, 0.08f, 3.2f), "gold"); foreach (int t in new[] { -1, 1 }) k.Box(V(25.6f + s * 2.1f, 0.5f, 14.2f + t * 1.6f), V(0.1f, 1f, 0.1f), "gold"); }
        k.Counter(24.6f, 5.4f, -90f, 2.4f, 0.8f, 1f, "wood_dark", "mustard", false, pretzel, I("Teddy")); k.Coats(24.8f, 9.2f, 0f); k.Put("rope_post", 22f, 7.6f, 0f);
        k.Stand("pedestal", 21.4f, 11.6f, 45f, 0.96f, 0.62f, 0f, false, 1f, I("Eggs")); k.Coats(28.9f, 16.7f, 180f); k.Put("jun_fern", 21.7f, 16.9f, 0f, 0f, false, 0.6f);
        k.Table("table_plain", 25.8f, 20f, -90f, false, banana, pretzel); k.Stand("pedestal", 16.6f, 24f, 135f, 0.96f, 0.62f, 0f, false, 1f, I("Eggs")); k.Put("bench", 18.6f, 21.2f, 0f); k.Coats(16.4f, 18.8f, 90f); k.Put("plant", 26.3f, 24.3f); k.Put("board_wanted", 26.86f, 20f, -90f, 2.4f, false, 0.6f);
        foreach (Vector3 l in new[] { V(21f, 3f, 7f), V(23.4f, 3f, 14f), V(21f, 3f, 21f) }) k.Lamp(l.x, l.y, l.z, 7f, 8f, green, false); k.Lamp(28.4f, 2.6f, 13f, 5f, 6f, red, false); k.Lamp(18f, 2.8f, 6.6f, 5f, 6f, warm, false);
        k.Camera(25.6f, 3f, 3.8f, -45f);

        // Monkey Cafe: a round end towards the savannah and a terrace under umbrellas
        const float cx0 = -31f, cz0 = 21f;
        k.Wall(cx0 + 2f, cz0, -21f, cz0, h, "orange", "cream", true, PlaceKit.Window(0.8f, 3.4f, 0.8f, 2.8f), D(4.4f, 6.6f)); k.Wall(-21f, cz0, -19f, cz0 + 2f, h, "orange", "cream", true); k.Wall(-19f, cz0 + 2f, -19f, 33f, h, "orange", "cream", true, PlaceKit.Window(0.6f, 3f, 0.8f, 2.8f), D(3.8f, 6f)); k.Wall(-19f, 33f, cx0, 33f, h, "orange", "cream", true, PlaceKit.Window(4.8f, 8f, 1.4f, 2.8f)); k.Wall(cx0, 33f, cx0, cz0 + 2f, h, "orange", "cream", true, D(0.9f, 2.5f), PlaceKit.Window(6f, 9f, 1f, 2.8f)); k.Wall(cx0, cz0 + 2f, cx0 + 2f, cz0, h, "orange", "cream", true);
        k.Tiles(-30.9f, 21.1f, -19.1f, 32.9f, 1f, "cream", "tan"); k.Slab(-31f, 21f, -19f, 33f, 3.4f, 0.12f, "cream"); k.Slab(-31.4f, 20.6f, -18.6f, 33.4f, 3.95f, 0.14f, "red_dark"); k.Put("sign_zoocafe", -25f, 20.86f, 180f, 3.4f, false);
        k.Wall(cx0, 28.6f, -23f, 28.6f, 3.4f, "cream", "white", true, D(5.6f, 7.2f), new PlaceKit.Gap { From = 0.8f, To = 4.4f, Bottom = 1.1f, Top = 2.3f }); k.Wall(-23f, 28.6f, -23f, 33f, 3.4f, "white", "cream", true, D(1.4f, 3f));
        k.Counter(-28.4f, 26.7f, 180f, 4f, 0.8f, 1.05f, "wood_dark", "cream", false, pretzel, banana, I("Cupcake")); k.Put("booth", -29.6f, 23.7f, 90f); k.Put("coffee_table", -22.2f, 23.6f, 0f); k.Put("chair_red", -22.2f, 24.8f, 180f); k.Put("coffee_table", -21.6f, 31f, 90f); k.Put("chair", -20.2f, 31f, -90f); k.Put("plant", -19.8f, 32.2f); k.Put("board_popcorn", -19.14f, 31f, -90f, 2.4f, false, 0.6f); k.Put("teddy", -21f, 28.4f, -60f, 0f, true, 3.4f); k.Coats(-20.1f, 25.2f, -90f);
        k.Put("kitchen", -28f, 32.5f, 180f); k.Table("table_plain", -28f, 30.2f, 0f, false, pretzel, I("Pie")); k.Put("fridge_home", -23.6f, 32.4f, 180f); k.Put("crate", -30.4f, 29.6f, 0f);
        k.Lamp(-26f, 3.3f, 24.4f, 7f, 10f, warm); k.Lamp(-27f, 3.3f, 30.6f, 6f, 8f, warm); k.Lamp(-20.8f, 3.3f, 30f, 5f, 8f, warm); k.Camera(-19.4f, 3f, 23.6f, 230f);
        k.Tiles(-18.6f, 23.4f, -11.6f, 32.6f, 1.2f, "tan", "cream", 0.018f); foreach (Vector3 t in new[] { V(-15.6f, 15f, 25.6f), V(-14.2f, -20f, 30f) }) k.Put(t.z < 28f ? "beach_umbrella" : "umbrella_teal", t.x, t.z, 0f, 0f, false);
        k.Stand("picnic", -15.6f, 25.6f, 15f, 0.76f, 1.6f, 0.2f, true, 1.1f, pretzel, I("Lemonade")); k.Put("picnic", -14.2f, 30f, -20f); k.Put("zoo_monkey", -14.2f, 30f, 200f, 0.76f, false, 0.8f); k.Put("bin", -11.8f, 27.8f); k.Put("topiary", -11.9f, 24f); k.Bush(-17.4f, 33.4f, 0f, 1f); k.Bush(-12f, 32.6f, 40f); k.Put("fridge_ice", -17.6f, 22.2f, 180f, 0f, true, 0.8f);

        // Keepers only: feed store, wheelbarrows and the office where the bag was left
        k.Wall(5f, 29f, 13f, 29f, 3.2f, "teal", "wall", false, D(1.4f, 3f), PlaceKit.Window(4.6f, 7f, 1f, 2.4f)); k.Wall(13f, 29f, 13f, 35f, 3.2f, "teal", "wall", false, D(1.4f, 3f)); k.Wall(13f, 35f, 5f, 35f, 3.2f, "teal", "wall", false); k.Wall(5f, 35f, 5f, 29f, 3.2f, "teal", "wall", false, PlaceKit.Window(2f, 4f, 1f, 2.4f)); k.Room(5f, 29f, 13f, 35f, 2.9f, 1f, "wood", "wood_dark", "wall", "red_dark");
        k.Put("desk", 9.4f, 33.6f, 180f); BagPickup bag = k.Bag(9.1f, 1f, 33.6f); k.Put("cork_board", 8f, 34.86f, 180f, 1.9f, false, 0.7f); k.Put("zoo_penguin", 10.7f, 34.4f, 200f, 0f, false); k.Put("fridge_home", 5.6f, 34.2f, 90f); k.Coats(11.6f, 33.1f, 0f); k.Put("bed", 6.2f, 31.4f, 90f, 0f, true, 0.8f); k.Lamp(9f, 2.85f, 32f, 6f, 9f, warm);
        k.Fence(-9.4f, 26.6f, -9.4f, 35.4f); k.Fence(-9.4f, 26.6f, -3.4f, 26.6f); k.Fence(-0.6f, 26.6f, 5f, 26.6f); k.Put("sign_staff", -6.4f, 26.42f, 180f, 1.45f, false, 0.8f);
        k.Table("table_plain", -5.4f, 30f, 90f, true, banana, I("Pineapple")); k.Rack(-1.6f, 34f, 180f, banana, I("Fish"), I("Pumpkin")); foreach (Vector3 c in new[] { V(-8.4f, 34.6f, 10f), V(-7.5f, 34.7f, 0f), V(-8.4f, 33.6f, 30f) }) k.Put("crate", c.x, c.y, c.z); k.Put("crate", -8f, 34.6f, 20f, 0.8f); k.Put("hay", 2.6f, 34.6f, 0f); k.Put("hay", 2.7f, 34.5f, 10f, 0.55f); k.Put("hay", 3.7f, 33.4f, 90f); k.Put("trolley", -2.4f, 31.2f, 40f); k.Fort(-5f, 33.4f, 0f); k.Put("barrel_blue", 4.2f, 28.4f); k.Put("tractor", 1.6f, 30.6f, 100f, 0f, true, 0.7f);
        k.Put("golf_cart", 16.4f, 30.4f, 160f); k.Put("dumpster", 21.6f, 27f, 0f); k.Put("container_teal", 25.6f, 32.6f, 4f); k.Fort(19.6f, 33f, 0f); k.Table("table_plain", 28.6f, 27.6f, 70f, true, banana, I("Eggs")); k.Bush(31.6f, 24f, 90f, 1f); k.Bush(14.8f, 27.2f, 20f, 1f); k.Put("zoo_monkey_wave", 25f, 32.4f, 200f, 2.6f, false, 1.2f); k.Put("moving_boxes", 30.8f, 31f, 0f); k.Put("pallet_boxes", 31.4f, 20.6f, 90f);

        // Along the paths

        k.Bush(-31.2f, -14.4f, 80f, 1f); k.Bush(-14.6f, -14.8f, 20f); k.Bush(12.2f, -11.4f, 100f, 1f); k.Bush(9f, 4.6f, 90f, 1f); k.Bush(-7.6f, 4.6f, 70f, 1f); k.Bush(8.8f, 17.6f, 70f); k.Bush(-14.4f, 13.2f, 0f, 1f); k.Bush(-29f, 18.9f, 0f, 1f); k.Bush(30.8f, 6.4f, 90f); k.Bush(31.6f, -2f, 80f); k.Bush(-8.2f, 20.2f, 40f, 1f);
        foreach (Vector3 t in new[] { V(-29f, 1.1f, -17f), V(-21f, 1.2f, -15f), V(-31f, 1f, -9f), V(13.4f, 1f, -14.4f), V(29.6f, 1f, 3.4f), V(-16.4f, 1f, 18.8f), V(31.4f, 1.1f, 28.6f), V(8.4f, 0.9f, -8.4f), V(-13f, 1f, 11f) }) k.Tree("tree", t.x, t.z, t.y);
        k.Put("streetlamp", -13.4f, 2.2f, 90f); k.Put("streetlamp", 14f, -8.6f, -90f); k.Put("streetlamp", 8.4f, 24.4f, 180f); k.Put("vending", 13.8f, 11.8f, -90f); k.Put("bench", 14f, 14f, -90f); k.Put("arcade", 13.9f, 16f, -90f); k.Put("bin", 8.8f, 13.4f); k.Put("bench", -8.4f, 10.4f, 80f);
        k.Put("picnic", -20.6f, -17.4f, 30f); k.Put("umbrella_teal", -20.6f, -17.4f, 0f, 0f, false); k.Table("table_farm", -26f, -16.4f, 40f, true, I("Popcorn"), pretzel); k.Put("giant_donut", -30f, -19f, 140f, 0f, true, 0.6f); k.Put("lights_string", -23f, -19.4f, 0f, 0f, false);
        // The station of a very short railway
        k.Box(V(9.6f, 0.06f, -20.4f), V(8f, 0.12f, 1.5f), "wood", null, true); k.Put("signal", 15f, -20.4f, 90f); k.Put("bench", 7.8f, -20.7f, 0f, 0.12f); foreach (float x in new[] { 17f, 22f, 27f, 32f }) k.Put("flowers", x, -20.4f, x * 40f, 0f, false); k.Put("con_cone", 33.2f, -20.4f); k.Put("con_cone", 33.2f, -17.4f);

        k.Forest(40, 0f, 4f, 44f, 44f, -112f, 112f, "tree", "pine", "tree", "palm");
        foreach (float x in new[] { -42f, -22f, 0f, 24f, 44f }) k.Tower(x, -50f, 15f, 11f, 9f + Mathf.Abs(x * 0.31f) % 7f, x % 4f == 0f ? "cream" : "tan", x > 0f ? "teal" : "red_dark", false);
        k.Wild(211, 60, -33f, -20f, 33f, 35f, "flowers", "flowers", "grass_tall"); k.Lawn(-50f, -24f, 50f, 54f, 0.18f);
        k.Sky(new Rect(-38f, -34f, 76f, 74f), false, false, Weather.EKind.Sunny, Weather.EKind.Breezy, Weather.EKind.Cloudy, Weather.EKind.Rain, Weather.EKind.Fog);
        Getaway train = k.Vehicle("zoo_train", 9.4f, -18.9f, 90f, V(0f, 4.0f, -7.4f), "Drive the train", "Take the little red train at the station by the entrance.", 0f, 0f, 0f, false, 10f);
        End(k, "Zoo", train, k.Point("Checkout", -26.4f, 25f, 0f), k.Point("Exit", 0f, -24f, 0f), bag, k.Area(0f, -14.6f, 12f, 6f), k.Area(-10.6f, 6f, 4f, 22f), k.Area(11f, 6f, 4f, 24f), k.Area(0f, 1.4f, 20f, 3f), k.Area(0f, 22.4f, 20f, 4f), k.Area(21f, 6.6f, 8f, 5f), k.Area(21f, 21.2f, 9f, 5f), k.Area(-23f, 25f, 7f, 6f), k.Area(-4f, 30f, 8f, 5f), k.Area(0.6f, 10f, 9f, 6f), k.Area(-22f, 1f, 12f, 18f));
    }
}
