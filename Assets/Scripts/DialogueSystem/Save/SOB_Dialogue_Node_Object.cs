using DS.Data;
using DS.Enumerations;
using System.Collections.Generic;
using UnityEngine;

namespace DS.ScriptableObjects
{
    public class DialogueNodeObject : ScriptableObject
    {
        [field: SerializeField] public string DialogueName {  get; set; }
        [field: SerializeField][field: TextArea] public string Text { get; set; }
        [field: SerializeField] public List<DialogueChoiceData> Choices { get; set; }
        [field: SerializeField] public DialogueType DialType { get; set; }
        [field: SerializeField] public bool IsStartingDialogue { get; set; }

        public void Initialize(string dialogueName, string text, List<DialogueChoiceData> choices, DialogueType dialogueType, bool isStartingDialogue)
        {
            DialogueName = dialogueName;
            Text = text;
            Choices = choices;
            dialogueType = DialType;
            IsStartingDialogue = isStartingDialogue;
        }
    }
}
