using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;

public class MakeFlushToGround : IEditorGoButton
{
    public LayerMask terrainMask;
    public void MakeFlush()
    {
        Vector3 pos = this.transform.position + Vector3.up;
        if (Physics.Raycast(pos, Vector3.down, out RaycastHit hit, 2, terrainMask))
        {
#if UNITY_EDITOR
            Undo.RecordObject(this.gameObject.transform, "Flush to ground");
            this.gameObject.transform.position = hit.point;
            this.transform.rotation = Vector3.Cross(Vector3.up, hit.normal).normalized == Vector3.zero ? Quaternion.identity : Quaternion.LookRotation(Vector3.Cross(Vector3.up, hit.normal).normalized, hit.normal);
#endif
        }
    }
    public override void Go()
    {
        MakeFlush();
    }
}
