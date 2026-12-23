using UnityEngine;

/// <summary>The thief's body is only seen as a shadow. This keeps its legs in step with the player.</summary>
public class PlayerShadow : MonoBehaviour
{
    private static readonly int speedId = Animator.StringToHash("Speed");
    [SerializeField] private Animator body;
    private Vector3 last;
    private float speed;

    private void OnEnable() => last = transform.position;

    private void LateUpdate()
    {
        if (Time.deltaTime <= 0f) return;
        Vector3 step = transform.position - last;
        last = transform.position;
        step.y = 0f;
        float now = Mathf.Min(step.magnitude / Time.deltaTime, 8f);
        speed = Mathf.Lerp(speed, now, 1f - Mathf.Exp(-12f * Time.deltaTime));
        body.SetFloat(speedId, speed);
        // Hidden while riding, sitting in the seat of a getaway.
        GameManager game = GameManager.Instance;
        body.gameObject.SetActive(game == null || (!game.IsEscaping && game.State != GameManager.EState.Menu));
        bool low = PlayerController.Instance != null && PlayerController.Instance.IsCrouching;
        body.transform.localScale = Vector3.Lerp(body.transform.localScale, new Vector3(1f, low ? 0.68f : 1f, 1f), 1f - Mathf.Exp(-10f * Time.deltaTime));
    }
}
