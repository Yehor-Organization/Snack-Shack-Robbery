using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Builds and updates the mission screen, objectives, prompts and result screens.</summary>
public partial class GameHUD : MonoBehaviour
{
    public static GameHUD Instance { get; private set; }

    // Printed grocery-flyer colours
    private static readonly Color Ink = new Color32(42, 28, 20, 255);
    private static readonly Color Paper = new Color32(255, 243, 214, 255);
    private static readonly Color Kraft = new Color32(205, 170, 120, 255);
    private static readonly Color Mustard = new Color32(242, 179, 43, 255);
    private static readonly Color Tomato = new Color32(226, 59, 46, 255);
    private static readonly Color Leaf = new Color32(122, 184, 92, 255);
    private static readonly Color Sea = new Color32(44, 122, 140, 255);
    private static readonly Color Orange = new Color32(240, 130, 40, 255);

    private class ObjectiveRow
    {
        public Mission.Objective Objective;
        public TextMeshProUGUI Count;
        public Image Background;
        public GameObject Check;
        public UIAnim Anim;
        public int Shown = -1;
    }

    private readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
    private TMP_FontAsset titleFont;
    private TMP_FontAsset bodyFont;

    private Transform root;
    private GameObject playUI;
    private GameObject overlay;

    private RectTransform objectivesPanel;
    private readonly List<ObjectiveRow> rows = new List<ObjectiveRow>();
    private Mission shownMission;
    private TextMeshProUGUI objectiveHint;

    private TextMeshProUGUI cash;
    private TextMeshProUGUI timer;
    private GameObject timerPill;
    private Image timerBackground;

    private GameObject statusPill;
    private Image statusBackground;
    private Image statusIcon;
    private TextMeshProUGUI status;
    private UIAnim statusAnim;
    private Image vignette;

    private GameObject promptPill;
    private TextMeshProUGUI prompt;
    private GameObject toastBanner;
    private TextMeshProUGUI toast;
    private CanvasGroup toastGroup;
    private UIAnim toastAnim;
    private GameObject progress;
    private Image progressRing;
    private PlayerInteraction interaction;
    private GameObject promptKey;

    private RectTransform hintsPanel;
    private readonly List<string> hints = new List<string>();
    private string shownHints = "";
    private float movedFor;

    private float toastUntil;
    private float progressStart;
    private float progressLength;

    private void Awake()
    {
        Instance = this;
        titleFont = Resources.Load<TMP_FontAsset>("HUD/SnackCut SDF");
        bodyFont = Resources.Load<TMP_FontAsset>("Fonts & Materials/Oswald Bold SDF");
        AudioListener.volume = SoundOn ? 1f : 0f;
        Build();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Update()
    {
        GameManager game = GameManager.Instance;
        bool atHome = game.State == GameManager.EState.Home, playing = game.State == GameManager.EState.Playing;
        playUI.SetActive(playing || atHome);
        ShowOldUI(playing || atHome && PlayerController.IsTouch);
        if (!playing && !atHome) return;

        objectivesPanel.gameObject.SetActive(playing);
        if (playing)
        {
            UpdateObjectives(game);
            UpdateStatus();
        }
        else
        {
            statusPill.SetActive(false);
            vignette.color = Color.clear;
        }
        UpdateHints(game);

        cash.text = game.Cash.ToString();
        timerPill.SetActive(playing && game.Mission.TimeLimit > 0f);
        timer.text = $"{(int)game.TimeLeft / 60}:{(int)game.TimeLeft % 60:00}";
        timerBackground.color = game.TimeLeft < 30f ? Tomato : Paper;

        if (interaction == null) interaction = PlayerController.Instance.GetComponent<PlayerInteraction>();
        bool hasPrompt = interaction != null && interaction.Prompt.Length > 0;
        promptPill.SetActive(hasPrompt);
        if (hasPrompt) prompt.text = interaction.Prompt;

        float toastLeft = toastUntil - Time.time;
        toastBanner.SetActive(toastLeft > 0f);
        toastGroup.alpha = Mathf.Clamp01(toastLeft * 3f);

        float done = progressLength > 0f ? (Time.time - progressStart) / progressLength : 1f;
        progress.SetActive(done < 1f);
        progressRing.fillAmount = done;
    }

    private readonly List<Canvas> oldUI = new List<Canvas>();
    private bool oldUIShown = true;

    /// <summary>Pockets are only useful on a job, but touch screens need the joystick at home too.</summary>
    private void ShowOldUI(bool show)
    {
        if (show == oldUIShown) return;
        oldUIShown = show;
        if (oldUI.Count == 0)
            foreach (Canvas canvas in FindObjectsByType<Canvas>())
                if (canvas.isRootCanvas && canvas.renderMode != RenderMode.WorldSpace && canvas.transform != root) oldUI.Add(canvas);
        foreach (Canvas canvas in oldUI) if (canvas != null) canvas.enabled = show;
    }

    private void UpdateObjectives(GameManager game)
    {
        if (shownMission != game.Mission) BuildObjectives(game.Mission);

        foreach (ObjectiveRow row in rows)
        {
            int have = Mathf.Min(game.Inventory.CountHidden(row.Objective.Item), row.Objective.Amount);
            if (have == row.Shown) continue;

            bool complete = have >= row.Objective.Amount;
            row.Count.text = $"{have}/{row.Objective.Amount}";
            row.Background.color = complete ? Leaf : Paper;
            row.Check.SetActive(complete);
            if (row.Shown >= 0) row.Anim.Replay();
            row.Shown = have;
        }

        bool ready = game.ObjectivesComplete();
        objectiveHint.text = !ready ? "Steal and hide" : Location.Current != null && Location.Current.Getaway != null ? Location.Current.Getaway.Hint : "Get out!";
        objectiveHint.color = ready ? Mustard : Paper;
    }

    private void UpdateStatus()
    {
        AlertSystem alert = AlertSystem.Instance;
        PlayerController player = PlayerController.Instance;
        Color edge = Color.clear;

        if (alert.Suspect != null) SetStatus("They're after someone else!", "shield", Sea, 0f);
        else if (alert.PlayerWanted)
        {
            SetStatus("Alarm! Run!", "shield", Tomato, 0.05f);
            edge = new Color(1f, 0.1f, 0.05f, 0.24f + Mathf.Sin(Time.time * 7f) * 0.08f);
        }
        else if (player.IsSuspicious)
        {
            SetStatus("Looking guilty", "eye", Orange, 0.03f);
            edge = new Color(1f, 0.55f, 0.1f, 0.2f);
        }
        else if (alert.Level == AlertSystem.ELevel.Heightened) SetStatus("They're on edge", "shield", Mustard, 0f);
        else if (alert.SeenByCamera) SetStatus("On camera", "eye", Mustard, 0f);
        else if (player.IsHidden)
        {
            SetStatus("Hidden", "crouch", Sea, 0f);
            edge = new Color(0.05f, 0.09f, 0.03f, 0.85f);
        }
        else if (player.IsCrouching)
        {
            SetStatus("Sneaking", "crouch", Ink, 0f);
            edge = new Color(0.08f, 0.05f, 0.03f, 0.7f);
        }
        else statusPill.SetActive(false);

        vignette.color = Color.Lerp(vignette.color, edge, Time.deltaTime * 8f);
    }

    private void SetStatus(string text, string icon, Color color, float pulse)
    {
        statusPill.SetActive(true);
        if (status.text != text) statusAnim.Replay();
        bool bright = color.grayscale > 0.6f;
        status.text = text;
        status.color = bright ? Ink : Paper;
        statusIcon.sprite = Icon(icon);
        statusIcon.color = status.color;
        statusBackground.color = color;
        statusAnim.Pulse = pulse;
    }

    public void Toast(string message)
    {
        toast.text = message;
        // As tall as the message needs.
        toastBanner.GetComponent<RectTransform>().sizeDelta = new Vector2(620f, Mathf.Max(58f, toast.GetPreferredValues(message, 620f - 40f, 0f).y + 26f));
        toastUntil = Time.time + 4f;
        toastAnim.Replay();
    }

    public void ShowProgress(string text, float seconds)
    {
        progressStart = Time.time;
        progressLength = seconds;
    }

    // ------------------------
    // MISSION SCREEN
    // ------------------------
    private const int CardsPerPage = 5;

    /// <summary>The job board, up close.</summary>
    public void ShowMissions()
    {
        GameManager game = GameManager.Instance;
        game.OpenMenu();

        OpenOverlay(null);
        Image frame = AddImage(overlay.transform, "panel", new Color32(92, 58, 34, 255), true);
        Place(frame.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1262f, 690f));
        Image cork = AddImage(frame.transform, "panel", new Color32(196, 148, 92, 255), false);
        Place(cork.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1230f, 658f));

        TextMeshProUGUI title = AddTitle(overlay.transform, "Jobs", 84, Paper);
        Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -32f), new Vector2(500f, 92f));
        title.transform.localRotation = Quaternion.Euler(0f, 0f, -1.5f);
        Animate(title.gameObject, 0f);
        AddCashPill(overlay.transform, new Vector2(0f, 1f), new Vector2(48f, -50f)).text = game.Cash.ToString();
        AddSugarPill(overlay.transform, new Vector2(1f, 1f), new Vector2(-48f, -50f));

        // Every job on one long board: roll the wheel, drag, or use the bar.
        const float width = 222f, gap = 12f, rowHeight = 418f, viewHeight = 484f;
        Image view = AddImage(overlay.transform, null, Color.clear, true);
        Place(view.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -124f), new Vector2(1212f, viewHeight));
        view.gameObject.AddComponent<RectMask2D>();
        int rows = (game.Missions.Length + CardsPerPage - 1) / CardsPerPage;
        var board = (RectTransform)new GameObject("Board", typeof(RectTransform)).transform;
        board.SetParent(view.transform, false);
        board.anchorMin = board.anchorMax = board.pivot = new Vector2(0.5f, 1f);
        board.sizeDelta = new Vector2(1212f, rows * rowHeight + 16f);

        int now = (game.UnlockedMissions - 1) / CardsPerPage;
        string[] parts = { "Small time", "Sticky fingers", "Regular customer", "Getting bolder", "Out of town", "After dark", "Showtime", "Wanted", "Master thief", "Legend" };
        for (int row = 0; row < rows; row++)
        {
            float top = -row * rowHeight;
            TextMeshProUGUI part = AddTitle(board, parts[Mathf.Min(row, parts.Length - 1)], 36, row <= now ? Tomato : Ink);
            Place(part.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, top - 4f), new Vector2(600f, 42f));
            int first = row * CardsPerPage, count = Mathf.Min(CardsPerPage, game.Missions.Length - first);
            for (int i = 0; i < count; i++)
                AddMissionCard(board, first + i, new Vector2((i - (count - 1) * 0.5f) * (width + gap) - 8f, top - 84f), new Vector2(width, 318f), row == now ? 0.06f + i * 0.05f : 0f);
        }

        Image track = AddImage(overlay.transform, "panel", new Color32(92, 58, 34, 255), true);
        Place(track.rectTransform, new Vector2(0.5f, 1f), new Vector2(597f, -128f), new Vector2(16f, viewHeight - 8f));
        Image handle = AddImage(track.transform, "panel", Mustard, true);
        Stretch(handle.rectTransform);
        var bar = track.gameObject.AddComponent<Scrollbar>();
        bar.handleRect = handle.rectTransform;
        bar.targetGraphic = handle;
        bar.navigation = new Navigation { mode = Navigation.Mode.None };
        bar.direction = Scrollbar.Direction.BottomToTop;

        var scroll = view.gameObject.AddComponent<ScrollRect>();
        scroll.content = board;
        scroll.viewport = view.rectTransform;
        scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 34f;
        scroll.decelerationRate = 0.08f;
        scroll.verticalScrollbar = bar;
        board.anchoredPosition = new Vector2(0f, Mathf.Min(now * rowHeight, board.sizeDelta.y - viewHeight));

        AddButton(overlay.transform, "Step back", Mustard, new Vector2(0f, 36f), new Vector2(240f, 60f), game.EnterHome, 0.2f);
    }

    // ------------------------
    // SUGAR AND ADS
    // ------------------------
    private void AddSugarPill(Transform parent, Vector2 anchor, Vector2 position)
    {
        AddPill(parent, anchor, position, new Vector2(176f, 50f), "sugar", Color.white, out TextMeshProUGUI text);
        text.fontSize = 22f;
        Live(text, () => Energy.Amount + "/" + Energy.Max + (Energy.Wait > 0 ? "  " + Clock(Energy.Wait) : ""));
    }

    private static string Clock(int seconds) => seconds / 60 + ":" + (seconds % 60).ToString("00");

    private static void Live(TextMeshProUGUI text, System.Func<string> say)
    {
        var live = text.gameObject.AddComponent<LiveText>();
        live.Say = say;
        text.text = say();
    }

    public void ShowNoSugar(int mission)
    {
        GameManager game = GameManager.Instance;
        OpenOverlay(null);
        Transform panel = AddDialog(new Vector2(620f, 430f), Vector2.zero);
        TextMeshProUGUI title = AddTitle(panel, "Sugar crash!", 66, Tomato);
        Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -46f), new Vector2(560f, 74f));
        for (int i = 0; i < Energy.Max; i++)
        {
            Image lump = AddImage(panel, "sugar", new Color(1f, 1f, 1f, 0.35f), false);
            Place(lump.rectTransform, new Vector2(0.5f, 1f), new Vector2((i - (Energy.Max - 1) * 0.5f) * Mathf.Min(62f, 540f / Energy.Max), -128f), new Vector2(54f, 54f));
        }
        TextMeshProUGUI text = AddBody(panel, "", 21, Ink);
        Place(text.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -192f), new Vector2(540f, 62f));
        Live(text, () => Energy.Amount > 0 ? "You found a lump down the back of the sofa. Off you go!" : "Too sleepy to sneak. Every getaway gives its sugar back.\nNext lump in " + Clock(Energy.Wait));

        bool ad = Ads.Ready;
        if (ad)
            AddButton(panel, "Watch an ad  +1", Leaf, new Vector2(0f, 98f), new Vector2(360f, 66f), () => Ads.Show(earned =>
            {
                if (earned) SnackShack.Online.Progress.GiveHere(0, SnackShack.Online.Progress.Config.AdSugar);
                if (earned) game.StartMission(mission); else ShowNoSugar(mission);
            }), 0.1f);
        AddButton(panel, "Try again", Mustard, new Vector2(-140f, 22f), new Vector2(260f, 62f), () => game.StartMission(mission), 0.14f);
        AddButton(panel, Home.Instance != null ? "Back" : "Go home", Paper, new Vector2(140f, 22f), new Vector2(260f, 62f), Home.Instance != null ? ShowMissions : (UnityAction)game.ReturnToMissions, 0.17f);
    }

    /// <summary>Stands in for a real ad in the editor.</summary>
    public void ShowPretendAd(System.Action<bool> done)
    {
        OpenOverlay(null);
        overlay.GetComponent<Image>().color = Sea;
        TextMeshProUGUI title = AddTitle(overlay.transform, "Pretend ad", 96, Paper);
        Place(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 70f), new Vector2(900f, 110f));
        float until = Time.unscaledTime + 5f;
        TextMeshProUGUI text = AddBody(overlay.transform, "", 26, Paper);
        Place(text.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -30f), new Vector2(800f, 40f));
        Live(text, () => Time.unscaledTime < until ? "Your sugar is ready in " + Mathf.CeilToInt(until - Time.unscaledTime) : "Done! Take your sugar.");
        AddButton(overlay.transform, "Close", Mustard, new Vector2(0f, 60f), new Vector2(240f, 62f), () => done(Time.unscaledTime >= until), 0.1f);
    }

    // ------------------------
    // APARTMENT SCREENS
    // ------------------------
    public bool IsTitle { get; private set; }

    /// <summary>The very first screen, over the thief on the sofa.</summary>
    public void ShowTitle()
    {
        OpenOverlay(null);
        IsTitle = true;
        overlay.GetComponent<Image>().color = Color.clear;

        TextMeshProUGUI title = AddTitle(overlay.transform, "Snack Shack", 104, Paper);
        Place(title.rectTransform, new Vector2(0f, 1f), new Vector2(40f, -36f), new Vector2(620f, 112f));
        TextMeshProUGUI title2 = AddTitle(overlay.transform, "Robbery", 140, Tomato);
        Place(title2.rectTransform, new Vector2(0f, 1f), new Vector2(40f, -122f), new Vector2(620f, 176f));
        Outline(title2);
        title.transform.localRotation = Quaternion.Euler(0f, 0f, 1.5f);
        title2.transform.localRotation = Quaternion.Euler(0f, 0f, -1.5f);
        Animate(title.gameObject, 0f);
        Animate(title2.gameObject, 0.12f);

        AddButton(overlay.transform, "Get up", Mustard, new Vector2(56f, 176f), new Vector2(300f, 74f), Home.Instance.GetUp, 0.3f, Vector2.zero);
        AddButton(overlay.transform, "Settings", Paper, new Vector2(56f, 104f), new Vector2(300f, 60f), () => ShowSettings(ShowTitle), 0.36f, Vector2.zero);
        if (Application.platform != RuntimePlatform.WebGLPlayer) AddButton(overlay.transform, "Quit", Paper, new Vector2(56f, 36f), new Vector2(300f, 60f), GameManager.Instance.Quit, 0.42f, Vector2.zero);
    }

    /// <summary>The laptop sells gear, the wardrobe is for putting it on.</summary>
    public void ShowGear(bool shop)
    {
        GameManager game = GameManager.Instance;
        game.OpenMenu();
        OpenOverlay(null);
        Transform panel = AddDialog(new Vector2(1010f, 610f), Vector2.zero);
        TextMeshProUGUI title = AddTitle(panel, shop ? "Sneaky Deals" : "Wardrobe", 60, Tomato);
        Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -34f), new Vector2(600f, 66f));
        TextMeshProUGUI detail = AddBody(panel, shop ? "Free delivery. No questions asked." : $"You can wear {Gear.Worn} things at a time. Wearing {Gear.WornCount}.", 19, Ink);
        Place(detail.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -98f), new Vector2(700f, 26f));
        AddCashPill(panel, new Vector2(1f, 1f), new Vector2(-34f, -40f)).text = game.Cash.ToString();

        for (int i = 0; i < Gear.All.Length; i++)
        {
            SnackShack.Shared.Piece piece = Gear.All[i];
            bool owns = Gear.Owns(piece.Id), wears = Gear.Wears(piece.Id);
            Image card = AddImage(panel, "panel", wears ? Leaf : owns ? Color.white : Kraft, false);
            Place(card.rectTransform, new Vector2(0.5f, 1f), new Vector2((i % 3 - 1) * 314f, -138f - i / 3 * 190f), new Vector2(300f, 178f));
            Animate(card.gameObject, 0.04f * i);
            Image icon = AddImage(card.transform, "circle", Ink, false);
            Place(icon.rectTransform, new Vector2(0f, 1f), new Vector2(14f, -14f), new Vector2(54f, 54f));
            AddIcon(icon.transform, Icon(piece.Icon), 34f).color = Paper;
            TextMeshProUGUI label = AddTitle(card.transform, piece.Name, 27, Ink);
            label.alignment = TextAlignmentOptions.Left;
            Place(label.rectTransform, new Vector2(0f, 1f), new Vector2(78f, -14f), new Vector2(212f, 34f));
            TextMeshProUGUI text = AddBody(card.transform, piece.Text, 16, Ink);
            text.alignment = TextAlignmentOptions.TopLeft;
            Place(text.rectTransform, new Vector2(0f, 1f), new Vector2(78f, -48f), new Vector2(212f, 54f));

            string action = wears ? "Take off" : owns ? "Wear" : shop ? $"Buy ${Gear.Price(piece)}" : "Sold on the laptop";
            if (!owns && !shop)
            {
                TextMeshProUGUI hint = AddBody(card.transform, action, 17, Ink);
                Place(hint.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 16f), new Vector2(270f, 40f));
                continue;
            }
            bool can = owns || game.Cash >= Gear.Price(piece);
            AddButton(card.transform, action, can ? Mustard : Kraft, new Vector2(0f, 12f), new Vector2(230f, 52f), () =>
            {
                string no = !can ? "You can't afford that yet. Time for another job!" : owns ? Gear.Toggle(piece.Id) : Gear.Buy(piece.Id);
                if (no != null) { detail.text = no; detail.color = Tomato; return; }
                ShowGear(shop);
            }, 0.04f * i);
        }
        AddButton(panel, "Done", Mustard, new Vector2(0f, 16f), new Vector2(240f, 58f), game.EnterHome, 0.2f);
    }

    /// <summary>The arcade machine.</summary>
    public void ShowArcade()
    {
        GameManager game = GameManager.Instance;
        game.OpenMenu();
        OpenOverlay(null);
        Image cabinet = AddImage(overlay.transform, "panel", Tomato, true);
        Place(cabinet.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760f, 680f));
        TextMeshProUGUI title = AddTitle(cabinet.transform, "Snack Attack", 60, Mustard);
        Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -14f), new Vector2(600f, 64f));
        Image screen = AddImage(cabinet.transform, null, new Color32(18, 26, 34, 255), true);
        Place(screen.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 4f), new Vector2(ArcadeGame.Width, ArcadeGame.Height));
        screen.gameObject.AddComponent<RectMask2D>();
        TextMeshProUGUI score = AddTitle(cabinet.transform, "", 30, Paper);
        score.alignment = TextAlignmentOptions.Left;
        Place(score.rectTransform, new Vector2(0f, 0f), new Vector2(36f, 22f), new Vector2(420f, 44f));

        var snacks = new List<Sprite>();
        foreach (Mission mission in game.Missions)
            foreach (Mission.Objective objective in mission.Objectives)
                if (!snacks.Contains(objective.Item.Icon)) snacks.Add(objective.Item.Icon);
        TextMeshProUGUI message = AddTitle(screen.transform, "", 40, Paper);
        message.textWrappingMode = TextWrappingModes.Normal;
        Stretch(message.rectTransform);
        screen.gameObject.AddComponent<ArcadeGame>().Begin(snacks, Icon("shield"), Icon("bag"), sprite => AddIcon(screen.transform, sprite, 52f), score, message);
        AddButton(cabinet.transform, "Leave", Mustard, new Vector2(-30f, 16f), new Vector2(180f, 56f), game.EnterHome, 0.1f, new Vector2(1f, 0f));
    }

    private Image curtain;
    private float curtainTarget, curtainSpeed = 1f;

    /// <summary>Fades to black (1) or back (0).</summary>
    public void Fade(float to, float seconds)
    {
        if (curtain == null)
        {
            curtain = AddImage(root, null, Color.clear, false);
            Stretch(curtain.rectTransform);
        }
        curtain.transform.SetAsLastSibling();
        curtainTarget = to;
        curtainSpeed = 1f / seconds;
    }

    private void LateUpdate()
    {
        if (curtain == null) return;
        curtain.color = new Color(0f, 0f, 0f, Mathf.MoveTowards(curtain.color.a, curtainTarget, Time.unscaledDeltaTime * curtainSpeed));
    }

    private void AddMissionCard(Transform parent, int index, Vector2 position, Vector2 size, float delay)
    {
        GameManager game = GameManager.Instance;
        Mission mission = game.Missions[index];
        bool unlocked = index < game.UnlockedMissions;

        Image card = AddImage(parent, "panel", unlocked ? Paper : Kraft, true);
        Place(card.rectTransform, new Vector2(0.5f, 1f), position, size);
        card.gameObject.name = $"Mission {index + 1}";
        UIAnim anim = Animate(card.gameObject, delay);
        Transform t = card.transform;
        // Pinned up by hand, so never quite straight
        t.localRotation = Quaternion.Euler(0f, 0f, index % 2 == 0 ? 1.2f : -1f);

        Image outline = AddImage(t, "outline", unlocked ? Tomato : new Color(Ink.r, Ink.g, Ink.b, 0.35f), false);
        Stretch(outline.rectTransform);

        Image badge = AddImage(t, "burst", unlocked ? Tomato : Ink, false);
        Place(badge.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, 32f), new Vector2(72f, 72f));
        if (unlocked)
        {
            TextMeshProUGUI number = AddTitle(badge.transform, (index + 1).ToString(), 38, Paper);
            Stretch(number.rectTransform);
        }
        else
        {
            Image lockIcon = AddImage(badge.transform, "lock", Paper, false);
            Place(lockIcon.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(32f, 32f));
        }

        TextMeshProUGUI title = AddTitle(t, mission.Title, 31, unlocked ? Tomato : Ink);
        Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -38f), new Vector2(size.x - 20f, 38f));

        TextMeshProUGUI place = AddBody(t, mission.Place.ToUpper(), 14, unlocked ? Sea : Ink);
        Place(place.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -68f), new Vector2(size.x - 20f, 20f));

        TextMeshProUGUI description = AddBody(t, unlocked ? mission.Description : "Pass the mission before this one to unlock it.", 15, Ink);
        Place(description.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -86f), new Vector2(size.x - 30f, 50f));

        // What to steal
        float chip = 58f;
        float itemX = -(mission.Objectives.Length - 1) * (chip + 8f) * 0.5f;
        foreach (Mission.Objective objective in mission.Objectives)
        {
            Image back = AddImage(t, "panel", unlocked ? Color.white : Kraft, false);
            Place(back.rectTransform, new Vector2(0.5f, 1f), new Vector2(itemX, -138f), new Vector2(chip, chip));
            back.pixelsPerUnitMultiplier = 2f;
            Image icon = AddIcon(back.transform, objective.Item.Icon, 44f);
            icon.color = unlocked ? Color.white : new Color(0f, 0f, 0f, 0.5f);
            Image countBack = AddImage(back.transform, "burst", unlocked ? Tomato : Ink, false);
            Place(countBack.rectTransform, new Vector2(1f, 0f), new Vector2(10f, -10f), new Vector2(34f, 34f));
            Stretch(AddBody(countBack.transform, $"x{objective.Amount}", 14, Paper).rectTransform);
            itemX += chip + 8f;
        }

        // How many guards
        for (int i = 0; i < 5; i++)
        {
            Image shield = AddImage(t, "shield", i < mission.Guards && unlocked ? Sea : new Color(Ink.r, Ink.g, Ink.b, 0.2f), false);
            Place(shield.rectTransform, new Vector2(0.5f, 1f), new Vector2((i - 2f) * 30f, -214f), new Vector2(25f, 25f));
        }

        if (unlocked)
        {
            Image play = AddImage(t, "button", Mustard, false);
            Place(play.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 14f), new Vector2(size.x - 36f, 54f));
            TextMeshProUGUI reward = AddTitle(play.transform, $"Steal it   ${mission.Reward}", 27, Ink);
            Stretch(reward.rectTransform);
            reward.rectTransform.offsetMin = new Vector2(0f, 5f);

            Button button = card.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.onClick.AddListener(() =>
            {
                Sfx.Pickup();
                game.StartMission(index);
            });
            anim.Hover = true;
        }
    }

    // ------------------------
    // CONTROL HINTS
    // ------------------------
    private const string HintsKey = "ControlHints", SoundKey = "Sound";

    private static bool SoundOn
    {
        get => PlayerPrefs.GetInt(SoundKey, 1) == 1;
        set
        {
            PlayerPrefs.SetInt(SoundKey, value ? 1 : 0);
            PlayerPrefs.Save();
            AudioListener.volume = value ? 1f : 0f;
        }
    }

    private static bool ShowHints
    {
        get => PlayerPrefs.GetInt(HintsKey, 1) == 1;
        set
        {
            PlayerPrefs.SetInt(HintsKey, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    /// <summary>Lists the controls and lights up the ones that do something right now.</summary>
    private void UpdateHints(GameManager game)
    {
        PlayerController player = PlayerController.Instance;
        Inventory inventory = game.Inventory;
        bool touch = PlayerController.IsTouch;
        if (player.IsMoving) movedFor += Time.deltaTime;

        hints.Clear();
        if (ShowHints)
        {
            bool holding = inventory.HandItem != null;
            bool stored = !holding && inventory.SelectedSlot != null && inventory.SelectedSlot.Item != null;
            if (touch)
            {
                if (!holding && movedFor < 4f) AddHint("TAP", "Take a product");
                if (holding) AddHint("SWAP", "Hide it");
                else if (stored) AddHint("SWAP", "Take it out");
            }
            else if (game.State == GameManager.EState.Home)
            {
                AddHint("WASD", "Walk", true);
                AddHint("F", "Use", interaction != null && interaction.Prompt.Length > 0);
                AddHint("P", "Pause", true);
            }
            else
            {
                // Every key, all the time. The ones that do something right now light up.
                bool free = !inventory.IsHiding;
                AddHint("WASD", "Move", true);
                AddHint("SPACE", "Sprint", !player.IsCrouching);
                AddHint("SHIFT", "Crouch", true);
                AddHint("L CLICK", "Take", free && player.IsAimingAtItem);
                AddHint("R CLICK", "Put down", free && holding);
                AddHint("E", stored ? "Take it out" : "Hide in pocket", free && (holding || stored));
                AddHint("SCROLL", "Pick slot", free && inventory.HiddenItems > 0);
                AddHint("F", "Use or talk", interaction != null && interaction.Prompt.Length > 0);
                AddHint("P", "Pause", true);
            }
        }
        if (promptKey != null) promptKey.SetActive(ShowHints);

        string wanted = string.Join("|", hints);
        if (wanted == shownHints) return;
        shownHints = wanted;

        foreach (Transform child in hintsPanel) Destroy(child.gameObject);
        for (int i = 0; i < hints.Count; i += 2)
        {
            float y = (hints.Count - 2 - i) / 2 * 37f;
            RectTransform cap = (RectTransform)AddKeycap(hintsPanel, hints[i]).transform;
            float width = cap.GetComponent<LayoutElement>().preferredWidth;
            Place(cap, Vector2.zero, new Vector2(0f, y), new Vector2(width, 31f));

            bool active = hints[i + 1][0] != '-';
            cap.gameObject.AddComponent<CanvasGroup>().alpha = active ? 1f : 0.45f;
            TextMeshProUGUI label = AddBody(hintsPanel, hints[i + 1].TrimStart('-'), 18, active ? Paper : new Color(Paper.r, Paper.g, Paper.b, 0.55f));
            label.alignment = TextAlignmentOptions.Left;
            Outline(label);
            Place(label.rectTransform, Vector2.zero, new Vector2(width + 9f, y), new Vector2(200f, 31f));
        }
    }

    private void AddHint(string key, string label, bool active = true)
    {
        hints.Add(key);
        hints.Add(active ? label : "-" + label);
    }

    private GameObject AddKeycap(Transform parent, string key)
    {
        Image cap = AddImage(parent, "button", Color.white, false);
        cap.pixelsPerUnitMultiplier = 3f;
        LayoutElement size = cap.gameObject.AddComponent<LayoutElement>();
        size.preferredWidth = 22f + key.Length * 9f;
        size.preferredHeight = 31f;
        TextMeshProUGUI text = AddBody(cap.transform, key, 16, Ink);
        Stretch(text.rectTransform);
        text.rectTransform.offsetMin = new Vector2(0f, 3f);
        text.textWrappingMode = TextWrappingModes.NoWrap;
        return cap.gameObject;
    }

    // ------------------------
    // PAUSE AND RESULTS
    // ------------------------
    public void ShowPause()
    {
        GameManager game = GameManager.Instance;
        OpenOverlay(null);
        Transform panel = AddDialog(new Vector2(420f, 476f), Vector2.zero);

        TextMeshProUGUI title = AddTitle(panel, "Paused", 66, Tomato);
        Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -54f), new Vector2(380f, 70f));
        Button resume = AddButton(panel, "Resume", Mustard, new Vector2(0f, 252f), new Vector2(320f, 68f), game.TogglePause, 0.08f);
        bool atHome = Home.Instance != null;
        if (atHome) AddButton(panel, "Jobs", Paper, new Vector2(0f, 176f), new Vector2(320f, 68f), ShowMissions, 0.14f);
        else AddButton(panel, "Restart", Paper, new Vector2(0f, 176f), new Vector2(320f, 68f), game.Retry, 0.14f);
        AddButton(panel, "Settings", Paper, new Vector2(0f, 100f), new Vector2(320f, 68f), () => ShowSettings(ShowPause), 0.17f);
        if (!atHome) AddButton(panel, "Go home", Paper, new Vector2(0f, 24f), new Vector2(320f, 68f), game.ReturnToMissions, 0.2f);
        else if (Application.platform != RuntimePlatform.WebGLPlayer) AddButton(panel, "Quit game", Paper, new Vector2(0f, 24f), new Vector2(320f, 68f), game.Quit, 0.2f);
        if (ShowHints && !PlayerController.IsTouch)
        {
            RectTransform cap = (RectTransform)AddKeycap(resume.transform, "P").transform;
            Place(cap, new Vector2(0f, 0.5f), new Vector2(18f, 3f), new Vector2(34f, 34f));
        }
    }

    private void ShowSettings(UnityAction back)
    {
        OpenOverlay(null);
        Transform panel = AddDialog(new Vector2(560f, 580f), Vector2.zero);

        TextMeshProUGUI title = AddTitle(panel, "Settings", 60, Tomato);
        Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -50f), new Vector2(480f, 66f));

        TextMeshProUGUI label = AddTitle(panel, "Control hints", 30, Ink);
        label.alignment = TextAlignmentOptions.Left;
        Place(label.rectTransform, new Vector2(0f, 1f), new Vector2(48f, -136f), new Vector2(300f, 36f));
        TextMeshProUGUI detail = AddBody(panel, "Show which controls you can use", 17, Ink);
        detail.alignment = TextAlignmentOptions.Left;
        Place(detail.rectTransform, new Vector2(0f, 1f), new Vector2(48f, -172f), new Vector2(300f, 26f));

        Button toggle = null;
        void Refresh()
        {
            toggle.image.color = ShowHints ? Leaf : Kraft;
            toggle.GetComponentInChildren<TextMeshProUGUI>().text = ShowHints ? "On" : "Off";
        }
        toggle = AddButton(panel, "On", Leaf, new Vector2(-44f, -134f), new Vector2(130f, 64f), () =>
        {
            ShowHints = !ShowHints;
            Refresh();
        }, 0.08f, new Vector2(1f, 1f));
        Refresh();

        TextMeshProUGUI soundLabel = AddTitle(panel, "Sound", 30, Ink);
        soundLabel.alignment = TextAlignmentOptions.Left;
        Place(soundLabel.rectTransform, new Vector2(0f, 1f), new Vector2(48f, -232f), new Vector2(300f, 36f));
        Button sound = null;
        void RefreshSound()
        {
            sound.image.color = SoundOn ? Leaf : Kraft;
            sound.GetComponentInChildren<TextMeshProUGUI>().text = SoundOn ? "On" : "Off";
        }
        sound = AddButton(panel, "On", Leaf, new Vector2(-44f, -218f), new Vector2(130f, 64f), () =>
        {
            SoundOn = !SoundOn;
            RefreshSound();
        }, 0.11f, new Vector2(1f, 1f));
        RefreshSound();

        TextMeshProUGUI airLabel = AddTitle(panel, "Effects", 30, Ink);
        airLabel.alignment = TextAlignmentOptions.Left;
        Place(airLabel.rectTransform, new Vector2(0f, 1f), new Vector2(48f, -308f), new Vector2(300f, 36f));
        TextMeshProUGUI airDetail = AddBody(panel, "Turn off if the game runs slowly", 17, Ink);
        airDetail.alignment = TextAlignmentOptions.Left;
        Place(airDetail.rectTransform, new Vector2(0f, 1f), new Vector2(48f, -344f), new Vector2(300f, 26f));
        Button air = null;
        void RefreshAir()
        {
            air.image.color = Atmosphere.On ? Leaf : Kraft;
            air.GetComponentInChildren<TextMeshProUGUI>().text = Atmosphere.On ? "On" : "Off";
        }
        air = AddButton(panel, "On", Leaf, new Vector2(-44f, -306f), new Vector2(130f, 64f), () =>
        {
            Atmosphere.On = !Atmosphere.On;
            RefreshAir();
        }, 0.13f, new Vector2(1f, 1f));
        RefreshAir();

        TextMeshProUGUI musicLabel = AddTitle(panel, "Music", 30, Ink);
        musicLabel.alignment = TextAlignmentOptions.Left;
        Place(musicLabel.rectTransform, new Vector2(0f, 1f), new Vector2(48f, -404f), new Vector2(300f, 36f));
        Button music = null;
        void RefreshMusic()
        {
            music.image.color = Music.On ? Leaf : Kraft;
            music.GetComponentInChildren<TextMeshProUGUI>().text = Music.On ? "On" : "Off";
        }
        music = AddButton(panel, "On", Leaf, new Vector2(-44f, -390f), new Vector2(130f, 64f), () =>
        {
            Music.On = !Music.On;
            RefreshMusic();
        }, 0.15f, new Vector2(1f, 1f));
        RefreshMusic();

        bool account = SnackShack.Online.Server.On && SnackShack.Online.Account.SignedIn;
        if (account) AddButton(panel, "Account", Paper, new Vector2(-125f, 26f), new Vector2(230f, 66f), () => ShowAccount(back), 0.17f);
        AddButton(panel, "Back", Mustard, new Vector2(account ? 125f : 0f, 26f), new Vector2(account ? 230f : 300f, 66f), back, 0.14f);
    }

    /// <summary>A price burst with a word on it, for doing it in style.</summary>
    private void AddStamp(string word, Vector2 at, float turn, float delay)
    {
        Image burst = AddImage(overlay.transform, "burst", Tomato, false);
        Place(burst.rectTransform, new Vector2(0.5f, 0.5f), at, new Vector2(230f, 230f));
        TextMeshProUGUI text = AddTitle(burst.transform, word, 46, Paper);
        Place(text.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 14f), new Vector2(200f, 56f));
        text.rectTransform.localRotation = Quaternion.Euler(0f, 0f, turn);
        TextMeshProUGUI why = AddBody(burst.transform, word == "Ghost" ? "nobody saw you" : word == "Speedy" ? "under two minutes" : "took extra", 17, Paper);
        Place(why.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -28f), new Vector2(170f, 26f));
        why.rectTransform.localRotation = Quaternion.Euler(0f, 0f, turn);
        Animate(burst.gameObject, delay);
    }

    public void ShowResult(bool won, string title, string message, bool hasNext)
    {
        GameManager game = GameManager.Instance;
        OpenOverlay(won ? null : "mugshot");

        if (won)
        {
            overlay.GetComponent<Image>().color = Mustard;
            Image rays = AddImage(overlay.transform, "rays", new Color(1f, 0.95f, 0.84f, 0.45f), false);
            Place(rays.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 60f), new Vector2(2200f, 2200f));
            rays.gameObject.AddComponent<UIAnim>().Spin = 8f;
        }

        TextMeshProUGUI heading = AddTitle(overlay.transform, title, 120, won ? Paper : Tomato);
        Outline(heading);
        Place(heading.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -56f), new Vector2(1100f, 130f));
        Animate(heading.gameObject, 0f);

        if (won)
        {
            AddLoot(game);
            List<string> feats = game.Feats();
            for (int i = 0; i < feats.Count; i++) AddStamp(feats[i], new Vector2(i == 0 ? -470f : i == 1 ? 470f : -470f, i == 2 ? -225f : 20f), i % 2 == 0 ? -9f : 8f, 0.7f + i * 0.22f);
            Confetti.Over(overlay.transform, new[] { Tomato, Leaf, Paper, Sea, Kraft });
        }

        Transform panel = AddDialog(new Vector2(700f, 206f), new Vector2(0f, -218f));
        TextMeshProUGUI text = AddBody(panel, message, 22, Ink);
        Place(text.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -36f), new Vector2(640f, 64f));

        string main = hasNext ? "Next mission" : won ? "Play again" : "Try again";
        AddButton(panel, main, Mustard, new Vector2(-160f, 24f), new Vector2(300f, 70f), hasNext ? game.NextMission : (UnityAction)game.Retry, 0.35f);
        AddButton(panel, "Go home", Paper, new Vector2(160f, 24f), new Vector2(300f, 70f), game.ReturnToMissions, 0.42f);
    }

    private void AddLoot(GameManager game)
    {
        Mission.Objective[] loot = game.Mission.Objectives;
        const float step = 170f;
        float x = -loot.Length * step * 0.5f;

        for (int i = 0; i <= loot.Length; i++)
        {
            bool isCash = i == loot.Length;
            Image back = AddImage(overlay.transform, "panel", isCash ? Leaf : Paper, false);
            Place(back.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(x + i * step, 54f), new Vector2(142f, 142f));
            AddIcon(back.transform, isCash ? Icon("coin") : loot[i].Item.Icon, 92f);
            TextMeshProUGUI count = AddTitle(back.transform, isCash ? $"+${game.Mission.Reward}" : $"x{loot[i].Amount}", 40, Paper);
            Place(count.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, -22f), new Vector2(150f, 46f));
            Animate(back.gameObject, 0.2f + i * 0.12f);
        }
    }

    public void HideOverlay()
    {
        if (overlay != null) Destroy(overlay);
        overlay = null;
        IsTitle = false;
    }

    private void OpenOverlay(string picture)
    {
        HideOverlay();

        Image background = AddImage(root, null, new Color(0.1f, 0.06f, 0.04f, 0.72f), true);
        Stretch(background.rectTransform);
        overlay = background.gameObject;
        overlay.name = "Overlay";
        if (picture == null) return;

        background.color = Ink;
        Image art = AddImage(overlay.transform, picture, Color.white, false);
        art.type = Image.Type.Simple;
        // Fill the screen at any shape without stretching the drawing.
        var fitter = art.gameObject.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = 16f / 9f;
    }

    private Transform AddDialog(Vector2 size, Vector2 position)
    {
        Image shadow = AddImage(overlay.transform, "shadow", Color.white, false);
        Place(shadow.rectTransform, new Vector2(0.5f, 0.5f), position, size + Vector2.one * 50f);
        Image panel = AddImage(overlay.transform, "panel", Paper, true);
        Place(panel.rectTransform, new Vector2(0.5f, 0.5f), position, size);
        Stretch(AddImage(panel.transform, "outline", Tomato, false).rectTransform);

        Image awning = AddImage(panel.transform, "awning", Color.white, false);
        awning.type = Image.Type.Tiled;
        awning.pixelsPerUnitMultiplier = 2f;
        Place(awning.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, 14f), new Vector2(Mathf.Floor((size.x - 20f) / 128f) * 128f, 32f));

        Animate(panel.gameObject, 0f);
        Animate(shadow.gameObject, 0f);
        return panel.transform;
    }

    // ------------------------
    // PLAY SCREEN
    // ------------------------
    private void Build()
    {
        var canvasObject = new GameObject("GameHUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        // Everything laid out in 1280x720 stays on screen at any shape.
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        root = canvasObject.transform;

        playUI = new GameObject("Play", typeof(RectTransform));
        playUI.transform.SetParent(root, false);
        Stretch((RectTransform)playUI.transform);
        Transform play = playUI.transform;

        vignette = AddImage(play, "vignette", Color.clear, false);
        vignette.type = Image.Type.Simple;
        Stretch(vignette.rectTransform);

        objectivesPanel = new GameObject("Objectives", typeof(RectTransform)).GetComponent<RectTransform>();
        objectivesPanel.SetParent(play, false);
        Place(objectivesPanel, new Vector2(0f, 1f), new Vector2(20f, -18f), new Vector2(300f, 300f));

        hintsPanel = new GameObject("Hints", typeof(RectTransform)).GetComponent<RectTransform>();
        hintsPanel.SetParent(play, false);
        // The joystick uses the bottom corner on touch screens.
        if (PlayerController.IsTouch) Place(hintsPanel, new Vector2(0f, 1f), new Vector2(20f, -270f), new Vector2(300f, 74f));
        else Place(hintsPanel, Vector2.zero, new Vector2(20f, 18f), new Vector2(300f, 260f));

        float right = PlayerController.IsTouch ? -104f : -20f;
        cash = AddCashPill(play, new Vector2(1f, 1f), new Vector2(right, -18f));

        timerBackground = AddPill(play, new Vector2(1f, 1f), new Vector2(right, -76f), new Vector2(136f, 50f), "clock", Ink, out timer);
        timerPill = timerBackground.gameObject;

        statusBackground = AddPill(play, new Vector2(0.5f, 1f), new Vector2(0f, -18f), new Vector2(340f, 54f), "eye", Color.white, out status);
        statusPill = statusBackground.gameObject;
        statusIcon = statusPill.transform.GetChild(0).GetComponent<Image>();
        status.font = titleFont;
        status.fontSize = 28f;
        statusAnim = Animate(statusPill, 0f);

        Image banner = AddImage(play, "panel", Paper, false);
        Place(banner.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -84f), new Vector2(560f, 58f));
        toastBanner = banner.gameObject;
        toastGroup = toastBanner.AddComponent<CanvasGroup>();
        toastAnim = Animate(toastBanner, 0f);
        toast = AddBody(banner.transform, "", 20, Ink);
        Stretch(toast.rectTransform);
        toast.margin = new Vector4(20f, 6f, 20f, 6f);

        BuildPrompt(play);
        BuildProgress(play);
        if (PlayerController.IsTouch) BuildTouchButtons(play);
    }

    private void BuildObjectives(Mission mission)
    {
        shownMission = mission;
        rows.Clear();
        foreach (Transform child in objectivesPanel) Destroy(child.gameObject);

        TextMeshProUGUI title = AddTitle(objectivesPanel, mission.Title, 36, Mustard);
        title.alignment = TextAlignmentOptions.Left;
        Place(title.rectTransform, new Vector2(0f, 1f), Vector2.zero, new Vector2(340f, 42f));

        objectiveHint = AddBody(objectivesPanel, "", 19, Paper);
        objectiveHint.alignment = TextAlignmentOptions.Left;
        Outline(objectiveHint);
        Place(objectiveHint.rectTransform, new Vector2(0f, 1f), new Vector2(0f, -40f), new Vector2(760f, 26f));

        for (int i = 0; i < mission.Objectives.Length; i++)
        {
            Mission.Objective objective = mission.Objectives[i];
            Image back = AddImage(objectivesPanel, "panel", Paper, false);
            Place(back.rectTransform, new Vector2(0f, 1f), new Vector2(0f, -74f - i * 62f), new Vector2(158f, 56f));

            Image iconBack = AddImage(back.transform, "circle", Color.white, false);
            Place(iconBack.rectTransform, new Vector2(0f, 0.5f), new Vector2(6f, 0f), new Vector2(46f, 46f));
            AddIcon(iconBack.transform, objective.Item.Icon, 33f);

            TextMeshProUGUI count = AddTitle(back.transform, "", 30, Ink);
            Place(count.rectTransform, new Vector2(0f, 0.5f), new Vector2(56f, 0f), new Vector2(60f, 40f));
            Image check = AddImage(back.transform, "check", Ink, false);
            Place(check.rectTransform, new Vector2(1f, 0.5f), new Vector2(-12f, 0f), new Vector2(28f, 28f));

            rows.Add(new ObjectiveRow
            {
                Objective = objective,
                Count = count,
                Background = back,
                Check = check.gameObject,
                Anim = Animate(back.gameObject, i * 0.08f)
            });
        }
    }

    private void BuildPrompt(Transform play)
    {
        Image back = AddImage(play, "panel", Paper, PlayerController.IsTouch);
        Place(back.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -92f), new Vector2(330f, 52f));
        promptPill = back.gameObject;
        Animate(promptPill, 0f);

        prompt = AddBody(back.transform, "", 21, Ink);
        Stretch(prompt.rectTransform);

        if (PlayerController.IsTouch)
        {
            // The prompt itself is the button on touch screens.
            back.color = Mustard;
            back.gameObject.AddComponent<Button>().onClick.AddListener(() => interaction?.Interact());
        }
        else
        {
            promptKey = AddKeycap(back.transform, "F");
            RectTransform cap = (RectTransform)promptKey.transform;
            Place(cap, new Vector2(0f, 0.5f), new Vector2(12f, 0f), new Vector2(34f, 36f));
            prompt.margin = new Vector4(48f, 0f, 12f, 0f);
        }
    }

    private void BuildProgress(Transform play)
    {
        Image back = AddImage(play, "circle", Ink, false);
        Place(back.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(84f, 84f));
        progress = back.gameObject;

        progressRing = AddImage(back.transform, "circle", Orange, false);
        Place(progressRing.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(76f, 76f));
        progressRing.type = Image.Type.Filled;
        progressRing.fillMethod = Image.FillMethod.Radial360;
        progressRing.fillOrigin = (int)Image.Origin360.Top;

        Image middle = AddImage(back.transform, "circle", Paper, false);
        Place(middle.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(58f, 58f));
        AddIcon(back.transform, Icon("bag"), 38f);
    }

    private void BuildTouchButtons(Transform play)
    {
        Image crouch = AddRoundButton(play, "crouch", new Vector2(1f, 0.5f), new Vector2(-20f, 40f), null);
        crouch.GetComponent<Button>().onClick.AddListener(() =>
        {
            PlayerController player = PlayerController.Instance;
            player.CrouchToggled = !player.CrouchToggled;
            crouch.color = player.CrouchToggled ? Orange : Ink;
        });
        AddRoundButton(play, "pause", new Vector2(1f, 1f), new Vector2(-18f, -14f), () => GameManager.Instance.TogglePause());
    }

    // ------------------------
    // BUILDING BLOCKS
    // ------------------------
    private Sprite Icon(string spriteName)
    {
        if (!sprites.TryGetValue(spriteName, out Sprite sprite))
        {
            sprite = Resources.Load<Sprite>("HUD/" + spriteName);
            sprites[spriteName] = sprite;
        }
        return sprite;
    }

    private Image AddImage(Transform parent, string spriteName, Color color, bool blocksTouches)
    {
        var image = new GameObject(spriteName ?? "Image", typeof(RectTransform)).AddComponent<Image>();
        image.transform.SetParent(parent, false);
        if (spriteName != null)
        {
            image.sprite = Icon(spriteName);
            if (image.sprite != null && image.sprite.border.sqrMagnitude > 0f) image.type = Image.Type.Sliced;
        }
        image.color = color;
        image.raycastTarget = blocksTouches;
        return image;
    }

    private Image AddIcon(Transform parent, Sprite sprite, float size)
    {
        Image image = AddImage(parent, null, Color.white, false);
        image.sprite = sprite;
        image.preserveAspect = true;
        Place(image.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size, size));
        return image;
    }

    private Image AddPill(Transform parent, Vector2 anchor, Vector2 position, Vector2 size, string icon, Color iconColor, out TextMeshProUGUI text)
    {
        Image pill = AddImage(parent, "panel", Paper, false);
        Place(pill.rectTransform, anchor, position, size);
        Image image = AddImage(pill.transform, icon, iconColor, false);
        Place(image.rectTransform, new Vector2(0f, 0.5f), new Vector2(12f, 0f), new Vector2(32f, 32f));
        text = AddBody(pill.transform, "", 25, Ink);
        Stretch(text.rectTransform);
        text.margin = new Vector4(46f, 0f, 14f, 0f);
        return pill;
    }

    private TextMeshProUGUI AddCashPill(Transform parent, Vector2 anchor, Vector2 position)
    {
        AddPill(parent, anchor, position, new Vector2(136f, 50f), "coin", Color.white, out TextMeshProUGUI text);
        return text;
    }

    private Button AddButton(Transform parent, string label, Color color, Vector2 position, Vector2 size, UnityAction onClick, float delay, Vector2? anchor = null)
    {
        Image image = AddImage(parent, "button", color, true);
        Place(image.rectTransform, anchor ?? new Vector2(0.5f, 0f), position, size);
        Button button = image.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(Sfx.Click);
        button.onClick.AddListener(onClick);
        Animate(image.gameObject, delay).Hover = true;

        TextMeshProUGUI text = AddTitle(image.transform, label, 34, Ink);
        Stretch(text.rectTransform);
        text.rectTransform.offsetMin = new Vector2(0f, 6f);
        return button;
    }

    private Image AddRoundButton(Transform parent, string icon, Vector2 anchor, Vector2 position, UnityAction onClick)
    {
        Image image = AddImage(parent, "circle", Ink, true);
        Place(image.rectTransform, anchor, position, new Vector2(76f, 76f));
        Button button = image.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        if (onClick != null) button.onClick.AddListener(onClick);
        image.gameObject.AddComponent<UIAnim>().Hover = true;
        AddIcon(image.transform, Icon(icon), 44f).color = Paper;
        return image;
    }

    private TextMeshProUGUI AddTitle(Transform parent, string content, float size, Color color)
    {
        TextMeshProUGUI text = AddText(parent, content, titleFont, size, color);
        text.enableAutoSizing = true;
        text.fontSizeMin = size * 0.5f;
        text.fontSizeMax = size;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        // Only light text needs an ink outline to stay readable.
        if (color.grayscale > 0.6f) Outline(text);
        return text;
    }

    private TextMeshProUGUI AddBody(Transform parent, string content, float size, Color color)
    {
        return AddText(parent, content, bodyFont, size, color);
    }

    private static TextMeshProUGUI AddText(Transform parent, string content, TMP_FontAsset font, float size, Color color)
    {
        var text = new GameObject("Text", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        text.transform.SetParent(parent, false);
        if (font != null) text.font = font;
        text.text = content;
        text.fontSize = size;
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        return text;
    }

    private static void Outline(TextMeshProUGUI text)
    {
        text.outlineColor = Ink;
        text.outlineWidth = 0.22f;
    }

    private static UIAnim Animate(GameObject target, float delay)
    {
        UIAnim anim = target.AddComponent<UIAnim>();
        anim.PopDelay = delay;
        return anim;
    }

    private static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
    {
        // Pop from the middle, but keep the position relative to the anchored edge.
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position + new Vector2((0.5f - anchor.x) * size.x, (0.5f - anchor.y) * size.y);
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
