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

    [SerializeField] private Color selectedColor;

    [SerializeField] private Image image;
    [SerializeField] private TextMeshProUGUI amount;
    [SerializeField] private Image background;
    [SerializeField] private Image frame;
    [SerializeField] private Button button;

    private bool isSelected;
    private Color defaultColor;

    void Awake()
    {
        button.onClick.AddListener(OnButtonClicked);
        defaultColor = frame.color;
    }

    private void OnButtonClicked()
    {
        Debug.Log("OnButtonClicked");
        OnSlotPressed?.Invoke(this);
    }

    public void Select(bool select)
    {
        if (select)
        {
            frame.color = selectedColor;
            Debug.Log("Slot Selected");
        }
        else
        {
            frame.color = defaultColor;
            Debug.Log("Slot Deselected");
        }
    }
}
