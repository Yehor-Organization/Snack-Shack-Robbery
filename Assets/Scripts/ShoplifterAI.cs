using UnityEngine;

/// <summary>Looks like a customer, never pays, and picks the player's pockets.</summary>
public class ShoplifterAI : CustomerAI
{
    [SerializeField] private float minStealDelay = 25f;
    [SerializeField] private float maxStealDelay = 50f;
    [SerializeField] private float stealDistance = 1.5f;

    private float stealTimer;
    private bool stalking;

    protected override bool PaysForItems => false;

    protected override void Start()
    {
        base.Start();
        AddBackpack();
        stealTimer = Random.Range(minStealDelay, maxStealDelay);
    }

    private void AddBackpack()
    {
        GameObject prefab = NPCProps.Instance != null ? NPCProps.Instance.Backpack : null;
        if (prefab == null) return;

        // Hangs on the chest bone, so it moves with them.
        Transform chest = npc.Animator.GetBoneTransform(HumanBodyBones.Chest);
        Quaternion turn = transform.rotation;
        Instantiate(prefab, transform.TransformPoint(new Vector3(0f, 1.24f, -0.235f)), turn, chest);
    }

    protected override void Update()
    {
        if (!GameManager.IsPlaying) return;
        if (npc.Mind.Busy) stalking = false;

        if (!stalking)
        {
            base.Update();
            stealTimer -= Time.deltaTime;
            if (stealTimer <= 0f && state == EState.Browsing && HasTarget())
            {
                stalking = true;
                stealTimer = 15f;
            }
            return;
        }

        stealTimer -= Time.deltaTime;
        Transform player = PlayerController.Instance.transform;
        npc.GoTo(player.position, 2.6f);

        if (Vector3.Distance(transform.position, player.position) < stealDistance)
        {
            Item stolen = GameManager.Instance.Inventory.RemoveRandomHidden();
            npc.Reach();
            if (stolen != null) GameHUD.Instance?.Toast($"A shoplifter picked your pocket and took: {stolen.ItemName}");
            StopStalking();
        }
        else if (stealTimer <= 0f || !HasTarget())
        {
            StopStalking();
        }
    }

    private bool HasTarget()
    {
        return PlayerController.Instance != null && GameManager.Instance != null && GameManager.Instance.Inventory.HiddenItems > 0;
    }

    private void StopStalking()
    {
        stalking = false;
        stealTimer = Random.Range(minStealDelay, maxStealDelay);
        Browse();
    }

    public override bool Accuse()
    {
        AlertSystem.Instance.AccuseCustomer(this);
        return true;
    }

    public override void GetCaught()
    {
        stalking = false;
        GameHUD.Instance?.Toast("The guards caught a shoplifter!");
        GoAway(60f);
    }
}
