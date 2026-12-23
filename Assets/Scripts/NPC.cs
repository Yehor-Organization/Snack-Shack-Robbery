using TMPro;
using UnityEngine;
using UnityEngine.AI;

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

    public float CurrentSpeed
    {
        get { return Agent.velocity.magnitude; }
    }

    private void Awake()
    {
        Agent = GetComponent<NavMeshAgent>();
        Animator = GetComponent<Animator>();

        // The agent moves the NPC, so physics must not fight it.
        Rigidbody body = GetComponent<Rigidbody>();
        if (body != null) body.isKinematic = true;
    }

    private void Update()
    {
        if (pushable) HandlePush();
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
            Agent.Move(away.normalized * pushSpeed * Time.deltaTime);
    }

    /// <summary>Lunges with both hands.</summary>
    public void Grab() => Animator.SetTrigger("Grab");

    /// <summary>Reaches out with one hand: to a shelf, the till, or somebody's pocket.</summary>
    public void Reach() => Animator.SetTrigger("Reach");

    /// <summary>Keeps an upper body animation going until it is switched off: Stocking, Reporting or Searching.</summary>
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
        Agent.speed = speed;
        Agent.isStopped = false;
        Agent.SetDestination(position);
    }

    public bool HasArrived(float distance = 0.4f)
    {
        return !Agent.pathPending && Agent.remainingDistance <= distance;
    }

    public void Face(Vector3 position)
    {
        Vector3 direction = Vector3.ProjectOnPlane(position - transform.position, Vector3.up);
        if (direction.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), 360f * Time.deltaTime);
    }
}
