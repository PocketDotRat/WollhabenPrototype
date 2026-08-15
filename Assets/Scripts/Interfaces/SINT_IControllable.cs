using UnityEngine;
using UnityEngine.InputSystem;

public interface IControllable
{
    void PrimaryClick(bool isHeld);
    void SecondaryClick();
    void Move(Vector2 _moveInput);
    void Sprint(bool isSprinting);
    void Jump();
    void Look(Vector2 _moveInput);
    void Rotate(bool isHeld);
}
