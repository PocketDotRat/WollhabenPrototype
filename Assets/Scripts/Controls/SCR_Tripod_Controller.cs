using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class TripodController : MonoBehaviour, IInteractable, IControllable
{
    [Header("IInteractable")]
    [field: SerializeField] public string Name { get; set; }
    [field: SerializeField] public bool canPickUp { get; set; }
    [SerializeField] ToolData toolData;

    [Header("Components")]
    [SerializeField] GameObject tripodCam;
    [SerializeField] Transform headSwivel;
    [SerializeField] Transform neckSwivel;

    [Header("Control Values")]
    [SerializeField] float xSpeed;
    [SerializeField] float ySpeed;

    private Vector2 lookInput;
    private float xRotation;
    private float yRotation;

    private int photoNum = 1;

    // Update is called once per frame
    void Update()
    {
        if (tripodCam.activeSelf == false) return;

        if (lookInput != Vector2.zero)
        {
            float mouseX = lookInput.x * xSpeed * Time.deltaTime;
            float mouseY = lookInput.y * ySpeed * Time.deltaTime;

            xRotation += mouseY;
            xRotation = Mathf.Clamp(xRotation, -35f, 25f);
            headSwivel.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

            yRotation += mouseX;
            neckSwivel.localRotation = Quaternion.Euler(0f, yRotation, 0f);
        }
    }

    public void PrimaryClick(bool _isHeld)
    {
        TakePhoto();
    }

    public void SecondaryClick()
    {
        Debug.Log("Camera has no response to [SecondaryClick()] Function");
    }

    public void Move(Vector2 _input)
    {
        Debug.Log("TripodController has no activity in [Move()] Function");
    }

    public void Sprint(bool isSprinting)
    {
        Debug.Log("Camera has no activity in [Sprint()] Function");
    }

    public void Jump()
    {
        Debug.Log("Camera has no activity in [Jump()] Function");
    }

    public void Look(Vector2 _input)
    {
        lookInput = _input;
    }

    public void Rotate(bool isHeld)
    {
        Debug.Log("Camera has no activity in [Rotate()] Function");
    }

    public void Interact(bool _isHeld)
    {
        Inventory.onAddToInventory?.Invoke(toolData);
        gameObject.SetActive(false);
    }

    public void PickUp()
    {
        Debug.Log("Camera has no activity in [PickUp()] Function");
    }

    private void TakePhoto()
    {
        if (tripodCam.activeSelf == false) return;

        string photoName = $"Photo - {photoNum}" + ".png";
        ScreenCapture.CaptureScreenshot(photoName);
        StartCoroutine(SavePhoto(photoName));

        photoNum++;
    }

    private IEnumerator SavePhoto(string _photoName)
    {
        yield return new WaitForEndOfFrame();
        PhotoManager.Instance.ConvertPhoto(ScreenCapture.CaptureScreenshotAsTexture(), _photoName);
    }
}
