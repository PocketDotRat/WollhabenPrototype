using System.Collections.Generic;
using UnityEngine;

// Code taken from YouTuber: "Indie Wafflus" series called "Dialogue System (Node Based)"
// https://www.youtube.com/playlist?list=PL0yxB6cCkoWK38XT4stSztcLueJ_kTx5f
// Code taken from video(s): 27, 32

namespace DS.ScriptableObjects
{
    public class DialogueContainerObject : ScriptableObject
    {
        [field: SerializeField] public string FileName { get; set; }
        [field: SerializeField] public SerializableDictionary<DialogueGroupObject, List<DialogueNodeObject>> DialogueGroups { get; set; }
        [field: SerializeField] public List<DialogueNodeObject> UngroupedDialogue { get; set; }

        public void Initalize(string fileName)
        {
            FileName = fileName;
            DialogueGroups = new SerializableDictionary<DialogueGroupObject, List<DialogueNodeObject>>();
            UngroupedDialogue = new List<DialogueNodeObject>();
        }

        public List<string> GetDialogueGroupNames()
        {
            List<string> dialogueGroupNames = new List<string>();

            foreach (DialogueGroupObject dialogueGroup in DialogueGroups.Keys)
            {
                dialogueGroupNames.Add(dialogueGroup.GroupName);
            }

            return dialogueGroupNames;
        } 

        public List<string> GetGroupedDialogueNodeNames(DialogueGroupObject dialogueGroup, bool startingDialoguesOnly)
        {
            List<DialogueNodeObject> groupedDialogues = DialogueGroups[dialogueGroup];

            List<string> groupedDialogueNames = new List<string>();

            foreach (DialogueNodeObject groupedNode in groupedDialogues)
            {
                if (startingDialoguesOnly && !groupedNode.IsStartingDialogue) continue;

                groupedDialogueNames.Add(groupedNode.DialogueName);
            }

            return groupedDialogueNames;
        }

        public List<string> GetUngroupedDialogueNodeNames(bool startingDialoguesOnly)
        {
            List<string> ungroupedDialoguesNames = new List<string>();

            foreach (DialogueNodeObject ungroupedNode in UngroupedDialogue)
            {
                if (startingDialoguesOnly && !ungroupedNode.IsStartingDialogue) continue;

                ungroupedDialoguesNames.Add(ungroupedNode.DialogueName);
            }

            return ungroupedDialoguesNames;
        }
    }
}

