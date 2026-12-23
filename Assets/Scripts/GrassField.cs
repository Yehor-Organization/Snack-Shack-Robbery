using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Real blades of grass on the lawns near the player. They bend in the wind and make way for feet.</summary>
public class GrassField : MonoBehaviour
{
    [Tooltip("Where grass grows: x, z, width, depth.")]
    public Rect Lawn;
    [Tooltip("Roads, floors and paths inside the lawn.")]
    public Rect[] Bare = new Rect[0];
    [Tooltip("Round clearings: x, z, radius.")]
    public Vector3[] BareRound = new Vector3[0];
    public Material Material;
    public float Height = 0.26f;
    public Vector2 LightBlade, DarkBlade;
    [SerializeField] private float distance = 34f;

    private const float Chunk = 8f;

    private class Patch { public Bounds Bounds; public Matrix4x4[] Full; }

    private readonly List<Patch> patches = new List<Patch>();
    private readonly Mesh[] tufts = new Mesh[2];
    private readonly Plane[] planes = new Plane[6];

    private void Start()
    {
        tufts[0] = Tuft(PlayerController.IsTouch ? 11 : 22, 3);
        tufts[1] = Tuft(PlayerController.IsTouch ? 6 : 10, 1);
        var random = new System.Random(7);
        for (float x = Lawn.xMin; x < Lawn.xMax; x += Chunk)
            for (float z = Lawn.yMin; z < Lawn.yMax; z += Chunk)
            {
                var spots = new List<Matrix4x4>();
                for (float i = 0.5f; i < Chunk; i++)
                    for (float j = 0.5f; j < Chunk; j++)
                    {
                        var p = new Vector2(x + i, z + j);
                        if (!Lawn.Contains(p) || IsBare(p)) continue;
                        float size = 0.75f + 0.55f * Mathf.PerlinNoise(p.x * 0.13f + 50f, p.y * 0.13f + 50f) + 0.15f * (float)random.NextDouble();
                        spots.Add(Matrix4x4.TRS(new Vector3(p.x, 0f, p.y), Quaternion.Euler(0f, random.Next(4) * 90f, 0f), new Vector3(1f, size, 1f)));
                    }
                if (spots.Count > 0) patches.Add(new Patch { Bounds = new Bounds(new Vector3(x + Chunk / 2, 0.3f, z + Chunk / 2), new Vector3(Chunk + 1f, 1.4f, Chunk + 1f)), Full = spots.ToArray() });
            }
    }

    private void OnDestroy()
    {
        foreach (Mesh tuft in tufts) if (tuft != null) Destroy(tuft);
    }

    private bool IsBare(Vector2 p)
    {
        foreach (Rect r in Bare)
            if (p.x > r.xMin - 0.42f && p.x < r.xMax + 0.42f && p.y > r.yMin - 0.42f && p.y < r.yMax + 0.42f) return true;
        foreach (Vector3 c in BareRound)
            if ((p - new Vector2(c.x, c.y)).magnitude < c.z + 0.42f) return true;
        return false;
    }

    private void Update()
    {
        Camera eye = Camera.main;
        if (eye == null || Material == null) return;
        GeometryUtility.CalculateFrustumPlanes(eye, planes);
        float reach = PlayerController.IsTouch ? distance * 0.6f : distance;
        var near = new RenderParams(Material) { shadowCastingMode = ShadowCastingMode.Off, receiveShadows = true, layer = gameObject.layer };
        foreach (Patch patch in patches)
        {
            float away = Mathf.Sqrt(patch.Bounds.SqrDistance(eye.transform.position));
            if (away > reach || !GeometryUtility.TestPlanesAABB(planes, patch.Bounds)) continue;
            near.worldBounds = patch.Bounds;
            Graphics.RenderMeshInstanced(near, tufts[away < 13f ? 0 : 1], 0, patch.Full);
        }
    }

    /// <summary>One square metre of blades.</summary>
    private Mesh Tuft(int blades, int joints)
    {
        var random = new System.Random(3);
        float R() => (float)random.NextDouble();
        var positions = new List<Vector3>();
        var normals = new List<Vector3>();
        var uvs = new List<Vector2>();
        var loose = new List<Vector2>();
        var triangles = new List<int>();
        for (int b = 0; b < blades; b++)
        {
            var root = new Vector3(R() - 0.5f, 0f, R() - 0.5f) * 1.04f;
            float turn = R() * 2f * Mathf.PI, height = Height * (0.55f + 0.75f * R()), width = (joints > 1 ? 0.016f : 0.030f) * (0.8f + 0.5f * R()), lean = height * (0.2f + 0.45f * R());
            var side = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn));
            var way = new Vector3(-side.z, 0f, side.x);
            Vector2 uv = R() < 0.6f ? LightBlade : DarkBlade;
            int first = positions.Count;
            for (int j = 0; j <= joints; j++)
            {
                float t = j / (float)joints;
                Vector3 at = root + Vector3.up * height * t + way * lean * t * t;
                if (j < joints)
                {
                    positions.Add(at - side * width * (1f - t * 0.6f));
                    positions.Add(at + side * width * (1f - t * 0.6f));
                }
                else positions.Add(at);
            }
            for (int i = first; i < positions.Count; i++) { normals.Add((Vector3.up + way * 0.25f).normalized); uvs.Add(uv); loose.Add(new Vector2(positions[i].y, positions[i].y / height)); }
            for (int j = 0; j < joints; j++)
            {
                int a = first + j * 2;
                if (j < joints - 1) { triangles.AddRange(new[] { a, a + 2, a + 1, a + 1, a + 2, a + 3, a, a + 1, a + 2, a + 1, a + 3, a + 2 }); }
                else { triangles.AddRange(new[] { a, a + 2, a + 1, a, a + 1, a + 2 }); }
            }
        }
        var mesh = new Mesh { name = "Tuft" };
        mesh.SetVertices(positions);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, uvs);
        mesh.SetUVs(1, loose);     // height and looseness, see World.shader
        mesh.SetTriangles(triangles, 0);
        return mesh;
    }
}
