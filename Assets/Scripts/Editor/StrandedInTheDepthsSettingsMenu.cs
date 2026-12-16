using UnityEditor;
using UnityEngine;

/// <summary>(2026-12-16 #SOCIAL1) Tools > Stranded In The Depths Settings: selects the settings asset, and makes it if it is missing.</summary>
static class StrandedInTheDepthsSettingsMenu
{
    [MenuItem("Tools/Stranded In The Depths Settings", false, 60)]
    static void Select()
    {
        string path = "Assets/Resources/" + StrandedInTheDepthsSettings.ResourcesName + ".asset";
        StrandedInTheDepthsSettings asset = AssetDatabase.LoadAssetAtPath<StrandedInTheDepthsSettings>(path);
        if (asset == null)
        {
            if (!AssetDatabase.IsValidFolder("Assets/Resources")) AssetDatabase.CreateFolder("Assets", "Resources");
            asset = ScriptableObject.CreateInstance<StrandedInTheDepthsSettings>();
            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets();
        }
        Selection.activeObject = asset;
        EditorGUIUtility.PingObject(asset);
    }
}
