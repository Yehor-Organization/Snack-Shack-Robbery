using UnityEngine;

/// <summary>Restocks shelves, blocking the way with a box, and reports theft after a delay unless bribed.</summary>
public class WorkerAI : NPCComponent
{
    enum EState { Walking, Restocking, Reporting }

    [SerializeField] private float walkSpeed = 1.3f;
    [SerializeField] private float restockTime = 7f;
    [SerializeField] private float viewRange = 10f;
    [SerializeField] private float fieldOfView = 120f;
    [SerializeField] private float reportDelay = 7f;
    [SerializeField] private float bribeDuration = 60f;
    public int BribeCost = 25;

    private EState state;
    private AisleStocker.Spot spot;
    private GameObject box;
    private Vector3 crimeScene;
    private float timer;
    private float bribedTimer;

    public bool CanBeBribed => state == EState.Reporting;

    private void Start()
    {
        npc.Mind.Role = NPCMind.ERole.Worker;
        FindWork();
    }

    private void OnDestroy()
    {
        if (box != null) Destroy(box);
    }

    private void Update()
    {
        PlayerController player = PlayerController.Instance;
        if (player == null || !GameManager.IsPlaying) return;

        bribedTimer -= Time.deltaTime;
        if (state != EState.Reporting && bribedTimer <= 0f && player.IsSuspicious
            && Vision.CanSeePlayer(transform, viewRange, fieldOfView))
        {
            StartReporting(player);
        }

        if (npc.Mind.Busy && state != EState.Reporting) return;
        switch (state)
        {
            case EState.Walking: Walk(); break;
            case EState.Restocking: Restock(); break;
            case EState.Reporting: Report(player); break;
        }
    }

    private void FindWork()
    {
        state = EState.Walking;
        npc.Act("Stocking", false);
        npc.Act("Reporting", false);
        npc.SetLabel("", Color.white);
        timer = 40f;

        AisleStocker stocker = AisleStocker.Instance;
        spot = stocker == null ? null : stocker.RandomSpot(true) ?? stocker.RandomSpot(false);
        if (spot != null) npc.GoTo(spot.StandPoint, walkSpeed);
    }

    private void Walk()
    {
        timer -= Time.deltaTime;
        if (spot == null || timer <= 0f)
        {
            FindWork();
            return;
        }
        if (npc.Agent.isStopped) npc.GoTo(spot.StandPoint, walkSpeed);
        if (!npc.HasArrived()) return;

        state = EState.Restocking;
        npc.Act("Stocking", true);
        timer = restockTime;
        npc.Agent.isStopped = true;
        DropBox();
    }

    private void DropBox()
    {
        Vector3 awayFromShelf = Vector3.ProjectOnPlane(spot.StandPoint - spot.Position, Vector3.up).normalized;
        Vector3 position = spot.StandPoint + awayFromShelf * 1.1f + Vector3.up * 0.4f;

        // Never drop it on somebody.
        if (Physics.CheckBox(position, Vector3.one * 0.45f, Quaternion.identity, (1 << Vision.PlayerLayer) | (1 << Vision.NpcLayer))) return;

        if (NPCProps.Instance == null) return;
        box = Instantiate(NPCProps.Instance.DeliveryBox, position, Quaternion.LookRotation(awayFromShelf));
        box.name = "Delivery Box";
    }

    private void Restock()
    {
        npc.Face(spot.Position);
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        if (spot.IsEmpty) AisleStocker.Instance.Fill(spot);
        if (box != null) Destroy(box);
        FindWork();
    }

    private void StartReporting(PlayerController player)
    {
        if (box != null) Destroy(box);
        state = EState.Reporting;
        npc.Act("Stocking", false);
        npc.Act("Reporting", true);
        timer = reportDelay;
        crimeScene = player.transform.position;
        npc.Mind.Say(Chatter.Stealing, ChatBubble.ETone.Angry);
        GameHUD.Instance?.Toast("A worker saw that! Bribe them before they tell a guard.");
    }

    private void Report(PlayerController player)
    {
        timer -= Time.deltaTime;
        npc.SetLabel($"! {Mathf.CeilToInt(timer)}", new Color(1f, 0.6f, 0f));
        npc.Agent.isStopped = true;
        npc.Face(player.transform.position);
        if (timer > 0f) return;

        AlertSystem.Instance.RaiseAlarm(crimeScene, $"A worker told the {Location.Current.GuardName}!");
        bribedTimer = 15f;
        FindWork();
    }

    public void TakeBribe()
    {
        bribedTimer = bribeDuration;
        npc.Mind.Forget();
        npc.Mind.Say("I saw nothing. Nothing at all.");
        GameHUD.Instance?.Toast("The worker saw nothing.");
        FindWork();
    }
}
