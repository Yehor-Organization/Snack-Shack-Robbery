using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    public event Action<InventorySlot> OnSlotPressed;
    public bool IsSelectable = true;

    [SerializeField] private Color selectedColor;

    [SerializeField] private GameObject image;
    [SerializeField] private TextMeshProUGUI amountText;
    [SerializeField] private GameObject amountUI;
    [SerializeField] private Image background;
    [SerializeField] private Image frame;
    [SerializeField] private Button button;
    [SerializeField] private Image icon;



    private Color defaultColor;
    public Item Item { get; private set; }
    public int Amount { get; private set; }

    void Awake()
    {
        image.SetActive(false);
        amountUI.SetActive(false);

        defaultColor = frame.color;
        button.onClick.AddListener(OnButtonClicked);
    }

    public void SetIcon(Sprite icon)
    {
        this.icon.sprite = icon;

        if (icon != null)
        {
            this.icon.gameObject.SetActive(true);
        }
        else
        {
            this.icon.gameObject.SetActive(false);
        }
    }

    public bool AddItems(Item item, int amoutToAdd = 1) {
        if (item != null || amoutToAdd > 0) {
            bool Null = this.Item == null;
            int newAmount = Amount + amoutToAdd;
            bool ableToAdd = Null || !Null && this.Item.ItemID == item.ItemID && newAmount <= this.Item.MaxAmountStacked;

            if (ableToAdd)
            {
                this.Item = item;
                image.GetComponent<Image>().sprite = item.Icon;
                Amount = newAmount;
                amountText.GetComponent<TextMeshProUGUI>().text = Amount.ToString();
                image.SetActive(true);
                amountUI.SetActive(true);
                icon.gameObject.SetActive(false);
                
            }
            return ableToAdd;
        }
        return false;
    }

    public (Item, int) RemoveItems(int amountToRemove = 1)
    {
        Item itemToBeRemoved = Item;
        bool isNotEmpty = itemToBeRemoved != null && amountToRemove != null;
        if (isNotEmpty)
        {
            int newAmount = Amount - amountToRemove;
            bool ableToRemove = newAmount >= 0;

            if (ableToRemove)
            {
                if (newAmount < 1)
                {               
                    Item = null;
                    image.GetComponent<Image>().sprite = null;
                    amountText.GetComponent<TextMeshProUGUI>().text = Amount.ToString();
                    image.SetActive(false);
                    amountUI.SetActive(false);

                    if (icon.sprite != null)
                    {
                        icon.gameObject.SetActive(true);
                    }
                }
                Amount = newAmount;
                amountText.GetComponent<TextMeshProUGUI>().text = Amount.ToString();

            }
        }
        return (itemToBeRemoved, amountToRemove);
    }

    private void OnButtonClicked()
    {
        OnSlotPressed?.Invoke(this);
    }

    public void Select(bool select)
    {
        if (IsSelectable) {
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
}
