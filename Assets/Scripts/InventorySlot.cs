using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    public event Action<InventorySlot> OnSlotPressed;

    [SerializeField] private Image image;
    [SerializeField] private TextMeshProUGUI amount;
    [SerializeField] private Image background;
    [SerializeField] private Button button;

    private bool isSelected;

    void Awake()
    {
        button.onClick.AddListener(OnButtonClicked);
    }

    private void OnButtonClicked()
    {
        Debug.Log("OnButtonClicked");
        OnSlotPressed?.Invoke(this);
    }

    public void Select(bool select)
    {
        if (isSelected)
        {
            background.color = Color.grey;
            Debug.Log("Slot Selected");
        }
        else
        {
            background.color = Color.white;
            Debug.Log("Slot Deselected");
        }
    }
}
