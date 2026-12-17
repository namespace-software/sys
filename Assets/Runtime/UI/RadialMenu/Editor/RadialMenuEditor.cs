using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace _Core.UI.RadialMenu.Editor
{
    [CustomEditor(typeof(RadialMenu))]
    public sealed class RadialMenuEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            RadialMenu menu = (RadialMenu)target;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Generated Sectors", EditorStyles.boldLabel);

            using (new EditorGUI.DisabledScope(!menu))
            {
                if (GUILayout.Button("Generate Sectors"))
                    ExecuteForTargets("Generate Radial Menu Sectors", item => item.GenerateSectors());

                if (GUILayout.Button("Refresh Sectors"))
                    ExecuteForTargets("Refresh Radial Menu Sectors", item => item.RefreshSectors());

                if (GUILayout.Button("Clear Generated Sectors"))
                    ExecuteForTargets("Clear Radial Menu Sectors", item => item.ClearGeneratedSectors());
            }

            EditorGUILayout.HelpBox(
                "Generate creates or removes scene instances to match Items while retaining existing sectors. " +
                "Refresh updates data and sector geometry only. Icon and title placement is edited on each sector instance.",
                MessageType.Info);
        }

        private void ExecuteForTargets(string undoName, System.Action<RadialMenu> action)
        {
            foreach (Object selected in targets)
            {
                RadialMenu menu = selected as RadialMenu;
                if (!menu)
                    continue;

                Undo.RegisterFullObjectHierarchyUndo(menu.gameObject, undoName);
                action(menu);
                EditorUtility.SetDirty(menu);
                EditorSceneManager.MarkSceneDirty(menu.gameObject.scene);
            }
        }
    }
}