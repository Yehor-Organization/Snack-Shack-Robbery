using UnityEngine;

public class NPCGenerator : MonoBehaviour
{
    [SerializeField] NPC guardPrefab;
    [SerializeField] NPC workerPrefab;
    [Tooltip("Shoppers and shoplifters are picked from these at random.")]
    [SerializeField] NPC[] shopperPrefabs;

    public void Spawn(Mission mission)
    {
        Location place = Location.Current;
        for (int i = 0; i < mission.Guards; i++)
            Create("Guard", place.GuardPrefab != null ? place.GuardPrefab : guardPrefab).gameObject.AddComponent<GuardAI>();

        for (int i = 0; i < mission.Workers; i++)
            Create("Worker", workerPrefab).gameObject.AddComponent<WorkerAI>();

        for (int i = 0; i < mission.Customers; i++)
            Create("Customer", RandomShopper()).gameObject.AddComponent<CustomerAI>();

        // Named like any other shopper: the backpack is the only giveaway.
        for (int i = 0; i < mission.Shoplifters; i++)
            Create("Customer", RandomShopper()).gameObject.AddComponent<ShoplifterAI>();
    }

    private NPC RandomShopper() => shopperPrefabs[Random.Range(0, shopperPrefabs.Length)];

    private NPC Create(string npcName, NPC prefab)
    {
        Quaternion rotation = Quaternion.Euler(0f, Random.Range(0, 360f), 0f);
        NPC npc = Instantiate(prefab, FindStartPoint(), rotation);
        npc.name = npcName;

        npc.ChangeLook();
        return npc;
    }

    private Vector3 FindStartPoint()
    {
        Vector3 point = Location.Current.GetRandomPoint();
        for (int i = 0; i < 10 && PlayerController.Instance != null; i++)
        {
            if (Vector3.Distance(point, PlayerController.Instance.transform.position) > 10f) break;
            point = Location.Current.GetRandomPoint();
        }
        return point;
    }
}
