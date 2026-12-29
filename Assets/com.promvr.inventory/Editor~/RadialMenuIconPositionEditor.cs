using _Core.Inventory.Integrations;
using UnityEditor;
using UnityEngine;

namespace _Core.Inventory.Editor
{
    [CustomEditor(typeof(RadialMenuIconPosition))]
    public sealed class RadialMenuIconPositionEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            EditorGUILayout.Space();

            RadialMenuIconPosition position = (RadialMenuIconPosition)target;
            if (GUILayout.Button("Calculate Icon Position"))
            {
                Undo.RecordObject(position, "Calculate Radial Menu Icon Position");

                if (position.ApplyPosition())
                {
                    if (position.IconRect)
                        EditorUtility.SetDirty(position.IconRect);

                    EditorUtility.SetDirty(position);
                }
            }

            EditorGUILayout.HelpBox(
                "Radial Position: 0 = inner edge, 0.5 = middle, 1 = outer edge. " +
                "Values below 0 or above 1 move the icon beyond the sector. " +
                "The button applies the position in Edit Mode; press it again after changing the menu geometry.",
                MessageType.Info);
        }
    }
}
