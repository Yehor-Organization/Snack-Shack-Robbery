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

    [SerializeField] private GameObject image;
    [SerializeField] private GameObject amountUI;
    [SerializeField] private Image background;
    [SerializeField] private Image frame;
    [SerializeField] private Button button;

    private int amount;
    private Color defaultColor;
    public Item Item { get; private set; }

    void Awake()
    {
        image.SetActive(false);
        amountUI.SetActive(false);
    }

    public bool AddItem(Item item) { 

    bool isFull = this.Item != null;
    bool ableToAdd = !isFull || isFull && this.Item.ItemID == item.ItemID && amount < this.Item.MaxAmountStacked;

        if (ableToAdd)
        {
            this.Item = item;
            image.GetComponent<Image>().sprite = item.Icon;
            amount++;
            amountUI.GetComponent<TextMeshProUGUI>().text = amount.ToString();
            image.SetActive(true);
            amountUI.SetActive(true);
        }
        return ableToAdd;
    }

    void OnAwake()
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
