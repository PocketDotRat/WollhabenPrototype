using UnityEngine;

public interface IPlaceable
{
    void StartPlacing();
    void MoveObject(Vector3 _newPosition);
    void ExitPlacing();
    
}
