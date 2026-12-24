using System;
using UnityEngine;

/// <summary>The pictures and models of what's in the Catalog. Made by Snack Shack > Rebuild Locker.</summary>
public class LockerArt : ScriptableObject
{
    [Serializable]
    public class Entry
    {
        public string Id;
        public Sprite Icon;
        [Tooltip("Hung on the head (hats, faces) or the chest (bags, outfit extras).")]
        public GameObject Model;
        [Tooltip("Outfits: what the thief's body is coloured with.")]
        public Material Suit;
    }

    public Entry[] Entries;
    public Material PlainSuit;
    [Tooltip("The thief's own hair, for when there's no hat.")]
    public GameObject Hair;
    public GameObject Thief;
    public RuntimeAnimatorController Standing;
    [Tooltip("Turns that make a model hung on the bone stand like the thief does.")]
    public Quaternion HeadTurn, ChestTurn;

    private static LockerArt loaded;
    public static LockerArt Current => loaded != null ? loaded : loaded = Resources.Load<LockerArt>("Locker");

    public Entry Find(string id) => Array.Find(Entries, e => e.Id == id);
}
