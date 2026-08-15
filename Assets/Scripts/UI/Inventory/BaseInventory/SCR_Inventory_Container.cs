using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class InventoryContainer : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public ItemData item;
    public Image itemImage;

    protected Inventory parentInventory;
    protected ItemType containerType; 

    public virtual void SetContainerProperties(Inventory _parentInventory, ItemType _parentType)
    {
        parentInventory = _parentInventory; 
        containerType = _parentType;
    }

    public virtual void SetItemData(ItemData _item)
    {
        if (_item == null || _item.itemType != containerType) return;
        item = _item;
        itemImage.enabled = true;
        itemImage.sprite = item.itemImage;
    }

    public virtual void ClearContainer()
    {
        item = null;
        itemImage.enabled = false;
    }

    public virtual void OnPointerEnter(PointerEventData pointerEventData)
    {
        if (item == null) return;

        parentInventory.ShowInventoryDisplayImage(item);
    }

    public virtual void OnPointerExit(PointerEventData pointerEventData)
    {
       parentInventory.HideInventoryDisplayImage();
    }
}
