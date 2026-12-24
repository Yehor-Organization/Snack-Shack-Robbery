using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Moves a dialog up so the field someone is typing in sits right above the phone's keyboard.</summary>
public class KeyboardLift : MonoBehaviour
{
    /// <summary>Pretends a keyboard covers this much of the screen (0 to 1), to try it in the editor.</summary>
    public static float Pretend;

    public TMP_InputField[] Fields;

    private const float Gap = 14f;
    private const float Linger = 0.25f;
    private readonly Vector3[] corners = new Vector3[4];
    private RectTransform panel, shadow;
    private Vector2 panelHome, shadowHome;
    private Canvas canvas;
    private float lift, goal, lastTyping = -1f, share, nextLook;

    private void Start()
    {
        panel = (RectTransform)transform;
        // AddDialog puts the shadow right behind the panel.
        shadow = (RectTransform)panel.parent.GetChild(panel.GetSiblingIndex() - 1);
        panelHome = panel.anchoredPosition;
        shadowHome = shadow.anchoredPosition;
        canvas = GetComponentInParent<Canvas>().rootCanvas;
    }

    private void Update()
    {
        TMP_InputField typing = System.Array.Find(Fields, f => f != null && f.isFocused);
        float covered = typing == null ? 0f : Covered();
        if (covered > 0f)
        {
            lastTyping = Time.unscaledTime;
            ((RectTransform)typing.transform).GetWorldCorners(corners);
            float scale = canvas.scaleFactor;
            float bottom = corners[0].y / scale - lift, top = corners[1].y / scale - lift, screen = Screen.height / scale;
            goal = Mathf.Max(0f, Mathf.Min(covered * screen + Gap - bottom, screen - Gap - top));
        }
        // Stays put while a finger is down and between two fields, so nothing slides away from under a tap.
        else if (Time.unscaledTime - lastTyping > Linger && (Pointer.current == null || !Pointer.current.press.isPressed)) goal = 0f;

        lift = Mathf.Abs(goal - lift) < 0.5f ? goal : Mathf.Lerp(lift, goal, 1f - Mathf.Exp(-14f * Time.unscaledDeltaTime));
        panel.anchoredPosition = panelHome + Vector2.up * lift;
        shadow.anchoredPosition = shadowHome + Vector2.up * lift;
    }

    /// <summary>How much of the screen's height the keyboard covers.</summary>
    private float Covered()
    {
        if (Pretend > 0f) return Pretend;
        if (!TouchScreenKeyboard.visible) return 0f;
        if (Time.unscaledTime < nextLook) return share;
        nextLook = Time.unscaledTime + 0.1f;
        share = TouchScreenKeyboard.area.height / Screen.height;
#if UNITY_ANDROID && !UNITY_EDITOR
        // Unity doesn't say how tall the keyboard is on Android.
        try
        {
            using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
            using var window = activity.Call<AndroidJavaObject>("getWindow");
            using var view = window.Call<AndroidJavaObject>("getDecorView");
            using var seen = new AndroidJavaObject("android.graphics.Rect");
            view.Call("getWindowVisibleDisplayFrame", seen);
            int height = view.Call<int>("getHeight");
            if (height > 0) share = Mathf.Max(share, 1f - seen.Get<int>("bottom") / (float)height);
        }
        catch (AndroidJavaException e) { Debug.LogWarning("Keyboard height: " + e.Message); }
#endif
        // A phone that doesn't say: keyboards take about half of a screen held sideways.
        if (share < 0.15f) share = 0.55f;
        return share;
    }
}
