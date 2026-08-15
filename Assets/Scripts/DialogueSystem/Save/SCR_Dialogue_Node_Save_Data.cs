using DS.Enumerations;
using System;
using System.Collections.Generic;
using UnityEngine;

// Code taken from YouTuber: "Indie Wafflus" series called "Dialogue System (Node Based)"
// https://www.youtube.com/playlist?list=PL0yxB6cCkoWK38XT4stSztcLueJ_kTx5f
// Code taken from video(s): 26

namespace DS.Data.Save
{

    [Serializable]
    public class DialogueNodeSaveData
    {
        [field: SerializeField] public string ID {  get; set; }
        [field: SerializeField] public string Name { get; set; }
        [field: SerializeField] public string Text { get; set; }
        [field: SerializeField] public List<DialogueChoiceSaveData> Choices { get; set; }
        [field: SerializeField] public string GroupID { get; set; }
        [field: SerializeField] public DialogueType DType { get; set; }
        [field: SerializeField] public Vector2 Position { get; set; }        
    }
}
