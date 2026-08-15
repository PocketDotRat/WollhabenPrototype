using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KeyDisplay : InventoryDisplay
{
    private KeyInventory parentKeyInventory;

    public override void SetDisplayProperties(Inventory _parentInventory)
    {
        parentInventory = _parentInventory;
        parentKeyInventory = (KeyInventory) _parentInventory;
    }

    public override void SelectItem()
    {
        parentKeyInventory.KeySelected(itemData);
    }

}
