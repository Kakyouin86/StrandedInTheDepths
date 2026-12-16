using UnityEditor;
using UnityEngine;

public class LightBeamColorEditor : MaterialEditor
{
    [SerializeField]
    GUIContent colorgc;

    public override void OnInspectorGUI()
    {
        Material targetMat = target as Material;

        if(colorgc == null)
        {
            colorgc = new GUIContent("Color");
            colorgc.tooltip = "TOOLTIP";
        }


        Color color = targetMat.GetColor("_Color");
        color = EditorGUILayout.ColorField(colorgc, color,true,true,true);
        targetMat.SetColor("_Color", color);



        base.OnInspectorGUI();



        if (GUI.changed)
        {
            
            EditorUtility.SetDirty(targetMat);
            serializedObject.ApplyModifiedProperties();
        }
    }
}