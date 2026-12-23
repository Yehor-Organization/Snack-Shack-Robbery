using UnityEngine;

/// <summary>One mission's place: where people walk, pay and leave, and what guards it. One per mission scene.</summary>
public class Location : MonoBehaviour
{
    public static Location Current { get; private set; }

    [Tooltip("Where people wander. Several boxes make places that are not rectangles.")]
    public Area[] Areas;
    [Tooltip("Shoppers queue here and face the way this points.")]
    public Transform Checkout;
    [Tooltip("Where shoppers come from and go to.")]
    public Transform Exit;
    public Getaway Getaway;
    public BagPickup Bag;

    [Tooltip("Who guards this place. Empty means the usual guard.")]
    public NPC GuardPrefab;
    public string GuardName = "guard";

    private void Awake() => Current = this;

    private void OnDestroy()
    {
        if (Current == this) Current = null;
    }

    public Vector3 GetRandomPoint()
    {
        // Big areas are picked more often than small ones.
        float total = 0f;
        foreach (Area area in Areas) total += area.CubeSize.x * area.CubeSize.z;
        float pick = Random.value * total;
        foreach (Area area in Areas)
        {
            pick -= area.CubeSize.x * area.CubeSize.z;
            if (pick <= 0f) return area.GetRandomPoint();
        }
        return Areas[0].GetRandomPoint();
    }
}
