using System.Collections.Generic;
using UnityEngine;

/// <summary>Sparks, puffs of smoke and camera shake, and the glint on whatever the thief still has to steal.</summary>
public class Effects : MonoBehaviour
{
    private static Effects current;
    private ParticleSystem sparks, puffs;
    private float nextGlint, nextSteam, shake;
    private readonly List<AisleStocker.Spot> near = new List<AisleStocker.Spot>();
    private Transform pot;

    public static readonly Color Gold = new Color(1f, 0.80f, 0.30f), Smoke = new Color(0.62f, 0.60f, 0.58f), Spray = new Color(0.86f, 0.94f, 0.98f);

    private static Effects Current
    {
        get
        {
            if (current == null) current = new GameObject("Effects").AddComponent<Effects>();
            return current;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Begin()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= Wake;
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += Wake;
        // The first scene is already there.
        _ = Current;
    }

    private static void Wake(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode) => _ = Current;

    private void Awake()
    {
        current = this;
        sparks = Make("Spark", 300);
        puffs = Make("Puff", 200);
    }

    private ParticleSystem Make(string material, int most)
    {
        var made = new GameObject(material);
        made.transform.SetParent(transform);
        var system = made.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = system.main;
        main.playOnAwake = false;
        main.maxParticles = most;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.useUnscaledTime = false;
        ParticleSystem.EmissionModule emission = system.emission;
        emission.enabled = false;
        ParticleSystem.ShapeModule shape = system.shape;
        shape.enabled = false;
        bool star = material == "Spark";
        ParticleSystem.SizeOverLifetimeModule size = system.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, star ? new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.25f, 1f), new Keyframe(1f, 0f)) : AnimationCurve.EaseInOut(0f, 0.4f, 1f, 1.6f));
        ParticleSystem.ColorOverLifetimeModule colour = system.colorOverLifetime;
        colour.enabled = true;
        var fade = new Gradient();
        fade.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[] { new GradientAlphaKey(star ? 1f : 0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0f, 1f) });
        colour.color = fade;
        var shown = made.GetComponent<ParticleSystemRenderer>();
        shown.sharedMaterial = Resources.Load<Material>(material);
        shown.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        shown.receiveShadows = false;
        system.Play();
        return system;
    }

    // ------------------------------------------------------------ to call
    public static void Sparkle(Vector3 at, Color color, int count = 12, float speed = 1.3f)
    {
        for (int i = 0; i < count; i++)
            Current.sparks.Emit(new ParticleSystem.EmitParams
            {
                position = at + Random.insideUnitSphere * 0.08f,
                velocity = Random.onUnitSphere * speed * Random.Range(0.4f, 1f) + Vector3.up * speed * 0.5f,
                startColor = color,
                startSize = Random.Range(0.05f, 0.12f),
                startLifetime = Random.Range(0.35f, 0.7f),
                rotation = Random.Range(0f, 90f)
            }, 1);
    }

    public static void Puff(Vector3 at, Vector3 velocity, float size, Color color, float seconds = 1.2f, float cover = 0.5f)
    {
        color.a = cover;
        Current.puffs.Emit(new ParticleSystem.EmitParams
        {
            position = at,
            velocity = velocity + Random.insideUnitSphere * size * 0.4f,
            startColor = color,
            startSize = size * Random.Range(0.7f, 1.3f),
            startLifetime = seconds * Random.Range(0.7f, 1.2f),
            rotation = Random.Range(0f, 360f)
        }, 1);
    }

    /// <summary>1 is a fright, 0.3 a bump.</summary>
    public static void Shake(float amount)
    {
        if (Atmosphere.On) Current.shake = Mathf.Max(Current.shake, amount);
    }

    /// <summary>How far the shaking turns the camera right now, in degrees.</summary>
    public static Vector3 ShakeNow
    {
        get
        {
            if (current == null || current.shake <= 0f) return Vector3.zero;
            float t = Time.time * 24f, power = current.shake * current.shake * 3.2f;
            return new Vector3(Mathf.PerlinNoise(t, 0f) - 0.5f, Mathf.PerlinNoise(0f, t) - 0.5f, Mathf.PerlinNoise(t, t) - 0.5f) * power;
        }
    }

    // ------------------------------------------------------------ by itself
    private void Update()
    {
        shake = Mathf.MoveTowards(shake, 0f, Time.deltaTime * 1.7f);
        PlayerController player = PlayerController.Instance;
        if (player == null || !Atmosphere.On) return;
        if (GameManager.Instance != null && GameManager.Instance.State == GameManager.EState.Playing) Glints(player);
        else if (Home.Instance != null) Steam();
    }

    private void Glints(PlayerController player)
    {
        if (Time.time < nextGlint || AisleStocker.Instance == null) return;
        nextGlint = Time.time + 0.13f;
        GameManager game = GameManager.Instance;
        Vector3 eye = player.EyePosition;
        near.Clear();
        foreach (AisleStocker.Spot spot in AisleStocker.Instance.Spots)
        {
            if (spot.IsEmpty || (spot.Position - eye).sqrMagnitude > 15f * 15f || !game.StillNeeds(spot.Item)) continue;
            near.Add(spot);
        }
        if (near.Count == 0) return;
        AisleStocker.Spot one = near[Random.Range(0, near.Count)];
        Vector3 toEye = (eye - one.Position).normalized, side = Vector3.Cross(Vector3.up, toEye);
        sparks.Emit(new ParticleSystem.EmitParams
        {
            position = one.Position + Vector3.up * Random.Range(0.05f, 0.32f) + side * Random.Range(-0.12f, 0.12f) + toEye * 0.16f,
            velocity = Vector3.up * 0.08f,
            startColor = Gold,
            startSize = Random.Range(0.08f, 0.15f),
            startLifetime = 0.75f,
            rotation = Random.Range(-20f, 20f)
        }, 1);
    }

    private void Steam()
    {
        if (Time.time < nextSteam) return;
        nextSteam = Time.time + 0.22f;
        if (pot == null)
        {
            foreach (HomeThing thing in FindObjectsByType<HomeThing>()) if (thing.Kind == HomeThing.EKind.Stove) pot = thing.transform;
            if (pot == null) return;
        }
        Puff(pot.TransformPoint(PotPlace), Vector3.up * 0.34f, 0.24f, Color.white, 1.9f, 0.95f);
    }

    /// <summary>Where the pot stands on the stove.</summary>
    public static Vector3 PotPlace = new Vector3(-0.46f, 1.06f, -0.14f);
}
