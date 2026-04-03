
using UnityEngine;

public  class NPCGenerator : MonoBehaviour
{
    [SerializeField] NPC npcPrefab;
    [SerializeField] Area area;
    [SerializeField] int count = 15;

    private void Start()
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 position = area.GetRandomPoint();
            Quaternion rotation = Quaternion.Euler(0f, Random.Range(0, 360f), 0f);

            NPC NPC = Instantiate(npcPrefab, position, rotation);
            NPC.GetComponent<NPCWander>().Area = area;
        }
    }
}

