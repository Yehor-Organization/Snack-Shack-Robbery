using System.Collections;
using UnityEngine;

/// <summary>How the thief leaves: a vehicle to jump on, or an edge of the map to run past.</summary>
public class Getaway : MonoBehaviour
{
    [Tooltip("Shown on screen, like \"Ride off\".")]
    public string Action = "Drive off";
    [Tooltip("Shown at the start of the mission and once everything is stolen.")]
    public string Hint = "Get to the car.";
    [Tooltip("No vehicle: just run into this box.")]
    public bool OnFoot;
    [Tooltip("Where the player's eyes are while riding.")]
    public Transform Seat;
    [SerializeField] private float acceleration = 4f;
    [SerializeField] private float topSpeed = 13f;
    [SerializeField] private float rideTime = 3.2f;
    [Tooltip("Turns while driving off, in degrees per second.")]
    [SerializeField] private float steer = 0f;
    [Tooltip("Metres per second upwards, for the balloon.")]
    [SerializeField] private float climb = 0f;
    [Tooltip("Which way it drives, seen from the model.")]
    [SerializeField] private Vector3 heading = Vector3.forward;
    [Tooltip("Bobs on the water.")]
    [SerializeField] private bool floats;
    [Tooltip("Goes along too, like the rest of a train.")]
    [SerializeField] private Transform[] towed = new Transform[0];

    private bool leaving;
    private bool wasInside;

    private void Update()
    {
        GameManager game = GameManager.Instance;
        PlayerController player = PlayerController.Instance;
        if (!OnFoot || leaving || game == null || player == null || game.State != GameManager.EState.Playing) return;

        Vector3 local = transform.InverseTransformPoint(player.transform.position);
        bool inside = Mathf.Abs(local.x) < 0.5f && Mathf.Abs(local.z) < 0.5f;
        if (inside && !wasInside) TryLeave();
        wasInside = inside;
    }

    /// <summary>What it sounds like, from what it is.</summary>
    private string Noise()
    {
        bool Is(params string[] kinds) { foreach (string kind in kinds) if (name.Contains(kind)) return true; return false; }
        if (Is("horse", "camel")) return "hop";
        if (Is("rocket", "saucer", "prop_plane", "pod", "cannon")) return "roar";
        if (Is("boat", "raft", "duck", "canoe", "sub")) return "boat";
        if (Is("bicycle", "pedal", "laundry", "soapbox", "rickshaw", "handcar", "windup", "coffin", "gk_racer", "sailcart")) return "pedal";
        if (Is("balloon", "broom", "carpet", "zip", "sled", "catapult", "swan", "cart_mine", "mine_cart")) return "whoosh";
        return "engine";
    }

    public void TryLeave()
    {
        GameManager game = GameManager.Instance;
        if (leaving || game.State != GameManager.EState.Playing) return;

        if (!game.ObjectivesComplete())
        {
            GameHUD.Instance?.Toast("Not yet! You still need more loot, and it must be hidden, not in your hand.");
            return;
        }

        leaving = true;
        if (OnFoot) game.Pass();
        else StartCoroutine(Ride(game));
    }

    private IEnumerator Ride(GameManager game)
    {
        game.IsEscaping = true;
        string noise = Noise();
        Sfx.Play(noise, 0.7f);
        Effects.Shake(0.45f);
        // Smoke, spray or dust from the back.
        Bounds shape = new Bounds(transform.position, Vector3.one);
        foreach (Renderer part in GetComponentsInChildren<Renderer>()) shape.Encapsulate(part.bounds);
        float half = Mathf.Min(4f, Mathf.Max(shape.extents.x, shape.extents.z)), nextPuff = 0f;
        Color puff = noise == "boat" ? Effects.Spray : noise == "roar" ? new Color(1f, 0.62f, 0.30f) : noise == "engine" ? Effects.Smoke : new Color(0.70f, 0.60f, 0.46f);
        PlayerController.Instance.RideOn(Seat);
        foreach (Collider part in GetComponentsInChildren<Collider>()) part.enabled = false;
        foreach (Transform wagon in towed)
            foreach (Collider part in wagon.GetComponentsInChildren<Collider>()) part.enabled = false;

        float speed = 0f;
        for (float t = 0f; t < rideTime; t += Time.deltaTime)
        {
            speed = Mathf.MoveTowards(speed, topSpeed, acceleration * Time.deltaTime);
            transform.Rotate(0f, steer * Mathf.Min(1f, speed / 4f) * Time.deltaTime, 0f);
            Vector3 step = transform.TransformDirection(heading).normalized * speed * Time.deltaTime + Vector3.up * climb * Mathf.Min(1f, t) * Time.deltaTime;
            if (floats) step += Vector3.up * Mathf.Cos(t * 4f) * 0.12f * Time.deltaTime;
            transform.position += step;
            foreach (Transform part in towed) part.position += step;
            if (t > nextPuff && climb <= 0f || noise == "roar" && t > nextPuff)
            {
                nextPuff = t + 0.06f;
                Vector3 back = -transform.TransformDirection(heading).normalized;
                Effects.Puff(transform.position + back * half + Vector3.up * 0.3f, back * 0.8f + Vector3.up * 0.7f, noise == "roar" ? 1.5f : 0.75f, puff);
            }
            yield return null;
        }
        game.Pass();
    }
}
