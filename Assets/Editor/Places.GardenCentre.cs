using System.Collections.Generic;
using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- the garden centre: glasshouses on a misty spring morning
    public static void GardenCentre()
    {
        PlaceKit k = Begin("GardenCentre", -14f, -18.6f, 35f);
        Sky("GardenCentre", 36f, -58f, C(1f, 0.96f, 0.80f), 1.45f, C(0.60f, 0.70f, 0.70f), C(0.56f, 0.62f, 0.50f), C(0.34f, 0.38f, 0.26f), C(0.28f, 0.62f, 0.72f), C(0.66f, 0.86f, 0.84f), 0f, C(0.87f, 0.95f, 0.86f), 40f, 140f);
        k.Ground(-120f, -120f, 120f, 120f, "grass");
        k.Bounds(-31f, -28.4f, 31f, 29f);
        k.Road(-120f, 120f, -24.8f);
        Hills(k, "grass", 112f);
        Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        Vector2 P(float x, float z) => new Vector2(x, z);
        void Pane(Vector3 a, Vector3 b, Vector3 c, Vector3 d) { k.Face(null, a, b, c, d); k.Face(null, d, c, b, a); }
        void Rib(Vector3 a, Vector3 b, float t) => k.Box((a + b) / 2f, V(t, t, (b - a).magnitude), "white", Quaternion.LookRotation(b - a));
        // A glass wall on a low sill. Doors are pairs of numbers: from, to.
        void Glazed(float ax, float az, float bx, float bz, params float[] doors)
        {
            float length = (V(bx, 0f, bz) - V(ax, 0f, az)).magnitude, at = 0.3f;
            var gaps = new List<PlaceKit.Gap>();
            for (int i = 0; i < doors.Length; i += 2)
            {
                if (doors[i] - 0.25f - at > 0.7f) gaps.Add(PlaceKit.Window(at, doors[i] - 0.25f, 0.8f, 3.1f));
                gaps.Add(PlaceKit.Door(doors[i], doors[i + 1], 2.6f)); at = doors[i + 1] + 0.25f;
            }
            if (length - 0.3f - at > 0.7f) gaps.Add(PlaceKit.Window(at, length - 0.3f, 0.8f, 3.1f));
            k.Wall(ax, az, bx, bz, 3.4f, "white", "white", false, gaps.ToArray());
        }
        Item pineapple = I("Pineapple"), honey = I("Honey"), lemonade = I("Lemonade"), cookies = I("Cookies"), banana = I("Banana"), pumpkin = I("Pumpkin"), candy = I("Candy");

        // ------------------------------------------------ paths
        k.Path("tan", 3f, P(-3f, -21.4f), P(-3.4f, -13f), P(-1f, -6f), P(0f, 0f)); k.Path("tan", 2.4f, P(-1.6f, -7f), P(11f, -5.2f)); k.Path("tan", 2.4f, P(-1.6f, -7f), P(-11.4f, -5f), P(-11.4f, 3f), P(-15f, 3f)); k.Path("tan", 2f, P(-11.4f, 3f), P(-11f, 8f), P(-8f, 8f));
        k.Path("tan", 2f, P(8f, 8f), P(12f, 8.4f), P(13f, 1.4f), P(14.9f, 0.4f)); k.Path("tan", 2.2f, P(12f, 8.4f), P(20f, 9f), P(20.9f, 17f)); k.Path("tan", 2f, P(0f, 16f), P(0f, 17.6f), P(-10f, 18f), P(-18.2f, 16.6f), P(-18.2f, 14f)); k.Path("tan", 2f, P(0f, 17.6f), P(11.4f, 18.4f), P(12f, 20.9f), P(14f, 20.9f));
        k.Path("tan", 1.8f, P(-24f, -8f), P(-23f, -11f), P(-12f, -11.6f), P(-3.4f, -13f)); k.Path("tan", 1.8f, P(-11f, 18f), P(-15f, 22.6f), P(-24f, 22.4f)); k.Path("tan", 1.8f, P(3f, 25.6f), P(3f, 27.2f), P(-10f, 27f), P(-13f, 22f)); k.Path("tan", 1.8f, P(3f, 27.2f), P(12.4f, 27f), P(12f, 20.9f));
        k.Ground(9f, -21.3f, 29f, -12f, "grey", 0.012f); for (int i = 0; i < 7; i++) k.Ground(10.4f + i * 2.9f, -16.6f, 10.52f + i * 2.9f, -12.2f, "cream", 0.02f);
        k.Ground(26.4f, -11f, 30.4f, 19f, "soil", 0.013f); k.Ground(22f, 13.6f, 26.4f, 16.8f, "soil", 0.013f); k.Path("tan", 2.4f, P(18.2f, -12f), P(18.2f, -10.4f));

        // ------------------------------------------------ the tropical house: eight glass walls and a glass dome
        const float ox = 0f, oz = 8f; Vector3 O(int i, float r, float y) => V(ox + Mathf.Sin((i * 45f - 202.5f) * Mathf.Deg2Rad) * -r, y, oz + Mathf.Cos((i * 45f - 202.5f) * Mathf.Deg2Rad) * r);
        for (int i = 0; i < 8; i++)
        {
            Vector3 a = O(i, 8.66f, 0f), b = O(i + 1, 8.66f, 0f); if (i % 2 == 0) Glazed(a.x, a.z, b.x, b.z, 2.1f, 4.5f); else Glazed(a.x, a.z, b.x, b.z);
            float[] r = { 8.7f, 7.6f, 5.2f, 1.5f }, y = { 3.5f, 5.0f, 6.5f, 7.3f };
            for (int j = 0; j < 3; j++) { Pane(O(i, r[j], y[j]), O(i, r[j + 1], y[j + 1]), O(i + 1, r[j + 1], y[j + 1]), O(i + 1, r[j], y[j])); Rib(O(i, r[j], y[j]), O(i, r[j + 1], y[j + 1]), 0.12f); Rib(O(i, r[j + 1], y[j + 1]), O(i + 1, r[j + 1], y[j + 1]), 0.09f); }
        }
        k.Box(V(ox, 7.4f, oz), V(2.7f, 0.2f, 2.7f), "white"); k.Box(V(ox, 7.7f, oz), V(1.5f, 0.5f, 1.5f), "white"); k.Box(V(ox, 8.5f, oz), V(0.08f, 1.2f, 0.08f), "charcoal"); k.Put("chicken", ox, oz, 60f, 8.9f, false, 1.5f);
        k.Collider(V(ox, 3.5f, oz), V(15.8f, 0.1f, 7f), Quaternion.identity); k.Collider(V(ox, 3.5f, oz), V(7f, 0.1f, 15.8f), Quaternion.identity); k.Collider(V(ox, 3.5f, oz), V(11.4f, 0.1f, 11.4f), Quaternion.identity);
        k.Disc(ox, oz, 7.6f, 7.6f, "tile_b", 0.016f, 0f);
        k.Disc(ox, oz, 1.6f, 1.6f, "teal", 0.05f); k.Collider(V(ox, 0.6f, oz), V(2.5f, 1.2f, 2.5f), Quaternion.identity, 2); k.Collider(V(ox, 0.6f, oz), V(2.5f, 1.2f, 2.5f), Quaternion.Euler(0f, 45f, 0f), 2);
        for (int i = 0; i < 13; i++) { float a = i * 0.483f; k.Box(V(ox + Mathf.Sin(a) * 1.72f, 0.14f, oz + Mathf.Cos(a) * 1.72f), V(0.62f + i % 3 * 0.1f, 0.3f + i % 2 * 0.1f, 0.42f), i % 3 == 0 ? "steel" : "grey", Quaternion.Euler(6f, a * 57f + i * 9f, 4f)); }
        k.Put("gnome_fish", ox - 0.2f, oz + 1.7f, 175f, 0.24f, false, 0.7f);
        foreach (int sx in new[] { -1, 1 })
            foreach (int sz in new[] { -1, 1 })
            {
                float x = sx * 4.1f, z = oz + sz * 4.1f, t = sx * sz * 45f; k.Disc(x, z, 2.05f, 2.05f, "soil", 0.024f); k.Hide(x, z, 3.4f, 2.6f, true, t);
                k.Put("banana_plant", x + sx * 0.1f, z + sz * 0.1f, 40f + sx * 70f + sz * 20f, 0f, false, 0.86f); k.Put("banana_plant", x - sx * 0.9f, z + sz * 0.9f, 170f + sz * 40f, 0f, false, 0.6f);
                k.Put("plant", x + sx * 0.9f, z - sz * 1.1f, 30f * sx, -0.3f, false, 1.1f); k.Put("grass_tall", x - sx * 0.6f, z - sz * 0.7f, 50f, 0f, false, 0.9f); k.Put("pineapple_bush", x - sx * 1.5f, z - sz * 0.2f, sx * 60f, -0.34f, false);
            }
        k.Stand("pedestal", 1.85f, 13.4f, -90f, 0.96f, 0.62f, 0f, false, 1f, pineapple); k.Stand("pedestal", -1.85f, 2.6f, 90f, 0.96f, 0.62f, 0f, false, 1f, pineapple); k.Stand("pedestal", 5.4f, 6.15f, 0f, 0.96f, 0.62f, 0f, false, 1f, banana); k.Stand("pedestal", -5.4f, 9.85f, 180f, 0.96f, 0.62f, 0f, false, 1f, pineapple);
        k.Lamp(0f, 5.4f, 8f, 5f, 11f, C(1f, 0.92f, 0.7f), false); k.Camera(1.7f, 3f, 15.7f, 190f);

        // ------------------------------------------------ the long seedling house in the west
        Glazed(-27f, -8f, -15f, -8f, 2.1f, 4.1f); Glazed(-15f, -8f, -15f, 14f, 10f, 12f); Glazed(-15f, 14f, -27f, 14f, 2.2f, 4.2f); Glazed(-27f, 14f, -27f, -8f);
        for (int i = 0; i <= 10; i++)
        {
            float z = -8f + i * 2.2f; foreach (int s in new[] { -1, 1 }) { Rib(V(-21f + s * 6.2f, 3.4f, z), V(-21f, 5.5f, z), 0.1f); if (i < 10) Pane(V(-21f + s * 6.2f, 3.42f, z), V(-21f, 5.52f, z), V(-21f, 5.52f, z + 2.2f), V(-21f + s * 6.2f, 3.42f, z + 2.2f)); }
            if (i % 5 == 0) { k.Face(null, V(-27f, 3.5f, z), V(-21f, 5.5f, z), V(-15f, 3.5f, z)); k.Face(null, V(-15f, 3.5f, z), V(-21f, 5.5f, z), V(-27f, 3.5f, z)); Rib(V(-27f, 3.4f, z), V(-15f, 3.4f, z), 0.1f); }
        }
        Rib(V(-21f, 5.54f, -8.3f), V(-21f, 5.54f, 14.3f), 0.18f); k.Collider(V(-21f, 3.45f, 3f), V(12f, 0.1f, 22f), Quaternion.identity);
        k.Tiles(-26.9f, -7.9f, -15.1f, 13.9f, 1.1f, "tile_b", "tile_a"); k.Ground(-22.3f, -5.4f, -19.7f, 1.2f, "soil", 0.03f); k.Ground(-22.3f, 4.6f, -19.7f, 11.2f, "soil", 0.03f);
        foreach (float z in new[] { -2.1f, 7.9f }) { foreach (int s in new[] { -1, 1 }) { k.Box(V(-21f + s * 1.35f, 0.09f, z), V(0.12f, 0.18f, 6.7f), "wood"); k.Box(V(-21f, 0.09f, z + s * 3.35f), V(2.8f, 0.18f, 0.12f), "wood"); } k.Hide(-21f, z, 2.3f, 6f, true); }
        for (int i = 0; i < 4; i++) k.Put("corn", -21.1f + i % 2 * 0.3f, -4.4f + i * 1.55f, i % 2 * 180f, 0f, false, 0.92f);
        for (int i = 0; i < 3; i++) k.Put("banana_plant", -21f, 5.8f + i * 2.1f, i * 100f, 0f, false, 0.8f); for (int i = 0; i < 4; i++) k.Put("grass_tall", -21.2f + i % 2 * 0.5f, 5.4f + i * 1.6f, i * 50f, 0f, false, 0.95f);
        void Bench(float x, float z, float turn, params Item[] goods) => k.Stand("garden_bench", x, z, turn, 0.8f, 2.2f, 0.2f, false, 1.05f, goods);
        Bench(-26.3f, -5.6f, 90f, pumpkin, banana); Bench(-26.3f, -2.6f, 90f, pineapple); Bench(-26.3f, 3f, 90f, lemonade, banana); Bench(-26.3f, 7.6f, 90f, pumpkin); Bench(-26.3f, 10.6f, 90f, pineapple, pumpkin); Bench(-15.7f, -4.8f, -90f, banana, honey); Bench(-15.7f, 8f, -90f, pineapple, banana); Bench(-15.7f, -1.4f, -90f, pumpkin);
        k.Put("garden_barrow", -24.6f, 12.2f, 200f); k.Put("gnome_wave", -26.2f, 13.2f, 130f); k.Put("water_cooler", -26.5f, 0.2f, 90f); k.Put("stock_bags", -15.8f, 11.8f, -90f, 0f, true); k.Put("gnome_thief", -20.4f, 2.6f, 60f);
        k.Camera(-26.7f, 3f, 13.6f, 145f);

        // ------------------------------------------------ the shop
        const float h = 4f;
        k.Wall(11f, -10.4f, 26f, -10.4f, h, "wood", "cream", false, PlaceKit.Window(0.6f, 5f, 0.6f), PlaceKit.Door(6f, 8.4f, 2.7f), PlaceKit.Window(9.4f, 14.4f, 0.6f)); k.Wall(26f, -10.4f, 26f, 0f, h, "wood", "cream", false, PlaceKit.Window(5.6f, 8.6f, 1.2f, 2.8f));
        k.Wall(26f, 0f, 11f, 0f, h, "wood", "cream", false, PlaceKit.Window(1f, 4f, 1.2f, 2.8f), PlaceKit.Window(5.6f, 8.4f, 1.2f, 2.8f), PlaceKit.Door(10.2f, 12f)); k.Wall(11f, 0f, 11f, -10.4f, h, "wood", "cream", false, PlaceKit.Door(4.2f, 6f), PlaceKit.Window(7f, 9.6f, 0.6f));
        k.Room(11.1f, -10.3f, 25.9f, -0.1f, 3.6f, 1f, "wood", "card", "cream", "leaf_dark"); k.Put("sign_garden", 18.2f, -10.54f, 180f, 3.45f, false); k.Put("awning", 13.8f, -10.54f, 180f, 2.95f, false, 0.45f); k.Put("awning", 22.9f, -10.54f, 180f, 2.95f, false, 0.5f);
        for (int i = 0; i < 3; i++) { k.Lamp(14f + i * 4.6f, 3.55f, -3f, 4f, 8f, C(1f, 0.95f, 0.82f)); k.Lamp(14f + i * 4.6f, 3.55f, -7.4f, 4f, 8f, C(1f, 0.95f, 0.82f)); }
        k.Counter(22.6f, -6f, -90f, 4.2f, 0.9f, 1f, "leaf_dark", "wood", false, honey, cookies); k.Put("lemonade", 22.7f, -7.6f, -70f, 1f, false, 1.4f); k.Put("stool", 24f, -6f); k.Put("bookshelf", 25.7f, -7.4f, -90f); k.Put("plant", 25.2f, -9.6f, 40f);
        k.LowShelf(14.1f, -7.7f, 90f, honey, candy, cookies); k.LowShelf(19f, -2.8f, 0f, lemonade, candy, cookies); k.Table("table_farm", 23.6f, -1.3f, 180f, false, honey, pumpkin); k.Coats(12.4f, -1.4f, 20f); k.Put("display", 16.9f, -5.6f, 110f, 0f, true, 0.75f);
        k.Box(V(20f, 0.25f, -8.6f), V(1.5f, 0.5f, 1.3f), "red_dark", null, true); k.Put("gnome_wave", 19.7f, -8.7f, 170f, 0.5f, false); k.Put("gnome_fish", 20.3f, -8.4f, 200f, 0.5f, false, 0.8f); k.Put("poster_banana", 11.15f, -9.6f, 90f, -0.5f, false, 0.9f); k.Put("board_cup", 25.85f, -3.2f, -90f, 2.4f, false, 0.5f); k.Camera(25.7f, 3.1f, -0.4f, 235f);

        // ------------------------------------------------ the front court: a giant watering can, juice, and plants for sale
        k.Put("garden_can", -9.2f, -15.2f, 205f); k.Tiles(1.6f, -11.6f, 9.6f, -8f, 1f, "tile_a", "tile_b", 0.015f);
        k.Put("tent_mustard", -8f, -7.8f, 0f, 0f, false); foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) k.Collider(V(-8f + x * 1.45f, 1.2f, -7.8f + z * 1.45f), V(0.12f, 2.4f, 0.12f), Quaternion.identity);
        k.Table("stall_counter", -8f, -7f, 0f, true, lemonade, pineapple); k.Put("pineapple_bush", -6.1f, -9.6f, 0f); k.Put("bin", -10.4f, -9f); k.Put("umbrella_teal", 6f, -9.6f, 0f, 0f, false); k.Put("picnic", 6f, -9.6f, 8f); k.Put("bench", 2.4f, -11.2f, 0f);
        for (int i = 0; i < 4; i++) k.Put("topiary", 2.6f + i * 2.1f, -3.4f, i * 40f, 0f, true, i % 2 == 0 ? 1f : 0.8f); Bench(6.6f, -1f, 0f, pumpkin, banana); k.Put("garden_barrow", 9.2f, 1.2f, 140f); k.Put("gnome_wave", 3.6f, -1f, 160f); k.Put("gnome_thief", 1.6f, -2.2f, 200f);
        k.Bush(-13.2f, -8.6f, 90f); k.Bush(-5f, -2.4f, 20f); k.Bush(9.2f, 4.2f, 90f); k.Bush(-12.6f, 12.6f, 60f); k.Bush(1f, -15.4f, 80f); k.Bush(28.6f, -9.6f, 0f); k.Bush(17f, -20.2f, 5f); k.Bush(29.6f, 21.6f, 90f); k.Bush(-22.6f, -12.8f, 0f);
        k.Put("car_teal", 11.9f, -14.6f, 0f); k.Put("van", 20.6f, -14.8f, 180f); k.Put("car_cream", 26.4f, -14.5f, 0f); k.Put("trolley", 15.6f, -11.4f, 80f); k.Put("trolley", 14.6f, -11.4f, 80f); k.Put("price_sign", 7.4f, -18.6f, 180f, 0f, true, 0.7f); k.Put("mailbox", -0.4f, -20.4f, 180f); k.Put("streetlamp", 9f, -20.6f, 0f); k.Put("streetlamp", -4.6f, -20.9f, 0f);

        // ------------------------------------------------ trees and pots for sale in the east, with the compost bays
        for (int i = 0; i < 3; i++) for (int j = 0; j < 2; j++) { float x = 15.6f + i * 3.6f, z = 3.6f + j * 2.4f; k.Box(V(x, 0.25f, z), V(0.8f, 0.5f, 0.8f), i % 2 == 0 ? "orange" : "teal", null, true); k.Tree(j == 0 ? "tree" : "pine", x, z, 0.52f + (i + j) % 2 * 0.1f); }
        Bench(15.4f, 11.4f, 180f, pineapple, pumpkin); k.Put("pineapple_bush", 13.4f, 11.8f, 0f); k.Put("hedge", 17.6f, 13.8f, 0f, 0f, true, 0.9f);
        string[] heap = { "soil", "wood_dark", "tan" }; for (int i = 0; i < 3; i++) { float z = 2.4f + i * 3.6f; k.Box(V(24.6f, 0.5f, z - 1.8f), V(2.6f, 1f, 0.2f), "wood_dark", null, true); k.Hill(24.8f, z, 1.25f, 0.9f, heap[i]); k.Collider(V(24.9f, 0.4f, z), V(1.5f, 0.8f, 1.6f), Quaternion.identity); }
        k.Box(V(24.6f, 0.5f, 11.4f), V(2.6f, 1f, 0.2f), "wood_dark", null, true); k.Box(V(26f, 0.5f, 6f), V(0.2f, 1f, 11f), "wood_dark", null, true); k.Fort(23.8f, 13.4f, 180f); k.Put("stock_bags", 20.9f, 1.9f, 90f, 0f, true); k.Put("garden_barrow", 17.4f, 1.7f, 80f);

        // ------------------------------------------------ the tool shed
        k.Wall(14f, 17.4f, 24f, 17.4f, 3.2f, "leaf_dark", "wood", false, PlaceKit.Window(1.2f, 4f, 1.2f, 2.4f), PlaceKit.Door(5.9f, 7.9f, 2.5f)); k.Wall(24f, 17.4f, 24f, 26f, 3.2f, "leaf_dark", "wood", false, PlaceKit.Window(3f, 5.4f, 1.2f, 2.4f)); k.Wall(24f, 26f, 14f, 26f, 3.2f, "leaf_dark", "wood", false, PlaceKit.Window(3.6f, 6.4f, 1.2f, 2.4f)); k.Wall(14f, 26f, 14f, 17.4f, 3.2f, "leaf_dark", "wood", false, PlaceKit.Door(4.1f, 6f, 2.5f));
        k.Tiles(14.1f, 17.5f, 23.9f, 25.9f, 1f, "card", "wood"); k.Slab(14.1f, 17.5f, 23.9f, 25.9f, 3.1f, 0.08f, "wood"); k.Gable(14f, 17.4f, 24f, 26f, 3.3f, 2.2f, "red_dark", "leaf_dark"); k.Lamp(19f, 3f, 21.7f, 6f, 10f, C(1f, 0.85f, 0.6f)); k.Put("sign_staff", 20.9f, 17.26f, 180f, 2.95f, false, 0.7f);
        k.Rack(21.5f, 21.6f, -90f, honey, lemonade, candy); k.Table("table_plain", 19f, 24.9f, 180f, false, honey, honey, cookies); k.Put("garden_barrow", 15.4f, 24.4f, 150f); k.Put("tyres", 23.2f, 25.2f); k.Put("barrel_red", 23.3f, 18.2f); k.Put("crate", 15f, 18.4f, 10f); k.Put("crate", 15f, 18.4f, 30f, 0.8f, false, 0.8f); k.Hide(16.6f, 18.4f, 1.5f, 1.5f, false); k.Put("moving_boxes", 17.8f, 18.1f, 0f); k.Put("wardrobe", 16.8f, 25.4f, 180f, 0f, false, 0.8f);

        // ------------------------------------------------ the pond, a bridge, and gnomes who take fishing seriously
        k.Disc(3f, 22.2f, 7.4f, 3.7f, "leaf_dark", 0.022f, 0.04f); k.Disc(3f, 22.2f, 7f, 3.35f, "teal", 0.034f, 0.04f);
        foreach (int s in new[] { -1, 1 }) { k.Collider(V(3f + s * 3.1f, 1f, 22.2f), V(4.2f, 2f, 5.9f), Quaternion.identity, 2); k.Collider(V(3f + s * 5.7f, 1f, 22.2f), V(1.6f, 2f, 3.4f), Quaternion.identity, 2); k.Box(V(3f + s * 1.05f, 0.95f, 22.2f), V(0.1f, 0.1f, 7f), "red"); for (int i = 0; i < 5; i++) k.Box(V(3f + s * 1.05f, 0.5f, 19f + i * 1.6f), V(0.14f, 1f, 0.14f), "red_dark"); }
        for (int i = 0; i < 12; i++) k.Box(V(3f, 0.05f, 18.95f + i * 0.59f), V(2.1f, 0.06f, 0.52f), i % 3 == 0 ? "wood_dark" : "wood");
        for (int i = 0; i < 6; i++) { float x = -1.6f + i * 2f + (i > 2 ? 0.6f : -0.6f), z = 22f + Mathf.Sin(i * 2.2f) * 1.6f; k.Disc(x, z, 0.42f, 0.42f, "leaf", 0.042f); if (i % 2 == 0) k.Put("flowers", x, z, i * 60f, 0f, false, 0.35f); }
        k.Put("gnome_fish", -2.4f, 18.9f, 25f); k.Put("gnome_fish", 8f, 25.4f, 215f); k.Put("gnome_fish", 10.6f, 23.4f, 260f, 0f, true, 0.85f); k.Put("bench", 6.6f, 28f, 180f); k.Put("gnome_wave", 7.4f, 18.4f, 200f);
        foreach (Vector2 g in new[] { P(-4.8f, 24.6f), P(10.9f, 20.6f) }) { k.Put("grass_tall", g.x, g.y, g.x * 40f, 0f, false, 1.35f); k.Hide(g.x, g.y, 2.4f, 1.8f, false); }
        // The gnomes hold a meeting. One of them is not a gnome's gnome.
        for (int i = 0; i < 7; i++) { float a = i * 0.8976f; k.Put(i == 4 ? "gnome_thief" : i % 3 == 0 ? "gnome_fish" : "gnome_wave", -9f + Mathf.Sin(a) * 1.7f, 22.4f + Mathf.Cos(a) * 1.7f, a * Mathf.Rad2Deg + 180f, 0f, false, i % 2 == 0 ? 1f : 0.8f); }
        k.Collider(V(-9f, 0.5f, 22.4f), V(3.4f, 1f, 3.4f), Quaternion.identity); k.Put("log_seat", -9f, 22.4f, 20f, 0f, false, 0.8f); k.Put("pie", -9f, 22.4f, 0f, 0.34f, false, 1.4f);

        // ------------------------------------------------ the bee garden
        for (int i = 0; i < 4; i++)
        {
            float x = -27.6f + i * 2.5f, z = 26.4f - i % 2 * 0.7f; string c = new[] { "cream", "shirt_blue", "mustard", "white" }[i];
            for (int j = 0; j < 3; j++) { k.Box(V(x, 0.45f + j * 0.34f, z), V(0.72f, 0.32f, 0.72f), j == 1 ? "white" : c); k.Box(V(x, 0.38f + j * 0.34f, z - 0.37f), V(0.4f, 0.05f, 0.03f), "ink"); } k.Box(V(x, 1.34f, z), V(0.86f, 0.08f, 0.86f), "steel"); k.Box(V(x, 0.15f, z), V(0.6f, 0.3f, 0.6f), "wood_dark"); k.Collider(V(x, 0.7f, z), V(0.8f, 1.4f, 0.8f), Quaternion.identity);
        }
        k.Table("table_farm", -21.4f, 20.2f, 0f, true, honey); k.Put("scarecrow", -29f, 21.6f, 100f); k.Put("board_wanted", -19f, 28.2f, 180f, 1.4f, false, 0.6f); for (int i = 0; i < 6; i++) k.Put("flowers", -28.6f + i * 1.7f, 24f + i % 2 * 0.6f, i * 50f, 0f, false, 1.3f); k.Bush(-27.6f, 18.6f, 10f); k.Bush(-16.4f, 25.2f, 70f);
        for (int i = 0; i < 4; i++) k.Put("hedge", -29f + i * 2.5f, 16.2f, 0f, 0f, true, 0.95f);

        k.Fence(-30.4f, -20.6f, -5.4f, -20.6f); k.Fence(-30.4f, -20.6f, -30.4f, 28.6f); k.Fence(30.6f, -11f, 30.6f, 28.6f); k.Fence(-30.4f, 28.6f, 30.6f, 28.6f);
        foreach (Vector3 t in new[] { V(-28.4f, -17f, 1.2f), V(-20f, -15.6f, 1f), V(-24f, -18.4f, 0.9f), V(28.4f, 24.8f, 1.1f), V(13f, 25.4f, 0.8f), V(4.6f, -17.6f, 1f), V(-12.6f, 16.2f, 0.9f), V(-29f, -11.4f, 1.1f) }) k.Tree("tree", t.x, t.y, t.z);
        k.Forest(30, 0f, 4f, 40f, 38f, -110f, 110f, "tree", "pine", "tree"); k.Tower(46f, -34f, 12f, 9f, 7f, "tan", "red_dark", false); k.Tower(-44f, -35f, 14f, 9f, 7f, "cream", "teal", false); k.Tower(10f, -37f, 16f, 9f, 7.4f, "shirt_blue", "charcoal", false);
        k.Wild(111, 46, -30f, -20f, 30f, 28f, "flowers", "flowers", "grass_tall"); k.Wild(112, 20, -60f, -60f, 60f, -30f, "grass_tall", "bush");
        k.Lawn(-46f, -42f, 46f, 44f, 0.2f); k.Sky(new Rect(-36f, -33f, 72f, 68f), false, false, Weather.EKind.Sunny, Weather.EKind.Rain, Weather.EKind.Breezy, Weather.EKind.Fog, Weather.EKind.Cloudy);
        Getaway mower = k.Vehicle("garden_mower", 28.2f, 16.4f, 180f, new Vector3(0f, 1.75f, -0.75f), "Mow your way out", "Take the ride-on mower by the tool shed. It is faster than it looks.", 0f, 0f, 0f, false, 9f);
        End(k, "GardenCentre", mower, k.Point("Checkout", 20.9f, -6f, 90f), k.Point("Exit", -3f, -20.4f, 0f), null, k.Area(17f, -4.6f, 9f, 7f), k.Area(0f, -5.4f, 16f, 3f), k.Area(0f, 5.2f, 3f, 2f), k.Area(-24.2f, 3f, 1.6f, 15f), k.Area(-17.9f, 3f, 1.6f, 14f), k.Area(18.4f, 9f, 9f, 2f), k.Area(0f, 17.6f, 12f, 1.4f), k.Area(-20f, 22.6f, 9f, 2.4f), k.Area(17.6f, 21f, 5f, 3f));
    }
}
