using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- the Temple of Bananas, deep in the jungle, in a green dusk
    public static void JungleTemple()
    {
        PlaceKit k = Begin("JungleTemple", -5f, -28.6f, 12f);
        Sky("JungleTemple", 20f, -62f, C(1f, 0.82f, 0.50f), 0.72f, C(0.34f, 0.46f, 0.40f), C(0.33f, 0.40f, 0.28f), C(0.20f, 0.23f, 0.14f), C(0.12f, 0.34f, 0.40f), C(0.88f, 0.78f, 0.46f), 0.1f, C(0.48f, 0.60f, 0.40f), 24f, 105f);
        k.Ground(-120f, -120f, 120f, 120f, "leaf_dark");
        k.Bounds(-34f, -32f, 32.6f, 34f);
        Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        Vector2 P(float x, float z) => new Vector2(x, z);
        Color torch = C(1f, 0.60f, 0.26f), moss = C(0.56f, 1f, 0.62f), gold = C(1f, 0.84f, 0.36f);
        PlaceKit.Gap Door(float from, float to) => PlaceKit.Door(from, to, 2.8f);
        PlaceKit.Gap Slit(float middle) => PlaceKit.Window(middle - 0.5f, middle + 0.5f, 1.3f, 2.9f);
        // Low enough for a thief on hands and knees, too low for a guard
        PlaceKit.Gap Crawl(float from, float to) => PlaceKit.Door(from, to, 1.3f);

        // Trails from the camp
        k.Path("soil", 3f, P(0f, -44f), P(-1f, -28f), P(-6f, -20f), P(-1f, -14f), P(0f, -8f)); k.Path("soil", 2f, P(-6f, -20f), P(-18f, -20f), P(-26f, -12f), P(-25f, 2f), P(-27f, 14f), P(-24f, 28f), P(-8f, 29f), P(8f, 28f), P(20.4f, 27f)); k.Path("soil", 2f, P(-1f, -14f), P(14f, -14f), P(20.6f, -8f), P(20.4f, 27f));

        // The river on the east side. It only flows one way: out
        k.Ground(22.4f, -120f, 34.6f, 120f, "straw", 0.014f); k.Water(23f, -120f, 34f, 120f); k.Ground(25f, -120f, 32f, 120f, "leaf", 0.036f);
        for (int i = 0; i < 16; i++) { k.Disc(26f + i * 7 % 6, -52f + i * 7.3f, 0.3f, 1.5f, "white", 0.045f, 0.1f); if (i % 3 != 1) k.Put("jun_rock", 32.6f + i % 2, -48f + i * 7f, i * 80f, 0f, false, 0.8f); }
        for (int i = 0; i < 7; i++) { k.Disc(31f - i % 2, -26f + i * 9f, 0.7f, 0.7f, "grass", 0.05f, 0.04f); if (i != 3) k.Put("grass_tall", 22.6f, -29f + i * 9.6f, i * 50f, 0f, false); }

        // Tier walls. Bands of old stone and square ribs keep every surface busy
        const float h1 = 4.2f, h2 = 7.6f, h3 = 11f;
        void Ribs(float x0, float z0, float x1, float z1, float y, float tall, float skip0 = 99f, float skip1 = 99f, float skip2 = 99f)
        {
            Vector3 a = V(x0, 0f, z0), d = V(x1 - x0, 0f, z1 - z0); int n = Mathf.RoundToInt(d.magnitude / 3f); Quaternion q = Quaternion.LookRotation(V(-d.z, 0f, d.x));
            for (int i = 0; i <= n; i++) { Vector3 p = a + d * (i / (float)n); float along = d.magnitude * i / n; if (Mathf.Abs(along - skip0) < 1.7f || Mathf.Abs(along - skip1) < 1.7f || Mathf.Abs(along - skip2) < 1.7f) continue; k.Box(p + Vector3.up * (y + tall / 2f), V(0.6f, tall, 0.24f), i % 2 == 0 ? "steel" : "olive", q); k.Box(p + Vector3.up * (y + tall * 0.72f), V(0.44f, 0.44f, 0.32f), i % 2 == 0 ? "gold" : "teal", q); }
            k.Box(a + d / 2f + Vector3.up * (y + tall - 0.2f), V(d.magnitude, 0.4f, 0.34f), "olive", q); k.Box(a + d / 2f + Vector3.up * (y + tall - 0.62f), V(d.magnitude, 0.12f, 0.28f), "mustard", q);
        }
        void Block(float x, float z, float sx, float sz, float tall, float turn = 0f, string color = "grey") { Quaternion q = Quaternion.Euler(0f, turn, 0f); k.Box(V(x, tall / 2f, z), V(sx, tall, sz), color, q, true); k.Box(V(x, tall + 0.03f, z), V(sx + 0.06f, 0.08f, sz + 0.06f), "olive", q); }

        // First tier, 36 by 32 metres. Doors: the mouth (south), the river gate (east), a broken wall (north), the vines (west)
        k.Wall(-18f, -8f, 18f, -8f, h1, "grey", "steel", false, PlaceKit.Door(16.4f, 19.6f, 3.2f), Slit(4f), Slit(10f), Slit(26f), Slit(32f)); k.Wall(18f, -8f, 18f, 24f, h1, "grey", "steel", false, Door(9f, 11f), Slit(4f), Slit(20f), Slit(27f)); k.Wall(18f, 24f, -18f, 24f, h1, "grey", "steel", false, PlaceKit.Door(15f, 18f, 3.4f), Slit(5f), Slit(25f)); k.Wall(-18f, 24f, -18f, -8f, h1, "grey", "steel", false, Door(6f, 8.4f), Door(22f, 24f), Slit(15f));
        Ribs(-18f, -8.16f, 18f, -8.16f, 0f, h1, 18f, 15f, 21f); Ribs(18.16f, -8f, 18.16f, 24f, 0f, h1, 10f); Ribs(18f, 24.16f, -18f, 24.16f, 0f, h1, 16.5f); Ribs(-18.16f, 24f, -18.16f, -8f, 0f, h1, 7.2f, 23f);
        // Second tier
        k.Wall(-12f, -2f, 12f, -2f, h2, "steel", "grey", false, Door(3f, 5f), Crawl(18.6f, 19.8f)); k.Wall(12f, -2f, 12f, 18f, h2, "steel", "grey", false, Slit(6f), Slit(14f)); k.Wall(12f, 18f, -12f, 18f, h2, "steel", "grey", false, Door(3f, 5f), Slit(12f), Crawl(20.4f, 21.6f)); k.Wall(-12f, 18f, -12f, -2f, h2, "steel", "grey", false, Door(9f, 11f), Slit(4f));
        Ribs(-12f, -2.16f, 12f, -2.16f, 0f, h2, 4f, 19.2f); Ribs(12.16f, -2f, 12.16f, 18f, 0f, h2, 6f, 14f); Ribs(12f, 18.16f, -12f, 18.16f, 0f, h2, 4f, 12f, 21f); Ribs(-12.16f, 18f, -12.16f, -2f, 0f, h2, 10f, 4f);
        // Third tier: the banana chamber. Its only proper door is at the back; the hole in the west wall is for cats and thieves
        k.Wall(-6f, 3f, 6f, 3f, h3, "tan", "mustard", false); k.Wall(6f, 3f, 6f, 13f, h3, "tan", "mustard", false); k.Wall(6f, 13f, -6f, 13f, h3, "tan", "mustard", false, PlaceKit.Door(4.8f, 7.2f, 3.2f)); k.Wall(-6f, 13f, -6f, 3f, h3, "tan", "mustard", false, Crawl(7f, 8.2f));
        Ribs(-6f, 2.84f, 6f, 2.84f, 0f, h3); Ribs(6.16f, 3f, 6.16f, 13f, 0f, h3); Ribs(6f, 13.16f, -6f, 13.16f, 0f, h3, 6f); Ribs(-6.16f, 13f, -6.16f, 3f, 0f, h3, 7.6f);
        // Roofs: rings that step up to a shrine. The west side of the first tier has fallen in and grown over
        void Roof(float x0, float z0, float x1, float z1, float y) { k.Slab(x0, z0, x1, z1, y, 0.35f, "grey"); k.Box(V((x0 + x1) / 2f, y + 0.38f, (z0 + z1) / 2f), V(x1 - x0 - 0.5f, 0.06f, z1 - z0 - 0.5f), "olive"); }
        Roof(-18.3f, -8.3f, 18.3f, -2f, h1); Roof(12f, -2f, 18.3f, 18f, h1); Roof(-12f, 18f, 18.3f, 24.3f, h1); Roof(-12.3f, -2.3f, 12.3f, 3f, h2); Roof(-12.3f, 13f, 12.3f, 18.3f, h2); Roof(-12.3f, 3f, -6f, 13f, h2); Roof(6f, 3f, 12.3f, 13f, h2); Roof(-6.4f, 2.6f, 6.4f, 13.4f, h3);
        k.Box(V(0f, 12.4f, 8f), V(7f, 2.2f, 6f), "tan", null, true); k.Box(V(0f, 13.8f, 8f), V(8f, 0.6f, 7f), "olive"); k.Box(V(0f, 14.6f, 8f), V(4.4f, 1.1f, 4f), "tan"); k.Put("banana", 0f, 8f, 90f, 15.1f, false, 9f);
        // Stairs up the front that end before they arrive
        for (int i = 0; i < 9; i++) foreach (int s in new[] { -1, 1 }) k.Box(V(s * 6.6f, 0.23f + i * 0.46f, -10.4f + i * 0.26f), V(2.2f, 0.46f, 0.3f), i % 2 == 0 ? "grey" : "steel"); foreach (int s in new[] { -1, 1 }) k.Collider(V(s * 6.6f, 1.6f, -9.3f), V(2.2f, 3.2f, 2.4f), Quaternion.identity);
        k.Put("jun_gate", 0f, -8.5f, 180f, 0f, false); foreach (int s in new[] { -1, 1 }) k.Collider(V(s * 2.85f, 2.6f, -8.8f), V(2.5f, 5.2f, 1.4f), Quaternion.identity);
        // Floors: worn tiles, darker the deeper you go
        k.Tiles(-17.9f, -7.9f, 17.9f, -2f, 1.5f, "steel", "grey"); k.Tiles(12f, -2f, 17.9f, 23.9f, 1.5f, "steel", "grey"); k.Tiles(-12f, 18f, 12f, 23.9f, 1.5f, "steel", "grey"); k.Tiles(-11.9f, -1.9f, 11.9f, 3f, 1.25f, "tan", "brown"); k.Tiles(-11.9f, 13f, 11.9f, 17.9f, 1.25f, "tan", "brown"); k.Tiles(-11.9f, 3f, -6f, 13f, 1.25f, "tan", "brown"); k.Tiles(6f, 3f, 11.9f, 13f, 1.25f, "tan", "brown"); k.Tiles(-5.9f, 3.1f, 5.9f, 12.9f, 1f, "mustard", "maroon"); k.Ground(-17.9f, -2f, -12.1f, 23.9f, "grass", 0.018f);
        // Walls across the corridors
        k.Wall(-12f, -8f, -12f, -2f, h1, "steel", "steel", false, Door(2.2f, 4.2f)); k.Wall(12f, -8f, 12f, -2f, h1, "steel", "steel", false, Door(1.6f, 3.6f)); k.Wall(12f, 9f, 18f, 9f, h1, "steel", "steel", false, Door(3.4f, 5.2f)); k.Wall(12f, 18f, 12f, 24f, h1, "steel", "steel", false, Door(2.4f, 4.4f)); k.Wall(-12f, 18f, -12f, 24f, h1, "steel", "steel", false, Door(1.8f, 3.8f)); k.Wall(-12f, 3f, -6f, 3f, h2, "grey", "grey", false, Door(0.8f, 2.6f)); k.Wall(6f, 13f, 12f, 13f, h2, "grey", "grey", false, Door(3.4f, 5.2f));

        Item golden = I("GoldenBanana"), banana = I("Banana");
        void Head(float x, float z, float turn, float scale = 1f) => k.Put("jun_head", x, z, turn, 0f, true, scale);
        void Torch(float x, float z, float power = 7f) { k.Put("jun_torch", x, z); k.Lamp(x, 2.2f, z, power, 9f, torch, false); }
        void Altar(float x, float z, float turn, params Item[] items) => k.Stand("jun_altar", x, z, turn, 1.05f, 1.1f, 0f, false, 1f, items);
        // A curtain of vines hung on a beam. Whoever stands in it is gone
        void Vines(float x, float z, float turn, bool beam = true) { k.Put("jun_vines", x, z, turn, 0f, false); if (beam) k.Box(V(x, 3.3f, z), V(3.5f, 0.24f, 0.3f), "wood_dark", Quaternion.Euler(0f, turn, 0f)); k.Hide(x, z, 3f, 1.2f, true, turn); }

        // South: the hall of a hundred angry statues (the other ninety-one are on holiday)
        foreach (float x in new[] { -4.4f, -1.2f, 2f, 5.2f, 10.4f }) Head(x, -2.95f, 180f); foreach (float x in new[] { -10.6f, -6.6f, 6.6f }) Head(x, -7.05f, 0f);
        Torch(-2.8f, -2.7f); Torch(8.6f, -7.3f); Vines(-10.2f, -3f, 0f, false); Altar(10.4f, -7.2f, 0f, banana, I("Trophy")); k.Hide(3.6f, -2.9f, 1.3f, 1.5f, true); k.Camera(11.6f, 3.2f, -2.5f, 235f); k.Put("rope_post", -2.6f, -7f, 0f);
        // The corner rooms
        Head(-15f, -7f, 0f, 1.1f); Altar(-17.1f, -4.4f, 90f, I("Honey"), banana); k.Put("jun_fern", -17f, -2.9f, 30f, 0f, false, 0.6f); Head(15.4f, -7f, 0f, 1.1f); Torch(17.3f, -2.6f, 6f);
        // East: where a thousand years of bananas are kept, and nobody knows what for
        k.Table("table_farm", 13f, 0.4f, 90f, false, banana, I("Pineapple")); for (int i = 0; i < 4; i++) { k.Put("crate", 13f + i % 2 * 0.9f, 5.8f + i / 2 * 0.95f, i * 9f); } k.Put("crate", 13.4f, 6.2f, 30f, 0.8f); k.Put("jun_rock", 16.8f, 6.9f, 50f, 0f, true, 0.6f); k.Fort(16.1f, -0.6f, 90f); Head(17.1f, 13f, -90f); Head(17.1f, 16.4f, -90f); Vines(12.7f, 14.6f, 90f, false); Altar(12.9f, 11f, 90f, I("Pie"), I("Can")); Torch(17.4f, 4.6f, 6f); Torch(12.8f, 17.3f, 6f); k.Camera(17.5f, 3.2f, 9.5f, 220f);
        // North: the broken hall. Sun, rubble and roots
        Head(17.1f, 21f, -90f, 1.1f); Head(8.6f, 18.95f, 0f); Head(-1f, 18.95f, 0f); Head(-5f, 18.95f, 0f); k.Table("table_plain", 4f, 19f, 0f, false, I("Radio"), banana); Altar(-10.8f, 23.1f, 180f, I("Honey"), I("Trophy")); Vines(-6f, 23.3f, 0f, false); k.Fort(9f, 22.1f, 0f); foreach (Vector3 r in new[] { V(3.6f, 0.7f, 23f), V(-2.4f, 0.8f, 25.6f), V(4.4f, 0.9f, 26f) }) k.Put("jun_rock", r.x, r.z, r.x * 40f, 0f, true, r.y); Torch(-8.4f, 18.8f, 6f); k.Lamp(1.6f, 3.4f, 22f, 6f, 8f, moss, false);

        // West: the courtyard of ropes and vines, open to the sky
        foreach (float z in new[] { 2.2f, 8.2f, 14.2f, 20.4f }) { foreach (float x in new[] { -17.2f, -12.7f }) k.Box(V(x, 1.7f, z), V(0.3f, 3.4f, 0.3f), "wood_dark", null, true); k.Box(V(-15f, 3.46f, z), V(5.4f, 0.24f, 0.28f), "wood_dark"); }
        k.Put("jun_vines", -15.6f, 2.2f, 0f, 0f, false); k.Hide(-15.7f, 2.2f, 2.6f, 1.2f, true); k.Put("jun_vines", -14.4f, 8.2f, 0f, 0f, false); k.Hide(-14.4f, 8.2f, 2.8f, 1.2f, true); k.Put("jun_vines", -15.6f, 14.2f, 0f, 0f, false); k.Hide(-15.7f, 14.2f, 2.6f, 1.2f, true); k.Put("jun_vines", -14.4f, 20.4f, 0f, 0f, false); k.Hide(-14.4f, 20.4f, 2.8f, 1.2f, true);
        for (int i = 0; i < 5; i++) { k.Box(V(-16.6f + i * 0.9f, 2.7f + Mathf.Abs(i - 2f) * 0.3f, 11.2f), V(0.05f, 1.1f, 0.05f), "straw"); k.Box(V(-13f - i * 0.8f, 3f, 5.2f), V(0.7f, 0.05f, 0.05f), "straw", Quaternion.Euler(0f, 0f, i * 6f - 12f)); }
        k.Tree("palm", -13.6f, 11.2f, 0.9f); Altar(-13f, 5.2f, -90f, I("Pineapple"), banana); k.Put("jun_rock", -16.8f, 11.4f, 20f, 0f, true, 0.6f); foreach (Vector3 f in new[] { V(-17f, 0.8f, 5.4f), V(-13f, 0.8f, 16.6f), V(-16.8f, 0.9f, 22.8f), V(-13f, 0.7f, -0.8f) }) k.Put("jun_fern", f.x, f.z, f.z * 40f, 0f, false, f.y); k.Lamp(-15f, 3f, 11f, 7f, 11f, moss, false); k.Lamp(-15f, 3f, 21f, 5f, 8f, moss, false);

        // Second ring: a dark corridor round the chamber, with columns to slip between
        foreach (Vector3 c in new[] { V(-1.6f, 0f, 0.5f), V(2.6f, 0f, 0.5f), V(9f, 0f, 3.4f), V(9f, 0f, 9.6f), V(5f, 0f, 15.6f), V(-4f, 0f, 15.6f), V(-9f, 0f, 9.4f) }) { k.Box(V(c.x, h2 / 2f, c.z), V(0.9f, h2, 0.9f), "grey", null, true); foreach (float y in new[] { 0.25f, 3f, 7f }) k.Box(V(c.x, y, c.z), V(1.2f, 0.5f, 1.2f), y == 3f ? "gold" : "olive"); }
        Head(-11f, 0.4f, 90f); Head(11f, 0.4f, -90f); Head(6.4f, -1f, 0f, 0.9f); Head(-11f, 15.6f, 90f); Head(11f, 11.2f, -90f, 0.9f); Altar(4.6f, 2.2f, 180f, banana, I("Lemonade")); Altar(-11.1f, 11.2f, 90f, I("Trophy"), banana); Altar(11.1f, 6.6f, -90f, I("Pumpkin"), I("Honey")); Vines(-2.4f, 2.3f, 0f, false); Vines(6.9f, 6.4f, 90f, false); Vines(1.8f, 17.3f, 0f, false); k.Fort(-10.2f, 5.6f, -90f);
        Torch(0.6f, 2.3f, 6f); Torch(-11.3f, 13.6f, 6f); Torch(11.3f, 16.8f, 6f); Torch(-1.9f, 13.8f, 6f); Torch(1.9f, 13.8f, 6f); k.Camera(-5f, 3.4f, 13.6f, 60f); k.Camera(-11.5f, 3.4f, -1.4f, 45f);

        // The chamber. Three altars and one very disappointed god
        k.Put("jun_head", 0f, 8.6f, 0f, 0f, true, 1.35f); foreach (int s in new[] { -1, 1 }) { Altar(s * 3.4f, 4.3f, 0f, golden); k.Box(V(s * 5.2f, 2.6f, 12.2f), V(0.8f, 5.2f, 0.8f), "gold", null, true); k.Put("jun_torch", s * 5.2f, 4f); k.Put("jun_fern", s * 5.2f, 10.8f, s * 50f, 0f, false, 0.6f); } Altar(0f, 4.3f, 0f, golden);
        for (int i = 0; i < 14; i++) k.Put("banana", -3.4f + i * 0.52f, 6.3f + i % 3 * 0.16f, i * 47f, 0.03f, false, 1.2f); k.Lamp(0f, 6.4f, 5.6f, 14f, 13f, gold, false); k.Lamp(0f, 2f, 11.6f, 5f, 8f, torch, false); k.Hide(-4.7f, 8f, 1.6f, 2.4f, false); k.Hide(4.7f, 8f, 1.6f, 2.4f, false); foreach (int s in new[] { -1, 1 }) k.Put("barrel_red", s * 5.4f, 9f, 0f, 0f, true, 0.8f); k.Camera(5.5f, 3.6f, 12.4f, 215f);

        // The explorers' camp: six people came, nobody packed the bananas
        k.Put("tent_camp", -15f, -26.4f, 20f); k.Put("tent_camp_teal", -21.6f, -22.6f, 70f); k.Put("campfire", -14.6f, -20.8f); k.Lamp(-14.6f, 1.6f, -20.8f, 8f, 10f, torch, false); k.Put("log_seat", -17f, -21.4f, 80f); k.Put("log_seat", -14f, -18.6f, 5f); k.Table("table_plain", -9.4f, -24.4f, 80f, true, banana, I("Can")); k.Put("office_desk", -24.4f, -27.8f, 20f); BagPickup bag = k.Bag(-24.4f, 0.75f, -27.8f); k.Put("lamp_short", -27f, -26.4f, 0f, 0f, true, 0.8f); k.Put("backpack", -18.4f, -27.4f, 30f, 0f, false); k.Put("crate", -11.6f, -28.4f, 15f); k.Put("crate", -10.7f, -28.7f, 40f); k.Put("moving_boxes", -27.4f, -23.4f, 20f); k.Put("sign_jungle", 3f, -17.4f, 190f); k.Put("cooler", -11.4f, -21.6f, 60f); k.Fort(3.6f, -24.4f, 10f);
        k.Put("board_wanted", -20f, -17.2f, 160f, 1.4f, false, 0.4f); foreach (int s in new[] { -1, 1 }) { Torch(s * 4.8f, -12f, 8f); Head(s * 11.6f, -10f, 180f, 1.15f); }
        k.Table("table_farm", 13f, -20.6f, -20f, true, I("Pineapple"), banana); k.Put("canoe", 19.6f, -23f, 12f); k.Put("barrel_blue", 16.4f, -20f); k.Put("ice_chest", 10f, -21.6f, 20f); k.Lamp(14f, 3f, -19f, 6f, 9f, torch, false);

        // Ruins in the undergrowth, all of them just high enough
        foreach (Vector3 b in new[] { V(-23f, 20f, -7f), V(-30f, 80f, -3f), V(-22f, 5f, 9f), V(-30.6f, 70f, 9f), V(-21.6f, 15f, 19.6f), V(-14f, 0f, 30.6f), V(-2f, 10f, 31.4f), V(13f, -12f, 29.6f), V(8f, 8f, -17f), V(20.6f, 85f, 15f) }) { Block(b.x, b.z, 3f, 0.8f, 1.15f, b.y); Vector3 p = V(b.x, 0f, b.z) + Quaternion.Euler(0f, b.y, 0f) * V(0f, 0f, 1.1f); k.Hide(p.x, p.z, 2.8f, 1.2f, false, b.y); }
        foreach (Vector3 c in new[] { V(-28f, 0f, 21f), V(-31f, 0f, -14f), V(9f, 0f, 31f), V(-9f, 0f, 27f), V(17f, 0f, -11f) }) { Block(c.x, c.z, 1.1f, 1.1f, 1.6f + Mathf.Abs(c.x) % 3f * 0.5f, 12f, "steel"); }
        foreach (Vector3 f in new[] { V(-29.4f, 1.2f, 14f), V(-20.6f, 1.1f, -14f), V(-31f, 1f, 27f), V(16.6f, 1.1f, -27f), V(9.6f, 1f, -28f), V(-20f, 1.1f, 31f), V(20.4f, 0.9f, 31.4f) }) { k.Put("jun_fern", f.x, f.z, f.x * 30f, 0f, false, f.y); k.Put("grass_tall", f.x + 0.9f, f.z + 0.4f, f.x * 50f, 0f, false, 1.5f); k.Hide(f.x + 0.4f, f.z + 0.2f, 2.2f, 1.7f, true); }
        k.Bush(6.6f, -14f, 20f); k.Bush(-7f, -28f, 60f, 1f); k.Bush(-20.6f, -29.8f, 0f); k.Bush(-9f, -14.6f, 170f); k.Bush(-31f, -20f, 60f); k.Bush(20f, 5.6f, 90f, 1f); k.Bush(20.4f, -16f, 80f, 1f); k.Bush(18.6f, 28.6f, 30f); foreach (Vector3 z in new[] { V(-22f, 100f, 2.6f), V(-28f, 60f, 4.6f) }) Head(z.x, z.z, z.y, 0.9f);
        k.Put("zoo_monkey", -23f, -7f, 200f, 1.2f, false); k.Put("zoo_monkey_wave", 13f, 29.6f, 160f, 1.2f, false); k.Put("zoo_monkey_wave", 2.9f, -9.2f, 190f, 5.3f, false); k.Put("zoo_snake", 5.7f, 23.1f, 60f, 0f, false, 0.8f); k.Put("zoo_flamingo", 31f, 6f, 270f, 0f, false); k.Put("zoo_flamingo_bow", 31.4f, 7.4f, 250f, 0f, false); k.Put("zoo_croc", 31f, -12f, 200f, -0.12f, false);
        foreach (Vector3 t in new[] { V(-32f, 1.2f, -28f), V(-26f, 1f, -17f), V(-32f, 1.1f, 2f), V(-26.4f, 1f, 8f), V(-21f, 0.9f, 14f), V(-32f, 1.1f, 19f), V(-26f, 1.2f, 31.6f), V(-6f, 1f, 33f), V(4f, 1.1f, 31f), V(16f, 1f, 32.6f), V(7f, 1.1f, -29f), V(14f, 1f, -30f), V(20.6f, 0.8f, -29f), V(10f, 0.9f, -13.6f), V(-28f, 1f, -9f) }) k.Tree(t.x % 4f == 0f ? "tree" : "palm", t.x, t.z, t.y);
        // The landing
        for (int i = 0; i < 7; i++) k.Box(V(21.6f, 0.05f, -4.6f + i * 0.9f), V(2.4f, 0.1f, 0.8f), i % 2 == 0 ? "wood" : "wood_dark"); foreach (float z in new[] { -5f, 1.4f }) k.Box(V(22.6f, 0.6f, z), V(0.24f, 1.2f, 0.24f), "wood_dark", null, true); k.Put("jun_torch", 20f, 2.6f); k.Lamp(20f, 2.2f, 2.6f, 8f, 10f, torch, false);

        k.Forest(45, -2f, 2f, 42f, 40f, -160f, 70f, "tree", "palm", "tree"); for (int i = 0; i < 14; i++) k.Tree(i % 3 == 0 ? "palm" : "tree", 38f + i % 3 * 5f, -46f + i * 8f, 1f + i % 4 * 0.15f);
        k.Wild(231, 60, -33f, -31f, 21f, 33f, "grass_tall", "flowers", "grass_tall"); k.Lawn(-50f, -50f, 22f, 52f, 0.26f);
        k.Sky(new Rect(-38f, -36f, 76f, 74f), false, false, Weather.EKind.Fog, Weather.EKind.Rain, Weather.EKind.Storm, Weather.EKind.Cloudy, Weather.EKind.Breezy);
        Getaway raft = k.Vehicle("jun_raft", 24.5f, -1.6f, 0f, V(0f, 2.8f, -5.2f), "Push off the raft", "Take the raft at the landing, east of the temple.", 0f, 0f, 0f, true, 8f);
        End(k, "JungleTemple", raft, k.Point("Checkout", 0f, -5f, 0f), k.Point("Exit", -1f, -24f, 0f), bag, k.Area(-1f, -5f, 18f, 1.8f), k.Area(15.4f, 2.4f, 2f, 5f), k.Area(15f, 14f, 1.8f, 7f), k.Area(0f, 21.2f, 18f, 1.8f), k.Area(-15f, 11f, 2.4f, 18f), k.Area(0f, -0.6f, 14f, 1.2f), k.Area(-8f, 9f, 2f, 7f), k.Area(0f, 14.8f, 14f, 1.6f), k.Area(8f, 8f, 1.2f, 6f), k.Area(0f, 6.4f, 7f, 1.2f), k.Area(-10f, -17.4f, 16f, 4f), k.Area(-25.6f, 4f, 3f, 16f), k.Area(20.6f, 12f, 1.6f, 16f));
    }
}
