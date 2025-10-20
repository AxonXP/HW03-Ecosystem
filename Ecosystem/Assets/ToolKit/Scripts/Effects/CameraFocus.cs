using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel;
using Unity.Collections;
using Unity.Cinemachine;
using Unity.VisualScripting; // Used for .Any() to check if the list has elements

public class CameraFocus : MonoBehaviour
{
    [Tooltip("Drag the GameObjects you want to find the center of here.")]
    public List<GameObject> targetObjects = new List<GameObject>();

    [Tooltip("This will be updated with the maximum distance between any two objects in the targetObjects list.")]
    public float sizeChange = 0f;

    CinemachineCamera c_ccam;

    private void Start()
    {
        c_ccam = FindAnyObjectByType<CinemachineCamera>();
    }

    public void RemoveObject(GameObject obj)
    {
        targetObjects.Remove(obj);
    }

    public void AddObject()
    {
        Platformer2DMovementBase[] array = FindObjectsByType<Platformer2DMovementBase>(FindObjectsSortMode.InstanceID);
        GameObject[] arrayGameObj = new GameObject[array.Length];
        for (int i = 0; i < array.Length; i++)
        {
            arrayGameObj[i] = array[i].gameObject;
        }
        targetObjects = new List<GameObject>(arrayGameObj);
    }

    void Update()
    {
        if (targetObjects == null || !targetObjects.Any())
        {
            // No objects in the list, or list is null. Nothing to do.
            // Optionally, you could reset the position or sizeChange here.
            // Debug.LogWarning("Target objects list is null or empty.");
            return;
        }

        // Create a temporary list to hold valid (non-null) GameObjects
        List<GameObject> validObjects = new List<GameObject>();
        foreach (GameObject obj in targetObjects)
        {
            if (obj != null)
            {
                validObjects.Add(obj);
            }
        }

        if (!validObjects.Any())
        {
            // All objects in the original list were null.
            // Debug.LogWarning("No valid (non-null) objects in the target list.");
            return;
        }

        // --- Calculate the average position (center point) ---
        Vector3 sumOfPositions = Vector3.zero;
        foreach (GameObject obj in validObjects)
        {
            sumOfPositions += obj.transform.position;
        }
        transform.position = sumOfPositions / validObjects.Count;

        // --- Calculate the maximum distance between any two objects ---
        if (validObjects.Count < 2)
        {
            // Max distance is 0 if there are fewer than 2 objects
            sizeChange = 0f;
        }
        else
        {
            float maxDistanceSquared = 0f;
            for (int i = 0; i < validObjects.Count; i++)
            {
                for (int j = i + 1; j < validObjects.Count; j++)
                {
                    // Calculate squared distance for efficiency, sqrt once at the end
                    float currentDistanceSquared = (validObjects[i].transform.position - validObjects[j].transform.position).sqrMagnitude;
                    if (currentDistanceSquared > maxDistanceSquared)
                    {
                        maxDistanceSquared = currentDistanceSquared;
                    }
                }
            }
            sizeChange = Mathf.Sqrt(maxDistanceSquared);
        }

        c_ccam.Lens.FieldOfView = Mathf.Lerp(c_ccam.Lens.FieldOfView,Mathf.Clamp(sizeChange * 8,40,100),Time.deltaTime *2f);
        c_ccam.transform.position = new Vector3(Mathf.Lerp(c_ccam.transform.position.x, transform.position.x,Time.deltaTime * 2f), Mathf.Lerp(c_ccam.transform.position.y, transform.position.y,Time.deltaTime * 2f), c_ccam.transform.position.z);
    }

    // Optional: Draw Gizmos in the editor to visualize
    void OnDrawGizmos()
    {
        if (targetObjects == null || !targetObjects.Any()) return;

        List<GameObject> validEditorObjects = new List<GameObject>();
        foreach (var obj in targetObjects)
        {
            if (obj != null) validEditorObjects.Add(obj);
        }

        if (!validEditorObjects.Any()) return;

        // Draw lines from this object (the center) to each target
        Gizmos.color = Color.cyan;
        foreach (GameObject obj in validEditorObjects)
        {
            Gizmos.DrawLine(transform.position, obj.transform.position);
        }

        // Draw a sphere at this object's position (the calculated center)
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.1f);

        // To visualize the max distance: find the two furthest objects
        if (validEditorObjects.Count >= 2)
        {
            GameObject objA = null;
            GameObject objB = null;
            float maxDistSq = -1f;

            for (int i = 0; i < validEditorObjects.Count; i++)
            {
                for (int j = i + 1; j < validEditorObjects.Count; j++)
                {
                    float distSq = (validEditorObjects[i].transform.position - validEditorObjects[j].transform.position).sqrMagnitude;
                    if (distSq > maxDistSq)
                    {
                        maxDistSq = distSq;
                        objA = validEditorObjects[i];
                        objB = validEditorObjects[j];
                    }
                }
            }

            if (objA != null && objB != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(objA.transform.position, objB.transform.position);
            }
        }
    }
}