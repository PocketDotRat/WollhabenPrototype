using NUnit.Framework.Interfaces;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ToolDisplay : InventoryDisplay
{
    public override void SelectItem()
    {
        ToolData toolData = (ToolData) itemData;

        if (toolData == null) return;

        if (toolData.toolActive) Debug.Log($"{toolData.itemName} is active");
        else Debug.Log($"{toolData.itemName} is not active");
    }
}
