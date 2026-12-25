using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- a galleon stuck in the sand, a camp and two caves
    public static void PirateShip()
    {
        PlaceKit k = Begin("PirateShip", -28.4f, -16.6f, 62f);
        Sky("PirateShip", 11f, 68f, C(1f, 0.60f, 0.36f), 1.25f, C(0.40f, 0.34f, 0.50f), C(0.46f, 0.34f, 0.36f), C(0.26f, 0.21f, 0.24f), C(0.20f, 0.18f, 0.42f), C(0.98f, 0.54f, 0.34f), 0.15f, C(0.74f, 0.46f, 0.40f), 45f, 160f);
        Color fire = C(1f, 0.62f, 0.28f), glow = C(1f, 0.80f, 0.46f), green = C(0.55f, 0.95f, 0.78f);
        k.Ground(-170f, -20f, 170f, 170f, "straw"); k.Ground(-170f, -170f, 170f, -20f, "teal", 0.02f); k.Ground(-170f, -20f, 170f, -18.6f, "tan", 0.012f); k.Bounds(-32f, -25f, 34f, 31f);
        k.Collider(new Vector3(-5.2f, 1f, -20.4f), new Vector3(57.2f, 4f, 0.5f), Quaternion.identity, 2); k.Collider(new Vector3(31.6f, 1f, -20.4f), new Vector3(7f, 4f, 0.5f), Quaternion.identity, 2);
        float Surf(float x, float far) => far + Mathf.Sin(x * 0.4f + far) * 0.4f + Mathf.Sin(x * 0.15f) * 0.5f;
        foreach (Vector2 w in new[] { new Vector2(-20.2f, 0.5f), new Vector2(-24f, 0.25f), new Vector2(-31f, 0.3f) }) for (float x = -70f; x < 70f; x += 2f) k.Face("cream", new Vector3(x, 0.035f, Surf(x, w.x)), new Vector3(x, 0.035f, Surf(x, w.x) + w.y), new Vector3(x + 2f, 0.035f, Surf(x + 2f, w.x) + w.y), new Vector3(x + 2f, 0.035f, Surf(x + 2f, w.x)));
        void Torch(float x, float z, float power = 6f) { k.Box(new Vector3(x, 0.9f, z), new Vector3(0.1f, 1.8f, 0.1f), "wood_dark", null, true); k.Box(new Vector3(x, 1.8f, z), new Vector3(0.2f, 0.16f, 0.2f), "charcoal"); k.Box(new Vector3(x, 2f, z), new Vector3(0.15f, 0.3f, 0.15f), "orange", Quaternion.Euler(0f, 20f, 8f)); k.Box(new Vector3(x + 0.02f, 2.08f, z), new Vector3(0.08f, 0.34f, 0.08f), "mustard", Quaternion.Euler(6f, 50f, -7f)); k.Lamp(x, 2.9f, z, power, 9f, fire, false); }

        // The ship lies at an angle and has sunk into the sand right up to its deck. u runs from the stern to the bow, v to port.
        const float turn = 14f; Quaternion q = Quaternion.Euler(0f, turn, 0f); Vector3 middle = new Vector3(-6f, 0f, -4.6f);
        Vector3 S(float u, float v, float y = 0f) => middle + q * new Vector3(u, y, v);
        GameObject On(string model, float u, float v, float t = 0f, float y = 0.05f, bool solid = true, float scale = 1f) { Vector3 p = S(u, v); return k.Put(model, p.x, p.z, turn + t, y, solid, scale); }
        void Hull(float u0, float v0, float u1, float v1, float height, params PlaceKit.Gap[] gaps) { Vector3 a = S(u0, v0), b = S(u1, v1); k.Wall(a.x, a.z, b.x, b.z, height, "brown", "wood", false, gaps); }
        float[] ribs = { -8f, -5f, -2f, 1f, 4f, 6.6f, 9f }, beam = { 4.6f, 4.8f, 4.85f, 4.7f, 4.3f, 3.9f, 3.45f };
        for (int i = 0; i + 1 < ribs.Length; i++)
            foreach (int s in new[] { -1, 1 })
            {
                float u = (ribs[i] + ribs[i + 1]) / 2f, v = s * (beam[i] + beam[i + 1]) / 2f, lean = Mathf.Atan2(beam[i] - beam[i + 1], ribs[i + 1] - ribs[i]) * Mathf.Rad2Deg;
                // Two ways up from the camp and one from the beach
                if (s > 0 && (i == 1 || i == 4) || s < 0 && i == 2) { for (int e = 0; e < 2; e++) k.Box(S(ribs[i + e] + (e == 0 ? 0.1f : -0.1f), s * beam[i + e], 0.8f), new Vector3(0.24f, 1.6f, 0.24f), "wood_dark", q, true); k.Box(S(u, s * (Mathf.Abs(v) + 0.7f), 0.04f), new Vector3(2.2f, 0.07f, 1.9f), "card", q * Quaternion.Euler(0f, 4f, 0f)); continue; }
                On("galleon_side", u, v, s > 0 ? lean : 180f - lean, 0f);
            }
        for (int i = 0; i < 19; i++) { float v = -4.5f + i * 0.5f, end = Mathf.Abs(v) < 3.3f ? 9f : 9f - (Mathf.Abs(v) - 3.3f) * 4.2f; k.Box(S((end - 8f) / 2f, v, 0f), new Vector3(end + 8f, 0.09f, 0.47f), i * 5 % 7 == 0 ? "wood_dark" : i % 3 == 0 ? "card" : "wood", q); }
        On("galleon_bow", 9f, 0f, 90f, 0f, false); k.Collider(S(11.4f, 0f, 1.5f), new Vector3(4.9f, 3f, 6.2f), q); k.Collider(S(9.1f, 0f, 1.2f), new Vector3(0.4f, 2.4f, 7f), q);
        Hull(-16f, -4.3f, -8f, -4.6f, 3.1f, PlaceKit.Window(1.4f, 2.8f, 1.2f, 2.2f), PlaceKit.Window(4.6f, 6f, 1.2f, 2.2f)); Hull(-8f, -4.6f, -8f, 4.6f, 3.1f, PlaceKit.Door(1.2f, 2.9f, 2.4f), PlaceKit.Window(3.8f, 5.4f, 1.2f, 2.2f), PlaceKit.Door(6.3f, 8f, 2.4f));
        Hull(-8f, 4.6f, -16f, 4.3f, 3.1f, PlaceKit.Window(2f, 3.4f, 1.2f, 2.2f), PlaceKit.Window(5.2f, 6.6f, 1.2f, 2.2f)); Hull(-16f, 4.3f, -16f, -4.3f, 3.1f); On("galleon_stern", -16.1f, 0f, -90f, 0f);
        k.Box(S(-12f, 0f, 3.2f), new Vector3(8.4f, 0.2f, 9.6f), "wood", q, true); k.Box(S(-12f, 0f, 0.0f), new Vector3(8f, 0.09f, 8.8f), "card_dark", q); for (int i = 0; i < 3; i++) k.Box(S(-14f + i * 2.4f, 0f, 2.98f), new Vector3(0.24f, 0.24f, 9f), "wood_dark", q);
        for (int i = 0; i < 9; i++) { k.Box(S(-8f, -4.4f + i * 1.1f, 3.75f), new Vector3(0.12f, 0.9f, 0.12f), "gold", q); foreach (int s in new[] { -1, 1 }) k.Box(S(-15.6f + i * 0.95f, s * 4.6f, 3.75f), new Vector3(0.12f, 0.9f, 0.12f), "gold", q); }
        k.Box(S(-8f, 0f, 4.2f), new Vector3(0.24f, 0.12f, 9.3f), "wood_dark", q); foreach (int s in new[] { -1, 1 }) k.Box(S(-12f, s * 4.6f, 4.2f), new Vector3(8.2f, 0.12f, 0.24f), "wood_dark", q);
        for (int i = 0; i < 6; i++) k.Box(S(-7.5f, 3.95f, 0.35f + i * 0.5f), new Vector3(0.1f, 0.08f, 0.6f), "wood_dark", q);
        foreach (float u in new[] { -3.4f, 5f }) { On("galleon_mast", u, 0f, 90f, 0f, false); k.Collider(S(u, 0f, 1.6f), new Vector3(0.8f, 3.2f, 0.8f), q); }

        // On deck, and in the captain's cabin
        k.Box(S(0.8f, 0f, 0.2f), new Vector3(2.6f, 0.4f, 2.2f), "wood_dark", q, true); for (int i = 0; i < 6; i++) k.Box(S(-0.2f + i * 0.4f, 0f, 0.43f), new Vector3(0.1f, 0.06f, 2f), "ink", q);
        Vector3 at = S(-4.3f, -3.3f); k.Table("table_plain", at.x, at.z, turn, false, I("Fish"), I("Pineapple")); at = S(6.8f, 2.2f); k.Stand("barrel_red", at.x, at.z, turn - 120f, 0.89f, 0.62f, 0f, false, 1f, I("Pineapple")); at = S(6.9f, -2.1f); k.Table("table_plain", at.x, at.z, turn - 75f, false, I("Pineapple"), I("Fish"));
        On("pirate_cannon", 2.4f, 3.1f, 10f); On("pirate_cannon", 2.6f, -3.2f, 175f); On("barrel_blue", -6.9f, 3.4f); On("crate", -7.2f, 0.4f, 8f); On("crate", -7.2f, -0.5f, -9f); On("barrel_red", 8.3f, 0.3f); On("chicken", -1.8f, 2.4f, 70f, 0.05f, false); On("chicken", 3.6f, 1.3f, 200f, 0.05f, false); On("kitty_black", 0.7f, 0.4f, 40f, 0.46f, false);
        at = S(-1.7f, -1.4f); k.Put("net_rack", at.x, at.z, turn, 0.05f, false); k.Hide(at.x, at.z, 2.4f, 1.1f, false, turn);
        at = S(-12.9f, -0.4f); k.Stand("banquet", at.x, at.z, turn + 90f, 0.79f, 3.2f, 0.36f, true, 1.1f, I("Trophy"), I("Cheese"), I("Pineapple"), I("Trophy")); On("chair_red", -12.9f, -2.75f, 0f); On("chair_red", -10.4f, 2.2f, 200f);
        On("desk_home", -11f, -3.9f, 0f); Vector3 bag = S(-11.5f, -3.85f); On("bed", -14.8f, 3.1f, 90f); On("bookshelf", -11.4f, 4.15f, 180f); On("treasure_chest", -9.2f, 0f, 90f, 0.05f, true, 0.9f); On("wardrobe", -15.4f, -3.6f, 90f); On("rug", -10.9f, 0.2f, 0f, 0.05f, false, 0.8f);
        k.Coats(S(-9.4f, 3.4f).x, S(-9.4f, 3.4f).z, turn); at = S(-12f, 0f); k.Lamp(at.x, 2.9f, at.z, 5f, 9f, glow, false); foreach (float u in new[] { -5f, 3f }) { at = S(u, 0.4f); k.Lamp(at.x, 3.4f, at.z, 6f, 10f, glow, false); }
        k.Box(S(3.4f, -6f, 0.95f), new Vector3(0.6f, 0.08f, 4.4f), "card", q * Quaternion.Euler(4f, 0f, 0f)); at = S(5.4f, -7.4f); k.Put("sign_plank", at.x, at.z, turn + 150f);

        // Two caves joined by a tunnel. The big one has a mouth like a skull.
        void Rock(float x, float z, float y, float size, bool solid) => k.Put("cove_rock", x, z, x * 53f + z * 31f, y, solid, size);
        void Cave(string floor, params Vector2[] p)
        {
            Vector2 c = new Vector2(0f, 0f); foreach (Vector2 a in p) c += a / p.Length; Vector3 V(Vector2 a, float y) => new Vector3(a.x, y, a.y);
            for (int i = 0; i < p.Length; i++) { Vector2 a = p[i], b = p[(i + 1) % p.Length]; k.Face(floor, V(c, 0.02f), V(b, 0.02f), V(a, 0.02f)); k.Face("charcoal", V(c, 3.3f), V(a, 3.3f), V(b, 3.3f)); k.Face("grey", V(c, 4f), V(b, 3.7f), V(a, 3.7f)); }
        }
        void Cliff(params float[] p) { for (int i = 0; i + 3 < p.Length; i += 2) k.Wall(p[i], p[i + 1], p[i + 2], p[i + 3], 3.7f, "grey", i / 2 % 2 == 0 ? "steel" : "grey", false); }
        Cave("tan", new Vector2(7f, 15f), new Vector2(14f, 15f), new Vector2(20f, 18f), new Vector2(21f, 25f), new Vector2(15f, 30f), new Vector2(7f, 29f), new Vector2(4f, 24f)); Cave("tan", new Vector2(-16f, 16f), new Vector2(-8f, 15.2f), new Vector2(-4.5f, 18.2f), new Vector2(-4.9f, 21.4f), new Vector2(-6f, 27f), new Vector2(-13f, 29f), new Vector2(-18f, 24f)); Cave("tan", new Vector2(-4.6f, 18.2f), new Vector2(6f, 18.2f), new Vector2(4.8f, 21.4f), new Vector2(-4.9f, 21.4f));
        Cliff(12.1f, 15f, 14f, 15f, 20f, 18f, 21f, 25f, 15f, 30f, 7f, 29f, 4f, 24f, 4.87f, 21.4f, -4.9f, 21.4f, -6f, 27f, -13f, 29f, -18f, 24f, -17.3f, 21.2f); Cliff(-16.7f, 18.8f, -16f, 16f, -13.6f, 15.76f); Cliff(-10.4f, 15.44f, -8f, 15.2f, -4.5f, 18.2f, 5.93f, 18.2f, 7f, 15f, 8.9f, 15f);
        k.Box(new Vector3(10.5f, 3.2f, 15f), new Vector3(3.4f, 1f, 0.5f), "charcoal"); k.Box(new Vector3(-12f, 3.1f, 15.6f), new Vector3(3.4f, 1.2f, 0.6f), "grey", Quaternion.Euler(0f, 5.7f, 0f)); k.Box(new Vector3(-17f, 3.1f, 20f), new Vector3(0.6f, 1.2f, 2.8f), "grey", Quaternion.Euler(0f, 14f, 0f));
        k.Put("skull_cave", 10.5f, 13.7f, 180f, 0f, false); foreach (int s in new[] { -1, 1 }) k.Collider(new Vector3(10.5f + s * 2.8f, 1.6f, 13.9f), new Vector3(2.4f, 3.2f, 2.2f), Quaternion.identity);
        foreach (Vector3 r in new[] { new Vector3(3.4f, 16.4f, 1.1f), new Vector3(-0.4f, 16.8f, 1.05f), new Vector3(-4.6f, 15.6f, 1.15f), new Vector3(16.6f, 13.8f, 1.2f), new Vector3(20.6f, 15.4f, 1.2f), new Vector3(-7.4f, 13.2f, 0.95f), new Vector3(-17f, 14.2f, 1f), new Vector3(-20f, 25.6f, 1.2f), new Vector3(24f, 18.6f, 1.4f), new Vector3(23.8f, 23f, 1.3f) }) Rock(r.x, r.y, 0f, r.z, true);
        foreach (Vector4 r in new[] { new Vector4(5f, 17f, 2.5f, 1.4f), new Vector4(0f, 18.6f, 2.6f, 1.5f), new Vector4(-5f, 17.8f, 2.7f, 1.4f), new Vector4(15.6f, 16.6f, 2.8f, 1.6f), new Vector4(19.6f, 19f, 2.9f, 1.8f), new Vector4(-9.4f, 17.2f, 3.4f, 1.3f), new Vector4(-14.4f, 17.4f, 3.4f, 1.4f), new Vector4(-17.6f, 22.6f, 3.4f, 1.6f), new Vector4(8f, 20.4f, 3.7f, 2.2f), new Vector4(13.6f, 21f, 3.6f, 2.5f), new Vector4(18f, 25f, 3.4f, 2.4f), new Vector4(-1f, 23.6f, 3f, 2.6f), new Vector4(5f, 26f, 3.4f, 2.7f), new Vector4(-9f, 22.4f, 3.6f, 2.4f), new Vector4(-14f, 26f, 3.2f, 2.5f), new Vector4(-6f, 28.6f, 0f, 3.2f), new Vector4(12f, 32.6f, 0f, 3.6f), new Vector4(22f, 29.4f, 0f, 2.8f), new Vector4(-20f, 31f, 0f, 2.8f), new Vector4(1f, 32f, 0f, 3.6f), new Vector4(-12f, 33f, 0f, 3.4f) }) Rock(r.x, r.y, r.z - (r.z > 0f ? 0.2f : 0f), r.w, false);
        for (int i = 0; i < 9; i++) Rock(new[] { 8f, 17.6f, 12f, 18f, 6.6f, -14.6f, -7.6f, -15f, 0f }[i], new[] { 26.4f, 20f, 28.4f, 24.6f, 21.6f, 21.6f, 25.4f, 25f, 20.4f }[i], 2.95f, 0.45f + i % 3 * 0.12f, false);

        // The treasure cave
        k.Put("treasure_chest", 17.4f, 22.6f, -100f); k.Put("treasure_chest", 12.4f, 28f, 185f); k.Put("treasure_chest", 6.8f, 24.6f, 80f, 0f, true, 0.9f); foreach (Vector4 g in new[] { new Vector4(17.8f, 25f, 1.7f, 0.5f), new Vector4(9.6f, 28f, 1.5f, 0.45f), new Vector4(18.4f, 20.6f, 1.2f, 0.4f) }) k.Disc(g.x, g.y, g.z, g.z * 0.8f, "gold", 0.03f, 0.1f);
        k.Stand("pedestal", 13.4f, 23.4f, 200f, 0.96f, 0.62f, 0f, false, 1f, I("Trophy")); k.Table("table_plain", 14.6f, 19.2f, 150f, true, I("Trophy"), I("Candy")); k.Rack(8.5f, 26.6f, 62f, I("Pineapple"), I("Cheese"), I("Trophy"));
        k.Fort(16.2f, 26.2f, 40f); k.Coats(8.8f, 18.4f, 20f); k.Put("barrel_red", 18.6f, 19f); k.Put("barrel_blue", 15.4f, 17.2f); k.Camera(19.6f, 2.8f, 18.4f, -40f); k.Lamp(12.4f, 2.9f, 20f, 6f, 9f, glow, false); Torch(10.6f, 25.6f); Torch(18.9f, 23f, 5f); k.Lamp(0.4f, 2.8f, 19.8f, 4f, 7f, green, false); k.Put("barrel_red", 2.6f, 20.9f); k.Put("crate", -2f, 18.8f, 20f); k.Put("lobster_pots", 3f, 18.75f, 0f);
        // The larder cave, with a pool that glows
        k.Counter(-8.6f, 26f, 205f, 3.2f, 0.9f, 0.95f, "wood_dark", "wood", false, I("Fish"), I("Pineapple"), I("Fish")); k.LowShelf(-13.2f, 25.6f, 15f, I("Pineapple"), I("Can"), I("Fish")); k.Table("table_plain", -7f, 18.8f, -40f, false, I("Pineapple"), I("Fish")); k.Disc(-14.4f, 21.4f, 1.5f, 1.2f, "teal", 0.03f, 0.1f); k.Lamp(-14f, 1.4f, 21.4f, 5f, 6f, green, false); k.Lamp(-9.4f, 2.9f, 21.6f, 5f, 9f, glow, false);
        k.Put("net_rack", -10.6f, 18f, 0f, 0f, false); k.Hide(-10.6f, 18f, 2.4f, 1.1f, false); k.Put("barrel_blue", -15.8f, 24.4f); k.Put("crate", -14.6f, 17f, 10f); k.Put("kitty_grey", -11.4f, 22.6f, 30f, 0f, false); Rock(-16.2f, 19.3f, 0f, 0.3f, false);

        // The camp between the ship and the cliff
        k.Put("campfire", 0.6f, 7.4f, 0f, 0f, false); k.Lamp(0.6f, 1.6f, 7.4f, 12f, 13f, fire, false); foreach (Vector3 l in new[] { new Vector3(-1.9f, 7.6f, 90f), new Vector3(0.8f, 10f, 5f), new Vector3(3.1f, 7.2f, -80f) }) k.Put("log_seat", l.x, l.y, l.z);
        void Sail(float x, float z, float t, string cloth, bool hide)
        {
            Quaternion r = Quaternion.Euler(0f, t, 0f); Vector3 c = new Vector3(x, 0f, z); Vector3 V(float a, float b, float d) => c + r * new Vector3(a, b, d);
            foreach (int e in new[] { -1, 1 }) k.Box(V(0f, 1.1f, e * 1.7f), new Vector3(0.12f, 2.2f, 0.12f), "wood", r, true); k.Box(V(0f, 2.16f, 0f), new Vector3(0.09f, 0.09f, 4f), "wood_dark", r);
            foreach (int s in new[] { -1, 1 }) { Vector3 a = V(0f, 2.2f, -1.9f), b = V(0f, 2.2f, 1.9f), d = V(s * 1.7f, 0.25f, 1.9f), e = V(s * 1.7f, 0.25f, -1.9f), m = V(s * 0.75f, 1.15f, -1.9f), n = V(s * 0.75f, 1.15f, 1.9f); k.Face(cloth, a, b, n, m); k.Face(cloth, m, n, b, a); k.Face(cloth, m, n, d, e); k.Face(cloth, e, d, n, m); k.Collider(V(s * 1.25f, 0.6f, 0f), new Vector3(0.2f, 1.2f, 3.8f), r); }
            k.Box(V(0f, 0.03f, 0f), new Vector3(1.4f, 0.06f, 3f), "maroon", r); k.Box(V(0f, 0.12f, -1.2f), new Vector3(0.7f, 0.16f, 0.4f), "cream", r); if (hide) k.Hide(x, z, 2f, 3f, false, t);
        }
        Sail(-13.6f, 8.8f, 30f, "cream", true); Sail(-18.6f, 10.2f, -10f, "tan", true); Sail(6.4f, 10.4f, 75f, "cream", false);
        k.Counter(13.4f, 7f, 180f, 3.8f, 0.9f, 1.02f, "wood_dark", "wood", true, I("Pineapple"), I("Can"), I("Fish")); foreach (float x in new[] { 11.3f, 15.5f }) k.Box(new Vector3(x, 1.4f, 7.2f), new Vector3(0.16f, 2.8f, 0.16f), "wood_dark", null, true); k.Box(new Vector3(13.4f, 2.85f, 7.6f), new Vector3(5f, 0.08f, 2.4f), "straw", Quaternion.Euler(8f, 0f, 0f)); k.Put("board_wanted", 13.4f, 6.5f, 180f, 2.4f, false, 0.4f); k.Row("stool", 14.4f, 5.9f, 0f, 2, 0.9f, 0f); k.Put("barrel_red", 12.2f, 9.6f); k.Put("barrel_red", 13f, 9.8f); k.Put("barrel_blue", 12.6f, 9.7f, 0f, 0.89f, false); k.Lamp(13.4f, 3f, 7f, 5f, 8f, glow, false);
        k.Table("table_farm", -6.4f, 9.4f, 160f, true, I("Pineapple"), I("Candy")); k.Table("table_plain", 7.4f, 4.6f, 20f, true, I("Fish"), I("Can")); foreach (float x in new[] { -8.6f, -5f }) k.Box(new Vector3(x, 1.1f, 12.4f), new Vector3(0.12f, 2.2f, 0.12f), "wood", null, true); k.Box(new Vector3(-6.8f, 2.1f, 12.4f), new Vector3(3.8f, 0.05f, 0.05f), "tan"); for (int i = 0; i < 6; i++) k.Put("fish", -8.1f + i * 0.52f, 12.4f, 90f, 1.72f, false, 1.4f);
        foreach (Vector3 b in new[] { new Vector3(-9.8f, 4.4f, 0f), new Vector3(-9.1f, 4.1f, 0f), new Vector3(-9.5f, 4.3f, 0.89f), new Vector3(17.6f, 1.6f, 0f), new Vector3(18.3f, 1.9f, 0f), new Vector3(19f, 1.6f, 0f), new Vector3(18f, 1.75f, 0.89f), new Vector3(3.8f, 13.2f, 0f), new Vector3(-22.4f, 4.6f, 0f), new Vector3(-23f, 5.2f, 0f) }) k.Put(b.x * 3f % 2f > 0.5f ? "barrel_red" : "barrel_blue", b.x, b.y, b.x * 90f, b.z, b.z < 0.1f);
        k.Fort(-24.6f, 0.2f, 100f); k.Fort(9.6f, 0.6f, -20f); k.Put("net_rack", -3.4f, 5.6f, 75f, 0f, false); k.Hide(-3.4f, 5.6f, 2.4f, 1.1f, false, 75f); Torch(-10.6f, 11f); Torch(6.2f, 14.2f); Torch(15.8f, 11.6f); Torch(-23.8f, 8.6f, 5f);

        // Gun battery on the beach, a hut made of a boat, palms and tall grass
        for (int i = 0; i < 3; i++) { k.Put("pirate_cannon", 14f + i * 5f, -13.4f, 180f); k.Fort(11.6f + i * 5f, -13.4f, 180f); }
        k.Put("bell_buoy", 24.6f, -8.8f, 0f); k.Box(new Vector3(24.6f, 2.5f, -8.8f), new Vector3(0.9f, 0.06f, 0.9f), "red", null);
        k.Box(new Vector3(26f, 1.15f, 3.4f), new Vector3(0.2f, 2.3f, 6f), "brown", null, true); foreach (float z in new[] { 0.4f, 6.4f }) k.Box(new Vector3(23.9f, 1.15f, z), new Vector3(4.3f, 2.3f, 0.2f), "brown", null, true); k.Box(new Vector3(23.9f, 2.45f, 3.4f), new Vector3(4.8f, 0.14f, 6.8f), "wood_dark", null, true); k.Put("canoe", 23.9f, 3.4f, 0f, 2.5f, false, 1.7f); k.Ground(21.8f, 0.5f, 25.9f, 6.3f, "card_dark", 0.02f);
        k.Rack(25f, 4.1f, -90f, I("Fish"), I("Pineapple"), I("Can")); k.Put("radio", 23f, 5.8f, 180f, 0.9f, false); k.Put("barrel_red", 23f, 5.8f); k.Lamp(23.4f, 2.3f, 3.4f, 4f, 7f, glow, false); k.Coats(24.7f, 1.6f, 0f);
        k.Put("dino", 27.6f, 12.4f, 200f, -1.45f, false); k.Put("lobster_pots", 21f, -2.8f, 30f); k.Put("lobster_pots", -13.6f, -14.8f, 10f); k.Put("canoe", -21f, -15.4f, 60f); k.Put("crate", -23.6f, -12.4f, 30f); k.Put("crate", -24.4f, -11.8f, 5f); k.Put("treasure_chest", 28.4f, 20.4f, -120f, -0.25f);
        for (int i = 0; i < 8; i++) k.Box(new Vector3(4f + i * 1.1f, 0.016f, -16.4f + Mathf.Sin(i * 0.9f) * 0.8f), new Vector3(0.6f, 0.012f, 0.14f), "red_dark", Quaternion.Euler(0f, -40f * Mathf.Cos(i * 0.9f), 0f)); foreach (int s in new[] { -1, 1 }) k.Box(new Vector3(13.6f, 0.017f, -16.6f), new Vector3(1.5f, 0.014f, 0.24f), "red", Quaternion.Euler(0f, s * 45f, 0f));
        foreach (Vector3 g in new[] { new Vector3(-26f, -8f, 1.4f), new Vector3(-17f, -11.4f, 1.4f), new Vector3(-4f, -15f, 1.4f), new Vector3(8f, -13f, 1.4f), new Vector3(20f, -6.6f, 1.4f), new Vector3(29f, -3f, 1.5f), new Vector3(20f, 9f, 1.4f), new Vector3(28f, 9f, 1.4f), new Vector3(-25.4f, 13.6f, 1.5f), new Vector3(-22.6f, 19f, 1.4f), new Vector3(-27f, 3f, 1.4f), new Vector3(26.6f, 18.4f, 1.4f) }) { k.Put("grass_tall", g.x, g.y, g.x * 61f, 0f, false, g.z); k.Hide(g.x, g.y, 2.4f, 1.8f, false); }
        foreach (Vector3 t in new[] { new Vector3(-28f, -2f, 1.2f), new Vector3(-25f, 9.6f, 1.3f), new Vector3(-20f, 14.6f, 1f), new Vector3(17.6f, -2f, 1.1f), new Vector3(28.6f, 0.6f, 1.3f), new Vector3(20.4f, 11.6f, 1.2f), new Vector3(29f, 15.6f, 1.4f), new Vector3(9.4f, -8.8f, 0.9f), new Vector3(-29f, 18f, 1.4f), new Vector3(30.6f, -11f, 1.3f), new Vector3(-9.6f, 6.6f, 0.9f) }) k.Tree("palm", t.x, t.y, t.z);

        for (int i = 0; i < 12; i++) { Rock(-34f - i % 3 * 2f, -19f + i * 4.6f, -0.3f, 1.5f + i % 4 * 0.4f, false); Rock(37f + i % 3 * 2f, -16f + i * 4.4f, -0.3f, 1.5f + (i + 1) % 4 * 0.4f, false); }
        for (int i = 0; i < 7; i++) k.Hill(-78f + i * 26f, 56f + i % 2 * 12f, 30f, 14f + i * 5 % 4 * 4f, i % 2 == 0 ? "leaf_dark" : "olive"); k.Hill(-74f, 8f, 28f, 12f, "leaf_dark"); k.Hill(78f, 6f, 28f, 13f, "olive"); k.Hill(-60f, -120f, 30f, 8f, "leaf_dark");
        foreach (Vector3 r in new[] { new Vector3(-24f, -34f, 1.6f), new Vector3(-19f, -40f, 2.2f), new Vector3(46f, -38f, 2.4f), new Vector3(5f, -52f, 1.5f) }) Rock(r.x, r.y, -1f, r.z, false); k.Put("pirate_boat", -8f, -34f, 100f, -0.25f, false); k.Put("galleon_mast", 58f, -92f, 60f, -4f, false); k.Forest(20, 0f, 12f, 42f, 30f, -115f, 115f, "palm", "palm", "tree");
        k.Wild(421, 34, -31f, -17f, 32f, 13f, "grass_tall", "grass_tall", "flowers"); k.Sky(new Rect(-36f, -30f, 74f, 66f), false, false, Weather.EKind.Breezy, Weather.EKind.Sunny, Weather.EKind.Storm, Weather.EKind.Fog, Weather.EKind.Cloudy);
        Getaway boat = k.Vehicle("pirate_boat", 25.8f, -18.6f, 172f, new Vector3(0f, 3.0f, -6.4f), "Set sail", "Steal the pirates' longboat on the beach, past the guns.", -3f, 0f, 0f, true, 10f); boat.transform.position += Vector3.down * 0.2f;
        End(k, "PirateShip", boat, k.Point("Checkout", 2f, 4.4f, 0f), k.Point("Exit", -26f, -15.4f, 0f), k.Bag(bag.x, 0.81f, bag.z), k.Area(-2f, 5.6f, 18f, 5f), k.Area(-5.6f, -4.6f, 7f, 4f), k.Area(-17f, -2f, 3f, 3f), k.Area(12.4f, 21.6f, 7f, 5f), k.Area(-10.6f, 22f, 5f, 4f), k.Area(20f, -9.6f, 14f, 3f), k.Area(0f, 19.8f, 6f, 1.6f), k.Area(17f, 5f, 4f, 6f));
    }
}
