using UnityEngine;
using System.Collections.Generic;

// Code taken from YouTuber: "Indie Wafflus" series called "Dialogue System (Node Based)"
// https://www.youtube.com/playlist?list=PL0yxB6cCkoWK38XT4stSztcLueJ_kTx5f
// Code taken from video(s): 32

namespace DS
{
    using DS.Elements;
    using NUnit.Framework;
    using ScriptableObjects;
    
    public class Dialogue : MonoBehaviour
    {
        /* Dialogue Scriptable Objects */
        [SerializeField] private DialogueContainerObject dialogueContainer;
        [SerializeField] private DialogueGroupObject dialogueGroup;
        [SerializeField] private DialogueNodeObject dialogueNode;

        /* Filter */
        [SerializeField] private bool groupedDialogues;
        [SerializeField] private bool startingDialoguesOnly;

        /* Indexes */
        [SerializeField] private int selectedGroupIndex;
        [SerializeField] private int selectedNodeIndex;

        public DialogueNodeObject GetStartingDialogue()
        {
            return dialogueNode;
        }
    }
}
