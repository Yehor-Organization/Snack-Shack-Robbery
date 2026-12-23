using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Patrols the store, checks out anything suspicious, and chases thieves.</summary>
public class GuardAI : NPCComponent
{
    public enum EState { Patrol, Shadow, Investigate, Chase, Search }

    public static readonly List<GuardAI> All = new List<GuardAI>();

    [SerializeField] private float patrolSpeed = 1.45f;
    [SerializeField] private float alertSpeed = 2.1f;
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
    private float heard, shadowTimer, searchTurn, listening;
    private Vector3 lookSpot;

    private void OnEnable() => All.Add(this);
    private void OnDisable() => All.Remove(this);

    private void Start()
    {
        npc.Mind.Role = NPCMind.ERole.Guard;
        ChangeState(EState.Patrol);
    }

    /// <summary>A shopper has something to say.</summary>
    public void Listen(NPCMind who)
    {
        listening = 1.4f;
        lookSpot = who.transform.position;
        npc.Agent.ResetPath();
        npc.Mind.Say(Chatter.GuardTold);
    }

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

        bool sees = cooldown <= 0f && Vision.CanSeePlayer(transform, viewRange * Weather.Visibility, fieldOfView);
        Watch(sees, alert, player);
        Hear(sees, player);

        if (listening > 0f && State != EState.Chase)
        {
            listening -= Time.deltaTime;
            npc.Face(lookSpot);
            return;
        }

        switch (State)
        {
            case EState.Patrol: Patrol(alert, sees); break;
            case EState.Shadow: Shadow(sees, player); break;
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
            if (alert.PlayerWanted) { ChangeState(EState.Chase); Sfx.At("blow", transform.position, 0.55f, 32f, Random.Range(0.94f, 1.06f)); }
        }
        else if (alert.PlayerWanted && State == EState.Patrol && cooldown <= 0f)
        {
            Investigate(alert.LastKnownPosition);
        }
    }

    /// <summary>Running can be heard through walls. Rain and soft socks help.</summary>
    private void Hear(bool sees, PlayerController player)
    {
        bool loud = !sees && cooldown <= 0f && Vector3.Distance(transform.position, player.transform.position) < player.Noise * Weather.Hearing;
        heard = loud ? heard + Time.deltaTime : Mathf.Max(0f, heard - Time.deltaTime * 0.5f);
        if (heard < 1f || State != EState.Patrol) return;
        heard = 0f;
        npc.Mind.Say(Chatter.GuardHeard, ChatBubble.ETone.Worried);
        Investigate(player.transform.position);
    }

    /// <summary>Follows somebody who behaves oddly, without a reason to arrest them yet.</summary>
    private void Shadow(bool sees, PlayerController player)
    {
        shadowTimer -= Time.deltaTime;
        if (Vector3.Distance(transform.position, player.transform.position) > 3.6f && sees) npc.GoTo(player.transform.position, patrolSpeed * 1.15f);
        else
        {
            if (npc.Agent.hasPath && sees) npc.Agent.ResetPath();
            if (sees) npc.Face(player.transform.position);
        }
        if (shadowTimer > 0f && npc.Mind.Worry > 25f) return;
        npc.Mind.Say(Chatter.GuardFine);
        cooldown = 0f;
        ChangeState(EState.Patrol);
    }

    private void Patrol(AlertSystem alert, bool sees)
    {
        if (sees && npc.Mind.IsUneasy && shadowTimer <= -12f)
        {
            ChangeState(EState.Shadow);
            return;
        }
        shadowTimer -= Time.deltaTime;
        bool worried = alert.Level != AlertSystem.ELevel.Calm;
        if (!npc.HasArrived()) return;

        // Has a good look around while standing, instead of staring at a wall.
        if (searchTurn <= 0f)
        {
            searchTurn = Random.Range(1.6f, 3.5f);
            lookSpot = transform.position + Quaternion.Euler(0f, Random.Range(-100f, 100f), 0f) * transform.forward * 3f;
        }
        searchTurn -= Time.deltaTime;
        npc.Face(lookSpot);

        waitTimer -= Time.deltaTime * (worried ? 3f : 1f);
        if (waitTimer > 0f) return;

        npc.GoTo(Location.Current.GetRandomPoint(), worried ? alertSpeed : patrolSpeed);
        waitTimer = Random.Range(2f, 7f);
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
        npc.Mind.Say(Chatter.GuardCaught, ChatBubble.ETone.Angry);
        PlayerController.Instance.GrabbedBy(transform);
        yield return new WaitForSeconds(grabTime);
        grabbing = false;
        GameManager.Instance.Fail("Busted", $"The {Location.Current.GuardName} searched you and found stolen goods. You're going to jail.");
    }

    private void Search()
    {
        // Checks a few spots nearby, looking about at each one.
        waitTimer -= Time.deltaTime;
        searchTurn -= Time.deltaTime;
        if (npc.HasArrived(0.6f))
        {
            npc.Face(lookSpot);
            if (searchTurn <= 0f)
            {
                searchTurn = Random.Range(1.5f, 2.6f);
                lookSpot = transform.position + Quaternion.Euler(0f, Random.Range(-140f, 140f), 0f) * transform.forward * 3f;
                Vector2 aside = Random.insideUnitCircle * 5f;
                if (Random.value < 0.55f && UnityEngine.AI.NavMesh.SamplePosition(transform.position + new Vector3(aside.x, 0f, aside.y), out var hit, 1.5f, UnityEngine.AI.NavMesh.AllAreas)) npc.GoTo(hit.position, patrolSpeed);
            }
        }
        if (waitTimer > 0f) return;
        npc.Mind.Say(Chatter.GuardQuiet);
        ChangeState(EState.Patrol);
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
            case EState.Shadow:
                shadowTimer = 11f;
                npc.Mind.Say(Chatter.GuardShadow, ChatBubble.ETone.Worried);
                break;
            case EState.Investigate:
                npc.SetLabel("?", Color.yellow);
                break;
            case EState.Search:
                waitTimer = 9f;
                searchTurn = 1.5f;
                lookSpot = transform.position + transform.forward * 3f;
                npc.Mind.Say(Chatter.GuardLost, ChatBubble.ETone.Worried);
                npc.Agent.ResetPath();
                npc.SetLabel("?", Color.yellow);
                break;
            case EState.Chase:
                npc.Mind.Say(Chatter.GuardChase, ChatBubble.ETone.Angry);
                npc.SetLabel("!", Color.red);
                break;
        }
    }
}
