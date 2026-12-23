using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Patrols the store, checks out anything suspicious, and chases thieves.</summary>
public class GuardAI : NPCComponent
{
    public enum EState { Patrol, Investigate, Chase, Search }

    public static readonly List<GuardAI> All = new List<GuardAI>();

    [SerializeField] private float patrolSpeed = 1.45f;
    [SerializeField] private float alertSpeed = 3f;
    [SerializeField] private float chaseSpeed = 4.6f;
    [SerializeField] private float viewRange = 14f;
    [SerializeField] private float fieldOfView = 110f;
    [SerializeField] private float noticeTime = 0.4f;
    [SerializeField] private float loseSightTime = 4f;
    [SerializeField] private float catchDistance = 1.3f;
    [Tooltip("How long the grab plays before you are busted.")]
    [SerializeField] private float grabTime = 0.8f;

    public EState State { get; private set; }

    private float noticeTimer;
    private float lostTimer;
    private float waitTimer;
    private float repathTimer;
    private float cooldown;
    private bool grabbing;

    private void OnEnable() => All.Add(this);
    private void OnDisable() => All.Remove(this);

    private void Start() => ChangeState(EState.Patrol);

    private void Update()
    {
        AlertSystem alert = AlertSystem.Instance;
        PlayerController player = PlayerController.Instance;
        if (alert == null || player == null || !GameManager.IsPlaying || GameManager.Instance != null && GameManager.Instance.IsEscaping) return;

        if (grabbing)
        {
            npc.Face(player.transform.position);
            // Arm's length, so he does not fill the whole view.
            Vector3 away = Vector3.ProjectOnPlane(transform.position - player.transform.position, Vector3.up);
            if (away.magnitude < 1.1f) npc.Agent.Move(away.normalized * 2.5f * Time.deltaTime);
            return;
        }

        cooldown -= Time.deltaTime;

        if (alert.Suspect != null)
        {
            ChaseSuspect(alert);
            return;
        }

        bool sees = cooldown <= 0f && Vision.CanSeePlayer(transform, viewRange, fieldOfView);
        Watch(sees, alert, player);

        switch (State)
        {
            case EState.Patrol: Patrol(alert); break;
            case EState.Investigate: GoAndLook(); break;
            case EState.Chase: Chase(sees, alert, player); break;
            case EState.Search: Search(); break;
        }
    }

    private void Watch(bool sees, AlertSystem alert, PlayerController player)
    {
        if (State == EState.Chase) return;

        bool guilty = player.IsSuspicious || alert.PlayerWanted;
        noticeTimer = sees && guilty ? noticeTimer + Time.deltaTime : 0f;

        if (noticeTimer >= noticeTime)
        {
            alert.RaiseAlarm(player.transform.position, $"The {Location.Current.GuardName} saw you! Run or hide!");
            if (alert.PlayerWanted) ChangeState(EState.Chase);
        }
        else if (alert.PlayerWanted && State == EState.Patrol && cooldown <= 0f)
        {
            Investigate(alert.LastKnownPosition);
        }
    }

    private void Patrol(AlertSystem alert)
    {
        bool worried = alert.Level != AlertSystem.ELevel.Calm;
        if (!npc.HasArrived()) return;

        waitTimer -= Time.deltaTime * (worried ? 3f : 1f);
        if (waitTimer > 0f) return;

        npc.GoTo(Location.Current.GetRandomPoint(), worried ? alertSpeed : patrolSpeed);
        waitTimer = Random.Range(1f, 5f);
    }

    public void Investigate(Vector3 position)
    {
        if (State == EState.Chase) return;
        ChangeState(EState.Investigate);
        npc.GoTo(position, alertSpeed);
    }

    private void GoAndLook()
    {
        if (npc.HasArrived(1f)) ChangeState(EState.Search);
    }

    private void Chase(bool sees, AlertSystem alert, PlayerController player)
    {
        if (sees)
        {
            lostTimer = 0f;
            alert.UpdateSighting(player.transform.position);
        }
        else
        {
            lostTimer += Time.deltaTime;
        }

        repathTimer -= Time.deltaTime;
        if (repathTimer <= 0f)
        {
            repathTimer = 0.2f;
            npc.GoTo(alert.LastKnownPosition, chaseSpeed);
        }

        if (sees && Vector3.Distance(transform.position, player.transform.position) < catchDistance)
            Catch(alert, player);
        else if (lostTimer > loseSightTime)
            ChangeState(EState.Search);
    }

    private void Catch(AlertSystem alert, PlayerController player)
    {
        if (GameManager.Instance != null && GameManager.Instance.Inventory.TotalItems > 0)
        {
            StartCoroutine(GrabPlayer());
            return;
        }

        GameHUD.Instance?.Toast($"The {Location.Current.GuardName} searched you and found nothing.");
        alert.ClearAlarm();
        foreach (var guard in All)
        {
            guard.cooldown = 6f;
            guard.ChangeState(EState.Patrol);
        }
    }

    private IEnumerator GrabPlayer()
    {
        grabbing = true;
        npc.Agent.ResetPath();
        npc.Grab();
        PlayerController.Instance.GrabbedBy(transform);
        yield return new WaitForSeconds(grabTime);
        grabbing = false;
        GameManager.Instance.Fail("Busted", $"The {Location.Current.GuardName} searched you and found stolen goods. You're going to jail.");
    }

    private void Search()
    {
        transform.Rotate(0f, 90f * Time.deltaTime, 0f);
        waitTimer -= Time.deltaTime;
        if (waitTimer <= 0f) ChangeState(EState.Patrol);
    }

    private void ChaseSuspect(AlertSystem alert)
    {
        if (State != EState.Chase) ChangeState(EState.Chase);
        lostTimer = 0f;

        repathTimer -= Time.deltaTime;
        if (repathTimer <= 0f)
        {
            repathTimer = 0.2f;
            npc.GoTo(alert.Suspect.transform.position, chaseSpeed);
        }

        if (Vector3.Distance(transform.position, alert.Suspect.transform.position) < catchDistance + 0.3f)
        {
            npc.Grab();
            alert.Suspect.GetCaught();
            alert.ClearAlarm();
            foreach (var guard in All) guard.ChangeState(EState.Patrol);
        }
    }

    private void ChangeState(EState state)
    {
        State = state;
        noticeTimer = 0f;
        lostTimer = 0f;
        repathTimer = 0f;
        npc.Act("Searching", state == EState.Search);

        switch (state)
        {
            case EState.Patrol:
                waitTimer = 0f;
                npc.Agent.ResetPath();
                npc.SetLabel("", Color.white);
                break;
            case EState.Investigate:
                npc.SetLabel("?", Color.yellow);
                break;
            case EState.Search:
                waitTimer = 5f;
                npc.Agent.ResetPath();
                npc.SetLabel("?", Color.yellow);
                break;
            case EState.Chase:
                npc.SetLabel("!", Color.red);
                break;
        }
    }
}
