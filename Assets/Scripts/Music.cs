using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// The soundtrack. Every place has a sneaking theme; a tense layer of the same length lies on top when somebody is
/// suspicious, and an alarm swaps both for the chase. It carries on between scenes.
/// </summary>
public class Music : MonoBehaviour
{
    private const string Key = "Music";

    public static bool On
    {
        get => PlayerPrefs.GetInt(Key, 1) == 1;
        set { PlayerPrefs.SetInt(Key, value ? 1 : 0); PlayerPrefs.Save(); }
    }

    /// <summary>The radio at home is on, so the score is quiet.</summary>
    public static bool Radio;

    private static readonly Dictionary<string, string> themes = new Dictionary<string, string>
    {
        { "HauntedHouse", "spooky" }, { "Lighthouse", "spooky" }, { "JungleTemple", "spooky" }, { "Aquarium", "spooky" }, { "Treehouse", "spooky" }, { "Campsite", "spooky" },
        { "WesternTown", "western" }, { "Farm", "western" }, { "Diner", "western" }, { "Bazaar", "western" }, { "FreightYard", "western" }, { "PetrolStation", "western" }, { "ConstructionSite", "western" },
        { "Beach", "tropic" }, { "PirateShip", "tropic" }, { "CruiseShip", "tropic" }, { "SwimmingPool", "tropic" }, { "Zoo", "tropic" }, { "FishingPier", "tropic" }, { "LemonadeLane", "tropic" }, { "GardenCentre", "tropic" },
        { "MoonBase", "space" }, { "SpaceCentre", "space" }, { "VolcanoLair", "space" }, { "ArcadeHall", "space" }, { "ArcticBase", "space" }, { "Factory", "space" }, { "Warehouse", "space" },
        { "Castle", "grand" }, { "Museum", "grand" }, { "Mansion", "grand" }, { "Theatre", "grand" }, { "Library", "grand" }, { "ToyShop", "grand" }, { "SkiLodge", "grand" }, { "PizzaPlace", "grand" }, { "Bakery", "grand" },
        { "Junkyard", "western" }, { "Vineyard", "grand" }, { "Circus", "tropic" }, { "SubwayStation", "space" }, { "TvStation", "space" },
        { "GrandHotel", "grand" }, { "OilRig", "western" }, { "Submarine", "spooky" }, { "CheeseCave", "spooky" },
        { "ChristmasMarket", "grand" }, { "RaceTrack", "western" }, { "CanalCity", "grand" }, { "HotSprings", "tropic" }, { "DinoPark", "tropic" },
        { "Pyramid", "spooky" }, { "WizardSchool", "spooky" }, { "Airship", "grand" }, { "Atlantis", "space" }, { "GiantsKitchen", "grand" }
    };

    private AudioSource sneak, tense, chase, home;
    private float tension;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Begin()
    {
        Radio = false;
        var made = new GameObject("Music");
        DontDestroyOnLoad(made);
        made.AddComponent<Music>();
    }

    private void Awake()
    {
        sneak = Track(null);
        tense = Track("music_tense");
        chase = Track("music_chase");
        home = Track("music_home");
        SceneManager.sceneLoaded += Arrive;
        Arrive(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private void OnDestroy() => SceneManager.sceneLoaded -= Arrive;

    private AudioSource Track(string clip)
    {
        var source = gameObject.AddComponent<AudioSource>();
        source.loop = true;
        source.volume = 0f;
        source.playOnAwake = false;
        source.priority = 0;
        if (clip != null) source.clip = Sfx.Get(clip);
        return source;
    }

    private void Arrive(Scene scene, LoadSceneMode mode)
    {
        Radio = false;
        if (Home.Instance != null || scene.name == "Menu") return;
        AudioClip theme = Sfx.Get("music_" + (themes.TryGetValue(scene.name, out string name) ? name : "jazz"));
        // Both layers start on the same beat.
        double when = AudioSettings.dspTime + 0.15;
        sneak.Stop();
        tense.Stop();
        sneak.clip = theme;
        sneak.volume = tense.volume = 0f;
        sneak.PlayScheduled(when);
        tense.PlayScheduled(when);
    }

    private void Update()
    {
        GameManager game = GameManager.Instance;
        AlertSystem alert = AlertSystem.Instance;
        bool on = On && game != null, atHome = Home.Instance != null;
        bool running = game != null && (game.State == GameManager.EState.Playing || game.State == GameManager.EState.Paused);
        bool wanted = running && alert != null && alert.Level == AlertSystem.ELevel.Alarm || game != null && game.IsEscaping && running;
        bool heightened = running && alert != null && alert.Level == AlertSystem.ELevel.Heightened;
        float duck = game != null && game.State == GameManager.EState.Paused ? 0.4f : 1f;

        tension = Mathf.MoveTowards(tension, heightened ? 1f : 0f, Time.unscaledDeltaTime * 0.6f);
        Fade(home, on && atHome ? (Radio ? 0f : 0.30f) * duck : 0f, 0.35f);
        Fade(sneak, on && !atHome && running && !wanted ? 0.27f * duck : 0f, wanted ? 0.9f : 0.3f);
        Fade(tense, on && !atHome && running && !wanted ? 0.34f * tension * duck : 0f, 0.6f);
        if (wanted && chase.volume < 0.01f && on) { chase.Stop(); chase.time = 0f; }
        Fade(chase, on && !atHome && wanted ? 0.32f * duck : 0f, wanted ? 1.2f : 0.25f);
    }

    private static void Fade(AudioSource source, float to, float speed)
    {
        source.volume = Mathf.MoveTowards(source.volume, to, Time.unscaledDeltaTime * speed);
        if (source.clip == null) return;
        // The two layers keep running silently, so they never lose each other.
        if (to > 0f && !source.isPlaying) source.Play();
    }
}
