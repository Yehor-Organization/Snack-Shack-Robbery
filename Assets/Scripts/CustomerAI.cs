using System.Collections.Generic;
using UnityEngine;

/// <summary>Shops: takes items, pays, leaves, and comes back as a new customer.</summary>
public class CustomerAI : NPCComponent
{
    protected enum EState { Browsing, Taking, GoingToPay, Paying, Leaving, Away }

    public static readonly List<CustomerAI> All = new List<CustomerAI>();

    [SerializeField] protected float walkSpeed = 1.3f;

    /// <summary>The player planted stolen goods on this customer.</summary>
    public bool IsFramed { get; private set; }
    public bool IsInStore => state != EState.Away;

    protected EState state;
    protected AisleStocker.Spot spot;
    private float timer;
    private int itemsLeft;
    private bool reached;

    // How far into the reach animation the hand is at the shelf.
    private const float ReachTime = 0.5f;

    protected virtual bool PaysForItems => true;

    private void OnEnable() => All.Add(this);
    private void OnDisable() => All.Remove(this);

    protected virtual void Start()
    {
        StartShopping();
    }

    protected virtual void Update()
    {
        if (!GameManager.IsPlaying) return;
        timer -= Time.deltaTime;

        switch (state)
        {
            case EState.Browsing:
                if (spot == null || timer <= 0f) Browse();
                else if (npc.HasArrived())
                {
                    state = EState.Taking;
                    timer = Random.Range(1.5f, 4f);
                    reached = false;
                }
                break;

            case EState.Taking:
                npc.Face(spot.Position);
                if (!reached && timer <= ReachTime)
                {
                    reached = true;
                    npc.Reach();
                }
                if (timer <= 0f) TakeItem();
                break;

            case EState.GoingToPay:
                if (npc.HasArrived(0.8f) || timer <= 0f)
                {
                    state = EState.Paying;
                    timer = Random.Range(3f, 6f);
                    reached = false;
                }
                break;

            case EState.Paying:
                npc.Face(transform.position + Location.Current.Checkout.forward * 2f);
                if (!reached && timer <= 2f)
                {
                    reached = true;
                    npc.Reach();
                }
                if (timer <= 0f) Leave();
                break;

            case EState.Leaving:
                if (IsFramed && Vector3.Distance(transform.position, Location.Current.Exit.position) < 9f && AlertSystem.Instance.Suspect == null)
                    AlertSystem.Instance.AccuseCustomer(this);
                if (npc.HasArrived(0.8f) || timer <= 0f) GoAway(Random.Range(5f, 15f));
                break;

            case EState.Away:
                if (timer <= 0f) ComeBack();
                break;
        }
    }

    private void StartShopping()
    {
        itemsLeft = Random.Range(2, 5);
        Browse();
    }

    protected void Browse()
    {
        state = EState.Browsing;
        timer = 45f;
        spot = AisleStocker.Instance == null ? null : AisleStocker.Instance.RandomSpot(false);
        if (spot != null) npc.GoTo(spot.StandPoint, walkSpeed);
    }

    private void TakeItem()
    {
        if (!spot.IsEmpty) Destroy(spot.Instance);
        spot.Instance = null;

        if (--itemsLeft > 0)
        {
            Browse();
        }
        else if (PaysForItems)
        {
            state = EState.GoingToPay;
            timer = 60f;
            npc.GoTo(Location.Current.Checkout.TransformPoint(new Vector3(Random.Range(-1.2f, 1.2f), 0f, Random.Range(-0.6f, 0f))), walkSpeed);
        }
        else
        {
            Leave();
        }
    }

    private void Leave()
    {
        state = EState.Leaving;
        timer = 60f;
        npc.GoTo(Location.Current.Exit.position, walkSpeed);
    }

    /// <summary>Hides the customer until they return as somebody new.</summary>
    protected void GoAway(float seconds)
    {
        state = EState.Away;
        timer = seconds;
        IsFramed = false;
        SetVisible(false);
        npc.Agent.Warp(Location.Current.Exit.position);
    }

    private void ComeBack()
    {
        npc.ChangeLook();
        SetVisible(true);
        StartShopping();
    }

    private void SetVisible(bool visible)
    {
        foreach (var part in GetComponentsInChildren<Renderer>(true)) part.enabled = visible;
        GetComponent<CharacterController>().enabled = visible;
    }

    public void Plant()
    {
        IsFramed = true;
        // Mid-chase, the blame moves to them straight away.
        if (AlertSystem.Instance.PlayerWanted) AlertSystem.Instance.AccuseCustomer(this);
    }

    /// <summary>The player accuses this shopper of stealing. Returns true if they really were.</summary>
    public virtual bool Accuse()
    {
        AlertSystem.Instance.RaiseSuspicion(PlayerController.Instance.transform.position);
        GameHUD.Instance?.Toast("They did nothing wrong. Now the guards are curious about you.");
        return false;
    }

    public virtual void GetCaught()
    {
        GameHUD.Instance?.Toast("The guards threw the shopper out.");
        GoAway(30f);
    }
}
