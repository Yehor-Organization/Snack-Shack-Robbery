using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Cars that drive along one road, and people who walk beside it. Cars keep to lanes that are free, keep their
/// distance and stop for anybody in front of them. The road runs along X.
/// </summary>
public class Traffic : MonoBehaviour
{
    public GameObject[] Cars, People;
    public RuntimeAnimatorController Walk;
    public Material[] Looks;
    [Tooltip("How far the road goes, in metres along X.")]
    public Vector2 Along = new Vector2(-70f, 70f);
    public float Z, Width = 7f, Height, Pace = 8f;
    public int CarsPerLane = 3, Walkers;
    [Tooltip("Far below the player: nothing to bump into, so nothing to look out for.")]
    public bool Far;

    private class Mover { public AudioSource Hum; public float Stuck; public Transform Body; public float From, To, Speed, Wanted, Length; public int Way; public bool Person; public Vector3 Size; }

    private readonly List<Mover> movers = new List<Mover>();
    // The invisible walls round the map stop the player, not the cars.
    private readonly HashSet<Collider> walls = new HashSet<Collider>();
    private readonly RaycastHit[] hits = new RaycastHit[12];
    private static readonly int speedId = Animator.StringToHash("Speed");

    private void Start()
    {
        if (!Far) foreach (Collider wall in FindObjectsByType<Collider>()) if (wall.name == "Edge") walls.Add(wall);
        foreach (int way in new[] { 1, -1 })
        {
            // Driving on the right.
            float lane = Z - way * Width * 0.25f;
            Vector2 free = Far ? Along : FreeRun(lane);
            if (free.y - free.x < 45f) continue;
            for (int i = 0; i < CarsPerLane; i++)
            {
                float x = Mathf.Lerp(free.x, free.y, (i + Random.Range(0.15f, 0.85f)) / CarsPerLane);
                Transform car = Make(Cars[Random.Range(0, Cars.Length)], x, lane, way);
                Bounds size = Size(car);
                if (!Far)
                {
                    var box = car.gameObject.AddComponent<BoxCollider>();
                    box.center = car.InverseTransformPoint(size.center);
                    box.size = new Vector3(size.size.z, size.size.y, size.size.x);
                    car.gameObject.AddComponent<Rigidbody>().isKinematic = true;
                }
                AudioSource hum = null;
                if (!Far)
                {
                    hum = Sfx.In3D(car.gameObject, 22f);
                    hum.clip = Sfx.Get("drive");
                    hum.loop = true;
                    hum.volume = 0.28f;
                    hum.time = Random.value;
                    hum.Play();
                }
                movers.Add(new Mover { Hum = hum, Body = car, From = free.x, To = free.y, Way = way, Wanted = Pace * Random.Range(0.85f, 1.15f), Length = Mathf.Max(size.size.x, size.size.z), Size = size.size });
            }
        }
        for (int i = 0; i < Walkers && People.Length > 0; i++)
        {
            int way = Random.value < 0.5f ? 1 : -1;
            float side = i % 2 == 0 ? 1f : -1f;
            Transform body = Make(People[i % People.Length], Mathf.Lerp(Along.x, Along.y, (i + Random.value) / Walkers), Z + side * (Width * 0.5f + Random.Range(0.6f, 1.5f)), way);
            float speed = Random.Range(1.1f, 1.5f);
            var animator = body.GetComponent<Animator>();
            animator.runtimeAnimatorController = Walk;
            animator.applyRootMotion = false;
            animator.SetFloat(speedId, speed);
            if (Looks.Length > 0) foreach (Renderer part in body.GetComponentsInChildren<Renderer>()) part.sharedMaterial = Looks[i % Looks.Length];
            movers.Add(new Mover { Body = body, From = Along.x, To = Along.y, Way = way, Wanted = speed, Speed = speed, Person = true });
        }
    }

    private Transform Make(GameObject model, float x, float z, int way)
    {
        Transform made = Instantiate(model, transform).transform;
        made.localPosition = new Vector3(x, Height, z);
        made.localRotation = Quaternion.Euler(0f, 90f * way, 0f);
        return made;
    }

    private static Bounds Size(Transform car)
    {
        Bounds all = new Bounds(car.position, Vector3.zero);
        foreach (Renderer part in car.GetComponentsInChildren<Renderer>()) all.Encapsulate(part.bounds);
        return all;
    }

    /// <summary>The longest stretch of the lane without parked cars, barriers and so on.</summary>
    private Vector2 FreeRun(float lane)
    {
        Vector2 best = Vector2.zero;
        float from = Along.x;
        for (float x = Along.x; x <= Along.y; x += 2f)
        {
            bool blocked = false;
            foreach (Collider thing in Physics.OverlapBox(new Vector3(x, Height + 1.1f, lane), new Vector3(1f, 0.85f, 1.05f), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore))
                if (!walls.Contains(thing) && thing.GetComponentInParent<NPC>() == null && thing.GetComponentInParent<PlayerController>() == null) { blocked = true; break; }
            if (!blocked) continue;
            if (x - 5f - from > best.y - best.x) best = new Vector2(from, x - 5f);
            from = x + 5f;
        }
        // The last stretch has nothing at its end.
        return Along.y - from > best.y - best.x ? new Vector2(from, Along.y) : best;
    }

    private void Update()
    {
        // The getaway needs the road.
        if (!Far && GameManager.Instance != null && GameManager.Instance.IsEscaping)
        {
            gameObject.SetActive(false);
            return;
        }
        float step = Time.deltaTime;
        foreach (Mover m in movers)
        {
            float wanted = m.Wanted;
            Vector3 at = m.Body.localPosition;
            if (!m.Person)
            {
                float gap = Gap(m, at);
                wanted = Mathf.Min(wanted, Mathf.Max(0f, gap - 2.2f) * 1.1f);
                m.Speed = Mathf.MoveTowards(m.Speed, wanted, step * (wanted < m.Speed ? 11f : 2.8f));
                if (m.Hum != null) m.Hum.pitch = 0.7f + 0.5f * m.Speed / Pace;
                m.Stuck = m.Speed < 0.2f ? m.Stuck + step : 0f;
                if (m.Stuck > 2.5f && !Far)
                {
                    m.Stuck = -Random.Range(3f, 9f);
                    Sfx.At("horn", at, 0.4f, 30f, 0.9f + m.Length * 0.02f);
                }
            }
            at.x += m.Way * m.Speed * step;
            if (m.Way > 0 ? at.x > m.To : at.x < m.From) at.x = m.Way > 0 ? m.From : m.To;
            m.Body.localPosition = at;
            // Comes and goes softly at the far ends of the road.
            float edge = Mathf.Clamp01(Mathf.Min(at.x - m.From, m.To - at.x) / 5f);
            m.Body.localScale = Vector3.one * Mathf.Max(0.01f, edge);
        }
    }

    private float Gap(Mover m, Vector3 at)
    {
        float gap = 99f;
        foreach (Mover other in movers)
        {
            if (other == m || other.Person || other.Way != m.Way) continue;
            float d = (other.Body.localPosition.x - at.x) * m.Way;
            if (d > 0f) gap = Mathf.Min(gap, d - (m.Length + other.Length) * 0.5f);
        }
        if (Far || at.x < m.From + 3f || at.x > m.To - 3f) return gap;
        Vector3 bumper = at + new Vector3(m.Way * (m.Length * 0.5f + 0.25f), 0.9f, 0f);
        int count = Physics.BoxCastNonAlloc(bumper, new Vector3(0.1f, 0.5f, 0.95f), Vector3.right * m.Way, hits, Quaternion.identity, 11f, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
            if (!walls.Contains(hits[i].collider) && !hits[i].transform.IsChildOf(m.Body)) gap = Mathf.Min(gap, hits[i].distance);
        return gap;
    }
}
