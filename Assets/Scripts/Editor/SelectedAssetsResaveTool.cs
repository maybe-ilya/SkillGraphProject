using System.Linq;
using UnityEditor;
using UnityEngine;
using UObject = UnityEngine.Object;

namespace SGP.Editor
{
    public static class SelectedAssetsResaveTool
    {
        private const string MENU_PATH = "Assets/Force Resave Selected Assets";

        [MenuItem(MENU_PATH, isValidateFunction: true)]
        private static bool IsAnyAssetSelected() => Selection.assetGUIDs.Any();

        [MenuItem(MENU_PATH, isValidateFunction: false)]
        private static void ForceSaveAssets()
        {
            var paths = Selection.assetGUIDs.Select(AssetDatabase.GUIDToAssetPath).ToArray();

            foreach (var path in paths)
            {
                var asset = AssetDatabase.LoadAssetAtPath<UObject>(path);
                EditorUtility.SetDirty(asset);
                AssetDatabase.SaveAssetIfDirty(asset);
            }

            Resources.UnloadUnusedAssets();
            AssetDatabase.Refresh();
        }
    }
}