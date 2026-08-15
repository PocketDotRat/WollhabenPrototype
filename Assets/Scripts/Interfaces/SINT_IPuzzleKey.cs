using UnityEngine;

public interface IPuzzleKey 
{
    string KeyItem { get; set; }
    void RecieveItem();
    void OpenInventory();
}
