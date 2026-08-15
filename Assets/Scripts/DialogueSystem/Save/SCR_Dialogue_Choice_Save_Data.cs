using System;
using UnityEngine;

// Code taken from YouTuber: "Indie Wafflus" series called "Dialogue System (Node Based)"
// https://www.youtube.com/playlist?list=PL0yxB6cCkoWK38XT4stSztcLueJ_kTx5f
// Code taken from video(s): 26

namespace DS.Data.Save
{
    [Serializable]
    public class DialogueChoiceSaveData
    {
        [field: SerializeField] public string Text {  get; set; }
        [field: SerializeField] public string NodeID { get; set; }   
    }
}
