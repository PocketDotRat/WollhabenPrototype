using UnityEngine;

// Code taken from YouTuber: "Indie Wafflus" series called "Dialogue System (Node Based)"
// https://www.youtube.com/playlist?list=PL0yxB6cCkoWK38XT4stSztcLueJ_kTx5f
// Code taken from video(s): 19

namespace DS.Data.Error
{
    public class DialogueErrorData
    {
        public Color ErrorColour {  get; set; }

        public DialogueErrorData()
        {
            GenerateRandomColour();
        }

        private void GenerateRandomColour()
        {
            int red = Random.Range(65, 256);
            int green = Random.Range(50, 176);
            int blue = Random.Range(50, 176);

            ErrorColour = new Color(red / 255f, green / 255f, blue / 255f);
        }
    }
}
