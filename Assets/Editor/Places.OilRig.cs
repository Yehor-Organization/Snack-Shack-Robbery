using UnityEngine;

public static partial class Places
{
    /// <summary>Nobody walks on water: closes off everything in the area that is not on one of the dry pieces, with blocks you can see through.</summary>
    private static void OilRigSea(PlaceKit k, float[][] dry, float x0, float z0, float x1, float z1)
    {
        const float cell = 0.5f; int n = Mathf.RoundToInt((x1 - x0) / cell), h = Mathf.RoundToInt((z1 - z0) / cell); var wet = new bool[n, h];
        for (int i = 0; i < n; i++) for (int j = 0; j < h; j++) { float x = x0 + (i + 0.5f) * cell, z = z0 + (j + 0.5f) * cell; wet[i, j] = true; foreach (float[] d in dry) if (x > d[0] && z > d[1] && x < d[2] && z < d[3]) wet[i, j] = false; }
        for (int j = 0; j < h; j++) for (int i = 0; i < n; i++)
        {
            if (!wet[i, j]) continue; int a = i, b = j + 1; while (a < n && wet[a, j]) a++;
            for (bool more = true; more && b < h;) { for (int q = i; q < a; q++) if (!wet[q, b]) more = false; if (more) b++; }
            for (int p = i; p < a; p++) for (int q = j; q < b; q++) wet[p, q] = false;
            k.Collider(new Vector3(x0 + (i + a) * cell / 2f, 1f, z0 + (j + b) * cell / 2f), new Vector3((a - i) * cell, 5f, (b - j) * cell), Quaternion.identity, 2);
        }
    }

    /// <summary>Steel decks on stilts over the sea, given as { x0, z0, x1, z1 }. Everything between them is closed off, and every edge with water next to it gets a yellow railing, except along the rooms.</summary>
    private static void OilRigDecks(PlaceKit k, float[][] decks, float[][] rooms, int bridges, float reach, float sea)
    {
        const float cell = 0.5f; bool Inside(float[][] list, float x, float z) { foreach (float[] d in list) if (x > d[0] && z > d[1] && x < d[2] && z < d[3]) return true; return false; }
        OilRigSea(k, decks, -reach, -reach, reach, reach);
        for (int m = 0; m < decks.Length; m++)
        {
            float[] d = decks[m]; float sx = d[2] - d[0], sz = d[3] - d[1], x = (d[0] + d[2]) / 2f, z = (d[1] + d[3]) / 2f; bool bridge = m >= decks.Length - bridges, alongZ = sz > sx;
            if (bridge) { k.Ground(d[0], d[1], d[2], d[3], "steel", 0.010f); float l = alongZ ? sz : sx, w = alongZ ? sx : sz; int bars = Mathf.RoundToInt(l / 0.5f); for (int i = 0; i < bars; i++) { float o = (i + 0.5f) * l / bars - l / 2f; k.Box(alongZ ? new Vector3(x, 0.006f, z + o) : new Vector3(x + o, 0.006f, z), alongZ ? new Vector3(w - 0.3f, 0.02f, 0.10f) : new Vector3(0.10f, 0.02f, w - 0.3f), "charcoal"); } foreach (int s in new[] { -1, 1 }) k.Box(alongZ ? new Vector3(x + s * (w / 2f - 0.15f), -0.45f, z) : new Vector3(x, -0.45f, z + s * (w / 2f - 0.15f)), alongZ ? new Vector3(0.2f, 0.8f, l) : new Vector3(l, 0.8f, 0.2f), "orange"); continue; }
            k.Tiles(d[0], d[1], d[2], d[3], 2f, "grey", "charcoal", 0.012f); k.Box(new Vector3(x, -0.36f, z), new Vector3(sx, 0.7f, sz), "mustard"); k.Box(new Vector3(x, -1.3f, z), new Vector3(sx - 1.4f, 1.2f, sz - 1.4f), "charcoal");
            foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 })
            {
                float lx = x + a * (sx / 2f - 1.6f), lz = z + b * (sz / 2f - 1.6f); k.Box(new Vector3(lx, (sea - 3f) / 2f, lz), new Vector3(1.3f, -sea + 1f, 1.3f), "mustard"); k.Box(new Vector3(lx, sea + 0.8f, lz), new Vector3(1.5f, 1.8f, 1.5f), "red_dark"); k.Disc(lx, lz, 2.0f, 2.0f, "white", sea + 0.05f, 0.4f);
                void Brace(Vector3 p, Vector3 q) => k.Box((p + q) / 2f, new Vector3(0.45f, 0.45f, (q - p).magnitude), "orange", Quaternion.LookRotation(q - p)); float ox = x - a * (sx / 2f - 1.6f), oz = z - b * (sz / 2f - 1.6f); if (b < 0) Brace(new Vector3(lx, -1.8f, lz), new Vector3(ox, sea + 1.6f, lz)); if (a < 0) Brace(new Vector3(lx, -1.8f, lz), new Vector3(lx, sea + 1.6f, oz));
            }
        }
        foreach (float[] d in decks) for (int side = 0; side < 4; side++)
        {
            bool vertical = side < 2; float edge = side == 0 ? d[0] : side == 1 ? d[2] : side == 2 ? d[1] : d[3], sign = side % 2 == 0 ? -1f : 1f, from = vertical ? d[1] : d[0], to = vertical ? d[3] : d[2], start = from;
            for (float t = from; t <= to + 0.01f; t += cell)
            {
                float m = t + cell / 2f; bool open = t < to - 0.01f && !Inside(decks, vertical ? edge + sign * 0.2f : m, vertical ? m : edge + sign * 0.2f) && !Inside(rooms, vertical ? edge - sign * 0.6f : m, vertical ? m : edge - sign * 0.6f);
                if (open) continue;
                if (t - start > 0.4f)
                {
                    float mid = (start + t) / 2f, l = t - start; int posts = Mathf.Max(1, Mathf.RoundToInt(l / 2f)); Vector3 At(float u, float y) => vertical ? new Vector3(edge - sign * 0.08f, y, u) : new Vector3(u, y, edge - sign * 0.08f);
                    foreach (float y in new[] { 0.09f, 0.58f, 1.06f }) { float th = y < 0.1f ? 0.18f : 0.07f; k.Box(At(mid, y), vertical ? new Vector3(0.06f, th, l) : new Vector3(l, th, 0.06f), y < 0.1f ? "orange" : "mustard"); }
                    for (int i = 0; i <= posts; i++) k.Box(At(Mathf.Lerp(start + 0.05f, t - 0.05f, i / (float)posts), 0.55f), new Vector3(0.09f, 1.08f, 0.09f), "mustard");
                }
                start = t + cell;
            }
        }
    }

    /// <summary>Upper storeys to look at, stacked like containers, with round windows.</summary>
    private static void OilRigBlock(PlaceKit k, float x0, float z0, float x1, float z1, float y, string color, int seed)
    {
        float x = (x0 + x1) / 2f, z = (z0 + z1) / 2f, sx = x1 - x0, sz = z1 - z0; k.Box(new Vector3(x, y + 1.5f, z), new Vector3(sx, 3f, sz), color); k.Box(new Vector3(x, y + 3.06f, z), new Vector3(sx + 0.3f, 0.2f, sz + 0.3f), "charcoal"); k.Box(new Vector3(x, y + 0.2f, z), new Vector3(sx + 0.06f, 0.3f, sz + 0.06f), "mustard");
        for (int s = 0; s < 4; s++) { Quaternion q = Quaternion.Euler(0f, s * 90f, 0f); float wide = s % 2 == 0 ? sx : sz, deep = (s % 2 == 0 ? sz : sx) / 2f; int n = Mathf.FloorToInt(wide / 2.2f); for (int i = 0; i < n; i++) { float o = (i - (n - 1) / 2f) * 2.1f; k.Box(new Vector3(x, y + 1.7f, z) + q * new Vector3(o, 0f, deep), new Vector3(1.2f, 1.0f, 0.12f), "ink", q); k.Box(new Vector3(x, y + 1.7f, z) + q * new Vector3(o, 0f, deep + 0.03f), new Vector3(1.0f, 0.8f, 0.12f), (i * 3 + s + seed) % 4 < 2 ? "mustard" : "navy", q); } }
    }

    // ---------------------------------------------------------------- a drilling platform in a storm, that found oil and decided to fry things in it
    public static void OilRig()
    {
        PlaceKit k = Begin("OilRig", 1.6f, -29.4f, -8f);
        Sky("OilRig", 32f, 210f, C(0.72f, 0.80f, 0.92f), 0.62f, C(0.30f, 0.36f, 0.44f), C(0.36f, 0.34f, 0.36f), C(0.16f, 0.18f, 0.22f), C(0.13f, 0.18f, 0.26f), C(0.52f, 0.46f, 0.44f), 0.7f, C(0.30f, 0.34f, 0.40f), 55f, 210f);
        const float sea = -14f, h = 3f; const string shell = "white"; Color white = C(0.88f, 0.96f, 1f), sodium = C(1f, 0.66f, 0.30f), red = C(1f, 0.36f, 0.24f), green = C(0.52f, 1f, 0.66f);
        k.Bounds(-33f, -33f, 33f, 33f); k.Ground(-260f, -260f, 260f, 260f, "navy_dark", sea); var waves = new System.Random(4); float R(float a, float b) => a + (float)waves.NextDouble() * (b - a);
        for (int i = 0; i < 150; i++) { float x = R(-110f, 110f), z = R(-110f, 110f), l = R(3f, 9f), y = sea + 0.12f + R(0f, 0.2f), w = R(0.6f, 1.6f); k.Face(i % 3 == 0 ? "teal" : i % 3 == 1 ? "navy" : "denim", new Vector3(x - l, y, z), new Vector3(x + R(-1f, 1f), y + 0.5f, z + w), new Vector3(x + l, y, z + 0.4f), new Vector3(x, y, z - w)); if (i % 3 == 0) k.Face("white", new Vector3(x - l * 0.6f, y + 0.3f, z + 0.1f), new Vector3(x, y + 0.62f, z + w * 0.7f), new Vector3(x + l * 0.6f, y + 0.34f, z + 0.3f), new Vector3(x, y + 0.42f, z)); }
        float[][] rooms = { new[] { -31f, 17.8f, -17.6f, 29f }, new[] { -31f, 11.6f, -20.4f, 15.8f }, new[] { -31f, -12.2f, -20.4f, -2f }, new[] { 20.6f, -11.6f, 31f, -1.6f } };
        float[][] decks =
        {
            new[] { -8f, -8f, 8f, 8f }, new[] { -31f, 9f, -13f, 29f }, new[] { -31f, -26f, -14f, -2f }, new[] { 14f, -18f, 31f, 6f }, new[] { 14.5f, 17.5f, 30.5f, 27.5f }, new[] { 17.5f, 14.5f, 27.5f, 30.5f }, new[] { -7f, -31f, 7f, -20f }, new[] { -6f, 19f, 6f, 29f },
            new[] { -14f, -25f, -7f, -22.5f }, new[] { 7f, -23f, 17f, -20.5f }, new[] { 14.5f, -20.5f, 17f, -18f }, new[] { -1f, -20f, 1.5f, -8f }, new[] { -14f, -6f, -8f, -3.5f }, new[] { -26f, -2f, -23.5f, 9f }, new[] { 8f, 2f, 14f, 4.5f }, new[] { 1f, 8f, 3.5f, 19f }, new[] { -13f, 22f, -6f, 24.5f }, new[] { 6f, 21f, 14.5f, 23.5f }, new[] { 22f, 6f, 24.5f, 14.5f }, new[] { -8f, 8f, -5.5f, 12.5f }, new[] { -13f, 10f, -8f, 12.5f },
        };
        OilRigDecks(k, decks, rooms, 13, 33f, sea);
        PlaceKit.Gap Door(float from, float width = 1.6f) => PlaceKit.Door(from, from + width, 2.4f); PlaceKit.Gap Pane(float from, float to, float sill = 1f) => PlaceKit.Window(from, to, sill, 2.3f);
        void Roof(float x0, float z0, float x1, float z1, string a, string b) { k.Tiles(x0, z0, x1, z1, 0.8f, a, b, 0.03f); k.Slab(x0 - 0.2f, z0 - 0.2f, x1 + 0.2f, z1 + 0.2f, h, 0.2f, "steel"); }

        // Landing stage: the supply boat dropped you here with the mail
        k.Put("luggage_pile", 4.6f, -29.6f, 20f, 0f, true, 0.7f); k.Put("lobster_pots", -4.8f, -29.4f, 10f); k.Table("stall_counter", -4.6f, -21.6f, 180f, false, I("Lobster"), I("Fish")); k.Put("barrel_blue", 5.8f, -21.2f); k.Put("barrel_red", 5.2f, -22.2f); k.Fort(4.9f, -26f, -80f); k.Put("lifeboat", 9.0f, -27f, 0f, -1.4f, false); foreach (float z in new[] { -29f, -25f }) { k.Box(new Vector3(6.7f, 2.2f, z), new Vector3(0.22f, 4.4f, 0.22f), "mustard", null, true); k.Box(new Vector3(7.8f, 4.3f, z), new Vector3(2.6f, 0.2f, 0.2f), "mustard"); k.Box(new Vector3(9f, 3.2f, z), new Vector3(0.05f, 2.2f, 0.05f), "ink"); }
        k.Lamp(0f, 4.4f, -25f, 10f, 12f, sodium, false); k.Box(new Vector3(-6.6f, 2.4f, -25f), new Vector3(0.18f, 4.8f, 0.18f), "steel", null, true); k.Box(new Vector3(-6.0f, 4.7f, -25f), new Vector3(1.4f, 0.16f, 0.3f), "steel"); k.Put("pier_gull", -6.9f, -22f, 60f, 1.1f, false);

        // Drill floor, with the derrick in the middle and the mud pumps round it
        k.Ground(-4.4f, -4.4f, 4.4f, 4.4f, "ink", 0.018f); k.Tiles(-4.1f, -4.1f, 4.1f, 4.1f, 1.02f, "steel", "grey", 0.024f); k.Put("rig_derrick", 0f, 0f, 0f, 0.02f, false); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) k.Collider(new Vector3(a * 3.3f, 1.5f, b * 3.3f), new Vector3(0.9f, 3f, 0.9f), Quaternion.identity); k.Collider(new Vector3(0f, 1.2f, 0f), new Vector3(1.8f, 2.4f, 1.8f), Quaternion.identity);
        k.Put("rig_valves", -6.9f, 0.6f, 90f); k.Put("rig_valves", 6.9f, -1.6f, -90f); k.Put("barrel_red", -7.2f, -1.6f); k.Put("barrel_blue", -7.1f, 2.6f); k.Put("barrel_red", -6.4f, 3.3f); k.Hide(-5.8f, 6.9f, 2f, 1f, true); k.Hide(2.7f, -7.1f, 1.2f, 1f, false); k.Put("crate", 2.9f, -7.4f, 5f, 0f, false, 0.8f); k.Put("tyres", 6.7f, 1f, 0f, 0f, true, 0.8f); k.Put("con_pipe", 6.2f, 6.2f, 90f, 0.27f, true, 0.85f); k.Put("crate", -6.9f, 5.6f, 12f);
        // The driller's cabin
        k.Wall(3.6f, -7.8f, 7.8f, -7.8f, 2.7f, "orange", "cream", false, Pane(0.8f, 3.4f)); k.Wall(7.8f, -7.8f, 7.8f, -4.4f, 2.7f, "orange", "cream", false, Pane(0.7f, 2.7f)); k.Wall(7.8f, -4.4f, 3.6f, -4.4f, 2.7f, "orange", "cream", false, Pane(0.5f, 1.9f), Door(2.3f, 1.5f)); k.Wall(3.6f, -4.4f, 3.6f, -7.8f, 2.7f, "orange", "cream", false, Pane(0.8f, 2.6f)); k.Slab(3.4f, -8f, 8f, -4.2f, 2.7f, 0.2f, "steel"); k.Stand("office_desk", 6.9f, -6.3f, -90f, 0.75f, 0.62f, 0.2f, false, 1f, I("Can"), I("Burger")); k.Lamp(5.6f, 2.4f, -6f, 4f, 5f, white);
        k.Lamp(0f, 7f, 0f, 14f, 16f, sodium, false); k.Lamp(0f, 17f, 0f, 14f, 18f, red, false); k.Camera(-3.3f, 3.6f, -3.4f, 225f);

        // Living quarters: canteen, galley and bunks. The big fryer is what the whole platform is for
        k.Wall(-30.8f, 17.8f, -17.6f, 17.8f, h, shell, "teal", true, Pane(0.9f, 3.1f), Door(4.6f), Pane(7.2f, 9f), Pane(9.6f, 11.8f)); k.Wall(-17.6f, 17.8f, -17.6f, 28.8f, h, shell, "teal", true, Door(3.4f, 1.8f), Door(8.2f)); k.Wall(-17.6f, 28.8f, -30.8f, 28.8f, h, shell, "tile_a", false, Pane(2f, 4f), Pane(8f, 10f)); k.Wall(-30.8f, 28.8f, -30.8f, 17.8f, h, shell, "teal", true, Pane(5.6f, 7.6f), Pane(8.2f, 10.2f));
        k.Wall(-30.8f, 24.2f, -17.6f, 24.2f, h, "teal", "tile_a", false, Door(1f), PlaceKit.Window(4f, 8.2f, 1.1f, 2.2f)); Roof(-30.7f, 17.9f, -17.7f, 28.7f, "white", "shirt_blue");
        k.Put("rig_fryer", -20.2f, 27.5f, 180f); k.Counter(-25f, 26.4f, 0f, 3.6f, 0.9f, 0.95f, "steel", "white", true, I("Burger"), I("Cheese"), I("Burger")); k.Put("kitchen", -27.5f, 28.3f, 180f); k.Rack(-30.0f, 27.2f, 90f, I("Can"), I("Burger"), I("Lobster"));
        k.Stand("banquet", -23.4f, 21f, 0f, 0.79f, 3.2f, 0.36f, true, 1.1f, I("Burger"), I("Crisps")); k.Put("picnic", -28.4f, 20.4f, 90f, 0f, true, 0.9f); k.Put("vending", -18.2f, 18.7f, -90f); k.Put("jukebox", -18.3f, 23.4f, -90f, 0f, true, 0.85f); k.Hide(-29.9f, 23.0f, 1.2f, 1.2f, false); k.Put("cork_board", -21f, 24.06f, 180f, 1.8f, false, 0.7f); k.Lamp(-27.4f, 2.7f, 21f, 7f, 9f, white); k.Lamp(-21f, 2.7f, 21f, 7f, 9f, white); k.Lamp(-24.4f, 2.7f, 27.4f, 7f, 9f, sodium); k.Camera(-18f, 2.7f, 18.2f, 315f); k.Camera(-30.4f, 2.7f, 24.6f, 45f); k.Camera(-17.3f, 2.8f, 17.5f, 135f);
        k.Wall(-30.8f, 11.6f, -20.4f, 11.6f, h, shell, "shirt_blue", false, Door(1.8f), Pane(4.2f, 5.2f), Door(7.2f)); k.Wall(-20.4f, 11.6f, -20.4f, 15.8f, h, shell, "tile_b", false, Pane(1.4f, 2.8f, 1.4f)); k.Wall(-20.4f, 15.8f, -30.8f, 15.8f, h, shell, "shirt_blue", false, Door(1.6f), Door(7f)); k.Wall(-30.8f, 15.8f, -30.8f, 11.6f, h, shell, "shirt_blue", false, Pane(1.2f, 3f)); k.Wall(-25f, 11.6f, -25f, 15.8f, h, "tile_b", "shirt_blue", false, Door(1.3f)); Roof(-30.7f, 11.7f, -20.5f, 15.7f, "denim", "navy");
        k.Put("sub_bunks", -29.7f, 15.2f, 180f, 0f, true, 0.9f); k.LowShelf(-26.4f, 14.95f, 180f, I("Can"), I("Crisps")); k.Coats(-29.55f, 13.1f, 90f); k.Put("lockers", -21f, 12.8f, -90f); k.Put("laundry_cart", -21.6f, 14.6f, 0f, 0f, true, 0.8f); k.Lamp(-27.8f, 2.7f, 13.7f, 5f, 6f, sodium); k.Lamp(-22.8f, 2.7f, 13.7f, 5f, 6f, white);
        OilRigBlock(k, -30.6f, 18f, -20f, 28.6f, h + 0.25f, "white", 1); OilRigBlock(k, -30f, 20f, -22f, 28f, h + 3.45f, "orange", 2); k.Put("sign_rig", -25.4f, 17.7f, 180f, h + 1.9f, false, 0.9f); k.Put("ice_radar", -26f, 24f, 40f, h + 6.7f, false, 0.7f); k.Put("moon_dish", -18.8f, 26.5f, 120f, h + 0.25f, false, 0.5f); k.Put("umbrella_teal", -15.2f, 27f, 0f, 0f, true, 0.9f); k.Put("cooler", -14f, 28.2f, 200f); k.Fort(-15f, 14.6f, -90f); k.Put("tyres", -14f, 17.8f);

        // Cargo deck: crane, containers and the cold store
        k.Put("rig_crane", -16.6f, -14.6f, -112f, 0.02f, false); k.Collider(new Vector3(-16.6f, 1.5f, -14.6f), new Vector3(2.3f, 3f, 2.3f), Quaternion.identity); k.Put("container_orange", -27.2f, -15.9f, 0f); k.Put("container_teal", -20.8f, -20.4f, 90f); k.Put("container_teal", -27.2f, -21.6f, 0f); k.Put("container_orange", -27.4f, -21.5f, 4f, 2.6f, false); k.Put("container_orange", -20.7f, -20.6f, 93f, 2.6f, false); k.Put("pallet_boxes", -28.8f, -24.8f, 0f, 0f, true, 0.9f); k.Put("crate", -24.6f, -25f, 20f); k.Hide(-18.2f, -17.8f, 1.2f, 1.4f, false); k.Hide(-29.9f, -18.8f, 1.2f, 1.4f, true); k.Put("barrel_red", -30.3f, -18.2f); k.Put("lobster_pots", -15f, -20f, 90f); k.Put("barrel_blue", -17.2f, -22.4f); k.Put("forklift", -17f, -9.4f, 200f, 0f, true, 0.9f);
        k.Lamp(-23.4f, 5.6f, -18.6f, 11f, 14f, sodium, false); k.Lamp(-17f, 4f, -4.2f, 7f, 10f, sodium, false);
        k.Wall(-30.8f, -12.2f, -20.4f, -12.2f, h, "teal", "white", true, Door(6.6f, 1.8f)); k.Wall(-20.4f, -12.2f, -20.4f, -2.2f, h, "teal", "white", true, Door(6.8f, 1.8f)); k.Wall(-20.4f, -2.2f, -30.8f, -2.2f, h, "teal", "white", true, Door(3.4f, 1.8f)); k.Wall(-30.8f, -2.2f, -30.8f, -12.2f, h, "teal", "white", true); Roof(-30.7f, -12.1f, -20.5f, -2.3f, "shirt_blue", "white");
        k.Rack(-28f, -9.6f, 0f, I("Lobster"), I("Can"), I("Fish")); k.Rack(-28f, -5f, 0f, I("Can"), I("Lobster"), I("Burger")); k.Put("ice_chest", -21.2f, -10.7f, -90f, 0f, true, 0.9f); k.Hide(-21.4f, -3.0f, 1.4f, 1f, false); k.Put("crate", -30.1f, -11.4f, 8f); k.Put("fish", -30.2f, -7.3f, 90f, 0f, false); k.Lamp(-27.6f, 2.7f, -7.3f, 7f, 9f, white); k.Lamp(-22.4f, 2.7f, -7f, 5f, 7f, white); k.Camera(-20.8f, 2.7f, -11.8f, 315f); OilRigBlock(k, -30.4f, -11.8f, -24.4f, -2.6f, h + 0.25f, "teal", 3);

        // Process deck: tanks, pumps and the control room, with the manager's own office behind it
        k.Wall(20.6f, -11.6f, 30.8f, -11.6f, h, shell, "navy", true, Pane(0.8f, 2.8f), Door(3.4f), Pane(6.8f, 9.2f)); k.Wall(30.8f, -11.6f, 30.8f, -1.8f, h, shell, "maroon", true, Pane(1.2f, 3.6f), Pane(5.4f, 7.8f)); k.Wall(30.8f, -1.8f, 20.6f, -1.8f, h, shell, "navy", true, Door(1.6f, 1.5f), Pane(5.4f, 9.4f)); k.Wall(20.6f, -1.8f, 20.6f, -11.6f, h, shell, "navy", true, Pane(0.8f, 3.4f), Door(4.2f, 1.7f), Pane(6.6f, 9.2f)); k.Wall(26.4f, -11.6f, 26.4f, -1.8f, h, "maroon", "navy", false, Door(6.2f, 1.5f)); Roof(20.7f, -11.5f, 30.7f, -1.9f, "charcoal", "denim");
        k.Stand("mission_console", 23.2f, -6.9f, 180f, 0.78f, 2.6f, 0.26f, false, 1.05f, I("Can"), I("Burger")); k.Put("mission_console", 23.4f, -2.7f, 180f, 0f, true, 0.9f); k.Put("office_chair", 21.5f, -8.9f, 60f); k.Hide(25.6f, -10.8f, 1f, 1.2f, true); k.Lamp(23.4f, 2.7f, -6.6f, 6f, 8f, green); k.Lamp(28.6f, 2.7f, -6.6f, 5f, 8f, sodium); k.Camera(26.1f, 2.7f, -2.2f, 225f);
        k.Ground(26.9f, -8.8f, 30.4f, -4.4f, "red_dark", 0.036f); k.Stand("office_desk", 28.7f, -10.4f, 0f, 0.75f, 0.62f, 0.2f, false, 1f, I("Laptop"), I("Can")); k.Stand("pedestal", 30f, -2.6f, 225f, 0.96f, 0.62f, 0f, false, 1f, I("Lobster")); k.Stand("pedestal", 27.2f, -9.4f, 90f, 0.96f, 0.62f, 0f, false, 1f, I("Burger")); k.Put("fish", 30.6f, -6.6f, -90f, 2f, false); k.Put("bookshelf", 30.45f, -6.7f, -90f, 0f, true, 0.9f);
        OilRigBlock(k, 21f, -11.2f, 30.4f, -2.2f, h + 0.25f, "orange", 5); k.Put("ice_radar", 28.6f, -9.6f, 200f, h + 3.5f, false, 0.7f); foreach (float x in new[] { 16f, 19.4f }) { float z = x > 17f ? -15.4f : -14.6f; k.Collider(new Vector3(x, 2f, z), new Vector3(2.4f, 4f, 2.4f), Quaternion.identity); for (int i = 0; i < 4; i++) k.Box(new Vector3(x, 2.4f, z), new Vector3(2.5f, 4.8f, 1.05f), x > 17f ? "mustard" : "white", Quaternion.Euler(0f, i * 45f, 0f)); for (int i = 0; i < 4; i++) k.Box(new Vector3(x, 3.4f, z), new Vector3(2.54f, 0.5f, 1.09f), "red", Quaternion.Euler(0f, i * 45f, 0f)); k.Box(new Vector3(x, 4.95f, z), new Vector3(1.9f, 0.3f, 1.9f), "charcoal"); }
        k.Put("rig_flare", 29.6f, -16.2f, 125f, 0.02f, false); k.Collider(new Vector3(29.6f, 1f, -16.2f), new Vector3(1.9f, 2f, 1.9f), Quaternion.identity); k.Put("pump_unit", 24.6f, -16.8f, 0f); k.Hide(22.2f, -13.2f, 1.6f, 1f, true); k.Put("pump_unit", 29.2f, 0.6f, -90f); k.Put("rig_valves", 26.6f, 4.8f, 180f); k.Put("barrel_red", 30f, 4.6f); k.Put("barrel_blue", 29f, 5.2f); k.Fort(19.6f, 4.4f, 200f); k.Put("con_pipe", 15.9f, -8.4f, 0f, 0.25f, true, 0.8f); k.Put("crate", 15.2f, -0.8f, 30f);
        k.Lamp(33.6f, 9f, -19f, 18f, 24f, red, false); k.Lamp(17f, 4.4f, -3f, 8f, 12f, sodium, false); k.Lamp(22f, 4.4f, 2.6f, 8f, 11f, sodium, false);

        // North deck: barbecue in all weathers
        k.Put("bbq_grill", -3.4f, 27.6f, 180f, 0f, true, 1.1f); k.Table("table_farm", -3.6f, 20.6f, 0f, true, I("Burger"), I("HotDog")); k.Put("picnic", 3.6f, 26.4f, 25f); k.Put("cooler", -1f, 28.2f, 190f); k.Hide(-5f, 26.2f, 1f, 1.6f, false); k.Put("pier_gull", 5.9f, 27.6f, 250f, 1.1f, false); foreach (float x in new[] { -5.7f, 0f }) foreach (float z in new[] { 25f, 28.7f }) k.Box(new Vector3(x, 1.4f, z), new Vector3(0.14f, 2.8f, 0.14f), "mustard", null, true); k.Box(new Vector3(-2.85f, 2.85f, 26.85f), new Vector3(6.2f, 0.12f, 4.2f), "teal", Quaternion.Euler(6f, 0f, 0f)); k.Lamp(-2.8f, 2.6f, 26.4f, 7f, 9f, sodium);

        // Helipad
        k.Disc(22.5f, 22.5f, 6.4f, 6.4f, "leaf_dark", 0.022f, 0f); k.Disc(22.5f, 22.5f, 5.9f, 5.9f, "white", 0.028f, 0f); k.Disc(22.5f, 22.5f, 5.5f, 5.5f, "leaf_dark", 0.034f, 0f); foreach (int s in new[] { -1, 1 }) k.Ground(22.5f + s * 1.6f - 0.4f, 19.6f, 22.5f + s * 1.6f + 0.4f, 25.4f, "white", 0.040f); k.Ground(21.3f, 22.05f, 23.7f, 22.95f, "white", 0.040f); for (int i = 0; i < 12; i++) { Vector3 p = new Vector3(22.5f, 0.06f, 22.5f) + Quaternion.Euler(0f, i * 30f, 0f) * new Vector3(0f, 0f, 6.9f); k.Box(p, new Vector3(0.22f, 0.12f, 0.22f), i % 2 == 0 ? "red" : "mustard"); }
        k.Lamp(22.5f, 5f, 17f, 11f, 14f, white, false); k.Put("barrel_red", 15.4f, 26.6f); k.Put("barrel_red", 16.3f, 26.8f); k.Hide(15.6f, 18.6f, 1.2f, 1.2f, false); k.Put("cooler", 29.6f, 18.4f, -60f); k.Hide(28.6f, 26.3f, 1.4f, 1.2f, false); k.Put("stock_crates", 29.6f, 26.4f, 200f, 0f, false, 0.6f);

        // Out at sea: another rig, a supply ship, a buoy and pipes under the bridges
        void Far(float x, float z, float s) { foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) k.Box(new Vector3(x + a * 7f * s, sea + 5f * s, z + b * 5f * s), new Vector3(1.4f, 10f, 1.4f) * s, "charcoal"); k.Box(new Vector3(x, sea + 11f * s, z), new Vector3(20f, 2.4f, 15f) * s, "red_dark"); k.Box(new Vector3(x - 5f * s, sea + 15f * s, z), new Vector3(7f, 6f, 9f) * s, "grey"); k.Box(new Vector3(x + 5f * s, sea + 21f * s, z), new Vector3(2.4f, 18f, 2.4f) * s, "charcoal"); k.Box(new Vector3(x + 5f * s, sea + 30.6f * s, z), new Vector3(1.2f, 1.6f, 1.2f) * s, "orange"); }
        Far(-88f, 96f, 1.5f); Far(118f, 40f, 1.3f); k.Put("bell_buoy", 2f, -46f, 0f, sea, false, 1.6f); k.Put("pier_boat", -14f, -44f, 70f, sea + 0.1f, false, 2f); k.Put("bell_buoy", 46f, 6f, 0f, sea, false, 1.6f); foreach (float z in new[] { 2.4f, 4.1f }) k.Box(new Vector3(11f, -1f, z), new Vector3(8f, 0.36f, 0.36f), z < 3f ? "red" : "teal"); foreach (float x in new[] { -25.4f, -24.1f }) k.Box(new Vector3(x, -1f, 3.5f), new Vector3(0.36f, 0.36f, 12f), "red");

        k.Sky(new Rect(-34f, -34f, 68f, 68f), false, false, Weather.EKind.Storm, Weather.EKind.Rain, Weather.EKind.Fog, Weather.EKind.Cloudy, Weather.EKind.Breezy);
        Getaway copter = k.Vehicle("rig_copter", 22.5f, 22.4f, 50f, new Vector3(0f, 4.4f, -10.5f), "Start the helicopter", "The relief helicopter waits on the helipad in the north-east. How hard can flying be?", 0f, 5f, 0f, false, 12f); BoxCollider cabin = copter.GetComponent<BoxCollider>(); cabin.center = new Vector3(0f, 1.3f, 0.6f); cabin.size = new Vector3(2.3f, 2.6f, 5f);        // people can walk under the rotor and the tail
        BagPickup bag = k.Bag(28.4f, 0.75f, -10.4f);
        End(k, "OilRig", copter, k.Point("Checkout", -23.4f, 23f, 180f), k.Point("Exit", 0f, -27f, 180f), bag, k.Area(0f, -26.5f, 5f, 2f), k.Area(0f, 6f, 4f, 1.4f), k.Area(-5.4f, -5.8f, 1.6f, 1.4f), k.Area(-24.4f, 22.6f, 5f, 0.6f), k.Area(-15.4f, 22.4f, 1.4f, 3f), k.Area(-24.4f, 16.8f, 4f, 0.4f), k.Area(-25f, -7.3f, 3.4f, 1f), k.Area(-17f, -6f, 2f, 1.6f), k.Area(-22f, -25f, 6f, 0.6f), k.Area(17.6f, -6.5f, 2f, 3f), k.Area(24f, -9.4f, 1.6f, 1f), k.Area(28.6f, -6.6f, 1f, 1.8f), k.Area(24f, 1.6f, 3.4f, 1.8f), k.Area(0.4f, 23f, 3.6f, 1f), k.Area(22.5f, 17f, 3.6f, 0.7f));
    }
}
