using UnityEditor.Experimental.GraphView;
using UnityEngine;

// Code taken from YouTuber: "Indie Wafflus" series called "Dialogue System (Node Based)"
// https://www.youtube.com/playlist?list=PL0yxB6cCkoWK38XT4stSztcLueJ_kTx5f
// Code taken from video(s): 10, 13, 17, 19, 26, 27

namespace DS.Elements
{
    using CustomEditorExtensions;
    using DS.Data.Save;
    using DS.Enumerations;
    using DS.Windows;

    public class SingleChoiceNode : DialogueNode
    {
        public override void Initialize(string nodeName, DialogueGraphView dialogueGraphView, Vector2 position)
        {
            base.Initialize(nodeName, dialogueGraphView, position);

            DType = DialogueType.SingleChoice;

            DialogueChoiceSaveData choiceData = new DialogueChoiceSaveData()
            {
                Text = "Next Dialogue"
            };

            Choices.Add(choiceData);
        }

        public override void Draw()
        {
            base.Draw();

            /*  Output Container  */

            foreach (DialogueChoiceSaveData choice in Choices)
            {
                Port choicePort = this.CreatePort(choice.Text);

                choicePort.userData = choice;

                outputContainer.Add(choicePort);
            }

            RefreshExpandedState();
        }
    }
}
