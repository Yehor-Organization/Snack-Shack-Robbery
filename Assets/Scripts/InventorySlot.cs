using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class InventorySlot : MonoBehaviour
{
    public event Action<InventorySlot> OnSlotPressed;

    [SerializeField] private Color selectedColor;

    [SerializeField] private GameObject image;
    [SerializeField] private TextMeshProUGUI amountText;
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

        defaultColor = frame.color;
        button.onClick.AddListener(OnButtonClicked);
    }

    public bool AddItem(Item item) { 

    bool isFull = this.Item != null;
    bool ableToAdd = !isFull || isFull && this.Item.ItemID == item.ItemID && amount < this.Item.MaxAmountStacked;

        if (ableToAdd)
        {
            this.Item = item;
            image.GetComponent<Image>().sprite = item.Icon;
            amount++;
            amountText.GetComponent<TextMeshProUGUI>().text = amount.ToString();
            image.SetActive(true);
            amountUI.SetActive(true);
        }
        return ableToAdd;
    }

    public Item RemoveItem()
    {
        Item itemToBeRemoved = Item;
        bool isNotEmpty = itemToBeRemoved != null;
        bool ableToRemove= isNotEmpty && amount > 0;

        if (ableToRemove)
        {
            if (amount > 1)
            {
                amount--;
                amountText.GetComponent<TextMeshProUGUI>().text = amount.ToString();
            }
            else
            {
                amount = 0;
                Item = null;
                image.GetComponent<Image>().sprite = null;
                amountText.GetComponent<TextMeshProUGUI>().text = amount.ToString();
                image.SetActive(false);
                amountUI.SetActive(false);
            }
   
        }
        return itemToBeRemoved;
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
