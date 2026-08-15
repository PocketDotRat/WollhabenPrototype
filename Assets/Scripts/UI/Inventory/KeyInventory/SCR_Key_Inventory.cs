using NUnit.Framework.Interfaces;
using System.Collections.Generic;
using UnityEngine;


public class KeyInventory : Inventory
{
    public IPuzzleKey selectedPuzzle;

    public delegate void selectPuzzle(IPuzzleKey item);
    public static selectPuzzle onSelectPuzzle;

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
        onSelectPuzzle += SelectPuzzle;
    }

    private void OnDisable()
    {
        InputEvents.onLeftClick -= SelectDisplayItem;
        onAddToInventory -= AddItem;
        onRemoveFromInventory -= RemoveItem;
        onSelectPuzzle -= SelectPuzzle;
    }

    private void SelectPuzzle(IPuzzleKey _selectedPuzzle)
    {
        selectedPuzzle = _selectedPuzzle;
    }

    protected override void SelectDisplayItem()
    {
        if (inventoryDisplay.enabled == true) inventoryDisplay.SelectItem();
    }

    public void KeySelected(ItemData _keyItem)
    {
        if (_keyItem == null || selectedPuzzle == null) return;

        Debug.Log($"itemName: {_keyItem.itemName} || KeyName: {selectedPuzzle.KeyItem}");

        if (_keyItem.itemName == selectedPuzzle.KeyItem) 
        { 
            selectedPuzzle.RecieveItem();
            selectedPuzzle = null;
            UIManager.Instance?.UseDefaultUI();
        }
        else Debug.Log($"Wrong Key Item Selected!!! itemName: {_keyItem.itemName} || KeyName: {selectedPuzzle.KeyItem}");
    }

    public override void DisplayGraphics()
    {
        base.DisplayGraphics();
        selectedPuzzle = null;
    }

    public override void HideGraphics()
    {
        base.HideGraphics();
        selectedPuzzle = null;
    }
}
