using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Wind, clouds, rain, snow, fog and lightning for one place. The shaders in Assets/Graphics read the globals set here.
/// </summary>
public class Weather : MonoBehaviour
{
    public enum EKind { Sunny, Breezy, Cloudy, Rain, Storm, Snow, Fog, Space }

    public static Weather Current { get; private set; }

    [Tooltip("The first one is used the first time a mission is played, then any of them.")]
    public EKind[] Kinds = { EKind.Sunny };
    public Light Sun;
    [Tooltip("Corner and size of the part of the map that may have roofs, in metres.")]
    public Rect Map = new Rect(-40f, -40f, 80f, 80f);
    public bool Night;
    [Tooltip("The camera is always inside, so rain sounds muffled.")]
    public bool Indoors;
    public Material FallingTemplate;

    public EKind Kind { get; private set; }

    private struct Look { public float Wind, Rain, Snow, Clouds, Dark, Fog, Sun; }

    private static readonly Dictionary<EKind, Look> looks = new Dictionary<EKind, Look>
    {
        { EKind.Sunny, new Look { Wind = 0.9f, Clouds = 0.42f, Fog = 1f, Sun = 1f } },
        { EKind.Breezy, new Look { Wind = 2.6f, Clouds = 0.55f, Fog = 1f, Sun = 0.95f } },
        { EKind.Cloudy, new Look { Wind = 1.6f, Clouds = 0.85f, Dark = 0.25f, Fog = 0.85f, Sun = 0.55f } },
        { EKind.Rain, new Look { Wind = 1.9f, Rain = 0.65f, Clouds = 1f, Dark = 0.55f, Fog = 0.6f, Sun = 0.35f } },
        { EKind.Storm, new Look { Wind = 3.8f, Rain = 1f, Clouds = 1f, Dark = 0.85f, Fog = 0.5f, Sun = 0.22f } },
        { EKind.Snow, new Look { Wind = 0.8f, Snow = 1f, Clouds = 0.9f, Dark = 0.05f, Fog = 0.55f, Sun = 0.7f } },
        { EKind.Fog, new Look { Wind = 0.4f, Clouds = 0.7f, Dark = 0.15f, Fog = 0.24f, Sun = 0.5f } },
        // No air: no wind, clouds, crickets or fireflies.
        { EKind.Space, new Look { Fog = 1f, Sun = 1f } }
    };

    private static readonly int windId = Shader.PropertyToID("_Wind"), cloudsId = Shader.PropertyToID("_Clouds"), wetId = Shader.PropertyToID("_Wet"), snowId = Shader.PropertyToID("_Snow");
    private static readonly int roofId = Shader.PropertyToID("_RoofMap"), areaId = Shader.PropertyToID("_RoofArea"), pusherId = Shader.PropertyToID("_Pusher"), amountId = Shader.PropertyToID("_Amount");

    /// <summary>How strong the sun is on a clear day.</summary>
    public float SunPower { set => sunPower = value; }

    private Look look;
    private Vector2 direction;
    private float travelled, gust, wet, flash, nextFlash, thunderIn = -1f, sunPower;
    private float fogStart, fogEnd;
    private Color fogColor, sky, side, ground;
    private Texture2D roofs;
    private readonly List<Object> made = new List<Object>();
    private AudioSource rainSound, windSound;

    /// <summary>How well people see: worse in rain, fog and storms.</summary>
    public static float Visibility
    {
        get
        {
            if (Current == null || Current.Indoors) return 1f;
            switch (Current.Kind)
            {
                case EKind.Fog: return 0.6f;
                case EKind.Storm: return 0.7f;
                case EKind.Rain: case EKind.Snow: return 0.85f;
                default: return 1f;
            }
        }
    }

    /// <summary>How well people hear: rain covers footsteps.</summary>
    public static float Hearing => Current == null ? 1f : Current.look.Rain > 0f ? 1f - 0.5f * Current.look.Rain : 1f;

    private void Awake() => Current = this;

    private void Start()
    {
        fogStart = RenderSettings.fogStartDistance;
        fogEnd = RenderSettings.fogEndDistance;
        fogColor = RenderSettings.fogColor;
        sky = RenderSettings.ambientSkyColor;
        side = RenderSettings.ambientEquatorColor;
        ground = RenderSettings.ambientGroundColor;
        if (Sun != null) sunPower = Sun.intensity;
        if (Night && !Indoors)
        {
            // Dark, but never so dark that you cannot see where you walk.
            float lift = Mathf.Max(1f, 0.46f / Mathf.Max(0.05f, sky.maxColorComponent));
            sky *= lift; side *= lift; ground *= lift;
            sunPower = Mathf.Max(sunPower, 0.6f);
        }
        float angle = Random.value * 2f * Mathf.PI;
        direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

        MapRoofs();
        rainSound = Loop(Ambience.Rain());
        windSound = Loop(Ambience.Wind());
        AudioSource life = Loop(Night ? Ambience.Crickets() : Ambience.Birds());
        life.volume = Kinds[0] == EKind.Space ? 0f : Indoors ? 0.02f : 0.10f;

        string key = "Played " + gameObject.scene.name;
        bool again = PlayerPrefs.GetInt(key, 0) > 0;
        PlayerPrefs.SetInt(key, 1);
        Set(again ? Kinds[Random.Range(0, Kinds.Length)] : Kinds[0]);
    }

    private void OnDestroy()
    {
        if (Current != this) return;
        Current = null;
        // Leave nothing behind for the next scene, or for the editor.
        Shader.SetGlobalVector(windId, Vector4.zero);
        Shader.SetGlobalVector(cloudsId, Vector4.zero);
        Shader.SetGlobalVector(areaId, Vector4.zero);
        Shader.SetGlobalFloat(wetId, 0f);
        Shader.SetGlobalFloat(snowId, 0f);
        foreach (Object o in made) Destroy(o);
    }

    public void Set(EKind kind)
    {
        Kind = kind;
        look = looks[kind];
        foreach (Transform child in transform) Destroy(child.gameObject);

        float light = Mathf.Lerp(1f, look.Sun, 0.55f);
        RenderSettings.ambientSkyColor = sky * light;
        RenderSettings.ambientEquatorColor = side * light;
        RenderSettings.ambientGroundColor = ground * light;
        Color grey = new Color(0.62f, 0.66f, 0.70f) * fogColor.maxColorComponent;
        RenderSettings.fogColor = Color.Lerp(fogColor, grey, Mathf.Max(look.Dark, kind == EKind.Snow || kind == EKind.Fog ? 0.7f : 0f)) * (1f - 0.4f * look.Dark);
        RenderSettings.fogStartDistance = kind == EKind.Fog ? 4f : fogStart * look.Fog;
        RenderSettings.fogEndDistance = fogEnd * look.Fog;
        if (Sun != null)
        {
            Sun.intensity = sunPower * look.Sun;
            Sun.shadowStrength = Mathf.Lerp(0.35f, 0.78f, look.Sun);
        }
        wet = look.Rain;
        Shader.SetGlobalFloat(snowId, look.Snow);

        if (look.Rain > 0f) Fall(2600, look.Rain, new Color(0.78f, 0.86f, 0.94f, 0.30f), new Color(0.90f, 0.95f, 1f, 0.22f), new Vector2(0.007f, 0.34f), new Vector4(11f, 0f, 0f, 0f), false);
        if (look.Snow > 0f) Fall(2600, 1f, new Color(1f, 1f, 1f, 0.95f), new Color(0.92f, 0.96f, 1f, 0.8f), new Vector2(0.022f, 0.022f), new Vector4(1.15f, 0.7f, 0.6f, 0f), false);
        if (look.Wind > 1.5f && look.Rain < 0.9f && look.Snow == 0f && !Night) Fall(130, 0.35f * look.Wind, new Color(0.56f, 0.60f, 0.26f, 1f), new Color(0.80f, 0.56f, 0.22f, 1f), new Vector2(0.050f, 0.085f), new Vector4(0.9f, 1.3f, 5f, 0f), false);
        if (Night && look.Rain == 0f && look.Snow == 0f && kind != EKind.Space) Fall(170, 1f, new Color(1f, 0.95f, 0.35f, 1f), new Color(0.75f, 1f, 0.4f, 1f), new Vector2(0.030f, 0.030f), new Vector4(0.03f, 1.6f, 0f, 1.7f), true);
        if (kind == EKind.Sunny && !Night) Fall(220, 1f, new Color(1f, 0.98f, 0.85f, 0.42f), new Color(1f, 1f, 1f, 0.28f), new Vector2(0.010f, 0.010f), new Vector4(0.05f, 1.1f, 0f, 0f), true);
    }

    private void Update()
    {
        float t = Time.time;
        gust = look.Wind * (0.75f + 0.5f * Mathf.PerlinNoise(t * 0.16f, 3f));
        travelled += (1.2f + gust * 1.7f) * Time.deltaTime;
        Shader.SetGlobalVector(windId, new Vector4(direction.x, direction.y, gust, travelled));
        Shader.SetGlobalFloat(wetId, wet);

        if (Kind == EKind.Storm) Lightning();
        flash = Mathf.MoveTowards(flash, 0f, Time.deltaTime * 3.2f);
        float flicker = flash > 0f ? flash * (0.6f + 0.4f * Mathf.Sin(t * 70f)) : 0f;
        Shader.SetGlobalVector(cloudsId, new Vector4(look.Clouds, look.Dark, flicker, 0f));
        if (Sun != null && Kind == EKind.Storm) Sun.intensity = sunPower * look.Sun + flicker * 2.2f;

        PlayerController player = PlayerController.Instance;
        if (player != null) Shader.SetGlobalVector(pusherId, player.transform.position);

        bool roofed = Indoors || Roofed();
        rainSound.volume = Mathf.MoveTowards(rainSound.volume, look.Rain * (roofed ? 0.10f : 0.30f), Time.deltaTime * 0.6f);
        windSound.volume = Mathf.MoveTowards(windSound.volume, Mathf.Clamp01(gust * 0.05f) * (roofed ? 0.25f : 1f), Time.deltaTime * 0.6f);
    }

    private void Lightning()
    {
        nextFlash -= Time.deltaTime;
        if (nextFlash <= 0f)
        {
            nextFlash = Random.Range(6f, 17f);
            flash = Random.Range(0.6f, 1f);
            thunderIn = Random.Range(0.5f, 2.4f);
        }
        if (thunderIn < 0f) return;
        thunderIn -= Time.deltaTime;
        if (thunderIn < 0f) rainSound.PlayOneShot(Ambience.Thunder(), 2.2f);
    }

    private AudioSource Loop(AudioClip clip)
    {
        var source = gameObject.AddComponent<AudioSource>();
        source.clip = clip;
        source.loop = true;
        source.volume = 0f;
        source.Play();
        return source;
    }

    // ------------------------------------------------------------ roofs
    private bool Roofed()
    {
        if (roofs == null || Camera.main == null) return false;
        Vector3 eye = Camera.main.transform.position;
        return roofs.GetPixelBilinear((eye.x - Map.x) / Map.width, (eye.z - Map.y) / Map.height).r > eye.y;
    }

    /// <summary>Looks down on the map once, so rain, snow and puddles know what is under a roof.</summary>
    private void MapRoofs()
    {
        const float cell = 0.5f;
        int w = Mathf.CeilToInt(Map.width / cell), h = Mathf.CeilToInt(Map.height / cell);
        var heights = new float[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                var from = new Vector3(Map.x + (x + 0.5f) * cell, 30f, Map.y + (y + 0.5f) * cell);
                bool hit = Physics.Raycast(from, Vector3.down, out RaycastHit found, 29f, Vision.BlockingMask, QueryTriggerInteraction.Ignore);
                heights[y * w + x] = hit && found.point.y > 2.2f ? found.point.y : -100f;
            }
        roofs = new Texture2D(w, h, TextureFormat.RFloat, false, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Point };
        roofs.SetPixelData(heights, 0);
        roofs.Apply();
        made.Add(roofs);
        Shader.SetGlobalTexture(roofId, roofs);
        Shader.SetGlobalVector(areaId, new Vector4(Map.x, Map.y, 1f / Map.width, 1f / Map.height));
    }

    // ------------------------------------------------------------ things in the air
    private void Fall(int count, float amount, Color a, Color b, Vector2 size, Vector4 speed, bool glows)
    {
        if (PlayerController.IsTouch) count /= 2;
        var positions = new Vector3[count * 4];
        var corners = new Vector2[count * 4];
        var picks = new Vector2[count * 4];
        var indices = new int[count * 6];
        for (int i = 0; i < count; i++)
        {
            var seed = new Vector3(Random.value, Random.value, Random.value);
            var pick = new Vector2((i + 0.5f) / count, Random.value);
            for (int k = 0; k < 4; k++)
            {
                positions[i * 4 + k] = seed;
                corners[i * 4 + k] = new Vector2(k == 0 || k == 3 ? -1f : 1f, k < 2 ? -1f : 1f);
                picks[i * 4 + k] = pick;
            }
            int[] order = { 0, 1, 2, 0, 2, 3 };
            for (int k = 0; k < 6; k++) indices[i * 6 + k] = i * 4 + order[k];
        }
        var mesh = new Mesh { vertices = positions, uv = corners, uv2 = picks, triangles = indices, bounds = new Bounds(Vector3.zero, Vector3.one * 2000f) };
        var material = new Material(FallingTemplate);
        material.SetColor("_Color", a);
        material.SetColor("_Color2", b);
        material.SetVector("_Size", size);
        material.SetVector("_Speed", speed);
        material.SetFloat(amountId, amount);
        material.SetFloat("_Blend", glows ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha);
        made.Add(mesh);
        made.Add(material);

        var part = new GameObject("Falling");
        part.transform.SetParent(transform, false);
        part.AddComponent<MeshFilter>().sharedMesh = mesh;
        var shown = part.AddComponent<MeshRenderer>();
        shown.sharedMaterial = material;
        shown.shadowCastingMode = ShadowCastingMode.Off;
        shown.receiveShadows = false;
    }
}
