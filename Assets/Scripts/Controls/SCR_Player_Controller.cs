using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour, IControllable 
{
    [Header("General Properties")]
    [SerializeField] GameObject playerCam;
    [SerializeField] CharacterController controller;
    [SerializeField] GroundChecker groundChecker;
    [SerializeField] Transform cameraTransform;
    [SerializeField] Transform playerTransform;

    [Header("Movement Properties")]
    [SerializeField] float gravity = -0.3f;
    [SerializeField] float walkSpeed = 4f;
    [SerializeField] float sprintSpeed = 8f;
    [SerializeField] float jumpPower = 6f;
    [SerializeField] float maxJumpVelocity = 1f;
    [SerializeField] float speed = 4;

    [Header("Camera Properties")]
    [SerializeField] float mouseSensitivity = 100f;
    [SerializeField] float xRotation = 0f;

    [Header("Item Holder Properties")]
    [SerializeField] ItemHolder itemHolder;
    [SerializeField] float throwPower = 500f;

    [Header("Interaction Properties")]
    [SerializeField] float interactionRange = 2f;
    [SerializeField] LayerMask interactableMask;

    private IInteractable selectedInteractable;
    private Vector2 moveInput;
    private Vector2 lookInput;
    private Vector3 gravVelocity;
    private Vector3 jumpVelocity;
    private bool attemptingJump = false;
    private bool finishedJump = false;
    private bool canRotateItem = false;

    void Update()
    {
        if (itemHolder.isHolding()) return;
        else DetectInteractable();
    }

    private void FixedUpdate()
    {
        Vector3 move = Vector3.zero;

        // Checks if there has been an  move input 
        if (moveInput != Vector2.zero)
        {
            // Get movement input
            move += transform.right * moveInput.x + transform.forward * moveInput.y;
        }

        // Checks if the player is attempting to jump
        if (attemptingJump == true)
        {
            jumpVelocity.y += jumpPower * Time.deltaTime;
            move += jumpVelocity;

            if (jumpVelocity.y > maxJumpVelocity)
            {
                attemptingJump = false;
                finishedJump = true;
            }
        }
        else if (finishedJump == true)
        {
            jumpVelocity.y -= jumpPower * Time.deltaTime;
            move += jumpVelocity;

            if (jumpVelocity.y < 0f)
            {
                finishedJump = false;
                jumpVelocity.y = 0f;
            }
        }
        else if (groundChecker.isGrounded() == false)
        {
            gravVelocity.y += gravity * Time.deltaTime;
            controller.Move(gravVelocity);
        }
        else
        {
            gravVelocity.y = 0f;
        }

        //Debug.Log($"jumpVelocity: {jumpVelocity} || gravVelocity: {gravVelocity}");
        //Debug.Log($"isGrounded: {groundChecker.isGrounded()} || attemptingJump: {attemptingJump} || finishedJump: {finishedJump}");

        controller.Move(move * speed * Time.deltaTime);

        // Checks if there has been an  move input 
        if (lookInput != Vector2.zero)
        {
            // Get camera Input 
            float mouseX = lookInput.x * mouseSensitivity * Time.deltaTime;
            float mouseY = lookInput.y * mouseSensitivity * Time.deltaTime;

            if (canRotateItem == true)
            {
                itemHolder.RotateObject(mouseX, mouseY);
            }
            else
            {
                // Rotates playerBody with Camera
                xRotation -= mouseY;
                xRotation = Mathf.Clamp(xRotation, -90f, 90f);
                cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
                playerTransform.Rotate(Vector3.up * mouseX);

            }
        }
    }

    public void PrimaryClick(bool _isHeld)
    {
        if (itemHolder.isHolding() && _isHeld == true) itemHolder.ThrowItem(throwPower); 
        else if (itemHolder.isHolding()) itemHolder.DropItem();
        else selectedInteractable?.Interact(_isHeld);
    }

    public void SecondaryClick()
    {
        Debug.Log("Camera has no response to [SecondaryClick()] Function");
    }

    public void Move(Vector2 input)
    {
        moveInput = input;
    }

    public void Sprint(bool isSprinting)
    {
        if (isSprinting) speed = sprintSpeed;
        else speed = walkSpeed;
    }

    public void Jump()
    {
        if (groundChecker.isGrounded() == false) return;

        attemptingJump = true;
        finishedJump = false;
    }

    public void Look(Vector2 input)
    {
        lookInput = input;
    }

    public void PickUpItem(MonoBehaviour _item)
    {
        itemHolder.StartHoldingItem(_item);
        UIManager.Instance.HideInteractablePrompt();
    }

    public void Rotate(bool _isHeld)
    {
        if (itemHolder.isHolding() == false) canRotateItem = false;
        else canRotateItem = _isHeld;

        //Debug.Log($"canRotateItem: {canRotateItem}");
    }

    private void DetectInteractable()
    {
        RaycastHit hit;
        if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out hit, interactionRange, interactableMask))
        {
            selectedInteractable = hit.collider.GetComponent<IInteractable>();

            if (selectedInteractable != null) 
            {
                UIManager.Instance.DisplayInteractablePrompt(selectedInteractable);
            }
            else
            {
                UIManager.Instance.HideInteractablePrompt();
            }
        }
        else
        {
            selectedInteractable = null;
            UIManager.Instance.HideInteractablePrompt();
        }
    }
}
