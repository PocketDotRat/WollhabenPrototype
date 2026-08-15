using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class ToolInventory : Inventory
{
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

    protected override void AddItem(ItemData _item)
    {
        if (itemList.Count == inventoryContainers.Count)
        {
            Debug.LogWarning($"Warning! Inventory: {inventoryType} has exceeded the maximum amount of items");
            return;
        }

        foreach (ToolData tool in itemList)
        {
            if (tool.itemName == _item.itemName) tool.toolActive = true;
            return;
        }

        if (_item.itemType == inventoryType) itemList.Add(_item);
    }
}
