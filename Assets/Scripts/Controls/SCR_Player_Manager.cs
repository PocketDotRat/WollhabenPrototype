using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public enum PlayerControl { Body, Tripod }

public class PlayerManager : GenericSingleton<PlayerManager>
{
    [Header("Properties")]
    public PlayerControl controlState;
    public bool inMenu;

    [Header("Controllables")]
    public IControllable selectedControllable; 
    public PlayerController body;
    public TripodController tripod;

    public void Start()
    {
        body = FindAnyObjectByType<PlayerController>();
        tripod = FindAnyObjectByType<TripodController>();

        selectedControllable = body;
    }

    private void OnPrimaryClick(InputValue _inputValue)
    {
        if (inMenu == true)
        {
            InputEvents.onLeftClick?.Invoke();
            return;
        }

        selectedControllable?.PrimaryClick(_inputValue.isPressed);
    }

    private void OnSecondaryClick()
    {
        if (inMenu == true)
        {
            //currently nothing here 
            return;
        }

        selectedControllable?.SecondaryClick();
    }

    private void OnMove(InputValue _inputValue)
    {
        if (inMenu == true) return;

        selectedControllable?.Move(_inputValue.Get<Vector2>());
    }

    private void OnSprint(InputValue _inputValue)
    {
        if (inMenu == true) return;

        selectedControllable?.Sprint(_inputValue.isPressed);
    }

    private void OnJump()
    {
        selectedControllable?.Jump();
    }

    private void OnLook(InputValue _inputValue)
    {
        if (inMenu == true) return;

        selectedControllable?.Look(_inputValue.Get<Vector2>());
    }

    private void OnRotate(InputValue _inputValue)
    {
        if (inMenu == true) return;

        selectedControllable?.Rotate(_inputValue.isPressed);
    }

    private void OnTogglePhotobook()
    {
        if (controlState != PlayerControl.Body) return;

        UIManager.Instance.OpenUIMenu(UIMenu.Photobook);
    }

    private void OnToggleToolInventory()
    {
        if (controlState != PlayerControl.Body) return;

        UIManager.Instance.OpenUIMenu(UIMenu.ToolMenu);
    }

    private void OnToggleItemInventory()
    {
        if (controlState != PlayerControl.Body) return;

        UIManager.Instance.OpenUIMenu(UIMenu.ItemMenu);
    }

    private void OnToggleKeyInventory()
    {
        if (controlState != PlayerControl.Body) return;

        UIManager.Instance.OpenUIMenu(UIMenu.KeyMenu);
    }

    private void OnSwitchPlayerControl()
    {
        if (tripod == null) return;
        if (tripod.gameObject.activeSelf == false) return;

        if (controlState == PlayerControl.Body) SwitchControl(PlayerControl.Tripod);
        else if (controlState == PlayerControl.Tripod) SwitchControl(PlayerControl.Body);
    }

    public void PickedUpItem(MonoBehaviour _item)
    {
        body.PickUpItem(_item);
    }

    public void GetAndHoldItem(ItemData _item)
    {
        GameObject newObject = Instantiate(_item.itemObject);
        PickedUpItem(newObject.GetComponent<MonoBehaviour>());
    }

    public void SwitchControl(PlayerControl control)
    {
        switch (control)
        {
            case PlayerControl.Body:
                controlState = PlayerControl.Body;
                selectedControllable = body;
                InputEvents.onSwitchPlayerControl?.Invoke(PlayerControl.Body);
                break;
            case PlayerControl.Tripod:
                controlState = PlayerControl.Tripod;
                selectedControllable = tripod;
                InputEvents.onSwitchPlayerControl?.Invoke(PlayerControl.Tripod);
                break;
            default:
                Debug.LogError($"WARNING!!! PlayerManager!!! Function: [SwitchCameras()] has unrecognised controlState - {control}");
                break;
        }
    }
}
