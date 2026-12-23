using UnityEngine;

/// <summary>Things the people in the store carry around.</summary>
public class NPCProps : MonoBehaviour
{
    public static NPCProps Instance { get; private set; }

    public GameObject DeliveryBox;
    public GameObject Backpack;

    private void Awake() => Instance = this;

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
