using System;
using System.Linq;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

// Some of the code is taken from YouTuber: "Indie Wafflus" series called "Dialogue System (Node Based)"
// https://www.youtube.com/playlist?list=PL0yxB6cCkoWK38XT4stSztcLueJ_kTx5f

namespace CustomEditorExtensions
{
    using DS.Elements;
    using System.Collections.Generic;
    using UnityEditor;

    public static class CustomEditorExtensions
    {
        // Code for "AddClasses" function taken from the user "Sconio" on Unity Discussion forums
        // Link: https://discussions.unity.com/t/is-there-no-way-to-add-multiple-classes-as-once-to-a-visual-element/939722/4
        // Allows to add multiple classes to a visual element with one line of code
        public static void AddClasses(this VisualElement element, params string[] classes)
        {
            foreach (var className in classes.Where(e => !string.IsNullOrWhiteSpace(e)))
            {
                element.AddToClassList(className);
            }
        }

        // Code from "Indie Wafflues"
        // From video(s): 17 
        public static void AddStyleSheets(this VisualElement element, params string[] styles)
        {
            foreach (var styleName in styles.Where(e => !string.IsNullOrWhiteSpace(e)))
            {
                StyleSheet styleSheet = (StyleSheet) EditorGUIUtility.Load(styleName);

                element.styleSheets.Add(styleSheet);
            }
        }

        // Code from "Indie Wafflues"
        // From video(s): 28
        public static void AddItem<K, V>(this SerializableDictionary<K, List<V>> serializableDictionary, K key, V value)
        {
            if (serializableDictionary.ContainsKey(key))
            {
                serializableDictionary[key].Add(value);

                return;
            }

            serializableDictionary.Add(key, new List<V> { value });
        }

        #region Element Creation
        // Code from "Indie Wafflues"
        // From video(s): 17 
        public static Button CreateButton(string buttonText, Action onClick = null)
        {
            Button button = new Button(onClick) { text = buttonText};

            return button;
        }

        // Code from "Indie Wafflues"
        // From video(s): 17 
        public static Port CreatePort(this DialogueNode node, string portName = "", Orientation orientation = Orientation.Horizontal, Direction direction = Direction.Output, Port.Capacity capacity = Port.Capacity.Single)
        {
            Port port = node.InstantiatePort(orientation, direction, capacity, typeof(bool));

            return port;
        }

       // Code from "Indie Wafflues"
       // From video(s): 17 
        public static Foldout CreateFoldout(string title, bool collapsed = false)
        {
            Foldout foldout = new Foldout() { text = title, value = !collapsed };
            
            return foldout;
        }

        // Code from "Indie Wafflues"
        // From video(s): 17, 24
        public static TextField CreateTextField(string textFieldValue = null, string label = null, EventCallback<ChangeEvent<string>> onValueChanged = null) 
        {
            TextField textField = new TextField() { value = textFieldValue, label = label };

            if (onValueChanged != null) textField.RegisterValueChangedCallback(onValueChanged);

            return textField;
        }

        // Code from "Indie Wafflues"
        // From video(s): 17, 24
        public static TextField CreateTextArea(string textFieldValue = null, string label = null, EventCallback<ChangeEvent<string>> onValueChanged = null)
        {
            TextField textArea = CreateTextField(textFieldValue, label, onValueChanged);

            textArea.multiline = true;

            return textArea;
        }
        #endregion

        // Result of Indie Waffles Tutorial
        // Waste of time in my opinion to use some of these, lmao
        // Kept the ones I like though
        #region Editor Utilities
        public static void DrawDisabledFields(Action action)
        {
            EditorGUI.BeginDisabledGroup(true);

            action.Invoke();

            EditorGUI.EndDisabledGroup();
        }

        public static void DrawHeader(string label)
        {
            EditorGUILayout.LabelField(label, EditorStyles.boldLabel);
        }
        
        /*public static void DrawPropertyField(this SerializedProperty serializedProperty)
        {
            EditorGUILayout.PropertyField(serializedProperty);
        }
        
        public static int DrawPopup(string label, SerializedProperty selectedIndexProperty, string[] options)
        {
            return EditorGUILayout.Popup(label, selectedIndexProperty.intValue, options);
        }*/

        public static void DrawSpace(int amount = 4)
        {
            EditorGUILayout.Space(amount);
        }
        #endregion 
    }
}

