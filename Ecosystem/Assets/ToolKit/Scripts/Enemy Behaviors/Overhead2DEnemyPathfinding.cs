using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(Overhead2DMovementBase))]
public class Overhead2DEnemyPathfinding : MonoBehaviour
{
    public List<Vector3> pathVectorList = null;
    public int currentPathIndex = 0;
    public Overhead2DMovementBase c_mb;
    public Transform playerTransform;
    public float pathUpdateTimer = 0f;
    public float pathUpdateInterval = 0.1f; // Update path every 1 second

    public bool PathfindingOverride = false;

    public Transform target;
    public float rotationSpeed = 200f;

    public virtual void Start()
    {
        c_mb = GetComponent<Overhead2DMovementBase>();

        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }

    public virtual void Update()
    {
        pathUpdateTimer += Time.deltaTime;

        // Only update the path at intervals
        if (pathUpdateTimer >= pathUpdateInterval)
        {
            pathUpdateTimer = 0f;
            SetTargetPosition(playerTransform.position);
        }

        HandleMovement();

        //FOR VIDEO
        Vector2 direction = target.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle - 90);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    public void HandleMovement()
    {
        if (pathVectorList != null && currentPathIndex < pathVectorList.Count)
        {
            Vector3 targetPosition = pathVectorList[currentPathIndex];

            if (Vector3.Distance(transform.position, targetPosition) > 0.2f) // Smaller threshold
            {
                //Debug.Log("Far");
                Vector2 moveDir = (targetPosition - transform.position);
                //print("move");
                c_mb.MoveInput(moveDir.normalized);
            }
            else //if(!enemyScript.shooterEnemy)
            {
                //Debug.Log("Close");
                currentPathIndex++;

                // Stop if reached the end of the path
                if (currentPathIndex >= pathVectorList.Count)
                {
                    //print("stopMove");
                    StopMoving();
                }


            }
        }
    }

    public void StopMoving()
    {
        pathVectorList = null;
        c_mb.MoveInput(Vector2.zero);
    }

    public void SetTargetPosition(Vector3 targetPosition)
    {
        pathVectorList = Pathfinding.Instance.FindPath(transform.position, targetPosition);

        if (pathVectorList != null && pathVectorList.Count > 0)
        {
            currentPathIndex = 0; // Start from the first node
            pathVectorList.RemoveAt(0); // Remove starting position
        }
    }
}
