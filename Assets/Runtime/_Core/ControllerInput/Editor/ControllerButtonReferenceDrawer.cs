using PromVR.ControllerInput;
using UnityEditor;
using UnityEngine;

namespace PromVR.ControllerInput.Editor
{
    /// <summary>
    /// Draws ControllerButtonReference explicitly to avoid nested UI Toolkit
    /// foldout binding issues when the reference is embedded in another object.
    /// </summary>
    [CustomPropertyDrawer(typeof(ControllerButtonReference))]
    public sealed class ControllerButtonReferenceDrawer : PropertyDrawer
    {
        private const float VerticalSpacing = 2f;

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUIUtility.singleLineHeight * 2f + VerticalSpacing;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var handProperty = property.FindPropertyRelative("hand");
            var buttonProperty = property.FindPropertyRelative("button");

            if (handProperty == null || buttonProperty == null)
            {
                EditorGUI.LabelField(position, label.text, "Invalid ControllerButtonReference serialization.");
                return;
            }

            EditorGUI.BeginProperty(position, label, property);

            position.height = EditorGUIUtility.singleLineHeight;
            handProperty.enumValueIndex = EditorGUI.Popup(
                position,
                "Hand",
                handProperty.enumValueIndex,
                handProperty.enumDisplayNames);

            position.y += EditorGUIUtility.singleLineHeight + VerticalSpacing;
            buttonProperty.enumValueIndex = EditorGUI.Popup(
                position,
                "Button",
                buttonProperty.enumValueIndex,
                buttonProperty.enumDisplayNames);

            EditorGUI.EndProperty();
        }
    }
}
