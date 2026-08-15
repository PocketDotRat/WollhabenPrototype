using System.IO;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEditor.UIElements;
using UnityEngine.UIElements;


// Code taken from YouTuber: "Indie Wafflus" series called "Dialogue System (Node Based)"
// https://www.youtube.com/playlist?list=PL0yxB6cCkoWK38XT4stSztcLueJ_kTx5f
// Code taken from video(s): 3, 4, 5, 16, 24, 25, 28, 29, 30, 31

namespace DS.Windows
{
    using CustomEditorExtensions;
    using DS.Utilities;
    using Unity.VisualScripting;

    public class DialogueWindowEditor : EditorWindow
    {
        private DialogueGraphView graphView;

        private readonly string defaultFileName = "DialogueFileName";

        private static TextField fileNameTextField;
        private Button saveButton;
        private Button loadButton;
        private Button clearButton;
        private Button resetButton;
        private Button miniMapButton;

        [MenuItem("Window/Dialogue System/Editor Graph")]
        public static void Open()
        {
            GetWindow<DialogueWindowEditor>("Dialogue Graph");
        }

        private void CreateGUI()
        {
            AddGraphView();
            AddToolbar();

            AddStyles();
        }

        #region Elements Addition
        // Adds a DialogueGraphView to the window and streches it so its the same size
        private void AddGraphView()
        {
            graphView = new DialogueGraphView(this);

            graphView.StretchToParentSize();

            rootVisualElement.Add(graphView);
        }

        private void AddToolbar()
        {
            Toolbar toolbar = new Toolbar();

            fileNameTextField = CustomEditorExtensions.CreateTextField(defaultFileName, "File Name:", callback =>
            {
                fileNameTextField.value = callback.newValue.RemoveWhitespaces().RemoveSpecialCharacters();
            });

            saveButton = CustomEditorExtensions.CreateButton("Save", () => Save());
            loadButton = CustomEditorExtensions.CreateButton("Load", () => Load());
            clearButton = CustomEditorExtensions.CreateButton("Clear", () => Clear());
            resetButton = CustomEditorExtensions.CreateButton("Reset", () => ResetGraph());
            miniMapButton = CustomEditorExtensions.CreateButton("Minimap", () => ToggleMiniMap());

            toolbar.Add(fileNameTextField);
            toolbar.Add(saveButton);
            toolbar.Add(loadButton);
            toolbar.Add(clearButton);
            toolbar.Add(resetButton);
            toolbar.Add(miniMapButton);

            toolbar.AddStyleSheets("Assets/Scripts/EditorResources/UISS_Toolbar_Styles.uss");

            rootVisualElement.Add(toolbar);
        }

        // Grabs the information from the USS files which it uses to set different background colours, line colours and square spaces
        private void AddStyles()
        {
            rootVisualElement.AddStyleSheets("Assets/Scripts/EditorResources/UISS_Variables.uss");
        }
        #endregion

        #region Toolbar Actions
        private void Save()
        {
            if (string.IsNullOrEmpty(fileNameTextField.value))
            {
                EditorUtility.DisplayDialog(
                    "Invalid file name.",
                    "Please ensure the file name you've typed is valid.",
                    "Roger!"
                );

                return;
            }

            DialogueSaveLoadSystem.Initialize(graphView, fileNameTextField.value);
            DialogueSaveLoadSystem.Save();
        }

        private void Load()
        {
            string filePath = EditorUtility.OpenFilePanel("Dialogue Graphs", "Assets/Scripts/Resources/SaveData/DialogueEditor/Graphs", "asset");

            if (string.IsNullOrEmpty(filePath)) return;

            Clear();

            DialogueSaveLoadSystem.Initialize(graphView, Path.GetFileNameWithoutExtension(filePath));
            DialogueSaveLoadSystem.Load();
        }

        private void Clear()
        {
            graphView.ClearGraph();
        }

        private void ResetGraph()
        {
            Clear();

            UpdateFileName(defaultFileName);
        }

        private void ToggleMiniMap()
        {
            graphView.ToggleMiniMap();

            miniMapButton.ToggleInClassList("ds-toolbar__button__selected");
        }
        #endregion

        #region Utility Method
        public static void UpdateFileName(string fileName)
        {
            fileNameTextField.value = fileName;
        }

        public void EnableSaving()
        {
            saveButton.SetEnabled(true);
        }

        public void DisableSaving()
        {
            saveButton.SetEnabled(false);
        }
        #endregion
    }
}
