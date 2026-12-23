using System.Linq;
using UnityEngine;

public static partial class Places
{
    // ---------------------------------------------------------------- Grimsby House, at foggy midnight
    private static void HauntedFloor(PlaceKit k, float y, string color, params Vector2[] corners) => k.Face(color, corners.Select(p => new Vector3(p.x, y, p.y)).ToArray());

    /// <summary>Furniture under a dust sheet. Something could be under there, for instance you.</summary>
    private static void HauntedSheet(PlaceKit k, float x, float z, float turn, float wide, float deep, float tall)
    {
        Quaternion q = Quaternion.Euler(0f, turn, 0f); Vector3 c = new Vector3(x, 0f, z);
        k.Box(c + Vector3.up * tall * 0.5f, new Vector3(wide, tall, deep), "white", q, true); k.Box(c + Vector3.up * tall * 0.80f, new Vector3(wide * 0.7f, tall * 0.5f, deep * 0.7f), "white", q);
        for (int i = 0; i < 6; i++) k.Box(c + q * new Vector3((i / 5f - 0.5f) * wide, tall * 0.24f, 0f), new Vector3(0.12f, tall * 0.48f, deep + 0.14f), i % 2 == 0 ? "cream" : "white", q);
    }

    public static void HauntedHouse()
    {
        PlaceKit k = Begin("HauntedHouse", -27f, -30.2f, 35f);
        Sky("HauntedHouse", 30f, 160f, C(0.62f, 0.80f, 0.86f), 0.36f, C(0.19f, 0.22f, 0.33f), C(0.20f, 0.23f, 0.27f), C(0.12f, 0.15f, 0.14f), C(0.03f, 0.03f, 0.09f), C(0.13f, 0.12f, 0.22f), 0.35f, C(0.21f, 0.25f, 0.29f), 12f, 82f);
        k.Ground(-130f, -130f, 130f, 130f, "leaf_dark");
        k.Bounds(-34f, -32f, 34f, 34f);
        k.Road(-130f, 130f, -35.5f, 6f);
        Hills(k, "olive", 112f);
        Color pumpkin = C(1f, 0.56f, 0.22f), candle = C(1f, 0.70f, 0.40f), ghost = C(0.55f, 1f, 0.72f), moon = C(0.62f, 0.74f, 1f);

        // An eight-sided organ room, with a wing stuck to every other side
        const float r = 8f, tall = 6f, h = 4.2f, flat = 7.39f, half = 3.06f;
        Vector2 V(int i, float radius) => new Vector2(Mathf.Sin((22.5f + i * 45f) * Mathf.Deg2Rad) * radius, 10f + Mathf.Cos((22.5f + i * 45f) * Mathf.Deg2Rad) * radius);
        Vector3 Up(Vector2 p, float y) => new Vector3(p.x, y, p.y);
        HauntedFloor(k, 0.03f, "leather", Enumerable.Range(0, 8).Select(i => V(i, r)).ToArray()); k.NoGrass(-7.4f, 2.6f, 7.4f, 17.4f);
        k.Disc(0f, 10f, 5.6f, 5.6f, "maroon", 0.036f, 0f); k.Disc(0f, 10f, 5.2f, 5.2f, "wood_dark", 0.040f, 0f); k.Disc(0f, 10f, 2.6f, 2.6f, "maroon", 0.044f, 0f); k.Disc(0f, 10f, 2.4f, 2.4f, "olive", 0.048f, 0f);
        Vector3 tip = new Vector3(1.6f, 14.6f, 10.8f);      // crooked, like the rest of the family
        for (int i = 0; i < 8; i++)
        {
            Vector2 a = V(i + 1, r), b = V(i, r);
            if (i % 2 == 1) k.Wall(a.x, a.y, b.x, b.y, tall, "charcoal", "teal", true, PlaceKit.Door(1.96f, 4.16f, 3f)); else k.Wall(a.x, a.y, b.x, b.y, tall, "charcoal", "teal", true, PlaceKit.Window(2.2f, 3.9f, 3.9f, 5.5f));
            k.Face("wood_dark", Up(V(i, r), tall), Up(V(i + 1, r), tall), new Vector3(0f, tall + 0.6f, 10f)); k.Face(i % 2 == 0 ? "ink" : "navy_dark", Up(V(i + 1, r + 0.7f), tall), tip, Up(V(i, r + 0.7f), tall));
            k.Face("ink", Up(V(i, r + 0.7f), tall - 0.02f), Up(V(i + 1, r + 0.7f), tall - 0.02f), Up(V(i + 1, r - 0.2f), tall - 0.02f), Up(V(i, r - 0.2f), tall - 0.02f));
            if (i < 4) k.Collider(new Vector3(0f, tall + 0.1f, 10f), new Vector3(14.7f, 0.1f, 6.1f), Quaternion.Euler(0f, i * 45f, 0f));
        }
        k.Box(tip + Vector3.up * 0.7f, new Vector3(0.10f, 1.8f, 0.10f), "gold", Quaternion.Euler(0f, 0f, -12f)); k.Box(tip + new Vector3(0.55f, 1.2f, 0f), new Vector3(0.9f, 0.5f, 0.05f), "ink", Quaternion.Euler(0f, 0f, -12f));

        // South: the hall. West: the library. East: dining room and kitchen. North: what is left of the greenhouse
        k.Wall(-4.6f, -6f, 4.6f, -6f, h, "charcoal", "maroon", false, PlaceKit.Window(0.8f, 2.6f, 0.9f, 3.2f), PlaceKit.Door(3.5f, 5.7f, 3f), PlaceKit.Window(6.6f, 8.4f, 0.9f, 3.2f)); k.Wall(4.6f, -6f, 4.6f, 2.61f, h, "charcoal", "maroon", false, PlaceKit.Door(5.4f, 7f, 2.3f)); k.Wall(4.6f, 2.61f, half, 2.61f, h, "charcoal", "maroon", false); k.Wall(-half, 2.61f, -4.6f, 2.61f, h, "charcoal", "maroon", false); k.Wall(-4.6f, 2.61f, -4.6f, -6f, h, "charcoal", "maroon", false, PlaceKit.Window(6f, 7.8f, 1.2f, 3f));
        k.Wall(-21f, 4f, -flat, 4f, h, "charcoal", "olive", false, PlaceKit.Window(1f, 3.4f, 1.2f, 3.2f), PlaceKit.Door(4.4f, 6.2f), PlaceKit.Window(8.4f, 11.4f, 1.2f, 3.2f)); k.Wall(-flat, 4f, -flat, 10f - half, h, "charcoal", "olive", false); k.Wall(-flat, 10f + half, -flat, 16f, h, "charcoal", "olive", false); k.Wall(-flat, 16f, -21f, 16f, h, "charcoal", "olive", false, PlaceKit.Door(4.2f, 5.9f, 2.5f), PlaceKit.Window(9.6f, 12f, 1.2f, 3.2f)); k.Wall(-21f, 16f, -21f, 4f, h, "charcoal", "olive", false, PlaceKit.Window(1.4f, 4f, 1.2f, 3.2f), PlaceKit.Window(8f, 10.6f, 1.2f, 3.2f));
        k.Wall(flat, 5f, 20f, 5f, h, "charcoal", "red_dark", false, PlaceKit.Door(1.8f, 3.5f, 2.5f), PlaceKit.Window(6f, 8.6f, 1.2f, 3.2f)); k.Wall(20f, 5f, 20f, 15f, h, "charcoal", "red_dark", false, PlaceKit.Window(1f, 3f, 1.2f, 3.2f), PlaceKit.Door(7.4f, 9f)); k.Wall(20f, 15f, flat, 15f, h, "teal", "red_dark", false, PlaceKit.Door(3.4f, 5.2f)); k.Wall(flat, 15f, flat, 10f + half, h, "charcoal", "red_dark", false); k.Wall(flat, 10f - half, flat, 5f, h, "charcoal", "red_dark", false);
        k.Wall(20f, 15f, 20f, 22f, h, "charcoal", "teal", false, PlaceKit.Window(2f, 5f, 1.4f, 3f)); k.Wall(20f, 22f, 11.4f, 22f, h, "charcoal", "teal", false, PlaceKit.Window(1f, 3f, 1.4f, 3f)); k.Wall(11.4f, 22f, 11.4f, 15f, h, "charcoal", "teal", false, PlaceKit.Door(2f, 3.7f));
        k.Wall(5.4f, 17.39f, 5.4f, 28.6f, 3.4f, "white", "leaf_dark", false, PlaceKit.Window(0.6f, 3.4f, 0.6f, 3.2f), PlaceKit.Door(3.9f, 5.7f, 3f), PlaceKit.Window(6.2f, 10.6f, 0.6f, 3.2f)); k.Wall(5.4f, 28.6f, -5.4f, 28.6f, 3.4f, "white", "leaf_dark", false, PlaceKit.Window(0.6f, 4f, 0.6f, 3.2f), PlaceKit.Door(4.6f, 6.4f, 3f), PlaceKit.Window(7f, 10.2f, 0.6f, 3.2f)); k.Wall(-5.4f, 28.6f, -5.4f, 17.39f, 3.4f, "white", "leaf_dark", false, PlaceKit.Window(0.6f, 5f, 0.6f, 3.2f), PlaceKit.Door(8f, 9.7f, 2.5f)); k.Wall(-5.4f, 17.39f, -half, 17.39f, h, "leaf_dark", "charcoal", false); k.Wall(half, 17.39f, 5.4f, 17.39f, h, "leaf_dark", "charcoal", false);
        // Secret rooms: a study between library and greenhouse, and a crooked passage from the hall to the dining room
        k.Wall(-14.6f, 22f, -14.6f, 16f, h, "charcoal", "navy", false); k.Wall(-5.4f, 22f, -14.6f, 22f, h, "charcoal", "navy", false);
        k.Wall(4.6f, -1f, 11.4f, -1f, 3f, "charcoal", "brown", false); k.Wall(11.4f, -1f, 11.4f, 5f, 3f, "charcoal", "brown", false); k.Wall(8.8f, 5f, 8.8f, 1.4f, 3f, "charcoal", "brown", false); k.Wall(8.8f, 1.4f, 4.6f, 1.4f, 3f, "charcoal", "brown", false);
        k.Room(-4.6f, -6f, 4.6f, 2.6f, 4f, 0.9f, "tile_a", "charcoal", "wall", "ink"); k.Room(-21f, 4f, -flat, 16f, 4f, 1.1f, "wood_dark", "brown", "leather", "ink"); k.Room(flat, 5f, 20f, 15f, 4f, 1.1f, "wood_dark", "leather", "leather", "ink"); k.Room(11.4f, 15f, 20f, 22f, 4f, 0.8f, "tile_b", "steel", "leather", "ink"); k.Room(-14.6f, 16f, -5.4f, 22f, 4f, 1f, "maroon", "red_dark", "navy", "ink");
        k.Tiles(4.7f, -0.9f, 11.3f, 5f, 0.7f, "card_dark", "brown"); k.Slab(4.6f, -1f, 11.4f, 5f, 2.9f, 0.14f, "ink"); k.Tiles(-5.3f, 17.4f, 5.3f, 28.5f, 1.2f, "olive", "card_dark", 0.025f);
        k.Gable(-4.6f, -6f, 4.6f, 2.6f, 4.6f, 4.6f, "ink", "charcoal"); k.Gable(-21f, 4f, -flat, 16f, 4.6f, 4f, "ink", "charcoal"); k.Gable(flat, 5f, 20f, 15f, 4.6f, 3.4f, "ink", "charcoal"); k.Gable(11.4f, 15f, 20f, 22f, 4.6f, 2.2f, "ink", "teal");
        void Chimney(float x, float z, float y, float lean) { Quaternion q = Quaternion.Euler(4f, 20f, lean); k.Box(new Vector3(x, y, z), new Vector3(1.1f, 5f, 1.1f), "red_dark", q); k.Box(new Vector3(x, y, z) + q * Vector3.up * 2.5f, new Vector3(1.5f, 0.3f, 1.5f), "charcoal", q); }
        Chimney(-17.4f, 13f, 8f, 9f); Chimney(16.8f, 8f, 7.4f, -11f); Chimney(-2.6f, -1f, 8.4f, 7f);
        // A turret nobody has found the stairs to
        for (int i = 0; i < 8; i++)
        {
            Vector3 T(int n, float radius, float y) => new Vector3(-20.6f + y * 0.05f + Mathf.Sin(n * 0.7854f) * radius, y, 4.4f + Mathf.Cos(n * 0.7854f) * radius);
            k.Face("charcoal", T(i + 1, 1.8f, 0f), T(i + 1, 1.8f, 9f), T(i, 1.8f, 9f), T(i, 1.8f, 0f)); k.Face("ink", T(i, 2.4f, 9f), T(i + 1, 2.4f, 9f), T(i + 1, 1.6f, 9f), T(i, 1.6f, 9f)); k.Face(i % 2 == 0 ? "maroon" : "ink", T(i + 1, 2.4f, 9f), new Vector3(-19.2f, 14.6f, 4.9f), T(i, 2.4f, 9f));
            if (i % 2 == 1) k.Face("mustard", T(i + 1, 1.72f, 6.6f) + Vector3.zero, T(i + 1, 1.86f, 8f), T(i, 1.86f, 8f), T(i, 1.86f, 6.6f));
        }
        k.Collider(new Vector3(-20.6f, 3f, 4.4f), new Vector3(3.1f, 6f, 3.1f), Quaternion.identity);

        // Hall: a staircase that gives up halfway, crooked portraits and a bowl of candy with a very fair sign
        for (int i = 0; i < 10; i++) k.Box(new Vector3(-3.8f, 0.17f + i * 0.17f, -2.6f + i * 0.42f), new Vector3(1.4f, 0.34f + i * 0.34f, 0.44f), i % 2 == 0 ? "wood_dark" : "leather"); k.Collider(new Vector3(-3.8f, 1.5f, -0.7f), new Vector3(1.4f, 3f, 4.4f), Quaternion.identity);
        for (int i = 0; i < 10; i++) k.Box(new Vector3(-3.05f, 0.75f + i * 0.34f, -2.6f + i * 0.42f), new Vector3(0.06f, 0.9f, 0.06f), "gold");
        k.Stand("pedestal", 3.8f, -3.6f, -90f, 0.96f, 0.62f, 0f, false, 1f, I("Candy")); k.Put("spooky_books", 4.2f, -1.65f, -90f); k.Put("spooky_books", 3.4f, 1.75f, -140f, 0f, true, 0.9f); HauntedSheet(k, -3.4f, -4.9f, 0f, 1.6f, 1f, 1.1f); k.Hide(-3.7f, -3.8f, 1.6f, 1.1f, false); k.Put("rug", 0f, -2.4f, 0f, 0.03f, false); k.Put("kitty_ginger", 0.4f, -2.2f, 200f, 0.05f, false);
        k.Put("board_wanted", -1.6f, 2.45f, 180f, 3.4f, false, 0.42f); k.Put("board_cone", 4.44f, -4.4f, -90f, 2.9f, false, 0.45f); k.Put("lamp_floor", 2.9f, -5.4f); k.Lamp(0f, 3.4f, -2f, 8f, 11f, candle, false);

        // Organ room: nobody plays it, it just does that
        k.Put("pipe_organ", 4.48f, 14.48f, 225f); k.Lamp(3f, 3.4f, 13f, 8f, 10f, candle, false); k.Put("grand_piano", -4.35f, 6.05f, 45f, 0f, true, 0.85f); k.Hide(-3.2f, 5.0f, 1.2f, 1.6f, false, 45f);
        k.Stand("pedestal", -4.8f, 14.8f, 135f, 0.96f, 0.62f, 0f, false, 1f, I("Candy")); k.Put("jack_lantern", -5.6f, 13.2f, 110f); HauntedSheet(k, 4.7f, 5.3f, -45f, 2.2f, 0.9f, 1.15f); k.Hide(3f, 4.3f, 1.1f, 1.3f, false, -45f); k.Put("chair_red", 1.4f, 11.4f, 230f); k.Put("chair_red", -1.4f, 8.6f, 40f); k.Put("vat", 0f, 10f, 0f, 0.04f, true, 0.5f); k.Lamp(0f, 1.9f, 10f, 5f, 8f, ghost, false); k.Lamp(-1f, 5.2f, 10f, 9f, 13f, moon, false);

        // Library: shelves like a maze. One of them moves
        foreach (float x in new[] { -17.8f, -14.4f, -11f }) foreach (float z in new[] { 6.7f, 8.45f, 12f, 13.75f })
        {
            if (x > -12f && z > 13f || x < -17f && z < 7f) continue;
            k.Put("spooky_books", x + 0.24f, z, 90f); k.Put("spooky_books", x - 0.24f, z, -90f);
        }
        k.Put("spooky_books", -13.95f, 15.32f, 150f); k.Put("spooky_books", -8.6f, 15.72f, 180f); k.Put("spooky_books", -20.7f, 10f, 90f); k.Counter(-20.2f, 14.4f, 90f, 1.8f, 0.8f, 0.8f, "wood_dark", "maroon", false, I("Candy"), I("Cookies")); k.Stand("pedestal", -8.2f, 5f, -45f, 0.96f, 0.62f, 0f, false, 1f, I("Candy")); k.Put("jack_lantern", -19.8f, 7.6f, 60f); k.Hide(-12.7f, 13.2f, 1.2f, 1.7f, false); k.Coats(-19.4f, 12.1f, 0f); k.Put("lamp_floor", -9.9f, 15.5f); k.Put("sofa", -8.1f, 13.6f, -90f, 0f, true, 0.85f);
        k.Lamp(-16f, 3.4f, 10.2f, 9f, 11f, candle, false); k.Lamp(-9.6f, 3.4f, 7f, 6f, 9f, candle, false); k.Lamp(-19.4f, 1.6f, 7.6f, 3f, 5f, pumpkin, false);
        // Secret study with the bag
        k.Counter(-13f, 19.6f, 90f, 2.2f, 1f, 0.8f, "wood_dark", "olive", false); BagPickup bag = k.Bag(-13f, 0.8f, 19.8f); k.Put("office_chair", -11.6f, 19.2f, -80f); k.Rack(-9.6f, 21.2f, 180f, I("Candy"), I("Pumpkin"), I("Lollipop")); k.Put("jack_lantern", -13.8f, 21.2f, 140f); k.Put("clue_board", -12.4f, 21.84f, 180f, 2.3f, false, 0.7f); k.Put("moving_boxes", -7f, 16.7f, 30f); k.Put("rug", -9.8f, 18.8f, 0f, 0.03f, false); k.Lamp(-10.6f, 3.2f, 19f, 7f, 9f, pumpkin, false);

        // Dining room, laid for thirteen guests who never left
        k.Stand("banquet", 12.4f, 9.6f, 0f, 0.79f, 3.2f, 0.36f, true, 1f, I("Candy"), I("Pumpkin"), I("Pie")); k.Stand("banquet", 15.86f, 9.6f, 0f, 0.79f, 3.2f, 0.36f, true, 1f, I("Cake"), I("Candy"), I("Cheese")); k.Put("chair_red", 10.2f, 9.7f, 95f); k.Put("chair_red", 18.1f, 9.6f, -90f); k.Put("chair_red", 13.4f, 7.6f, 10f); k.Put("chair_red", 15f, 11.8f, 160f);
        k.Box(new Vector3(17.9f, 1.4f, 5.5f), new Vector3(2.8f, 2.8f, 0.8f), "charcoal", null, true); k.Box(new Vector3(17.9f, 0.8f, 5.92f), new Vector3(1.6f, 1.2f, 0.06f), "ink"); k.Box(new Vector3(17.9f, 2.9f, 5.6f), new Vector3(3.1f, 0.2f, 1f), "wood_dark"); k.Put("jack_lantern", 17.9f, 6.5f, 0f, 0f, false, 0.8f); k.Put("spooky_books", 12.0f, 5.95f, -35f, 0f, true, 0.95f); HauntedSheet(k, 9f, 14.2f, 0f, 2f, 0.9f, 1.3f); k.Hide(8.2f, 12.7f, 1.1f, 1.3f, false); k.Coats(18.7f, 11.1f, 90f);
        k.Put("board_pizza", 10f, 14.84f, 180f, 2.7f, false, 0.55f); k.Put("board_donut", 18.6f, 14.84f, 180f, 2.8f, false, 0.5f); k.Lamp(12.4f, 3.2f, 9.6f, 8f, 10f, candle, false); k.Lamp(17f, 2f, 7.4f, 5f, 8f, pumpkin, false);
        // Kitchen
        k.Put("kitchen", 17.4f, 21.6f, 180f); k.Counter(13.6f, 21.3f, 180f, 3.4f, 0.8f, 0.92f, "wood_dark", "tile_a", false, I("Pumpkin"), I("Pie")); k.Counter(17f, 18.3f, 0f, 2.6f, 1f, 0.92f, "wood_dark", "wood", true, I("Pumpkin"), I("Candy"), I("Eggs")); k.Put("vat", 13.4f, 16.4f, 0f, 0f, true, 0.55f); k.Put("fridge_home", 19.5f, 16.4f, -90f); k.Put("barrel_red", 12f, 19.9f); k.Lamp(16f, 3.4f, 18.6f, 7f, 10f, ghost, false);
        // The passage: cobwebs, a lantern, and somebody's lunch
        k.Put("jack_lantern", 10.5f, -0.3f, -45f, 0f, true, 0.8f); k.Lamp(9.8f, 1.6f, 0.6f, 4f, 7f, pumpkin, false); k.Put("backpack", 5.6f, -0.6f, 30f, 0.2f, false);

        // Greenhouse: half the glass is gone, and what grew inside has grown a lot
        for (int i = 0; i < 6; i++) { float z = 17.6f + i * 2.2f; foreach (int s in new[] { -1, 1 }) { Quaternion q = Quaternion.Euler(0f, 0f, -s * 28f); Vector3 c = new Vector3(s * 2.75f, 4.86f, z); k.Box(c, new Vector3(6.2f, 0.12f, 0.12f), "white", q); if ((i * 3 + s) % 4 != 0 && i < 5) k.Box(c + Vector3.forward * 1.1f, new Vector3(6f, 0.03f, 2f), null, q); } }
        k.Box(new Vector3(0f, 6.34f, 23.1f), new Vector3(0.2f, 0.2f, 11.6f), "white");
        k.Counter(-4.3f, 25.6f, 90f, 3.6f, 1f, 0.8f, "card_dark", "soil", false, I("Pumpkin"), I("Honey")); k.Counter(4.3f, 25.6f, -90f, 3.4f, 1f, 0.8f, "card_dark", "soil", false, I("Pumpkin"), I("Candy")); k.Put("plant", -3.6f, 23f, 0f, 0f, true, 1.5f); k.Put("plant", 4.2f, 19.2f, 100f, 0f, true, 1.7f); k.Put("fountain", 0.2f, 23.2f, 0f, 0f, true, 0.62f);
        k.Put("grass_tall", -3.9f, 21f, 0f, 0f, false, 1.1f); k.Hide(-3.9f, 21f, 1.9f, 1.4f, false); k.Put("grass_tall", 2.6f, 27.2f, 90f, 0f, false, 1f); k.Hide(2.6f, 27.4f, 1.9f, 1.4f, false); k.Put("pumpkin", -2f, 26.6f, 40f, 0f, false, 1.8f); k.Put("pumpkin", 2.4f, 21.4f, 0f, 0f, false, 1.5f); k.Lamp(0f, 3.4f, 24f, 9f, 12f, ghost, false);

        k.Camera(6.4f, 5f, 11.6f, -110f); k.Camera(-20.6f, 3.7f, 15.6f, 130f); k.Camera(19.6f, 3.7f, 14.6f, -130f); k.Camera(-6f, 3.7f, 21.6f, -130f); k.Camera(4.2f, 3.7f, 2.2f, -150f); k.Camera(5f, 3f, 28.2f, -140f);

        // Graveyard on the left: here lie snacks
        void Grave(int kind, float x, float z, float turn) { k.Put(new[] { "grave_crisps", "grave_cross", "grave_lunch" }[kind % 3], x, z, turn, 0f, false); k.Collider(new Vector3(x, 0.6f, z), new Vector3(1f, 1.2f, 0.4f), Quaternion.Euler(0f, turn, 0f)); }
        int buried = 0;
        foreach (Vector2 g in new[] { new Vector2(-30.4f, -22f), new Vector2(-27.6f, -21.4f), new Vector2(-24.4f, -22.4f), new Vector2(-18f, -21.6f), new Vector2(-14.6f, -22.2f), new Vector2(-29.6f, -16.2f), new Vector2(-26f, -15.4f), new Vector2(-19.6f, -15.8f), new Vector2(-16f, -15.2f), new Vector2(-12f, -15.6f), new Vector2(-23.2f, -9.4f), new Vector2(-19f, -8.6f), new Vector2(-15.2f, -9.6f), new Vector2(-11.2f, -9f), new Vector2(-16f, -3f), new Vector2(-12f, -2.4f), new Vector2(-10.4f, -21f) })
            Grave(buried++, g.x, g.y, new[] { 6f, -9f, 14f, -4f, -16f }[buried % 5]);
        k.Wall(-31f, -8f, -26.4f, -8f, 3f, "steel", "grey", false, PlaceKit.Door(1.4f, 3.2f, 2.4f)); k.Wall(-26.4f, -8f, -26.4f, -2f, 3f, "steel", "grey", false); k.Wall(-26.4f, -2f, -31f, -2f, 3f, "steel", "grey", false); k.Wall(-31f, -2f, -31f, -8f, 3f, "steel", "grey", false); k.Tiles(-30.9f, -7.9f, -26.5f, -2.1f, 0.8f, "tile_b", "grey"); k.Slab(-31.4f, -8.4f, -26f, -1.6f, 3f, 0.3f, "steel"); k.Gable(-31f, -8f, -26.4f, -2f, 3.3f, 1.2f, "grey", "steel");
        k.Stand("pedestal", -28.7f, -3f, 180f, 0.96f, 0.62f, 0f, false, 1f, I("Candy")); k.Put("jack_lantern", -30.2f, -2.9f, 150f, 0f, true, 0.8f); k.Hide(-27.2f, -3.2f, 1.2f, 1.6f, false); k.Box(new Vector3(-27.2f, 0.45f, -4.5f), new Vector3(1.2f, 0.9f, 0.8f), "steel", null, true); k.Lamp(-28.7f, 2.6f, -5f, 4f, 7f, ghost, false);
        k.Bush(-22f, -18.6f, 10f); k.Bush(-13f, -18.4f, 80f); k.Bush(-21.4f, -3.4f, 40f); k.Bush(-8.6f, -12.6f, 0f); k.Bush(-8f, 0.4f, 80f, 0.95f);
        foreach (Vector2 t in new[] { new Vector2(-23f, -24.6f), new Vector2(-31.6f, -12f), new Vector2(-8f, -17f), new Vector2(-24f, 0.6f), new Vector2(9f, -9f), new Vector2(31f, -14f), new Vector2(24f, 27f), new Vector2(-17f, 27f), new Vector2(-28f, 19f), new Vector2(14f, 29f), new Vector2(29f, 13f), new Vector2(17.6f, -23.6f) }) k.Tree("dead_tree", t.x, t.y, 1f + Mathf.Abs(t.x * 3f % 4f) * 0.09f);

        // Pumpkin patch on the right, and the family car
        for (int i = 0; i < 4; i++) k.Ground(9.4f, -21.4f + i * 3.6f, 20f, -19.8f + i * 3.6f, "soil", 0.014f);
        for (int i = 0; i < 20; i++) { float x = 10.2f + i / 4 * 2.2f + i % 4 * 0.45f; if (Mathf.Abs(x - 12.6f) > 0.9f || i % 4 != 0) k.Put("pumpkin", x, -20.7f + i % 4 * 3.6f + i % 3 * 0.35f - 0.3f, i * 77f, 0f, false, 1f + i * 3 % 4 * 0.35f); }
        k.Table("table_farm", 13.6f, -7.6f, 180f, true, I("Pumpkin"), I("Pie")); k.Table("table_farm", 21.6f, -17.4f, 90f, true, I("Pumpkin"), I("Honey")); k.Put("scarecrow", 15f, -15.2f, 200f); k.Put("jack_lantern", 12.6f, -18.8f, 190f); k.Put("jack_lantern", 18.6f, -11.6f, 150f, 0f, true, 1.3f); k.Lamp(18.4f, 1.4f, -12.6f, 5f, 8f, pumpkin, false); k.Lamp(12.6f, 1.2f, -19.8f, 4f, 7f, pumpkin, false);
        k.Put("hay", 21.4f, -9f, 70f); k.Put("crate", 21.6f, -20.6f, 10f); k.Bush(8f, -14.6f, 90f); k.Bush(21.4f, -13f, 90f, 0.95f); k.Bush(14.6f, -1.6f, 0f); k.Bush(30f, -7f, 80f); k.Fort(28.4f, 3f, 200f);
        Getaway coffin = k.Vehicle("coffin_car", 26f, -6f, 180f, new Vector3(0f, 1.72f, -0.5f), "Drive off, dead fast", "Get to the coffin with wheels, far right behind the pumpkins.");
        foreach (int s in new[] { -1, 1 }) { k.Box(new Vector3(26f + s * 2.4f, 1.5f, -0.6f), new Vector3(0.2f, 3f, 0.2f), "wood_dark", null, true); k.Box(new Vector3(26f + s * 2.4f, 1.5f, -9.8f), new Vector3(0.2f, 3f, 0.2f), "wood_dark", null, true); } k.Box(new Vector3(26f, 3.2f, -5.2f), new Vector3(6f, 0.16f, 10.4f), "ink", Quaternion.Euler(0f, 0f, 6f), true); k.Put("tyres", 24.2f, -1.2f); k.Lamp(26f, 2.8f, -6f, 5f, 8f, candle, false);
        k.Path("soil", 3.4f, new Vector2(26f, -10f), new Vector2(26f, -34f)); k.Path("soil", 2.6f, new Vector2(0f, -34f), new Vector2(0.6f, -20f), new Vector2(-0.6f, -13f), new Vector2(0f, -5.4f)); k.Path("soil", 1.8f, new Vector2(-1f, -19f), new Vector2(-13f, -18.8f), new Vector2(-24f, -18f), new Vector2(-28.7f, -11.6f), new Vector2(-28.7f, -7f)); k.Path("soil", 1.8f, new Vector2(1f, -12f), new Vector2(7f, -5.4f), new Vector2(22f, -4.4f)); k.Path("soil", 1.8f, new Vector2(-13f, -12f), new Vector2(-15.6f, -5.6f), new Vector2(-15.6f, 4f)); k.Path("soil", 1.8f, new Vector2(21f, 13f), new Vector2(23.4f, 18f), new Vector2(20f, 25f), new Vector2(0f, 30.4f), new Vector2(-18f, 23f), new Vector2(-24f, 12f), new Vector2(-19f, -5f));

        // Iron fence with a gate that squeaks, and one for the car
        void Iron(float x0, float x1)
        {
            k.Box(new Vector3((x0 + x1) / 2f, 0.25f, -27f), new Vector3(x1 - x0, 0.5f, 0.4f), "grey"); k.Collider(new Vector3((x0 + x1) / 2f, 1.1f, -27f), new Vector3(x1 - x0, 2.2f, 0.3f), Quaternion.identity, 2); foreach (float y in new[] { 0.7f, 1.8f }) k.Box(new Vector3((x0 + x1) / 2f, y, -27f), new Vector3(x1 - x0, 0.06f, 0.06f), "ink");
            for (float x = x0 + 0.2f; x < x1; x += 0.42f) k.Box(new Vector3(x, 1.25f, -27f), new Vector3(0.05f, 1.6f, 0.05f), "ink");
        }
        Iron(-33.6f, -21f); Iron(-19f, -2.2f); Iron(2.2f, 23.6f); Iron(28.4f, 33.6f);
        foreach (float x in new[] { -21f, -19f, -2.2f, 2.2f, 23.6f, 28.4f }) { k.Box(new Vector3(x, 1.3f, -27f), new Vector3(0.7f, 2.6f, 0.7f), "grey", null, true); k.Box(new Vector3(x, 2.7f, -27f), new Vector3(0.95f, 0.2f, 0.95f), "charcoal"); }
        foreach (float x in new[] { -2.2f, 2.2f, 28.4f }) k.Put("jack_lantern", x, -27f, 180f, 2.8f, false, 0.7f); foreach (int s in new[] { -1, 1 }) k.Lamp(s * 2.2f, 3.8f, -28f, 5f, 8f, pumpkin, false);
        foreach (int s in new[] { -1, 1 }) { k.Put("jack_lantern", s * 1.9f, -7.2f, 180f + s * 14f, 0f, true, 1.1f); k.Box(new Vector3(s * 1.9f, 3.4f, -7f), new Vector3(0.16f, 1.2f, 1.8f), "ink"); k.Collider(new Vector3(s * 1.9f, 1f, -7.2f), new Vector3(0.6f, 2f, 0.6f), Quaternion.identity, 2); } k.Lamp(0f, 1.6f, -8.2f, 6f, 9f, pumpkin, false); k.Box(new Vector3(0f, 3.6f, -7f), new Vector3(4.6f, 0.2f, 2.2f), "ink", Quaternion.Euler(12f, 0f, 3f));
        k.Put("sign_haunted", 5f, -28.6f, 172f); k.Put("mailbox", -3.6f, -28.4f, 190f); k.Put("wardrobe", 30f, 20f, 240f); k.Bush(23f, 21f, 0f); k.Bush(-24f, 23.6f, 60f); k.Bush(-10f, 25.4f, 0f); k.Bush(9f, 24f, 20f); k.Put("lounger", 27f, 24f, 130f); k.Put("bench", -21f, -12.4f, 30f); k.Put("bicycle", 8.6f, -28.9f, 80f); k.Streetlamp(-12f, -31f, 180f, moon, 14f); k.Streetlamp(14f, -31f, 180f, moon, 14f);
        k.Forest(30, 0f, 0f, 42f, 42f, -125f, 125f, "dead_tree", "pine", "pine"); k.Wild(13, 60, -33f, -26f, 33f, 33f, "grass_tall", "flowers"); k.Wild(14, 24, -60f, -60f, 60f, -40f, "bush", "grass_tall");
        k.Lawn(-46f, -44f, 46f, 46f, 0.30f, "olive", "leaf_dark"); k.Sky(new Rect(-35f, -33f, 70f, 68f), true, false, Weather.EKind.Fog, Weather.EKind.Cloudy, Weather.EKind.Storm, Weather.EKind.Rain);
        End(k, "HauntedHouse", coffin, k.Point("Checkout", 0f, -4.4f, 0f), k.Point("Exit", 0f, -29.6f, 0f), bag,
            k.Area(0.4f, -2f, 4f, 6f), k.Area(0f, 9.6f, 8f, 8f), k.Area(-14f, 10.2f, 12f, 1.6f), k.Area(-16.1f, 9f, 1.4f, 9f), k.Area(13.6f, 7.2f, 8f, 1.4f), k.Area(14f, 12f, 11f, 1.8f), k.Area(15.4f, 16.6f, 6f, 1.6f), k.Area(0f, 25.6f, 4f, 4f), k.Area(-10f, 18.4f, 6f, 2f), k.Area(-18f, -12.4f, 20f, 3f), k.Area(0f, -16f, 6f, 16f), k.Area(16f, -4.8f, 16f, 2f), k.Area(26f, -17f, 4f, 12f), k.Area(0f, 30.8f, 30f, 2f));
    }
}
