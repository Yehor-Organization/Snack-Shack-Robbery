using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Finds models that stick into each other or into walls. A point is inside a closed shape when a line from it
/// crosses more fronts than backs on the way out, in two directions. Writes Temp/Shots/maps/clipping.txt.
/// </summary>
public static class Clipping
{
    private class Shape
    {
        public string Name;
        public Transform At;
        public Bounds Box;
        public Vector3[] Points;            // for asking "am I inside something?"
        public Vector3[] A, B, C;           // for answering it
        public readonly Dictionary<(int, int), List<int>> Up = new Dictionary<(int, int), List<int>>(), Side = new Dictionary<(int, int), List<int>>();
    }

    private const float Cell = 0.5f;

    public static string Check(params string[] places)
    {
        Directory.CreateDirectory("Temp/Shots/maps");
        var text = new StringBuilder();
        foreach (string place in places)
        {
            EditorSceneManager.OpenScene(place == "Menu" ? "Assets/Scenes/Menu.unity" : "Assets/Scenes/Missions/" + place + ".unity");
            text.AppendLine("== " + place);
            foreach (var hit in Find().Take(40)) text.AppendLine(hit.Text);
            File.WriteAllText("Temp/Shots/maps/clipping.txt", text.ToString());
            Resources.UnloadUnusedAssets();
        }
        return text.ToString();
    }

    public struct Hit { public string Text; public float Score, Share, Deep; public Vector3 Where; public Transform A, B; }

    private static List<Shape> shapes = new List<Shape>();

    /// <summary>After Find: is this thing, where it stands now, clear of everything else?</summary>
    public static bool Free(Transform thing)
    {
        Shape now = Of(thing);
        shapes.RemoveAll(s => s.At == null || s.At == thing);
        shapes.Add(now);
        foreach (Shape other in shapes)
            if (other != now && other.Box.Intersects(now.Box) && (Stuck(now, other) || (other.Points != null && Stuck(other, now)))) return false;
        return true;
    }

    private static bool Stuck(Shape a, Shape b) => a.Points.Count(p => b.Box.Contains(p) && Depth(b, p) > 0.03f) > a.Points.Length * 0.01f;

    private static Shape Of(Transform child)
    {
        LODGroup group = child.GetComponentInChildren<LODGroup>();
        MeshFilter[] fine = group != null ? group.GetLODs()[0].renderers.Where(r => r != null).Select(r => r.GetComponent<MeshFilter>()).Where(f => f != null).ToArray() : child.GetComponentsInChildren<MeshFilter>();
        var one = new List<Shape>();
        Add(one, child.name, child, fine, true);
        return one.FirstOrDefault();
    }

    public static List<Hit> Find()
    {
        Transform root = EditorSceneManager.GetActiveScene().GetRootGameObjects().Select(g => g.transform.Find("Building")).First(b => b != null).parent;
        shapes = new List<Shape>();
        foreach (Transform child in root)
        {
            if (child.name == "Building")
            {
                foreach (Transform part in child)
                    if (part.name.StartsWith("Solid")) Add(shapes, "WALLS", part, new[] { part.GetComponent<MeshFilter>() }, false);
                continue;
            }
            Shape shape = Of(child);
            if (shape != null) shapes.Add(shape);
        }
        var found = new List<Hit>();
        for (int i = 0; i < shapes.Count; i++)
            for (int j = 0; j < shapes.Count; j++)
            {
                Shape a = shapes[i], b = shapes[j];
                if (i == j || a.Points == null) continue;
                Bounds shared = b.Box;
                shared.Expand(-0.04f);
                if (!shared.Intersects(a.Box)) continue;
                int inside = 0;
                float deep = 0f;
                Vector3 where = Vector3.zero;
                foreach (Vector3 p in a.Points)
                {
                    if (!shared.Contains(p)) continue;
                    float depth = Depth(b, p);
                    if (depth < 0.03f) continue;
                    inside++;
                    if (depth > deep) { deep = depth; where = p; }
                }
                if (inside == 0) continue;
                float share = (float)inside / a.Points.Length;
                found.Add(new Hit { Share = share, Deep = deep, Score = deep * share, Where = where, A = a.At, B = b.At, Text = $"{a.Name} in {b.Name}: {share * 100f:F0}% up to {deep * 100f:F0} cm at {where.x:F1} {where.y:F1} {where.z:F1}" });
            }
        return found.OrderByDescending(h => h.Score).ToList();
    }

    private static readonly Dictionary<Mesh, (Vector3[], Vector2[], int[])> read = new Dictionary<Mesh, (Vector3[], Vector2[], int[])>();

    /// <summary>The geometry of a mesh, also when it is locked for the game.</summary>
    public static void Read(Mesh mesh, out Vector3[] points, out Vector2[] colours, out int[] corners)
    {
        if (!read.TryGetValue(mesh, out var known))
        {
            using (Mesh.MeshDataArray all = MeshUtility.AcquireReadOnlyMeshData(mesh))
            {
                Mesh.MeshData data = all[0];
                using (var v = new Unity.Collections.NativeArray<Vector3>(data.vertexCount, Unity.Collections.Allocator.Temp))
                using (var u = new Unity.Collections.NativeArray<Vector2>(data.vertexCount, Unity.Collections.Allocator.Temp))
                {
                    data.GetVertices(v);
                    if (data.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord0)) data.GetUVs(0, u);
                    var t = new List<int>();
                    for (int i = 0; i < data.subMeshCount; i++)
                        using (var part = new Unity.Collections.NativeArray<int>(data.GetSubMesh(i).indexCount, Unity.Collections.Allocator.Temp))
                        {
                            data.GetIndices(part, i);
                            t.AddRange(part);
                        }
                    known = (v.ToArray(), u.ToArray(), t.ToArray());
                }
            }
            if (AssetDatabase.GetAssetPath(mesh).EndsWith(".fbx")) read[mesh] = known;
        }
        (points, colours, corners) = known;
    }

    private static void Add(List<Shape> to, string name, Transform at, MeshFilter[] filters, bool ask)
    {
        List<Vector3> a = new List<Vector3>(), b = new List<Vector3>(), c = new List<Vector3>(), points = new List<Vector3>();
        foreach (MeshFilter filter in filters)
        {
            if (filter == null || filter.sharedMesh == null) continue;
            Read(filter.sharedMesh, out Vector3[] raw, out _, out int[] t);
            Matrix4x4 m = filter.transform.localToWorldMatrix;
            Vector3[] v = raw.Select(p => m.MultiplyPoint3x4(p)).ToArray();
            for (int i = 0; i < t.Length; i += 3) { a.Add(v[t[i]]); b.Add(v[t[i + 1]]); c.Add(v[t[i + 2]]); }
            points.AddRange(v);
        }
        if (a.Count == 0) return;
        var shape = new Shape { Name = name, At = at, A = a.ToArray(), B = b.ToArray(), C = c.ToArray(), Box = new Bounds(a[0], Vector3.zero) };
        foreach (Vector3 p in points) shape.Box.Encapsulate(p);
        if (ask)
        {
            int step = Mathf.Max(1, points.Count / 240);
            shape.Points = points.Where((p, i) => i % step == 0).ToArray();
        }
        for (int i = 0; i < shape.A.Length; i++)
        {
            Vector3 low = Vector3.Min(Vector3.Min(shape.A[i], shape.B[i]), shape.C[i]), high = Vector3.Max(Vector3.Max(shape.A[i], shape.B[i]), shape.C[i]);
            Put(shape.Up, low.x, low.z, high.x, high.z, i);
            Put(shape.Side, low.y, low.z, high.y, high.z, i);
        }
        to.Add(shape);
    }

    private static void Put(Dictionary<(int, int), List<int>> grid, float x0, float y0, float x1, float y1, int i)
    {
        for (int x = Mathf.FloorToInt(x0 / Cell); x <= Mathf.FloorToInt(x1 / Cell); x++)
            for (int y = Mathf.FloorToInt(y0 / Cell); y <= Mathf.FloorToInt(y1 / Cell); y++)
            {
                if (!grid.TryGetValue((x, y), out List<int> list)) grid[(x, y)] = list = new List<int>();
                list.Add(i);
            }
    }

    /// <summary>How far it is to the nearest way out along the axes, or 0 outside.</summary>
    private static float Depth(Shape s, Vector3 p)
    {
        // A nudge, so that the line doesn't run exactly along an edge.
        p += new Vector3(0.00037f, 0.00029f, 0.00041f);
        float up = Out(s, s.Up, p, 0);
        return up <= 0f ? 0f : Mathf.Min(up, Out(s, s.Side, p, 1));
    }

    private static float Out(Shape s, Dictionary<(int, int), List<int>> grid, Vector3 p, int way)
    {
        float px = way == 0 ? p.x : p.y, py = p.z, pd = way == 0 ? p.y : p.x;
        if (!grid.TryGetValue((Mathf.FloorToInt(px / Cell), Mathf.FloorToInt(py / Cell)), out List<int> list)) return 0f;
        int ahead = 0, behind = 0;
        float near = 99f;
        foreach (int i in list)
        {
            Vector3 a = s.A[i], b = s.B[i], c = s.C[i];
            float ax = way == 0 ? a.x : a.y, bx = way == 0 ? b.x : b.y, cx = way == 0 ? c.x : c.y;
            float ad = way == 0 ? a.y : a.x, bd = way == 0 ? b.y : b.x, cd = way == 0 ? c.y : c.x;
            float area = (bx - ax) * (c.z - a.z) - (cx - ax) * (b.z - a.z);
            if (Mathf.Abs(area) < 1e-9f) continue;
            float v = ((px - ax) * (c.z - a.z) - (cx - ax) * (py - a.z)) / area, w = ((bx - ax) * (py - a.z) - (px - ax) * (b.z - a.z)) / area;
            if (v < 0f || w < 0f || v + w > 1f) continue;
            float d = ad + v * (bd - ad) + w * (cd - ad) - pd;
            if (d > 0f) ahead += area > 0f ? 1 : -1; else behind += area > 0f ? 1 : -1;
            near = Mathf.Min(near, Mathf.Abs(d));
        }
        // Inside, the surface has to be met on both sides, facing opposite ways.
        return ahead != 0 && behind != 0 && ahead == -behind ? near : 0f;
    }
}
