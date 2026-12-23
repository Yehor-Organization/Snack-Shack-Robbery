using UnityEngine;

public class ItemInstance : MonoBehaviour
{
    public Item item;

    public string requiredChildName = "Model";

    void Start()
    {
        Transform child = transform.Find(requiredChildName);
        if (child == null || child.GetComponent<Collider>() == null)
        {
            Debug.LogWarning($"{name} has no valid child with collider. Destroying root.");
            Destroy(gameObject);
        }
    }

    /// <summary>Stops physics, for items on shelves or in the player's hand.</summary>
    public void Freeze()
    {
        foreach (var body in GetComponentsInChildren<Rigidbody>())
            body.isKinematic = true;
    }
}
