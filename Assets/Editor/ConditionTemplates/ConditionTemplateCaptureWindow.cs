using _Core._ScenarioSystem.Component.Condition;
using _Core._ScenarioSystem.Component.Step;
using UnityEditor;
using UnityEngine;
using Sirenix.OdinInspector.Editor;

public sealed class ConditionTemplateCaptureWindow : EditorWindow
{
    private StepBase _step;
    private int _selectedCondition;
    private string _assetName = "ConditionTemplate";

    public static void Open(StepBase step)
    {
        if (step == null || step.conditions == null || step.conditions.Count == 0)
        {
            EditorUtility.DisplayDialog(
                "Condition Template",
                "У выбранного Step нет Conditions для создания шаблона.",
                "OK");
            return;
        }

        var window = CreateInstance<ConditionTemplateCaptureWindow>();
        window._step = step;
        window.titleContent = new GUIContent("Create Condition Template");
        window.minSize = new Vector2(360, 150);
        window.ShowUtility();
    }

    [MenuItem("Tools/Scenario/Condition Templates/Create From Selected Step")]
    private static void OpenFromToolsMenu()
    {
        StepBase selectedStep = Selection.activeGameObject != null
            ? Selection.activeGameObject.GetComponent<StepBase>()
            : null;
        Open(selectedStep);
    }

    [MenuItem("Tools/Scenario/Condition Templates/Create From Selected Step", true)]
    private static bool ValidateOpenFromToolsMenu()
    {
        return Selection.activeGameObject != null &&
               Selection.activeGameObject.GetComponent<StepBase>() != null;
    }

    [MenuItem("CONTEXT/Step/Create Condition Template...")]
    private static void OpenFromStepContext(MenuCommand command)
    {
        Open(command.context as StepBase);
    }

    private void OnGUI()
    {
        if (_step == null)
        {
            EditorGUILayout.HelpBox("Step больше не существует. Закройте это окно и откройте его снова.", MessageType.Warning);
            return;
        }

        if (_step.conditions == null || _step.conditions.Count == 0)
        {
            EditorGUILayout.HelpBox("В Step нет Conditions.", MessageType.Info);
            return;
        }

        string[] labels = new string[_step.conditions.Count];
        for (int i = 0; i < labels.Length; i++)
        {
            ConditionBase condition = _step.conditions[i];
            labels[i] = condition == null
                ? $"[{i}] <null>"
                : $"[{i}] {condition.ListLabel}";
        }

        _selectedCondition = Mathf.Clamp(_selectedCondition, 0, labels.Length - 1);
        _selectedCondition = EditorGUILayout.Popup("Source Condition", _selectedCondition, labels);
        _assetName = EditorGUILayout.TextField("Asset Name", _assetName);

        EditorGUILayout.Space();

        using (new EditorGUI.DisabledScope(_step.conditions[_selectedCondition] == null))
        {
            if (GUILayout.Button("Create Template And Assign"))
                CreateAndAssign();
        }
    }

    private void CreateAndAssign()
    {
        ConditionBase source = _step.conditions[_selectedCondition];
        if (source == null)
            return;

        string path = EditorUtility.SaveFilePanelInProject(
            "Save Condition Template",
            string.IsNullOrWhiteSpace(_assetName) ? "ConditionTemplate" : _assetName,
            "asset",
            "Choose a location for the new Condition Template.");

        if (string.IsNullOrEmpty(path))
            return;

        var template = CreateInstance<ConditionTemplate>();
        template.CaptureFrom(source);

        Undo.RecordObject(_step, "Assign Condition Template");
        AssetDatabase.CreateAsset(template, path);

        var serializedStep = new SerializedObject(_step);
        SerializedProperty conditions = serializedStep.FindProperty("conditions");
        SerializedProperty condition = conditions.GetArrayElementAtIndex(_selectedCondition);
        SerializedProperty templateProperty = condition.FindPropertyRelative("_conditionTemplate");
        SerializedProperty overridesProperty = condition.FindPropertyRelative("_templateOverrides");

        if (templateProperty == null || overridesProperty == null)
        {
            AssetDatabase.DeleteAsset(path);
            DestroyImmediate(template);
            Debug.LogError("ConditionBase template fields were not found. Check serialized field names.");
            return;
        }

        templateProperty.objectReferenceValue = template;
        overridesProperty.intValue = (int)ConditionTemplateOverride.None;
        serializedStep.ApplyModifiedProperties();

        EditorUtility.SetDirty(_step);
        AssetDatabase.SaveAssets();
        Selection.activeObject = template;
        Close();
    }
}


[CustomEditor(typeof(StepBase), true)]
public sealed class StepConditionTemplateEditor : OdinEditor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        EditorGUILayout.Space();

        if (GUILayout.Button("Create Condition Template"))
            ConditionTemplateCaptureWindow.Open((StepBase)target);
    }
}
