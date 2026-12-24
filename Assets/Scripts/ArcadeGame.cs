using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>Snack Attack: catch the snacks with the bag, dodge the badges. Runs while the rest of the game is stopped.</summary>
public class ArcadeGame : MonoBehaviour
{
    public const float Width = 690f, Height = 520f;
    private static int Best => SnackShack.Online.Progress.State.ArcadeBest;

    private class Thing { public Image Image; public bool Bad; public float Speed, Spin; }

    private readonly List<Thing> things = new List<Thing>();
    private List<Sprite> snacks;
    private Sprite badge;
    private Func<Sprite, Image> make;
    private TextMeshProUGUI scoreText, message;
    private Image bag;
    private float next, x, time;
    private int score, lives;
    private bool running;

    public void Begin(List<Sprite> snacks, Sprite badge, Sprite bagSprite, Func<Sprite, Image> make, TextMeshProUGUI scoreText, TextMeshProUGUI message)
    {
        this.snacks = snacks;
        this.badge = badge;
        this.make = make;
        this.scoreText = scoreText;
        this.message = message;
        bag = make(bagSprite);
        bag.rectTransform.sizeDelta = Vector2.one * 78f;
        message.text = "Catch the snacks!\nDodge the badges!\n\nClick to start";
        ShowScore();
    }

    private static bool Pressed => Pointer.current != null && Pointer.current.press.wasPressedThisFrame || Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;

    private void Update()
    {
        float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
        if (!running)
        {
            if (Pressed && RectTransformUtility.RectangleContainsScreenPoint((RectTransform)transform, Pointer.current != null ? Pointer.current.position.ReadValue() : Vector2.zero)) Restart();
            return;
        }

        time += dt;
        Steer(dt);
        next -= dt;
        if (next <= 0f)
        {
            next = Mathf.Max(0.26f, 0.85f - time * 0.012f);
            Drop();
        }

        for (int i = things.Count - 1; i >= 0; i--)
        {
            Thing thing = things[i];
            RectTransform rect = thing.Image.rectTransform;
            rect.anchoredPosition += Vector2.down * thing.Speed * dt;
            rect.Rotate(0f, 0f, thing.Spin * dt);
            Vector2 at = rect.anchoredPosition;
            bool caught = Mathf.Abs(at.x - x) < 52f && Mathf.Abs(at.y - bag.rectTransform.anchoredPosition.y) < 40f;
            if (!caught && at.y > -Height * 0.5f - 40f) continue;

            if (caught && !thing.Bad) { score++; Sfx.Pickup(); }
            // A caught badge or a dropped snack costs a life.
            else if (caught == thing.Bad) { lives--; Sfx.Hide(); }
            Destroy(thing.Image.gameObject);
            things.RemoveAt(i);
            ShowScore();
        }
        if (lives <= 0) End();
    }

    private void Steer(float dt)
    {
        float edge = Width * 0.5f - 40f;
        if (Pointer.current != null && Pointer.current.delta.ReadValue().sqrMagnitude > 0f && RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, Pointer.current.position.ReadValue(), null, out Vector2 local)) x = local.x;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 620f * dt;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 620f * dt;
        }
        x = Mathf.Clamp(x, -edge, edge);
        bag.rectTransform.anchoredPosition = new Vector2(x, -Height * 0.5f + 46f);
    }

    private void Drop()
    {
        bool bad = UnityEngine.Random.value < Mathf.Min(0.45f, 0.18f + time * 0.004f);
        Image image = make(bad ? badge : snacks[UnityEngine.Random.Range(0, snacks.Count)]);
        if (bad) image.color = new Color32(90, 170, 220, 255);
        image.rectTransform.anchoredPosition = new Vector2(UnityEngine.Random.Range(-1f, 1f) * (Width * 0.5f - 40f), Height * 0.5f + 40f);
        things.Add(new Thing { Image = image, Bad = bad, Speed = UnityEngine.Random.Range(190f, 260f) + time * 5f, Spin = UnityEngine.Random.Range(-140f, 140f) });
    }

    private void Restart()
    {
        running = true;
        score = 0;
        lives = 3;
        time = 0f;
        next = 0.4f;
        message.text = "";
        ShowScore();
    }

    private void End()
    {
        running = false;
        foreach (Thing thing in things) Destroy(thing.Image.gameObject);
        things.Clear();
        bool best = score > Best;
        if (best) SnackShack.Online.Progress.Do(SnackShack.Shared.OpKinds.Arcade, amount: score);
        message.text = $"{(best ? "New high score!" : "Busted!")}\n{score}\n\nClick to play again";
        message.transform.SetAsLastSibling();
        ShowScore();
    }

    private void ShowScore() => scoreText.text = running ? $"Snacks {score}   Lives {Mathf.Max(0, lives)}" : $"Best {Best}";
}
