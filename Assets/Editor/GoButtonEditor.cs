using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;


[CustomEditor(typeof(IEditorGoButton),true)]
public class IEditorGoButtonEditor : Editor
{
    public override void OnInspectorGUI()
    {
        IEditorGoButton script = (IEditorGoButton)target;
        DrawDefaultInspector();
        GUILayout.Space(10f);
        if (GUILayout.Button(script.GoButtonText))
        {
            script.Go();
        }
    }
}