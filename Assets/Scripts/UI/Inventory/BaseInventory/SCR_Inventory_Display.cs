using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryDisplay : MonoBehaviour
{
    [SerializeField] protected Image itemImage;
    [SerializeField] protected TextMeshProUGUI itemNameLabel;
    [SerializeField] protected ItemData itemData;

    protected Inventory parentInventory;

    public virtual void SetDisplayProperties(Inventory _parentInventory)
    {
        parentInventory = _parentInventory;
    }

    public virtual void SelectItem()
    {
        if (itemData == null) return;

        Inventory.onRemoveFromInventory?.Invoke(itemData);
        PlayerManager.Instance.GetAndHoldItem(itemData);
        UIManager.Instance.UseDefaultUI();
        itemData = null;
    }

    public virtual void ShowSelectedItem(ItemData _item = null)
    {
        if (_item == null)
        {
            itemImage.enabled = false;
            itemNameLabel.text = "No Item Selected";
            itemData = null;
        }
        else
        {
            itemImage.enabled = true;
            itemImage.sprite = _item.itemImage;
            itemNameLabel.text = _item.itemName;
            itemData = _item;
        }
    }
}
