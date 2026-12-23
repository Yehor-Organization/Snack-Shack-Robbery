using UnityEngine;

/// <summary>
/// An animal that breathes, looks about, swishes its tail and strolls around its spot. The body is one model;
/// World.shader bends the legs, head and tail with the numbers sent from here.
/// </summary>
public class Critter : MonoBehaviour
{
    public enum EKind { Off, Legs, Swims, Sits }

    public EKind Kind;
    [Tooltip("In metres, measured on the model when the map is built.")]
    public float LegTop, Stride, HeadStart, HeadLength, Nod, TailStart, TailSway, HighStart, HighSway;
    public float Speed = 0.5f, Roam, Radius = 0.15f;
    public bool Shy, TwoLegs, Waddles;
    [Tooltip("What it says now and then.")]
    public string Voice;

    private static readonly int creatureId = Shader.PropertyToID("_Creature"), gaitId = Shader.PropertyToID("_Gait"), headId = Shader.PropertyToID("_Head"), tailId = Shader.PropertyToID("_Tail");

    private Renderer[] shown;
    private MaterialPropertyBlock block;
    private Vector3 home, target;
    private float nextWord;
    private float phase, pace, rest, own, height, look, lookTo, lookWait;
    private bool walking;

    private void Start()
    {
        shown = GetComponentsInChildren<Renderer>();
        block = new MaterialPropertyBlock();
        home = target = transform.position;
        height = home.y;
        own = Random.value * 100f;
        rest = Random.Range(0.5f, 5f);
        nextWord = Random.Range(3f, 25f);
    }

    private void Update()
    {
        PlayerController player = PlayerController.Instance;
        Vector3 away = player == null ? Vector3.one * 99f : transform.position - player.transform.position;
        away.y = 0f;
        if (away.sqrMagnitude > 55f * 55f) return;

        float step = Time.deltaTime;
        bool fleeing = Shy && player != null && player.IsSprinting && away.magnitude < 2.6f;
        if (Roam > 0f) Stroll(step, fleeing, away);

        nextWord -= step;
        if (nextWord <= 0f && !string.IsNullOrEmpty(Voice))
        {
            nextWord = Random.Range(14f, 40f);
            if (GameManager.IsPlaying) Sfx.At(Voice, transform.position, 0.35f, 13f, Random.Range(0.92f, 1.1f));
        }

        lookWait -= step;
        if (lookWait <= 0f)
        {
            lookWait = Random.Range(1.2f, 5f);
            lookTo = Random.Range(-1f, 1f) * (walking ? 0.3f : 1f);
        }
        look = Mathf.Lerp(look, lookTo, 1f - Mathf.Exp(-3f * step));
        phase += step * (Kind == EKind.Swims ? 3.2f : Stride > 0f ? pace / Stride * 1.6f : 0f);

        float t = Time.time + own, sway = Mathf.Sin(t * 1.7f) * (0.6f + 0.4f * Mathf.Sin(t * 0.43f));
        float stride = Kind == EKind.Legs ? Stride * Mathf.Clamp01(pace / Mathf.Max(0.05f, Speed) * 1.4f) : Stride;
        Vector3 at = transform.position;
        block.SetVector(creatureId, new Vector4(at.x, at.y, at.z, transform.eulerAngles.y * Mathf.Deg2Rad));
        block.SetVector(gaitId, new Vector4(LegTop, stride, phase, (float)Kind + (TwoLegs ? 10f : 0f)));
        // Now and then the head dips, to graze, peck or sniff.
        float dip = walking ? 0.25f * Mathf.Sin(phase * 2f) : Mathf.SmoothStep(0f, 1f, Mathf.Sin(t * 0.55f) * 3f - 1.6f) * (0.8f + 0.2f * Mathf.Sin(t * 6f));
        block.SetVector(headId, new Vector4(HeadStart, HeadLength, -Nod * dip, Nod * 0.9f * look));
        block.SetVector(tailId, new Vector4(TailStart, TailSway * sway, HighStart, HighSway * Mathf.Sin(t * 2.3f)));
        foreach (Renderer part in shown) part.SetPropertyBlock(block);

        if (Waddles) transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, Mathf.Sin(phase) * 6f * Mathf.Clamp01(pace / Speed) + sway * 1.5f);
    }

    private void Stroll(float step, bool fleeing, Vector3 away)
    {
        if (fleeing && (!walking || pace < Speed * 1.5f) && TryWay(transform.position + away.normalized * 2.5f)) walking = true;
        if (!walking)
        {
            pace = Mathf.MoveTowards(pace, 0f, step * Speed * 3f);
            rest -= step;
            if (rest > 0f) return;
            rest = Random.Range(2f, 9f);
            Vector2 spot = Random.insideUnitCircle * Roam;
            walking = TryWay(home + new Vector3(spot.x, 0f, spot.y));
            return;
        }

        Vector3 way = target - transform.position;
        way.y = 0f;
        if (way.magnitude < 0.12f) { walking = false; return; }
        Quaternion facing = Quaternion.LookRotation(way);
        float turned = transform.eulerAngles.y;
        transform.rotation = Quaternion.RotateTowards(Quaternion.Euler(0f, turned, 0f), facing, step * (fleeing ? 420f : 130f));
        float ahead = Mathf.Clamp01(1.2f - Quaternion.Angle(transform.rotation, facing) / 60f);
        pace = Mathf.MoveTowards(pace, Speed * (fleeing ? 3.2f : 1f) * ahead, step * Speed * 6f);
        // Somebody may have stepped in the way since.
        if (Blocked(transform.position, transform.forward, 0.25f)) { walking = false; return; }
        transform.position += transform.forward * pace * step;
    }

    private bool TryWay(Vector3 to)
    {
        to.y = height;
        Vector3 way = to - transform.position;
        if (way.magnitude < 0.4f || Blocked(transform.position, way.normalized, way.magnitude + 0.15f)) return false;
        // Stay on the same floor: no walking off tables or into ponds.
        for (float t = 0.34f; t <= 1.01f; t += 0.33f)
        {
            Vector3 over = Vector3.Lerp(transform.position, to, t) + Vector3.up * 0.4f;
            if (!Physics.Raycast(over, Vector3.down, out RaycastHit floor, 0.8f, ~0, QueryTriggerInteraction.Ignore) || Mathf.Abs(floor.point.y - height) > 0.12f) return false;
        }
        target = to;
        return true;
    }

    private bool Blocked(Vector3 from, Vector3 way, float far)
    {
        foreach (RaycastHit hit in Physics.SphereCastAll(from + Vector3.up * (Radius + 0.12f), Radius, way, far, ~0, QueryTriggerInteraction.Ignore))
            if (!hit.transform.IsChildOf(transform)) return true;
        return false;
    }
}
