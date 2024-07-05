using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class GrassPrefabPopulator : IEditorGoButton
{
    public GameObject prefab;
    public Transform parent;
    public float minDistanceFromOther;
    public float maxLowerDistance = 100f;
    public float timeout = 10f;
    public string requirePhysicsMaterial = "grass";
    public int count;
    [SerializeField, ReadOnly] Vector3[] inspectorPositions;
    [SerializeField, ReadOnly] Vector3[] inspectorNormals;
    // we want to check for layers that wouldn't be allowed (like water)
    // to ensure the position is valid
    public LayerMask raycastLayers;
    public LayerMask forbiddenLayers;
    public void Populate()
    {
        int placed = 0;
        Vector3 scale = GetScale();
        Stopwatch sw = new Stopwatch();
        Vector3[] positions = new Vector3[count];
        Vector3[] normals = new Vector3[count];
        sw.Start();
        Debug.DrawRay(this.transform.position + new Vector3(scale.x * 0.5f, 0, scale.z * 0.5f), Vector3.up * 100, Color.blue, 10);
        Debug.DrawRay(this.transform.position + new Vector3(-scale.x * 0.5f, 0, -scale.z * 0.5f), Vector3.up * 100, Color.blue, 10);
        while (placed < count)
        {
            Vector3 pos = this.transform.position + new Vector3(Random.Range(-0.5f,0.5f) * scale.x, 0, Random.Range(-0.5f, 0.5f) * scale.z);
            if (Physics.Raycast(pos, Vector3.down, out RaycastHit hit, maxLowerDistance, raycastLayers))
            {
                Debug.Log($"attempting at {pos}, layer: {hit.collider.gameObject.layer}", this);
                int layer = hit.collider.gameObject.layer;
                int shift = 1 << layer;
                if (requirePhysicsMaterial != "" &&
                    hit.collider.sharedMaterial != null &&
                    !hit.collider.sharedMaterial.name.ToLower().Contains(requirePhysicsMaterial))
                {
                    Debug.LogWarning("wrong material!", this);
                    continue;
                }
                if ((shift & forbiddenLayers) == 0)
                {
                    
                    bool farEnough = true;
                    foreach (Vector3 p in positions)
                    {
                        if (p == Vector3.zero) continue;
                        if (Vector3.Distance(p, hit.point) < minDistanceFromOther)
                        {
                            farEnough = false;
                            Debug.LogWarning("too close!", this);
                            break;
                        }
                    }
                    if (farEnough)
                    {
                        positions[placed] = hit.point;
                        normals[placed] = hit.normal;
                        placed++;
                        continue;
                    }
                }
                else
                {
                    Debug.LogWarning("layer check failed!",this);
                }
            } 
            // if we've gotten here it means that the position is invalid
            // check if we've timed out
            if (sw.Elapsed.TotalSeconds > timeout)
            {
                Debug.Log("Timed out", this);
                break;
            }
        }
        Debug.Log($"Placed {placed} objects", this);

        for (int i = 0; i < count; i++)
        {
            Vector3 pos = positions[i];
            if (pos == Vector3.zero) continue;
            Vector3 normal = normals[i];
            SpawnGrass(pos, normal);
            Debug.DrawRay(pos,Vector3.up*maxLowerDistance, Color.green, 10f);
            Debug.DrawRay(pos,normal, Color.red, 10f);
        }
        if (inspectorPositions == null || inspectorPositions.Length != count)
        {
            inspectorPositions = new Vector3[count];
            inspectorNormals = new Vector3[count];
        }
        positions.CopyTo(inspectorPositions,0);
        normals.CopyTo(inspectorNormals,0);
        /*
        GameObject spawned = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
        spawned.transform.SetParent(obj.transform, false);*/
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(this.transform.position, GetScale());
    }

    GameObject SpawnGrass(Vector3 position, Vector3 normal)
    {
#if UNITY_EDITOR
        GameObject spawned = PrefabUtility.InstantiatePrefab(prefab, parent) as GameObject;
        Undo.RegisterCreatedObjectUndo(spawned, "Spawned grass");
        Undo.RegisterCompleteObjectUndo(spawned, "Spawned grass");
        spawned.transform.position = position;
        spawned.transform.rotation = Vector3.Cross(Vector3.up, normal).normalized == Vector3.zero ? Quaternion.identity : Quaternion.LookRotation(Vector3.Cross(Vector3.up, normal).normalized, normal);
        return spawned;
#else
        return null;
#endif
    }
    Vector3 GetScale()
    {
        return this.GetComponent<MeshRenderer>().bounds.size;
    }

    public override void Go()
    {
        Populate();
    }
    public override string GoButtonText => "Populate";
}