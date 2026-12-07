using _Core._ScenarioSystem.Component.Step;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Step))]
public sealed class StepConditionTemplateEditor : OdinEditor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        EditorGUILayout.Space();

        if (GUILayout.Button("Create Condition Template"))
            ConditionTemplateCaptureWindow.Open((Step)target);
    }
}
