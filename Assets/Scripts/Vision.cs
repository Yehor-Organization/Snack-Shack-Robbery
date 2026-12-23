using UnityEngine;

public static class Vision
{
    public const int PlayerLayer = 3;
    public const int NpcLayer = 8;
    public const int IgnoreRaycastLayer = 2;

    /// <summary>Everything that blocks sight: not people, and not the item in the player's hand.</summary>
    public const int BlockingMask = ~((1 << PlayerLayer) | (1 << NpcLayer) | (1 << IgnoreRaycastLayer));

    /// <summary>Everything the player can point at.</summary>
    public const int InteractMask = ~((1 << PlayerLayer) | (1 << IgnoreRaycastLayer));

    public static bool CanSeePlayer(Transform viewer, float range, float fieldOfView)
    {
        PlayerController player = PlayerController.Instance;
        if (player == null) return false;

        if (player.IsCrouching) range *= 0.6f;
        // Someone in a good hiding place is only found by bumping into them.
        if (player.IsHidden) range = 1.4f;

        Vector3 eye = viewer.position + Vector3.up * 1.6f;
        Vector3 target = player.ChestPosition;
        Vector3 flat = Vector3.ProjectOnPlane(target - eye, Vector3.up);

        if (flat.magnitude > range) return false;
        // Anyone standing right next to you notices, whichever way they face.
        if (flat.magnitude > 1.5f && Vector3.Angle(viewer.forward, flat) > fieldOfView * 0.5f) return false;

        return !Physics.Linecast(eye, target, BlockingMask, QueryTriggerInteraction.Ignore);
    }
}
