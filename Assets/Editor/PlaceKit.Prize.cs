using System.Linq;
using SnackShack.Shared;
using UnityEditor;
using UnityEngine;

/// <summary>The one thing to wear that can be stolen in a place, on a pedestal near the bag.</summary>
public partial class PlaceKit
{
    // Where to look for room, in places without a bag or with a better spot than next to it
    private static readonly System.Collections.Generic.Dictionary<string, Vector2> spots = new System.Collections.Generic.Dictionary<string, Vector2>
    {
        { "Farm", new Vector2(21f, 14f) }, { "HotSprings", new Vector2(-21.2f, 27.2f) }, { "DinoPark", new Vector2(-8.2f, 29.4f) }, { "Pyramid", new Vector2(0.6f, 27.6f) }, { "ChristmasMarket", new Vector2(-23.6f, 15.4f) }, { "RaceTrack", new Vector2(2.4f, -18.8f) }, { "CanalCity", new Vector2(29.4f, 16.8f) }, { "WizardSchool", new Vector2(22.4f, 12.8f) }, { "Airship", new Vector2(0f, 28.6f) }, { "Atlantis", new Vector2(19.6f, 26f) }, { "GiantsKitchen", new Vector2(21.3f, 29.3f) }, { "Vineyard", new Vector2(-15.6f, 25.6f) }, { "Circus", new Vector2(-15.2f, 30.5f) }, { "Hospital", new Vector2(25.2f, -4.3f) }, { "TvStation", new Vector2(13f, 7.5f) }, { "GrandHotel", new Vector2(10.3f, 20.9f) }, { "OilRig", new Vector2(28.6f, -4.2f) }, { "Submarine", new Vector2(-7.6f, 24.4f) }, { "CheeseCave", new Vector2(23f, 3.4f) }, { "Bakery", new Vector2(12.5f, 4.5f) }, { "SwimmingPool", new Vector2(3.6f, -10.4f) }, { "ToyShop", new Vector2(-9f, 14.6f) }, { "Castle", new Vector2(-4f, 18.8f) }, { "PirateShip", new Vector2(-14.8f, -2.4f) }
    };

    public void Prize(string scene, BagPickup bag)
    {
        Piece piece = Catalog.Pieces.FirstOrDefault(p => p.FoundIn == scene);
        if (piece == null) return;
        bool own = spots.TryGetValue(scene, out Vector2 spot);
        if (!own && bag == null) { Debug.LogError(name + ": say where " + piece.Id + " goes"); return; }
        Vector3 near = own ? new Vector3(spot.x, 0.8f, spot.y) : bag.transform.position;
        Physics.SyncTransforms();

        // The closest free spot: room for the pedestal, open in front, and something behind it so it isn't in the way.
        Vector3 best = Vector3.zero;
        float score = float.MaxValue, turn = 0f;
        for (float x = -5f; x <= 5f; x += 0.25f)
            for (float z = -5f; z <= 5f; z += 0.25f)
            {
                var at = new Vector3(near.x + x, 0f, near.z + z);
                float far = new Vector2(x, z).magnitude;
                if (!own && far < 1.3f || far > 5f || far - 0.5f >= score) continue;
                if (Physics.CheckBox(at + Vector3.up * 0.95f, new Vector3(0.38f, 0.75f, 0.38f), Quaternion.identity, ~0, QueryTriggerInteraction.Collide)) continue;
                // The same room as the bag
                if (Physics.Linecast(near + Vector3.up * 0.6f, at + Vector3.up * 1.5f, ~0, QueryTriggerInteraction.Ignore)) continue;
                for (int i = 0; i < 4; i++)
                {
                    Vector3 way = Quaternion.Euler(0f, i * 90f, 0f) * Vector3.forward;
                    if (Physics.CheckBox(at + way * 1.0f + Vector3.up * 0.95f, new Vector3(0.42f, 0.75f, 0.42f), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore)) continue;
                    bool back = Physics.Raycast(at + Vector3.up * 0.7f, -way, 0.95f, ~0, QueryTriggerInteraction.Ignore);
                    float cost = far + (back ? 0f : 2.5f);
                    if (cost >= score) continue;
                    score = cost;
                    best = at;
                    turn = i * 90f;
                }
            }
        if (score == float.MaxValue) { Debug.LogError(name + ": no room for " + piece.Id); return; }

        var holder = new GameObject("Prize " + piece.Id);
        holder.transform.SetParent(Root);
        holder.transform.SetPositionAndRotation(best, Quaternion.Euler(0f, turn, 0f));
        var prize = holder.AddComponent<Cosmetic>();
        prize.Id = piece.Id;
        bool suit = piece.Id == "outfit_space";       // the moon suit stands by itself, everything else lies on a pedestal
        float top = 0f;
        if (!suit)
        {
            Put("pedestal", best.x, best.z, turn);
            top = 0.96f;
        }
        var shown = new GameObject("Shown").transform;
        shown.SetParent(holder.transform, false);
        GameObject model = StoreDressing.Place(suit ? "space_suit" : piece.Slot == Slot.Outfit ? "folded_rig" : piece.Id, shown, holder.transform.position, 0f);
        model.transform.localRotation = Quaternion.identity;
        // Its middle goes over the pedestal, its lowest point on top of it.
        Bounds b = Local(model);
        model.transform.localPosition = new Vector3(-b.center.x, -b.min.y, -b.center.z);
        shown.localPosition = Vector3.up * (top + 0.02f);
        prize.Shown = shown;
        var box = holder.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.center = new Vector3(0f, top + b.size.y * 0.5f, 0f);
        box.size = new Vector3(Mathf.Max(0.35f, b.size.x), b.size.y + 0.1f, Mathf.Max(0.35f, b.size.x));
        Debug.Log(name + ": " + piece.Id + " at " + best);
    }
}
