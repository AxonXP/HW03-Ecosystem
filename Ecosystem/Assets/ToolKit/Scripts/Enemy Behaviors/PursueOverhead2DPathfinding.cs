using UnityEngine;

public class PursueOverhead2DPathfinding : Overhead2DEnemyPathfinding
{
    private enum AIState
    {
        Patrolling,
        Pursuing,
        Surrounding,
        Attacking,
    }

    [SerializeField] string targetTag = "Player";

    [SerializeField] float rangePassive = 5f;
    [SerializeField] float rangePursuing = 10f;

    [SerializeField] float rangeWander = 10f;

    [SerializeField] LayerMask groundLayer;

    private Vector2 lastPlayerPos;
    private AIState currentState = AIState.Patrolling;

    public override void Update()
    {
        pathUpdateTimer += Time.deltaTime;
        if (pathUpdateTimer >= pathUpdateInterval)
        {
            pathUpdateTimer = 0f;
            switch (currentState)
            {
                case AIState.Patrolling:
                    PatrollingUpdate();
                    break;
                case AIState.Pursuing:
                    PursuingUpdate();
                    break;
            }
        }

        HandleMovement();
    }

    private void PatrollingUpdate()
    {

        if (TargetInLineOfSight(rangePassive))
        {
            currentState = AIState.Pursuing;
            lastPlayerPos = playerTransform.position;
            SetTargetPosition(playerTransform.position);
        }
        else
        {
            SetTargetPosition(lastPlayerPos); // Move toward last known location
        }
    }

    private void PursuingUpdate()
    {

        if (TargetInLineOfSight(rangePursuing))
        {
            lastPlayerPos = playerTransform.position;
            SetTargetPosition(playerTransform.position);
        }
        else
        {
            currentState = AIState.Patrolling;
            SetTargetPosition(lastPlayerPos); // Resume to last known location
        }
    }

    private bool TargetInLineOfSight(float detectionRange)
    {
        float distance = Vector2.Distance(transform.position, playerTransform.position);
        if (distance > detectionRange) return false;

        Vector2 direction = (playerTransform.position - transform.position).normalized;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, distance, groundLayer);

        return hit.collider == null; // If nothing blocks the view
    }
}


