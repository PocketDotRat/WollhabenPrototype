using DS;
using UnityEngine;

[RequireComponent(typeof(Dialogue))]
public class Character : MonoBehaviour, IInteractable
{
    [Header("IInteractable")]
    [field: SerializeField] public string Name { get; set; }

    private Dialogue dialogueScript;

    private void Start()
    {
        dialogueScript = GetComponent<Dialogue>();
    }

    public void Interact(bool _isHeld = false)
    {
        UIManager.Instance.OpenAndStartDialogueWindow(dialogueScript.GetStartingDialogue());

    }
}
