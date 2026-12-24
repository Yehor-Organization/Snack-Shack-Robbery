using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// What somebody makes of the player. Odd behaviour they can see (sneaking, running, staring, bumping, stealing) makes
/// them worried: first they look, then they say something, and at last they fetch a guard. Also handles small talk.
/// </summary>
public class NPCMind : NPCComponent
{
    public enum ERole { Shopper, Worker, Guard }

    public static readonly List<NPCMind> All = new List<NPCMind>();
    private static float nextTalk;

    private const float Uneasy = 50f, Alarmed = 95f;

    public ERole Role;
    /// <summary>0 is calm, 100 is certain that something is wrong.</summary>
    public float Worry { get; private set; }
    /// <summary>Reacting or chatting, so the daily routine has to wait.</summary>
    public bool Busy => routine != null;
    /// <summary>Not in the place at the moment.</summary>
    public bool Absent { get; set; }
    public bool IsUneasy => Worry >= Uneasy;

    private Coroutine routine;
    private ChatBubble bubble;
    private NPCMind partner;
    private string[] cause;
    private float stareTime, stillTime, spokeAt = -20f, nextRemark, thinkTimer, floor;
    private bool complained, wasWanted, forgave;
    private Vector3 lurkSpot;

    private void OnEnable() => All.Add(this);

    private void OnDisable()
    {
        All.Remove(this);
        routine = null;
    }

    private void Start() => nextRemark = Time.time + Random.Range(4f, 30f);

    // ------------------------------------------------------------ talking
    public void Say(string line, ChatBubble.ETone tone = ChatBubble.ETone.Normal, float seconds = 0f, string item = null)
    {
        if (Absent) return;
        if (bubble == null) bubble = ChatBubble.On(transform, npc.Animator.GetBoneTransform(HumanBodyBones.Head));
        line = Chatter.Fill(line, item);
        bubble.Say(line, tone, seconds > 0f ? seconds : 1.8f + line.Length * 0.045f);
        spokeAt = Time.time;
    }

    public void Say(string[] lines, ChatBubble.ETone tone = ChatBubble.ETone.Normal, string item = null) => Say(Chatter.Pick(lines), tone, 0f, item);

    /// <summary>For everyday remarks: only now and then, and only if the player is near enough to read it.</summary>
    public void Remark(string[] lines, float chance, string item = null)
    {
        if (Busy || Time.time - spokeAt < 7f || Random.value > chance || Away() > 15f) return;
        Say(lines, ChatBubble.ETone.Normal, item);
    }

    private float Away() => PlayerController.Instance == null ? 999f : Vector3.Distance(transform.position, PlayerController.Instance.transform.position);

    // ------------------------------------------------------------ noticing
    private void Update()
    {
        PlayerController player = PlayerController.Instance;
        AlertSystem alert = AlertSystem.Instance;
        if (Absent || player == null || alert == null || !GameManager.IsPlaying || player.IsRiding) { npc.LookAt((Transform)null); return; }

        Notice(player);

        bool wanted = alert.PlayerWanted;
        if (wanted && !wasWanted && Role == ERole.Shopper && Away() < 16f) Begin(Panic(player));
        wasWanted = wanted;

        if (Role == ERole.Shopper && !wanted && !IsRunningToGuard)
        {
            if (Worry >= Alarmed) Begin(TellGuard(player));
            else if (Worry >= Uneasy && !complained) Begin(Complain(player));
        }
        else if (Role == ERole.Worker && Worry >= Uneasy && !complained && !Busy) Begin(Complain(player));
        if (Worry < 25f) complained = false;

        bool interested = Worry > 22f || partner == null && Away() < 2.4f;
        if (partner != null) npc.LookAt(partner.npc);
        else npc.LookAt(interested && Vector3.Angle(transform.forward, player.transform.position - transform.position) < 105f ? player.Camera.transform : null);

        thinkTimer -= Time.deltaTime;
        if (thinkTimer > 0f || Busy || wanted) return;
        thinkTimer = 1f;
        if (!sawLook && interested && Worry < Uneasy && Away() < 4f && Vision.CanSeePlayer(transform, 5f, 140f))
        {
            sawLook = true;
            string[] about = Chatter.About(SnackShack.Online.Progress.State.Worn);
            if (about != null && Random.value < 0.6f) { Say(about); return; }
        }
        SmallTalk();
    }

    private bool IsRunningToGuard, sawLook;

    private void Notice(PlayerController player)
    {
        float before = Worry, range = Role == ERole.Guard ? 13f : 9f;
        bool sees = Vision.CanSeePlayer(transform, range * Weather.Visibility, Role == ERole.Guard ? 125f : 140f);
        float away = Away(), rate = 0f;

        if (sees)
        {
            float close = Mathf.InverseLerp(range, 2f, away) * 0.7f + 0.3f;
            // Crouching in the open looks odd. The more people like you, the longer it takes.
            if (player.IsCrouching && !player.IsHidden) Add(ref rate, 17f * close, Chatter.Crouching);
            else if (player.IsSprinting) Add(ref rate, 12f * close, Chatter.Running);

            Vector3 look = player.Camera.transform.forward, toMe = (transform.position + Vector3.up * 1.4f - player.Camera.transform.position).normalized;
            stareTime = away < 4f && Vector3.Dot(look, toMe) > 0.96f ? stareTime + Time.deltaTime : 0f;
            if (stareTime > 3f) Add(ref rate, 16f, Chatter.Staring);
            if (away < 1.05f) Add(ref rate, 14f, Chatter.Close);

            stillTime = Vector3.Distance(player.transform.position, lurkSpot) < 1.2f ? stillTime + Time.deltaTime : 0f;
            if (stillTime == 0f) lurkSpot = player.transform.position;
            if (stillTime > 22f && away < 7f) Add(ref rate, 6f, Chatter.Lurking);

            if (player.IsSuspicious) Add(ref rate, Role == ERole.Shopper ? 130f : 45f, Chatter.Stealing);
        }
        rate *= Gear.WorryScale;
        // Once somebody has been bothered, they never fully relax again.
        if (rate > 0f) Worry += rate * Time.deltaTime;
        else Worry -= 7f * Time.deltaTime;
        Worry = Mathf.Clamp(Worry, floor, 100f);
        if (before < Uneasy && Worry >= Uneasy) floor = Mathf.Min(30f, floor + 14f);
    }

    private void Add(ref float rate, float amount, string[] reason)
    {
        if (amount > rate) cause = reason;
        rate += amount;
    }

    public void Bump()
    {
        if (Time.time - spokeAt < 2.5f) return;
        Worry = Mathf.Min(90f, Worry + 26f * Gear.WorryScale);
        cause = Chatter.Bumped;
        if (!Busy || partner != null)
        {
            Say(Chatter.Bumped, ChatBubble.ETone.Worried);
            complained = true;
        }
    }

    /// <summary>The player says sorry. Works once per person.</summary>
    public void Calm()
    {
        if (forgave)
        {
            Say(Chatter.NotAgain, ChatBubble.ETone.Worried);
            return;
        }
        forgave = true;
        End();
        Worry = floor = 10f;
        npc.Gesture("Shrug");
        Say(Chatter.Calmed);
    }

    public void Forget()
    {
        Worry = floor = 0f;
        forgave = complained = false;
        End();
        if (bubble != null) bubble.Close();
    }

    // ------------------------------------------------------------ reacting
    private void Begin(IEnumerator what)
    {
        End();
        routine = StartCoroutine(what);
    }

    private void End()
    {
        if (routine != null) StopCoroutine(routine);
        routine = null;
        IsRunningToGuard = false;
        npc.Act("Talking", false);
        npc.Act("Scared", false);
        if (npc.Agent.isOnNavMesh) npc.Agent.isStopped = false;
        if (partner != null)
        {
            NPCMind other = partner;
            partner = null;
            other.partner = null;
            other.End();
        }
    }

    private void Finish()
    {
        routine = null;
        End();
    }

    private IEnumerator Face(PlayerController player, float seconds)
    {
        for (float t = 0f; t < seconds; t += Time.deltaTime)
        {
            npc.Face(player.transform.position);
            yield return null;
        }
    }

    private IEnumerator Complain(PlayerController player)
    {
        complained = true;
        npc.Agent.isStopped = true;
        yield return Face(player, 0.5f);
        Say(Role == ERole.Worker && cause != Chatter.Bumped ? Chatter.WorkerUneasy : cause ?? Chatter.Staring, ChatBubble.ETone.Worried);
        npc.Act("Talking", true);
        yield return Face(player, 1.8f);
        npc.Act("Talking", false);
        yield return Face(player, 0.8f);
        Finish();
    }

    private IEnumerator TellGuard(PlayerController player)
    {
        IsRunningToGuard = true;
        bool stole = cause == Chatter.Stealing;
        npc.Agent.isStopped = true;
        Say(stole ? Chatter.Stealing : Chatter.Telling, ChatBubble.ETone.Angry);
        npc.Gesture("Point");
        yield return Face(player, 1.4f);
        if (stole) Say(Chatter.Telling, ChatBubble.ETone.Angry);
        Vector3 seenAt = player.transform.position;
        npc.Agent.isStopped = false;

        for (float t = 0f; t < 16f; t += Time.deltaTime)
        {
            GuardAI guard = Nearest();
            if (guard == null) break;
            if (Vector3.Distance(guard.transform.position, transform.position) < 2.3f)
            {
                npc.Agent.isStopped = true;
                Say(Chatter.Told, ChatBubble.ETone.Worried);
                npc.Gesture("Point");
                guard.Listen(this);
                for (float w = 0f; w < 1.6f; w += Time.deltaTime) { npc.Face(guard.transform.position); yield return null; }
                AlertSystem.Instance.RaiseSuspicion(seenAt);
                break;
            }
            npc.GoTo(guard.transform.position, 2.5f);
            yield return null;
        }
        Worry = 40f;
        complained = true;
        Finish();
    }

    private GuardAI Nearest()
    {
        GuardAI best = null;
        foreach (GuardAI guard in GuardAI.All)
            if (best == null || (guard.transform.position - transform.position).sqrMagnitude < (best.transform.position - transform.position).sqrMagnitude) best = guard;
        return best;
    }

    private IEnumerator Panic(PlayerController player)
    {
        npc.Agent.isStopped = true;
        yield return new WaitForSeconds(Random.Range(0f, 0.7f));
        Say(Chatter.Panic, ChatBubble.ETone.Worried);
        bool near = Away() < 7f;
        if (near)
        {
            // Get out of the way first.
            Vector3 away = Vector3.ProjectOnPlane(transform.position - player.transform.position, Vector3.up).normalized;
            if (UnityEngine.AI.NavMesh.SamplePosition(transform.position + away * 5f, out var hit, 2.5f, UnityEngine.AI.NavMesh.AllAreas)) npc.GoTo(hit.position, 3.4f);
            yield return new WaitForSeconds(1.8f);
            npc.Agent.isStopped = true;
        }
        npc.Act("Scared", true);
        yield return Face(player, Random.Range(3f, 5f));
        npc.Act("Scared", false);
        yield return new WaitForSeconds(0.6f);
        if (Random.value < 0.5f) Say(Chatter.AfterPanic);
        Finish();
    }

    // ------------------------------------------------------------ small talk
    private void SmallTalk()
    {
        if (Time.time < nextRemark || Away() > 22f) return;
        nextRemark = Time.time + Random.Range(16f, 45f);

        if (Role == ERole.Shopper && Worry < 30f && Time.time > nextTalk)
            foreach (NPCMind other in All)
                if (other != this && other.Role == ERole.Shopper && !other.Absent && !other.Busy && other.Worry < 30f && Vector3.Distance(other.transform.position, transform.position) < 7f && Clear(other))
                {
                    nextTalk = Time.time + 7f;
                    partner = other;
                    other.partner = this;
                    other.routine = other.StartCoroutine(other.Listening());
                    routine = StartCoroutine(Talk(other));
                    return;
                }

        string[] weather = Random.value < 0.3f ? Chatter.AboutWeather() : null;
        Remark(weather ?? (Role == ERole.Guard ? Chatter.GuardAlone : Role == ERole.Worker ? Chatter.WorkerAlone : Chatter.Alone), 0.8f);
    }

    private bool Clear(NPCMind other) => !Physics.Linecast(transform.position + Vector3.up * 1.5f, other.transform.position + Vector3.up * 1.5f, Vision.BlockingMask, QueryTriggerInteraction.Ignore);

    private IEnumerator Listening()
    {
        npc.Agent.isStopped = true;
        while (partner != null)
        {
            npc.Face(partner.transform.position);
            yield return null;
        }
        Finish();
    }

    private IEnumerator Talk(NPCMind other)
    {
        for (float t = 0f; t < 6f && Vector3.Distance(transform.position, other.transform.position) > 1.45f; t += Time.deltaTime)
        {
            npc.GoTo(other.transform.position, 1.3f);
            yield return null;
        }
        npc.Agent.isStopped = true;
        if (Vector3.Distance(transform.position, other.transform.position) < 2.4f)
        {
            string[] talk = Chatter.Talks[Random.Range(0, Chatter.Talks.Length)];
            string item = Chatter.Fill("{item}");
            for (int i = 0; i < talk.Length; i++)
            {
                NPCMind speaker = i % 2 == 0 ? this : other, listener = i % 2 == 0 ? other : this;
                float length = 1.5f + talk[i].Length * 0.05f;
                speaker.Say(talk[i], ChatBubble.ETone.Normal, length + 0.3f, item);
                speaker.npc.Act("Talking", true);
                listener.npc.Act("Talking", false);
                if (Random.value < 0.6f) listener.npc.Nod();
                for (float t = 0f; t < length; t += Time.deltaTime)
                {
                    npc.Face(other.transform.position);
                    yield return null;
                }
                speaker.npc.Act("Talking", false);
                yield return new WaitForSeconds(0.25f);
            }
        }
        Finish();
    }
}
