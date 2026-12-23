using TMPro;
using UnityEngine;

/// <summary>A speech bubble over somebody's head. It grows with distance so it stays readable, and fades out far away.</summary>
public class ChatBubble : MonoBehaviour
{
    public enum ETone { Normal, Worried, Angry }

    private static readonly Color Ink = new Color32(42, 28, 20, 255);
    private static readonly Color[] papers = { new Color32(255, 248, 230, 255), new Color32(255, 214, 110, 255), new Color32(240, 104, 84, 255) };
    private static Sprite panel, tail;
    private static TMP_FontAsset font;

    private const float Range = 17f;

    private Transform head;
    private SpriteRenderer back, point;
    private TextMeshPro words;
    private float until, born;
    private Vector2 size;

    public bool IsOpen => Time.time < until;

    public static ChatBubble On(Transform owner, Transform head)
    {
        var made = new GameObject("Chat Bubble").AddComponent<ChatBubble>();
        made.transform.SetParent(owner, false);
        made.head = head;
        made.Build();
        return made;
    }

    private void Build()
    {
        if (panel == null) panel = Resources.Load<Sprite>("HUD/panel");
        if (font == null) font = Resources.Load<TMP_FontAsset>("Fonts & Materials/Oswald Bold SDF");
        if (tail == null) tail = Tail();

        point = Part("Tail", tail, 20);
        back = Part("Paper", panel, 21);
        back.drawMode = SpriteDrawMode.Sliced;
        words = new GameObject("Words").AddComponent<TextMeshPro>();
        words.transform.SetParent(transform, false);
        words.transform.localPosition = new Vector3(0f, 0f, -0.01f);
        if (font != null) words.font = font;
        words.fontSize = 1.9f;
        words.color = Ink;
        words.alignment = TextAlignmentOptions.Center;
        words.sortingOrder = 22;
        gameObject.SetActive(false);
    }

    private SpriteRenderer Part(string label, Sprite sprite, int order)
    {
        var part = new GameObject(label).AddComponent<SpriteRenderer>();
        part.transform.SetParent(transform, false);
        part.sprite = sprite;
        part.sortingOrder = order;
        return part;
    }

    private static Sprite Tail()
    {
        const int n = 32;
        var picture = new Texture2D(n, n, TextureFormat.RGBA32, false);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
                picture.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01((y + 1) * 0.5f - Mathf.Abs(x - n * 0.42f - (n - y) * 0.12f) + 0.5f)));
        picture.Apply();
        return Sprite.Create(picture, new Rect(0, 0, n, n), new Vector2(0.5f, 1f), 130f);
    }

    public void Say(string text, ETone tone, float seconds)
    {
        // People mumble in a voice of their own.
        NPC speaker = GetComponentInParent<NPC>();
        if (speaker != null)
        {
            float voice = 0.82f + Mathf.Abs(speaker.GetHashCode() % 100) * 0.0045f;
            Sfx.At("mumble" + Random.Range(1, 7), transform.position, tone == ETone.Normal ? 0.35f : 0.6f, tone == ETone.Angry ? 18f : 11f, voice * (tone == ETone.Worried ? 1.15f : tone == ETone.Angry ? 0.88f : 1f));
        }
        words.text = text;
        Vector2 wanted = words.GetPreferredValues(text, 1.75f, 10f);
        size = new Vector2(Mathf.Min(1.75f, wanted.x) + 0.26f, wanted.y + 0.18f);
        words.rectTransform.sizeDelta = new Vector2(Mathf.Min(1.75f, wanted.x) + 0.04f, wanted.y);
        // The panel picture is drawn for screens, so its corners are scaled down for the world.
        const float corner = 0.35f;
        back.transform.localScale = Vector3.one * corner;
        back.size = size / corner;
        back.color = point.color = papers[(int)tone];
        point.transform.localPosition = new Vector3(0f, -size.y * 0.5f + 0.03f, 0f);
        born = Time.time;
        until = Time.time + seconds;
        gameObject.SetActive(true);
        LateUpdate();
    }

    public void Close()
    {
        until = 0f;
        gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        if (!IsOpen || Camera.main == null)
        {
            if (Time.time >= until) gameObject.SetActive(false);
            return;
        }
        Transform eye = Camera.main.transform;
        Vector3 top = (head != null ? head.position : transform.parent.position + Vector3.up * 1.6f) + Vector3.up * 0.36f;
        float away = Vector3.Distance(eye.position, top);
        float pop = Mathf.Clamp01((Time.time - born) * 7f);
        pop = 1f + 0.16f * Mathf.Sin(pop * Mathf.PI) - (1f - pop);
        float scale = Mathf.Clamp(away * 0.19f, 0.62f, 1.9f) * pop / Mathf.Max(0.01f, transform.parent.lossyScale.x);
        transform.localScale = Vector3.one * scale;
        transform.SetPositionAndRotation(top + Vector3.up * size.y * 0.5f * scale, eye.rotation);

        float alpha = Mathf.Clamp01((Range - away) * 0.5f) * Mathf.Clamp01((until - Time.time) * 4f);
        words.alpha = alpha;
        Color c = back.color;
        c.a = alpha;
        back.color = point.color = c;
    }
}
