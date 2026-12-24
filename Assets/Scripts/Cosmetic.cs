using UnityEngine;

/// <summary>Something to wear, on show in a mission. Carry it out of there and it's yours for good.</summary>
public class Cosmetic : MonoBehaviour
{
    public string Id;
    [Tooltip("The part that turns slowly.")]
    public Transform Shown;

    private float nextGlint;

    private SnackShack.Shared.Piece Piece => SnackShack.Shared.Catalog.Find(Id);
    public string Prompt => "Steal the " + Piece.Name.ToLowerInvariant().Replace("king's", "King's");

    private void Start()
    {
        if (Gear.Owns(Id)) Shown.gameObject.SetActive(false);
        if (!Shown.gameObject.activeSelf) enabled = false;
    }

    public bool Taken => !Shown.gameObject.activeSelf;

    public void Take()
    {
        if (Taken) return;
        Shown.gameObject.SetActive(false);
        enabled = false;
        GameManager.Instance.Prizes.Add(Id);
        PlayerController.Instance.MarkSuspicious(1.5f);
        Effects.Sparkle(Shown.position + Vector3.up * 0.1f, Effects.Gold, 26, 1.8f);
        Sfx.Win();
        GameHUD.Instance.Toast($"{Piece.Name}! Get away with it and it goes in your locker.");
    }

    private void Update()
    {
        Shown.Rotate(0f, 28f * Time.deltaTime, 0f, Space.World);
        if (Time.time < nextGlint) return;
        nextGlint = Time.time + Random.Range(0.5f, 1.1f);
        Effects.Sparkle(Shown.position + Vector3.up * 0.12f + Random.insideUnitSphere * 0.16f, Effects.Gold, 1, 0.1f);
    }
}
