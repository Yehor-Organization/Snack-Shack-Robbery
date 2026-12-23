using System.Collections.Generic;
using UnityEngine;

/// <summary>Maize, bushes or a rail of coats: nobody sees a thief in here, unless they are right next to them.</summary>
[RequireComponent(typeof(BoxCollider))]
public class HideZone : MonoBehaviour
{
    private static readonly List<HideZone> all = new List<HideZone>();

    [Tooltip("Tall enough to stand up in. Otherwise you have to crouch.")]
    public bool Tall;

    private BoxCollider box;

    private void Awake() => box = GetComponent<BoxCollider>();
    private void OnEnable() => all.Add(this);
    private void OnDisable() => all.Remove(this);

    public static bool Hides(Vector3 point, bool crouching)
    {
        foreach (HideZone zone in all)
        {
            if (!zone.Tall && !crouching) continue;
            Vector3 local = zone.transform.InverseTransformPoint(point) - zone.box.center;
            if (Mathf.Abs(local.x) < zone.box.size.x * 0.5f && Mathf.Abs(local.z) < zone.box.size.z * 0.5f) return true;
        }
        return false;
    }
}
