using System.Collections.Generic;
using System.Linq;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Building blocks for the mission scenes: walls with real windows, floors, roofs, shelves and props.</summary>
public class PlaceKit
{
    // Same order as PALETTE in ArtSource/Blender/characters.py
    private static readonly string[] Palette = { "ink", "black", "charcoal", "grey", "steel", "white", "shirt_blue", "navy", "navy_dark", "gold", "brass", "red", "mustard", "leaf", "teal", "cream", "tan", "brown", "leather", "denim", "olive", "maroon", "orange", "skin1", "skin2", "skin3", "skin4", "mouth", "lip1", "lip2", "lip3", "lip4", "hair_dark", "hair_brown", "hair_blond", "hair_grey", "hair_ginger", "leaf_dark", "red_dark", "c_skin", "c_lip", "c_hair", "c_top", "c_trim", "c_legs", "c_legs_dark", "c_shoes", "c_accent", "wall", "tile_a", "tile_b", "card", "card_dark", "glass", "eye", "iris_brown", "iris_blue", "iris_green", "grass", "straw", "wood", "wood_dark", "soil" };
    private const float Chunk = 12f;

    public struct Gap { public float From, To, Bottom, Top; public bool Glass; }
    public static Gap Door(float from, float to, float top = 2.6f) => new Gap { From = from, To = to, Top = top };
    public static Gap Window(float from, float to, float bottom = 0.5f, float top = 2.8f) => new Gap { From = from, To = to, Bottom = bottom, Top = top, Glass = true };

    private class Part { public List<Vector3> V = new List<Vector3>(); public List<Vector2> U = new List<Vector2>(); public List<int> T = new List<int>(); }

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

    private static Vector2 Swatch(string color)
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

    public void Ground(float x0, float z0, float x1, float z1, string color, float y = 0f)
    {
        for (float x = x0; x < x1 - 0.01f; x += Chunk)
            for (float z = z0; z < z1 - 0.01f; z += Chunk)
            {
                float a = Mathf.Min(x + Chunk, x1), b = Mathf.Min(z + Chunk, z1);
                Face(color, new Vector3(x, y, z), new Vector3(x, y, b), new Vector3(a, y, b), new Vector3(a, y, z));
            }
    }

    public void Tiles(float x0, float z0, float x1, float z1, float size, string a, string b, float y = 0.02f)
    {
        for (int i = 0; x0 + i * size < x1 - 0.01f; i++)
            for (int j = 0; z0 + j * size < z1 - 0.01f; j++)
            {
                float x = x0 + i * size, z = z0 + j * size, x2 = Mathf.Min(x + size, x1), z2 = Mathf.Min(z + size, z1);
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
            Collider(mid + new Vector3(s * (x1 - x0 + 1f) / 2, 4f, 0f), new Vector3(1f, 8f, z1 - z0 + 2f), Quaternion.identity, 2);
            Collider(mid + new Vector3(0f, 4f, s * (z1 - z0 + 1f) / 2), new Vector3(x1 - x0 + 2f, 8f, 1f), Quaternion.identity, 2);
        }
    }

    public void Road(float x0, float x1, float z, float width = 7f)
    {
        Ground(x0, z - width / 2, x1, z + width / 2, "charcoal", 0.02f);
        for (float x = x0; x < x1; x += 4f) Ground(x, z - 0.08f, x + 2f, z + 0.08f, "cream", 0.03f);
        foreach (int s in new[] { -1, 1 }) Ground(x0, z + s * (width / 2 - 0.3f) - 0.05f, x1, z + s * (width / 2 - 0.3f) + 0.05f, "cream", 0.03f);
    }

    public void Hill(float x, float z, float radius, float height, string color)
    {
        const int sides = 28, rings = 8;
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
            Slab(gap.From + f, gap.To - f, gap.Bottom, gap.Top, 0f, 0.02f, null);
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
        if (!solid) return made;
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

    public Getaway Vehicle(string model, float x, float z, float turn, Vector3 seat, string action, string hint, float steer = 0f)
    {
        GameObject made = Put(model, x, z, turn);
        var getaway = made.AddComponent<Getaway>();
        getaway.Action = action;
        getaway.Hint = hint;
        var eyes = new GameObject("Seat").transform;
        eyes.SetParent(made.transform, false);
        eyes.localPosition = seat;
        getaway.Seat = eyes;
        var so = new SerializedObject(getaway);
        so.FindProperty("steer").floatValue = steer;
        so.ApplyModifiedPropertiesWithoutUndo();
        return getaway;
    }

    public BagPickup Bag(float x, float y, float z)
    {
        GameObject made = Put("bag", x, z, 0f, y);
        made.name = "Bag";
        return made.AddComponent<BagPickup>();
    }

    // ------------------------------------------------------------ finishing
    public void Finish(string folder)
    {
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

        var surface = Root.gameObject.AddComponent<NavMeshSurface>();
        surface.collectObjects = CollectObjects.Children;
        surface.useGeometry = UnityEngine.AI.NavMeshCollectGeometry.PhysicsColliders;
        surface.layerMask = 1 | (1 << 2);
        surface.minRegionArea = 14f;        // no walking on tables
        surface.BuildNavMesh();
        surface.navMeshData.name = "NavMesh";
        AssetDatabase.AddObjectToAsset(surface.navMeshData, store);
        AssetDatabase.SaveAssets();

        foreach (MeshRenderer shown in Root.GetComponentsInChildren<MeshRenderer>())
            if (shown.GetComponentInParent<Getaway>() == null && shown.GetComponentInParent<SecurityCamera>() == null && shown.GetComponentInParent<BagPickup>() == null)
                GameObjectUtility.SetStaticEditorFlags(shown.gameObject, StaticEditorFlags.BatchingStatic);
    }
}
