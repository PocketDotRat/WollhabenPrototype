using UnityEngine;

public interface IPickUp
{
    string Name { get; set; }
    void PickUp();
    void Throw();
}
