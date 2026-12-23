using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- 11. the snack company's head office, in the evening
    public static void Office()
    {
        PlaceKit k = Begin("Office", -27f, -17.5f, 55f);
        Sky("Office", 12f, 70f, C(1f, 0.62f, 0.44f), 0.5f, C(0.24f, 0.26f, 0.42f), C(0.30f, 0.26f, 0.34f), C(0.17f, 0.16f, 0.19f), C(0.04f, 0.07f, 0.19f), C(0.24f, 0.22f, 0.40f), 0.6f, C(0.56f, 0.36f, 0.38f), 45f, 150f);
        k.Ground(-120f, -120f, 120f, 120f, "leaf_dark");
        k.Bounds(-34f, -27.9f, 34f, 32f);
        k.Ground(-120f, -60f, 120f, -12f, "grey", 0.01f); k.Ground(-120f, 27f, 120f, 110f, "charcoal", 0.01f); k.Ground(-120f, -12f, -33.4f, 27f, "grey", 0.01f); k.Ground(24f, -12f, 120f, 27f, "charcoal", 0.01f);
        k.Road(-120f, 120f, -24f, 7f);
        k.Tiles(-24f, -20.3f, 24f, -12f, 1.6f, "tile_a", "tile_b", 0.025f); k.Tiles(10f, -12f, 24f, -4f, 0.8f, "wood", "tan", 0.03f);
        for (int i = 0; i < 6; i++) k.Ground(-1.9f + i, -27.4f, -1.4f + i, -20.6f, "cream", 0.035f);
        Color warm = C(1f, 0.90f, 0.74f), white = C(0.92f, 0.96f, 1f), street = C(1f, 0.78f, 0.5f);

        // A ring of rooms around a courtyard: lobby south, open-plan L west and north, break room and boss east
        const float h = 3.9f;
        k.Room(-24f, -12f, -8f, 24f, 3.4f, 2f, "tile_b", "grey", "wall", "charcoal"); k.Room(-8f, -12f, 10f, 2f, 3.4f, 1.5f, "white", "tile_a", "wall", "charcoal");
        k.Room(-8f, 15f, 24f, 24f, 3.4f, 2f, "grey", "tile_b", "wall", "charcoal"); k.Room(10f, -4f, 24f, 15f, 3.4f, 1f, "cream", "tile_a", "wall", "charcoal");
        k.Wall(-24f, -12f, -8f, -12f, h, "steel", "wall", false, PlaceKit.Window(0.8f, 6.4f, 0.3f, 3f), PlaceKit.Window(8f, 15f, 0.3f, 3f));
        k.Wall(-8f, -12f, 10f, -12f, h, "steel", "wall", false, PlaceKit.Window(0.8f, 6.6f, 0.3f, 3f), PlaceKit.Door(7.4f, 10.6f, 3f), PlaceKit.Window(11.4f, 17.2f, 0.3f, 3f));
        k.Wall(10f, -12f, 10f, -4f, h, "steel", "wall", false, PlaceKit.Window(1f, 7f, 0.3f, 3f));
        k.Wall(10f, -4f, 24f, -4f, h, "teal", "wall", false, PlaceKit.Door(2f, 3.8f, 2.5f), PlaceKit.Window(5.4f, 12.8f, 0.5f, 3f));
        k.Wall(24f, -4f, 24f, 24f, h, "steel", "wall", false, PlaceKit.Window(1.5f, 5f, 1f, 2.7f), PlaceKit.Window(6f, 8.8f, 1f, 2.7f), PlaceKit.Window(12f, 17.5f, 0.5f, 2.8f), PlaceKit.Window(20f, 26.6f, 0.4f, 3f));
        k.Wall(24f, 24f, -24f, 24f, h, "steel", "wall", false, PlaceKit.Window(2f, 9f, 0.4f, 3f), PlaceKit.Window(12.6f, 19.4f, 0.5f, 2.8f), PlaceKit.Door(21f, 22.6f, 2.5f), PlaceKit.Window(25f, 31f, 0.5f, 2.8f), PlaceKit.Window(33.2f, 38.4f, 0.5f, 2.8f));
        k.Wall(-24f, 24f, -24f, -12f, h, "steel", "wall", false, PlaceKit.Window(9f, 15f, 0.5f, 2.8f), PlaceKit.Window(17f, 23.4f, 0.5f, 2.8f), PlaceKit.Door(24.5f, 26.1f, 2.5f), PlaceKit.Window(30f, 35f, 0.3f, 3f));
        // The courtyard, glass on every side and a door in each
        k.Wall(10f, 2f, -8f, 2f, h, "steel", "wall", false, PlaceKit.Window(0.8f, 6.2f, 0.3f, 3f), PlaceKit.Door(7.4f, 10.6f, 2.8f), PlaceKit.Window(11.8f, 17.2f, 0.3f, 3f));
        k.Wall(-8f, 2f, -8f, 15f, h, "steel", "wall", false, PlaceKit.Window(0.8f, 4.6f, 0.3f, 3f), PlaceKit.Door(5.6f, 7.4f, 2.6f), PlaceKit.Window(8.4f, 12.2f, 0.3f, 3f));
        k.Wall(-8f, 15f, 10f, 15f, h, "steel", "wall", false, PlaceKit.Window(0.8f, 6f, 0.3f, 3f), PlaceKit.Door(7.6f, 9.6f, 2.6f), PlaceKit.Window(11f, 17.2f, 0.3f, 3f));
        k.Wall(10f, 15f, 10f, 2f, h, "steel", "wall", false, PlaceKit.Window(0.8f, 3.4f, 0.3f, 3f), PlaceKit.Door(4.4f, 6f, 2.6f), PlaceKit.Window(9f, 12.2f, 1f, 2.7f));
        // Inside: lobby to the west wing and the break room, break room to the copiers
        k.Wall(-8f, -12f, -8f, 2f, 3.4f, "teal", "teal", false, PlaceKit.Window(4.4f, 8f, 1f, 2.7f), PlaceKit.Door(9f, 11.4f, 2.7f));
        k.Wall(10f, -4f, 10f, 2f, 3.4f, "teal", "mustard", false, PlaceKit.Door(2.4f, 4.4f, 2.7f));
        k.Wall(10f, 7f, 24f, 7f, 3.4f, "mustard", "wall", false, PlaceKit.Door(1.6f, 3.6f, 2.6f));
        // Two glass meeting rooms, the server room and the boss
        k.Wall(-17f, -12f, -17f, -5f, 3.4f, "steel", "wall", false, PlaceKit.Window(0.4f, 3.9f, 0.1f, 2.9f), PlaceKit.Door(4.6f, 6.2f, 2.5f));
        k.Wall(-17f, -5f, -24f, -5f, 3.4f, "steel", "wall", false, PlaceKit.Window(0.5f, 4f, 0.1f, 2.9f), PlaceKit.Door(4.8f, 6.4f, 2.5f));
        k.Wall(16f, 14.5f, 16f, 7f, 3.4f, "steel", "wall", false, PlaceKit.Door(1.1f, 2.7f, 2.5f), PlaceKit.Window(3.4f, 7.1f, 0.1f, 2.9f));
        k.Wall(-16f, 17f, -16f, 24f, 3.4f, "navy", "charcoal", false, PlaceKit.Window(0.6f, 3f, 1f, 2.6f), PlaceKit.Door(4f, 5.6f, 2.4f));
        k.Wall(-24f, 17f, -16f, 17f, 3.4f, "navy", "charcoal", false, PlaceKit.Door(1.4f, 3f, 2.4f), PlaceKit.Window(4.4f, 7.2f, 1f, 2.6f));
        k.Wall(13f, 24f, 13f, 14.5f, 3.4f, "maroon", "wood", false, PlaceKit.Window(0.6f, 3f, 1f, 2.7f), PlaceKit.Door(6.8f, 8.4f, 2.5f));
        k.Wall(13f, 14.5f, 24f, 14.5f, 3.4f, "wall", "wood", false, PlaceKit.Door(8f, 9.6f, 2.5f));
        k.Tiles(-23.9f, -11.9f, -17.1f, -5.1f, 1f, "denim", "navy", 0.03f); k.Tiles(16.1f, 7.1f, 23.9f, 14.4f, 1f, "olive", "leaf_dark", 0.03f); k.Tiles(-23.9f, 17.1f, -16.1f, 23.9f, 0.6f, "charcoal", "ink", 0.03f); k.Tiles(13.1f, 14.6f, 23.9f, 23.9f, 0.7f, "wood", "wood_dark", 0.03f);
        k.Ground(-16.9f, -11.9f, -8.1f, -4.6f, "teal", 0.03f); k.Ground(-7f, 16.6f, 0f, 22.6f, "denim", 0.03f); k.Disc(-18.6f, 10.4f, 3.2f, 3.2f, "mustard", 0.03f, 0.02f); k.Disc(6.2f, 19.8f, 3.2f, 3.2f, "teal", 0.03f, 0.02f);

        // More storeys on the west wing, some windows still lit, and the sign over the door
        for (int f = 0; f < 4; f++)
        {
            float y = 4.05f + f * 3.1f;
            k.Box(new Vector3(-16f, y + 0.35f, 6f), new Vector3(16.5f, 0.7f, 36.5f), "white"); k.Box(new Vector3(-16f, y + 1.9f, 6f), new Vector3(15.8f, 2.4f, 35.8f), "navy");
            for (int i = 0; i < 12; i++) foreach (int s in new[] { -1, 1 })
            {
                k.Box(new Vector3(-16f + s * 7.93f, y + 1.9f, -10.6f + i * 3f), new Vector3(0.12f, 2.4f, 0.14f), "steel");
                if ((i * 5 + f * 7 + s) % 4 == 0) k.Box(new Vector3(-16f + s * 7.91f, y + 1.8f, -9.1f + i * 3f), new Vector3(0.06f, 1.9f, 2.5f), "mustard");
            }
            for (int i = 0; i < 5; i++) foreach (int s in new[] { -1, 1 })
            {
                k.Box(new Vector3(-22.4f + i * 3.2f, y + 1.9f, 6f + s * 17.93f), new Vector3(0.14f, 2.4f, 0.12f), "steel");
                if ((i * 3 + f * 5) % 4 == 0 && i < 4) k.Box(new Vector3(-20.8f + i * 3.2f, y + 1.8f, 6f + s * 17.91f), new Vector3(2.7f, 1.9f, 0.06f), "mustard");
            }
        }
        k.Box(new Vector3(-16f, 16.7f, 6f), new Vector3(16.6f, 0.6f, 36.6f), "white"); k.Box(new Vector3(-18f, 18f, 10f), new Vector3(5f, 2.2f, 7f), "steel"); k.Put("giant_donut", -13f, -8.6f, 180f, 17f, false, 1.7f);
        k.Slab(-2.2f, -14.6f, 4.2f, -12.1f, 3.2f, 0.16f, "mustard"); foreach (float x in new[] { -1.9f, 3.9f }) k.Box(new Vector3(x, 1.6f, -14.3f), new Vector3(0.16f, 3.2f, 0.16f), "charcoal", null, true);
        k.Box(new Vector3(1f, 4.45f, -11.9f), new Vector3(8.3f, 1.1f, 0.14f), "charcoal"); k.Put("sign_office", 1f, -12.02f, 180f, 4.5f, false);
        foreach (Vector2 p in new[] { new Vector2(5f, -5f), new Vector2(17f, 1f), new Vector2(19f, 19f), new Vector2(-3f, 20f) }) { k.Box(new Vector3(p.x, 4.4f, p.y), new Vector3(2f, 1.1f, 1.4f), "steel"); k.Box(new Vector3(p.x, 4.98f, p.y), new Vector3(1.1f, 0.08f, 1.1f), "charcoal"); }

        // Four desks back to back with a divider. The string says which of them has a laptop on it.
        Item laptop = I("Laptop");
        void Desks(float x, float z, float turn, string divider, string who)
        {
            Quaternion q = Quaternion.Euler(0f, turn, 0f);
            Vector3 mid = new Vector3(x, 0f, z);
            for (int i = 0; i < 4; i++)
            {
                float sx = i % 2 * 2f - 1f, sz = i < 2 ? 1f : -1f, face = turn + (sz > 0f ? 0f : 180f);
                Vector3 d = mid + q * new Vector3(sx * 0.78f, 0f, sz * 0.44f), c = mid + q * new Vector3(sx * 0.78f - sz * 0.42f, 0f, sz * (1.28f + i * 0.07f));
                if (who[i] == 'L') k.Stand("office_desk", d.x, d.z, face, 0.75f, 0.62f, 0.2f, false, 1f, laptop); else k.Put("office_desk", d.x, d.z, face);
                k.Put("office_chair", c.x, c.z, face + 180f + i * 47f - 60f);
            }
            k.Box(mid + Vector3.up * 0.7f, new Vector3(3.2f, 1.4f, 0.06f), divider, q); k.Box(mid + Vector3.up * 1.42f, new Vector3(3.24f, 0.05f, 0.1f), "white", q);
        }
        Desks(-19.4f, 3.4f, 90f, "teal", "L..."); Desks(-12.8f, 4.4f, 90f, "mustard", "..L."); Desks(-18.6f, 10.4f, 20f, "maroon", ".L.."); Desks(-12.6f, 11.8f, 90f, "navy", "...L");
        Desks(-12f, 20.2f, 0f, "teal", "...."); Desks(-3.4f, 19.6f, 90f, "maroon", "L..."); Desks(6.2f, 19.8f, -15f, "mustard", "..L.");
        void Jungle(float x, float z, float turn = 0f)
        {
            Quaternion q = Quaternion.Euler(0f, turn, 0f);
            foreach (int s in new[] { -1, 1 }) { Vector3 p = new Vector3(x, 0f, z) + q * new Vector3(s * 0.5f, 0f, s * 0.12f); k.Put("plant", p.x, p.z, turn + s * 70f, 0f, false, 1.05f); }
            k.Hide(x, z, 1.9f, 1.3f, false, turn);
        }
        Jungle(-9.4f, 16f, 90f); Jungle(-6.8f, 23.1f); Jungle(9.2f, 23.1f); Jungle(11.3f, 13f, 90f); Jungle(-22.8f, 14.8f, 90f); Jungle(-15.4f, -4.2f); Jungle(14.3f, 23f);

        // West wing: a lounge with table tennis, the coats and a wall of good ideas
        k.Box(new Vector3(-12.8f, 0.76f, -8.2f), new Vector3(2.74f, 0.06f, 1.52f), "leaf_dark"); k.Box(new Vector3(-12.8f, 0.795f, -8.2f), new Vector3(2.7f, 0.01f, 0.05f), "white"); k.Box(new Vector3(-12.8f, 0.87f, -8.2f), new Vector3(0.03f, 0.16f, 1.7f), "white"); k.Box(new Vector3(-12.8f, 0.36f, -8.2f), new Vector3(1.8f, 0.72f, 0.7f), "charcoal");
        k.Collider(new Vector3(-12.8f, 0.4f, -8.2f), new Vector3(2.74f, 0.8f, 1.52f), Quaternion.identity); k.KeepOut(k.Point("Table Tennis", -12.8f, -8.2f, 0f), Vector3.up, new Vector3(3f, 2.4f, 1.8f)); k.Box(new Vector3(-12f, 0.82f, -7.9f), Vector3.one * 0.05f, "white"); k.Box(new Vector3(-13.7f, 0.81f, -8.4f), new Vector3(0.16f, 0.02f, 0.26f), "red");
        k.Put("sofa", -8.75f, -9.8f, -90f); k.Put("lamp_floor", -8.7f, -11.4f); k.Coats(-15.6f, -10.8f, 20f); k.Put("bookshelf", -9.8f, -3.7f, 180f); k.Put("cork_board", -23.84f, 0.8f, 90f, 1.8f, false); k.Put("cork_board", -8.16f, 1.0f, -90f, 1.8f, false, 0.7f);
        foreach (Vector3 n in new[] { new Vector3(0.4f, 1.9f, 0f), new Vector3(1.1f, 2.1f, 1f), new Vector3(0.8f, 1.5f, 2f), new Vector3(1.5f, 1.7f, 0f), new Vector3(0.1f, 1.5f, 1f) }) k.Box(new Vector3(-23.76f, n.y, n.x), new Vector3(0.02f, 0.22f, 0.22f), new[] { "mustard", "white", "orange" }[(int)n.z], Quaternion.Euler(n.x * 9f, 0f, 0f));
        k.Put("water_cooler", -8.45f, 14.5f, -90f); k.Put("bin", -15.4f, 15f); k.Put("poster_yum", -8.16f, -4.25f, -90f, -0.5f, false, 0.8f); k.Put("moving_boxes", -14.9f, 23.1f, 0f); k.Put("copier", -8.9f, 22.6f, 180f); k.Put("scooter", 11.8f, 22.6f, 200f); k.Put("poster_cone", 12.86f, 19.6f, -90f, -0.5f, false, 0.9f); k.Put("bin", -0.6f, 16f);
        // Meeting rooms: laptops left on the table
        k.Counter(-20.6f, -8.6f, 90f, 3.3f, 1.3f, 0.76f, "charcoal", "wood", true, laptop, I("Candy")); k.Put("office_chair", -19.1f, -10.4f, -70f); k.Put("office_chair", -22.1f, -7.7f, 100f); k.Put("office_chair", -20.6f, -11f, 10f); k.Put("office_chair", -22.3f, -10.7f, 60f);
        k.Box(new Vector3(-23.8f, 1.8f, -10.4f), new Vector3(0.06f, 1.2f, 0.9f), "black"); k.Put("plant", -17.9f, -11.2f, 0f);
        k.Counter(20f, 10.6f, 0f, 3.6f, 1.3f, 0.76f, "charcoal", "wood", true, laptop, I("Donuts")); k.Put("office_chair", 18.9f, 9.2f, 10f); k.Put("office_chair", 21.3f, 12f, 170f); k.Put("office_chair", 22.6f, 10.6f, -90f); k.Put("office_chair", 21.2f, 8.9f, -30f);
        k.Box(new Vector3(20f, 1.9f, 7.17f), new Vector3(2.8f, 1.5f, 0.07f), "black"); k.Box(new Vector3(20f, 1.9f, 7.21f), new Vector3(2.66f, 1.36f, 0.02f), "teal"); for (int i = 0; i < 5; i++) k.Box(new Vector3(19.1f + i * 0.45f, 1.45f + i * i * 0.035f, 7.23f), new Vector3(0.28f, 0.3f + i * i * 0.07f, 0.02f), i == 4 ? "red" : "mustard"); k.Put("plant", 23.2f, 13.6f, 50f); k.Put("pedestal", 16.7f, 7.8f); k.Put("can", 16.7f, 7.8f, 0f, 0.96f, false);

        // Server room: rows of humming cabinets
        foreach (Vector2 p in new[] { new Vector2(-20.1f, 19.9f), new Vector2(-19.28f, 19.9f), new Vector2(-18.46f, 19.9f), new Vector2(-22.8f, 23.2f), new Vector2(-21.98f, 23.2f), new Vector2(-21.16f, 23.2f), new Vector2(-20.34f, 23.2f), new Vector2(-23.3f, 20f) })
        {
            k.Box(new Vector3(p.x, 1.1f, p.y), new Vector3(0.8f, 2.2f, 1f), "ink", null, true);
            for (int i = 0; i < 9; i++) foreach (int s in new[] { -1, 1 })
            {
                k.Box(new Vector3(p.x, 0.3f + i * 0.21f, p.y + s * 0.5f), new Vector3(0.68f, 0.15f, 0.03f), "charcoal");
                k.Box(new Vector3(p.x + 0.26f - (i * 3 + (int)(p.x * 5f)) % 3 * 0.1f, 0.3f + i * 0.21f, p.y + s * 0.52f), new Vector3(0.06f, 0.05f, 0.02f), (i + (int)p.y) % 4 == 0 ? "red" : i % 2 == 0 ? "leaf" : "gold");
            }
        }
        k.Box(new Vector3(-20.4f, 2.9f, 21.5f), new Vector3(6.8f, 0.12f, 0.5f), "steel"); foreach (float x in new[] { -22.6f, -19.3f }) k.Box(new Vector3(x, 2.9f, 21.5f), new Vector3(0.12f, 0.1f, 4.2f), "orange");
        k.Hide(-17.3f, 18.1f, 1.6f, 1.2f, false); k.Put("crate", -17f, 19.4f, 10f); k.Put("lounger", -17.6f, 23.1f, -90f);

        // Lobby: reception, a donut on show, sofas
        k.Counter(6f, -3.7f, 180f, 4.2f, 0.85f, 1.1f, "maroon", "white", false, I("Candy"), I("Can")); k.Box(new Vector3(4f, 0.52f, -2.7f), new Vector3(0.8f, 1.04f, 1.2f), "maroon", null, true); k.Box(new Vector3(4f, 1.07f, -2.7f), new Vector3(0.86f, 0.06f, 1.26f), "white");
        k.Put("office_chair", 5.4f, -2.3f, 200f); k.Hide(7.3f, -2.6f, 1.5f, 1.2f, false);
        k.Put("giant_donut", -4.6f, -4.6f, 160f, 0f, true, 0.8f); k.Put("rope_post", -4.6f, -6.4f, 0f); k.Put("rug", -5.6f, -9.4f, 0f, 0.02f, false); k.Put("sofa", -7.3f, -9.6f, 90f); k.Put("coffee_table", -5.5f, -9.6f, 90f); k.Put("plant", -7.2f, 1.1f, 20f); k.Put("plant", 9.2f, 1.1f, 130f); k.Coats(8.6f, -10.4f, 90f); k.Put("vending", 4.4f, 1.4f, 180f); k.Put("board_donut", 9.84f, -2.95f, -90f, 2.4f, false, 0.55f);
        foreach (float x in new[] { -1.4f, 0.2f, 1.8f, 3.4f }) { k.Box(new Vector3(x, 0.5f, -7.6f), new Vector3(0.22f, 1f, 1.1f), "steel", null, true); k.Box(new Vector3(x, 1.02f, -7.6f), new Vector3(0.24f, 0.04f, 1.12f), "leaf"); }

        // Break room and the copier corner
        k.Put("kitchen", 18f, 6.5f, 180f); k.Put("fridge_home", 20.1f, 6.5f, 180f); k.Put("water_cooler", 15.9f, 6.6f, 180f); k.Put("vending", 23.45f, 6.2f, -90f); k.Put("arcade", 14.5f, -3.4f, 0f); k.Put("sofa", 19f, -3.2f, 0f); k.Put("booth", 22.9f, 1.4f, 0f); k.Put("kitty_ginger", 19.4f, -3.05f, 30f, 0.46f, false);
        k.Table("table_plain", 16.4f, 1.6f, 80f, true, I("Donuts"), I("Soda"), I("Crisps")); k.Put("chair_red", 14.8f, 0.4f, 100f); k.Put("chair_red", 18f, 2.7f, -80f); k.Put("rug", 18.8f, -1.2f, 0f, 0.02f, false); k.Put("bin", 21.1f, 6.5f); k.Put("poster_pizza", 10.16f, 1.2f, 90f, -0.5f, false, 0.8f); k.Put("balloons", 11f, 6.2f, 0f, 0f, false); k.Put("bunting", 17f, 3.6f, 0f, -0.1f, false);
        k.Put("copier", 15.1f, 7.6f, 0f); k.Put("box", 14.1f, 7.6f, 10f, 0.24f, false, 0.6f); k.Put("box", 14.12f, 7.62f, 30f, 0.66f, false, 0.45f); k.Put("cork_board", 14.5f, 14.36f, 180f, 1.9f, false, 0.7f); k.Put("pallet_boxes", 14.9f, 13.8f, 90f, 0f, true, 0.7f);
        // The boss: big desk, bigger opinion of himself, and a putting green
        k.Put("rug", 18.4f, 18.4f, 0f, 0.035f, false); k.Stand("office_desk", 18.4f, 20.9f, 0f, 0.75f, 0.62f, 0.2f, false, 1f, laptop); k.Put("office_chair", 17.7f, 22f, 160f); k.Put("bookshelf", 13.36f, 19.7f, 90f); k.Put("bookshelf", 18f, 14.86f, 0f); k.Put("sofa", 23.2f, 17.4f, -90f); k.Put("lamp_floor", 23.3f, 19.2f);
        k.Put("pedestal", 23.2f, 23.2f); k.Put("golden_donut", 23.2f, 23.2f, 215f, 0.96f, false); k.Put("chair", 17.6f, 19.2f, 10f); k.Put("chair", 19.2f, 19.3f, -15f); k.Ground(19.8f, 21.4f, 22.2f, 22.4f, "leaf", 0.04f); k.Disc(21.8f, 21.9f, 0.09f, 0.09f, "black", 0.045f); k.Box(new Vector3(21.8f, 0.5f, 21.9f), new Vector3(0.02f, 1f, 0.02f), "white"); k.Box(new Vector3(21.92f, 0.9f, 21.9f), new Vector3(0.24f, 0.16f, 0.02f), "red"); k.Put("poster_banana", 13.16f, 15.2f, 90f, -0.5f, false, 0.8f);

        // Lamps: some rooms bright, the open plan in pools
        foreach (Vector2 l in new[] { new Vector2(1f, -8f), new Vector2(5f, -1.4f), new Vector2(-12.6f, -6.6f), new Vector2(-16f, 1f), new Vector2(-16f, 9f), new Vector2(-11f, 19f), new Vector2(-1.6f, 19.4f), new Vector2(8f, 18.6f), new Vector2(12.6f, 10.6f), new Vector2(17f, 1.4f) }) k.Lamp(l.x, 3.35f, l.y, 6f, 9.5f, warm);
        k.Lamp(-20.6f, 3.35f, -8.6f, 5f, 7f, white); k.Lamp(20f, 3.35f, 11f, 5f, 7.5f, white); k.Lamp(18.6f, 3.35f, 19.4f, 6f, 9f, C(1f, 0.82f, 0.58f)); k.Lamp(-20f, 3.35f, 18.6f, 5f, 8f, C(0.45f, 0.75f, 1f), false);
        k.Camera(9.7f, 3.05f, -11.7f, -45f); k.Camera(-23.7f, 3.05f, 16.7f, 135f); k.Camera(23.7f, 3.05f, 23.7f, 225f); k.Camera(-7.7f, 3.05f, 14.7f, 135f);

        // Courtyard: a fountain, and somebody's bag on the picnic table where everybody can see it
        k.Path("tan", 1.8f, new Vector2(1f, 2.2f), new Vector2(1f, 5.2f)); k.Path("tan", 1.8f, new Vector2(0.6f, 14.8f), new Vector2(0.8f, 12.2f)); k.Path("tan", 1.6f, new Vector2(-7.8f, 8.5f), new Vector2(-2.6f, 8.6f)); k.Path("tan", 1.6f, new Vector2(9.8f, 9.8f), new Vector2(4.6f, 9f)); k.Disc(1f, 8.7f, 3.9f, 3.9f, "tan", 0.02f, 0.02f);
        k.Put("fountain", 1f, 8.7f); k.Put("picnic", 6.3f, 5.8f, 20f); BagPickup bag = k.Bag(6.3f, 0.77f, 5.8f);
        k.Bush(-5.4f, 4.4f, 0f); k.Bush(6.4f, 13.2f, 8f); k.Bush(-5.2f, 12.7f, 90f); k.Tree("tree", -3f, 5f, 0.9f); k.Tree("tree", 8.2f, 12f, 0.8f); k.Tree("tree", -2.8f, 13.2f, 0.75f); k.Put("bench", -3.6f, 10.6f, 140f); k.Put("topiary", -1.2f, 2.8f); k.Put("topiary", 3.4f, 2.8f);
        k.Lamp(1f, 3.4f, 5f, 8f, 10f, street, false); k.Lamp(-1f, 3.4f, 12.4f, 7f, 9f, street, false); k.Put("lights_string", 5.6f, 4.2f, 0f, 0f, false); k.Put("kitty_black", 6.6f, 10.8f, 200f, 0f, false);

        // Terrace, plaza and street
        k.Put("picnic", 14f, -8f, 10f); k.Put("umbrella_teal", 14f, -8f, 0f, 0f, false); k.Put("picnic", 18.6f, -7.2f, -20f); k.Put("beach_umbrella", 18.6f, -7.2f, 0f, 0f, false); k.Put("popcorn_machine", 22.6f, -5f, 200f); k.Bush(22.4f, -10.6f, 0f); k.Bush(11.6f, -10.8f, 90f); k.Row("topiary", 15.4f, -11.4f, 0f, 3, 2.2f, 0f); k.Lamp(16.4f, 3f, -7.6f, 6f, 9f, street, false);
        k.Put("hedge", -20f, -13.2f); k.Put("hedge", -12.6f, -13.2f); k.Bush(-16.2f, -13.6f, 0f); k.Bush(-6.2f, -14f, 0f); k.Bush(8f, -14f, 0f); k.Put("topiary", -3f, -13f); k.Put("topiary", 5f, -13f); k.Put("bench", -9.6f, -17.6f, 180f); k.Put("bench", 11f, -18f, 180f); k.Put("bin", 12.7f, -18.1f); k.Put("mailbox", -18f, -19.4f, 180f);
        foreach (Vector2 p in new[] { new Vector2(-13f, -17f), new Vector2(7.6f, -17.4f) }) { k.Box(new Vector3(p.x, 0.3f, p.y), new Vector3(2f, 0.6f, 2f), "white", null, true); k.Box(new Vector3(p.x, 0.62f, p.y), new Vector3(1.8f, 0.02f, 1.8f), "soil"); k.Put("tree", p.x, p.y, p.x * 20f, 0.5f, false, 0.8f); }
        for (int i = 0; i < 3; i++) k.Box(new Vector3(-4.4f + i * 0.4f, 3.3f + i * 0.5f, -17.8f), new Vector3(0.1f, 6.6f + i, 0.1f), "steel", null, true);
        for (int i = 0; i < 3; i++) k.Box(new Vector3(-3.7f + i * 0.4f, 6f + i, -17.8f), new Vector3(1.3f, 0.8f, 0.03f), new[] { "teal", "mustard", "red" }[i]);
        k.Streetlamp(-24f, -19.6f, 180f, street); k.Streetlamp(-3f, -19.6f, 180f, street); k.Streetlamp(20f, -19.6f, 180f, street); k.Streetlamp(28f, 2f, 90f, street);
        k.Put("van", 27.6f, -25.9f, 90f); k.Put("car_navy", -20f, -25.8f, 90f); k.Put("bicycle", -26f, -6f, 90f); k.Put("bicycle", -26f, -7.2f, 84f);
        // West garden, bins behind, cars along the east side
        k.Path("tan", 1.8f, new Vector2(-24.2f, -1.3f), new Vector2(-28.4f, -1.6f), new Vector2(-29.4f, -7f), new Vector2(-28.6f, -13f)); k.Path("tan", 1.6f, new Vector2(-28.4f, -1.6f), new Vector2(-29f, 12f), new Vector2(-28f, 26.6f));
        k.Bush(-26f, 3.4f, 90f); k.Bush(-31.4f, 1f, 80f); k.Bush(-26f, 14f, 90f); k.Bush(-31.6f, 17f, 90f); k.Tree("tree", -31.6f, -5f, 1.1f); k.Tree("tree", -31.4f, 8.6f, 1.2f); k.Tree("tree", -26f, 20f, 1f); k.Put("bench", -26.2f, 8.4f, -90f); k.Put("log_seat", -31f, 13f, 80f);
        k.Put("dumpster", -4f, 25.3f, 0f); k.Put("dumpster", -7f, 25.3f, 0f); k.Hide(-9f, 25.4f, 1.5f, 1.4f, false); k.Fort(8f, 28.6f, 180f); k.Put("food_truck", -14f, 29.6f, 180f); k.Put("stool", 4.4f, 25f); k.Put("bin", 5.2f, 25f); k.Put("pipes", -20f, 24.1f, 0f, 0f, false); k.Put("roller_door", 13.2f, 24.16f, 0f, 0f, false, 0.8f);
        for (int i = 0; i < 7; i++) k.Ground(27.6f, -8f + i * 3.4f, 33f, -7.88f + i * 3.4f, "cream", 0.02f);
        k.Put("car_red", 30.4f, -6.2f, 90f); k.Put("car_cream", 30.4f, 4f, -90f); k.Put("car_teal", 30.6f, 10.8f, 90f); k.Put("golf_cart", 30f, 7.4f, 90f); k.Bush(25.6f, 11f, 90f); k.Bush(26f, 21f, 90f); k.Bush(31.6f, 17.4f, 0f);

        // The city
        string[] walls = { "navy", "maroon", "steel", "charcoal", "brown" };
        for (int i = 0; i < 7; i++) k.Tower(-66f + i * 22f, -39f - i % 2 * 3f, 15f + i % 3 * 2f, 12f, 13f + i * 5 % 4 * 5f, walls[i % 5], "charcoal", true);
        for (int i = 0; i < 5; i++) k.Tower(-46f + i * 23f, 47f + i % 2 * 5f, 16f, 13f, 16f + i * 3 % 5 * 5f, walls[(i + 2) % 5], "charcoal", true);
        for (int i = 0; i < 3; i++) { k.Tower(-49f - i % 2 * 5f, -4f + i * 19f, 13f, 14f, 15f + i * 2 % 3 * 7f, walls[(i + 1) % 5], "charcoal", true); k.Tower(49f + i % 2 * 5f, -4f + i * 19f, 13f, 14f, 19f + i * 2 % 3 * 6f, walls[(i + 3) % 5], "charcoal", true); }
        k.Wild(111, 34, -33f, -11f, -24.6f, 26f, "flowers", "grass_tall", "flowers"); k.Wild(112, 12, -7f, 3f, 9f, 14f, "flowers", "flowers", "grass_tall");
        k.Lawn(-33.4f, -12f, -24.2f, 27f); k.Lawn(-7.8f, 2.2f, 9.8f, 14.8f, 0.18f);
        k.Sky(new Rect(-38f, -34f, 76f, 70f), true, false, Weather.EKind.Cloudy, Weather.EKind.Sunny, Weather.EKind.Rain, Weather.EKind.Snow, Weather.EKind.Fog);
        Getaway taxi = k.Vehicle("car_taxi", 15f, -21.9f, -90f, new Vector3(0f, 2.5f, -5f), "Take the taxi", "A taxi is waiting in the street in front of the office.");
        End(k, "Office", taxi, k.Point("Checkout", 6f, -5.6f, 0f), k.Point("Exit", 1f, -18.6f, 0f), bag,
            k.Area(1f, -5.6f, 15f, 10f), k.Area(-16f, 7.2f, 15f, 18f), k.Area(1f, 18.6f, 20f, 7f), k.Area(12.8f, 10.8f, 4.5f, 6f), k.Area(19.6f, 0.4f, 7f, 6f), k.Area(17f, 17.6f, 7f, 5f), k.Area(-16.5f, -2.4f, 14f, 2.4f));
    }
}
