using UnityEngine;

/// <summary>What the thief holds: flies in from the shelf, sways along, and slips out of sight when it is hidden.</summary>
public class HeldItem : MonoBehaviour
{
    private Vector3 from, sway, size;
    private float age = 1f, stow, stowTime;
    private Quaternion turn, lastView;

    public void FlyFrom(Vector3 world)
    {
        from = transform.parent.InverseTransformPoint(world);
        age = 0f;
        Update();
    }

    public void Stow(float seconds)
    {
        stow = 0f;
        stowTime = seconds;
    }

    private void Awake()
    {
        turn = transform.localRotation;
        size = transform.localScale;
        lastView = transform.parent.rotation;
    }

    private void Update()
    {
        if (Time.deltaTime <= 0f && age > 0f) return;
        age += Time.deltaTime / 0.22f;
        float k = Mathf.Clamp01(age), ease = 1f - (1f - k) * (1f - k);
        Vector3 at = Vector3.Lerp(from, Vector3.zero, ease) + Vector3.up * Mathf.Sin(ease * Mathf.PI) * 0.12f * (age < 1f ? 1f : 0f);
        // A little bounce on arrival.
        float after = Mathf.Max(0f, age - 1f), bounce = 1f + 0.16f * Mathf.Sin(after * 9f) * Mathf.Exp(-after * 3.2f);

        // Lags behind the view, and bobs with the steps.
        Quaternion view = transform.parent.rotation, moved = Quaternion.Inverse(view) * lastView;
        lastView = view;
        Vector3 drag = moved * Vector3.forward - Vector3.forward;
        sway = Vector3.ClampMagnitude(Vector3.Lerp(sway + drag * 0.35f, Vector3.zero, 1f - Mathf.Exp(-9f * Time.deltaTime)), 0.09f);
        at += sway;

        if (stowTime > 0f)
        {
            stow = Mathf.Min(1f, stow + Time.deltaTime / stowTime);
            float down = stow * stow;
            at += new Vector3(-0.10f, -0.38f, -0.12f) * down;
            bounce *= 1f - 0.45f * down;
            transform.localRotation = turn * Quaternion.Euler(35f * down, 0f, 25f * down);
        }
        transform.localPosition = at;
        transform.localScale = size * bounce;
    }
}
