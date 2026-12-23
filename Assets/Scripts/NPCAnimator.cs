using UnityEngine;

/// <summary>Matches the steps to how fast the body really moves and turns.</summary>
public class NPCAnimator : NPCComponent
{
    private float speed, turn;

    private void Update()
    {
        // The clips are made for a body of scale 1; eased so starts and stops look soft.
        float ease = 1f - Mathf.Exp(-9f * Time.deltaTime);
        speed = Mathf.Lerp(speed, npc.CurrentSpeed / transform.localScale.y, ease);
        // Stepping on the spot only when hardly moving; in a walk the legs already step.
        float onTheSpot = npc.TurnRate / 120f * Mathf.InverseLerp(0.7f, 0.2f, speed);
        turn = Mathf.Lerp(turn, Mathf.Clamp(onTheSpot, -1f, 1f), ease);
        npc.Animator.SetFloat("Speed", speed);
        npc.Animator.SetFloat("Turn", turn);
    }
}
