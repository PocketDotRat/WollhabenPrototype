using UnityEngine;

public interface IInteractable
{
    string Name { get; set; }
    void Interact(bool isHeld = false);
}
