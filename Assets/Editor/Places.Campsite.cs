using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- the lake camp, late in the afternoon
    public static void Campsite()
    {
        PlaceKit k = Begin("Campsite", -6f, -26.4f, 8f);
        Sky("Campsite", 16f, 160f, C(1f, 0.74f, 0.48f), 1.35f, C(0.52f, 0.52f, 0.62f), C(0.58f, 0.49f, 0.43f), C(0.33f, 0.30f, 0.23f), C(0.22f, 0.42f, 0.68f), C(0.80f, 0.70f, 0.64f), 0f, C(1f, 0.79f, 0.58f), 45f, 160f);
        k.Ground(-120f, -120f, 120f, 120f, "grass");
        k.Bounds(-32f, -29.5f, 32f, 38f);
        Hills(k, "leaf_dark", 122f);

        // The lake: a winding shore with a beach, and water all the way to the hills
        float Shore(float x) => 16.5f + 2.2f * Mathf.Sin(x * 0.11f + 0.6f) + 0.8f * Mathf.Sin(x * 0.31f);
        float Turf(float x) => Shore(x) - 5.2f - 0.9f * Mathf.Sin(x * 0.23f);
        Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        void Strip(string color, float x, float y, float a0, float a1, float b0, float b1) => k.Face(color, V(x, y, a0), V(x, y, a1), V(x + 3f, y, b1), V(x + 3f, y, b0));
        for (float x = -121.5f; x < 121f; x += 3f)
        {
            float a = Shore(x), b = Shore(x + 3f);
            Strip("teal", x, 0.03f, a - 0.6f, 42f, b - 0.6f, 42f);
            Strip("straw", x, 0.045f, Turf(x), a, Turf(x + 3f), b);
            Strip("shirt_blue", x, 0.036f, a - 0.05f, a + 0.3f, b - 0.05f, b + 0.3f);
            if (Mathf.Abs(x) > 50f) continue;
            k.NoGrass(x, Mathf.Min(Turf(x), Turf(x + 3f)), x + 3f, 42f);
            if (x < -36f || x > 34f || (x > 7f && x < 12f)) continue;        // the jetty has its own edges
            float edge = Mathf.Min(a, b) + 0.7f;
            k.Collider(V(x + 1.5f, 1f, (edge + 39f) / 2f), V(3f, 4f, 39f - edge), Quaternion.identity, 2);
        }
        k.Ground(-121.5f, 42f, 121.5f, 132f, "teal", 0.03f);
        k.Hill(-20f, 66f, 15f, 3.4f, "grass"); k.Put("pine", -20f, 66f, 0f, 2.6f, false, 1.4f); k.Put("pine", -24f, 67.5f, 80f, 2.0f, false, 1.1f); k.Put("tent_camp", -16.5f, 63f, 170f, 2.2f, false);
        foreach (Vector3 p in new[] { V(-1f, 0.5f, 23f), V(1.2f, 0.4f, 24.4f), V(-14f, 0.55f, 21f), V(17.4f, 0.5f, 23f), V(19f, 0.35f, 24f), V(26f, 0.5f, 20.6f) }) k.Disc(p.x, p.z, p.y, p.y, "leaf_dark", 0.04f, 0.12f);

        // Jetty: a ramp from the sand, planks, posts and a lantern
        k.Box(V(9f, 0.105f, 18.55f), V(2.4f, 0.12f, 2.2f), "wood_dark", Quaternion.Euler(-7.2f, 0f, 0f), true);
        for (int i = 0; i < 20; i++) k.Box(V(9f + i % 3 * 0.03f, 0.26f, 19.85f + i * 0.52f), V(2.5f, 0.08f, 0.47f), i % 4 == 1 ? "tan" : "wood");
        k.Collider(V(9f, 0.15f, 24.8f), V(2.5f, 0.3f, 10.45f), Quaternion.identity);
        foreach (float x in new[] { 7.95f, 10.05f }) k.Box(V(x, 0.14f, 24.8f), V(0.14f, 0.16f, 10.3f), "wood_dark");
        foreach (float z in new[] { 20.4f, 24.2f, 29.9f }) foreach (float x in new[] { 7.68f, 10.32f }) { k.Box(V(x, 0.5f, z), V(0.18f, 1.1f, 0.18f), "wood_dark"); k.Box(V(x, 1.08f, z), V(0.22f, 0.08f, 0.22f), "cream"); }
        k.Box(V(7.68f, 1.3f, 29.9f), V(0.2f, 0.36f, 0.2f), "mustard"); k.Lamp(7.9f, 2.3f, 29.4f, 7f, 9f, C(1f, 0.78f, 0.45f), false);
        k.Collider(V(7.5f, 1f, 29f), V(0.5f, 4f, 19.4f), Quaternion.identity, 2);                    // left of it
        k.Collider(V(11.87f, 1f, 22.3f), V(3.25f, 4f, 6f), Quaternion.identity, 2);                  // right, up to the canoe
        k.Collider(V(12.5f, 1f, 32f), V(2f, 4f, 13.4f), Quaternion.identity, 2);                  // beyond the canoe
        k.Collider(V(9.6f, 1f, 34.5f), V(4.3f, 4f, 8.9f), Quaternion.identity, 2);                   // the far end

        // Clearings round the fires, and the trails between them
        k.Disc(-3f, -3f, 7f, 7f, "soil", 0.012f); k.Disc(22f, 5f, 5.4f, 5.4f, "soil", 0.012f); k.Disc(-21f, 1f, 5.4f, 5.4f, "soil", 0.012f); k.Disc(-19f, -21f, 6.6f, 6.6f, "soil", 0.012f);
        Vector2 P(float x, float z) => new Vector2(x, z);
        k.Path("soil", 2.2f, P(-6f, -31f), P(-7f, -20f), P(-4f, -12f), P(-3f, -3f));
        k.Path("soil", 1.9f, P(-3f, -3f), P(0.8f, 5.5f), P(5f, 11f), P(9f, 17f));
        k.Path("soil", 1.9f, P(-3f, -3f), P(5f, -4.5f), P(16f, -5f), P(19f, 0f), P(22f, 5f), P(15f, 10f), P(9f, 17f));
        k.Path("soil", 1.8f, P(-3f, -3f), P(-12f, -4f), P(-21f, 1f), P(-17f, 8f), P(-6f, 10.5f), P(5f, 11f));
        k.Path("soil", 1.6f, P(18.2f, -19.6f), P(14f, -23f), P(0f, -22f), P(-7f, -20f), P(-19f, -21f)); k.Path("soil", 1.4f, P(14f, -23f), P(21.5f, -25f));

        // The ranger's cabin: a camp shop in front, his room at the back, a porch under the same roof
        PlaceKit.Gap W(float from, float to) => PlaceKit.Window(from, to, 1f, 2.4f);
        k.Wall(11f, -19f, 21f, -19f, 3.1f, "wood_dark", "wood", false, W(1f, 2.6f), PlaceKit.Door(6.5f, 8.1f, 2.4f));
        k.Wall(21f, -19f, 21f, -9f, 3.1f, "wood_dark", "wood", false, W(1.5f, 3f), W(6.2f, 8.4f));
        k.Wall(21f, -9f, 11f, -9f, 3.1f, "wood_dark", "wood", false, W(0.8f, 3.2f), PlaceKit.Door(4f, 5.8f, 2.5f), W(6.6f, 9.2f));
        k.Wall(11f, -9f, 11f, -19f, 3.1f, "wood_dark", "wood", false, W(1.2f, 3.4f), W(7f, 8.6f));
        k.Wall(11f, -14.6f, 21f, -14.6f, 3.15f, "wood", "wood", false, PlaceKit.Door(1.6f, 3.2f, 2.4f));
        k.Tiles(11.1f, -18.9f, 20.9f, -9.1f, 1.2f, "tan", "wood");
        k.Slab(11f, -19f, 21f, -6.4f, 3.1f, 0.12f, "wood"); k.Gable(11f, -19f, 21f, -6.4f, 3.25f, 2.8f, "leaf_dark", "wood_dark");
        k.NoGrass(10.6f, -9f, 21.4f, -6.2f); k.Box(V(16f, 0.02f, -7.62f), V(10.8f, 0.05f, 2.75f), "wood");
        foreach (float x in new[] { 11.2f, 14.2f, 17.8f, 20.8f }) k.Box(V(x, 1.55f, -6.5f), V(0.2f, 3.1f, 0.2f), "wood_dark", null, true);
        foreach (float x in new[] { 12.7f, 19.3f }) { k.Box(V(x, 0.85f, -6.5f), V(2.9f, 0.1f, 0.12f), "wood"); k.Box(V(x, 0.45f, -6.5f), V(2.9f, 0.08f, 0.08f), "wood"); k.Collider(V(x, 0.5f, -6.5f), V(3f, 1f, 0.14f), Quaternion.identity); }
        k.Put("sign_treats", 16f, -6.26f, 0f, 4.0f, false); k.Box(V(19f, 4.9f, -16.6f), V(0.9f, 3f, 0.9f), "grey"); k.Box(V(19f, 6.45f, -16.6f), V(1.1f, 0.16f, 1.1f), "charcoal");
        k.Lamp(16f, 3.05f, -11.8f, 7f, 9f, C(1f, 0.86f, 0.62f)); k.Lamp(16f, 3.05f, -16.8f, 6f, 8f, C(1f, 0.82f, 0.56f)); k.Lamp(16f, 3.0f, -7.4f, 5f, 8f, C(1f, 0.78f, 0.48f), false);
        k.Put("bench", 12.8f, -8.35f, 0f); k.Put("ice_chest", 19.2f, -8.4f, 0f); k.Put("kitty_grey", 14.5f, -8.2f, 25f, 0.04f, false); k.Put("plant", 20.7f, -7.2f, 40f, 0.04f, false, 0.7f);

        Item sweet = I("Marshmallows");
        k.Counter(18.5f, -12.6f, -90f, 2.4f, 0.8f, 0.95f, "wood_dark", "tan", false, sweet, I("ChocolateBar"));
        k.LowShelf(13.7f, -11.5f, 90f, sweet, I("Crisps"), I("Can"), I("Soda"));
        k.Put("cork_board", 17.4f, -14.44f, 0f, 1.9f, false); k.Put("poster_camera", 15.4f, -14.44f, 0f, -0.75f, false, 0.85f); k.Put("bookshelf", 20f, -14.25f, 0f); k.Put("stool", 20.2f, -11.9f); k.Put("baskets", 14.8f, -9.5f); k.Put("plant", 20.2f, -9.8f, 70f);
        k.Put("bed", 12.1f, -17.7f, 0f); k.Coats(15.5f, -17.8f, 30f); k.Put("fridge_home", 17.6f, -15.1f, 180f); k.Put("rug", 17.4f, -16.7f, 0f, 0.025f, false, 0.7f); k.Put("lamp_floor", 11.6f, -16.1f);
        k.Stand("office_desk", 20.4f, -16.2f, -90f, 0.75f, 0.62f, 0.2f, false, 1f, sweet); k.Put("chair", 20.3f, -17.6f, 10f);
        // Behind it: firewood and the bins
        for (int i = 0; i < 6; i++) for (int j = 0; j < 4 - i % 2; j++) k.Box(V(21.75f, 0.13f + j * 0.25f, -14.6f + i * 0.27f), V(0.9f + (i + j) % 3 * 0.08f, 0.23f, 0.23f), (i + j) % 3 == 0 ? "tan" : "brown", Quaternion.Euler(0f, (i * 5 + j * 3) % 7 - 3f, 0f));
        k.Collider(V(21.75f, 0.5f, -13.9f), V(1f, 1f, 1.7f), Quaternion.identity);
        k.Put("dumpster", 12.8f, -20.2f, 180f); k.Put("crate", 14.6f, -19.8f, 12f); k.Put("crate", 14.5f, -19.8f, 40f, 0.8f); k.Put("barrel_blue", 20.3f, -19.7f); k.Put("golf_cart", 24f, -7.8f, 190f);

        // Three campfires, each with its logs, its light and its own lot of campers
        foreach (Vector3 f in new[] { V(-3f, 20f, -3f), V(22f, 75f, 5f), V(-21f, 50f, 1f) })
        {
            k.Put("campfire", f.x, f.z, f.y);
            k.Lamp(f.x, 1.9f, f.z, 9f, 9f, C(1f, 0.58f, 0.26f), false);
            for (int i = 0; i < 4; i++)
            {
                float a = f.y + i * 90f + i % 2 * 9f;
                Vector3 p = Quaternion.Euler(0f, a, 0f) * Vector3.forward * 2.5f;
                k.Put("log_seat", f.x + p.x, f.z + p.z, a);
            }
        }
        k.Put("tent_camp", -10f, 1.8f, 124f); k.Put("tent_camp_teal", -3.6f, 6f, 178f); k.Put("tent_camp", 5.4f, 0.6f, 247f); k.Put("lights_string", -3f, 3.3f, 0f, 0f, false);
        k.Stand("picnic", -8.4f, -7f, 35f, 0.76f, 1.6f, 0.2f, true, 1.1f, sweet, I("Soda"));
        k.Table("table_plain", 2.6f, -7.6f, -52f, true, sweet, I("Crisps"));
        k.Put("cooler", -6.6f, 0.6f, 120f); k.Put("cooler", 2.9f, 1.8f, 230f); k.Put("lounger", -7.4f, 3.7f, 130f); k.Put("radio", -2.3f, -0.6f, 170f, 0.42f, false); k.Put("crate", 0.9f, -9.2f, 20f);

        k.Put("tent_camp_teal", 26.6f, 8.6f, 232f); k.Put("tent_camp", 27f, 1.6f, 305f); k.Put("lights_string", 22f, 11.4f, 0f, 0f, false);
        k.Table("table_farm", 21.6f, 9.8f, 180f, true, sweet, I("Honey"));
        k.Stand("picnic", 23f, -2.4f, 12f, 0.76f, 1.6f, 0.2f, true, 1.1f, I("Pie"), I("Soda"), sweet);
        k.Put("cooler", 18.6f, 4.6f, 80f); k.Put("umbrella_teal", 23f, -2.4f, 0f, 0f, false); k.Put("bicycle", 28.8f, 5.2f, 20f); k.Put("teddy", 24.6f, 7f, 215f, 0f, false);

        k.Put("tent_camp", -26f, 4.6f, 125f); k.Put("tent_camp_teal", -25.6f, -3.8f, 45f); k.Put("lights_string", -20.6f, 7.2f, 0f, 0f, false);
        k.Table("table_plain", -21.8f, 6f, 180f, true, sweet, I("Can"));
        k.Stand("picnic", -17f, -4.8f, -15f, 0.76f, 1.6f, 0.2f, true, 1.1f, I("Crisps"), sweet);
        k.Put("cooler", -17.4f, 2.8f, 100f); k.Put("cooler", -23.4f, 4.6f, 30f); k.Put("beach_umbrella", -17f, -4.8f, 0f, 0f, false); k.Put("chair_red", -22.4f, -3f, 25f); k.Put("chair", -21.3f, -3.4f, 5f); k.Put("backpack", -23.3f, -1.9f, 60f, 0.2f, false);

        // The boat hire on the beach
        k.Put("tent_mustard", 0.4f, 14f, 180f, 0f, false);
        foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) k.Collider(V(0.4f + x * 1.45f, 1.2f, 14f + z * 1.45f), V(0.12f, 2.4f, 0.12f), Quaternion.identity);
        k.Table("stall_counter", 0.4f, 13f, 180f, false, sweet, I("Soda")); k.Put("stool", 0.7f, 14.6f);
        k.Put("canoe", -4.4f, 14.4f, 78f); k.Put("canoe", -15.4f, 12.4f, 100f); k.Put("surfboards", 22.4f, 14f, 195f);
        k.Put("lounger", 17.8f, 14.8f, -5f); k.Put("lounger", 19.8f, 15f, 12f); k.Put("beach_umbrella", 18.8f, 14.6f, 0f, 0f, false); k.Put("cooler", 18.8f, 15.6f, 160f); k.Put("log_seat", 27f, 13.4f, 70f); k.Put("bench", -20.6f, 11.4f, 10f);

        // Entrance, car park, toilets
        k.Put("sign_camp", -9.8f, -23.2f, 170f); k.Put("mailbox", -4.2f, -25f, 180f); k.Put("log_seat", -9.8f, -24.2f, 170f);
        k.Fence(-31f, -28.6f, -9f, -28.6f); k.Fence(-3f, -28.6f, 31f, -28.6f);
        k.Put("car_teal", -22.6f, -18.2f, 130f); k.Put("van", -23.2f, -23.4f, 80f); k.Put("car_cream", -16.6f, -17f, 200f); k.Streetlamp(-13f, -24.4f, -60f, C(1f, 0.85f, 0.6f), 12f);
        k.Put("portaloo", -11.8f, -12.8f, 90f); k.Put("portaloo", -11.8f, -11.4f, 90f); k.Put("bin", -11.3f, -10.1f); k.Put("barrel_blue", -12f, -14.2f); k.Put("bin", 9.6f, -7.6f); k.Put("bench", 8f, -2.2f, 180f);

        // No bears (probably)
        k.Put("teddy", 28.4f, -25.6f, -62f, 0f, true, 5.2f); k.Stand("picnic", 24.6f, -23.6f, -62f, 0.76f, 1.6f, 0.2f, true, 1.1f, I("Honey"), I("Pie"));

        // Places to hide: bushes, and reeds by the water that are tall enough to stand in
        foreach (Vector3 b in new[] { V(-9.8f, 20f, -16.4f), V(-0.4f, 70f, -10.6f), V(6.8f, 0f, -8.4f), V(8.9f, 90f, -14.4f), V(24f, 90f, -12.4f), V(-12.8f, 30f, 6f), V(-13.6f, 60f, -0.6f), V(14.4f, 80f, 0.8f), V(13f, 10f, 6.6f), V(-26f, 0f, 9.2f), V(22.2f, 0f, -20.4f), V(-28.6f, 85f, -13f) }) k.Bush(b.x, b.z, b.y);
        void Reeds(float x, float z, float turn, bool tall)
        {
            for (int i = -1; i < 2; i++) { Vector3 p = Quaternion.Euler(0f, turn, 0f) * V(i * 1.25f, 0f, i % 2 * 0.3f); k.Put("grass_tall", x + p.x, z + p.z, turn + i * 70f, 0f, false, tall ? 1.75f : 1.3f); }
            k.Hide(x, z, 4f, 2f, tall, turn);
        }
        Reeds(4.9f, 16.8f, 5f, true); Reeds(13.9f, 15f, -10f, true); Reeds(-9.4f, 13.4f, 5f, true); Reeds(28.4f, -4.4f, 60f, false); Reeds(3f, -18.4f, 0f, false); Reeds(-16.4f, -9.4f, 20f, false); Reeds(-28f, 13f, 0f, true); Reeds(9.6f, 3.4f, 110f, false);

        foreach (Vector3 t in new[] { V(-12.6f, 1.2f, -17.6f), V(2.2f, 1.1f, -13.6f), V(9.4f, 1f, -0.2f), V(-7.8f, 1.25f, 7.6f), V(-24.4f, 1.1f, 12.4f), V(5.6f, 1.2f, -25.6f), V(28f, 1.3f, -9f), V(25.4f, 1.1f, -16.6f), V(-28.6f, 1.2f, -8f), V(-23.4f, 1f, -11.6f), V(17.6f, 1.2f, -26f), V(29f, 1.1f, 13f), V(17f, 0.9f, 3f) }) k.Tree((int)Mathf.Abs(t.x) % 3 == 1 ? "tree" : "pine", t.x, t.z, t.y);
        k.Forest(32, 0f, -2f, 37f, 33f, 78f, 282f, "pine", "pine", "tree");
        k.Wild(21, 80, -31f, -28f, 31f, 12f, "flowers", "grass_tall", "flowers"); k.Wild(22, 40, -60f, -55f, 60f, -31f, "grass_tall", "bush");
        k.Lawn(-46f, -44f, 46f, 18f); k.Sky(new Rect(-38f, -36f, 76f, 80f), false, false, Weather.EKind.Sunny, Weather.EKind.Breezy, Weather.EKind.Cloudy, Weather.EKind.Rain, Weather.EKind.Fog);
        Getaway canoe = k.Vehicle("canoe", 10.78f, 27.5f, 0f, new Vector3(0f, 1.35f, -1.35f), "Paddle off", "Slip away over the lake in the canoe at the end of the jetty.", 0f, 0f, 0f, true, 5f);
        End(k, "Campsite", canoe, k.Point("Checkout", 17f, -12.6f, 90f), k.Point("Exit", -16f, -24.6f, 30f), null, k.Area(-3f, -3f, 15f, 15f), k.Area(15.5f, -11.8f, 5f, 4.4f), k.Area(21f, 3f, 11f, 12f), k.Area(-20f, 0f, 11f, 12f), k.Area(4f, 10f, 16f, 5f));
    }
}
