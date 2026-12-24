using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Painted layers of a prop, like the rings of a rug or the picture on a poster, that lie in practically the same plane
/// flicker. While a prop is imported, each layer is lifted a few millimetres off the one below.
/// </summary>
public class LayerLift : AssetPostprocessor
{
    private class Island
    {
        public readonly List<int> Corners = new List<int>();
        public Vector3 Normal;
        public float Depth, Area, Lift;
        public Vector2[] Flat;
        public Vector2 Min, Max;
    }

    public override uint GetVersion() => 1;

    private void OnPostprocessModel(GameObject model)
    {
        if (!assetPath.StartsWith("Assets/Models/Props/")) return;
        foreach (MeshFilter filter in model.GetComponentsInChildren<MeshFilter>())
            if (filter.sharedMesh != null) Lift(filter.sharedMesh, filter.transform.lossyScale.x);
    }

    private static void Lift(Mesh mesh, float scale)
    {
        Vector3[] v = mesh.vertices;
        Vector2[] u = mesh.uv;
        int[] t = mesh.triangles;
        if (u.Length == 0 || scale <= 0f) return;
        float mm = 0.001f / scale, gap = Mathf.Clamp(mesh.bounds.size.magnitude * 0.004f, 2f * mm, 4f * mm);
        (int, int, int) Key(Vector3 p) => (Mathf.RoundToInt(p.x / (0.2f * mm)), Mathf.RoundToInt(p.y / (0.2f * mm)), Mathf.RoundToInt(p.z / (0.2f * mm)));

        // Triangles that touch, face the same way and have the same colour are one island.
        var parent = Enumerable.Range(0, t.Length / 3).ToArray();
        int Root(int i) { while (parent[i] != i) i = parent[i] = parent[parent[i]]; return i; }
        var normals = new Vector3[parent.Length];
        var facing = new (int, int, int)[parent.Length];
        var seen = new Dictionary<((int, int, int), (int, int, int), int, int), int>();
        for (int i = 0; i < parent.Length; i++)
        {
            normals[i] = Vector3.Cross(v[t[i * 3 + 1]] - v[t[i * 3]], v[t[i * 3 + 2]] - v[t[i * 3]]);
            Vector3 n = normals[i].normalized;
            facing[i] = (Mathf.RoundToInt(n.x * 40f), Mathf.RoundToInt(n.y * 40f), Mathf.RoundToInt(n.z * 40f));
            Vector2 colour = u[t[i * 3]];
            for (int c = 0; c < 3; c++)
            {
                var key = (facing[i], Key(v[t[i * 3 + c]]), Mathf.RoundToInt(colour.x * 1000f), Mathf.RoundToInt(colour.y * 1000f));
                if (seen.TryGetValue(key, out int other)) parent[Root(i)] = Root(other); else seen[key] = i;
            }
        }
        var islands = new Dictionary<int, Island>();
        for (int i = 0; i < parent.Length; i++)
        {
            int root = Root(i);
            if (!islands.TryGetValue(root, out Island island)) islands[root] = island = new Island();
            island.Corners.AddRange(new[] { t[i * 3], t[i * 3 + 1], t[i * 3 + 2] });
            island.Normal += normals[i];
            island.Area += normals[i].magnitude * 0.5f;
        }

        var moves = new Dictionary<(int, int, int), Vector3>();
        foreach (var side in islands.GroupBy(p => facing[p.Key]))
        {
            Island[] here = side.Select(p => p.Value).Where(p => p.Area > 25f * mm * mm).ToArray();
            if (here.Length < 2) continue;
            Vector3 n = here.Aggregate(Vector3.zero, (sum, p) => sum + p.Normal).normalized;
            Vector3 across = Vector3.Cross(n, Mathf.Abs(n.y) > 0.9f ? Vector3.right : Vector3.up).normalized, along = Vector3.Cross(n, across);
            foreach (Island p in here)
            {
                p.Depth = p.Corners.Average(c => Vector3.Dot(v[c], n));
                p.Flat = p.Corners.Select(c => new Vector2(Vector3.Dot(v[c], across), Vector3.Dot(v[c], along))).ToArray();
                p.Min = p.Flat.Aggregate(Vector2.Min);
                p.Max = p.Flat.Aggregate(Vector2.Max);
            }
            var placed = new List<Island>();
            // From the bottom up. Of layers at the same height the small one is the picture.
            foreach (Island p in here.OrderBy(p => Mathf.Round(p.Depth / (0.3f * mm))).ThenByDescending(p => p.Area))
            {
                foreach (Island o in placed.OrderBy(o => o.Depth + o.Lift))
                {
                    float between = p.Depth + p.Lift - o.Depth - o.Lift;
                    if (p.Depth - o.Depth > -0.4f * mm && between > -3f * gap && between < gap && Overlap(p, o, 0.5f * mm)) p.Lift = o.Depth + o.Lift + gap - p.Depth;
                }
                placed.Add(p);
            }
            foreach (Island p in placed.Where(p => p.Lift > 0f))
            {
                // Not the corners it shares with a layer that stays where it is.
                var still = new HashSet<(int, int, int)>(placed.Where(o => o != p && o.Lift < p.Lift && Mathf.Abs(o.Depth - p.Depth) < mm).SelectMany(o => o.Corners).Distinct().Where(c => !p.Corners.Contains(c)).Select(c => Key(v[c])));
                foreach (int c in p.Corners.Distinct())
                {
                    var key = Key(v[c]);
                    if (still.Contains(key)) v[c] += n * p.Lift;        // only this layer's own corner
                    else moves[key] = n * p.Lift;
                }
            }
        }
        if (moves.Count == 0 && islands.Values.All(p => p.Lift <= 0f)) return;
        Vector3[] before = mesh.vertices;
        for (int i = 0; i < v.Length; i++)
            if (moves.TryGetValue(Key(before[i]), out Vector3 by) && v[i] == before[i]) v[i] += by;
        mesh.vertices = v;
        mesh.RecalculateBounds();
    }

    private static bool Overlap(Island a, Island b, float skin)
    {
        if (a.Max.x < b.Min.x + skin || b.Max.x < a.Min.x + skin || a.Max.y < b.Min.y + skin || b.Max.y < a.Min.y + skin) return false;
        for (int i = 0; i < a.Flat.Length; i += 3)
            for (int j = 0; j < b.Flat.Length; j += 3)
                if (!Apart(a.Flat, i, b.Flat, j, skin) && !Apart(b.Flat, j, a.Flat, i, skin)) return true;
        return false;
    }

    private static bool Apart(Vector2[] a, int i, Vector2[] b, int j, float skin)
    {
        for (int e = 0; e < 3; e++)
        {
            Vector2 edge = a[i + (e + 1) % 3] - a[i + e], way = new Vector2(edge.y, -edge.x).normalized;
            float a0 = float.MaxValue, a1 = float.MinValue, b0 = float.MaxValue, b1 = float.MinValue;
            for (int c = 0; c < 3; c++)
            {
                float p = Vector2.Dot(a[i + c], way), q = Vector2.Dot(b[j + c], way);
                a0 = Mathf.Min(a0, p); a1 = Mathf.Max(a1, p); b0 = Mathf.Min(b0, q); b1 = Mathf.Max(b1, q);
            }
            if (a1 < b0 + skin || b1 < a0 + skin) return true;
        }
        return false;
    }
}
