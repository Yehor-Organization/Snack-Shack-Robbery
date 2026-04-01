using UnityEngine;

public class ItemInstance : MonoBehaviour
{
    public Item item;

    public string requiredChildName = "Model";

    void Update()
    {
        Transform child = transform.Find(requiredChildName);
        if (child == null || child.GetComponent<Collider>() == null)
        {
            Debug.LogWarning($"{name} has no valid child with collider. Destroying root.");

            Destroy(gameObject);

        }
    }
}