using UnityEngine;

public class PuzzleKey : MonoBehaviour, IInteractable, IPuzzleKey
{
    [Header("Interactable")]
    [field: SerializeField] public string Name {  get; set; }
    [field: SerializeField] public string KeyItem { get; set; }

    [Header("Test Properties")]
    [SerializeField] private GameObject objectToDelete;

    public void RecieveItem()
    {
        Destroy(objectToDelete);
    }
    
    public void OpenInventory()
    {
        UIManager.Instance.OpenUIMenu(UIMenu.KeyMenu);
        KeyInventory.onSelectPuzzle?.Invoke(this);
    }

    public void Interact(bool isHeld = false)
    {
        OpenInventory();
    }
}
