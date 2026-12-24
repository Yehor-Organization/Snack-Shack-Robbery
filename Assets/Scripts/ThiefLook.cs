using System.Collections.Generic;
using SnackShack.Shared;
using UnityEngine;

/// <summary>Dresses a thief model in what is worn.</summary>
public static class ThiefLook
{
    private const string Tag = "Worn ";

    public static void Dress(GameObject thief, ICollection<string> worn, bool bag = true)
    {
        LockerArt art = LockerArt.Current;
        if (art == null || thief == null) return;

        Transform head = null, chest = null;
        var old = new List<GameObject>();
        foreach (Transform t in thief.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == "Head") head = t;
            else if (t.name == "Chest") chest = t;
            else if (t.name.StartsWith(Tag)) old.Add(t.gameObject);
        }
        foreach (GameObject thing in old)
        {
            thing.SetActive(false);
            Object.Destroy(thing);
        }

        Material suit = art.PlainSuit;
        bool hat = false;
        foreach (string id in worn)
        {
            Piece piece = Catalog.Find(id);
            LockerArt.Entry entry = piece == null || piece.Slot == Slot.Gear ? null : art.Find(id);
            if (entry == null || piece.Slot == Slot.Bag && !bag) continue;
            if (entry.Suit != null) suit = entry.Suit;
            if (piece.Slot == Slot.Hat) hat = true;
            bool onHead = piece.Slot == Slot.Hat || piece.Slot == Slot.Face;
            Hang(entry.Model, onHead ? head : chest, onHead ? art.HeadTurn : art.ChestTurn, thief.layer);
        }
        // A party hat is too small to flatten anybody's hair, but the two would still stick through each other.
        if (!hat) Hang(art.Hair, head, art.HeadTurn, thief.layer);
        foreach (SkinnedMeshRenderer body in thief.GetComponentsInChildren<SkinnedMeshRenderer>(true)) body.sharedMaterial = suit;
    }

    private static void Hang(GameObject model, Transform bone, Quaternion turn, int layer)
    {
        if (model == null || bone == null) return;
        GameObject made = Object.Instantiate(model, bone);
        made.name = Tag + model.name;
        made.transform.localPosition = Vector3.zero;
        made.transform.localRotation = turn * model.transform.localRotation;
        foreach (Transform t in made.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = layer;
    }
}
