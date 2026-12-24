using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

/// <summary>Checks a built place without playing it: can you walk to the loot, bag, hiding places and getaway? Also takes three pictures.</summary>
public static class PlaceCheck
{
    /// <summary>Builds the places and checks each one. Pictures go to Temp/Shots/maps.</summary>
    public static string BuildAndCheck(params string[] places)
    {
        var text = new StringBuilder();
        foreach (string place in places)
        {
            try { Places.Build(place); text.AppendLine(Check(place)); }
            catch (System.Exception e) { text.AppendLine(place + " FAILED " + (e.InnerException ?? e)); }
            Resources.UnloadUnusedAssets();
            Directory.CreateDirectory("Temp/Shots/maps");
            File.WriteAllText("Temp/Shots/maps/check.txt", text.ToString());
        }
        File.AppendAllText("Temp/Shots/maps/check.txt", "DONE\n");
        return text.ToString();
    }

    /// <summary>Checks places that are built already.</summary>
    public static string CheckAll(params string[] places)
    {
        var text = new StringBuilder();
        foreach (string place in places)
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Missions/" + place + ".unity");
            text.AppendLine(Check(place));
        }
        File.WriteAllText("Temp/Shots/maps/check.txt", text + "DONE\n");
        return text.ToString();
    }

    private static string Check(string place)
    {
        Transform player = Object.FindAnyObjectByType<PlayerController>().transform;
        NavMesh.SamplePosition(player.position, out NavMeshHit start, 2f, NavMesh.AllAreas);
        bool Reached(Vector3 to, float near)
        {
            var path = new NavMeshPath();
            return NavMesh.SamplePosition(to, out NavMeshHit hit, near, NavMesh.AllAreas) && NavMesh.CalculatePath(start.position, hit.position, NavMesh.AllAreas, path) && path.status == NavMeshPathStatus.PathComplete;
        }
        // Is there reachable ground from where an arm's length gets to it?
        string Touch(Component thing)
        {
            Collider[] parts = thing.GetComponentsInChildren<Collider>();
            float best = 99f;
            Vector3 at = thing.transform.position;
            for (float x = -9f; x <= 9f; x += 0.75f)
                for (float z = -9f; z <= 9f; z += 0.75f)
                {
                    if (!NavMesh.SamplePosition(new Vector3(at.x + x, 0f, at.z + z), out NavMeshHit hit, 0.5f, NavMesh.AllAreas)) continue;
                    Vector3 eye = hit.position + Vector3.up * 1.5f;
                    float far = parts.Length == 0 ? Vector3.Distance(eye, at) : parts.Min(c => Vector3.Distance(eye, c.bounds.ClosestPoint(eye)));
                    if (far < best && Reached(hit.position, 0.5f)) best = far;
                }
            return (best < 2f ? "ok " : "OUT OF REACH ") + best.ToString("F1") + " m";
        }
        var text = new StringBuilder(place + (start.hit ? ":" : ": START NOT WALKABLE"));

        Getaway ride = Object.FindAnyObjectByType<Getaway>();
        text.Append(ride == null ? " NO GETAWAY" : " getaway " + (ride.OnFoot ? "on foot" : Touch(ride)));
        BagPickup bag = Object.FindAnyObjectByType<BagPickup>();
        text.Append(bag == null ? ", no bag" : ", bag " + Touch(bag));
        Cosmetic prize = Object.FindAnyObjectByType<Cosmetic>();
        if (prize != null) text.Append(", " + prize.Id + " " + Touch(prize));

        Shelf[] shelves = Object.FindObjectsByType<Shelf>();
        bool Stand(Shelf s) => (s.Front && Reached(Flat(s.transform.position + s.transform.forward * s.Reach), 0.7f)) || (s.Back && Reached(Flat(s.transform.position - s.transform.forward * s.Reach), 0.7f));
        Mission mission = Enumerable.Range(1, Places.All.Length).Select(i => AssetDatabase.LoadAssetAtPath<Mission>("Assets/Missions/Mission" + i + ".asset")).FirstOrDefault(m => m != null && m.Scene == place);
        if (mission == null) text.Append(", NO MISSION");
        else
            foreach (Mission.Objective wanted in mission.Objectives)
            {
                Shelf[] with = shelves.Where(s => s.Products.Contains(wanted.Item)).ToArray();
                text.Append(", " + wanted.Item.name + " " + with.Count(Stand) + "/" + with.Length);
            }
        text.Append(", dead shelves " + shelves.Count(s => !Stand(s)) + "/" + shelves.Length);
        // People are kept out of hiding places, so look for walkable ground beside them.
        bool Beside(HideZone h)
        {
            Vector3 size = h.GetComponent<BoxCollider>().size;
            return new[] { Vector3.forward * (size.z / 2 + 0.7f), Vector3.back * (size.z / 2 + 0.7f), Vector3.right * (size.x / 2 + 0.7f), Vector3.left * (size.x / 2 + 0.7f) }.Any(o => Reached(Flat(h.transform.position + h.transform.rotation * o), 0.8f));
        }
        HideZone[] hides = Object.FindObjectsByType<HideZone>();
        var bad = hides.Where(h => !Beside(h)).Select(h => h.transform.position.x.ToString("F0") + " " + h.transform.position.z.ToString("F0")).ToArray();
        text.Append(", hides " + (hides.Length - bad.Length) + "/" + hides.Length + (bad.Length > 0 ? " (bad " + string.Join("; ", bad) + ")" : ""));
        text.Append(", missing scripts " + Object.FindObjectsByType<Transform>().Sum(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)));

        Directory.CreateDirectory("Temp/Shots/maps");
        Weather weather = Object.FindAnyObjectByType<Weather>();
        Vector2 middle = weather != null ? weather.Map.center : Vector2.zero;
        float size = weather != null ? Mathf.Max(weather.Map.width, weather.Map.height) : 70f;
        Vector3 eye = player.position + Vector3.up * 1.65f;
        Picture(place + "_top", new Vector3(middle.x, size * 0.72f, middle.y - size * 0.62f), new Vector3(middle.x, 0f, middle.y), false);
        Picture(place + "_a", eye, eye + player.forward, true);
        Picture(place + "_b", eye, eye + Quaternion.Euler(0f, 130f, 0f) * player.forward, true);
        return text.ToString();
    }

    /// <summary>
    /// Eight pictures per place: from the outermost spots a player can reach, looking out. Also lists models whose
    /// surfaces share a plane, which would flicker.
    /// </summary>
    public static string Edges(params string[] places)
    {
        var text = new StringBuilder();
        foreach (string place in places)
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene(place == "Menu" ? "Assets/Scenes/Menu.unity" : "Assets/Scenes/Missions/" + place + ".unity");
            Transform player = Object.FindAnyObjectByType<PlayerController>().transform;
            NavMesh.SamplePosition(player.position, out NavMeshHit start, 2f, NavMesh.AllAreas);
            for (int i = 0; i < 8; i++)
            {
                Vector3 way = Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward, best = start.position;
                float far = -999f;
                for (float along = 0f; along < 90f; along += 1.5f)
                    for (float aside = -9f; aside <= 9f; aside += 3f)
                    {
                        Vector3 spot = start.position + way * along + Quaternion.Euler(0f, 90f, 0f) * way * aside;
                        var path = new NavMeshPath();
                        if (along <= far || !NavMesh.SamplePosition(spot, out NavMeshHit hit, 0.8f, NavMesh.AllAreas) || !NavMesh.CalculatePath(start.position, hit.position, NavMesh.AllAreas, path) || path.status != NavMeshPathStatus.PathComplete) continue;
                        far = along;
                        best = hit.position;
                    }
                Vector3 eye = best + Vector3.up * 1.6f;
                Picture(place + "_edge" + i, eye, eye + way, true);
            }
            text.AppendLine(place + ": " + Flicker());
            File.WriteAllText("Temp/Shots/maps/edges.txt", text.ToString());
            Resources.UnloadUnusedAssets();
        }
        File.AppendAllText("Temp/Shots/maps/edges.txt", "DONE\n");
        return text.ToString();
    }

    private struct Tri { public Vector3 A, B, C, N; public float D; public Vector2 Colour; public string Owner; }

    /// <summary>What the last Flicker found: which two, and where.</summary>
    public static readonly System.Collections.Generic.Dictionary<string, Vector3> Flickering = new System.Collections.Generic.Dictionary<string, Vector3>();

    public static string Flicker()
    {
        var grid = new System.Collections.Generic.Dictionary<(int, int, int, int, int, int, int), System.Collections.Generic.List<Tri>>();
        var found = new System.Collections.Generic.Dictionary<string, float>();
        var where = new System.Collections.Generic.Dictionary<string, Vector3>();
        var hidden = new System.Collections.Generic.HashSet<Renderer>(Object.FindObjectsByType<LODGroup>().SelectMany(g => g.GetLODs().Skip(1)).SelectMany(l => l.renderers));
        foreach (MeshFilter filter in Object.FindObjectsByType<MeshFilter>())
        {
            var shown = filter.GetComponent<MeshRenderer>();
            if (shown == null || !shown.enabled || hidden.Contains(shown) || filter.sharedMesh == null || filter.name == "Backdrop") continue;
            Mesh mesh = filter.sharedMesh;
            Clipping.Read(mesh, out Vector3[] v, out Vector2[] u, out int[] t);
            if (u.Length == 0) continue;
            Matrix4x4 m = filter.transform.localToWorldMatrix;
            LODGroup group = filter.GetComponentInParent<LODGroup>();
            string owner = group != null ? group.name : filter.name.StartsWith("Solid") ? "building" : filter.name;
            for (int i = 0; i < t.Length; i += 3)
            {
                Vector3 a = m.MultiplyPoint3x4(v[t[i]]), b = m.MultiplyPoint3x4(v[t[i + 1]]), c = m.MultiplyPoint3x4(v[t[i + 2]]), n = Vector3.Cross(b - a, c - a);
                if (n.magnitude < 0.02f || n.y < -0.5f * n.magnitude) continue;
                n.Normalize();
                var tri = new Tri { A = a, B = b, C = c, N = n, D = Vector3.Dot(a, n), Colour = u[t[i]], Owner = owner };
                Vector3 mid = (a + b + c) / 3f;
                int nx = Mathf.RoundToInt(n.x * 20f), ny = Mathf.RoundToInt(n.y * 20f), nz = Mathf.RoundToInt(n.z * 20f), d = Mathf.RoundToInt(tri.D / 0.004f);
                int gx = Mathf.FloorToInt(mid.x), gy = Mathf.FloorToInt(mid.y), gz = Mathf.FloorToInt(mid.z);
                for (int dd = -1; dd <= 1; dd++)
                    if (grid.TryGetValue((nx, ny, nz, d + dd, gx, gy, gz), out var others))
                        foreach (Tri o in others)
                            if (Mathf.Abs(o.D - tri.D) < 0.0015f && (o.Colour - tri.Colour).sqrMagnitude > 1e-5f && (Inside(mid, o) || Inside((o.A + o.B + o.C) / 3f, tri)))
                            {
                                string pair = string.CompareOrdinal(o.Owner, owner) < 0 ? o.Owner + "+" + owner : owner + "+" + o.Owner;
                                found.TryGetValue(pair, out float before);
                                where[pair] = mid;
                                found[pair] = before + Mathf.Min(Vector3.Cross(b - a, c - a).magnitude, Vector3.Cross(o.B - o.A, o.C - o.A).magnitude) * 0.5f;
                            }
                var key = (nx, ny, nz, d, gx, gy, gz);
                if (!grid.TryGetValue(key, out var list)) grid[key] = list = new System.Collections.Generic.List<Tri>();
                list.Add(tri);
            }
        }
        Flickering.Clear();
        foreach (var pair in where) Flickering[pair.Key] = pair.Value;
        return found.Count == 0 ? "no flicker" : string.Join(", ", found.OrderByDescending(p => p.Value).Take(8).Select(p => p.Key + " " + p.Value.ToString("F2") + "m2 at " + where[p.Key].ToString("F2")));
    }

    private static bool Inside(Vector3 p, Tri t) =>
        Vector3.Dot(Vector3.Cross(t.B - t.A, p - t.A), t.N) > 0f && Vector3.Dot(Vector3.Cross(t.C - t.B, p - t.B), t.N) > 0f && Vector3.Dot(Vector3.Cross(t.A - t.C, p - t.C), t.N) > 0f;

    /// <summary>Pictures of six walls with things on them. Only right after building the place.</summary>
    public static string Walls(string place)
    {
        int count = Mathf.Min(6, PlaceKit.Hung.Count);
        for (int i = 0; i < count; i++)
        {
            var (foot, way) = PlaceKit.Hung[i * PlaceKit.Hung.Count / count];
            float back = Physics.SphereCast(foot + Vector3.up * 1.7f + way * 0.5f, 0.2f, way, out RaycastHit hit, 3.6f) ? hit.distance + 0.4f : 4f;
            Vector3 aside = Vector3.Cross(Vector3.up, way) * back * 0.25f;
            Picture(place + "_wall" + i, foot + Vector3.up * 1.7f + way * back + aside, foot + Vector3.up * 1.6f, true);
        }
        return "hung " + PlaceKit.Hung.Count;
    }

    /// <summary>Pictures from inside: standing at three pieces of loot, looking into the room.</summary>
    public static string Inside(params string[] places)
    {
        foreach (string place in places)
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Missions/" + place + ".unity");
            Shelf[] shelves = Object.FindObjectsByType<Shelf>().OrderBy(s => s.transform.position.x + s.transform.position.z * 0.37f).ToArray();
            for (int i = 0; i < 3; i++)
            {
                Shelf s = shelves[(int)((i + 0.5f) * shelves.Length / 3f)];
                Vector3 best = Vector3.forward;
                float open = 0f;
                Vector3 eye = Flat(s.transform.position + s.transform.forward * (s.Front ? s.Reach : -s.Reach)) + Vector3.up * 1.7f;
                for (int a = 0; a < 360; a += 20)
                {
                    Vector3 way = Quaternion.Euler(0f, a, 0f) * Vector3.forward;
                    float far = Physics.SphereCast(eye, 0.3f, way, out RaycastHit hit, 14f) ? hit.distance : 14f;
                    if (far > open) { open = far; best = way; }
                }
                Picture(place + "_in" + i, eye, eye + best + Vector3.down * 0.12f, true);
            }
        }
        Resources.UnloadUnusedAssets();
        return "ok";
    }

    private static Vector3 Flat(Vector3 p) => new Vector3(p.x, 0f, p.z);

    private static void Picture(string name, Vector3 from, Vector3 to, bool fog)
    {
        bool was = RenderSettings.fog;
        RenderSettings.fog = fog && was;
        var holder = new GameObject("Picture");
        var camera = holder.AddComponent<Camera>();
        camera.farClipPlane = 1000f;
        camera.nearClipPlane = 0.1f;
        camera.fieldOfView = 60f;
        holder.transform.position = from;
        holder.transform.LookAt(to);
        var target = new RenderTexture(800, 450, 24);
        camera.targetTexture = target;
        camera.Render();
        RenderTexture.active = target;
        var copy = new Texture2D(800, 450, TextureFormat.RGB24, false);
        copy.ReadPixels(new Rect(0, 0, 800, 450), 0, 0);
        File.WriteAllBytes("Temp/Shots/maps/" + name + ".png", copy.EncodeToPNG());
        RenderTexture.active = null;
        camera.targetTexture = null;
        Object.DestroyImmediate(holder);
        Object.DestroyImmediate(copy);
        Object.DestroyImmediate(target);
        RenderSettings.fog = was;
    }
}
