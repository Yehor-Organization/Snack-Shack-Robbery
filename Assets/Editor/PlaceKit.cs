using System.Collections.Generic;
using System.Linq;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Building blocks for the mission scenes: walls with real windows, floors, roofs, shelves and props.</summary>
public partial class PlaceKit
{
    // Same order as PALETTE in ArtSource/Blender/characters.py
    private static readonly string[] Palette = { "ink", "black", "charcoal", "grey", "steel", "white", "shirt_blue", "navy", "navy_dark", "gold", "brass", "red", "mustard", "leaf", "teal", "cream", "tan", "brown", "leather", "denim", "olive", "maroon", "orange", "skin1", "skin2", "skin3", "skin4", "mouth", "lip1", "lip2", "lip3", "lip4", "hair_dark", "hair_brown", "hair_blond", "hair_grey", "hair_ginger", "leaf_dark", "red_dark", "c_skin", "c_lip", "c_hair", "c_top", "c_trim", "c_legs", "c_legs_dark", "c_shoes", "c_accent", "wall", "tile_a", "tile_b", "card", "card_dark", "glass", "eye", "iris_brown", "iris_blue", "iris_green", "grass", "straw", "wood", "wood_dark", "soil" };
    private const float Chunk = 12f;

    public struct Gap { public float From, To, Bottom, Top; public bool Glass; }
    public static Gap Door(float from, float to, float top = 2.6f) => new Gap { From = from, To = to, Top = top };
    public static Gap Window(float from, float to, float bottom = 0.5f, float top = 2.8f) => new Gap { From = from, To = to, Bottom = bottom, Top = top, Glass = true };

    public class Part { public List<Vector3> V = new List<Vector3>(); public List<Vector2> U = new List<Vector2>(); public List<int> T = new List<int>(); }

    private readonly Dictionary<string, Part> parts = new Dictionary<string, Part>();
    private readonly string name;
    public readonly Transform Root;
    private readonly Transform blockers;
    public Material GlassMaterial, SolidMaterial;

    public PlaceKit(string name)
    {
        this.name = name;
        Root = new GameObject("Location").transform;
        blockers = new GameObject("Colliders").transform;
        blockers.SetParent(Root);
    }

    // ------------------------------------------------------------ shapes
    private Part At(Vector3 p, bool glass)
    {
        string key = (glass ? "Glass " : "Solid ") + Mathf.FloorToInt(p.x / Chunk) + " " + Mathf.FloorToInt(p.z / Chunk);
        if (!parts.TryGetValue(key, out Part part)) parts[key] = part = new Part();
        return part;
    }

    public static Vector2 Swatch(string color)
    {
        int i = System.Array.IndexOf(Palette, color);
        if (i < 0) throw new System.Exception("No colour called " + color);
        return new Vector2((i % 8 + 0.5f) / 8f, (i / 8 + 0.5f) / 8f);
    }

    /// <summary>A flat face. Corners go clockwise as seen from the front.</summary>
    public void Face(string color, params Vector3[] corners)
    {
        Part part = At(corners.Aggregate(Vector3.zero, (a, b) => a + b) / corners.Length, color == null);
        int first = part.V.Count;
        foreach (Vector3 c in corners) { part.V.Add(c); part.U.Add(color == null ? Vector2.zero : Swatch(color)); }
        for (int i = 2; i < corners.Length; i++) { part.T.Add(first); part.T.Add(first + i - 1); part.T.Add(first + i); }
        if (color != null) Remember(part, first, corners, Swatch(color));
    }

    /// <summary>color null makes it glass.</summary>
    public void Box(Vector3 center, Vector3 size, string color, Quaternion? turn = null, bool solid = false)
    {
        Quaternion q = turn ?? Quaternion.identity;
        Vector3 x = q * Vector3.right * size.x * 0.5f, y = q * Vector3.up * size.y * 0.5f, z = q * Vector3.forward * size.z * 0.5f;
        void Side(Vector3 n, Vector3 u, Vector3 r) => Face(color, center + n - r - u, center + n - r + u, center + n + r + u, center + n + r - u);
        Side(z, y, -x); Side(-z, y, x); Side(x, y, z); Side(-x, y, -z); Side(y, z, x); Side(-y, -z, x);
        if (solid) Collider(center, size, q);
    }

    public BoxCollider Collider(Vector3 center, Vector3 size, Quaternion turn, int layer = 0)
    {
        var made = new GameObject("Block") { layer = layer };
        made.transform.SetParent(blockers);
        made.transform.SetPositionAndRotation(center, turn);
        var box = made.AddComponent<BoxCollider>();
        box.size = size;
        return box;
    }

    private readonly List<Rect> bare = new List<Rect>(), treeless = new List<Rect>();
    private readonly List<Vector3> bareRound = new List<Vector3>();
    private readonly List<Vector4> hills = new List<Vector4>();
    private readonly List<Rect> wet = new List<Rect>(), roads = new List<Rect>();

    // What the backdrop has to know about the ground outside.
    public IEnumerable<Part> Solids() => parts.Where(p => p.Key.StartsWith("Solid") && !p.Key.StartsWith("Solid Hill")).Select(p => p.Value);
    public bool IsWet(float x, float z) => wet.Any(w => w.Contains(new Vector2(x, z)));
    public bool IsBare(float x, float z, float room) => bare.Concat(roads).Any(b => x > b.xMin - room && x < b.xMax + room && z > b.yMin - room && z < b.yMax + room) || bareRound.Any(b => new Vector2(x - b.x, z - b.y).magnitude < b.z + room);
    public float HillHeight(float x, float z)
    {
        float high = 0f;
        foreach (Vector4 h in hills)
        {
            float a = Mathf.Atan2(z - h.y, x - h.x), k = 1f + 0.12f * Mathf.Sin(a * 3f + h.x), t = new Vector2(x - h.x, z - h.y).magnitude / (h.z * k);
            if (t < 1f) high = Mathf.Max(high, h.w * 0.5f * (1f + Mathf.Cos(Mathf.PI * t)) - 0.2f);
        }
        return high;
    }

    /// <summary>Grass blades grow in this box, except on roads, floors and paths.</summary>
    public void Lawn(float x0, float z0, float x1, float z1, float height = 0.24f, string light = "grass", string dark = "leaf")
    {
        var field = new GameObject("Lawn").AddComponent<GrassField>();
        field.transform.SetParent(Root);
        field.Lawn = Rect.MinMaxRect(x0, z0, x1, z1);
        field.Height = height;
        field.LightBlade = Swatch(light);
        field.DarkBlade = Swatch(dark);
        field.Material = StoreDressing.World("Grass", 2.0f, 0.010f, 0.24f, 1f);
        lawns.Add(field);
    }
    private readonly List<GrassField> lawns = new List<GrassField>();

    /// <summary>Call before Forest: no trees will stand here, for example where a house is.</summary>
    public void NoTrees(float x0, float z0, float x1, float z1) => treeless.Add(Rect.MinMaxRect(x0, z0, x1, z1));
    public void NoGrass(float x0, float z0, float x1, float z1) => bare.Add(Rect.MinMaxRect(x0, z0, x1, z1));

    /// <summary>A flat round patch: a clearing, a pond, a beach.</summary>
    public void Disc(float x, float z, float radiusX, float radiusZ, string color, float y, float wobble = 0.05f)
    {
        const int n = 40;
        Vector3 At(int i)
        {
            float a = i * 2f * Mathf.PI / n, k = 1f + wobble * Mathf.Sin(a * 3f + x) + wobble * 0.6f * Mathf.Sin(a * 7f + z);
            return new Vector3(x + Mathf.Cos(a) * radiusX * k, y, z + Mathf.Sin(a) * radiusZ * k);
        }
        for (int i = 0; i < n; i++) Face(color, new Vector3(x, y, z), At(i + 1), At(i));
        if (color == "teal") wet.Add(Rect.MinMaxRect(x - radiusX * 0.8f, z - radiusZ * 0.8f, x + radiusX * 0.8f, z + radiusZ * 0.8f));
        if (Mathf.Abs(radiusX - radiusZ) < 0.5f) bareRound.Add(new Vector3(x, z, radiusX * (1f + wobble)));
        else bare.Add(Rect.MinMaxRect(x - radiusX, z - radiusZ, x + radiusX, z + radiusZ));
    }

    /// <summary>A path of overlapping patches through the given points.</summary>
    public void Path(string color, float width, params Vector2[] points)
    {
        for (int i = 0; i + 1 < points.Length; i++)
        {
            Vector2 d = (points[i + 1] - points[i]).normalized, n = new Vector2(-d.y, d.x) * width * 0.5f, a = points[i], b = points[i + 1];
            float y = 0.014f + i * 0.0006f;
            Face(color, new Vector3(a.x + n.x, y, a.y + n.y), new Vector3(b.x + n.x, y, b.y + n.y), new Vector3(b.x - n.x, y, b.y - n.y), new Vector3(a.x - n.x, y, a.y - n.y));
            int steps = Mathf.CeilToInt((b - a).magnitude / (width * 0.5f));
            for (int k = 0; k <= steps; k++) { Vector2 p = Vector2.Lerp(a, b, k / (float)steps); bareRound.Add(new Vector3(p.x, p.y, width * 0.5f)); }
            const int sides = 14;
            for (int k = 0; k < sides; k++)
            {
                float t = k * 2f * Mathf.PI / sides, u = (k + 1) * 2f * Mathf.PI / sides, w = width * 0.5f;
                Face(color, new Vector3(b.x, y - 0.0003f, b.y), new Vector3(b.x + Mathf.Cos(u) * w, y - 0.0003f, b.y + Mathf.Sin(u) * w), new Vector3(b.x + Mathf.Cos(t) * w, y - 0.0003f, b.y + Mathf.Sin(t) * w));
            }
        }
    }

    /// <summary>Water you can see but not walk into.</summary>
    public void Water(float x0, float z0, float x1, float z1, float y = 0.03f)
    {
        Ground(x0, z0, x1, z1, "teal", y);
        wet.Add(Rect.MinMaxRect(x0, z0, x1, z1));
        Collider(new Vector3((x0 + x1) / 2, 1f, (z0 + z1) / 2), new Vector3(x1 - x0, 4f, z1 - z0), Quaternion.identity, 2);
    }

    /// <summary>A plain block of a building in the background, with rows of windows. Some are lit at night.</summary>
    public void Tower(float x, float z, float sizeX, float sizeZ, float height, string wall, string roof, bool night)
    {
        Box(new Vector3(x, height / 2, z), new Vector3(sizeX, height, sizeZ), wall, null, true);
        Box(new Vector3(x, height + 0.2f, z), new Vector3(sizeX + 0.5f, 0.4f, sizeZ + 0.5f), roof);
        int seed = Mathf.Abs(Mathf.RoundToInt(x * 3f + z * 5f));
        // Things on the roof
        Box(new Vector3(x - sizeX * 0.22f, height + 1.25f, z + sizeZ * 0.12f), new Vector3(2.2f, 1.7f, 2.4f), wall);
        Box(new Vector3(x - sizeX * 0.22f, height + 2.16f, z + sizeZ * 0.12f), new Vector3(2.5f, 0.14f, 2.7f), roof);
        for (int i = 0; i < 2; i++) Box(new Vector3(x + sizeX * 0.12f + i * 1.7f, height + 0.8f, z - sizeZ * 0.15f), new Vector3(1.1f, 0.8f, 1.1f), "steel");
        Dress(x, z, sizeX, sizeZ, height, wall, seed, night);
    }

    /// <summary>Windows, doors, shop fronts and drainpipes on all four sides of a plain block.</summary>
    public void Dress(float x, float z, float sizeX, float sizeZ, float height, string wall, int seed, bool night)
    {
        string[] awnings = { "red", "teal", "mustard", "leaf", "navy", "maroon" }, doors = { "red_dark", "teal", "leaf_dark", "wood_dark", "navy" };
        bool pale = wall == "white" || wall == "cream" || wall == "wall" || wall == "tile_b";
        string trim = pale ? "tan" : "cream", foot = wall == "charcoal" || wall == "ink" ? "steel" : "charcoal";
        // Up on the roofs there is no street, so no front doors either.
        bool street = name != "ArcadeHall";
        if (street) Box(new Vector3(x, 0.26f, z), new Vector3(sizeX + 0.16f, 0.52f, sizeZ + 0.16f), foot);
        int floors = Mathf.Max(1, Mathf.FloorToInt((height - 0.8f) / 3f));
        if (floors > 1 && street) Box(new Vector3(x, 3.72f, z), new Vector3(sizeX + 0.18f, 0.16f, sizeZ + 0.18f), trim);
        for (int side = 0; side < 4; side++)
        {
            Quaternion turn = Quaternion.Euler(0f, side * 90f, 0f);
            float length = side % 2 == 0 ? sizeX : sizeZ, deep = (side % 2 == 0 ? sizeZ : sizeX) * 0.5f;
            Vector3 P(float along, float up, float off) => new Vector3(x, up, z) + turn * new Vector3(along, 0f, deep + off);
            void Bit(float along, float up, float off, float w, float h, float d, string color) => Box(P(along, up, off), new Vector3(w, h, d), color, turn);
            // Flat pane: far cheaper than a box, and there are hundreds.
            void Pane(float along, float up, float w, float h, string color)
            {
                Vector3 c = P(along, up, 0.05f), r = turn * Vector3.left * w * 0.5f, t = Vector3.up * h * 0.5f;
                Face(color, c - r - t, c - r + t, c + r + t, c + r - t);
            }
            int n = Mathf.Max(1, Mathf.FloorToInt((length - 0.8f) / 2.2f));
            bool shop = street && floors > 1 && (seed + side) % 3 == 0;
            for (int f = 0; f < floors; f++)
                for (int i = 0; i < n; i++)
                {
                    float o = (i - (n - 1) * 0.5f) * 2.2f, y = 2.2f + f * 3f;
                    if (f > 0) y += 0.2f;
                    bool lit = night && (i * 7 + f * 5 + side * 3 + seed) % 3 == 0;
                    string glass = lit ? "mustard" : "navy";
                    if (f == 0 && street && i == n / 2)
                    {
                        Bit(o, 1.32f, 0.03f, 1.36f, 2.64f, 0.10f, trim);
                        Bit(o, 1.24f, 0.07f, 1.06f, 2.36f, 0.08f, doors[(seed + side) % doors.Length]);
                        Bit(o, 1.75f, 0.10f, 0.62f, 0.86f, 0.05f, glass);
                        Bit(o + 0.40f, 1.12f, 0.13f, 0.07f, 0.16f, 0.07f, "brass");
                        Bit(o, 0.09f, 0.45f, 1.7f, 0.18f, 0.9f, "steel");
                        Bit(o, 2.86f, 0.42f, 1.8f, 0.10f, 0.9f, foot);
                        continue;
                    }
                    if (f == 0 && shop)
                    {
                        Bit(o, 1.66f, 0.01f, 2.0f, 2.1f, 0.06f, trim);
                        Pane(o, 1.66f, 1.82f, 1.92f, glass);
                        Bit(o, 1.66f, 0.05f, 0.06f, 1.92f, 0.04f, trim);
                        Box(P(o, 2.92f, 0.52f), new Vector3(2.1f, 0.09f, 1.15f), awnings[(seed + i) % awnings.Length], turn * Quaternion.Euler(18f, 0f, 0f));
                        continue;
                    }
                    Bit(o, y, 0.01f, 1.4f, 1.7f, 0.06f, trim);
                    Pane(o, y, 1.2f, 1.5f, glass);
                    Bit(o, y, 0.05f, 0.06f, 1.5f, 0.04f, trim);
                    Bit(o, y + 0.18f, 0.05f, 1.2f, 0.05f, 0.03f, trim);
                    Bit(o, y - 0.90f, 0.08f, 1.6f, 0.10f, 0.22f, trim);
                    if ((i * 5 + f * 3 + side + seed) % 9 == 0) { Bit(o, y - 0.72f, 0.20f, 1.2f, 0.24f, 0.28f, "wood"); Bit(o, y - 0.54f, 0.20f, 1.1f, 0.20f, 0.24f, "leaf"); }
                }
            Bit(-length * 0.5f + 0.22f, height * 0.5f, 0.08f, 0.13f, height, 0.13f, foot);
        }
    }

    public void Ground(float x0, float z0, float x1, float z1, string color, float y = 0f)
    {
        if (y > 0.001f) NoGrass(x0, z0, x1, z1);
        for (float x = x0; x < x1 - 0.01f; x += Chunk)
            for (float z = z0; z < z1 - 0.01f; z += Chunk)
            {
                float a = Mathf.Min(x + Chunk, x1), b = Mathf.Min(z + Chunk, z1);
                Face(color, new Vector3(x, y, z), new Vector3(x, y, b), new Vector3(a, y, b), new Vector3(a, y, z));
            }
    }

    public void Tiles(float x0, float z0, float x1, float z1, float size, string a, string b, float y = 0.02f)
    {
        NoGrass(x0, z0, x1, z1);
        for (int i = 0; x0 + i * size < x1 - 0.01f; i++)
            for (int j = 0; z0 + j * size < z1 - 0.01f; j++)
            {
                float x = x0 + i * size, z = z0 + j * size, x2 = Mathf.Min(x0 + (i + 1) * size, x1), z2 = Mathf.Min(z0 + (j + 1) * size, z1);
                Face((i + j) % 2 == 0 ? a : b, new Vector3(x, y, z), new Vector3(x, y, z2), new Vector3(x2, y, z2), new Vector3(x2, y, z));
            }
    }

    /// <summary>The floor everybody walks on, and walls nobody can see at the edge of the map.</summary>
    public void Bounds(float x0, float z0, float x1, float z1)
    {
        Vector3 mid = new Vector3((x0 + x1) / 2, 0f, (z0 + z1) / 2);
        Collider(mid + Vector3.down * 0.25f, new Vector3(x1 - x0 + 60f, 0.5f, z1 - z0 + 60f), Quaternion.identity).name = "Floor";
        foreach (int s in new[] { -1, 1 })
        {
            Collider(mid + new Vector3(s * (x1 - x0 + 1f) / 2, 4f, 0f), new Vector3(1f, 8f, z1 - z0 + 2f), Quaternion.identity, 2).name = "Edge";
            Collider(mid + new Vector3(0f, 4f, s * (z1 - z0 + 1f) / 2), new Vector3(x1 - x0 + 2f, 8f, 1f), Quaternion.identity, 2).name = "Edge";
        }
    }

    public void Road(float x0, float x1, float z, float width = 7f)
    {
        Ground(x0, z - width / 2, x1, z + width / 2, "charcoal", 0.02f);
        roads.Add(Rect.MinMaxRect(x0, z - width / 2, x1, z + width / 2));
        for (float x = x0; x < x1; x += 4f) Ground(x, z - 0.08f, x + 2f, z + 0.08f, "cream", 0.03f);
        foreach (int s in new[] { -1, 1 }) Ground(x0, z + s * (width / 2 - 0.3f) - 0.05f, x1, z + s * (width / 2 - 0.3f) + 0.05f, "cream", 0.03f);
    }

    public void Hill(float x, float z, float radius, float height, string color)
    {
        const int sides = 28, rings = 8;
        hills.Add(new Vector4(x, z, radius, height));
        System.Func<int, int, Vector3> at = (r, i) =>
        {
            float t = r / (float)rings, a = i * 2f * Mathf.PI / sides, k = 1f + 0.12f * Mathf.Sin(i * 6f * Mathf.PI / sides + x);
            return new Vector3(x + Mathf.Cos(a) * radius * t * k, height * 0.5f * (1f + Mathf.Cos(Mathf.PI * t)) - 0.2f, z + Mathf.Sin(a) * radius * t * k);
        };
        // Shared corners, so the slope is shaded smoothly.
        var part = parts["Solid Hill " + parts.Count] = new Part();
        for (int r = 0; r <= rings; r++)
            for (int i = 0; i < sides; i++) { part.V.Add(at(r, i)); part.U.Add(Swatch(color)); }
        for (int r = 0; r < rings; r++)
            for (int i = 0; i < sides; i++)
            {
                int a = r * sides + i, b = r * sides + (i + 1) % sides, c = b + sides, d = a + sides;
                if (r > 0) part.T.AddRange(new[] { a, b, c });
                part.T.AddRange(new[] { a, c, d });
            }
    }

    // ------------------------------------------------------------ buildings
    /// <summary>A wall from a to b with the inside of the building on its left.</summary>
    public void Wall(float ax, float az, float bx, float bz, float height, string outside, string inside, bool skirting, params Gap[] gaps)
    {
        Vector3 a = new Vector3(ax, 0f, az), along = new Vector3(bx - ax, 0f, bz - az);
        float length = along.magnitude;
        along /= length;
        Vector3 inward = new Vector3(-along.z, 0f, along.x);
        Quaternion turn = Quaternion.LookRotation(inward);

        void Slab(float u0, float u1, float y0, float y1, float depth, float thick, string color)
        {
            if (u1 - u0 > 0.01f && y1 - y0 > 0.01f)
                Box(a + along * (u0 + u1) / 2 + Vector3.up * (y0 + y1) / 2 + inward * depth, new Vector3(u1 - u0, y1 - y0, thick), color, turn);
        }
        void Piece(float u0, float u1, float y0, float y1)
        {
            if (u1 - u0 < 0.01f || y1 - y0 < 0.01f) return;
            Slab(u0, u1, y0, y1, -0.06f, 0.12f, outside);
            Slab(u0, u1, y0, y1, 0.06f, 0.12f, inside);
            if (y0 < 0.01f)
            {
                Slab(u0, u1, 0f, Mathf.Min(0.28f, y1), -0.14f, 0.05f, "charcoal");
                if (skirting)
                {
                    Slab(u0, u1, 0f, Mathf.Min(1.05f, y1), 0.135f, 0.03f, "teal");
                    Slab(u0, u1, 0f, Mathf.Min(0.16f, y1), 0.15f, 0.05f, "charcoal");
                    if (y1 > 1.1f) Slab(u0, u1, 1.05f, 1.13f, 0.15f, 0.05f, "mustard");
                }
            }
            Collider(a + along * (u0 + u1) / 2 + Vector3.up * (y0 + y1) / 2, new Vector3(u1 - u0, y1 - y0, 0.26f), turn);
        }

        float at = -0.12f;
        foreach (Gap gap in gaps.OrderBy(g => g.From))
        {
            Piece(at, gap.From, 0f, height);
            RememberWall(a, along, inward, at, gap.From, height, outside, inside);
            Piece(gap.From, gap.To, 0f, gap.Bottom);
            Piece(gap.From, gap.To, gap.Top, height);
            at = gap.To;

            const float f = 0.09f;
            string frame = gap.Glass ? "white" : "mustard";
            Slab(gap.From, gap.From + f, gap.Bottom, gap.Top, 0f, 0.32f, frame);
            Slab(gap.To - f, gap.To, gap.Bottom, gap.Top, 0f, 0.32f, frame);
            Slab(gap.From, gap.To, gap.Top - f, gap.Top, 0f, 0.32f, frame);
            if (!gap.Glass) continue;

            Slab(gap.From - 0.06f, gap.To + 0.06f, gap.Bottom - 0.02f, gap.Bottom + 0.06f, 0f, 0.42f, frame);
            // Its rim goes a little into the frame, so the two never share a plane.
            Slab(gap.From + f - 0.015f, gap.To - f + 0.015f, gap.Bottom + 0.04f, gap.Top - f + 0.015f, 0f, 0.02f, null);
            int panes = Mathf.Max(1, Mathf.RoundToInt((gap.To - gap.From) / 1.9f));
            for (int i = 1; i < panes; i++)
            {
                float u = Mathf.Lerp(gap.From, gap.To, i / (float)panes);
                Slab(u - 0.03f, u + 0.03f, gap.Bottom, gap.Top, 0f, 0.12f, frame);
            }
            // Solid, but on the layer that sight and pointing ignore, so everybody sees through it.
            Collider(a + along * (gap.From + gap.To) / 2 + Vector3.up * (gap.Bottom + gap.Top) / 2, new Vector3(gap.To - gap.From, gap.Top - gap.Bottom, 0.1f), turn, 2);
        }
        Piece(at, length + 0.12f, 0f, height);
        RememberWall(a, along, inward, at, length + 0.12f, height, outside, inside);
        Slab(-0.2f, length + 0.2f, height, height + 0.14f, 0f, 0.42f, "charcoal");
    }

    public void Slab(float x0, float z0, float x1, float z1, float y, float thick, string color) =>
        Box(new Vector3((x0 + x1) / 2, y + thick / 2, (z0 + z1) / 2), new Vector3(x1 - x0, thick, z1 - z0), color, null, true);

    /// <summary>A pitched roof with its ridge along Z, and the triangles that close its ends.</summary>
    public void Gable(float x0, float z0, float x1, float z1, float y, float rise, string roof, string ends)
    {
        float mid = (x0 + x1) / 2, half = (x1 - x0) / 2, slope = Mathf.Atan2(rise, half) * Mathf.Rad2Deg, run = Mathf.Sqrt(half * half + rise * rise) + 0.7f;
        foreach (int s in new[] { -1, 1 })
        {
            Quaternion turn = Quaternion.Euler(0f, 0f, -s * slope);
            Vector3 down = turn * Vector3.right * s;
            Vector3 center = new Vector3(mid, y + rise + 0.1f, (z0 + z1) / 2) + down * run * 0.5f;
            Box(center, new Vector3(run, 0.16f, z1 - z0 + 1.2f), roof, turn, true);
            for (float z = z0; z <= z1; z += 1.6f) Box(center + turn * Vector3.up * 0.10f + Vector3.forward * (z - (z0 + z1) / 2), new Vector3(run, 0.05f, 0.09f), "red_dark", turn);
        }
        foreach (float z in new[] { z0 - 0.12f, z0 + 0.12f, z1 - 0.12f, z1 + 0.12f })
        {
            Vector3 l = new Vector3(x0, y, z), t = new Vector3(mid, y + rise, z), r = new Vector3(x1, y, z);
            Face(ends, l, t, r);
            Face(ends, r, t, l);
        }
    }

    // ------------------------------------------------------------ props
    public GameObject Put(string model, float x, float z, float turn = 0f, float y = 0f, bool solid = true, float scale = 1f, Transform parent = null)
    {
        GameObject made = StoreDressing.Place(model, parent != null ? parent : Root, new Vector3(x, y, z), turn);
        made.transform.localScale *= scale;
        Enliven(made, model, y);
        if (!solid || IsSmallAnimal(model)) return made;
        BoxCollider box = Fit(made);
        // Nobody strolls over tables, benches and crates.
        if (y < 0.5f && box.size.y * made.transform.localScale.y < 1.6f)
            KeepOut(made.transform, new Vector3(box.center.x, 1f, box.center.z), new Vector3(box.size.x + 0.3f, 2.4f, box.size.z + 0.3f));
        return made;
    }

    public static BoxCollider Fit(GameObject made)
    {
        Bounds b = Local(made);
        var box = made.AddComponent<BoxCollider>();
        box.center = b.center;
        box.size = b.size;
        return box;
    }

    public static Bounds Local(GameObject made)
    {
        MeshFilter filter = made.GetComponentsInChildren<MeshFilter>().First();
        Bounds mesh = filter.sharedMesh.bounds, all = new Bounds();
        for (int i = 0; i < 8; i++)
        {
            Vector3 corner = mesh.center + Vector3.Scale(mesh.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1));
            corner = made.transform.InverseTransformPoint(filter.transform.TransformPoint(corner));
            if (i == 0) all = new Bounds(corner, Vector3.zero); else all.Encapsulate(corner);
        }
        return all;
    }

    /// <summary>A tree only stops people at its trunk.</summary>
    public void Tree(string model, float x, float z, float scale = 1f)
    {
        if (treeless.Any(r => r.Contains(new Vector2(x, z)))) return;
        if (roads.Any(road => x > road.xMin && x < road.xMax && z > road.yMin - 2.6f && z < road.yMax + 2.6f)) return;
        GameObject made = Put(model, x, z, (x * 37f + z * 91f) % 360f, 0f, false, scale);
        var box = made.AddComponent<BoxCollider>();
        box.center = Vector3.up * 1.5f;
        box.size = new Vector3(0.45f, 3f, 0.45f);
    }

    /// <summary>Keeps people, but not the player, out of a box.</summary>
    public void KeepOut(Transform on, Vector3 center, Vector3 size)
    {
        var volume = on.gameObject.AddComponent<NavMeshModifierVolume>();
        volume.center = center;
        volume.size = size;
        volume.area = 1;
    }

    public void Hide(float x, float z, float sizeX, float sizeZ, bool tall, float turn = 0f)
    {
        var made = new GameObject("Hiding Place") { layer = 2 };
        made.transform.SetParent(Root);
        made.transform.SetPositionAndRotation(new Vector3(x, 0f, z), Quaternion.Euler(0f, turn, 0f));
        var box = made.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.center = Vector3.up;
        box.size = new Vector3(sizeX, 2f, sizeZ);
        made.AddComponent<HideZone>().Tall = tall;
        KeepOut(made.transform, Vector3.up, new Vector3(sizeX, 2.4f, sizeZ));
    }

    public void Bush(float x, float z, float turn = 0f, float scale = 1.15f)
    {
        Put("bush", x, z, turn, 0f, false, scale);
        Hide(x, z, 2.3f * scale, 1.5f * scale, false, turn);
    }

    /// <summary>Piles of boxes with a gap in the middle, just right for a crouching thief.</summary>
    public void Fort(float x, float z, float turn)
    {
        Quaternion q = Quaternion.Euler(0f, turn, 0f);
        foreach (Vector3 o in new[] { new Vector3(-1.25f, 0f, 0f), new Vector3(1.25f, 0f, 0f), new Vector3(0f, 0f, 1.2f) })
        {
            Vector3 p = new Vector3(x, 0f, z) + q * o;
            Put("pallet_boxes", p.x, p.z, turn + o.x * 72f);
        }
        Hide(x, z, 1.1f, 1.2f, false, turn);
    }

    public Shelf Goods(Transform on, float length, float[] levels, float row, bool front, bool back, float reach, params Item[] products)
    {
        var shelf = on.gameObject.AddComponent<Shelf>();
        shelf.Length = length; shelf.Levels = levels; shelf.Row = row; shelf.Front = front; shelf.Back = back; shelf.Reach = reach; shelf.Products = products;
        return shelf;
    }

    /// <summary>Boards you can point between, and nothing for people to walk through.</summary>
    private static void Boards(GameObject on, Vector3 middle, float length, float depth, float[] levels, float spine)
    {
        foreach (float level in levels)
        {
            var box = on.AddComponent<BoxCollider>();
            box.center = new Vector3(middle.x, level - 0.03f, middle.z);
            box.size = new Vector3(length, 0.06f, depth);
        }
        if (spine > 0f)
        {
            var box = on.AddComponent<BoxCollider>();
            box.center = new Vector3(middle.x, spine / 2, middle.z);
            box.size = new Vector3(length, spine, 0.06f);
        }
    }

    public void LowShelf(float x, float z, float turn, params Item[] products)
    {
        GameObject made = Put("shelf_low", x, z, turn, 0f, false);
        float[] levels = { 0.16f, 0.60f, 1.04f };
        Boards(made, Vector3.zero, 2.4f, 0.9f, levels, 1.46f);
        KeepOut(made.transform, Vector3.up * 0.7f, new Vector3(3.1f, 1.6f, 1.7f));
        Goods(made.transform, 2.3f, levels, 0.27f, true, true, 1.1f, products);
    }

    public void Rack(float x, float z, float turn, params Item[] products)
    {
        GameObject made = Put("rack", x, z, turn, 0f, false);
        Boards(made, Vector3.zero, 2.75f, 1.05f, new[] { 0.14f, 1.30f }, 0f);
        var top = made.AddComponent<BoxCollider>();
        top.center = new Vector3(0f, 3.2f, 0f);
        top.size = new Vector3(2.75f, 1.1f, 1.05f);
        KeepOut(made.transform, Vector3.up, new Vector3(3.3f, 2.2f, 1.9f));
        Goods(made.transform, 2.5f, new[] { 0.14f, 1.30f }, 0.28f, true, true, 1.2f, products);
    }

    public void Table(string model, float x, float z, float turn, bool bothSides, params Item[] products)
    {
        GameObject made = Put(model, x, z, turn);
        bool counter = model == "stall_counter";
        Goods(made.transform, 2.3f, new[] { counter ? 1.01f : 0.86f }, 0.2f, true, bothSides, 1.1f, products);
    }

    /// <summary>Any piece of furniture with something worth taking on top.</summary>
    public GameObject Stand(string model, float x, float z, float turn, float top, float length, float row, bool bothSides, float reach, params Item[] products)
    {
        GameObject made = Put(model, x, z, turn);
        // Only solid up to the top, so what stands on it can be reached.
        var box = made.GetComponent<BoxCollider>();
        box.center = new Vector3(box.center.x, top / 2, box.center.z);
        box.size = new Vector3(box.size.x, top, box.size.z);
        Goods(made.transform, length, new[] { top }, row, true, bothSides, reach, products);
        return made;
    }

    /// <summary>A plain counter or display table of any length, with products along the front edge.</summary>
    public Transform Counter(float x, float z, float turn, float length, float depth, float height, string body, string top, bool bothSides, params Item[] products)
    {
        Quaternion q = Quaternion.Euler(0f, turn, 0f);
        Box(new Vector3(x, height / 2 - 0.03f, z), new Vector3(length - 0.08f, height - 0.06f, depth - 0.1f), body, q);
        Box(new Vector3(x, 0.06f, z), new Vector3(length - 0.04f, 0.12f, depth - 0.06f), "charcoal", q);
        Box(new Vector3(x, height - 0.03f, z), new Vector3(length, 0.06f, depth), top, q);
        Collider(new Vector3(x, height / 2, z), new Vector3(length, height, depth), q);
        Transform on = Point("Counter", x, z, turn);
        KeepOut(on, Vector3.up, new Vector3(length + 0.3f, 2.4f, depth + 0.3f));
        if (products.Length > 0) Goods(on, length - 0.2f, new[] { height }, Mathf.Max(0f, depth / 2 - 0.24f), true, bothSides, 1.05f, products);
        return on;
    }

    /// <summary>A goods wagon along X at turn 0, with products in its open door (towards +Z at turn 0).</summary>
    public GameObject Boxcar(float x, float z, float turn, params Item[] products)
    {
        GameObject made = Put("boxcar", x, z, turn, 0f, false);
        void Solid(Vector3 center, Vector3 size) { var box = made.AddComponent<BoxCollider>(); box.center = center; box.size = size; }
        Solid(new Vector3(0f, 0.55f, 0f), new Vector3(9.4f, 1.1f, 2.7f));
        Solid(new Vector3(0f, 2.35f, -1.3f), new Vector3(9f, 2.5f, 0.14f));
        foreach (int s in new[] { -1, 1 }) Solid(new Vector3(s * 2.9f, 2.35f, 0f), new Vector3(3.3f, 2.5f, 2.7f));
        Solid(new Vector3(0f, 3.75f, 0f), new Vector3(9.2f, 0.3f, 2.8f));
        KeepOut(made.transform, Vector3.up, new Vector3(9.8f, 2.4f, 3f));
        if (products.Length > 0) Goods(made.transform, 2.3f, new[] { 1.11f }, 1.0f, true, false, 1.0f, products);
        return made;
    }

    /// <summary>Floor, ceiling and roof of a rectangular room. The walls are separate.</summary>
    public void Room(float x0, float z0, float x1, float z1, float ceiling, float tile, string floorA, string floorB, string inside, string roof)
    {
        Tiles(x0, z0, x1, z1, tile, floorA, floorB);
        Slab(x0, z0, x1, z1, ceiling, 0.12f, inside);
        Slab(x0, z0, x1, z1, ceiling + 0.35f, 0.12f, roof);
    }

    /// <summary>A clothes rack to crouch between.</summary>
    public void Coats(float x, float z, float turn = 0f)
    {
        Put("clothes_rack", x, z, turn, 0f, false);
        Hide(x, z, 1.5f, 1.5f, false, turn);
    }

    /// <summary>A streetlamp that shines. Its arm points the way it is turned.</summary>
    public void Streetlamp(float x, float z, float turn, Color color, float power = 18f)
    {
        Put("streetlamp", x, z, turn);
        Vector3 at = new Vector3(x, 0f, z) + Quaternion.Euler(0f, turn, 0f) * Vector3.forward * 1.4f;
        Lamp(at.x, 6f, at.z, power, 14f, color, false);
    }

    /// <summary>A sofa, chair or anything else that is just there.</summary>
    public void Row(string model, float x, float z, float turn, int count, float stepX, float stepZ)
    {
        for (int i = 0; i < count; i++) Put(model, x + stepX * i, z + stepZ * i, turn);
    }

    /// <summary>Tufts, flowers and small bushes scattered about, away from roads and floors.</summary>
    public void Wild(int seed, int count, float x0, float z0, float x1, float z1, params string[] models)
    {
        var random = new System.Random(seed);
        for (int i = 0, tries = 0; i < count && tries < count * 8; tries++)
        {
            float x = Mathf.Lerp(x0, x1, (float)random.NextDouble()), z = Mathf.Lerp(z0, z1, (float)random.NextDouble());
            if (bare.Any(b => x > b.xMin - 0.8f && x < b.xMax + 0.8f && z > b.yMin - 0.8f && z < b.yMax + 0.8f) || bareRound.Any(b => new Vector2(x - b.x, z - b.y).magnitude < b.z + 0.8f)) continue;
            Put(models[random.Next(models.Length)], x, z, random.Next(360), 0f, false, 0.7f + 0.5f * (float)random.NextDouble());
            i++;
        }
    }

    /// <summary>A ring of trees around the map, leaving out the side the water or the town is on.</summary>
    public void Forest(int count, float x, float z, float radiusX, float radiusZ, float from, float to, params string[] models)
    {
        for (int i = 0; i < count; i++)
        {
            float a = Mathf.Lerp(from, to, (i + 0.5f) / count) * Mathf.Deg2Rad;
            Tree(models[i * 7 % models.Length], x + Mathf.Sin(a) * (radiusX + i * 5 % 7 * 2.4f), z + Mathf.Cos(a) * (radiusZ + i * 3 % 7 * 2.4f), 1f + i * 5 % 4 * 0.16f);
        }
    }

    /// <summary>A full shop aisle, centred on x, z. length is 16 or 11.</summary>
    public void Aisle(float x, float z, float turn, int length, string color, string posterA, string posterB, Item[] products, params string[] top)
    {
        Quaternion q = Quaternion.Euler(0f, turn, 0f);
        Vector3 along = q * Vector3.left, center = new Vector3(x, 0f, z), start = center - along * length * 0.56f;
        var made = new GameObject("Aisle").transform;
        made.SetParent(Root);
        made.SetPositionAndRotation(center, q);
        Put("aisle" + length + "_" + color, start.x, start.z, turn, 0f, false, 1f, made);
        Vector3 end = start + along * length * 1.12f;
        Put("poster_" + posterA, start.x, start.z, Quaternion.LookRotation(-along).eulerAngles.y, 0f, false, 1f, made);
        Put("poster_" + posterB, end.x, end.z, Quaternion.LookRotation(along).eulerAngles.y, 0f, false, 1f, made);
        for (int i = 0; i < top.Length; i++)
        {
            Vector3 p = center + along * length * ((i + 0.5f) / top.Length - 0.5f);
            Put("stock_" + top[i], p.x, p.z, turn + i % 2 * 180f, 2.795f, false, 1f, made);
        }

        float[] levels = { 0.545f, 1.295f, 2.045f };
        Boards(made.gameObject, Vector3.zero, length, 0.97f, new[] { 0.545f, 1.295f, 2.045f, 2.795f }, 0f);
        foreach (int s in new[] { -1, 1 })
        {
            var box = made.gameObject.AddComponent<BoxCollider>();
            box.center = new Vector3(s * length * 0.53f, 2f, 0f);
            box.size = new Vector3(length * 0.06f, 4f, 1f);
        }
        KeepOut(made, Vector3.up * 1.5f, new Vector3(length * 1.12f + 0.8f, 3.2f, 1.8f));
        Goods(made, length, levels, 0.24f, true, true, 1.1f, products);
    }

    public void Fence(float x0, float z0, float x1, float z1, string model = "fence", float step = 3f)
    {
        Vector3 a = new Vector3(x0, 0f, z0), d = new Vector3(x1 - x0, 0f, z1 - z0);
        int n = Mathf.Max(1, Mathf.RoundToInt(d.magnitude / step));
        float turn = Quaternion.LookRotation(d).eulerAngles.y - 90f;
        for (int i = 0; i < n; i++)
        {
            Vector3 p = a + d * ((i + 0.5f) / n);
            Put(model, p.x, p.z, turn, 0f, false);
        }
        Collider((a + a + d) / 2 + Vector3.up * 0.6f, new Vector3(0.2f, 1.2f, d.magnitude), Quaternion.LookRotation(d));
    }

    public Light Lamp(float x, float y, float z, float intensity, float range, Color color, bool fitting = true, float turn = 0f)
    {
        if (fitting) StoreDressing.NoShadow(Put("lamp_short", x, z, turn, y, false));
        var made = new GameObject("Lamp Light");
        made.transform.SetParent(Root);
        made.transform.position = new Vector3(x, y - 0.7f, z);
        var light = made.AddComponent<Light>();
        light.type = LightType.Point;
        light.intensity = intensity;
        light.range = range;
        light.color = color;
        return light;
    }

    public void Camera(float x, float y, float z, float yaw)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/GameObjects/Camera.prefab");
        var made = (GameObject)PrefabUtility.InstantiatePrefab(prefab, Root);
        made.transform.position = new Vector3(x, y, z);
        var parts = new SerializedObject(made.GetComponent<SecurityCamera>());
        Transform head = ((GameObject)parts.FindProperty("cameraBody").objectReferenceValue).transform;
        head.localRotation = Quaternion.Euler(0f, 0f, -28f);        // looks down
        PrefabUtility.RecordPrefabInstancePropertyModifications(head);
        Vector3 looks = Vector3.ProjectOnPlane(made.GetComponent<SecurityCamera>().cameraLense.transform.forward, Vector3.up);
        made.transform.rotation = Quaternion.Euler(0f, Vector3.SignedAngle(looks, Quaternion.Euler(0f, yaw, 0f) * Vector3.forward, Vector3.up), 0f) * made.transform.rotation;
        var settings = new SerializedObject(made.GetComponent<SecurityCamera>());
        settings.FindProperty("rotates").boolValue = true;
        settings.FindProperty("maxRotationAngle").floatValue = 50f;
        settings.ApplyModifiedPropertiesWithoutUndo();
    }

    public Transform Point(string label, float x, float z, float turn)
    {
        var made = new GameObject(label).transform;
        made.SetParent(Root);
        made.SetPositionAndRotation(new Vector3(x, 0f, z), Quaternion.Euler(0f, turn, 0f));
        return made;
    }

    public Area Area(float x, float z, float sizeX, float sizeZ)
    {
        var area = Point("Area", x, z, 0f).gameObject.AddComponent<Area>();
        area.shape = global::Area.AreaShape.Cube;
        area.CubeSize = new Vector3(sizeX, 2f, sizeZ);
        return area;
    }

    public Getaway Vehicle(string model, float x, float z, float turn, Vector3 seat, string action, string hint, float steer = 0f, float climb = 0f, float yaw = 0f, bool floats = false, float top = 13f)
    {
        GameObject made = Put(model, x, z, turn);
        var getaway = made.AddComponent<Getaway>();
        getaway.Action = action;
        getaway.Hint = hint;
        var eyes = new GameObject("Seat").transform;
        eyes.SetParent(made.transform, false);
        eyes.localPosition = seat;
        eyes.localRotation = Quaternion.Euler(0f, yaw, 0f);
        getaway.Seat = eyes;
        var so = new SerializedObject(getaway);
        so.FindProperty("steer").floatValue = steer;
        so.FindProperty("climb").floatValue = climb;
        so.FindProperty("heading").vector3Value = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
        so.FindProperty("floats").boolValue = floats;
        so.FindProperty("topSpeed").floatValue = top;
        so.ApplyModifiedPropertiesWithoutUndo();
        return getaway;
    }

    public BagPickup Bag(float x, float y, float z)
    {
        GameObject made = Put("bag", x, z, 0f, y);
        made.name = "Bag";
        return made.AddComponent<BagPickup>();
    }

    /// <summary>Not a vehicle: run into this box.</summary>
    public Getaway OnFoot(float x, float z, float sizeX, float sizeZ, string hint)
    {
        Transform gap = Point("Getaway", x, z, 0f);
        gap.localScale = new Vector3(sizeX, 1f, sizeZ);
        var run = gap.gameObject.AddComponent<Getaway>();
        run.OnFoot = true;
        run.Hint = hint;
        return run;
    }

    /// <summary>Several kinds of weather. The first is what a new player sees.</summary>
    public void Sky(Rect map, bool night, bool indoors, params Weather.EKind[] kinds)
    {
        var weather = new GameObject("Weather").AddComponent<Weather>();
        weather.Kinds = kinds;
        weather.Map = map;
        weather.Night = night;
        weather.Indoors = indoors;
        weather.Sun = RenderSettings.sun;
        const string path = "Assets/Models/Props/Falling.mat";
        weather.FallingTemplate = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (weather.FallingTemplate == null)
        {
            weather.FallingTemplate = new Material(AssetDatabase.LoadAssetAtPath<Shader>("Assets/Graphics/Falling.shader"));
            AssetDatabase.CreateAsset(weather.FallingTemplate, path);
        }
    }

    // ------------------------------------------------------------ finishing
    public void Finish(string folder)
    {
        foreach (GrassField field in lawns)
        {
            field.Bare = bare.Where(b => b.Overlaps(field.Lawn)).ToArray();
            field.BareRound = bareRound.ToArray();
        }
        FinishRoads();
        Debug.Log(name + ": sheltered " + Shelter() + " plants from the wind");
        Debug.Log(name + ": hung " + DressWalls() + " things on the walls");
        Debug.Log(name + ": moved " + Separate() + " flickering surfaces apart");
        var look = new GameObject("Building").transform;
        look.SetParent(Root);
        var store = ScriptableObject.CreateInstance<MeshStore>();
        string path = folder + "/" + name + " Meshes.asset";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(store, path);
        foreach (var pair in parts)
        {
            var mesh = new Mesh { name = pair.Key, indexFormat = pair.Value.V.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(pair.Value.V);
            mesh.SetUVs(0, pair.Value.U);
            mesh.SetTriangles(pair.Value.T, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            AssetDatabase.AddObjectToAsset(mesh, store);

            bool glass = pair.Key.StartsWith("Glass");
            var made = new GameObject(pair.Key);
            made.transform.SetParent(look);
            made.AddComponent<MeshFilter>().sharedMesh = mesh;
            var shown = made.AddComponent<MeshRenderer>();
            shown.sharedMaterial = glass ? GlassMaterial : SolidMaterial;
            shown.shadowCastingMode = glass ? ShadowCastingMode.Off : ShadowCastingMode.On;
        }

        Debug.Log(name + ": tidied " + Tidy() + " things that stuck into each other");

        Weather weather = Object.FindAnyObjectByType<Weather>();
        Mesh far = Backdrop.Make(this, name, weather != null && weather.Night, name == "Menu" ? new Rect(-150f, -150f, 300f, 300f) : weather != null ? weather.Map : new Rect(-35f, -35f, 70f, 70f));
        AssetDatabase.AddObjectToAsset(far, store);
        foreach (Mesh beam in beams) AssetDatabase.AddObjectToAsset(beam, store);
        const string farPath = "Assets/Models/Props/Backdrop.mat";
        var farLook = AssetDatabase.LoadAssetAtPath<Material>(farPath);
        if (farLook == null) AssetDatabase.CreateAsset(farLook = new Material(AssetDatabase.LoadAssetAtPath<Shader>("Assets/Graphics/Backdrop.shader")), farPath);
        var backdrop = new GameObject("Backdrop");
        backdrop.transform.SetParent(look);
        // The apartment is five floors up.
        if (name == "Menu") backdrop.transform.position = Vector3.up * -14f;
        backdrop.AddComponent<MeshFilter>().sharedMesh = far;
        var backdropShown = backdrop.AddComponent<MeshRenderer>();
        backdropShown.sharedMaterial = farLook;
        backdropShown.shadowCastingMode = ShadowCastingMode.Off;
        backdropShown.receiveShadows = false;

        var surface = Root.gameObject.AddComponent<NavMeshSurface>();
        surface.collectObjects = CollectObjects.Children;
        surface.useGeometry = UnityEngine.AI.NavMeshCollectGeometry.PhysicsColliders;
        surface.layerMask = 1 | (1 << 2);
        surface.minRegionArea = 14f;        // no walking on tables
        surface.BuildNavMesh();
        surface.navMeshData.name = "NavMesh";
        AssetDatabase.AddObjectToAsset(surface.navMeshData, store);
        AssetDatabase.SaveAssets();

        // Wagons pulled by the getaway have to move with it.
        var pulled = new HashSet<Transform>();
        foreach (Getaway ride in Root.GetComponentsInChildren<Getaway>())
        {
            SerializedProperty towed = new SerializedObject(ride).FindProperty("towed");
            for (int i = 0; i < towed.arraySize; i++)
                if (towed.GetArrayElementAtIndex(i).objectReferenceValue is Transform wagon) pulled.UnionWith(wagon.GetComponentsInChildren<Transform>());
        }
        foreach (MeshRenderer shown in Root.GetComponentsInChildren<MeshRenderer>())
            if (!pulled.Contains(shown.transform) && shown.GetComponentInParent<Getaway>() == null && shown.GetComponentInParent<SecurityCamera>() == null && shown.GetComponentInParent<BagPickup>() == null && shown.GetComponentInParent<Critter>() == null && shown.GetComponentInParent<Turning>() == null)
                GameObjectUtility.SetStaticEditorFlags(shown.gameObject, StaticEditorFlags.BatchingStatic);
    }
}
