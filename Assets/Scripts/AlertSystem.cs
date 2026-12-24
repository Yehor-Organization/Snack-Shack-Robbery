using System.Collections.Generic;
using UnityEngine;

/// <summary>What the store staff know: who is watching, and how worried they are.</summary>
public class AlertSystem : MonoBehaviour
{
    public enum ELevel { Calm, Heightened, Alarm }

    public static AlertSystem Instance { get; private set; }

    [SerializeField] private GameObject DetectedByCamUI;
    [SerializeField] private float alarmDuration = 20f;
    [SerializeField] private float heightenedDuration = 45f;

    private readonly HashSet<SecurityCamera> activeCameras = new HashSet<SecurityCamera>();
    private float alarmTimer;
    private float heightenedTimer;
    private float beepTimer;

    public ELevel Level => alarmTimer > 0f ? ELevel.Alarm : heightenedTimer > 0f ? ELevel.Heightened : ELevel.Calm;
    public bool SeenByCamera => activeCameras.Count > 0;

    /// <summary>Where guards should look.</summary>
    public Vector3 LastKnownPosition { get; private set; }

    /// <summary>A shopper the guards are after instead of the player, or null.</summary>
    public CustomerAI Suspect { get; private set; }

    public bool PlayerWanted => alarmTimer > 0f && Suspect == null;

    private void Awake()
    {
        Instance = this;

        // The red tint covers the screen, so it must not swallow look and tap touches.
        foreach (var graphic in DetectedByCamUI.GetComponentsInChildren<UnityEngine.UI.Graphic>(true))
            graphic.raycastTarget = false;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Update()
    {
        DetectedByCamUI.SetActive(activeCameras.Count > 0);

        heightenedTimer -= Time.deltaTime;
        if (alarmTimer <= 0f) return;

        alarmTimer -= Time.deltaTime;
        if (alarmTimer <= 0f)
        {
            if (Suspect == null && GameManager.IsPlaying) GameHUD.Instance?.Toast("Phew! You lost them.");
            Suspect = null;
        }

        beepTimer -= Time.deltaTime;
        if (beepTimer <= 0f)
        {
            beepTimer = 2.1f;
            Sfx.Alarm();
        }
    }

    public void ReportDetection(SecurityCamera cam) => activeCameras.Add(cam);

    public void ReportNoDetection(SecurityCamera cam) => activeCameras.Remove(cam);

    /// <summary>Guards go after the player.</summary>
    public void RaiseAlarm(Vector3 position, string reason)
    {
        // A shopper who was planted with stolen goods takes the blame.
        foreach (var customer in CustomerAI.All)
        {
            if (customer.IsFramed)
            {
                AccuseCustomer(customer);
                return;
            }
        }

        if (!PlayerWanted)
        {
            GameHUD.Instance?.Toast(reason);
            Sfx.Play("spotted", 0.65f);
            Effects.Shake(1f);
            if (GameManager.Instance != null) GameManager.Instance.WasSpotted = true;
        }
        Suspect = null;
        LastKnownPosition = position;
        alarmTimer = alarmDuration;
        heightenedTimer = alarmDuration + heightenedDuration;
    }

    /// <summary>Guards patrol faster and check the position out.</summary>
    public void RaiseSuspicion(Vector3 position)
    {
        LastKnownPosition = position;
        if (Level == ELevel.Calm) Sfx.Play("suspicious", 0.5f);
        heightenedTimer = heightenedDuration;
        foreach (var guard in GuardAI.All) guard.Investigate(position);
    }

    public void AccuseCustomer(CustomerAI customer)
    {
        Suspect = customer;
        LastKnownPosition = customer.transform.position;
        alarmTimer = alarmDuration;
        heightenedTimer = alarmDuration + 10f;
        GameHUD.Instance?.Toast("The guards are after another shopper!");
    }

    /// <summary>Keeps the alarm going while someone can see the player.</summary>
    public void UpdateSighting(Vector3 position)
    {
        LastKnownPosition = position;
        if (alarmTimer > 0f) alarmTimer = Mathf.Max(alarmTimer, alarmDuration * 0.5f);
    }

    public void ClearAlarm()
    {
        alarmTimer = 0f;
        Suspect = null;
    }
}
