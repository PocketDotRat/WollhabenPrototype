using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

// Code taken from YouTuber: "Indie Wafflus" series called "Dialogue System (Node Based)"
// https://www.youtube.com/playlist?list=PL0yxB6cCkoWK38XT4stSztcLueJ_kTx5f
// Code taken from video(s): 21, 25, 26

namespace DS.Elements
{   
    public class DialogueGroup : Group
    {
        public string ID { get; set; }
        public string oldTitle;

        private Color defaultBorderColour;
        private float defaultBorderWidth;

        public DialogueGroup(string groupTitle, Vector2 position) 
        {
            ID = Guid.NewGuid().ToString();
            title = groupTitle;
            oldTitle = groupTitle;

            SetPosition(new Rect(position, Vector2.zero));

            defaultBorderColour = contentContainer.style.borderBottomColor.value;
            defaultBorderWidth = contentContainer.style.borderBottomWidth.value;
        }

        public void SetErrorColour(Color colour)
        {
            contentContainer.style.borderBottomColor = colour;
            contentContainer.style.borderBottomWidth = 2f;
        }

        public void ResetStyle()
        {
            contentContainer.style.borderBottomColor = defaultBorderColour;
            contentContainer.style.borderBottomWidth = defaultBorderWidth;
        }
    }
}

