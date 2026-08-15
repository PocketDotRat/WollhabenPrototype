using System.Collections.Generic;
using System;
using System.Linq;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

// Code taken from YouTuber: "Indie Wafflus" series called "Dialogue System (Node Based)"
// https://www.youtube.com/playlist?list=PL0yxB6cCkoWK38XT4stSztcLueJ_kTx5f
// Code taken from video(s): 7, 8, 13, 17, 19, 20, 21, 23, 24, 25, 26, 27, 28

namespace DS.Elements
{
    using CustomEditorExtensions;
    using DS.Windows;
    using Enumerations;
    using DS.Data.Save;

    public class DialogueNode : Node
    {
        public string ID { get; set; }
        public string DialogueName { get; set; }
        public List<DialogueChoiceSaveData> Choices {  get; set; }
        public string DialogueText { get; set; }
        public DialogueType DType { get; set; }
        public DialogueGroup ParentGroup {  get; set; }

        protected DialogueGraphView graphView;
        private Color defaultBackgroundColour; 

        public virtual void Initialize(string nodeName, DialogueGraphView dialogueGraphView, Vector2 position)
        {
            ID = Guid.NewGuid().ToString();
            DialogueName = nodeName;
            Choices = new List<DialogueChoiceSaveData>();
            DialogueText = "Dialogue text.";

            graphView = dialogueGraphView;
            defaultBackgroundColour = new Color(29f/ 255f, 29f / 255f, 30f / 255f);

            SetPosition(new Rect(position, Vector2.zero));

            mainContainer.AddToClassList("ds-node__main-container");
            extensionContainer.AddToClassList("ds-node__extension-container");
        }

        // Nodes are split into three different sections: title, input and extension
        // This functions fills out those three sections with the necessary visual elements
        public virtual void Draw()
        {
            /*  TITLE CONTAINER  */

            TextField dialogueNameTextField = CustomEditorExtensions.CreateTextField(DialogueName, null, callback =>
            {
                TextField target = (TextField) callback.target;

                target.value = callback.newValue.RemoveWhitespaces().RemoveSpecialCharacters();

                if (string.IsNullOrEmpty(target.value))
                {
                    if (!string.IsNullOrEmpty(DialogueName))
                    {
                        ++graphView.RepeatedNamesAmount;
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(DialogueName))
                    {
                        --graphView.RepeatedNamesAmount;
                    }
                }

                if (ParentGroup == null)
                {
                    graphView.RemoveUngroupedNode(this);

                    DialogueName = target.value;

                    graphView.AddUngroupedNode(this);

                    return;
                }

                DialogueGroup currentGroup = ParentGroup;

                graphView.RemoveGroupedNode(this, ParentGroup);

                DialogueName = target.value;

                graphView.AddGroupedNode(this, currentGroup);
            });

            dialogueNameTextField.AddClasses("ds-node__text-field", "ds-node__filename-text-field", "ds-node__text-field__hidden");

            titleContainer.Insert(0, dialogueNameTextField);

            /*  INPUT CONTAINER  */

            Port inputPort = this.CreatePort("Dialogue Connect", Orientation.Horizontal, Direction.Input, Port.Capacity.Multi);

            inputPort.portName = "Dialogue Connection";

            inputContainer.Add(inputPort);

            /*  EXTENSIONS CONTAINER  */

            VisualElement customDataContainer = new VisualElement();

            customDataContainer.AddToClassList("ds-node__custom-data-container");

            Foldout textFoldout = CustomEditorExtensions.CreateFoldout("Dialogue Text");

            TextField textField = CustomEditorExtensions.CreateTextArea(DialogueText, null, callback => { DialogueText = callback.newValue; });

            textField.AddClasses("ds-node__text-field", "ds-node__quote-text-field");

            textFoldout.Add(textField);

            customDataContainer.Add(textFoldout);

            extensionContainer.Add(customDataContainer);

            RefreshExpandedState();
        }

        #region Overrided Methods
        public override void BuildContextualMenu(ContextualMenuPopulateEvent evt)
        {
            evt.menu.AppendAction("Disconnect Input Ports", actionEvent => DisconnectPorts(inputContainer));
            evt.menu.AppendAction("Disconnect Output Ports", actionEvent => DisconnectPorts(outputContainer));

            base.BuildContextualMenu(evt);
        }
        #endregion

        #region Utility Methods
        public void DisconnectAllPorts()
        {
            DisconnectPorts(inputContainer);
            DisconnectPorts(outputContainer);
        }

        private void DisconnectPorts(VisualElement container)
        {
            foreach (Port port in container.Children())
            {
                if (!port.connected)
                {
                    continue;
                }

                graphView.DeleteElements(port.connections);
            }
        }

        public bool isStartingNode()
        {
            Port inputPort = (Port) inputContainer.Children().First();

            return !inputPort.connected;
        }

        public void SetErrorStyle(Color colour)
        {
            mainContainer.style.backgroundColor = colour;
        }

        public void ResetStyle()
        {
            mainContainer.style.backgroundColor = defaultBackgroundColour;
        }
        #endregion
    }
}