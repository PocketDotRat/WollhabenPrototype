using DS.ScriptableObjects;
using System;
using System.Collections;
using TMPro;
using UnityEditor.Rendering;
using UnityEngine;

public class DialogueWindow : MonoBehaviour
{
    [Header("Dialogue Nodes")]
    [SerializeField] private DialogueNodeObject startingDialogue;
    [SerializeField] private DialogueNodeObject currentDialogue;

    [Header("Text Properties")]
    [SerializeField] private TextMeshProUGUI nameLabel;
    [SerializeField] private TextMeshProUGUI dialogueLabel;
    [SerializeField] private float textSpeed = 0.1f;

    [Header("Display")]
    [SerializeField] private GameObject graphics;
    [SerializeField] private bool isDialogueFinished;

    private void OnEnable()
    {
        InputEvents.onLeftClick += ProgressDialogue;
    }

    private void OnDisable()
    {
        InputEvents.onLeftClick -= ProgressDialogue;
    }

    public void ToggleDisplay(bool _active)
    {
        graphics.SetActive(_active);
    }

    public void StartDialogue(DialogueNodeObject _startingDialogue)
    {
        startingDialogue = _startingDialogue;
        currentDialogue = _startingDialogue;

        StartCoroutine(TypeDialogue());
    }

    private void ProgressDialogue()
    {
        if (graphics.activeSelf == false) return;

        if (isDialogueFinished == false)
        {
            StopAllCoroutines();
            dialogueLabel.text = currentDialogue.Text;
            isDialogueFinished = true;
        }
        else
        {
            if (currentDialogue.Choices.Count == 1)
            {
                currentDialogue = currentDialogue.Choices[0].NextDialogue;

                if (currentDialogue == null) UIManager.Instance.OpenUIMenu(UIMenu.None);
                else StartCoroutine(TypeDialogue());
            }
        }
    }

    IEnumerator TypeDialogue()
    {
        // Empties the respective text fields
        nameLabel.text = string.Empty;
        dialogueLabel.text = string.Empty;
        isDialogueFinished = false;

        // Displays the name of the speaking character
        nameLabel.text = currentDialogue.DialogueName;

        // Displays the dialogue text character by character
        foreach (char c in currentDialogue.Text.ToCharArray())
        {
            dialogueLabel.text += c;
            yield return new WaitForSeconds(textSpeed);
        }

        isDialogueFinished = true; 
    }
}
