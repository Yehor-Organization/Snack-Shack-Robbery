using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// The mood of a place: its colours, lamp halos, sunbeams, mist and birds, and how the picture reacts to alarms,
/// hiding, sprinting and lightning. Weather adds this by itself and calls Refresh when the weather changes.
/// </summary>
public class Atmosphere : MonoBehaviour
{
    private const string Key = "Effects";

    public static bool On
    {
        get => PlayerPrefs.GetInt(Key, 1) == 1;
        set
        {
            PlayerPrefs.SetInt(Key, value ? 1 : 0);
            PlayerPrefs.Save();
            if (Weather.Current != null && Weather.Current.TryGetComponent(out Atmosphere air)) air.Refresh();
        }
    }

    private struct Mood
    {
        public Color Shadows, Lights;
        public float Contrast, Colour, Warmth;
        public Mood(Color shadows, Color lights, float contrast, float colour, float warmth) { Shadows = shadows; Lights = lights; Contrast = contrast; Colour = colour; Warmth = warmth; }
    }

    // Grey is neutral. Shadows and lights pull in opposite directions, like the colouring of a film.
    private static readonly Mood
        day = new Mood(C(0.40f, 0.50f, 0.54f), C(0.58f, 0.52f, 0.42f), 9f, 10f, 4f),
        night = new Mood(C(0.36f, 0.48f, 0.60f), C(0.62f, 0.52f, 0.38f), 10f, 8f, 0f),
        western = new Mood(C(0.50f, 0.44f, 0.38f), C(0.66f, 0.52f, 0.34f), 16f, 4f, 16f),
        spooky = new Mood(C(0.34f, 0.54f, 0.48f), C(0.60f, 0.54f, 0.36f), 14f, -8f, -8f),
        neon = new Mood(C(0.30f, 0.52f, 0.58f), C(0.66f, 0.46f, 0.38f), 16f, 20f, 0f),
        frost = new Mood(C(0.40f, 0.50f, 0.60f), C(0.54f, 0.52f, 0.48f), 8f, 2f, -14f),
        fire = new Mood(C(0.40f, 0.44f, 0.48f), C(0.68f, 0.46f, 0.32f), 16f, 12f, 12f),
        jungle = new Mood(C(0.36f, 0.52f, 0.44f), C(0.58f, 0.54f, 0.36f), 10f, 14f, 4f),
        moon = new Mood(C(0.44f, 0.49f, 0.56f), C(0.53f, 0.51f, 0.48f), 20f, -4f, -4f);

    private static readonly Dictionary<string, Mood> moods = new Dictionary<string, Mood>
    {
        { "WesternTown", western }, { "Diner", western }, { "Bazaar", western },
        { "HauntedHouse", spooky }, { "Lighthouse", spooky }, { "Museum", spooky },
        { "SushiStreet", neon }, { "ArcadeHall", neon }, { "BowlingAlley", neon }, { "Fair", neon }, { "Cinema", neon },
        { "ArcticBase", frost }, { "SkiLodge", frost }, { "ToyShop", frost },
        { "VolcanoLair", fire }, { "Factory", fire }, { "PirateShip", fire }, { "Campsite", fire },
        { "JungleTemple", jungle }, { "GardenCentre", jungle }, { "Zoo", jungle }, { "MoonBase", moon },
        { "Junkyard", western }, { "Vineyard", western }, { "Circus", neon }, { "SubwayStation", neon }, { "TvStation", neon },
        { "Hospital", frost }, { "OilRig", fire }, { "Submarine", spooky }, { "CheeseCave", fire },
        { "ChristmasMarket", frost }, { "RaceTrack", neon }, { "CanalCity", western }, { "HotSprings", jungle }, { "DinoPark", jungle },
        { "Pyramid", western }, { "WizardSchool", spooky }, { "Airship", western }, { "Atlantis", moon }, { "GiantsKitchen", western }
    };

    private static readonly HashSet<string>
        seaside = new HashSet<string> { "Beach", "FishingPier", "Lighthouse", "PirateShip", "CruiseShip", "OilRig" },
        misty = new HashSet<string> { "HauntedHouse", "JungleTemple", "Lighthouse", "FreightYard", "Campsite", "Treehouse", "CheeseCave", "Junkyard", "HotSprings", "DinoPark", "WizardSchool" },
        bats = new HashSet<string> { "HauntedHouse", "Castle", "Mansion", "Museum" };

    private Weather weather;
    private Volume volume;
    private Bloom bloom;
    private Vignette vignette;
    private ColorAdjustments colours;
    private ChromaticAberration fringe;
    private LensDistortion lens;
    private Mesh mesh;
    private GameObject air;
    private float danger, hidden, rush, lift;

    private readonly List<Vector3> points = new List<Vector3>(), axes = new List<Vector3>();
    private readonly List<Vector4> places = new List<Vector4>();
    private readonly List<Vector2> sizes = new List<Vector2>();
    private readonly List<Color> tints = new List<Color>();
    private readonly List<int> order = new List<int>();

    private static Color C(float r, float g, float b) => new Color(r, g, b);

    public void Refresh()
    {
        weather = GetComponent<Weather>();
        Clear();
        if (!On) return;
        Colours();
        Air();
    }

    private void OnDestroy() => Clear();

    private void Clear()
    {
        if (volume != null)
        {
            Destroy(volume.profile);
            Destroy(volume.gameObject);
        }
        if (air != null) Destroy(air);
        if (mesh != null) Destroy(mesh);
        volume = null;
        air = null;
        mesh = null;
    }

    // ------------------------------------------------------------ colours
    private void Colours()
    {
        volume = new GameObject("Mood").AddComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 10f;
        VolumeProfile profile = volume.profile;
        if (!moods.TryGetValue(gameObject.scene.name, out Mood mood)) mood = weather.Night ? night : day;
        bool grey = weather.Kind == Weather.EKind.Rain || weather.Kind == Weather.EKind.Storm || weather.Kind == Weather.EKind.Fog;

        bloom = profile.Add<Bloom>();
        bloom.threshold.Override(weather.Night ? 0.80f : 0.95f);
        bloom.intensity.Override(weather.Night ? 0.75f : 0.38f);
        bloom.scatter.Override(weather.Kind == Weather.EKind.Fog ? 0.78f : 0.64f);

        colours = profile.Add<ColorAdjustments>();
        colours.contrast.Override(mood.Contrast * (grey ? 0.6f : 1f));
        colours.saturation.Override(mood.Colour - (grey ? 8f : 0f));
        // Nights are blue, not black: the darker the place, the more the eye gets used to it.
        Color sky = RenderSettings.ambientSkyColor;
        float seen = sky.r * 0.3f + sky.g * 0.59f + sky.b * 0.11f;
        lift = weather.Night || seen < 0.3f ? Mathf.Clamp(Mathf.Log(0.34f / Mathf.Max(0.05f, seen), 2f) * 0.75f, 0f, 0.95f) : 0f;
        colours.postExposure.Override(lift);

        var split = profile.Add<SplitToning>();
        split.shadows.Override(mood.Shadows);
        split.highlights.Override(mood.Lights);
        split.balance.Override(weather.Night ? -10f : 10f);

        var white = profile.Add<WhiteBalance>();
        white.temperature.Override(mood.Warmth - (grey ? 6f : 0f));

        vignette = profile.Add<Vignette>();
        vignette.smoothness.Override(0.45f);
        vignette.intensity.Override(0.24f);
        vignette.color.Override(Color.black);

        fringe = profile.Add<ChromaticAberration>();
        fringe.intensity.Override(0f);
        lens = profile.Add<LensDistortion>();
        lens.intensity.Override(0f);
    }

    private void Update()
    {
        if (volume == null) return;
        PlayerController player = PlayerController.Instance;
        AlertSystem alert = AlertSystem.Instance;
        bool playing = GameManager.Instance != null && GameManager.Instance.State == GameManager.EState.Playing;
        float scare = !playing || alert == null ? 0f : alert.PlayerWanted ? 1f : alert.Level == AlertSystem.ELevel.Heightened ? 0.35f : 0f;
        float step = Time.deltaTime;
        danger = Mathf.MoveTowards(danger, scare, step * 1.6f);
        hidden = Mathf.MoveTowards(hidden, playing && player != null && player.IsHidden ? 1f : 0f, step * 2.5f);
        rush = Mathf.MoveTowards(rush, playing && player != null && player.IsSprinting ? 1f : 0f, step * 3f);

        // Slow like a heartbeat, never a flicker.
        float beat = 0.5f + 0.5f * Mathf.Sin(Time.time * 5.5f);
        vignette.intensity.value = 0.24f + 0.16f * hidden + danger * (0.12f + 0.07f * beat);
        vignette.color.value = Color.Lerp(Color.black, new Color(0.62f, 0.07f, 0.04f), danger * 0.85f);
        fringe.intensity.value = 0.32f * danger + 0.12f * rush;
        lens.intensity.value = -0.14f * rush;
        colours.postExposure.value = lift + weather.Flash * 0.55f - 0.10f * hidden;
    }

    // ------------------------------------------------------------ things in the air
    private void Air()
    {
        points.Clear(); axes.Clear(); places.Clear(); sizes.Clear(); tints.Clear(); order.Clear();
        var random = new System.Random(gameObject.scene.name.Length * 7919 + (int)weather.Kind);
        float R() => (float)random.NextDouble();
        string scene = gameObject.scene.name;
        bool space = weather.Kind == Weather.EKind.Space, touch = PlayerController.IsTouch;
        bool wet = weather.Kind == Weather.EKind.Rain || weather.Kind == Weather.EKind.Storm || weather.Kind == Weather.EKind.Fog || weather.Kind == Weather.EKind.Snow;
        Rect map = weather.Map;

        // Halos. Lamps on vehicles, cameras and people move, so those get none.
        int lamps = 0;
        foreach (Light lamp in FindObjectsByType<Light>())
        {
            if (lamp.type == LightType.Directional || !lamp.enabled || lamps >= 110) continue;
            if (lamp.GetComponentInParent<Getaway>() != null || lamp.GetComponentInParent<SecurityCamera>() != null || lamp.GetComponentInParent<NPC>() != null) continue;
            lamps++;
            float power = (weather.Night ? 0.42f : 0.15f) * (wet ? 1.35f : 1f) * (space ? 0.5f : 1f);
            Color glow = lamp.color * power;
            glow.a = 0f;
            Card(lamp.transform.position, Vector3.zero, 0f, R(), Vector2.one * Mathf.Clamp(lamp.range * 0.13f, 0.5f, 1.5f) * (wet ? 1.3f : 1f), glow);
        }

        // Sunbeams, only where the sun really gets in through a window, a door or a hole in the roof.
        Light sun = weather.Sun;
        if (sun != null && !space && !wet)
        {
            Vector3 toSun = -sun.transform.forward;
            float power = (weather.Night ? 0.05f : 0.115f) * (weather.Kind == Weather.EKind.Cloudy ? 0.5f : 1f);
            Color ray = sun.color * power;
            ray.a = 0f;
            int beams = 0, most = touch ? 26 : 60;
            for (float x = map.xMin + 1f; x < map.xMax && beams < most; x += 1.7f)
                for (float z = map.yMin + 1f; z < map.yMax && beams < most; z += 1.7f)
                {
                    var spot = new Vector3(x + R() - 0.5f, 0.9f, z + R() - 0.5f);
                    if (!Physics.Raycast(spot, Vector3.up, 9f, Vision.BlockingMask, QueryTriggerInteraction.Ignore)) continue;
                    if (Physics.Raycast(spot, toSun, 40f, Vision.BlockingMask, QueryTriggerInteraction.Ignore)) continue;
                    beams++;
                    Card(spot + toSun * 0.9f, toSun, 1f, R(), new Vector2(0.35f + 0.35f * R(), 2.6f), ray);
                }
        }

        // Mist low over the ground.
        float mist = space || weather.Indoors ? 0f : weather.Kind == Weather.EKind.Fog ? 0.40f : misty.Contains(scene) ? 0.30f : wet ? 0.20f : weather.Night ? 0.14f : 0f;
        if (mist > 0f)
        {
            Color fog = Color.Lerp(RenderSettings.fogColor, RenderSettings.ambientSkyColor, 0.35f) * 1.15f;
            for (int i = 0; i < (touch ? 34 : 90); i++)
            {
                var spot = new Vector3(map.xMin + R() * map.width, 0.55f + 0.5f * R(), map.yMin + R() * map.height);
                if (Physics.Raycast(spot + Vector3.up * 0.5f, Vector3.up, 12f, Vision.BlockingMask, QueryTriggerInteraction.Ignore)) continue;
                Card(spot, Vector3.zero, 2f, R(), new Vector2(4f + 4f * R(), 0.7f + 0.8f * R()), new Color(fog.r * mist, fog.g * mist, fog.b * mist, mist));
            }
        }

        // Birds by day, bats at night in old places.
        bool bat = weather.Night && bats.Contains(scene);
        if (!space && (!weather.Indoors || scene == "Menu") && (bat || !weather.Night && weather.Kind != Weather.EKind.Storm && weather.Kind != Weather.EKind.Fog))
        {
            bool gull = seaside.Contains(scene);
            Color ink = bat ? C(0.03f, 0.03f, 0.05f) : gull ? C(0.92f, 0.93f, 0.94f) : C(0.16f, 0.17f, 0.20f);
            for (int flock = 0; flock < 3; flock++)
            {
                var middle = new Vector3(map.center.x + (R() - 0.5f) * map.width, bat ? 7f + 4f * R() : gull ? 11f + 8f * R() : 18f + 14f * R(), map.center.y + (R() - 0.5f) * map.height);
                float radius = bat ? 7f : 13f + 10f * R(), speed = (bat ? 0.75f : 0.24f) * (R() < 0.5f ? -1f : 1f), lead = R();
                for (int i = 0; i < 6; i++)
                    foreach (int side in new[] { -1, 1 })
                        Wing(middle + new Vector3(0f, i * 0.35f, 0f), new Vector3(radius, speed, bat ? 1.6f : 0.8f), (lead + i * 0.045f) % 1f, side, bat ? new Vector2(0.34f, 0.16f) : new Vector2(0.62f, 0.17f), ink);
            }
        }

        if (!space && !frosty.Contains(scene)) Insects(R, map, wet, touch);

        if (order.Count == 0) return;
        mesh = new Mesh { name = "Air", indexFormat = IndexFormat.UInt32 };
        mesh.SetVertices(points);
        mesh.SetNormals(axes);
        mesh.SetUVs(0, places);
        mesh.SetUVs(1, sizes);
        mesh.SetColors(tints);
        mesh.SetTriangles(order, 0);
        mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 2000f);
        Shader.SetGlobalFloat("_AirFar", Mathf.Max(20f, RenderSettings.fogEndDistance));

        air = new GameObject("Air");
        air.AddComponent<MeshFilter>().sharedMesh = mesh;
        var shown = air.AddComponent<MeshRenderer>();
        shown.sharedMaterial = Resources.Load<Material>("Glow");
        shown.shadowCastingMode = ShadowCastingMode.Off;
        shown.receiveShadows = false;
    }

    private static readonly HashSet<string> frosty = new HashSet<string> { "ArcticBase", "SkiLodge", "ToyShop", "Menu" };

    /// <summary>Butterflies on the lawns, bees at the flowers, flies around the bins, and moths at the lamps by night.</summary>
    private void Insects(System.Func<float> R, Rect map, bool wet, bool touch)
    {
        Color[] wings = { C(0.95f, 0.62f, 0.16f), C(0.96f, 0.93f, 0.82f), C(0.32f, 0.62f, 0.80f), C(0.90f, 0.32f, 0.22f), C(0.98f, 0.84f, 0.30f) };
        void Bug(Vector3 at, float radius, float speed, float bob, Vector2 size, Color ink)
        {
            float own = R();
            var path = new Vector3(radius, speed * (R() < 0.5f ? -1f : 1f), bob);
            Wing(at, path, own, -1, size, ink);
            Wing(at, path, own, 1, size, ink);
        }
        if (!weather.Night && !wet && !weather.Indoors)
            foreach (GrassField lawn in FindObjectsByType<GrassField>())
                for (int i = 0; i < (touch ? 8 : 18); i++)
                {
                    var at = new Vector3(Mathf.Lerp(Mathf.Max(lawn.Lawn.xMin, map.xMin), Mathf.Min(lawn.Lawn.xMax, map.xMax), R()), 0.7f + 0.6f * R(), Mathf.Lerp(Mathf.Max(lawn.Lawn.yMin, map.yMin), Mathf.Min(lawn.Lawn.yMax, map.yMax), R()));
                    if (Physics.CheckSphere(at, 0.9f, Vision.BlockingMask, QueryTriggerInteraction.Ignore) || Physics.Raycast(at, Vector3.up, 9f, Vision.BlockingMask, QueryTriggerInteraction.Ignore)) continue;
                    Bug(at, 0.6f + 0.7f * R(), 0.7f, 0.35f, new Vector2(0.055f, 0.045f), wings[(int)(R() * 4.99f)]);
                }
        int swarms = 0;
        foreach (LODGroup thing in FindObjectsByType<LODGroup>())
        {
            string kind = thing.name;
            bool rubbish = kind.StartsWith("dumpster") || kind.StartsWith("bin"), flowers = kind.StartsWith("flowers");
            if (!rubbish && !flowers || flowers && (weather.Night || wet) || swarms++ > 40) continue;
            for (int i = 0; i < 4; i++)
                Bug(thing.transform.position + Vector3.up * (rubbish ? kind.StartsWith("bin") ? 1.1f : 1.5f : 0.6f), 0.18f + 0.22f * R(), 2.2f + 2f * R(), 0.12f, rubbish ? new Vector2(0.011f, 0.009f) : new Vector2(0.016f, 0.014f), rubbish ? C(0.05f, 0.05f, 0.06f) : C(0.92f, 0.64f, 0.10f));
        }
        if (!weather.Night || wet) return;
        int lamps = 0;
        foreach (LODGroup lamp in FindObjectsByType<LODGroup>())
            if (lamp.name.StartsWith("streetlamp") && lamps++ < 24)
                for (int i = 0; i < 3; i++) Bug(lamp.transform.position + Vector3.up * 3.6f, 0.3f + 0.3f * R(), 1.8f + R(), 0.25f, new Vector2(0.035f, 0.028f), C(0.86f, 0.80f, 0.64f));
    }

    private void Card(Vector3 at, Vector3 axis, float kind, float own, Vector2 size, Color color) =>
        Quad(at, axis, kind, own, size, color, -1f, 1f);

    private void Wing(Vector3 at, Vector3 path, float own, int side, Vector2 size, Color color) =>
        Quad(at, path, 3f, own, size, color, 0f, side);

    private void Quad(Vector3 at, Vector3 axis, float kind, float own, Vector2 size, Color color, float from, float to)
    {
        int first = points.Count;
        for (int k = 0; k < 4; k++)
        {
            points.Add(at);
            axes.Add(axis);
            places.Add(new Vector4(k == 0 || k == 3 ? from : to, k < 2 ? -1f : 1f, kind, own));
            sizes.Add(size);
            tints.Add(color);
        }
        order.Add(first); order.Add(first + 1); order.Add(first + 2);
        order.Add(first); order.Add(first + 2); order.Add(first + 3);
    }
}
