using System;
using TMPro;
using UnityEngine;

/// <summary>Text that keeps itself up to date, also while the game is stopped.</summary>
public class LiveText : MonoBehaviour
{
    public Func<string> Say;
    private float next;

    private void Update()
    {
        if (Say == null || Time.unscaledTime < next) return;
        next = Time.unscaledTime + 0.25f;
        GetComponent<TextMeshProUGUI>().text = Say();
    }
}
