using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] GameObject playerCamera;
    [SerializeField] GameObject tripodCamera;

    private void OnEnable()
    {
        InputEvents.onSwitchPlayerControl += SwitchCameras;
    }

    private void OnDisable()
    {
        InputEvents.onSwitchPlayerControl -= SwitchCameras;
    }

    private void SwitchCameras(PlayerControl control)
    {
        UIManager.Instance.UseDefaultUI();
        playerCamera.SetActive(false);
        tripodCamera.SetActive(false);

        switch (control)
        {
            case PlayerControl.Body:
                playerCamera.SetActive(true);
                UIManager.Instance.ToggleCameraOverlay(false);
                break;
            case PlayerControl.Tripod:
                tripodCamera.SetActive(true);
                UIManager.Instance.ToggleCameraOverlay(true);
                break;
            default:
                Debug.LogError($"WARNING!!! CameraManager!!! Function: [SwitchCameras()] has unrecognised controlState - {PlayerManager.Instance.controlState}");
                break;
        }
    }
}
