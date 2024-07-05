using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class GrassPrefabPopulatorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        GrassPrefabPopulator myScript = (GrassPrefabPopulator)target;
        if (GUILayout.Button("Populate"))
        {
            myScript.Populate();
        }
    }
}