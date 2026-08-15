using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.InputSystem;

public enum ItemType { Generic, Tool, Key }

public class Inventory : MonoBehaviour
{
    [Header("Base Inventory Properties")]
    public bool displayActive;
    [SerializeField] protected ItemType inventoryType;
    [SerializeField] protected List<ItemData> itemList = new List<ItemData>();
    [SerializeField] protected List<InventoryContainer> inventoryContainers = new List<InventoryContainer>();
    [SerializeField] protected InventoryDisplay inventoryDisplay;
    [SerializeField] protected GameObject graphics;

    public delegate void AddToInventory(ItemData item);
    public static AddToInventory onAddToInventory;

    public delegate void RemoveFromInventory(ItemData item);
    public static RemoveFromInventory onRemoveFromInventory;

    private void Start()
    {
        SetContainerPropertiesInList();
        inventoryDisplay.SetDisplayProperties(this);
    }

    private void OnEnable()
    {
        InputEvents.onLeftClick += SelectDisplayItem;
        onAddToInventory += AddItem;
        onRemoveFromInventory += RemoveItem;
    }

    private void OnDisable()
    {
        InputEvents.onLeftClick -= SelectDisplayItem;
        onAddToInventory -= AddItem;
        onRemoveFromInventory -= RemoveItem;
    }

    protected virtual void SetContainerPropertiesInList()
    {
        foreach (InventoryContainer container in inventoryContainers)
        {
            container.SetContainerProperties(this, inventoryType);
        }
    }

    protected virtual void AddItem(ItemData _item)
    {
        if (itemList.Count == inventoryContainers.Count)
        {
            Debug.LogWarning($"Warning! Inventory: {inventoryType} has exceeded the maximum amount of items");
            return;
        }

        if (_item.itemType == inventoryType) itemList.Add(_item);
    }

    protected virtual void RemoveItem(ItemData _removedItem)
    {
        if (_removedItem.itemType != inventoryType) return;

        foreach (ItemData item in itemList)
        {
            if (item.itemName == _removedItem.itemName)
            {
                itemList.Remove(item);
                return;
            }
        }
    }

    protected virtual void SetContainerItemData()
    {
        ClearAllContainers();

        int index = 0;

        foreach (ItemData item in itemList)
        {
            inventoryContainers[index].SetItemData(item);
            index++;
        }
    }

    protected virtual void ClearAllContainers()
    {
        foreach (InventoryContainer container in inventoryContainers)
        {
            container.ClearContainer();
        }
    }

    protected virtual void SelectDisplayItem()
    {
        if (inventoryDisplay.enabled == true) inventoryDisplay.SelectItem();
    }

    public virtual void ShowInventoryDisplayImage(ItemData _itemToShow)
    {
        inventoryDisplay.ShowSelectedItem(_itemToShow);
    }

    public virtual void HideInventoryDisplayImage()
    {
        inventoryDisplay.ShowSelectedItem();
    }

    public virtual void DisplayGraphics()
    {
        displayActive = true;
        graphics.SetActive(true);
        SetContainerItemData();
        inventoryDisplay.ShowSelectedItem();
    }

    public virtual void HideGraphics()
    {
        displayActive = false;
        graphics.SetActive(false);
        inventoryDisplay.ShowSelectedItem();
    }
}
