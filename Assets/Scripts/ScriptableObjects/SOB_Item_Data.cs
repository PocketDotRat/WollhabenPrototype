using UnityEngine;

[CreateAssetMenu(fileName = "New Item Data", menuName = "Item Data/Create New Item Data")]
public class ItemData : ScriptableObject
{
    public ItemType itemType;
    public GameObject itemObject;
    public Sprite itemImage;
    public string itemName;
}
