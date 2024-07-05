using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;

public class MakeFlushToGround : IEditorGoButton
{
    public LayerMask terrainMask;
    public float height = 1f;
    public float yOffset = 0f;
    public Vector3 eulerOffset;
    public void MakeFlush()
    {
#if UNITY_EDITOR
        Vector3 pos = this.transform.position + Vector3.up * height;
        RaycastHit[] hits = Physics.RaycastAll(pos, Vector3.down, 2 * height, terrainMask);
        if (hits.Length == 0)
        {
            Debug.LogWarning("No terrain found!", this);
            return;
        }
        foreach (var hit in hits.OrderBy(h => h.distance))
        {
            if (hit.collider.transform.parent != this.transform)
            {
                Undo.RecordObject(this.gameObject.transform, "Flush to ground");
                this.gameObject.transform.position = hit.point + hit.normal * yOffset;
                this.transform.rotation = Vector3.Cross(Vector3.up, hit.normal).normalized == Vector3.zero ? Quaternion.identity : Quaternion.LookRotation(Vector3.Cross(Vector3.up, hit.normal).normalized, hit.normal);
                this.transform.rotation *= Quaternion.Euler(eulerOffset);
                break;
            }
        }
#endif
    }
    public override void Go()
    {
        MakeFlush();
    }
}
