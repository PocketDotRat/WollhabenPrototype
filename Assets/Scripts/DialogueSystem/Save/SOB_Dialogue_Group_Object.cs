using UnityEngine;

namespace DS.ScriptableObjects
{
    public class DialogueGroupObject : ScriptableObject
    {
        [field: SerializeField] public string GroupName {  get; set; }

        public void Initialize(string groupName)
        {
            GroupName = groupName;
        }
    }
}