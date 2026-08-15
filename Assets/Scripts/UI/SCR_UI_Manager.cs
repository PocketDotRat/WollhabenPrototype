using DS.ScriptableObjects;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public enum UIMenu { None, Photobook, ItemMenu, ToolMenu, KeyMenu, DialogueWindow }

public class UIManager : GenericSingleton<UIManager>
{
    [Header("UI Graphics")]
    [SerializeField] private UIMenu currentMenu;
    [SerializeField] private GameObject cameraOverlay;
    [SerializeField] private TextMeshProUGUI interactableLabel;

    [Header("UI Scripts")]
    [SerializeField] Photobook photobook;
    [SerializeField] ToolInventory toolInventory;
    [SerializeField] ItemInventory itemInventory;
    [SerializeField] KeyInventory keyInventory;
    [SerializeField] DialogueWindow dialogueWindow;

    public void Start()
    {
        photobook = FindAnyObjectByType<Photobook>();
        toolInventory = FindAnyObjectByType<ToolInventory>();
        itemInventory = FindAnyObjectByType<ItemInventory>();
        keyInventory = FindAnyObjectByType<KeyInventory>();
        dialogueWindow = FindAnyObjectByType<DialogueWindow>();

        UseDefaultUI();
    }

    private void OnEnable()
    {
        InputEvents.onSwitchPlayerControl += ControlSwitch;
    }

    private void OnDisable()
    {
        InputEvents.onSwitchPlayerControl -= ControlSwitch;
    }

    public void UseDefaultUI()
    {
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        PlayerManager.Instance.inMenu = false;
        dialogueWindow.ToggleDisplay(false);
        photobook.HideGraphics();
        toolInventory.HideGraphics();
        itemInventory.HideGraphics();
        keyInventory.HideGraphics();

        ToggleCameraOverlay(false);
        HideInteractablePrompt();
    }

    private void ControlSwitch(PlayerControl control)
    {
        HideInteractablePrompt();
    }

    public void OpenUIMenu(UIMenu _menuType)
    {
        UseDefaultUI();

        if (_menuType == currentMenu) currentMenu = UIMenu.None;
        else currentMenu = _menuType;

        if (currentMenu == UIMenu.None) PlayerManager.Instance.inMenu = false;
        else PlayerManager.Instance.inMenu = true;

        switch (currentMenu)
            {
                case UIMenu.None:
                    UseDefaultUI();
                    break;
                case UIMenu.Photobook:
                    photobook.DisplayGraphics();
                    UnityEngine.Cursor.lockState = CursorLockMode.Confined;
                    break;
                case UIMenu.ItemMenu:
                    itemInventory.DisplayGraphics();
                    UnityEngine.Cursor.lockState = CursorLockMode.Confined;
                    break;
                case UIMenu.ToolMenu:
                    toolInventory.DisplayGraphics();
                    UnityEngine.Cursor.lockState = CursorLockMode.Confined;
                    break;
                case UIMenu.KeyMenu:
                    keyInventory.DisplayGraphics();
                    UnityEngine.Cursor.lockState = CursorLockMode.Confined;
                    break;
                case UIMenu.DialogueWindow:
                    Debug.Log($"The OpenUIMenu function case, UI.DialogueWindow is empty.");
                    break;
                default:
                    Debug.LogError($"Unrecognized UIMenu in UIManager: {currentMenu}");
                    break;
            }
    }

    public void OpenAndStartDialogueWindow(DialogueNodeObject _startingDialogue)
    {
        OpenUIMenu(UIMenu.DialogueWindow);
        dialogueWindow.ToggleDisplay(true);
        dialogueWindow.StartDialogue(_startingDialogue);
    }

    public void ToggleCameraOverlay(bool showOverlay)
    {
        cameraOverlay.SetActive(showOverlay);
    }

    public void DisplayInteractablePrompt(IInteractable interactable)
    {
        if (currentMenu != UIMenu.None) return;

        interactableLabel.enabled = true;
        interactableLabel.text = $"{interactable.Name}\nPress 'Left Click' to Interact";
    }

    public void HideInteractablePrompt()
    {
        interactableLabel.enabled = false;
    }
}
