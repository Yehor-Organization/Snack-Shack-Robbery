using UnityEngine;
using UnityEngine.UI;

/// <summary>Paper snippets raining over a screen. Runs while the game is stopped.</summary>
public class Confetti : MonoBehaviour
{
    private const int Count = 70;
    private readonly RectTransform[] bits = new RectTransform[Count];
    private readonly Vector4[] ways = new Vector4[Count];
    private float age;

    public static void Over(Transform screen, Color[] colours)
    {
        var made = new GameObject("Confetti", typeof(RectTransform)).AddComponent<Confetti>();
        var area = (RectTransform)made.transform;
        area.SetParent(screen, false);
        area.anchorMin = Vector2.zero;
        area.anchorMax = Vector2.one;
        area.sizeDelta = Vector2.zero;
        for (int i = 0; i < Count; i++)
        {
            var bit = new GameObject("Bit", typeof(RectTransform)).AddComponent<Image>();
            bit.raycastTarget = false;
            bit.color = colours[i % colours.Length];
            bit.transform.SetParent(area, false);
            made.bits[i] = bit.rectTransform;
            bit.rectTransform.anchorMin = bit.rectTransform.anchorMax = new Vector2(Random.value, 1f);
            bit.rectTransform.sizeDelta = new Vector2(Random.Range(10f, 18f), Random.Range(16f, 26f));
            // delay, speed, swing, own
            made.ways[i] = new Vector4(Random.Range(0f, 2.2f), Random.Range(190f, 340f), Random.Range(20f, 60f), Random.value * 6f);
        }
        made.Update();
    }

    private void Update()
    {
        age += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
        for (int i = 0; i < Count; i++)
        {
            Vector4 way = ways[i];
            float t = Mathf.Max(0f, age - way.x);
            bits[i].anchoredPosition = new Vector2(Mathf.Sin(t * 2.4f + way.w) * way.z, 30f - t * way.y);
            bits[i].localRotation = Quaternion.Euler(0f, 0f, (t * 140f + way.w * 60f) * (i % 2 == 0 ? 1f : -1f));
            bits[i].localScale = new Vector3(1f, Mathf.Cos(t * 6f + way.w), 1f);
        }
        if (age > 9f) Destroy(gameObject);
    }
}
