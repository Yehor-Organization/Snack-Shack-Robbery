using UnityEngine;

/// <summary>Turns steadily about the upright axis.</summary>
public class Turning : MonoBehaviour
{
    public float Speed = 14f;
    private void Update() => transform.Rotate(0f, Speed * Time.deltaTime, 0f, Space.World);
}
