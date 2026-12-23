using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Builds and updates the mission screen, objectives, prompts and result screens.</summary>
public class GameHUD : MonoBehaviour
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
        Build();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Update()
    {
        GameManager game = GameManager.Instance;
        bool playing = game.State == GameManager.EState.Playing;
        playUI.SetActive(playing);
        if (!playing) return;

        UpdateObjectives(game);
        UpdateStatus();
        UpdateHints(game);

        cash.text = game.Cash.ToString();
        timerPill.SetActive(game.Mission.TimeLimit > 0f);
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
    public void ShowMissions()
    {
        GameManager game = GameManager.Instance;
        OpenOverlay("menu");

        TextMeshProUGUI title = AddTitle(overlay.transform, "Snack Shack", 100, Paper);
        Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -22f), new Vector2(900f, 110f));
        TextMeshProUGUI title2 = AddTitle(overlay.transform, "Robbery", 128, Tomato);
        Place(title2.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -106f), new Vector2(900f, 130f));
        Outline(title2);
        title.transform.localRotation = Quaternion.Euler(0f, 0f, 1.5f);
        title2.transform.localRotation = Quaternion.Euler(0f, 0f, -1.5f);
        Animate(title.gameObject, 0f);
        Animate(title2.gameObject, 0.12f);

        AddCashPill(overlay.transform, new Vector2(0f, 1f), new Vector2(24f, -24f)).text = game.Cash.ToString();

        const float width = 226f;
        const float gap = 16f;
        float x = -(game.Missions.Length - 1) * (width + gap) * 0.5f;
        for (int i = 0; i < game.Missions.Length; i++)
        {
            AddMissionCard(i, new Vector2(x, 74f), new Vector2(width, 318f), 0.2f + i * 0.08f);
            x += width + gap;
        }

        AddButton(overlay.transform, "Settings", Paper, new Vector2(-24f, -22f), new Vector2(170f, 56f), () => ShowSettings(ShowMissions), 0.2f, new Vector2(1f, 1f));
        AddScreenHint(PlayerController.IsTouch ? "TAP" : "CLICK", "Pick a mission", new Vector2(0f, 12f));
    }

    private void AddMissionCard(int index, Vector2 position, Vector2 size, float delay)
    {
        GameManager game = GameManager.Instance;
        Mission mission = game.Missions[index];
        bool unlocked = index < game.UnlockedMissions;

        Image card = AddImage(overlay.transform, "panel", unlocked ? Paper : Kraft, true);
        Place(card.rectTransform, new Vector2(0.5f, 0f), position, size);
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
        for (int i = 0; i < 4; i++)
        {
            Image shield = AddImage(t, "shield", i < mission.Guards && unlocked ? Sea : new Color(Ink.r, Ink.g, Ink.b, 0.2f), false);
            Place(shield.rectTransform, new Vector2(0.5f, 1f), new Vector2((i - 1.5f) * 30f, -214f), new Vector2(25f, 25f));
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
    private const string HintsKey = "ControlHints";

    private static bool ShowHints
    {
        get => PlayerPrefs.GetInt(HintsKey, 1) == 1;
        set
        {
            PlayerPrefs.SetInt(HintsKey, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    /// <summary>One key and what it does, for menu screens.</summary>
    private void AddScreenHint(string key, string label, Vector2 position)
    {
        if (!ShowHints) return;

        Image strip = AddImage(overlay.transform, "panel", Paper, false);
        Place(strip.rectTransform, new Vector2(0.5f, 0f), position, new Vector2(260f, 46f));
        var layout = strip.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.spacing = 10f;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        AddKeycap(strip.transform, key);
        AddBody(strip.transform, label, 17, Ink).textWrappingMode = TextWrappingModes.NoWrap;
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
        AddButton(panel, "Restart", Paper, new Vector2(0f, 176f), new Vector2(320f, 68f), game.Retry, 0.14f);
        AddButton(panel, "Settings", Paper, new Vector2(0f, 100f), new Vector2(320f, 68f), () => ShowSettings(ShowPause), 0.17f);
        AddButton(panel, "Missions", Paper, new Vector2(0f, 24f), new Vector2(320f, 68f), game.ReturnToMissions, 0.2f);
        if (ShowHints && !PlayerController.IsTouch)
        {
            RectTransform cap = (RectTransform)AddKeycap(resume.transform, "P").transform;
            Place(cap, new Vector2(0f, 0.5f), new Vector2(18f, 3f), new Vector2(34f, 34f));
        }
    }

    private void ShowSettings(UnityAction back)
    {
        OpenOverlay(GameManager.Instance.State == GameManager.EState.Menu ? "menu" : null);
        Transform panel = AddDialog(new Vector2(560f, 330f), Vector2.zero);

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

        AddButton(panel, "Back", Mustard, new Vector2(0f, 26f), new Vector2(300f, 66f), back, 0.14f);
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

        if (won) AddLoot(game);

        Transform panel = AddDialog(new Vector2(700f, 206f), new Vector2(0f, -218f));
        TextMeshProUGUI text = AddBody(panel, message, 22, Ink);
        Place(text.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -36f), new Vector2(640f, 64f));

        string main = hasNext ? "Next mission" : won ? "Play again" : "Try again";
        AddButton(panel, main, Mustard, new Vector2(-160f, 24f), new Vector2(300f, 70f), hasNext ? game.NextMission : (UnityAction)game.Retry, 0.35f);
        AddButton(panel, "Missions", Paper, new Vector2(160f, 24f), new Vector2(300f, 70f), game.ReturnToMissions, 0.42f);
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
        toast.margin = new Vector4(18f, 4f, 18f, 4f);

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
        button.onClick.AddListener(Sfx.Pickup);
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
