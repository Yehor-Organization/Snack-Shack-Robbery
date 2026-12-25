using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>Fills the aisles with products and keeps track of every shelf spot.</summary>
public class AisleStocker : MonoBehaviour
{
    public class Spot
    {
        public Item Item;
        public Vector3 Position;
        public Quaternion Rotation;
        /// <summary>Where someone stands to reach this spot.</summary>
        public Vector3 StandPoint;
        public GameObject Instance;
        public bool IsEmpty => Instance == null;
    }

    public static AisleStocker Instance { get; private set; }

    [Tooltip("Each section of shelf holds one kind of product.")]
    [SerializeField] private float sectionLength = 2.5f;
    [SerializeField, Range(0f, 1f)] private float fill = 0.8f;
    [SerializeField] private int maxItems = 350;

    private readonly List<Spot> spots = new List<Spot>();
    public IReadOnlyList<Spot> Spots => spots;

    private void Awake() => Instance = this;

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void Stock(Mission mission)
    {
        if (spots.Count == 0) FindSpots(mission);
        foreach (var spot in spots)
            if (spot.IsEmpty && (Random.value < fill || IsShort(mission, spot.Item))) Fill(spot);
    }

    public void Fill(Spot spot)
    {
        spot.Instance = Instantiate(spot.Item.Prefab, spot.Position, spot.Rotation, transform);
        ItemInstance instance = spot.Instance.GetComponent<ItemInstance>();
        instance.item = spot.Item;
        instance.Freeze();
    }

    public Spot RandomSpot(bool empty)
    {
        for (int i = 0; i < 40 && spots.Count > 0; i++)
        {
            Spot spot = spots[Random.Range(0, spots.Count)];
            if (spot.IsEmpty == empty) return spot;
        }
        return null;
    }

    /// <summary>Something to buy, but never the last few of what the thief needs.</summary>
    public Spot SpotForShopper()
    {
        Mission mission = GameManager.Instance == null ? null : GameManager.Instance.Mission;
        for (int i = 0; i < 12; i++)
        {
            Spot spot = RandomSpot(false);
            if (spot == null || mission == null || !IsShort(mission, spot.Item, 3)) return spot;
        }
        return null;
    }

    /// <summary>Not enough of a wanted product is out yet.</summary>
    private bool IsShort(Mission mission, Item item, int spare = 2)
    {
        foreach (var objective in mission.Objectives)
            if (objective.Item == item) return spots.FindAll(s => s.Item == item && !s.IsEmpty).Count < objective.Amount + spare;
        return false;
    }

    private void FindSpots(Mission mission)
    {
        var sections = new List<Section>();
        foreach (Shelf shelf in FindObjectsByType<Shelf>())
            foreach (float level in shelf.Levels)
                for (float start = 0.1f; start + 0.4f < shelf.Length; start += sectionLength)
                    foreach (int side in new[] { -1, 1 })
                        if (side > 0 ? shelf.Front : shelf.Back)
                            sections.Add(new Section { Shelf = shelf, Level = level, From = start, To = Mathf.Min(start + sectionLength, shelf.Length) - 0.1f, Side = side });

        // Shuffle so the item limit thins out every shelf instead of leaving the last ones empty.
        for (int i = sections.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (sections[i], sections[j]) = (sections[j], sections[i]);
        }

        // What the thief came for goes out first, then whatever there is least of.
        var used = new Dictionary<Item, int>();
        foreach (var objective in mission.Objectives) used[objective.Item] = -1;
        foreach (Section section in sections)
        {
            if (spots.Count >= maxItems) break;
            Item product = null;
            foreach (Item option in section.Shelf.Products)
                if (product == null || Count(used, option) < Count(used, product)) product = option;
            if (product == null) continue;

            if (AddSpots(section, product)) used[product] = Count(used, product) + 1;
        }
    }

    private static int Count(Dictionary<Item, int> used, Item item) => used.TryGetValue(item, out int n) ? n : 0;

    private class Section
    {
        public Shelf Shelf;
        public float Level, From, To;
        public int Side;
    }

    /// <summary>The floor that was found is in the next room.</summary>
    private static bool WallBetween(Vector3 stand, Vector3 product, Transform shelf)
    {
        Vector3 from = stand + Vector3.up * 1.5f, to = new Vector3(product.x, from.y, product.z);
        foreach (RaycastHit hit in Physics.RaycastAll(from, to - from, Vector3.Distance(from, to), Vision.BlockingMask, QueryTriggerInteraction.Ignore))
        {
            if (hit.collider.GetComponentInParent<ItemInstance>() != null) continue;
            // The shelf itself may be in the way, but it reaches around the product.
            Bounds box = hit.collider.bounds;
            box.Expand(0.2f);
            if (!box.Contains(new Vector3(product.x, box.center.y, product.z))) return true;
            // The box round a slanted wall is much bigger than the wall, so measure to the wall itself.
            if (hit.collider.transform.IsChildOf(shelf) || hit.collider is MeshCollider mesh && !mesh.convex) continue;
            Vector3 beside = new Vector3(product.x, hit.point.y, product.z);
            if (Vector3.Distance(hit.collider.ClosestPoint(beside), beside) > 0.3f) return true;
        }
        return false;
    }

    private bool AddSpots(Section section, Item product)
    {
        Transform shelf = section.Shelf.transform;
        Vector3 outward = shelf.forward * section.Side;
        bool any = false;
        for (float d = section.From + product.ShelfSpacing * 0.5f; d <= section.To; d += product.ShelfSpacing)
        {
            Vector3 position = shelf.position + shelf.right * (d - section.Shelf.Length * 0.5f) + outward * section.Shelf.Row + Vector3.up * (section.Level + 0.005f);
            Vector3 stand = position + outward * section.Shelf.Reach;
            stand.y = 0f;
            // No floor to stand on means this side faces a wall.
            if (!NavMesh.SamplePosition(stand, out NavMeshHit hit, 0.7f, NavMesh.AllAreas) || WallBetween(hit.position, position, shelf)) continue;

            spots.Add(new Spot
            {
                Item = product,
                Position = position,
                Rotation = Quaternion.LookRotation(outward) * Quaternion.Euler(0f, product.ShelfTurn, 0f),
                StandPoint = hit.position
            });
            any = true;
        }
        return any;
    }
}
