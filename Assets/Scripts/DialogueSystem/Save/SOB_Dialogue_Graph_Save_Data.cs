using System.Collections.Generic;
using UnityEngine;

// Code taken from YouTuber: "Indie Wafflus" series called "Dialogue System (Node Based)"
// https://www.youtube.com/playlist?list=PL0yxB6cCkoWK38XT4stSztcLueJ_kTx5f
// Code taken from video(s): 26

namespace DS.Data.Save
{
    public class DialogueGraphSaveData : ScriptableObject
    {
        [field: SerializeField] public string FileName {  get; set; }
        [field: SerializeField] public List<DialogueGroupSaveData> Groups { get; set; }
        [field: SerializeField] public List<DialogueNodeSaveData> Nodes {  get; set; }
        [field: SerializeField] public List<string> OldGroupNames { get; set; }
        [field: SerializeField] public List<string> OldUngroupedNodeNames { get; set; }
        [field: SerializeField] public SerializableDictionary<string, List<string>> OldGroupedNodeNames { get; set; }

        public void Initialize(string fileName)
        {
            FileName = fileName;

            Groups = new List<DialogueGroupSaveData>();
            Nodes = new List<DialogueNodeSaveData>();
        }
        

    }
}

