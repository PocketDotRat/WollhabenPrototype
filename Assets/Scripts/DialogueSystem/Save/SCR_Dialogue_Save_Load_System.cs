using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

// Code taken from YouTuber: "Indie Wafflus" series called "Dialogue System (Node Based)"
// https://www.youtube.com/playlist?list=PL0yxB6cCkoWK38XT4stSztcLueJ_kTx5f
// Code taken from video(s): 28, 29, 30

namespace DS.Utilities
{
    using CustomEditorExtensions;
    using Data.Save;
    using DS.Data;
    using DS.ScriptableObjects;
    using Elements;
    using Windows;

    public static class DialogueSaveLoadSystem
    {
        public static DialogueGraphView graphView;

        private static string graphFileName;
        private static string graphFolderName;
        private static string containerFolderPath;

        private static List<DialogueGroup> groups;
        private static List<DialogueNode> nodes;

        private static Dictionary<string, DialogueGroupObject> createdDialogueGroups;
        private static Dictionary<string, DialogueNodeObject> createdDialogues;

        private static Dictionary<string, DialogueGroup> loadedGroups;
        private static Dictionary<string, DialogueNode> loadedNodes;

        public static void Initialize(DialogueGraphView dialogueGraphView,string graphName)
        {
            graphView = dialogueGraphView;
            graphFileName = graphName;
            graphFolderName = $"{graphFileName}Folder";
            containerFolderPath = $"Assets/Scripts/Resources/SaveData/DialogueEditor/{graphFolderName}";

            groups = new List<DialogueGroup>();
            nodes = new List<DialogueNode>();

            createdDialogueGroups = new Dictionary<string, DialogueGroupObject>();
            createdDialogues = new Dictionary<string, DialogueNodeObject>();

            loadedGroups = new Dictionary<string, DialogueGroup>();
            loadedNodes = new Dictionary<string, DialogueNode>();
        }

        #region Save Methods 
        public static void Save()
        {
            CreateStaticFolders();

            GetElementsFromGraphView();

            DialogueGraphSaveData graphSaveData = CreateAsset<DialogueGraphSaveData>("Assets/Scripts/Resources/SaveData/DialogueEditor/Graphs", $"{graphFileName}Graph");

            graphSaveData.Initialize(graphFileName);

            DialogueContainerObject dialogueContainer = CreateAsset<DialogueContainerObject>(containerFolderPath, graphFileName);

            dialogueContainer.Initalize(graphFileName);

            SaveGroups(graphSaveData, dialogueContainer);
            SaveNodes(graphSaveData, dialogueContainer);

            SaveAsset(graphSaveData);
            SaveAsset(dialogueContainer);
        }
        #endregion

        #region Load Methods 
        public static void Load()
        {
            DialogueGraphSaveData graphData = LoadAsset<DialogueGraphSaveData>("Assets/Scripts/Resources/SaveData/DialogueEditor/Graphs", $"{graphFileName}"); 

            if (graphData == null)
            {
                EditorUtility.DisplayDialog(
                    "Couldn't load the file!",
                    "The file at the following path could not be found:\n\n" +
                    $"Assets/Scripts/Resources/SaveData/DialogueEditor/Graphs/{graphFileName}Graph\n\n" +
                    "Make sure you chose the right file and it's placed at the folder path mentioned above.",
                    "Dumbass..."
                );

                return;
            }

            DialogueWindowEditor.UpdateFileName(graphData.FileName);

            LoadGroups(graphData.Groups);
            LoadNodes(graphData.Nodes);
            LoadNodeConnections();
        }

        private static void LoadGroups(List<DialogueGroupSaveData> groups)
        {
            foreach (DialogueGroupSaveData groupData in groups)
            {
                DialogueGroup group = graphView.CreateGroup(groupData.Name, groupData.Position);

                group.ID = groupData.ID;

                loadedGroups.Add(group.ID, group);
            }
        }

        private static void LoadNodes(List<DialogueNodeSaveData> nodes)
        {
            foreach (DialogueNodeSaveData nodeData in nodes)
            {
                List<DialogueChoiceSaveData> choices = CloneNodeChoices(nodeData.Choices);
                DialogueNode node = graphView.CreateDialogueNode(nodeData.Name, nodeData.DType, nodeData.Position, false);

                node.ID = nodeData.ID;
                node.Choices = choices;
                node.DialogueText = nodeData.Text;

                node.Draw();

                graphView.AddElement(node);

                loadedNodes.Add(node.ID, node);

                if (string.IsNullOrEmpty(nodeData.GroupID))
                {
                    continue;
                }

                DialogueGroup group = loadedGroups[nodeData.GroupID];

                node.ParentGroup = group;

                group.AddElement(node);
            }
        }

        private static void LoadNodeConnections()
        {
            foreach (KeyValuePair<string, DialogueNode> loadedNode in loadedNodes)
            {
                foreach (Port choicePort in loadedNode.Value.outputContainer.Children())
                {
                    DialogueChoiceSaveData choiceData = (DialogueChoiceSaveData) choicePort.userData;

                    if (string.IsNullOrEmpty(choiceData.NodeID))
                    {
                        continue;
                    }

                    DialogueNode nextNode = loadedNodes[choiceData.NodeID];

                    Port nextNodeInputPort = (Port) nextNode.inputContainer.Children().First();

                    Edge edge = choicePort.ConnectTo(nextNodeInputPort);

                    graphView.AddElement(edge);

                    loadedNode.Value.RefreshPorts();
                }
            }
        } 
        #endregion

        #region Creation Methods
        private static void CreateStaticFolders()
        {
            CreateFolder("Assets/Scripts/Resources/SaveData/DialogueEditor", "Graphs");
            CreateFolder("Assets/Scripts/Resources/SaveData/DialogueEditor", graphFolderName);
            CreateFolder(containerFolderPath, "Dialogues");
            CreateFolder(containerFolderPath, "Groups");
        }
        #endregion

        #region Groups
        private static void SaveGroups(DialogueGraphSaveData graphData, DialogueContainerObject dialogueContainer)
        {
            List<string> groupNames = new List<string>();

            foreach (DialogueGroup group in groups) 
            { 
                SaveGroupToGraph(group, graphData);
                SaveGroupToScriptableObject(group, dialogueContainer);

                groupNames.Add(group.title);
            }

            UpdateOldGroups(groupNames, graphData);
        }

        private static void SaveGroupToGraph(DialogueGroup group, DialogueGraphSaveData graphData)
        {
            DialogueGroupSaveData groupData = new DialogueGroupSaveData()
            {
                ID = group.ID,
                Name = group.title,
                Position = group.GetPosition().position,
            };

            graphData.Groups.Add(groupData);    
        }

        private static void SaveGroupToScriptableObject(DialogueGroup group, DialogueContainerObject container)
        {
            string groupName = group.title;

            Debug.Log($"{containerFolderPath}/Groups");

            CreateFolder($"{containerFolderPath}/Groups", groupName);
            CreateFolder($"{containerFolderPath}/Groups/{groupName}", "Dialogues");

            DialogueGroupObject dialogueGroup = CreateAsset<DialogueGroupObject>($"{containerFolderPath}/Groups/{groupName}", groupName);

            dialogueGroup.Initialize(groupName);

            createdDialogueGroups.Add(group.ID, dialogueGroup);

            container.DialogueGroups.Add(dialogueGroup, new List<DialogueNodeObject>());

            SaveAsset(dialogueGroup);
        }

        private static void UpdateOldGroups(List<string> currentGroupNames, DialogueGraphSaveData graphData)
        {
            if (graphData.OldGroupNames != null && graphData.OldGroupNames.Count != 0)
            {
                List<string> groupsToRemove = graphData.OldGroupNames.Except(currentGroupNames).ToList();

                foreach (string groupToRemove in groupsToRemove)
                {
                    RemoveFolder($"{containerFolderPath}/Groups/{groupToRemove}");
                }
            }

            graphData.OldGroupNames = new List<string>(currentGroupNames);
        }
        #endregion

        #region Nodes
        private static void SaveNodes(DialogueGraphSaveData graphData, DialogueContainerObject dialogueContainer)
        {
            SerializableDictionary<string, List<string>> groupedNodeNames = new SerializableDictionary<string, List<string>>();
            List<string> ungroupedNodeNames = new List<string>();

            foreach (DialogueNode node in nodes)
            {
                SaveNodeToGraph(node, graphData);
                SaveNodeToScriptableObject(node, dialogueContainer);

                if (node.ParentGroup != null)
                {
                    groupedNodeNames.AddItem(node.ParentGroup.title, node.DialogueName);

                    continue;
                }

                ungroupedNodeNames.Add(node.DialogueName);
            }

            UpdateDialogueChoicesConnections();

            UpdateOldGroupedNodes(groupedNodeNames, graphData);
            UpdateOldUngroupedNodes(ungroupedNodeNames, graphData);
        }

        private static void SaveNodeToGraph(DialogueNode node, DialogueGraphSaveData graphData)
        {
            List<DialogueChoiceSaveData> choices = CloneNodeChoices(node.Choices);

            DialogueNodeSaveData nodeData = new DialogueNodeSaveData()
            {
                ID = node.ID,
                Name = node.DialogueName,
                Choices = choices,
                Text = node.DialogueText,
                GroupID = node.ParentGroup?.ID,
                DType = node.DType,
                Position = node.GetPosition().position
            };

            graphData.Nodes.Add(nodeData);
        }

        private static void SaveNodeToScriptableObject(DialogueNode node, DialogueContainerObject dialogueContainer)
        {
            DialogueNodeObject dialogue;

            if (node.ParentGroup != null)
            {
                dialogue = CreateAsset<DialogueNodeObject>($"{containerFolderPath}/Groups/{node.ParentGroup.title}/Dialogues", node.DialogueName);

                dialogueContainer.DialogueGroups.AddItem(createdDialogueGroups[node.ParentGroup.ID], dialogue);
            }
            else
            {
                dialogue = CreateAsset<DialogueNodeObject>($"{containerFolderPath}/Dialogues", node.DialogueName);

                dialogueContainer.UngroupedDialogue.Add(dialogue);
            }

            dialogue.Initialize(
                node.DialogueName,
                node.DialogueText,
                ConvertNodeChoicesToDialogueChoices(node.Choices),
                node.DType,
                node.isStartingNode()
            );

            createdDialogues.Add(node.ID, dialogue);

            SaveAsset(dialogue);
        }

        private static List<DialogueChoiceData> ConvertNodeChoicesToDialogueChoices(List<DialogueChoiceSaveData> nodeChoices)
        {
            List<DialogueChoiceData> dialogueChoices = new List<DialogueChoiceData>();

            foreach(DialogueChoiceSaveData nodeChoice in nodeChoices)
            {
                DialogueChoiceData choiceData = new DialogueChoiceData()
                {
                    Text = nodeChoice.Text,
                };

                dialogueChoices.Add(choiceData);
            }

            return dialogueChoices;
        }

        private static void UpdateDialogueChoicesConnections()
        {
            foreach (DialogueNode node in nodes)
            {
                DialogueNodeObject dialogue = createdDialogues[node.ID];

                for (int choiceIndex = 0; choiceIndex < node.Choices.Count; choiceIndex++)
                {
                    DialogueChoiceSaveData nodeChoice = node.Choices[choiceIndex];

                    if (string.IsNullOrEmpty(nodeChoice.NodeID))
                    {
                        continue;
                    }

                    dialogue.Choices[choiceIndex].NextDialogue = createdDialogues[nodeChoice.NodeID];

                    SaveAsset(dialogue);
                }

            }
        }

        private static void UpdateOldGroupedNodes(SerializableDictionary<string, List<string>> currentGroupedNodeNames, DialogueGraphSaveData graphData)
        {
            if (graphData.OldGroupedNodeNames != null && graphData.OldGroupedNodeNames.Count != 0)
            {
                foreach(KeyValuePair<string, List<string>> oldGroupedNode in graphData.OldGroupedNodeNames)
                {
                    List<string> nodesToRemove = new List<string>();

                    if (currentGroupedNodeNames.ContainsKey(oldGroupedNode.Key))
                    {
                        nodesToRemove = oldGroupedNode.Value.Except(currentGroupedNodeNames[oldGroupedNode.Key]).ToList();
                    }

                    foreach (string nodeToRemove in nodesToRemove)
                    {
                        RemoveAsset($"{containerFolderPath}/Groups/{oldGroupedNode.Key}/Dialogues", nodeToRemove);
                    }
                }
            }
            
            graphData.OldGroupedNodeNames = new SerializableDictionary<string, List<string>>(currentGroupedNodeNames);
        }

        private static void UpdateOldUngroupedNodes(List<string> currentUngroupedNodeNames, DialogueGraphSaveData graphData)
        {
            if (graphData.OldUngroupedNodeNames != null && graphData.OldUngroupedNodeNames.Count != 0)
            {
                List<string> nodesToRemove = graphData.OldUngroupedNodeNames.Except(currentUngroupedNodeNames).ToList();

                foreach (string nodeToRemove in nodesToRemove) 
                {
                    RemoveAsset($"{containerFolderPath}/Dialogues", nodeToRemove);
                }
            }

            graphData.OldUngroupedNodeNames = new List<string>(currentUngroupedNodeNames);
        }
        #endregion

        #region Fetch Methods
        private static void GetElementsFromGraphView()
        {
            Type groupType = typeof(DialogueGroup);

            graphView.graphElements.ForEach(graphElement =>
            {
                if (graphElement is DialogueNode node) 
                {
                    nodes.Add(node);

                    return;
                }

                if (graphElement.GetType() == groupType)
                {
                    DialogueGroup group = (DialogueGroup) graphElement;

                    groups.Add(group);

                    return;
                }
            });
        }
        #endregion

        #region Utility Methods
        public static void CreateFolder(string path, string folderName)
        {
            if (AssetDatabase.IsValidFolder($"{path}/{folderName}"))
            {
                return; 
            }

            AssetDatabase.CreateFolder(path, folderName);
        }

        public static void RemoveFolder(string fullPath)
        {
            FileUtil.DeleteFileOrDirectory($"{fullPath}.meta");
            FileUtil.DeleteFileOrDirectory($"{fullPath}/");
        }

        public static T CreateAsset<T>(string path, string assetName) where T : ScriptableObject
        {
            string fullPath = $"{path}/{assetName}.asset";
            T asset = LoadAsset<T>(path, assetName);

            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();

                AssetDatabase.CreateAsset(asset, fullPath);
            }

            return asset;
        }

        public static T LoadAsset<T>(string path, string assetName) where T : ScriptableObject
        {
            string fullPath = $"{path}/{assetName}.asset";

            return AssetDatabase.LoadAssetAtPath<T>(fullPath);
        }

        public static void RemoveAsset(string path, string assetName)
        {
            AssetDatabase.DeleteAsset($"{path}/{assetName}.asset");
        }

        public static void SaveAsset(UnityEngine.Object asset)
        {
            EditorUtility.SetDirty(asset);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static List<DialogueChoiceSaveData> CloneNodeChoices(List<DialogueChoiceSaveData> nodeChoices)
        {
            List<DialogueChoiceSaveData> choices = new List<DialogueChoiceSaveData>();

            foreach (DialogueChoiceSaveData choice in nodeChoices)
            {
                DialogueChoiceSaveData choiceSaveData = new DialogueChoiceSaveData()
                {
                    Text = choice.Text,
                    NodeID = choice.NodeID,
                };

                choices.Add(choiceSaveData);
            }

            return choices;
        }
        #endregion

    }
}

