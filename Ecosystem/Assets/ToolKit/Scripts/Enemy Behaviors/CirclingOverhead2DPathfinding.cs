using UnityEngine;

public class CirclingOverhead2DPathfinding : Overhead2DEnemyPathfinding
{
    public enum AIState
    {
        Wandering,
        Pursuing,
        Circling,
        Attacking,
    }

    [Header("General Settings")]
    [SerializeField] public float attackIntervalChanceBase = 0.3f;
    [ReadOnly] public float attackIntervalChanceMod = 0.3f;

    [SerializeField] public float circleDistanceInterval = 2f;
    [SerializeField] public float attackChanceChangeAmount = 0.1f;

    [SerializeField] string targetTag = "Player";
    [SerializeField] LayerMask groundLayer;
    [SerializeField] float lowHealthThreshold = 0.3f;

    [Header("Ranges")]
    [SerializeField] float rangePassive = 5f;
    [SerializeField] float rangePursuing = 10f;

    [ReadOnly] public float rangeCircleMod = 10f;
    [SerializeField] public float rangeCircleBase = 10f;
    [SerializeField] float rangeWander = 10f;

    [Header("Circling Settings")]
    [SerializeField] float circlingSpeed = 270f; // degrees per second
    [SerializeField] float circlingReverseCooldown = 0.5f;

    [SerializeField] private AIState currentState = AIState.Wandering;
    private Vector2 lastPlayerPos;
    private float currentHealth = 1f; // Replace this with real health system
    private Vector2 currentWanderPoint;
    private bool hasWanderTarget = false;

    private float circlingAngle = 0f;
    private int circlingDirection = 1;
    private float lastGroundTouchTime = -Mathf.Infinity;

    EnemyEmotionManager emotionM;


    private void Awake()
    {
        rangeCircleMod = rangeCircleBase;
        emotionM = GetComponent<EnemyEmotionManager>();
    }

    public override void Update()
    {
        if (playerTransform == null) return;

        pathUpdateTimer += Time.deltaTime;
        if (pathUpdateTimer >= pathUpdateInterval)
        {
            pathUpdateTimer = 0f;

            switch (currentState)
            {
                case AIState.Wandering:
                    PathfindingOverride = false;

                    WanderingUpdate();
                    break;
                case AIState.Pursuing:
                    PathfindingOverride = false;

                    PursuingUpdate();
                    break;
                case AIState.Circling:
                    PathfindingOverride = true;
                    CirclingUpdate();
                    break;
                case AIState.Attacking:
                    PathfindingOverride = false;
                    AttackingUpdate();
                    break;
            }
        }

        if (PathfindingOverride == false)
        {
            HandleMovement();
        }
    }

    private void WanderingUpdate()
    {
        emotionM.UpdateState(currentState);
        if (TargetInLineOfSight(rangePassive))
        {
            currentState = AIState.Pursuing;
            lastPlayerPos = playerTransform.position;
            SetTargetPosition(playerTransform.position);
            hasWanderTarget = false;
        }
        else
        {
            if (!hasWanderTarget || Vector2.Distance(transform.position, currentWanderPoint) < 0.5f)
            {
                currentWanderPoint = (Vector2)transform.position + Random.insideUnitCircle * rangeWander;
                hasWanderTarget = true;
            }

            SetTargetPosition(currentWanderPoint); // This is now always called
        }
    }


    private void PursuingUpdate()
    {
        emotionM.UpdateState(currentState);

        if (TargetInLineOfSight(rangePursuing))
        {
            lastPlayerPos = playerTransform.position;

            float distance = Vector2.Distance(transform.position, playerTransform.position);
            bool lowHealth = currentHealth <= lowHealthThreshold;

            if (distance <= rangeCircleMod && !lowHealth)
            {
                currentState = AIState.Circling;
                circlingAngle = GetAngleToPlayer();
            }
            else
            {
                SetTargetPosition(playerTransform.position);
            }
        }
        else
        {
            float distToLast = Vector2.Distance(transform.position, lastPlayerPos);
            if (distToLast <= 0.5f)
            {
                currentState = AIState.Wandering;
                hasWanderTarget = false;
            }
            else
            {
                SetTargetPosition(lastPlayerPos);
            }
        }
    }

    private void CirclingUpdate()
    {
        emotionM.UpdateState(currentState);

        if (!TargetInLineOfSight(rangePursuing))
        {
            currentState = AIState.Pursuing;
            return;
        }

        // Real circular movement
        circlingAngle += circlingSpeed * Time.deltaTime * circlingDirection;
        float radians = circlingAngle * Mathf.Deg2Rad;
        Vector2 circleOffset = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * rangeCircleMod;
        Vector2 targetPos = (Vector2)playerTransform.position + circleOffset;
        MoveDirectly(targetPos);

        // Raycast check for ground collision
        Vector2 dir = (targetPos - (Vector2)transform.position);
        RaycastHit2D hit = Physics2D.Raycast(transform.position, dir, 1f, groundLayer);
        if (hit.collider != null && Time.time - lastGroundTouchTime > circlingReverseCooldown)
        {
            circlingDirection *= -1;
            lastGroundTouchTime = Time.time;
        }

        // Randomly attack
        if (Random.value < attackIntervalChanceMod)
        {
            currentState = AIState.Attacking;
        }
    }

    private void AttackingUpdate()
    {
        emotionM.UpdateState(currentState);

        if (!TargetInLineOfSight(rangePursuing))
        {
            currentState = AIState.Pursuing;
            return;
        }

        SetTargetPosition(playerTransform.position);

        if (Vector2.Distance(transform.position, playerTransform.position) < 1f)
        {
            // Reset circling angle so enemy runs away to re-enter orbit cleanly
            circlingAngle = GetAngleFromPlayer();

            currentState = AIState.Circling;
        }
    }

    private float GetAngleToPlayer()
    {
        Vector2 dir = (transform.position - playerTransform.position).normalized;
        return Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
    }

    private bool TargetInLineOfSight(float detectionRange)
    {
        float distance = Vector2.Distance(transform.position, playerTransform.position);
        if (distance > detectionRange) return false;

        Vector2 direction = (playerTransform.position - transform.position).normalized;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, distance, groundLayer);

        return hit.collider == null;
    }

    private void MoveDirectly(Vector2 target)
    {
        // Optional: Replace this with direct velocity/transform movement or custom steering
        // For now, we disable pathfinding movement and steer toward the point
        Vector2 dir = (target - (Vector2)transform.position);
        c_mb.MoveInput(new Vector2(Mathf.Clamp(dir.x,-1,1), Mathf.Clamp(dir.y, -1, 1)));
    }

    private float GetAngleFromPlayer()
    {
        Vector2 dir = (playerTransform.position - transform.position).normalized;
        return Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 180f; // point away from player
    }
}
