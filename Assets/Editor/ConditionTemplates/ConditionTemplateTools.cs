using _Core._ScenarioSystem.Component.Condition;
using _Core._ScenarioSystem.Component.Step;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ConditionTemplateTools
{
    [MenuItem("Tools/Scenario/Condition Templates/Apply To Loaded Scenes")]
    private static void ApplyToLoadedScenes()
    {
        int updatedConditions = 0;
        int updatedSteps = 0;

        for (int sceneIndex = 0; sceneIndex < SceneManager.sceneCount; sceneIndex++)
        {
            Scene scene = SceneManager.GetSceneAt(sceneIndex);
            if (!scene.IsValid() || !scene.isLoaded)
                continue;

            bool sceneChanged = false;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                StepBase[] steps = root.GetComponentsInChildren<StepBase>(true);
                foreach (StepBase step in steps)
                {
                    if (step.conditions == null)
                        continue;

                    bool hasTemplate = false;
                    foreach (ConditionBase condition in step.conditions)
                    {
                        if (condition != null && condition.ConditionTemplate != null)
                        {
                            hasTemplate = true;
                            break;
                        }
                    }

                    if (!hasTemplate)
                        continue;

                    Undo.RecordObject(step, "Apply Condition Templates");
                    foreach (ConditionBase condition in step.conditions)
                    {
                        if (condition == null || condition.ConditionTemplate == null)
                            continue;

                        condition.ApplyConditionTemplate();
                        updatedConditions++;
                    }

                    EditorUtility.SetDirty(step);
                    updatedSteps++;
                    sceneChanged = true;
                }
            }

            if (sceneChanged)
                EditorSceneManager.MarkSceneDirty(scene);
        }
        Debug.Log($"Condition Templates: updated {updatedConditions} conditions in {updatedSteps} steps across loaded scenes.");
    }
}
