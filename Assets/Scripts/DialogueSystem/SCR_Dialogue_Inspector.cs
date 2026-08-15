using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

// Code taken from YouTuber: "Indie Wafflus" series called "Dialogue System (Node Based)"
// https://www.youtube.com/playlist?list=PL0yxB6cCkoWK38XT4stSztcLueJ_kTx5f
// Code taken from video(s): 32

namespace DS.Inspector
{
    using CustomEditorExtensions;
    using DS.Utilities;
    using ScriptableObjects;
    using System;

    [CustomEditor(typeof(Dialogue))]
    public class DialogueInspector : Editor
    {
        /* Dialogue Scriptable Objects */
        private SerializedProperty dialogueContainerProperty;
        private SerializedProperty dialogueGroupProperty;
        private SerializedProperty dialogueNodeProperty;

        /* Filter */
        private SerializedProperty groupedDialoguesProperty;
        private SerializedProperty startingDialoguesOnlyProperty;

        /* Indexes */
        private SerializedProperty selectedGroupIndexProperty;
        private SerializedProperty selectedNodeIndexProperty;

        private void OnEnable()
        {
            dialogueContainerProperty = serializedObject.FindProperty("dialogueContainer");
            dialogueGroupProperty = serializedObject.FindProperty("dialogueGroup");
            dialogueNodeProperty = serializedObject.FindProperty("dialogueNode");

            groupedDialoguesProperty = serializedObject.FindProperty("groupedDialogues");
            startingDialoguesOnlyProperty = serializedObject.FindProperty("startingDialoguesOnly");

            selectedGroupIndexProperty = serializedObject.FindProperty("selectedGroupIndex");
            selectedNodeIndexProperty = serializedObject.FindProperty("selectedNodeIndex");
        }

        public override void OnInspectorGUI() 
        {
            serializedObject.Update();

            DrawDialogueContainerArea();

            DialogueContainerObject dialogueContainer = (DialogueContainerObject) dialogueContainerProperty.objectReferenceValue;

            if (dialogueContainer == null)
            {
                StopDrawing("Select a Dialogue Container to see the rest of the inspector");

                return;
            }

            DrawFiltersArea();

            bool currentStartingDialoguesOnlyFilter = startingDialoguesOnlyProperty.boolValue;

            List<string> dialogueNames = new List<string>();

            string dialogueFolderPath = $"Assets/Scripts/Resources/SaveData/DialogueEditor/{dialogueContainer.FileName}Folder";

            string dialogueInfoMessage;

            if (groupedDialoguesProperty.boolValue) 
            {
                List<string> dialogueGroupNames = dialogueContainer.GetDialogueGroupNames();

                if (dialogueGroupNames.Count == 0)
                {
                    StopDrawing("There are no Dialogue Groups in this Dialogue Container");

                    return;
                }

                DrawDialogueGroupArea(dialogueContainer, dialogueGroupNames);

                DialogueGroupObject dialogueGroup = (DialogueGroupObject) dialogueGroupProperty.objectReferenceValue;

                dialogueNames = dialogueContainer.GetGroupedDialogueNodeNames(dialogueGroup, currentStartingDialoguesOnlyFilter);

                dialogueFolderPath += $"/Groups/{dialogueGroup.GroupName}/Dialogues";

                dialogueInfoMessage = "There are no" + (currentStartingDialoguesOnlyFilter ? " Starting" : "") + "Dialogues in this Dialogue Group.";
            }
            else
            {
                dialogueNames = dialogueContainer.GetUngroupedDialogueNodeNames(currentStartingDialoguesOnlyFilter);

                dialogueFolderPath += "/Dialogues";

                dialogueInfoMessage = "There are no" + (currentStartingDialoguesOnlyFilter ? " Starting" : "") + "Ungrouped Dialogues in this Dialogue Container.";
            }

            if (dialogueNames.Count == 0)
            {
                StopDrawing(dialogueInfoMessage);

                return;
            }

            DrawDialogueNodeArea(dialogueNames, dialogueFolderPath);

            serializedObject.ApplyModifiedProperties();
        }

        #region Draw Methods
        private void DrawDialogueContainerArea()
        {
            CustomEditorExtensions.DrawHeader("Dialogue Container");

            EditorGUILayout.PropertyField(dialogueContainerProperty);

            CustomEditorExtensions.DrawSpace();
        }

        private void DrawFiltersArea()
        {
            CustomEditorExtensions.DrawHeader("Filters");

            EditorGUILayout.PropertyField(groupedDialoguesProperty);
            EditorGUILayout.PropertyField(startingDialoguesOnlyProperty);

            CustomEditorExtensions.DrawSpace();
        }

        private void DrawDialogueGroupArea(DialogueContainerObject dialogueContainer, List<string> dialogueGroupNames)
        {
            CustomEditorExtensions.DrawHeader("Dialogue Group");

            int oldSelectedGroupIndex = selectedGroupIndexProperty.intValue;

            DialogueGroupObject oldDialogueGroup = (DialogueGroupObject) dialogueGroupProperty.objectReferenceValue;
            
            // Prevents errors if dialogueContainer changes
            bool isOldDialogueGroupNull = oldDialogueGroup == null;
            string oldDialogueGroupName = isOldDialogueGroupNull ? "" : oldDialogueGroup.GroupName;
            UpdateIndexOnNamesListUpdate(dialogueGroupNames, selectedGroupIndexProperty, oldSelectedGroupIndex, oldDialogueGroupName, isOldDialogueGroupNull);

            selectedGroupIndexProperty.intValue = EditorGUILayout.Popup("Dialogue Group", selectedGroupIndexProperty.intValue, dialogueGroupNames.ToArray());

            string selectedDialogueGroupName = dialogueGroupNames[selectedGroupIndexProperty.intValue];

            DialogueGroupObject selectedDialogueGroup = DialogueSaveLoadSystem.LoadAsset<DialogueGroupObject>
                ($"Assets/Scripts/Resources/SaveData/DialogueEditor/{dialogueContainer.FileName}Folder/Groups/{selectedDialogueGroupName}",
                 selectedDialogueGroupName);

            dialogueGroupProperty.objectReferenceValue = selectedDialogueGroup;

            CustomEditorExtensions.DrawDisabledFields(() => EditorGUILayout.PropertyField(dialogueGroupProperty));

            CustomEditorExtensions.DrawSpace();
        }

        private void DrawDialogueNodeArea(List<string> dialogueNames, string dialogueFolderPath)
        {
            CustomEditorExtensions.DrawHeader("Dialogue Node");

            int oldSelectedNodeIndex = selectedNodeIndexProperty.intValue;

            DialogueNodeObject oldNode = (DialogueNodeObject) dialogueNodeProperty.objectReferenceValue;

            // Prevents errors if dialogueContainer changes
            bool isOldDialogueNodeNull = oldNode == null;
            string oldDialogueNodeName = isOldDialogueNodeNull ? "" : oldNode.DialogueName;
            UpdateIndexOnNamesListUpdate(dialogueNames, selectedNodeIndexProperty, oldSelectedNodeIndex, oldDialogueNodeName, isOldDialogueNodeNull);

            selectedNodeIndexProperty.intValue = EditorGUILayout.Popup("Dialogue Node", selectedNodeIndexProperty.intValue, dialogueNames.ToArray());

            string selectedNodeName = dialogueNames[selectedNodeIndexProperty.intValue];

            DialogueNodeObject selectedNode = DialogueSaveLoadSystem.LoadAsset<DialogueNodeObject>(dialogueFolderPath, selectedNodeName);

            dialogueNodeProperty.objectReferenceValue = selectedNode;

            CustomEditorExtensions.DrawDisabledFields(() => EditorGUILayout.PropertyField(dialogueNodeProperty));
        }

        private void StopDrawing(string warningMessage, MessageType messageType = MessageType.Info)
        {
            EditorGUILayout.HelpBox(warningMessage, messageType);

            CustomEditorExtensions.DrawSpace();

            EditorGUILayout.HelpBox("You need to select a Dialogue for this component to work properly at Runtime!", MessageType.Warning);

            serializedObject.ApplyModifiedProperties();
        }
        #endregion

        #region Index Methods
        // Prevents errors when groups are modified on currently loaded dialogue container object, was possible to load objects that no longer existed
        private void UpdateIndexOnNamesListUpdate(List<string> optionsNames, SerializedProperty indexProperty, int oldSelectedPropertyIndex, string oldPropertyName, bool isOldPropertyNull)
        {
            if (isOldPropertyNull)
            {
                indexProperty.intValue = 0;

                return;
            }

            bool oldIndexIsOutOfBoundsOfNamesListCount = oldSelectedPropertyIndex > optionsNames.Count - 1;
            bool oldNameIsDifferentThanSelectedName = oldIndexIsOutOfBoundsOfNamesListCount || oldPropertyName != optionsNames[oldSelectedPropertyIndex];
       
            if (oldNameIsDifferentThanSelectedName)
            {
                if (optionsNames.Contains(oldPropertyName))
                {
                    indexProperty.intValue = optionsNames.IndexOf(oldPropertyName);
                }
                else
                {
                    indexProperty.intValue = 0;
                }
            }
        }
        #endregion
    }
}

