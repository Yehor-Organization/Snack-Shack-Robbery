using UnityEngine;

/// <summary>Soft steam that keeps rising from hot water, only while the player is near enough to see it.</summary>
public class Steamer : MonoBehaviour
{
    public float Wide = 1.4f, Every = 0.3f;
    private float next;

    public void Set(float height, float wide)
    {
        transform.position = new Vector3(transform.position.x, height, transform.position.z);
        Wide = wide;
    }

    private void Update()
    {
        if (Time.time < next || !Atmosphere.On || PlayerController.Instance == null) return;
        next = Time.time + Every * Random.Range(0.7f, 1.3f);
        if ((PlayerController.Instance.EyePosition - transform.position).sqrMagnitude > 26f * 26f) return;
        Vector2 at = Random.insideUnitCircle * Wide;
        Effects.Puff(transform.position + new Vector3(at.x, 0.1f, at.y), new Vector3(0.05f, 0.32f, 0.02f), Random.Range(0.5f, 0.9f), new Color(0.92f, 0.95f, 1f), 2.8f, 0.4f);
    }
}
