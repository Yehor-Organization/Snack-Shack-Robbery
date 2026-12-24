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

    /// <summary>Jumps, so you see where it went.</summary>
    public void Pop()
    {
        if (!image.TryGetComponent(out UIAnim pop)) pop = image.AddComponent<UIAnim>();
        pop.PopDelay = 0f;
        pop.Replay();
    }

    public bool CanAdd(Item item, int amountToAdd = 1)
    {
        if (item == null || amountToAdd <= 0) return false;
        return Item == null || Item == item && Amount + amountToAdd <= Item.MaxAmountStacked;
    }

    public bool AddItems(Item item, int amoutToAdd = 1) {
        if (item != null && amoutToAdd > 0) {
            int newAmount = Amount + amoutToAdd;
            bool ableToAdd = CanAdd(item, amoutToAdd);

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
        bool isNotEmpty = itemToBeRemoved != null && amountToRemove > 0;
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
            }
            else
            {
                frame.color = defaultColor;
            }
        }
    }
}
