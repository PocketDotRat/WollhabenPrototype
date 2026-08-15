using System.Collections.Generic;
using UnityEngine;

public class ItemInventory : Inventory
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
}
