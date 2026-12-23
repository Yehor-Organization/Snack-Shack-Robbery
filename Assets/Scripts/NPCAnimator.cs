using UnityEngine;

public class NPCAnimator : NPCComponent
{
    private void Update()
    {
        // The clips are made for a body of scale 1; eased so starts and stops look soft.
        npc.Animator.SetFloat("Speed", npc.CurrentSpeed / transform.localScale.y, 0.12f, Time.deltaTime);
    }
}
