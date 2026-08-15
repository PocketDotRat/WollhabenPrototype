using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

// Code taken from YouTuber: "Indie Wafflus" series called "Dialogue System (Node Based)"
// https://www.youtube.com/playlist?list=PL0yxB6cCkoWK38XT4stSztcLueJ_kTx5f
// Code taken from video(s): 11, 13, 17, 19, 26, 27, 20

namespace DS.Elements
{
    using CustomEditorExtensions;
    using DS.Enumerations;
    using DS.Windows;
    using DS.Data;
    using DS.Data.Save;

    public class MultipleChoiceNode : DialogueNode
    {
        public override void Initialize(string nodeName, DialogueGraphView dialogueGraphView, Vector2 position)
        {
            base.Initialize(nodeName, dialogueGraphView, position);

            DType = DialogueType.MultipleChoice;

            DialogueChoiceSaveData choiceData = new DialogueChoiceSaveData()
            {
                Text = "New Choice"
            };

            Choices.Add(choiceData);
        }

        public override void Draw()
        {
            base.Draw();

            /*  Main Container  */

            Button addChoiceButton = CustomEditorExtensions.CreateButton("Add Choice", () =>
            {
                DialogueChoiceSaveData choiceData = new DialogueChoiceSaveData()
                {
                    Text = "New Choice"
                };

                Choices.Add(choiceData);

                Port choicePort = CreateChoicePort(choiceData);

                outputContainer.Add(choicePort);
            });

            addChoiceButton.AddToClassList("ds-node__button");

            mainContainer.Insert(1, addChoiceButton);

            /*  Output Container  */

            foreach (DialogueChoiceSaveData choice in Choices)
            {
                Port choicePort = CreateChoicePort(choice);

                outputContainer.Add(choicePort);
            }

            RefreshExpandedState();
        }

        #region Element Creation
        private Port CreateChoicePort(object userData)
        {
            Port choicePort = this.CreatePort();

            choicePort.userData = userData;

            DialogueChoiceSaveData choiceData = (DialogueChoiceSaveData) userData;

            Button deleteChoiceButton = CustomEditorExtensions.CreateButton("X", () =>
            {
                if (Choices.Count == 1) return;

                if (choicePort.connected) graphView.DeleteElements(choicePort.connections);

                Choices.Remove(choiceData); 

                graphView.RemoveElement(choicePort);
            });

            deleteChoiceButton.AddToClassList("ds-node__button");

            TextField choiceTextField = CustomEditorExtensions.CreateTextField(choiceData.Text, null, callback =>
            {
                choiceData.Text = callback.newValue;
            });

            choiceTextField.AddClasses("ds-node__text-field", "ds-node__choice-text-field", "ds-node__text-field__hidden");

            choicePort.Add(choiceTextField);
            choicePort.Add(deleteChoiceButton);

            return choicePort;
        }
        #endregion
    }
}
