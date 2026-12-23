using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Pop-in, hover and pulse animation for UI. Runs while the game is paused.</summary>
public class UIAnim : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public float PopDelay = -1f;
    public bool Hover;
    public float Pulse;
    public float Spin;

    private const float PopLength = 0.35f;
    private float age;
    private float hoverScale = 1f;
    private bool inside;
    private bool pressed;
    private bool settled;

    private void OnEnable()
    {
        age = 0f;
        inside = false;
        pressed = false;
        settled = false;
        Apply();
    }

    private void Update()
    {
        // A long loading frame must not skip the animation.
        age += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
        float target = !Hover ? 1f : pressed ? 0.96f : inside ? 1.06f : 1f;
        hoverScale = Mathf.Lerp(hoverScale, target, Time.unscaledDeltaTime * 16f);
        Apply();

        // Checked here, not in OnEnable, because PopDelay is set after the component is added.
        if (!settled)
        {
            RedrawText();
            settled = age > PopDelay + PopLength;
        }
    }

    private void Apply()
    {
        float pop = 1f;
        if (PopDelay >= 0f)
        {
            // Overshoots slightly, then settles.
            float t = Mathf.Clamp01((age - PopDelay) / PopLength) - 1f;
            pop = 1f + 2.7f * t * t * t + 1.7f * t * t;
        }
        float pulse = 1f + Mathf.Sin(age * 7f) * Pulse;
        transform.localScale = Vector3.one * Mathf.Max(0.01f, pop * hoverScale * pulse);
        if (Spin != 0f) transform.localRotation = Quaternion.Euler(0f, 0f, age * Spin);
    }

    // TextMeshPro bakes sharpness for the current size into the text. Without a redraw,
    // text that started tiny stays a row of solid blocks.
    private void RedrawText()
    {
        foreach (TMP_Text text in GetComponentsInChildren<TMP_Text>()) text.ForceMeshUpdate();
    }

    public void Replay()
    {
        age = 0f;
        settled = false;
    }

    public void OnPointerEnter(PointerEventData data)
    {
        if (Hover && !inside) Sfx.Hover();
        inside = true;
    }

    public void OnPointerExit(PointerEventData data) => inside = false;
    public void OnPointerDown(PointerEventData data) => pressed = true;
    public void OnPointerUp(PointerEventData data) => pressed = false;
}
