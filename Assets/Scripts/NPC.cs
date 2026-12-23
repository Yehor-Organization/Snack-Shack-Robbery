using TMPro;
using UnityEngine;
using UnityEngine.AI;

/// <summary>A person's body: walking, turning with real steps, looking at things, and being shoved.</summary>
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
public class NPC : MonoBehaviour
{
    [HideInInspector]
    public NavMeshAgent Agent;
    [HideInInspector]
    public Animator Animator;

    [Tooltip("Lets the player shove this NPC out of the way by walking into them.")]
    [SerializeField] private bool pushable = true;
    [SerializeField] private float pushSpeed = 1.5f;

    [Tooltip("Colour variants of this model. One is picked at random each time they enter the store.")]
    [SerializeField] private Material[] looks;

    private TextMeshPro label;
    private Transform lookTarget;
    private NPC lookPerson;
    private float lookWeight, nod = 1f, wantedSpeed, turnRate, pace = 1f;
    private Vector3 lookPoint;
    private bool facing;
    private Vector3 facePoint;

    /// <summary>Metres per second, over the ground.</summary>
    public float CurrentSpeed => Agent.velocity.magnitude;
    /// <summary>Degrees per second, to the right.</summary>
    public float TurnRate => turnRate;
    public NPCMind Mind { get; private set; }

    private void Awake()
    {
        Agent = GetComponent<NavMeshAgent>();
        Animator = GetComponent<Animator>();
        Mind = GetComponent<NPCMind>();
        if (Mind == null) Mind = gameObject.AddComponent<NPCMind>();

        // Nobody walks quite like anybody else.
        pace = Random.Range(0.90f, 1.10f);
        Agent.updateRotation = false;
        Agent.acceleration = 3.2f;
        Agent.obstacleAvoidanceType = ObstacleAvoidanceType.GoodQualityObstacleAvoidance;
        Agent.avoidancePriority = Random.Range(30, 70);

        // The agent moves the NPC, so physics must not fight it.
        Rigidbody body = GetComponent<Rigidbody>();
        if (body != null) body.isKinematic = true;
    }

    private void Start() => Animator.Play("Move", 0, Random.value);

    private void Update()
    {
        if (pushable) HandlePush();
        Turn();
    }

    /// <summary>Eases into turns, and slows down for sharp ones instead of sliding sideways.</summary>
    private void Turn()
    {
        Vector3 way = facing ? facePoint - transform.position : Agent.desiredVelocity;
        way.y = 0f;
        facing = false;
        bool moving = Agent.isOnNavMesh && !Agent.isStopped && Agent.desiredVelocity.sqrMagnitude > 0.02f;
        float wanted = 0f;
        if (way.sqrMagnitude > 0.01f)
        {
            float angle = Vector3.SignedAngle(transform.forward, way, Vector3.up), limit = wantedSpeed > 2.4f ? 300f : 165f;
            wanted = Mathf.Abs(angle) < 2f ? 0f : Mathf.Clamp(angle * 4.5f, -limit, limit);
            if (moving) Agent.speed = wantedSpeed * pace * Mathf.Lerp(1f, 0.12f, Mathf.InverseLerp(35f, 110f, Mathf.Abs(angle)));
        }
        turnRate = Mathf.MoveTowards(turnRate, wanted, 900f * Time.deltaTime);
        transform.Rotate(0f, turnRate * Time.deltaTime, 0f);
    }

    private void LateUpdate()
    {
        if (label != null && label.text.Length > 0 && Camera.main != null)
            label.transform.rotation = Camera.main.transform.rotation;
    }

    private void HandlePush()
    {
        PlayerController player = PlayerController.Instance;
        if (player == null || !player.IsMoving) return;

        Vector3 away = Vector3.ProjectOnPlane(transform.position - player.transform.position, Vector3.up);
        if (away.magnitude < 0.95f && Vector3.Dot(away, player.MoveDirection) > 0f)
        {
            Agent.Move(away.normalized * pushSpeed * Time.deltaTime);
            if (away.magnitude < 0.8f && !Mind.Absent) Mind.Bump();
        }
    }

    // ------------------------------------------------------------ looking
    public void LookAt(Transform target)
    {
        lookTarget = target;
        lookPerson = null;
    }

    public void LookAt(NPC person)
    {
        lookPerson = person;
        lookTarget = null;
    }

    public void Nod() => nod = 0f;

    private void OnAnimatorIK(int layer)
    {
        if (layer != 0) return;
        bool looking = lookTarget != null || lookPerson != null;
        if (looking) lookPoint = lookTarget != null ? lookTarget.position : lookPerson.transform.position + Vector3.up * 1.58f * lookPerson.transform.localScale.y;
        lookWeight = Mathf.MoveTowards(lookWeight, looking ? 1f : 0f, Time.deltaTime * 2.6f);
        nod += Time.deltaTime;
        if (lookWeight <= 0f) return;
        float dip = nod < 0.9f ? Mathf.Sin(nod / 0.9f * Mathf.PI * 3f) * 0.16f : 0f;
        Animator.SetLookAtWeight(Mathf.SmoothStep(0f, 1f, lookWeight), 0.12f, 0.82f, 0f, 0.62f);
        Animator.SetLookAtPosition(lookPoint - Vector3.up * dip);
    }

    // ------------------------------------------------------------ actions
    /// <summary>Lunges with both hands.</summary>
    public void Grab() => Animator.SetTrigger("Grab");

    /// <summary>Reaches out with one hand: to a shelf, the till, or somebody's pocket.</summary>
    public void Reach() => Animator.SetTrigger("Reach");

    /// <summary>A short upper body movement: Point or Shrug.</summary>
    public void Gesture(string gesture) => Animator.SetTrigger(gesture);

    /// <summary>Keeps an upper body animation going until it is switched off: Stocking, Reporting, Searching, Talking, Scared or Phone.</summary>
    public void Act(string action, bool on) => Animator.SetBool(action, on);

    /// <summary>Puts on other clothes, hair and skin, so a model can be many people.</summary>
    public void ChangeLook()
    {
        if (looks == null || looks.Length == 0) return;
        Material look = looks[Random.Range(0, looks.Length)];
        foreach (var skin in GetComponentsInChildren<SkinnedMeshRenderer>(true)) skin.sharedMaterial = look;
    }

    /// <summary>Shows text above the NPC's head. Empty hides it.</summary>
    public void SetLabel(string text, Color color)
    {
        if (label == null)
        {
            if (text.Length == 0) return;
            label = new GameObject("Label").AddComponent<TextMeshPro>();
            label.transform.SetParent(transform, false);
            label.transform.localPosition = Vector3.up * 2.2f;
            label.rectTransform.sizeDelta = new Vector2(4f, 1f);
            label.alignment = TextAlignmentOptions.Center;
            label.fontSize = 5f;
        }
        label.text = text;
        label.color = color;
    }

    public void GoTo(Vector3 position, float speed)
    {
        wantedSpeed = speed;
        Agent.acceleration = speed > 2.4f ? 8f : 3.2f;
        Agent.speed = speed * pace;
        Agent.isStopped = false;
        Agent.SetDestination(position);
    }

    public bool HasArrived(float distance = 0.4f)
    {
        return !Agent.pathPending && Agent.remainingDistance <= distance;
    }

    /// <summary>Call every frame while turning towards something.</summary>
    public void Face(Vector3 position)
    {
        facing = true;
        facePoint = position;
    }
}
