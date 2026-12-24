using System.Collections.Generic;
using SnackShack.Online;
using SnackShack.Shared;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>Runs the mission loop: mission screen, playing, passed or jailed.</summary>
public class GameManager : MonoBehaviour
{
    public enum EState { Menu, Home, Playing, Paused, Won, Lost }

    public static GameManager Instance { get; private set; }
    public static bool IsPlaying => Instance == null || Instance.State == EState.Playing || Instance.State == EState.Home;

    // Survives the scene reload used by Retry and Next mission.
    private static int pendingMission = -1;

    [SerializeField] private Mission[] missions;
    [SerializeField] private Inventory inventory;
    [SerializeField] private NPCGenerator npcGenerator;
    [SerializeField] private AisleStocker aisleStocker;

    public EState State { get; private set; } = EState.Menu;
    public Mission[] Missions => missions;
    public Mission Mission { get; private set; }
    public int MissionIndex { get; private set; } = -1;
    public float TimeLeft { get; private set; }
    public Inventory Inventory => inventory;

    public int UnlockedMissions => Mathf.Clamp(Progress.State.Unlocked, 1, missions.Length);

    public int Cash => Progress.State.Cash;

    private GameHUD hud;
    private EState pausedFrom;

    /// <summary>The player is on the getaway vehicle: nobody can stop them now.</summary>
    public bool IsEscaping { get; set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
        pendingMission = -1;
    }

    private void Awake()
    {
        Instance = this;
        hud = gameObject.AddComponent<GameHUD>();
    }

    private void Start()
    {
        if (pendingMission >= 0)
        {
            int index = pendingMission;
            pendingMission = -1;
            Begin(index);
        }
        else if (Location.Current != null && SceneMission() >= 0)
        {
            // Pressed Play in a mission's own scene.
            Begin(SceneMission());
        }
        // Otherwise this is the apartment, and Home decides what happens.
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (Keyboard.current != null && !GameHUD.IsTyping && (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.pKey.wasPressedThisFrame))
            TogglePause();

        if (State != EState.Playing) return;

        if (Mission.TimeLimit > 0f && !IsEscaping)
        {
            TimeLeft -= Time.deltaTime;
            if (TimeLeft <= 0f)
            {
                Fail("Out of time", "You took too long and everything was locked up for the night.");
                return;
            }
        }
    }

    /// <summary>Walking around the apartment.</summary>
    public void EnterHome()
    {
        SetState(EState.Home);
        hud.HideOverlay();
    }

    /// <summary>A screen that needs the mouse, like the job board. Everything else stops.</summary>
    public void OpenMenu() => SetState(EState.Menu);

    private int SceneMission()
    {
        string scene = SceneManager.GetActiveScene().name;
        return System.Array.FindIndex(missions, m => m.Scene == scene);
    }

    /// <summary>On the list, and not enough of it hidden yet.</summary>
    public bool StillNeeds(Item item)
    {
        foreach (var objective in Mission.Objectives)
            if (objective.Item == item) return inventory.CountHidden(item) + (inventory.HandItem == item ? 1 : 0) < objective.Amount;
        return false;
    }

    /// <summary>What the player can be proud of after getting away.</summary>
    public List<string> Feats()
    {
        var feats = new List<string>();
        int needed = 0;
        foreach (var objective in Mission.Objectives) needed += objective.Amount;
        if (!WasSpotted) feats.Add("Ghost");
        if (Time.timeSinceLevelLoad < 120f) feats.Add("Speedy");
        if (inventory.HiddenItems > needed) feats.Add("Greedy");
        return feats;
    }

    /// <summary>Things to wear taken on this job. They're only the thief's after a clean getaway.</summary>
    public List<string> Prizes { get; } = new List<string>();

    /// <summary>Set once the guards have been after the player on this job.</summary>
    public bool WasSpotted { get; set; }

    public bool ObjectivesComplete()
    {
        foreach (var objective in Mission.Objectives)
            if (inventory.CountHidden(objective.Item) < objective.Amount) return false;
        return true;
    }

    /// <summary>Opens the mission's scene and starts it there.</summary>
    public void StartMission(int index)
    {
        if (Progress.Testing || Energy.Amount > 0)
        {
            string no = Progress.Do(OpKinds.Start, amount: index);
            if (no == null) Load(missions[index].Scene, index);
            else hud.Toast(no);
        }
        else hud.ShowNoSugar(index);
    }

    private void Begin(int index)
    {
        MissionIndex = index;
        Mission = missions[index];
        TimeLeft = Mission.TimeLimit;

        aisleStocker.Stock(Mission);
        npcGenerator.Spawn(Mission);
        Location place = Location.Current;
        if (place != null && place.Bag != null) place.Bag.gameObject.SetActive(Mission.HasBag);

        SetState(EState.Playing);
        hud.HideOverlay();
        hud.Toast(place != null && place.Getaway != null ? $"{Mission.Title}. Take what you came for, then: {place.Getaway.Hint}" : Mission.Title);
    }

    public void Pass()
    {
        if (State != EState.Playing) return;

        // Refused when the mission's scene was played by itself in the editor.
        string no = Progress.Do(OpKinds.Pass, amount: MissionIndex, loot: new List<string>(Prizes));
        if (no != null) Debug.Log("Not paid: " + no);
        SetState(EState.Won);
        Sfx.Win();
        Sfx.Play("cash", 0.45f);
        hud.ShowResult(true, "Mission passed", $"Clean getaway! You now have ${Cash}.", MissionIndex + 1 < missions.Length);
    }

    public void Fail(string title, string reason)
    {
        if (State != EState.Playing) return;

        SetState(EState.Lost);
        Sfx.Play("caught", 0.7f);
        Sfx.Lose();
        hud.ShowResult(false, title, reason, false);
    }

    public bool TrySpend(int amount)
    {
        return Progress.Do(OpKinds.Spend, amount: amount) == null;
    }

    public void TogglePause()
    {
        if (State == EState.Menu)
        {
            // Leave the job board, the laptop or the wardrobe.
            if (Home.Instance != null && !Home.Instance.IsBusy) EnterHome();
        }
        else if (State == EState.Playing || State == EState.Home)
        {
            pausedFrom = State;
            SetState(EState.Paused);
            hud.ShowPause();
        }
        else if (State == EState.Paused)
        {
            SetState(pausedFrom);
            hud.HideOverlay();
        }
    }

    public void Quit()
    {
        PlayerPrefs.Save();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void Retry() => StartMission(MissionIndex);
    public void NextMission() => StartMission(MissionIndex + 1);
    public void ReturnToMissions() => Load(MenuScene, -1);

    private const string MenuScene = "Menu";

    private void Load(string scene, int missionIndex)
    {
        pendingMission = missionIndex;
        Time.timeScale = 1f;
        SceneManager.LoadScene(scene);
    }

    private void SetState(EState state)
    {
        State = state;
        bool playing = state == EState.Playing || state == EState.Home;
        Time.timeScale = playing ? 1f : 0f;

        bool lockCursor = playing && !PlayerController.IsTouch;
        Cursor.lockState = lockCursor ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !lockCursor;
    }
}
