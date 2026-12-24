using System.Collections;
using UnityEngine;

/// <summary>Something in the apartment that can be used: the job board, wardrobe, laptop, fridge, bed, and so on.</summary>
public class HomeThing : MonoBehaviour
{
    public enum EKind { Board, Wardrobe, Laptop, Fridge, Bed, Television, Radio, Cat, Arcade, Trophies, Stove }

    public EKind Kind;
    [Tooltip("The TV screen or the radio's speaker, if this has one.")]
    public GameObject Part;

    private bool on;
    private AudioSource speaker;
    private ChatBubble bubble;
    private int line;

    private static readonly string[] news =
    {
        "BREAKING NEWS: the Snack Bandit strikes again!",
        "Police: \"We have no crumbs to go on.\"",
        "Weather: rain, storms, and a chance of robberies.",
        "Donut prices rise after another theft.",
        "Sports: local team loses. Again.",
        "Witness: \"They just crouched in a bush. It was very stylish.\"",
        "Museum of Snacks insists its Golden Donut is safe."
    };

    public string Prompt
    {
        get
        {
            switch (Kind)
            {
                case EKind.Board: return "Pick a job";
                case EKind.Wardrobe: return "Get dressed";
                case EKind.Laptop: return "Buy gear";
                case EKind.Fridge: return Gear.Fed ? "Full already" : "Eat a snack";
                case EKind.Bed: return "Sleep";
                case EKind.Television: return on ? "Next channel" : "Watch the news";
                case EKind.Radio: return on ? "Music off" : "Music on";
                case EKind.Cat: return "Pet the cat";
                case EKind.Arcade: return "Play Snack Attack";
                case EKind.Trophies: return "Admire the loot";
                default: return "Look in the pot";
            }
        }
    }

    public void Use()
    {
        GameHUD hud = GameHUD.Instance;
        switch (Kind)
        {
            case EKind.Board: hud.ShowMissions(); break;
            case EKind.Wardrobe: hud.ShowLocker(SnackShack.Shared.Slot.Hat); break;
            case EKind.Laptop: hud.ShowLocker(SnackShack.Shared.Slot.Gear); break;
            case EKind.Arcade: hud.ShowArcade(); break;
            case EKind.Fridge:
                if (Gear.Fed) { hud.Toast("You couldn't eat another bite."); break; }
                Gear.Fed = true;
                Sfx.Clip(Ambience.Munch(), 0.5f);
                hud.Toast("Yum! You'll sprint a little faster on the next job.");
                break;
            case EKind.Bed: Home.Instance.Sleep(); break;
            case EKind.Television:
                on = true;
                Part.SetActive(true);
                Sfx.Pickup();
                hud.Toast(news[line++ % news.Length]);
                break;
            case EKind.Radio:
                on = !on;
                if (speaker == null)
                {
                    speaker = gameObject.AddComponent<AudioSource>();
                    speaker.clip = Ambience.Tune();
                    speaker.loop = true;
                    speaker.spatialBlend = 0.8f;
                    speaker.minDistance = 2.5f;
                    speaker.volume = 0.55f;
                }
                if (on) speaker.Play(); else speaker.Pause();
                Music.Radio = on;
                break;
            case EKind.Cat:
                if (bubble == null) bubble = ChatBubble.On(transform, null);
                string[] words = { "Purrrr...", "Mrow?", "*slow blink*", "Feed me, thief.", "Purr purr purr." };
                bubble.Say(words[line++ % words.Length], ChatBubble.ETone.Normal, 2.4f);
                if (line % 3 == 1) Sfx.At(line % 2 == 0 ? "meow1" : "meow2", transform.position, 0.6f, 9f);
                else Sfx.Clip(Ambience.Purr(), 0.8f);
                StartCoroutine(Wiggle());
                break;
            case EKind.Trophies:
                int done = GameManager.Instance.UnlockedMissions - 1;
                hud.Toast(done == 0 ? "Empty... for now. Loot from every job you pass ends up here." : $"Loot from {done} {(done == 1 ? "job" : "jobs")}. Not bad!");
                break;
            default: hud.Toast("Soup. You think it's soup."); break;
        }
    }

    private IEnumerator Wiggle()
    {
        Vector3 size = transform.localScale;
        for (float t = 0f; t < 1f; t += Time.deltaTime)
        {
            transform.localScale = Vector3.Scale(size, new Vector3(1f + 0.04f * Mathf.Sin(t * 19f) * (1f - t), 1f - 0.06f * Mathf.Sin(t * 19f) * (1f - t), 1f));
            yield return null;
        }
        transform.localScale = size;
    }
}
