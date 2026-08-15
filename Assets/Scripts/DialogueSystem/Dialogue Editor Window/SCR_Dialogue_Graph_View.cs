using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Experimental;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

// Code taken from YouTuber: "Indie Wafflus" series called "Dialogue System (Node Based)"
// https://www.youtube.com/playlist?list=PL0yxB6cCkoWK38XT4stSztcLueJ_kTx5f
// Code taken from video(s): 4, 5, 6, 7, 8, 9, 12, 13, 14, 15, 16, 18, 19, 20, 21, 22, 23, 24, 25, 27, 28, 29, 30, 31

namespace DS.Windows
{
    using Data.Error;
    using Elements;
    using Enumerations;
    using CustomEditorExtensions;
    using DS.Data.Save;

    public class DialogueGraphView : GraphView
    {
        private DialogueWindowEditor editorWindow;
        private DialogueSearchWindow searchWindow;

        private MiniMap miniMap;

        private SerializableDictionary<string, DialogueNodeErrorData> ungroupedNodes;
        private SerializableDictionary<string, DialogueGroupErrorData> groups;
        private SerializableDictionary<Group, SerializableDictionary<string, DialogueNodeErrorData>> groupedNodes;

        private int repeatedNamesAmount;

        public int RepeatedNamesAmount
        {
            get
            {
                return repeatedNamesAmount;
            }

            set
            {
                repeatedNamesAmount = value;

                if (repeatedNamesAmount == 0) editorWindow.EnableSaving();
                else editorWindow.DisableSaving();
            }
        }

        public DialogueGraphView(DialogueWindowEditor dialogueEditorWindow)
        {
            editorWindow = dialogueEditorWindow;

            ungroupedNodes = new SerializableDictionary<string, DialogueNodeErrorData>();
            groups = new SerializableDictionary<string, DialogueGroupErrorData>();
            groupedNodes = new SerializableDictionary<Group, SerializableDictionary<string, DialogueNodeErrorData>>();

            AddManipulators();
            AddSearchWindow();
            AddMiniMap();
            AddGridBackground();

            OnElementsDeleted();
            OnGroupElementsAdded();
            OnGroupElementsRemoved();
            OnGroupRenamed();
            OnGraphViewChanged();

            AddStyles();
            AddMiniMapStyles();
        }

        #region Overrided Methods
        // Allows Dialogue nodes to connect to each other
        public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
        {
            List<Port> compatiblePorts = new List<Port>();

            ports.ForEach(port => 
            {
                if (startPort == port) return;

                if (startPort.node == port.node) return;

                if (startPort.direction == port.direction) return;

                compatiblePorts.Add(port);
            });

            return compatiblePorts;
        }
        #endregion

        #region Manipulators
        // Enables the use of zoom in/zoom out and click drag in the dialogue window editor
        private void AddManipulators()
        {
            SetupZoom(ContentZoomer.DefaultMinScale, ContentZoomer.DefaultMaxScale);

            SelectionDragger selDragger = new SelectionDragger();
            selDragger.activators.Add(new ManipulatorActivationFilter()
            { button = UnityEngine.UIElements.MouseButton.LeftMouse, modifiers = EventModifiers.Alt });
            this.AddManipulator(selDragger);

            RectangleSelector recSelector = new RectangleSelector();
            recSelector.activators.Add(new ManipulatorActivationFilter()
            { button = UnityEngine.UIElements.MouseButton.LeftMouse, modifiers = EventModifiers.Control });
            this.AddManipulator(new RectangleSelector());

            ContentDragger conDragger = new ContentDragger();
            conDragger.activators.Add(new ManipulatorActivationFilter() 
            { button = UnityEngine.UIElements.MouseButton.LeftMouse });
            this.AddManipulator(conDragger);

            this.AddManipulator(CreateNodeContextualMenu(DialogueType.SingleChoice, "Add Node (Single Choice)"));
            this.AddManipulator(CreateNodeContextualMenu(DialogueType.MultipleChoice,"Add Node (Multiple Choice)"));
            this.AddManipulator(CreateGroupContextualMenu());
        }

        private IManipulator CreateNodeContextualMenu(DialogueType dialogueType,string actionTitle)
        {
            ContextualMenuManipulator contextualMenuManipulator = new ContextualMenuManipulator(
                menuEvent => menuEvent.menu.AppendAction(actionTitle, actionEvent => AddElement(CreateDialogueNode(
                    "DialogueName", dialogueType, GetLocalMousePosition(actionEvent.eventInfo.localMousePosition)))));

            return contextualMenuManipulator;
        }

        private IManipulator CreateGroupContextualMenu()
        {
            ContextualMenuManipulator contextualMenuManipulator = new ContextualMenuManipulator(
                menuEvent => menuEvent.menu.AppendAction("Add Group", actionEvent => CreateGroup(
                    "DialogueGroup", GetLocalMousePosition(actionEvent.eventInfo.localMousePosition))));

            return contextualMenuManipulator;
        }
        #endregion

        #region Element Creation
        public DialogueGroup CreateGroup(string groupTitle, Vector2 position)
        {
            DialogueGroup group = new DialogueGroup(groupTitle, position);

            AddGroup(group);

            AddElement(group);

            foreach (GraphElement selectedElement in selection)
            {
                if (!(selectedElement is DialogueNode)) continue;

                DialogueNode dialogueNode = (DialogueNode) selectedElement;

                group.AddElement(dialogueNode);
            }

            return group;
        }

        public DialogueNode CreateDialogueNode(string nodeName, DialogueType dialogueType, Vector2 position, bool shouldDraw = true)
        {
            Type nodeType = Type.GetType($"DS.Elements.{dialogueType}Node");
            DialogueNode node = (DialogueNode) Activator.CreateInstance(nodeType);

            node.Initialize(nodeName, this, position);

            if (shouldDraw == true) node.Draw();

            AddUngroupedNode(node);

            return node;
        }
        #endregion

        #region Callbacks 
        private void OnElementsDeleted()
        {
            deleteSelection = (operationName, askUser) =>
            {
                Type groupType = typeof(DialogueGroup);
                Type edgeType = typeof(Edge);

                List<DialogueGroup> groupsToDelete = new List<DialogueGroup>();
                List<DialogueNode> nodesToDelete = new List<DialogueNode>();
                List<Edge> edgesToDelete = new List<Edge>();

                foreach (GraphElement element in selection)
                {
                    if (element is Edge edge)
                    {
                        edgesToDelete.Add(edge);

                        continue;
                    }

                    if (element is DialogueNode node)
                    {
                        nodesToDelete.Add(node);

                        continue;
                    }

                    if (element is DialogueGroup dialogueGroup)
                    {
                        groupsToDelete.Add(dialogueGroup);

                        continue;
                    }
                }

                DeleteElements(edgesToDelete);

                foreach (DialogueGroup group in groupsToDelete)
                {
                    List<DialogueNode> groupNodes = new List<DialogueNode>();

                    foreach (GraphElement groupElement in group.containedElements)
                    {
                        if (!(groupElement is DialogueNode))
                        {
                            continue;
                        }

                        DialogueNode groupNode = (DialogueNode) groupElement;

                        groupNodes.Add(groupNode);
                    }

                    group.RemoveElements(groupNodes);

                    RemoveGroup(group);

                    RemoveElement(group);
                }

                foreach (DialogueNode node in nodesToDelete)
                {
                    if (node.ParentGroup != null)
                    {
                        node.ParentGroup.RemoveElement(node);
                    }

                    RemoveUngroupedNode(node);

                    node.DisconnectAllPorts();

                    RemoveElement(node);
                }
            };
        }

        private void OnGroupElementsAdded()
        {
            elementsAddedToGroup = (group, elements) =>
            {
                foreach (GraphElement element in elements)
                {
                    if (!(element is DialogueNode))
                    {
                        continue;
                    }

                    DialogueGroup dialogueGroup = (DialogueGroup)group; 
                    DialogueNode node = (DialogueNode)element;

                    RemoveUngroupedNode(node);
                    AddGroupedNode(node, dialogueGroup);
                }
            };
        }

        private void OnGroupElementsRemoved()
        {
            elementsRemovedFromGroup = (group, elements) =>
            {
                foreach (GraphElement element in elements)
                {
                    if (!(element is DialogueNode))
                    {
                        continue;
                    }

                    DialogueNode node = (DialogueNode) element;

                    RemoveGroupedNode(node, group);
                    AddUngroupedNode(node);
                }
            };
        }

        private void OnGroupRenamed()
        {
            groupTitleChanged = (group, newTitle) =>
            {
                DialogueGroup dialogueGroup = (DialogueGroup) group;

                dialogueGroup.title = newTitle.RemoveWhitespaces().RemoveSpecialCharacters();

                if (string.IsNullOrEmpty(dialogueGroup.title))
                {
                    if (!string.IsNullOrEmpty(dialogueGroup.oldTitle))
                    {
                        ++RepeatedNamesAmount;
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(dialogueGroup.oldTitle))
                    {
                        --RepeatedNamesAmount;
                    }
                }

                RemoveGroup(dialogueGroup);

                dialogueGroup.oldTitle = dialogueGroup.title;

                AddGroup(dialogueGroup);
            };
        }

        private void OnGraphViewChanged()
        {
            graphViewChanged = (changes) =>
            {
                if (changes.edgesToCreate != null)
                {
                    foreach (Edge edge in changes.edgesToCreate)
                    {
                        DialogueNode nextNode = (DialogueNode) edge.input.node;

                        DialogueChoiceSaveData choiceData = (DialogueChoiceSaveData)edge.output.userData;

                        choiceData.NodeID = nextNode.ID;
                    }
                }

                if (changes.elementsToRemove != null)
                {
                    Type edgeType = typeof(Edge);

                    foreach (GraphElement element in changes.elementsToRemove)
                    {
                        if (element.GetType() != edgeType) continue;

                        Edge edge = (Edge) element;

                        DialogueChoiceSaveData choiceData = (DialogueChoiceSaveData) edge.output.userData;

                        choiceData.NodeID = "";
                    }

                }

                return changes;
            };
        }
        #endregion

        #region Repeated Elements
        public void AddUngroupedNode(DialogueNode node)
        {
            //Debug.Log($"Ungrouping Node: {node.DialogueName}");

            string nodeName = node.DialogueName.ToLower();

            if (!ungroupedNodes.ContainsKey(nodeName))
            {
                DialogueNodeErrorData nodeErrorData = new DialogueNodeErrorData();

                nodeErrorData.Nodes.Add(node);

                ungroupedNodes.Add(nodeName, nodeErrorData);

                return;
            }

            ungroupedNodes[nodeName].Nodes.Add(node);

            Color errorColour = ungroupedNodes[nodeName].ErrorData.ErrorColour;

            node.SetErrorStyle(errorColour);

            if (ungroupedNodes[nodeName].Nodes.Count == 2)
            {
                ++RepeatedNamesAmount;

                ungroupedNodes[nodeName].Nodes[0].SetErrorStyle(errorColour);
            }
        }

        public void RemoveUngroupedNode(DialogueNode dialogueNode)
        {
            string nodeName = dialogueNode.DialogueName.ToLower();

            ungroupedNodes[nodeName].Nodes.Remove(dialogueNode);

            dialogueNode.ResetStyle();

            if (ungroupedNodes[nodeName].Nodes.Count == 1)
            {
                --RepeatedNamesAmount;

                ungroupedNodes[nodeName].Nodes[0].ResetStyle();

                return;
            }

            if (ungroupedNodes[nodeName].Nodes.Count == 0)
            {
                ungroupedNodes.Remove(nodeName);
            }
        }

        public void AddGroup(DialogueGroup group)
        {
            string groupName = group.title.ToLower();

            if (!groups.ContainsKey(groupName)) 
            {
                DialogueGroupErrorData groupErrorData = new DialogueGroupErrorData();

                groupErrorData.Groups.Add(group);

                groups.Add(groupName, groupErrorData);

                return;
            }

            List<DialogueGroup> groupsList = groups[groupName].Groups;

            groupsList.Add(group);

            Color errorColour = groups[groupName].ErrorData.ErrorColour;

            group.SetErrorColour(errorColour);

            if (groupsList.Count == 2)
            {
                ++RepeatedNamesAmount;

                groupsList[0].SetErrorColour(errorColour);
            }
        }

        public void RemoveGroup(DialogueGroup dialogueGroup)
        {
            string groupName = dialogueGroup.oldTitle.ToLower();

            groups[groupName].Groups.Remove(dialogueGroup);

            dialogueGroup.ResetStyle();

            if (groups[groupName].Groups.Count == 1)
            {
                --RepeatedNamesAmount;

                groups[groupName].Groups[0].ResetStyle();

                return;
            }

            if (groups[groupName].Groups.Count == 0)
            {
                groups.Remove(groupName);
            }
        }

        public void AddGroupedNode(DialogueNode node, DialogueGroup group)
        {
            string nodeName = node.DialogueName.ToLower();

            node.ParentGroup = group;

            if (!groupedNodes.ContainsKey(group)) 
            {
                groupedNodes.Add(group, new SerializableDictionary<string, DialogueNodeErrorData>());
            }

            if (!groupedNodes[group].ContainsKey(nodeName))
            {
                DialogueNodeErrorData nodeErrorData = new DialogueNodeErrorData();

                nodeErrorData.Nodes.Add(node);

                groupedNodes[group].Add(nodeName, nodeErrorData);

                return;
            }

            List<DialogueNode> groupedNodeList = groupedNodes[group][nodeName].Nodes;

            groupedNodeList.Add(node);

            Color errorColour = groupedNodes[group][nodeName].ErrorData.ErrorColour;

            node.SetErrorStyle(errorColour);

            if (groupedNodeList.Count == 2)
            {
                ++RepeatedNamesAmount;

                groupedNodeList[0].SetErrorStyle(errorColour);
            }
        }

        public void RemoveGroupedNode(DialogueNode node, Group group)
        {
            string nodeName = node.DialogueName.ToLower();

            node.ParentGroup = null;

            List<DialogueNode> groupedNodesList = groupedNodes[group][nodeName].Nodes;

            groupedNodesList.Remove(node);

            node.ResetStyle();

            if (groupedNodesList.Count == 1)
            {
                --RepeatedNamesAmount;

                groupedNodesList[0].ResetStyle();

                return;
            }

            if (groupedNodesList.Count == 0)
            {
                groupedNodes[group].Remove(nodeName);

                if (groupedNodes[group].Count == 0)
                {
                    groupedNodes.Remove(group);
                }
            }
        }
        #endregion

        #region Element Addition
        private void AddSearchWindow()
        {
            if (searchWindow == null)
            {
                searchWindow = ScriptableObject.CreateInstance<DialogueSearchWindow>();

                searchWindow.Initialize(this);
            }

            nodeCreationRequest = context => SearchWindow.Open(new SearchWindowContext(context.screenMousePosition), searchWindow);
        }

        private void AddMiniMap()
        {
            miniMap = new MiniMap();

            miniMap.SetPosition(new Rect(15, 50, 200, 180));

            Add(miniMap);

            miniMap.visible = false;
        }

        private void AddGridBackground() 
        { 
            GridBackground gridBackground = new GridBackground();

            gridBackground.StretchToParentSize();

            Insert(0, gridBackground);
        }

        // Changes the line colour and square size with the variables set within the DialogueWindowEditor
        private void AddStyles()
        {
            this.AddStyleSheets("Assets/Scripts/EditorResources/UISS_Graph_View_Styles.uss", "Assets/Scripts/EditorResources/UISS_Node_Styles.uss");
        }

        private void AddMiniMapStyles()
        {
            StyleColor backgroundColour = new StyleColor(new Color32(29, 29, 30, 255));
            StyleColor borderColour = new StyleColor(new Color32(51, 51, 51, 255));

            miniMap.style.backgroundColor = backgroundColour;
            miniMap.style.borderTopColor = borderColour;
            miniMap.style.borderBottomColor = borderColour;
            miniMap.style.borderLeftColor = borderColour;
            miniMap.style.borderRightColor = borderColour;
        }
        #endregion

        #region Utilities
        public Vector2 GetLocalMousePosition(Vector2 mousePosition, bool isSearchWindow = false)
        {
            // Seems to be really inaccurate to me unless using the Dialogue Search Window which is very accurate
            // Will probably have to go back to the earlier "indie wafflus" video and find that guy who had an (seemingly) more accurate way

            Vector2 worldMousePosition = mousePosition;

            if (isSearchWindow) worldMousePosition -= editorWindow.position.position;
           
            Vector2 localMousePosition = contentViewContainer.WorldToLocal(worldMousePosition);

            return localMousePosition;
        }

        public void ClearGraph()
        {
            graphElements.ForEach(graphElement => RemoveElement(graphElement));

            groups.Clear();
            groupedNodes.Clear();
            ungroupedNodes.Clear();

            RepeatedNamesAmount = 0;
        }

        public void ToggleMiniMap()
        {
            miniMap.visible = !miniMap.visible;
        }
        #endregion
    }
}
