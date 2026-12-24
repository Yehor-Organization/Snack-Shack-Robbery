using UnityEngine;

/// <summary>Turns steadily about the upright axis.</summary>
public class Turning : MonoBehaviour
{
    public float Speed = 14f;
    public Vector3 Axis = Vector3.up;
    private void Update() => transform.Rotate(Axis, Speed * Time.deltaTime, Space.World);
}
