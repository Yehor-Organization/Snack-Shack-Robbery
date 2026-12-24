using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- Chateau Crumbeau: the harvest, an hour before sunset
    /// <summary>A slate roof that slopes on all four sides, on a cornice. The ridge runs along the longer side.</summary>
    private static void VineyardRoof(PlaceKit k, float x0, float z0, float x1, float z1, float y, float rise, string slate, string end)
    {
        const float over = 0.45f;
        k.Box(new Vector3((x0 + x1) / 2f, y + 0.08f, (z0 + z1) / 2f), new Vector3(x1 - x0 + over * 1.6f, 0.16f, z1 - z0 + over * 1.6f), "tan");
        x0 -= over; z0 -= over; x1 += over; z1 += over; y += 0.15f;
        bool alongZ = z1 - z0 > x1 - x0;
        float half = Mathf.Min(x1 - x0, z1 - z0) / 2f, inset = half * 0.8f;
        Vector3 a = new Vector3(x0, y, z0), b = new Vector3(x0, y, z1), c = new Vector3(x1, y, z1), d = new Vector3(x1, y, z0);
        Vector3 p = alongZ ? new Vector3((x0 + x1) / 2f, y + rise, z0 + inset) : new Vector3(x0 + inset, y + rise, (z0 + z1) / 2f), q = alongZ ? new Vector3((x0 + x1) / 2f, y + rise, z1 - inset) : new Vector3(x1 - inset, y + rise, (z0 + z1) / 2f);
        if (alongZ) { k.Face(slate, a, b, q, p); k.Face(slate, c, d, p, q); k.Face(end, d, a, p); k.Face(end, b, c, q); }
        else { k.Face(end, a, b, p); k.Face(end, c, d, q); k.Face(slate, d, a, p, q); k.Face(slate, b, c, q, p); }
        k.Box((p + q) / 2f, alongZ ? new Vector3(0.22f, 0.2f, (q - p).magnitude + 0.3f) : new Vector3((q - p).magnitude + 0.3f, 0.2f, 0.22f), "gold");
    }

    /// <summary>Two rows of vines with a green tunnel between them, just high enough to crawl through.</summary>
    private static void VineyardTunnel(PlaceKit k, float x, float z, int pieces, bool alongZ, string vine)
    {
        float length = pieces * 3f;
        for (int s = -1; s <= 1; s += 2)
        {
            for (int i = 0; i < pieces; i++)
            {
                float u = (i - (pieces - 1) / 2f) * 3f, turn = (alongZ ? 90f : 0f) + (i * 5 + s) % 3 * 180f;
                k.Put(vine, alongZ ? x + s * 0.98f : x + u, alongZ ? z + u : z + s * 0.98f, turn, 0f, false);
            }
            k.Collider(new Vector3(alongZ ? x + s * 0.98f : x, 0.95f, alongZ ? z : z + s * 0.98f), alongZ ? new Vector3(0.36f, 1.9f, length) : new Vector3(length, 1.9f, 0.36f), Quaternion.identity);
        }
        k.Hide(x, z, alongZ ? 1.6f : length - 0.4f, alongZ ? length - 0.4f : 1.6f, false);
        if (alongZ) k.Ground(x - 0.8f, z - length / 2f, x + 0.8f, z + length / 2f, "brown", 0.02f); else k.Ground(x - length / 2f, z - 0.8f, x + length / 2f, z + 0.8f, "brown", 0.02f);
    }

    public static void Vineyard()
    {
        PlaceKit k = Begin("Vineyard", -1f, -28f, 0f);
        Sky("Vineyard", 17f, -52f, C(1f, 0.74f, 0.42f), 1.55f, C(0.58f, 0.54f, 0.52f), C(0.66f, 0.54f, 0.36f), C(0.42f, 0.36f, 0.22f), C(0.26f, 0.46f, 0.70f), C(0.95f, 0.76f, 0.50f), 0f, C(0.98f, 0.82f, 0.56f), 50f, 180f);
        Color candle = C(1f, 0.76f, 0.44f), warm = C(1f, 0.86f, 0.62f);
        k.Ground(-130f, -130f, 130f, 130f, "grass"); k.Bounds(-36f, -31f, 34f, 34f);
        k.Path("tan", 4.4f, new Vector2(-1f, -42f), new Vector2(-1f, 6f)); k.Path("tan", 3f, new Vector2(-1f, 1.8f), new Vector2(13f, -2.6f), new Vector2(26f, 0f)); k.Path("tan", 2.4f, new Vector2(-1f, 2f), new Vector2(-22.6f, 2f), new Vector2(-23.4f, 15.9f)); k.Path("soil", 4.6f, new Vector2(26f, 27f), new Vector2(26f, -60f)); k.Path("tan", 2.2f, new Vector2(-23.4f, 15.9f), new Vector2(-25f, 30.4f), new Vector2(23f, 30.6f), new Vector2(26f, 27f));

        // West of the avenue the vines run towards the house, east of it they run across
        const float low = -18.8f, high = -5.6f;
        k.Ground(-34f, -26f, -6.6f, -0.6f, "soil", 0.012f); k.Ground(4f, -28f, 22f, -5.6f, "soil", 0.012f);
        foreach (float x in new[] { -30.6f, -23.6f, -16.6f, -9.8f }) { VineyardTunnel(k, x, low, 4, true, "vine_row"); VineyardTunnel(k, x, high, 3, true, "vine_row"); }
        foreach (float z in new[] { -24.6f, -17f, -9.4f }) VineyardTunnel(k, 13f, z, 5, false, "vine_row_green");
        Item[] harvest = { I("Grapes"), I("Grapes"), I("Lemonade") };
        k.Table("table_farm", -20.2f, -11.4f, 12f, true, harvest); k.Put("beach_umbrella", -18.3f, -10.8f, 0f, 0f, false); k.Put("crate", -22.4f, -11.8f, 20f); k.Put("spool_table", -13.4f, -17.4f, 0f); k.Put("garden_barrow", -13f, -4.4f, 160f); k.Put("scarecrow", -27f, -16f, 160f); k.Put("crate", -27.2f, -6f, 8f); k.Put("crate", -27f, -7f, -14f); k.Put("produce", -6.2f, -12.2f, 90f);
        k.Table("table_plain", 9f, -13.2f, 0f, true, I("Grapes"), I("Baguette")); k.Put("crate", 12.4f, -13.4f, 30f); k.Put("garden_barrow", 16.6f, -13f, 70f); k.Put("crate", 8f, -20.8f, 5f); k.Put("crate", 9.1f, -20.6f, -12f); k.Put("scarecrow", 15.4f, -20.8f, 190f); k.Put("hay_round", 20.6f, -13.2f, 0f);
        for (int i = 0; i < 5; i++) foreach (int s in new[] { -1, 1 }) k.Tree("cypress", -1f + s * 3.9f, -26.4f + i * 6.4f, 0.8f + (i + s + 1) % 3 * 0.07f);
        k.Put("garden_bench", 3.4f, -16f, -90f); k.Put("garden_bench", -5.6f, -22.6f, 90f); k.Put("big_jar", -4.2f, 2.6f); k.Put("big_jar", 2.2f, 2.6f, 70f); k.Bush(6.4f, -29.4f, 0f); k.Bush(-7f, -28.4f, 0f); k.Bush(22.6f, -17f, 90f, 1f); k.Bush(30.6f, 30.4f, 20f); k.Bush(3.4f, -10.4f, 90f, 1f); k.Bush(31.8f, -20f, 90f); k.Bush(31.8f, -5f, 90f); k.Bush(31.6f, 12f, 90f); k.Bush(-34f, 4f, 90f);

        // The chateau: three wings round a courtyard, the right one longer than the others
        const float h = 4.4f; const string stone = "cream";
        k.Wall(-20f, 5f, -11f, 5f, h, stone, "wall", true, PlaceKit.Window(1f, 2.8f, 0.8f, 3f), PlaceKit.Door(3.7f, 5.5f), PlaceKit.Window(6.4f, 8.2f, 0.8f, 3f)); k.Wall(-20f, 27f, -20f, 5f, h, stone, "wall", true, PlaceKit.Window(3f, 5.4f, 0.8f, 3f), PlaceKit.Door(10.2f, 12f), PlaceKit.Window(14f, 16.4f, 0.8f, 3f), PlaceKit.Window(18.4f, 20.6f, 0.8f, 3f)); k.Wall(-11f, 27f, -20f, 27f, h, stone, "maroon", false, PlaceKit.Window(3.6f, 5.4f, 0.8f, 3f));
        k.Wall(-11f, 5f, -11f, 17f, h, stone, "wall", true, PlaceKit.Window(1f, 2.8f, 0.8f, 3f), PlaceKit.Door(4f, 5.8f), PlaceKit.Window(8f, 10.6f, 0.8f, 3f)); k.Wall(-11f, 17f, -11f, 27f, h, "teal", "maroon", false, PlaceKit.Door(4.4f, 6.2f)); k.Wall(-20f, 18.6f, -11f, 18.6f, h, "wall", "maroon", false, PlaceKit.Door(2f, 3.8f));
        k.Wall(-11f, 17f, 9f, 17f, h, stone, "teal", false, PlaceKit.Window(0.8f, 3f, 0.8f, 3f), PlaceKit.Door(4.4f, 6.4f, 2.9f), PlaceKit.Window(7.8f, 10.4f, 0.8f, 3f), PlaceKit.Door(14f, 15.8f), PlaceKit.Window(16.8f, 18.8f, 0.9f, 2.6f)); k.Wall(9f, 27f, -11f, 27f, h, stone, "teal", false, PlaceKit.Door(1.2f, 3f), PlaceKit.Window(9.4f, 11.6f, 0.8f, 3f), PlaceKit.Door(12.6f, 14.4f), PlaceKit.Window(16f, 18.4f, 0.8f, 3f)); k.Wall(1f, 17f, 1f, 27f, h, "wall", "teal", false, PlaceKit.Door(3.4f, 5.4f));
        k.Wall(9f, 27f, 9f, 17f, h, "wall", "card", false, PlaceKit.Door(3.4f, 5.2f, 2.5f)); k.Wall(9f, 17f, 9f, -1f, h, stone, "card", false, PlaceKit.Door(6.4f, 8.2f, 2.5f)); k.Wall(9f, -1f, 19f, -1f, h, stone, "card", false, PlaceKit.Window(0.9f, 2.1f, 1.3f, 2.5f), PlaceKit.Door(3.6f, 6.4f, 2.8f), PlaceKit.Window(7.9f, 9.1f, 1.3f, 2.5f)); k.Wall(19f, -1f, 19f, 27f, h, stone, "card", false, PlaceKit.Door(18.8f, 20.6f, 2.5f)); k.Wall(19f, 27f, 9f, 27f, h, stone, "card", false);
        k.Room(-20f, 5f, -11f, 18.6f, h, 0.9f, "card", "tan", "cream", "tan"); k.Room(-20f, 18.6f, -11f, 27f, h, 0.7f, "wood_dark", "brown", "cream", "tan"); k.Room(-11f, 17f, 1f, 27f, h, 1.2f, "wood", "tan", "cream", "tan"); k.Room(1f, 17f, 9f, 27f, h, 0.8f, "white", "teal", "cream", "tan"); k.Tiles(9f, -1f, 19f, 27f, 1f, "tile_b", "card_dark"); k.Slab(9f, -1f, 19f, 27f, h + 0.3f, 0.12f, "tan"); k.Tiles(-11f, 5f, 9f, 17f, 1.1f, "tan", "tile_b", 0.018f);
        VineyardRoof(k, -20f, 5f, -11f, 27f, 4.9f, 4.2f, "navy", "navy_dark"); VineyardRoof(k, -11f, 17f, 9f, 27f, 4.9f, 5.2f, "navy_dark", "navy"); VineyardRoof(k, 9f, -1f, 19f, 27f, 4.9f, 4.0f, "navy", "navy_dark");
        foreach (Vector4 t in new[] { new Vector4(-21.6f, 28.6f, 0f, 1f), new Vector4(-21.6f, 3.4f, 20f, 0.94f), new Vector4(20.7f, 28.6f, 40f, 1.06f) }) { k.Put("chateau_turret", t.x, t.y, t.z, 0f, false, t.w); k.Collider(new Vector3(t.x, 4f, t.y), new Vector3(2.9f, 8f, 2.9f), Quaternion.identity); k.Collider(new Vector3(t.x, 4f, t.y), new Vector3(2.8f, 8f, 2.8f), Quaternion.Euler(0f, 45f, 0f)); k.NoGrass(t.x - 1.8f, t.y - 1.8f, t.x + 1.8f, t.y + 1.8f); }
        foreach (float x in new[] { -7f, -1f, 5f }) { k.Box(new Vector3(x, 6.5f, 17.6f), new Vector3(1.7f, 2f, 1.8f), stone); k.Box(new Vector3(x, 6.55f, 16.67f), new Vector3(1.0f, 1.3f, 0.08f), "navy"); k.Box(new Vector3(x, 6.55f, 16.64f), new Vector3(0.06f, 1.3f, 0.08f), "white"); k.Box(new Vector3(x, 7.6f, 17.6f), new Vector3(2.1f, 0.22f, 2.2f), "navy"); }
        foreach (Vector3 c in new[] { new Vector3(-9f, 9.6f, 23.6f), new Vector3(7f, 9.6f, 23.4f), new Vector3(-17.6f, 8f, 12f), new Vector3(16.6f, 7.8f, 6f) }) { k.Box(c - Vector3.up * 1.2f, new Vector3(1f, 3.6f, 0.8f), "card"); k.Box(c + Vector3.up * 0.7f, new Vector3(1.2f, 0.2f, 1f), "tan"); foreach (int s in new[] { -1, 1 }) k.Box(c + new Vector3(s * 0.24f, 1f, 0f), new Vector3(0.24f, 0.5f, 0.24f), "orange"); }
        // Ivy on the sunny side, and the gate
        foreach (Vector3 v in new[] { new Vector3(-10.6f, 0f, 5.9f), new Vector3(-10.62f, 0f, 14.9f), new Vector3(8.6f, 0f, 12.4f), new Vector3(8.62f, 0f, 14.6f) }) for (int i = 0; i < 6; i++) k.Box(new Vector3(v.x + (v.x < 0f ? -0.18f : 0.18f), 0.4f + i * 0.55f, v.z + Mathf.Sin(i * 2.1f + v.z) * 0.25f), new Vector3(0.16f + i % 2 * 0.05f, 0.62f, 0.9f - i * 0.1f), i % 2 == 0 ? "leaf_dark" : "leaf");
        k.Wall(-11f, 5f, -3.4f, 5f, 2.1f, stone, stone, false); k.Wall(1.4f, 5f, 9f, 5f, 2.1f, stone, stone, false); foreach (float x in new[] { -3.5f, 1.5f }) { k.Box(new Vector3(x, 2.2f, 5f), new Vector3(0.9f, 4.4f, 0.9f), "tan", null, true); k.Box(new Vector3(x, 4.5f, 5f), new Vector3(1.2f, 0.24f, 1.2f), stone); k.Box(new Vector3(x, 4.95f, 5f), new Vector3(0.5f, 0.66f, 0.5f), "maroon", Quaternion.Euler(0f, 45f, 0f)); }
        k.Box(new Vector3(-1f, 3.9f, 5f), new Vector3(4.2f, 0.3f, 0.4f), "tan"); k.Put("sign_chateau", -1f, 4.36f, 180f, 4.5f, false, 0.72f); foreach (float x in new[] { -9f, -6f, 4f, 7f }) k.Put("hedge", x, 3.9f, 0f, 0f, true, 0.95f);

        // The courtyard: the press, a tub for tired feet, a table for the pickers
        k.Put("grape_press", -1.2f, 11.4f, 200f, 0f, true, 1.1f); k.Disc(-1.2f, 11.4f, 2.6f, 2.6f, "card", 0.03f, 0f); k.Put("castle_tub", 4.6f, 13.6f, 30f); k.Table("table_farm", -7.4f, 12f, 90f, true, I("Grapes"), I("Baguette"), I("Cheese")); k.Put("umbrella_teal", -5.5f, 13.2f, 0f, 0f, false); k.Put("cafe_table", 4.2f, 7.6f, 20f); k.Put("bicycle", 8.3f, 15.6f, 5f); k.Put("barrel_red", -10.2f, 11.6f); k.Put("big_jar", -10f, 7.4f, 50f); k.Put("crate", 6.8f, 13.8f, 10f); k.Put("crate", 2.4f, 16.1f, -8f); k.Bush(-9f, 15.8f, 0f, 1f); k.Bush(7f, 6.4f, 0f, 1f); k.Bush(-6f, 6.3f, 0f, 1f); k.Put("kitty_ginger", 1.8f, 8.4f, 140f, 0f, false); k.Put("chicken", 2.6f, 11.4f, 60f, 0f, false); k.Put("chicken", -4.4f, 8.6f, 200f, 0f, false); k.Put("lights_string", -5f, 9.6f, 0f, 0f, false); k.Put("lights_string", 5.2f, 10.4f, 0f, 0f, false);

        // The barrel cellar: one long vault, casks shoulder to shoulder, tables down the middle
        Vector3 Vault(int i, float z, float off) { float a = Mathf.PI * i / 12f; return new Vector3(14f - Mathf.Cos(a) * (4.88f - off), 2.75f + Mathf.Sin(a) * (1.6f - off), z); }
        for (int i = 0; i < 12; i++)
        {
            Vector3 along = Vector3.forward * 27.6f, a = Vault(i, -0.8f, 0f), b = Vault(i + 1, -0.8f, 0f);
            k.Face(i % 2 == 0 ? "tile_b" : "tan", a, b, b + along, a + along);
            for (int r = 0; r < 7; r++) { Vector3 p = Vault(i, 0.3f + r * 4.4f, 0.02f), q = Vault(i + 1, 0.3f + r * 4.4f, 0.02f), d = q - p; k.Box((p + q) / 2f, new Vector3(d.magnitude + 0.06f, 0.2f, 0.42f), "card_dark", Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg)); }
        }
        for (int i = 0; i < 9; i++) if (i != 6) k.Put("cask_big", 17.86f, 0.9f + i * 3.1f, -90f);
        foreach (float z in new[] { 0.9f, 3.1f, 5.3f, 12.3f, 15.4f, 18.4f }) k.Put("cask_big", 10.14f, z, 90f);
        foreach (float z in new[] { 5.55f, 14.85f, 24.15f }) k.Hide(17.9f, z, 2f, 1.1f, false);
        foreach (float z in new[] { 13.85f, 16.9f }) k.Hide(10.1f, z, 2f, 1.1f, false);
        k.Put("bottle_rack", 13.76f, 4.6f, -90f); k.Put("bottle_rack", 14.24f, 4.6f, 90f); k.Table("table_plain", 14f, 9.4f, 90f, true, I("Grapes"), I("Cheese")); k.Put("bottle_rack", 13.76f, 13.6f, -90f); k.Put("bottle_rack", 14.24f, 13.6f, 90f); k.Table("table_farm", 14f, 17.6f, 90f, true, I("Cheese"), I("Grapes"), I("Trophy")); k.Put("cafe_table", 13.6f, 22f, 90f);
        k.Counter(12.2f, 26.3f, 180f, 2.2f, 0.8f, 0.82f, "wood_dark", "wood", false); BagPickup bag = k.Bag(12.2f, 0.83f, 26.3f); k.Put("office_chair", 12.2f, 25.1f, 10f); k.Put("bottle_rack", 15.6f, 26.62f, 180f); k.Put("barrel_red", 9.7f, 21f); k.Put("barrel_red", 9.7f, 20.3f, 40f); k.Put("crate", 9.7f, 25.8f, 5f);
        foreach (float z in new[] { 2.5f, 9.4f, 16f, 22.6f }) { k.Box(new Vector3(14f, 3.9f, z), new Vector3(0.05f, 0.8f, 0.05f), "ink"); k.Box(new Vector3(14f, 3.48f, z), new Vector3(0.7f, 0.08f, 0.7f), "brass", Quaternion.Euler(0f, 45f, 0f)); foreach (int s in new[] { -1, 1 }) k.Box(new Vector3(14f + s * 0.3f, 3.6f, z), new Vector3(0.06f, 0.18f, 0.06f), "cream"); k.Lamp(14f, 4f, z, 9f, 11f, candle, false); }

        // The tasting room, where the count tells the same story every day
        k.Counter(-16.6f, 9.8f, 90f, 5.2f, 0.8f, 1.05f, "wood_dark", "cream", false, I("Cheese"), I("Grapes"), I("Lemonade")); k.Hide(-17.8f, 9.8f, 1.3f, 4.4f, false); k.Put("bottle_rack", -19.6f, 8.6f, 90f, 0f, true, 0.94f); k.Put("bottle_rack", -19.6f, 11.8f, 90f, 0f, true, 0.94f); k.Row("stool", -15.3f, 8.2f, 0f, 3, 0f, 1.6f); k.Put("cafe_table", -12.8f, 13.6f, 90f); k.Put("cask_big", -19f, 17.3f, 90f, 0f, true, 0.8f); k.Put("plant", -12f, 6f); k.Put("rug", -13.6f, 17f, 0f, 0.022f, false, 0.7f); k.Put("sign_tasting", -15.4f, 4.84f, 180f, 3.6f, false, 0.7f); k.Lamp(-15.6f, 4.2f, 8.6f, 8f, 10f, warm); k.Lamp(-15f, 4.2f, 14.8f, 7f, 9f, candle);
        k.Coats(-12.2f, 17.4f, 0f);

        // The count's study: books nobody reads, and something under a spotlight
        k.Put("library_shelf_dark", -18.6f, 26.2f, 180f); k.Put("library_shelf_dark", -12.4f, 26.2f, 180f); k.Put("grand_piano", -13.6f, 20.6f, 215f, 0f, true, 0.9f); k.Put("castle_armour", -19.3f, 19.6f, 60f); k.Put("globe_floor", -19.2f, 23.4f); k.Put("lamp_floor", -11.8f, 24.4f); k.Lamp(-15.6f, 4.2f, 23f, 10f, 10f, candle); k.Coats(-18.6f, 21.4f, 90f);
        // Salon
        k.Put("rug", -6.6f, 22f, 0f, 0.022f, false, 1.2f); k.Put("sofa", -8.8f, 21.8f, 90f); k.Put("sofa", -4.4f, 21.8f, -90f); k.Put("coffee_table", -6.6f, 21.8f, 90f); k.Stand("banquet", -7.6f, 26f, 180f, 0.79f, 3.2f, 0.36f, false, 1.0f, I("Cheese"), I("Grapes"), I("Cake")); k.Put("castle_armour", -10.2f, 17.9f, 40f); k.Put("lamp_floor", -0.1f, 26.2f); k.Put("plant", 0f, 18.2f); k.Coats(-1.4f, 24.8f, 0f); k.Put("bookshelf", 0.55f, 23.8f, -90f); k.Lamp(-7.2f, 4.2f, 22f, 9f, 11f, warm); k.Lamp(-2f, 4.2f, 20f, 7f, 9f, warm);
        // Kitchen
        k.Counter(5f, 22f, 90f, 3.2f, 1f, 0.95f, "teal", "cream", true, I("Cheese"), I("Baguette"), I("Pie")); k.Put("kitchen", 3.4f, 26.5f, 180f); k.Put("fridge_home", 1.6f, 18f, 90f); k.Put("wardrobe", 8.6f, 25.6f, -90f); k.Put("barrel_blue", 8.4f, 17.9f); k.Hide(8.2f, 19f, 1.2f, 1.4f, false); k.Put("crate", 8.4f, 20.2f, 6f); k.Lamp(5f, 4.2f, 22f, 9f, 10f, warm);

        // Petanque behind the west wing; the count always wins
        k.Ground(-32.6f, 8f, -27.4f, 20f, "tan", 0.025f); foreach (int s in new[] { -1, 1 }) { k.Box(new Vector3(-30f + s * 2.65f, 0.1f, 14f), new Vector3(0.12f, 0.2f, 12.2f), "wood_dark"); k.Box(new Vector3(-30f, 0.1f, 14f + s * 6.05f), new Vector3(5.4f, 0.2f, 0.12f), "wood_dark"); }
        foreach (Vector3 b in new[] { new Vector3(-30.4f, 17.2f, 0f), new Vector3(-29.8f, 16.6f, 1f), new Vector3(-30.9f, 16.2f, 0f), new Vector3(-29.2f, 17.8f, 1f), new Vector3(-30f, 12f, 1f) }) foreach (int s in new[] { 0, 1 }) k.Box(new Vector3(b.x, 0.1f, b.y), Vector3.one * 0.12f, b.z > 0f ? "steel" : "charcoal", Quaternion.Euler(45f * s, 45f * s, 0f));
        k.Put("garden_bench", -34f, 14f, 90f); k.Put("cafe_table", -25.6f, 9.6f, 80f); k.Tree("tree", -33.4f, 21.6f, 1.1f); k.Tree("tree", -26.6f, 22.6f, 0.9f); k.Bush(-33.4f, 26.4f, 0f); k.Bush(-26f, 6.4f, 0f); k.Bush(-15.6f, 28.8f, 0f, 1f); k.Bush(-3.2f, 32.6f, 0f); k.Bush(4.4f, 28.6f, 0f, 1f); k.Bush(14f, 32.8f, 0f); k.Put("fountain", 2f, 32.4f, 0f, 0f, true, 0.8f); k.Row("topiary", -11f, 28.4f, 0f, 3, 3.1f, 0f); k.Put("garden_bench", 9f, 28.4f, 0f);
        k.Put("hay_round", 21.4f, 5f, 20f); k.Put("hay_round", 21.6f, 6.8f, 0f); k.Put("vat", 21.2f, 22f, -90f); k.Put("crate", 21f, 10f, 14f); k.Put("crate", 21f, 11.1f, -4f); k.Fort(21.4f, 14f, -90f); k.Put("covered_wagon", 31.4f, 20f, 176f, 0f, true, 0.9f); k.Put("horse", 30.6f, 26.4f, 200f); k.Tree("tree", 31.6f, 4f, 1f); k.Tree("tree", 30.8f, -12f, 1.1f);
        k.Streetlamp(3.6f, -30.2f, -60f, warm, 8f); k.Lamp(-1f, 3.6f, 5f, 5f, 9f, candle, false); k.Lamp(-5f, 3.4f, 13f, 5f, 10f, candle, false); k.Lamp(4f, 3.4f, 11f, 5f, 10f, candle, false);
        k.Camera(-10.8f, 3.8f, 16.6f, 145f); k.Camera(18.7f, 2.7f, 26.6f, 220f); k.Camera(-19.7f, 3.9f, 26.6f, 140f); k.Camera(0.7f, 3.9f, 17.4f, -40f);

        // Hills with more vines on them, as far as the count can see
        Hills(k, "grass", 116f);
        foreach (Vector3 f in new[] { new Vector3(-48f, -14f, 90f), new Vector3(-48f, 12f, 90f), new Vector3(45f, -16f, 0f), new Vector3(45f, 10f, 0f), new Vector3(12f, -44f, 0f), new Vector3(-18f, -45f, 0f) }) { k.Ground(f.x - 7f, f.y - 7f, f.x + 7f, f.y + 7f, "soil", 0.012f); for (int r = 0; r < 3; r++) for (int i = 0; i < 3; i++) { float u = (i - 1f) * 3f, v = (r - 1f) * 4.4f; k.Put(r % 2 == 0 ? "vine_row" : "vine_row_green", f.x + (f.z > 0f ? v : u), f.y + (f.z > 0f ? u : v), f.z, 0f, false); } }
        k.Forest(26, 0f, 0f, 58f, 58f, 0f, 360f, "cypress", "cypress", "tree"); k.Tower(-62f, 58f, 7f, 7f, 15f, "cream", "navy", false); k.Tower(-50f, 62f, 16f, 9f, 6f, "tan", "red_dark", false); k.Tower(-74f, 48f, 9f, 10f, 5f, "cream", "red_dark", false);
        k.Wild(52, 60, -35f, -30f, 33f, 33f, "grass_tall", "flowers", "flowers"); k.Lawn(-50f, -44f, 48f, 48f);
        k.Sky(new Rect(-38f, -33f, 74f, 69f), false, false, Weather.EKind.Sunny, Weather.EKind.Breezy, Weather.EKind.Cloudy, Weather.EKind.Rain, Weather.EKind.Fog);
        Getaway tractor = k.Vehicle("grape_tractor", 26f, 6f, 180f, new Vector3(0f, 1.95f, -0.15f), "Drive the grape tractor", "Take the green tractor on the track east of the cellar.", 0f, 0f, 0f, false, 10f);
        End(k, "Vineyard", tractor, k.Point("Checkout", -14.2f, 10f, 0f), k.Point("Exit", -1f, -24f, 0f), bag, k.Area(-1f, -13f, 4f, 20f), k.Area(-20f, -13.4f, 3.4f, 1.6f), k.Area(-1f, 7f, 5f, 2f), k.Area(-14f, 9.6f, 1.6f, 6f), k.Area(-6.6f, 19f, 6f, 2f), k.Area(3f, 20.4f, 1.6f, 4f), k.Area(12.2f, 9.4f, 1.6f, 14f), k.Area(15.7f, 9.4f, 1.6f, 14f), k.Area(-15.6f, 22f, 2f, 3f), k.Area(26f, 17f, 4f, 5f), k.Area(-24f, 8f, 1.6f, 8f), k.Area(13f, -5.4f, 10f, 2f), k.Area(3.6f, 14.6f, 6f, 2f));
    }
}
