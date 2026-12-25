using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Fills the emptiness around every map with flat, painted-looking scenery: single trees, bushes and houses on the
/// fields and hills outside, then treelines, skylines and mountains that get hazier with distance. One mesh per map.
/// </summary>
public class Backdrop
{
    private enum Kind { Country, Town, City, Industry, Desert, Snow, Jungle, Sea, Tropical, Moon, Volcano, Deep, Sky, Indoors }

    private static Kind KindOf(string scene)
    {
        switch (scene)
        {
            case "ChristmasMarket": case "SkiLodge": case "ArcticBase": return Kind.Snow;
            case "CanalCity": case "LemonadeLane": case "School": case "Bakery": case "PizzaPlace": case "Library": case "Treehouse": return Kind.Town;
            case "Menu": case "Cinema": case "Office": case "Laundromat": case "BowlingAlley": case "ToyShop": case "SushiStreet": case "ArcadeHall": case "Theatre": case "Stadium":
            case "TrainStation": case "PoliceStation": case "ConstructionSite": case "Aquarium": case "FilmStudio": case "RaceTrack": case "Hospital": case "SubwayStation": case "TvStation": case "GrandHotel": return Kind.City;
            case "Warehouse": case "FreightYard": case "Factory": case "Airport": case "SpaceCentre": case "Junkyard": return Kind.Industry;
            case "Diner": case "WesternTown": case "Bazaar": case "Pyramid": return Kind.Desert;
            case "DinoPark": case "JungleTemple": return Kind.Jungle;
            case "FishingPier": case "Lighthouse": case "PirateShip": case "CruiseShip": case "OilRig": case "Submarine": return Kind.Sea;
            case "Atlantis": return Kind.Deep;
            case "Airship": return Kind.Sky;
            case "GiantsKitchen": return Kind.Indoors;
            case "Beach": return Kind.Tropical;
            case "MoonBase": return Kind.Moon;
            case "VolcanoLair": return Kind.Volcano;
            default: return Kind.Country;
        }
    }

    private readonly List<Vector3> v = new List<Vector3>();
    private readonly List<Color> c = new List<Color>();
    private readonly List<Vector2> u = new List<Vector2>();
    private readonly List<int> t = new List<int>();
    private readonly System.Random dice;
    private readonly PlaceKit kit;
    private readonly string place;
    private readonly bool night;
    private readonly HashSet<Vector2Int> taken = new HashSet<Vector2Int>();
    private const float Cell = 2f;

    // The card being drawn: its foot, the direction to the right as seen from the map, and towards the map.
    private Vector3 foot, right, near;
    private float haze, sway, tall;
    private int layer;

    private Backdrop(PlaceKit kit, string scene, bool night)
    {
        place = scene;
        this.kit = kit;
        this.night = night;
        dice = new System.Random(scene.Sum(ch => ch * 31) + scene.Length);
    }

    private float Roll(float from, float to) => from + (float)dice.NextDouble() * (to - from);
    private T Pick<T>(params T[] options) => options[dice.Next(options.Length)];
    private static Color H(string hex) { Color made; ColorUtility.TryParseHtmlString("#" + hex, out made); made.a = 0f; return made; }
    private static readonly Color Lit = new Color(1f, 0.8f, 0.4f, 1f);

    public static Mesh Make(PlaceKit kit, string scene, bool night, Rect map)
    {
        var made = new Backdrop(kit, scene, night);
        made.FindTaken();
        made.Paint(KindOf(scene), map);
        var mesh = new Mesh { name = "Backdrop", indexFormat = IndexFormat.UInt32 };
        mesh.SetVertices(made.v);
        mesh.SetColors(made.c);
        mesh.SetUVs(0, made.u);
        mesh.SetTriangles(made.t, 0);
        mesh.RecalculateBounds();
        return mesh;
    }

    // ------------------------------------------------------------ where there is room
    private void FindTaken()
    {
        foreach (MeshRenderer shown in kit.Root.GetComponentsInChildren<MeshRenderer>())
        {
            Bounds b = shown.bounds;
            if (b.max.y > 0.5f && b.size.x < 60f && b.size.z < 60f) Take(b.min.x, b.min.z, b.max.x, b.max.z);
        }
        // The way out stays open.
        foreach (Getaway ride in kit.Root.GetComponentsInChildren<Getaway>())
        {
            Vector3 way = ride.transform.TransformDirection(new SerializedObject(ride).FindProperty("heading").vector3Value).normalized;
            for (float d = 0f; d < 42f; d += 2f)
            {
                Vector3 p = ride.transform.position + way * d;
                Take(p.x - 4f, p.z - 4f, p.x + 4f, p.z + 4f);
            }
        }
        foreach (var part in kit.Solids())
            for (int i = 0; i < part.T.Count; i += 3)
            {
                Vector3 p = part.V[part.T[i]], q = part.V[part.T[i + 1]], r = part.V[part.T[i + 2]];
                if (Mathf.Max(p.y, q.y, r.y) < 0.6f) continue;
                Take(Mathf.Min(p.x, q.x, r.x), Mathf.Min(p.z, q.z, r.z), Mathf.Max(p.x, q.x, r.x), Mathf.Max(p.z, q.z, r.z));
            }
    }

    private void Take(float x0, float z0, float x1, float z1)
    {
        for (int x = Mathf.FloorToInt(x0 / Cell); x <= Mathf.FloorToInt(x1 / Cell); x++)
            for (int z = Mathf.FloorToInt(z0 / Cell); z <= Mathf.FloorToInt(z1 / Cell); z++) taken.Add(new Vector2Int(x, z));
    }

    private bool Free(float x, float z, float room)
    {
        int n = Mathf.CeilToInt(room / Cell);
        for (int i = -n; i <= n; i++)
            for (int j = -n; j <= n; j++)
                if (taken.Contains(new Vector2Int(Mathf.FloorToInt(x / Cell) + i, Mathf.FloorToInt(z / Cell) + j))) return false;
        return !kit.IsBare(x, z, room);
    }

    private bool Wet(float angle, float distance) => kit.IsWet(Mathf.Sin(angle) * distance, Mathf.Cos(angle) * distance);

    // ------------------------------------------------------------ drawing on a card
    /// <summary>How far the sea lies below the ground people walk on.</summary>
    private float SeaDepth() => place == "CruiseShip" ? 10.4f : place == "Lighthouse" ? 8.9f : place == "FishingPier" ? 1.1f : 0f;

    /// <summary>The side of a coast where there is land.</summary>
    private bool Ashore(float angle) => place == "Lighthouse" && Mathf.Cos(angle) < 0.1f || place == "FishingPier" && Mathf.Cos(angle) < 0.15f;

    private void Card(float angle, float distance, float height, float hazy, float swing, float down = 0f)
    {
        near = new Vector3(-Mathf.Sin(angle), 0f, -Mathf.Cos(angle));
        right = new Vector3(Mathf.Cos(angle), 0f, -Mathf.Sin(angle));
        foot = -near * distance;
        foot.y = kit.HillHeight(foot.x, foot.z) - 0.15f - down;
        haze = hazy; sway = swing; tall = Mathf.Max(0.1f, height); layer = 0;
    }

    private int Dot(float x, float y, Color color)
    {
        v.Add(foot + right * x + Vector3.up * y + near * layer * 0.12f);
        // A little darker towards the ground, like a painted flat.
        float shade = Mathf.Lerp(0.78f, 1.08f, Mathf.Clamp01(y / tall));
        c.Add(color.a > 0.5f ? color : new Color(color.r * shade, color.g * shade, color.b * shade, 0f));
        u.Add(new Vector2(haze, sway * Mathf.Pow(Mathf.Clamp01(y / tall), 2f)));
        return v.Count - 1;
    }

    private void Shape(Color color, params float[] xy)
    {
        layer++;
        int first = Dot(xy[0], xy[1], color);
        for (int i = 2; i < xy.Length; i += 2) Dot(xy[i], xy[i + 1], color);
        for (int i = 1; i < xy.Length / 2 - 1; i++) { t.Add(first); t.Add(first + i); t.Add(first + i + 1); }
    }

    private void Slab(Color color, float x, float y, float w, float h) => Shape(color, x - w / 2, y, x + w / 2, y, x + w / 2, y + h, x - w / 2, y + h);

    private void Blob(Color color, float x, float y, float rx, float ry, int n = 14)
    {
        var points = new float[n * 2];
        float turn = Roll(0f, 6f);
        for (int i = 0; i < n; i++)
        {
            float a = i * 2f * Mathf.PI / n, k = 1f + 0.07f * Mathf.Sin(a * 3f + turn) + 0.04f * Mathf.Sin(a * 5f + turn);
            points[i * 2] = x + Mathf.Cos(a) * rx * k;
            points[i * 2 + 1] = y + Mathf.Sin(a) * ry * k;
        }
        Shape(color, points);
    }

    // ------------------------------------------------------------ things
    private void RoundTree(float h, Color leaf)
    {
        float w = h * Roll(0.36f, 0.48f);
        Shape(H("6E4427"), -h * 0.035f, 0f, h * 0.035f, 0f, h * 0.022f, h * 0.55f, -h * 0.022f, h * 0.55f);
        Blob(leaf * 0.74f, w * 0.38f, h * 0.55f, w * 0.62f, h * 0.22f);
        Blob(leaf * 0.86f, -w * 0.36f, h * 0.58f, w * 0.64f, h * 0.23f);
        Blob(leaf, 0f, h * 0.76f, w * 0.66f, h * 0.24f);
        Blob(leaf * 1.16f, -w * 0.14f, h * 0.83f, w * 0.36f, h * 0.12f);
    }

    private void Pine(float h, Color leaf, bool snowy)
    {
        float w = h * Roll(0.24f, 0.32f);
        Slab(H("5A3B26"), 0f, 0f, h * 0.05f, h * 0.2f);
        for (int i = 0; i < 4; i++)
        {
            float y = h * (0.12f + i * 0.2f), r = w * (1f - i * 0.21f), top = Mathf.Min(h, y + h * 0.36f);
            Shape(leaf * (0.78f + i * 0.1f), -r, y, -r * 0.45f, y + h * 0.025f, 0f, y - h * 0.015f, r * 0.45f, y + h * 0.025f, r, y, 0f, top);
            if (snowy) Shape(H("EEF3F6"), -r * 0.42f, y + (top - y) * 0.56f, 0f, y + (top - y) * 0.46f, r * 0.42f, y + (top - y) * 0.56f, 0f, top);
        }
    }

    private void Poplar(float h, Color leaf)
    {
        Slab(H("6E4427"), 0f, 0f, h * 0.05f, h * 0.2f);
        Blob(leaf * 0.8f, 0f, h * 0.54f, h * 0.13f, h * 0.44f);
        Blob(leaf, -h * 0.025f, h * 0.58f, h * 0.085f, h * 0.36f);
    }

    private void Palm(float h, Color leaf)
    {
        float lean = Roll(-0.16f, 0.16f) * h, w = h * 0.028f;
        Shape(H("7D5533"), -w * 1.5f, 0f, w * 1.5f, 0f, lean * 0.4f + w, h * 0.45f, lean + w * 0.8f, h * 0.86f, lean - w * 0.8f, h * 0.86f, lean * 0.4f - w, h * 0.45f);
        for (int i = 0; i < 9; i++)
        {
            float a = Mathf.Lerp(-0.6f, Mathf.PI + 0.6f, i / 8f) + Roll(-0.1f, 0.1f), r = h * Roll(0.28f, 0.36f), x = Mathf.Cos(a) * r, y = Mathf.Sin(a) * r * 0.55f;
            Shape(leaf * (i % 2 == 0 ? 0.8f : 1.05f), lean, h * 0.85f, lean + x * 0.5f - y * 0.16f, h * 0.87f + y * 0.7f + r * 0.13f, lean + x, h * 0.80f + y * 0.6f - r * 0.1f, lean + x * 0.5f + y * 0.1f, h * 0.84f + y * 0.6f - r * 0.02f);
        }
    }

    private void Shrub(float h, Color leaf)
    {
        Blob(leaf * 0.78f, h * 0.55f, h * 0.36f, h * 0.7f, h * 0.46f, 12);
        Blob(leaf * 0.92f, -h * 0.5f, h * 0.4f, h * 0.75f, h * 0.52f, 12);
        Blob(leaf * 1.06f, 0f, h * 0.52f, h * 0.62f, h * 0.46f, 12);
    }

    private void Cactus(float h, Color green)
    {
        float w = h * 0.13f;
        Slab(green * 0.9f, 0f, 0f, w * 1.2f, h);
        Blob(green * 0.9f, 0f, h, w * 0.6f, w * 0.6f, 10);
        foreach (int s in new[] { -1, 1 })
        {
            float y = h * Roll(0.35f, 0.55f), x = s * w * 2f;
            Slab(green, x * 0.5f, y, w * 2.4f, w * 0.85f);
            Slab(green, x, y, w * 0.85f, h * 0.3f);
            Blob(green, x, y + h * 0.3f, w * 0.43f, w * 0.43f, 8);
        }
    }

    private void Rock(float h, Color stone)
    {
        float w = h * Roll(0.8f, 1.5f);
        Shape(stone * 0.8f, -w, 0f, w * 0.9f, 0f, w * 0.7f, h * 0.55f, w * 0.1f, h * 0.95f, -w * 0.6f, h * 0.7f);
        Shape(stone, -w * 0.9f, 0f, w * 0.2f, 0f, w * 0.1f, h * 0.92f, -w * 0.55f, h * 0.66f);
    }

    private void Cottage(float h)
    {
        float w = h * Roll(0.9f, 1.35f), wall = h * 0.58f;
        Color paint = Pick(H("EFE0BF"), H("D9A05B"), H("A9B7B5"), H("C98D6B"), H("E9DDC3")), roof = Pick(H("8F2A25"), H("6E4427"), H("45434C"), H("2F5F60"));
        Slab(H("6A5B52"), w * 0.28f, wall, h * 0.1f, h * 0.38f);
        Slab(paint, 0f, 0f, w, wall);
        Shape(roof, -w * 0.58f, wall, w * 0.58f, wall, w * 0.36f, h, -w * 0.36f, h);
        Slab(H("6E4427"), 0f, 0f, h * 0.13f, h * 0.27f);
        foreach (float x in new[] { -0.31f, 0.31f }) Window(x * w, h * 0.2f, h * 0.15f, h * 0.18f);
    }

    private void Window(float x, float y, float w, float h) => Slab(night && dice.Next(3) > 0 ? Lit : H("4A5B6B"), x, y, w, h);

    private void Block(float w, float h, Color wall)
    {
        Slab(wall, 0f, 0f, w, h);
        if (dice.Next(3) == 0) Slab(wall * 0.8f, Roll(-0.2f, 0.2f) * w, h, w * 0.4f, h * 0.06f + 1f);
        if (dice.Next(4) == 0) Slab(wall * 0.6f, Roll(-0.3f, 0.3f) * w, h, 0.5f, h * 0.2f);
        int across = Mathf.Max(2, Mathf.RoundToInt(w / 3.6f)), up = Mathf.Max(2, Mathf.RoundToInt(h / 4.2f));
        layer++;
        for (int i = 0; i < across; i++)
            for (int j = 0; j < up; j++)
            {
                if (night ? dice.Next(5) < 3 : dice.Next(6) == 0) continue;
                int was = layer;
                Slab(night ? Lit : wall * 0.7f, (i + 0.5f - across * 0.5f) * w / across, (j + 0.45f) * h / up, w / across * 0.46f, h / up * 0.42f);
                layer = was;
            }
    }

    private void Chimney(float h)
    {
        Shape(H("8C5A48"), -h * 0.06f, 0f, h * 0.06f, 0f, h * 0.04f, h, -h * 0.04f, h);
        Slab(H("E9DDC3"), 0f, h * 0.86f, h * 0.092f, h * 0.05f);
        for (int i = 0; i < 4; i++) Blob(H("C9C4BE") * (1f - i * 0.04f), h * (0.05f + i * 0.08f), h * (1.06f + i * 0.09f), h * (0.05f + i * 0.022f), h * (0.04f + i * 0.015f), 10);
    }

    private void Sailboat(float h)
    {
        Shape(H("7A2F36"), -h * 0.36f, h * 0.02f, h * 0.30f, h * 0.02f, h * 0.42f, h * 0.15f, -h * 0.44f, h * 0.15f);
        Slab(H("6E4427"), 0f, h * 0.12f, h * 0.02f, h * 0.88f);
        Shape(H("F2EDE2"), -h * 0.03f, h * 0.2f, -h * 0.03f, h * 0.96f, -h * 0.36f, h * 0.2f);
        Shape(Pick(H("C93F33"), H("E5A93A"), H("2F7472")), h * 0.03f, h * 0.2f, h * 0.30f, h * 0.2f, h * 0.03f, h * 0.8f);
    }

    // ------------------------------------------------------------ far layers
    /// <summary>A closed ring of land. shape gives the height for an angle; skip leaves gaps, over the sea for example.</summary>
    private void Range(float distance, float hazy, Color color, System.Func<float, float> shape, System.Func<float, bool> skip = null, Color? cap = null, float capFrom = 0f)
    {
        const int steps = 300;
        for (int i = 0; i < steps; i++)
        {
            float a = i * 2f * Mathf.PI / steps, b = (i + 1) * 2f * Mathf.PI / steps;
            if (skip != null && (skip(a) || skip(b))) continue;
            float ha = shape(a), hb = shape(b);
            Strip(a, b, distance, -14f, -14f, ha, hb, color, hazy);
            if (cap != null && Mathf.Max(ha, hb) > capFrom)
                Strip(a, b, distance - 1f, Mathf.Min(ha, capFrom + 5f * Mathf.Sin(a * 60f)), Mathf.Min(hb, capFrom + 5f * Mathf.Sin(b * 60f)), ha, hb, cap.Value, hazy);
        }
    }

    private void Strip(float a, float b, float distance, float a0, float b0, float a1, float b1, Color color, float hazy)
    {
        int n = v.Count;
        Vector3 p = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * distance, q = new Vector3(Mathf.Sin(b), 0f, Mathf.Cos(b)) * distance;
        v.Add(p + Vector3.up * a0); v.Add(q + Vector3.up * b0); v.Add(q + Vector3.up * b1); v.Add(p + Vector3.up * a1);
        for (int i = 0; i < 4; i++) { c.Add(color * (i < 2 ? 0.85f : 1.05f) * new Color(1f, 1f, 1f, 0f)); u.Add(new Vector2(hazy, 0f)); }
        t.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 });
    }

    private static float Waves(float a, float seed) => 0.5f + 0.22f * Mathf.Sin(a * 3f + seed) + 0.16f * Mathf.Sin(a * 7f + seed * 2.3f) + 0.08f * Mathf.Sin(a * 13f + seed * 4.1f);
    private static float Peaks(float a, float seed)
    {
        float x = a * 11f / Mathf.PI + seed, f = Mathf.Abs(Mathf.Repeat(x, 1f) - 0.5f) * 2f, g = Mathf.Abs(Mathf.Repeat(x * 2.63f + 0.3f, 1f) - 0.5f) * 2f;
        return Mathf.Clamp01(0.15f + 0.6f * f * (0.6f + 0.4f * Mathf.Sin(Mathf.Floor(x + 0.5f) * 5.1f)) + 0.25f * g + 0.04f * Mathf.Sin(a * 71f));
    }

    /// <summary>Stands single cards on free ground between two distances from the middle.</summary>
    private void Scatter(int count, float from, float to, float room, float hazeFrom, float hazeTo, System.Action<float> draw, float swing, float size, bool crowd = false)
    {
        float grove = Roll(0f, 6f);
        for (int i = 0; i < count; i++)
            for (int go = 0; go < 6; go++)
            {
                float a = Roll(0f, 2f * Mathf.PI), k = Mathf.Sqrt((float)dice.NextDouble()), d = Mathf.Lerp(from, to, k);
                if (crowd && Mathf.Sin(a * 5f + grove) + Mathf.Sin(a * 11f + grove * 2f) < Roll(-1.2f, 0.7f)) continue;
                float x = Mathf.Sin(a) * d, z = Mathf.Cos(a) * d;
                if (keepClear.Contains(new Vector2(x, z)) || Wet(a, d) || !Free(x, z, room)) continue;
                Card(a, d, size, Mathf.Lerp(hazeFrom, hazeTo, k), swing);
                draw(d);
                break;
            }
    }
    private Rect keepClear;

    // ------------------------------------------------------------ one painting per kind of place
    private void Paint(Kind kind, Rect map)
    {
        if (kind == Kind.Indoors) return;
        keepClear = Rect.MinMaxRect(map.xMin - 9f, map.yMin - 9f, map.xMax + 9f, map.yMax + 9f);
        float seed = Roll(0f, 20f);
        System.Func<float, bool> sea = a => Wet(a, 95f) || Wet(a, 60f);
        Color leaf = H("6A9A50"), deep = H("3F6B40");
        System.Action<float> woods = d => { float h = Roll(6f, 11f); tall = h; switch (dice.Next(5)) { case 0: case 1: RoundTree(h, Pick(leaf, H("7FA64F"), H("88A548"))); break; case 2: Poplar(h * 1.15f, leaf * 0.9f); break; default: Pine(h * 1.2f, deep * Roll(0.95f, 1.2f), false); break; } };
        System.Action<float> shrubs = d => { float h = Roll(0.9f, 2f); tall = h; Shrub(h, Pick(leaf, H("7FA64F"), H("5E8F4B"))); };

        switch (kind)
        {
            case Kind.Country: case Kind.Town: case Kind.Industry:
                Range(330f, 0.80f, H("6F87A0"), a => 22f + 58f * Peaks(a, seed), sea);
                Range(235f, 0.62f, H("6E9478"), a => 16f + 34f * Waves(a, seed + 1f), sea);
                if (kind == Kind.Industry) { Skyline(200f, 46, 12f, 46f, 0.52f, sea); for (int i = 0; i < 7; i++) { float a = Roll(0f, 6.28f), h = Roll(34f, 48f); if (sea(a)) continue; Card(a, 178f, h, 0.45f, 0f, 3f); Chimney(h); } }
                Treeline(168f, 130, 14f, 22f, 0.42f, deep, leaf * 0.8f, sea);
                if (kind == Kind.Town) Scatter(46, 62f, 118f, 5f, 0.06f, 0.28f, d => { float h = Roll(6.5f, 9.5f); tall = h; Cottage(h); }, 0f, 9f, true);
                Scatter(kind == Kind.Industry ? 120 : 210, 46f, 122f, 2f, 0.02f, 0.28f, woods, 0.10f, 10f, true);
                Scatter(150, 44f, 112f, 1f, 0.02f, 0.22f, shrubs, 0.02f, 2f);
                break;
            case Kind.City:
                Range(330f, 0.82f, H("73839A"), a => 18f + 40f * Waves(a, seed), sea);
                Skyline(235f, 70, 38f, 92f, 0.62f, sea);
                Skyline(172f, 70, 24f, 62f, 0.42f, sea);
                Skyline(130f, 60, 12f, 34f, 0.24f, sea);
                Scatter(110, 48f, 120f, 2f, 0.02f, 0.2f, d => { float h = Roll(5f, 8.5f); tall = h; RoundTree(h, Pick(leaf, H("7FA64F"))); }, 0.08f, 8f);
                Scatter(70, 44f, 100f, 1f, 0.02f, 0.16f, shrubs, 0.02f, 2f);
                break;
            case Kind.Desert:
                Range(330f, 0.72f, H("9C6A62"), a => 14f + 46f * Mesa(a, seed), null);
                Range(230f, 0.50f, H("B5694A"), a => 8f + 36f * Mesa(a, seed + 3f), null);
                Range(165f, 0.30f, H("C98A55"), a => 4f + 12f * Waves(a, seed), null);
                Scatter(110, 46f, 125f, 1.5f, 0.02f, 0.26f, d => { float h = Roll(3f, 6.5f); tall = h; Cactus(h, H("5E8F4B") * Roll(0.85f, 1.05f)); }, 0f, 5f);
                Scatter(120, 44f, 130f, 1.5f, 0.02f, 0.26f, d => { float h = Roll(0.8f, 3.4f); tall = h; if (dice.Next(3) == 0) Shrub(h * 0.6f, H("9A8B45")); else Rock(h, H("B0714C")); }, 0f, 3f);
                break;
            case Kind.Snow:
                Range(330f, 0.66f, H("7F93AB"), a => 30f + 80f * Peaks(a, seed), null, H("F2F6F8"), 52f);
                Range(235f, 0.46f, H("8FA3B5"), a => 18f + 50f * Peaks(a, seed + 4f), null, H("F4F7F8"), 34f);
                Range(170f, 0.26f, H("DDE6EB"), a => 6f + 16f * Waves(a, seed), null);
                Scatter(200, 46f, 124f, 2f, 0.02f, 0.28f, d => { float h = Roll(7f, 13f); tall = h; Pine(h, H("4C7464"), true); }, 0.06f, 11f, true);
                Scatter(60, 44f, 120f, 1f, 0.02f, 0.26f, d => { float h = Roll(0.8f, 2.4f); tall = h; Rock(h, H("DCE4E9")); }, 0f, 2f);
                break;
            case Kind.Jungle:
                Range(330f, 0.74f, H("55808A"), a => 34f + 70f * Peaks(a, seed));
                Range(230f, 0.52f, H("4C8060"), a => 26f + 40f * Waves(a, seed));
                Treeline(160f, 150, 20f, 32f, 0.32f, H("2F5F38"), H("4B7F3F"), sea);
                Scatter(170, 44f, 122f, 2f, 0.02f, 0.24f, d => { float h = Roll(8f, 15f); tall = h; if (dice.Next(2) == 0) Palm(h, H("4F8A3E")); else RoundTree(h, H("3F7A3C")); }, 0.12f, 13f);
                Scatter(190, 42f, 112f, 1f, 0.02f, 0.2f, d => { float h = Roll(1.2f, 3.2f); tall = h; Shrub(h, Pick(H("3F7A3C"), H("5E9A44"), H("2F5F38"))); }, 0.04f, 3f);
                break;
            case Kind.Tropical:
                Range(330f, 0.76f, H("6FA0A8"), a => 8f + 30f * Waves(a, seed), sea);
                Range(235f, 0.55f, H("6FA878"), a => 6f + 24f * Waves(a, seed + 2f), sea);
                Range(250f, 0.62f, H("6FA878"), a => -10f + 44f * Mathf.Max(0f, Waves(a, seed + 6f) - 0.52f) * 2f, a => !sea(a));
                Scatter(120, 46f, 122f, 2f, 0.02f, 0.28f, d => { float h = Roll(7f, 12f); tall = h; if (dice.Next(4) == 0) RoundTree(h * 0.8f, H("7FA64F")); else Palm(h, H("5E9A44")); }, 0.12f, 11f);
                Scatter(110, 44f, 112f, 1f, 0.02f, 0.22f, shrubs, 0.03f, 2f);
                break;
            case Kind.Sea:
                Range(340f, 0.74f, H("6F8FA0"), a => -10f + 52f * Mathf.Max(0f, Waves(a, seed) - 0.42f) * 2f);
                Range(240f, 0.52f, H("5F8A78"), a => -9f + 40f * Mathf.Max(0f, Waves(a * 1f, seed + 5f) - 0.55f) * 2f);
                for (int i = 0; i < 14; i++) { float a = Roll(0f, 6.28f), d = Roll(95f, 180f), h = Roll(8f, 13f); if (Ashore(a) || !Free(Mathf.Sin(a) * d, Mathf.Cos(a) * d, 3f)) continue; Card(a, d, h, d / 420f, 0.05f, SeaDepth()); Sailboat(h); }
                break;
            case Kind.Moon:
                Range(330f, 0.10f, H("6E7078"), a => 8f + 44f * Peaks(a, seed));
                Range(230f, 0.05f, H("8C8E94"), a => 4f + 24f * Waves(a, seed) + 4f * Peaks(a, seed));
                Range(150f, 0f, H("A9AAAD"), a => 1f + 9f * Waves(a, seed + 2f));
                Scatter(130, 44f, 130f, 1.5f, 0f, 0.02f, d => { float h = Roll(0.7f, 4f); tall = h; Rock(h, H("B9BABD")); }, 0f, 3f);
                break;
            case Kind.Deep:
                Range(330f, 0.80f, H("2F5F7A"), a => 26f + 60f * Peaks(a, seed));
                Range(230f, 0.55f, H("2A5568"), a => 14f + 36f * Waves(a, seed + 2f));
                Range(150f, 0.25f, H("2C5A5E"), a => 4f + 16f * Waves(a, seed + 5f));
                Scatter(130, 44f, 125f, 1.5f, 0.05f, 0.4f, d => { float h = Roll(1f, 6f); tall = h; Rock(h, Pick(H("3F6A70"), H("6A5570"), H("4A7A74"))); }, 0f, 4f);
                break;
            case Kind.Sky:
                // Only the highest mountain tops reach up here.
                Range(335f, 0.80f, H("8FA6BC"), a => -30f + 66f * Peaks(a, seed), null, H("F4F7F8"), 14f);
                Range(245f, 0.60f, H("7F96AC"), a => -36f + 58f * Peaks(a, seed + 4f), null, H("F4F7F8"), 8f);
                break;
            case Kind.Volcano:
                Range(330f, 0.62f, H("5A3B46"), a => 30f + 90f * Peaks(a, seed));
                Range(230f, 0.38f, H("4A3038"), a => 20f + 56f * Peaks(a, seed + 3f), null, new Color(1f, 0.45f, 0.2f, 0f), 62f);
                Range(160f, 0.18f, H("3A2A30"), a => 10f + 26f * Peaks(a, seed + 7f));
                Scatter(120, 46f, 125f, 1.5f, 0.02f, 0.18f, d => { float h = Roll(1f, 6f); tall = h; Rock(h, H("4C3A3E")); }, 0f, 4f);
                break;
        }
        // Boats wherever a map has open water.
        if (kind != Kind.Sea && kind != Kind.Deep && kind != Kind.Sky)
            for (int i = 0; i < 10; i++) { float a = Roll(0f, 6.28f), d = Roll(85f, 115f), h = Roll(7f, 11f); if (!Wet(a, d) || !Wet(a, 118f)) continue; Card(a, d, h, 0.2f, 0.05f); Sailboat(h); }
    }

    private static float Mesa(float a, float seed)
    {
        float n = Waves(a * 1.7f, seed);
        return n > 0.62f ? 0.95f : n > 0.5f ? 0.62f : n > 0.44f ? 0.3f : 0.08f + n * 0.2f;
    }

    private void Treeline(float distance, int count, float low, float high, float hazy, Color dark, Color light, System.Func<float, bool> skip)
    {
        Range(distance + 2f, hazy, dark * 0.95f, a => low * 0.55f + 2f * Mathf.Sin(a * 40f), skip);
        for (int i = 0; i < count; i++)
        {
            float a = (i + Roll(-0.3f, 0.3f)) * 2f * Mathf.PI / count, h = Roll(low, high);
            if (skip != null && skip(a)) continue;
            Card(a, distance + Roll(-5f, 1f), h, hazy + Roll(-0.05f, 0.05f), 0f, 1f);
            if (dice.Next(2) == 0) Pine(h, dark, false); else RoundTree(h * 0.92f, light);
        }
    }

    private void Skyline(float distance, int count, float low, float high, float hazy, System.Func<float, bool> skip)
    {
        for (int i = 0; i < count; i++)
        {
            float a = (i + Roll(-0.35f, 0.35f)) * 2f * Mathf.PI / count, h = Roll(low, high), w = 2f * Mathf.PI * distance / count * Roll(0.7f, 1.15f);
            if (skip != null && skip(a)) continue;
            float d = distance + Roll(-7f, 7f);
            if (!Free(Mathf.Sin(a) * d, Mathf.Cos(a) * d, w * 0.5f)) continue;
            Card(a, d, h, hazy + Roll(-0.04f, 0.04f), 0f, 2f);
            Block(w, h, Pick(H("8E6A5E"), H("6E7684"), H("A08872"), H("5C6472"), H("9A9084"), H("7E5A56")) * Roll(0.85f, 1.05f));
        }
    }
}
