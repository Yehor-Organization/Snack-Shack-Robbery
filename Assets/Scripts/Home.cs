using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// The thief's apartment, which is the main menu. It opens on the thief eating crisps on the sofa; after that you are
/// the thief and walk around. Also puts notes on the job board and loot on the trophy shelf.
/// </summary>
public class Home : MonoBehaviour
{
    public static Home Instance { get; private set; }
    private static bool introSeen;

    public Transform IntroView;
    public GameObject Thief;
    public Transform Board, Trophies;
    public Light Sun;
    public Material NotePaper;

    public bool IsIntro { get; private set; }
    /// <summary>Still on the sofa, or just getting up.</summary>
    public bool IsBusy => IsIntro || rising;
    private bool rising;

    private float hour;
    private Camera view;
    private Coroutine sleeping;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => introSeen = false;

    private void Awake() => Instance = this;

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        view = PlayerController.Instance.Camera;
        PinNotes();
        FillTrophies();
        SetHour(PlayerPrefs.GetFloat("Hour", 17f));
        bool signIn = SnackShack.Online.Account.Needed;
        IsIntro = !introSeen || signIn;
        introSeen = !signIn;
        Thief.SetActive(IsIntro);
        // The sofa is in the way of a bag.
        Ads.Prepare();
        CashShop.Prepare();
        ThiefLook.Dress(Thief, SnackShack.Online.Progress.State.Worn, false);
        if (signIn) GameHUD.Instance.ShowSignIn();
        else if (IsIntro) GameHUD.Instance.ShowTitle();
        else GameManager.Instance.EnterHome();
    }

    private void Update()
    {
        if (!IsIntro || !GameHUD.Instance.IsTitle) return;
        var keys = UnityEngine.InputSystem.Keyboard.current;
        if (keys != null && keys.anyKey.wasPressedThisFrame) GetUp();
    }

    private void LateUpdate()
    {
        if (!IsIntro) return;
        // A slow drift, like a film.
        float t = Time.unscaledTime * 0.22f;
        view.transform.SetPositionAndRotation(IntroView.position + IntroView.right * Mathf.Sin(t) * 0.16f + IntroView.up * Mathf.Sin(t * 0.7f) * 0.05f, IntroView.rotation * Quaternion.Euler(Mathf.Sin(t * 0.9f) * 0.6f, Mathf.Sin(t * 1.1f) * 1.1f, 0f));
    }

    /// <summary>From looking at the thief to being the thief.</summary>
    public void GetUp()
    {
        if (IsIntro) StartCoroutine(Blend());
    }

    private IEnumerator Blend()
    {
        IsIntro = false;
        rising = true;
        GameHUD.Instance.HideOverlay();
        Transform eye = view.transform;
        Vector3 from = eye.position;
        Quaternion turn = eye.rotation;
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 1.3f)
        {
            float k = Mathf.SmoothStep(0f, 1f, t);
            if (k > 0.45f && Thief.activeSelf) Thief.SetActive(false);
            eye.SetPositionAndRotation(Vector3.Lerp(from, PlayerController.Instance.EyePosition, k), Quaternion.Slerp(turn, PlayerController.Instance.transform.rotation, k));
            yield return null;
        }
        Thief.SetActive(false);
        PlayerController.Instance.ResetEye();
        rising = false;
        GameManager.Instance.EnterHome();
        GameHUD.Instance.Toast("Home sweet home. Pick a job from the board, or gear up first.");
    }

    // ------------------------------------------------------------ sleeping
    public void Sleep()
    {
        if (sleeping == null) sleeping = StartCoroutine(Night());
    }

    private IEnumerator Night()
    {
        GameHUD.Instance.Fade(1f, 0.9f);
        yield return new WaitForSeconds(1.4f);
        SetHour(Mathf.Repeat(hour + 7f, 24f));
        Gear.Fed = false;
        Weather sky = Weather.Current;
        if (sky != null) sky.Set(sky.Kinds[Random.Range(0, sky.Kinds.Length)]);
        GameHUD.Instance.Fade(0f, 1.1f);
        GameHUD.Instance.Toast($"You wake up at {(int)hour}:{(int)(hour % 1f * 60f):00}. {(hour < 6f || hour > 20f ? "A good time to steal things." : "Time for breakfast.")}");
        sleeping = null;
    }

    private void SetHour(float value)
    {
        hour = value;
        PlayerPrefs.SetFloat("Hour", hour);
        float height = Mathf.Sin((hour - 6f) / 12f * Mathf.PI), day = Mathf.Clamp01(height * 2.2f + 0.12f);
        bool night = height < 0f;
        Color warm = Color.Lerp(new Color(1f, 0.52f, 0.28f), new Color(1f, 0.94f, 0.82f), Mathf.Clamp01(height * 2f));
        Sun.transform.rotation = Quaternion.Euler(night ? 34f : Mathf.Lerp(9f, 48f, height), 196f + (hour - 12f) * 7f, 0f);
        Sun.color = night ? new Color(0.5f, 0.62f, 1f) : warm;
        Sun.intensity = night ? 0.22f : Mathf.Lerp(0.7f, 1.7f, day);
        if (Weather.Current != null) Weather.Current.SunPower = Sun.intensity;

        var sky = new Material(RenderSettings.skybox);
        sky.SetColor("_Top", Color.Lerp(new Color(0.02f, 0.03f, 0.10f), new Color(0.20f, 0.50f, 0.80f), day));
        sky.SetColor("_Middle", Color.Lerp(new Color(0.06f, 0.09f, 0.22f), new Color(0.52f, 0.74f, 0.88f), day));
        sky.SetColor("_Horizon", night ? new Color(0.13f, 0.16f, 0.30f) : Color.Lerp(new Color(0.98f, 0.55f, 0.32f), new Color(0.86f, 0.90f, 0.90f), Mathf.Clamp01(height * 1.6f)));
        sky.SetColor("_Sun", Sun.color);
        sky.SetFloat("_Stars", night ? 1f : 0f);
        RenderSettings.skybox = sky;
    }

    // ------------------------------------------------------------ board and shelf
    private static readonly Color32[] papers = { new Color32(255, 243, 214, 255), new Color32(250, 214, 120, 255), new Color32(190, 222, 190, 255), new Color32(244, 190, 170, 255) };

    private void PinNotes()
    {
        Mission[] missions = GameManager.Instance.Missions;
        int columns = 10, unlocked = GameManager.Instance.UnlockedMissions;
        TMP_FontAsset title = Resources.Load<TMP_FontAsset>("HUD/SnackCut SDF"), body = Resources.Load<TMP_FontAsset>("Fonts & Materials/Oswald Bold SDF");
        for (int i = 0; i < missions.Length; i++)
        {
            bool open = i < unlocked, done = i < unlocked - 1;
            var note = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(note.GetComponent<Collider>());
            note.name = "Note " + (i + 1);
            note.transform.SetParent(Board, false);
            note.transform.localPosition = new Vector3(((columns - 1) * 0.5f - i % columns) * 0.232f, 0.54f - i / columns * 0.27f, 0.045f + i % 7 * 0.0006f);
            note.transform.localRotation = Quaternion.Euler(0f, 180f, Mathf.Sin(i * 5.3f) * 5f);
            note.transform.localScale = new Vector3(0.205f, 0.235f, 1f);
            var block = new MaterialPropertyBlock();
            var shown = note.GetComponent<MeshRenderer>();
            shown.sharedMaterial = NotePaper;
            block.SetColor("_BaseColor", open ? (Color)papers[i % papers.Length] : new Color(0.62f, 0.52f, 0.40f));
            shown.SetPropertyBlock(block);

            Write(note.transform, title, (i + 1).ToString(), 0.30f, 1.5f, open ? new Color32(226, 59, 46, 255) : new Color32(90, 70, 52, 255));
            Write(note.transform, body, open ? missions[i].Title : "?", -0.02f, 0.62f, new Color32(42, 28, 20, 255));
            Write(note.transform, title, done ? "DONE" : open ? "$" + missions[i].Reward : "LOCKED", -0.31f, 0.8f, done ? new Color32(70, 130, 60, 255) : new Color32(44, 100, 120, 255));
            var pin = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(pin.GetComponent<Collider>());
            pin.transform.SetParent(Board, false);
            pin.transform.localPosition = note.transform.localPosition + new Vector3(0f, 0.105f, 0.008f);
            pin.transform.localScale = Vector3.one * 0.020f;
            pin.GetComponent<MeshRenderer>().sharedMaterial = NotePaper;
            block.SetColor("_BaseColor", new Color(0.8f, 0.15f, 0.12f));
            pin.GetComponent<MeshRenderer>().SetPropertyBlock(block);
        }
    }

    private static void Write(Transform note, TMP_FontAsset font, string text, float y, float size, Color color)
    {
        var words = new GameObject("Words").AddComponent<TextMeshPro>();
        words.transform.SetParent(note, false);
        words.transform.localPosition = new Vector3(0f, y, -0.004f);
        // The note is squashed into shape, the letters should not be.
        words.transform.localScale = new Vector3(1f, 0.205f / 0.235f, 1f);
        words.rectTransform.sizeDelta = new Vector2(0.92f, 0.34f);
        if (font != null) words.font = font;
        words.enableAutoSizing = true;
        words.fontSizeMin = 0.4f;
        words.fontSizeMax = size * 2f;
        words.text = text;
        words.color = color;
        words.alignment = TextAlignmentOptions.Center;
    }

    private void FillTrophies()
    {
        float[] boards = { 1.50f, 1.04f, 0.58f, 0.12f };
        Mission[] missions = GameManager.Instance.Missions;
        for (int i = 0; i < GameManager.Instance.UnlockedMissions - 1 && i < missions.Length; i++)
        {
            Item item = missions[i].Objectives[0].Item;
            GameObject made = Instantiate(item.Prefab, Trophies);
            made.transform.localPosition = new Vector3((i % 13 - 6f) * 0.115f, boards[i / 13], i % 2 * 0.09f - 0.03f);
            made.transform.localRotation = Quaternion.Euler(0f, item.ShelfTurn, 0f);
            made.GetComponent<ItemInstance>().Freeze();
            foreach (Collider part in made.GetComponentsInChildren<Collider>()) part.enabled = false;
        }
    }
}
