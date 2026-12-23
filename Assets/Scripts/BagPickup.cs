using UnityEngine;

/// <summary>A bag in the store. Wearing it adds slower inventory slots.</summary>
public class BagPickup : MonoBehaviour
{
    [SerializeField] private int extraSlots = 4;

    public void Wear(Inventory inventory)
    {
        inventory.AddBag(extraSlots);
        GameHUD.Instance?.Toast($"Bag on: {extraSlots} more slots, but hiding things in it is slower.");
        Sfx.Pickup();
        gameObject.SetActive(false);
    }
}
