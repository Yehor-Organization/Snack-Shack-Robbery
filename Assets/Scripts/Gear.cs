using System.Collections.Generic;
using UnityEngine;

/// <summary>Things the thief buys on the laptop and puts on at the wardrobe. Two can be worn at a time.</summary>
public static class Gear
{
    public class Piece
    {
        public string Id, Name, Text, Icon;
        public int Price;
    }

    public const int Worn = 2;

    public static readonly Piece[] All =
    {
        new Piece { Id = "shoes", Name = "Soft socks", Price = 40, Icon = "crouch", Text = "Guards hear you running from half as far." },
        new Piece { Id = "glasses", Name = "Fake moustache", Price = 60, Icon = "eye", Text = "People get suspicious 40% slower." },
        new Piece { Id = "runner", Name = "Racing trainers", Price = 80, Icon = "burst", Text = "Sprint 20% faster." },
        new Piece { Id = "pockets", Name = "Deep pockets", Price = 110, Icon = "bag", Text = "Two extra pockets, as quick as the others." },
        new Piece { Id = "jammer", Name = "Camera jammer", Price = 140, Icon = "shield", Text = "Cameras stay off twice as long, from twice as far." },
        new Piece { Id = "gloves", Name = "Quick gloves", Price = 160, Icon = "check", Text = "Hide loot in half the time." }
    };

    public static bool Owns(string id) => PlayerPrefs.GetInt("Own " + id, 0) == 1;
    public static bool Wears(string id) => PlayerPrefs.GetInt("Wear " + id, 0) == 1;

    public static int WornCount
    {
        get
        {
            int n = 0;
            foreach (Piece piece in All) if (Wears(piece.Id)) n++;
            return n;
        }
    }

    public static void Buy(string id)
    {
        PlayerPrefs.SetInt("Own " + id, 1);
        PlayerPrefs.Save();
    }

    /// <summary>False when both places are taken.</summary>
    public static bool Toggle(string id)
    {
        if (!Wears(id) && WornCount >= Worn) return false;
        PlayerPrefs.SetInt("Wear " + id, Wears(id) ? 0 : 1);
        PlayerPrefs.Save();
        return true;
    }

    public static float NoiseScale => Wears("shoes") ? 0.5f : 1f;
    public static float WorryScale => Wears("glasses") ? 0.6f : 1f;
    public static float SprintScale => (Wears("runner") ? 1.2f : 1f) * (Fed ? 1.08f : 1f);
    public static float CameraScale => Wears("jammer") ? 2f : 1f;
    public static float HideScale => Wears("gloves") ? 0.5f : 1f;
    public static int ExtraPockets => Wears("pockets") ? 2 : 0;

    /// <summary>A snack from the fridge gives a little extra speed on the next job.</summary>
    public static bool Fed { get; set; }
}
