using UnityEngine;

public class Item : MonoBehaviour, IInteractable, IPlaceable, IPickUp
{
    [Header("IInteractable")]
    [field: SerializeField] public string Name { get; set; }
    [SerializeField] private ItemData itemData;
    [SerializeField] private Collider col;

    public void Interact(bool _isHeld)
    {
        if (itemData.itemType == ItemType.Key || _isHeld == false) 
        { 
            Inventory.onAddToInventory?.Invoke(itemData);
            gameObject.SetActive(false);
        }
        else PickUp();
    }

    public void PickUp()
    {
        PlayerManager.Instance.PickedUpItem(this);
    }

    public void Throw()
    {
        Debug.Log("Item has no activity in [Throw()] Function");
    }

    public void StartPlacing()
    {
        gameObject.layer = 0;
        col.enabled = false;
    }

    public void MoveObject(Vector3 _newPosition)
    {
        transform.position = _newPosition;
    }

    public void ExitPlacing()
    {
        Destroy(gameObject);
    }
}
