using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>Streets with kerbs and traffic, animals, and the check that no two surfaces fight for the same spot.</summary>
public partial class PlaceKit
{
    // ------------------------------------------------------------ animals
    private struct Habit
    {
        public Critter.EKind Kind;
        public float Legs, Stride, Head, Nod, Tail, High, Speed, Roam;     // parts of the model's own height and length
        public bool Shy, TwoLegs, Waddles, Solid;
    }

    private static readonly Dictionary<string, Habit> habits = new Dictionary<string, Habit>
    {
        { "kitty_grey", new Habit { Kind = Critter.EKind.Legs, Legs = 0.42f, Stride = 0.13f, Head = 0.50f, Nod = 0.12f, Tail = 0.12f, Speed = 0.55f, Roam = 3.2f, Shy = true } },
        { "kitty_ginger", new Habit { Kind = Critter.EKind.Legs, Legs = 0.42f, Stride = 0.13f, Head = 0.50f, Nod = 0.12f, Tail = 0.12f, Speed = 0.55f, Roam = 3.2f, Shy = true } },
        { "kitty_black", new Habit { Kind = Critter.EKind.Legs, Legs = 0.42f, Stride = 0.13f, Head = 0.50f, Nod = 0.12f, Tail = 0.12f, Speed = 0.60f, Roam = 3.2f, Shy = true } },
        { "cow", new Habit { Kind = Critter.EKind.Legs, Legs = 0.46f, Stride = 0.06f, Head = 0.55f, Nod = 0.10f, Tail = 0.06f, Speed = 0.4f, Roam = 2.2f, Solid = true } },
        { "pig", new Habit { Kind = Critter.EKind.Legs, Legs = 0.34f, Stride = 0.07f, Head = 0.55f, Nod = 0.08f, Speed = 0.5f, Roam = 1.7f, Solid = true } },
        { "sheep", new Habit { Kind = Critter.EKind.Legs, Legs = 0.42f, Stride = 0.07f, Head = 0.60f, Nod = 0.12f, Speed = 0.45f, Roam = 2.2f, Solid = true } },
        { "sheep_black", new Habit { Kind = Critter.EKind.Legs, Legs = 0.42f, Stride = 0.07f, Head = 0.60f, Nod = 0.12f, Speed = 0.45f, Roam = 2.2f, Solid = true } },
        { "chicken", new Habit { Kind = Critter.EKind.Legs, Legs = 0.30f, Stride = 0.14f, Head = 0.35f, Nod = 0.22f, Speed = 0.50f, Roam = 3f, Shy = true, TwoLegs = true } },
        { "pier_gull", new Habit { Kind = Critter.EKind.Legs, Legs = 0.36f, Stride = 0.14f, Head = 0.35f, Nod = 0.14f, Speed = 0.45f, Roam = 1.6f, Shy = true, TwoLegs = true } },
        { "horse", new Habit { Kind = Critter.EKind.Legs, Legs = 0.48f, Stride = 0.05f, Head = 0.40f, Nod = 0.13f, Tail = 0.09f, Speed = 0.6f, Solid = true } },
        { "horse_grey", new Habit { Kind = Critter.EKind.Legs, Legs = 0.48f, Stride = 0.05f, Head = 0.40f, Nod = 0.13f, Tail = 0.09f, Speed = 0.6f, Solid = true } },
        { "camel", new Habit { Kind = Critter.EKind.Sits, Head = 0.45f, Nod = 0.09f, Speed = 1f, Solid = true } },
        { "zoo_elephant", new Habit { Kind = Critter.EKind.Legs, Legs = 0.42f, Stride = 0.07f, Head = 0.40f, Nod = 0.06f, Tail = 0.05f, Speed = 0.45f, Roam = 1.6f, Solid = true } },
        { "zoo_giraffe", new Habit { Kind = Critter.EKind.Legs, Legs = 0.38f, Stride = 0.06f, Head = 0.30f, Nod = 0.06f, Tail = 0.05f, Speed = 0.5f, Roam = 1.6f, Solid = true } },
        { "zoo_flamingo", new Habit { Kind = Critter.EKind.Legs, Legs = 0.45f, Stride = 0.07f, Head = 0.30f, Nod = 0.10f, Speed = 0.3f, Roam = 1.2f, TwoLegs = true } },
        { "zoo_flamingo_bow", new Habit { Kind = Critter.EKind.Sits, Head = 0.30f, Nod = 0.07f, Speed = 1f } },
        { "zoo_penguin", new Habit { Kind = Critter.EKind.Legs, Legs = 0.14f, Stride = 0.06f, Head = 0.60f, Nod = 0.03f, Speed = 0.35f, Roam = 2.4f, Shy = true, TwoLegs = true, Waddles = true } },
        { "zoo_croc", new Habit { Kind = Critter.EKind.Swims, Legs = 0.5f, Stride = 0.05f, Speed = 0.25f, Solid = true } },
        { "zoo_monkey", new Habit { Kind = Critter.EKind.Sits, High = 0.62f, Speed = 1f } },
        { "zoo_monkey_wave", new Habit { Kind = Critter.EKind.Sits, High = 0.66f, Speed = 1f } },
        { "zoo_snake", new Habit { Kind = Critter.EKind.Sits, High = 0.55f, Head = 0.2f, Nod = 0.05f, Speed = 1f } },
        { "aqua_shark", new Habit { Kind = Critter.EKind.Swims, Legs = 0.5f, Stride = 0.07f, Speed = 0.4f, Solid = true } },
        { "laser_shark", new Habit { Kind = Critter.EKind.Swims, Legs = 0.5f, Stride = 0.07f, Speed = 0.4f, Solid = true } },
        { "dino_trike", new Habit { Kind = Critter.EKind.Legs, Legs = 0.30f, Stride = 0.06f, Head = 0.50f, Nod = 0.05f, Tail = 0.05f, Speed = 0.45f, Roam = 1.6f, Solid = true } },
        { "dino_long", new Habit { Kind = Critter.EKind.Legs, Legs = 0.26f, Stride = 0.05f, Head = 0.50f, Nod = 0.05f, Tail = 0.05f, Speed = 0.4f, Roam = 1.6f, Solid = true } },
        { "dino_rex", new Habit { Kind = Critter.EKind.Legs, Legs = 0.40f, Stride = 0.07f, Head = 0.45f, Nod = 0.04f, Tail = 0.06f, Speed = 0.5f, Roam = 1.6f, Solid = true, TwoLegs = true } },
        { "dino_baby", new Habit { Kind = Critter.EKind.Sits, High = 0.45f, Speed = 1.2f } },
        { "xmas_deer", new Habit { Kind = Critter.EKind.Legs, Legs = 0.42f, Stride = 0.06f, Head = 0.50f, Nod = 0.08f, Speed = 0.5f, Roam = 1.4f, Solid = true } },
        { "xmas_rudolf", new Habit { Kind = Critter.EKind.Legs, Legs = 0.42f, Stride = 0.06f, Head = 0.50f, Nod = 0.08f, Speed = 0.5f, Solid = true } },
        { "spa_koi", new Habit { Kind = Critter.EKind.Swims, Legs = 0.5f, Stride = 0.09f, Speed = 0.7f } },
        { "spa_koi_gold", new Habit { Kind = Critter.EKind.Swims, Legs = 0.5f, Stride = 0.09f, Speed = 0.6f } },
        { "spa_macaque", new Habit { Kind = Critter.EKind.Sits, High = 0.55f, Speed = 0.8f } }
    };

    /// <summary>Small animals can be walked past; big ones are as solid as before.</summary>
    private static bool IsSmallAnimal(string model) => habits.TryGetValue(model, out Habit habit) && !habit.Solid;

    private static void Enliven(GameObject made, string model, float y)
    {
        if (!habits.TryGetValue(model, out Habit habit)) return;
        // A fish on a wall and a small tyrant in a gift shop are ornaments.
        if (model.StartsWith("spa_koi") && y > 1f || model == "dino_rex" && made.transform.localScale.y < 0.5f) return;
        Bounds b = Local(made);
        float size = made.transform.localScale.y, high = b.max.y * size, front = b.max.z * size, back = -b.min.z * size;
        var critter = made.AddComponent<Critter>();
        critter.Kind = habit.Kind;
        critter.LegTop = habit.Kind == Critter.EKind.Swims ? (front + back) * habit.Legs : habit.Legs * high;
        critter.Stride = habit.Stride * (front + back);
        critter.HeadStart = habit.Head > 0f ? habit.Head * front : 99f;
        critter.HeadLength = Mathf.Max(0.02f, front * (1f - habit.Head));
        critter.Nod = habit.Nod * high;
        critter.TailStart = habit.Tail > 0f ? back * 0.55f : 99f;
        critter.TailSway = habit.Tail * (front + back);
        critter.HighStart = habit.High * high;
        critter.HighSway = habit.High > 0f ? 0.05f * high : 0f;
        critter.Speed = habit.Speed;
        // What sits on a shelf, a sofa or a roof stays there.
        critter.Roam = y > 0.25f ? 0f : habit.Roam;
        critter.Radius = Mathf.Clamp(b.extents.x * size, 0.08f, 0.5f);
        critter.Shy = habit.Shy;
        critter.TwoLegs = habit.TwoLegs;
        critter.Waddles = habit.Waddles;
        critter.Voice = model.StartsWith("kitty") ? "meow1" : model == "chicken" ? "cluck" : model == "pier_gull" ? "gull" : model.StartsWith("horse") ? "neigh" : model == "cow" ? "moo" : model == "pig" ? "oink" : model.StartsWith("sheep") ? "baa" : "";
    }

    // ------------------------------------------------------------ effects
    /// <summary>What the atmosphere needs in a finished game: the glow material, and a list of screen effects that must not be stripped.</summary>
    public static void SetUpEffects()
    {
        const string glow = "Assets/Resources/Glow.mat", moods = "Assets/Resources/Screen Effects.asset";
        if (AssetDatabase.LoadAssetAtPath<Material>(glow) == null)
            AssetDatabase.CreateAsset(new Material(AssetDatabase.LoadAssetAtPath<Shader>("Assets/Graphics/Glow.shader")), glow);
        if (AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.VolumeProfile>(moods) != null) return;
        var profile = ScriptableObject.CreateInstance<UnityEngine.Rendering.VolumeProfile>();
        AssetDatabase.CreateAsset(profile, moods);
        void Keep<T>(System.Action<T> use) where T : UnityEngine.Rendering.VolumeComponent
        {
            T made = profile.Add<T>(true);
            made.name = typeof(T).Name;
            use(made);
            AssetDatabase.AddObjectToAsset(made, profile);
        }
        Keep<UnityEngine.Rendering.Universal.Bloom>(b => b.intensity.value = 0.5f);
        Keep<UnityEngine.Rendering.Universal.Vignette>(v => v.intensity.value = 0.3f);
        Keep<UnityEngine.Rendering.Universal.ColorAdjustments>(c => c.contrast.value = 10f);
        Keep<UnityEngine.Rendering.Universal.SplitToning>(s => s.shadows.value = Color.blue);
        Keep<UnityEngine.Rendering.Universal.WhiteBalance>(w => w.temperature.value = 10f);
        Keep<UnityEngine.Rendering.Universal.ChromaticAberration>(c => c.intensity.value = 0.3f);
        Keep<UnityEngine.Rendering.Universal.LensDistortion>(l => l.intensity.value = -0.1f);
        AssetDatabase.SaveAssets();
    }

    /// <summary>A model that keeps turning, like a carousel or a windmill's wheel.</summary>
    public void Spin(string model, float x, float y, float z, float speed, Vector3 axis)
    {
        var turning = Put(model, x, z, 0f, y, false).AddComponent<Turning>();
        turning.Speed = speed;
        turning.Axis = axis;
    }

    /// <summary>Steam rising from a hot pool or pot.</summary>
    public void Steam(float x, float y, float z, float wide = 1.4f) => Point("Steam", x, z, 0f).gameObject.AddComponent<Steamer>().Set(y, wide);

    /// <summary>A long soft beam of light that slowly turns, like a lighthouse's.</summary>
    public void Beam(Vector3 at, Quaternion turn, float near, float far, float length, Color color)
    {
        const string path = "Assets/Graphics/LongBeam.mat";
        var look = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (look == null) AssetDatabase.CreateAsset(look = new Material(AssetDatabase.LoadAssetAtPath<Shader>("Assets/Graphics/CameraBeam.shader")), path);
        look.SetColor("_BaseColor", color);
        look.SetFloat("_Strength", 0.34f);
        const int sides = 24;
        var v = new Vector3[(sides + 1) * 2]; var n = new Vector3[v.Length]; var u = new Vector2[v.Length]; var t = new int[sides * 6];
        for (int i = 0; i <= sides; i++)
        {
            float a = i * Mathf.PI * 2f / sides; Vector3 side = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
            v[i * 2] = side * near; v[i * 2 + 1] = side * far + Vector3.forward * length;
            n[i * 2] = n[i * 2 + 1] = (side * length - Vector3.forward * (far - near)).normalized;
            u[i * 2 + 1] = Vector2.one;
            if (i == sides) continue;
            int k = i * 6; t[k] = i * 2; t[k + 1] = i * 2 + 1; t[k + 2] = i * 2 + 2; t[k + 3] = i * 2 + 2; t[k + 4] = i * 2 + 1; t[k + 5] = i * 2 + 3;
        }
        beams.Add(new Mesh { name = "Beam " + beams.Count, vertices = v, normals = n, uv = u, triangles = t });
        var made = new GameObject("Beam");
        made.transform.SetParent(Root);
        made.transform.SetPositionAndRotation(at, turn);
        made.AddComponent<MeshFilter>().sharedMesh = beams[beams.Count - 1];
        var shown = made.AddComponent<MeshRenderer>();
        shown.sharedMaterial = look;
        shown.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        made.AddComponent<Turning>().Speed = 14f;
    }
    private readonly List<Mesh> beams = new List<Mesh>();

    // ------------------------------------------------------------ streets
    private static readonly HashSet<string>
        country = new HashSet<string> { "Farm", "Diner", "HauntedHouse", "SkiLodge", "SpaceCentre", "GardenCentre", "FreightYard" },
        quiet = new HashSet<string> { "SpaceCentre", "Airport" };

    /// <summary>
    /// Kerbs, paving stones, drains, manholes, patches and a crossing; or a gravel edge with posts in the country.
    /// u is along the street, v across it.
    /// </summary>
    public void Street(bool alongZ, float from, float to, float middle, float width, float y, bool rural, float paving = 1.7f, float crossing = float.NaN)
    {
        Vector3 At(float u, float up, float v) => alongZ ? new Vector3(middle + v, y + up, u) : new Vector3(u, y + up, middle + v);
        void Block(float u, float up, float v, float su, float high, float sv, string color) =>
            Box(At(u, up, v), alongZ ? new Vector3(sv, high, su) : new Vector3(su, high, sv), color);
        bool Taken(float u, float v, float su, float sv)
        {
            Vector3 at = At(u, 0f, v);
            if (junctions.Any(j => j.Contains(new Vector2(at.x, at.z)))) return true;
            Vector3 half = alongZ ? new Vector3(sv, 0.6f, su) : new Vector3(su, 0.6f, sv);
            // Only walls and houses: a bench or a lamp may stand on the pavement.
            foreach (Collider thing in Physics.OverlapBox(At(u, 1.4f, v), half, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore))
                if (thing.name == "Edge") continue;
                else if (thing.name == "Block" || thing.bounds.size.x > 3f || thing.bounds.size.z > 3f) return true;
            return Physics.Raycast(At(u, 0.3f, v), Vector3.up, 9f, 1, QueryTriggerInteraction.Ignore);
        }

        float edge = width * 0.5f;
        int n = 0;
        for (float u = from + 2f; u < to; u += 4f, n++)
            foreach (int s in new[] { -1, 1 })
            {
                if (rural)
                {
                    if (!Taken(u, s * (edge + 0.5f), 1.9f, 0.4f)) Block(u, 0.012f, s * (edge + 0.42f), 4f, 0.05f, 0.84f, n % 3 == 0 ? "soil" : "tan");
                    if (n % 4 != 0 || Taken(u, s * (edge + 1.2f), 0.3f, 0.3f)) continue;
                    Block(u, 0.40f, s * (edge + 1.2f), 0.12f, 0.80f, 0.09f, "white");
                    Block(u, 0.66f, s * (edge + 1.2f), 0.13f, 0.12f, 0.10f, s > 0 ? "red" : "mustard");
                    continue;
                }
                if (Taken(u, s * (edge + 0.2f + paving * 0.5f), 1.8f, paving * 0.45f)) continue;
                bool dip = !float.IsNaN(crossing) && Mathf.Abs(u - crossing) < 3f;
                Block(u, dip ? 0.02f : 0.06f, s * (edge + 0.10f), 3.97f, dip ? 0.07f : 0.15f, 0.20f, "steel");
                for (int k = 0; k < 2; k++)
                    for (int row = 0; row < 2; row++)
                        Block(u - 1f + k * 2f, 0.035f, s * (edge + 0.2f + paving * (0.25f + row * 0.5f)), 1.965f, 0.11f + (n * 7 + k * 3 + row) % 3 * 0.003f, paving * 0.5f - 0.03f, (n * 5 + k + row * 3) % 7 == 0 ? "tile_b" : "tile_a");
                if (n % 4 == 1)
                {
                    Block(u, 0.030f, s * (edge - 0.22f), 0.62f, 0.022f, 0.30f, "ink");
                    for (int bar = 0; bar < 5; bar++) Block(u - 0.24f + bar * 0.12f, 0.036f, s * (edge - 0.22f), 0.045f, 0.024f, 0.28f, "grey");
                }
            }
        for (float u = from + 9f; u < to; u += 23f)
        {
            float v = Mathf.Sin(u * 3.7f) * width * 0.22f;
            Block(u, 0.022f, v, 2.2f + Mathf.Sin(u) * 0.8f, 0.018f, 1.1f, "black");
            Block(u + 8f, 0.026f, -v, 0.72f, 0.020f, 0.72f, "grey");
            Block(u + 8f, 0.030f, -v, 0.50f, 0.022f, 0.50f, "ink");
        }
        if (!rural && !float.IsNaN(crossing))
            for (float v = -edge + 0.7f; v < edge - 0.3f; v += 0.95f) Block(crossing, 0.034f, v, 2.8f, 0.024f, 0.5f, "white");
    }

    private readonly List<Vector4> lanes = new List<Vector4>();
    private readonly List<Rect> junctions = new List<Rect>();

    /// <summary>Kerbs and pavements along a side road that runs north and south.</summary>
    public void Lane(float x, float width, float from, float to) => lanes.Add(new Vector4(x, width, from, to));
    /// <summary>No kerb in here: another road or a path comes in.</summary>
    public void Junction(float x0, float z0, float x1, float z1) => junctions.Add(Rect.MinMaxRect(x0, z0, x1, z1));

    /// <summary>Roads get their edges and their traffic once everything else stands.</summary>
    private void FinishRoads()
    {
        Physics.SyncTransforms();
        Weather weather = Object.FindAnyObjectByType<Weather>();
        float middle = weather != null ? weather.Map.center.x : 0f;
        foreach (Vector4 lane in lanes) Street(true, lane.z, lane.w, lane.x, lane.y, 0f, country.Contains(name));
        foreach (Rect road in roads)
        {
            float from = Mathf.Max(road.xMin, middle - 78f), to = Mathf.Min(road.xMax, middle + 78f);
            Street(false, from, to, road.center.y, road.height, 0f, country.Contains(name), 1.7f, middle + 9f);
            // Nothing grows through the pavement or the tarmac.
            foreach (Transform plant in Root.GetComponentsInChildren<Transform>().Where(t => t != null && (t.name.StartsWith("flowers") || t.name.StartsWith("grass_tall") || t.name.StartsWith("bush")) && t.parent != null && t.parent.GetComponentInParent<LODGroup>() == null).ToArray())
                if (plant != null && plant.position.x > road.xMin && plant.position.x < road.xMax && Mathf.Abs(plant.position.z - road.center.y) < road.height * 0.5f + 2.3f) Object.DestroyImmediate(plant.gameObject);
            if (quiet.Contains(name)) continue;
            Traffic cars = Cars(road.center.y, road.height, from + 2f, to - 2f);
            cars.CarsPerLane = country.Contains(name) ? 1 : 2;
            cars.Pace = country.Contains(name) ? 10f : 7.5f;
        }
    }

    public Traffic Cars(float z, float width, float from, float to)
    {
        string[] models = country.Contains(name) ? new[] { "car_red", "car_cream", "van", "tractor", "car_teal" } : new[] { "car_red", "car_taxi", "car_navy", "car_cream", "car_teal", "van", "food_truck" };
        var traffic = new GameObject("Traffic").AddComponent<Traffic>();
        traffic.Cars = models.Select(m => AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Props/" + m + ".fbx")).Where(m => m != null).ToArray();
        traffic.People = new GameObject[0];
        traffic.Looks = new Material[0];
        traffic.Z = z;
        traffic.Width = width;
        traffic.Along = new Vector2(from, to);
        return traffic;
    }

    // ------------------------------------------------------------ flicker
    private class Flat { public Part Part; public int First, Count; public Vector3 Normal, U, V; public float Area, Depth; public Vector2 Colour; public Vector2[] Shape; public Vector2 Min, Max; }
    private readonly List<Flat> flats = new List<Flat>();

    private void Remember(Part part, int first, Vector3[] corners, Vector2 colour)
    {
        Vector3 normal = Vector3.zero;
        for (int i = 2; i < corners.Length; i++) normal += Vector3.Cross(corners[i - 1] - corners[0], corners[i] - corners[0]);
        float area = normal.magnitude * 0.5f;
        if (area < 0.0004f) return;
        flats.Add(new Flat { Part = part, First = first, Count = corners.Length, Normal = normal.normalized, Area = area, Colour = colour });
    }

    /// <summary>
    /// Two surfaces of different colours in the same plane flicker. Big ones stay, smaller ones move out by a few
    /// millimetres until they are clear of everything below them.
    /// </summary>
    private int Separate()
    {
        const float cell = 3f, apart = 0.006f;
        var grid = new Dictionary<(int, int, int, int, int, int), List<Flat>>();
        int moved = 0;
        foreach (Flat f in flats.OrderByDescending(f => f.Area))
        {
            Vector3 n = f.Normal;
            var facing = (Mathf.RoundToInt(n.x * 40f), Mathf.RoundToInt(n.y * 40f), Mathf.RoundToInt(n.z * 40f));
            Vector3 snapped = new Vector3(facing.Item1, facing.Item2, facing.Item3).normalized;
            f.U = Vector3.Cross(snapped, Mathf.Abs(snapped.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
            f.V = Vector3.Cross(snapped, f.U);
            Vector3[] corners = f.Part.V.GetRange(f.First, f.Count).ToArray();
            f.Depth = corners.Average(p => Vector3.Dot(p, n));
            f.Shape = corners.Select(p => new Vector2(Vector3.Dot(p, f.U), Vector3.Dot(p, f.V))).ToArray();
            f.Min = f.Shape.Aggregate(Vector2.Min);
            f.Max = f.Shape.Aggregate(Vector2.Max);
            int x0 = Mathf.FloorToInt(f.Min.x / cell), x1 = Mathf.FloorToInt(f.Max.x / cell), y0 = Mathf.FloorToInt(f.Min.y / cell), y1 = Mathf.FloorToInt(f.Max.y / cell);

            float depth = f.Depth;
            for (int again = 0; again < 8; again++)
            {
                float clash = float.NegativeInfinity;
                int layer = Mathf.FloorToInt(depth / 0.02f);
                for (int x = x0; x <= x1; x++)
                    for (int y = y0; y <= y1; y++)
                        for (int d = layer - 1; d <= layer + 1; d++)
                            if (grid.TryGetValue((facing.Item1, facing.Item2, facing.Item3, d, x, y), out List<Flat> others))
                                foreach (Flat o in others)
                                    if (o.Colour != f.Colour && Mathf.Abs(o.Depth - depth) < apart - 0.0005f && o.Depth > clash && Overlap(f, o)) clash = o.Depth;
                if (float.IsNegativeInfinity(clash)) break;
                depth = clash + apart;
            }
            if (depth != f.Depth)
            {
                Vector3 step = n * (depth - f.Depth);
                for (int i = 0; i < f.Count; i++) f.Part.V[f.First + i] += step;
                f.Depth = depth;
                moved++;
            }
            int at = Mathf.FloorToInt(f.Depth / 0.02f);
            for (int x = x0; x <= x1; x++)
                for (int y = y0; y <= y1; y++)
                {
                    var key = (facing.Item1, facing.Item2, facing.Item3, at, x, y);
                    if (!grid.TryGetValue(key, out List<Flat> list)) grid[key] = list = new List<Flat>();
                    list.Add(f);
                }
        }
        return moved;
    }

    private static bool Overlap(Flat a, Flat b)
    {
        const float skin = 0.004f;
        if (a.Max.x < b.Min.x + skin || b.Max.x < a.Min.x + skin || a.Max.y < b.Min.y + skin || b.Max.y < a.Min.y + skin) return false;
        return !Apart(a.Shape, b.Shape, skin) && !Apart(b.Shape, a.Shape, skin);
    }

    private static bool Apart(Vector2[] a, Vector2[] b, float skin)
    {
        for (int i = 0; i < a.Length; i++)
        {
            Vector2 side = a[(i + 1) % a.Length] - a[i];
            if (side.sqrMagnitude < 1e-8f) continue;
            Vector2 axis = new Vector2(-side.y, side.x).normalized;
            float a0 = a.Min(p => Vector2.Dot(p, axis)), a1 = a.Max(p => Vector2.Dot(p, axis)), b0 = b.Min(p => Vector2.Dot(p, axis)), b1 = b.Max(p => Vector2.Dot(p, axis));
            if (a1 < b0 + skin || b1 < a0 + skin) return true;
        }
        return false;
    }
}
