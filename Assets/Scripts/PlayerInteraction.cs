using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Bribing, planting items, accusing shoppers, disabling cameras and wearing the bag.</summary>
public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private float cameraRange = 6f;
    [SerializeField] private float cameraOffTime = 25f;

    public string Prompt { get; private set; } = "";

    private PlayerController player;
    private System.Action action;

    private void Awake() => player = GetComponent<PlayerController>();

    private void Update()
    {
        Prompt = "";
        action = null;
        if (GameManager.IsPlaying && !player.IsRiding && !player.IsGrabbed) FindTarget();
    }

    private void FindTarget()
    {
        Ray ray = new Ray(player.Camera.transform.position, player.Camera.transform.forward);
        if (!Physics.SphereCast(ray, 0.15f, out RaycastHit hit, cameraRange * Gear.CameraScale, Vision.InteractMask, QueryTriggerInteraction.Collide)) return;

        SecurityCamera securityCamera = hit.collider.GetComponentInParent<SecurityCamera>();
        if (securityCamera != null)
        {
            if (!securityCamera.IsDisabled)
                Offer("Disable camera", () => securityCamera.Disable(cameraOffTime * Gear.CameraScale));
            return;
        }

        if (hit.distance > player.InteractRange) return;

        HomeThing thing = hit.collider.GetComponentInParent<HomeThing>();
        if (thing != null)
        {
            Offer(thing.Prompt, thing.Use);
            return;
        }

        Getaway getaway = hit.collider.GetComponentInParent<Getaway>();
        if (getaway != null)
        {
            if (!GameManager.Instance.IsEscaping) Offer(getaway.Action, getaway.TryLeave);
            return;
        }

        BagPickup bag = hit.collider.GetComponentInParent<BagPickup>();
        if (bag != null)
        {
            Offer("Wear bag", () => bag.Wear(inventory));
            return;
        }

        Cosmetic prize = hit.collider.GetComponentInParent<Cosmetic>();
        if (prize != null)
        {
            if (!prize.Taken) Offer(prize.Prompt, prize.Take);
            return;
        }

        WorkerAI worker = hit.collider.GetComponentInParent<WorkerAI>();
        if (worker != null)
        {
            if (worker.CanBeBribed) Offer($"Bribe worker (${worker.BribeCost})", () => Bribe(worker));
            return;
        }

        CustomerAI customer = hit.collider.GetComponentInParent<CustomerAI>();
        if (customer == null || !customer.IsInStore) return;

        if (inventory.HandItem != null && !inventory.IsHiding)
            Offer($"Plant {inventory.HandItem.ItemName} on shopper", () => Plant(customer));
        else if (customer.GetComponent<NPCMind>().IsUneasy)
            Offer("Smile and say sorry", customer.GetComponent<NPCMind>().Calm);
        else if (inventory.HandItem == null)
            Offer("Accuse of stealing", () => customer.Accuse());
    }

    private void Offer(string prompt, System.Action onInteract)
    {
        Prompt = prompt;
        action = onInteract;
    }

    private void Bribe(WorkerAI worker)
    {
        if (GameManager.Instance.TrySpend(worker.BribeCost)) worker.TakeBribe();
        else GameHUD.Instance?.Toast("You can't afford the bribe.");
    }

    private void Plant(CustomerAI customer)
    {
        Item item = inventory.RemoveItem();
        if (item == null) return;

        player.MarkSuspicious(1f);
        GameHUD.Instance?.Toast($"You slipped the {item.ItemName} into their pocket.");
        Sfx.Hide();
        customer.Plant();
    }

    public void Interact() => action?.Invoke();

    private void OnInteract(InputValue value) => Interact();
}
