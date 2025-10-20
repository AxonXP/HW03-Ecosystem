using System.ComponentModel;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.Collections;
using UnityEditor.Rendering;
using UnityEngine;

public class Platformer2DEnemy : MonoBehaviour
{
    public enum Goals
    {
        Eat, // look for food / eat food if you are near / water
        Fight, // fight another character
        Survive // run away from another charcter / rest
    }

    public enum ActionForGoal
    {
        Thinking, // MAIN ONE THAT BRANCHES OUT
        StartSearch, // wander around until something in sight
        Search, // wander around until something in sight

        WalkingForFood, //to point of interest
        Consume, // wants to consume something(has goalpoint)
        Consuming, //currently consuming (takes time)

        Pursue,
        Attack,

        Flee,
        Rest,
        Hide,
    }

    public enum BaseActions
    {
        GoingToGoalPoint,
        AtGoalPoint,
        Jumping,
        Climbing,
    }

    public BaseActions currentBaseAction;
    public ActionForGoal currentGoalAction;
    public Goals currentGoals;

    private Platformer2DMovementBase c_mb;
    private Rigidbody2D c_rb;

    [ReadOnly] public float healthVal = 100;
    [ReadOnly] public float energyVal = 100;
    [ReadOnly] public float energyUsedWhenMoving = 5;
    [ReadOnly] public float energyUsedWhenJumping = 10;
    [ReadOnly] public float foodVal = 100;
    [ReadOnly] public float waterVal = 100;

    [SerializeField][ReadOnly] Vector2 goalPosition;

    [SerializeField][ReadOnly] Vector2 wallSurround; // x for left, y for right (0 means nothing | 1 means something)

    [SerializeField] Transform GOALPOINT;

    [ReadOnly] public float maxJumpHeight;
    [ReadOnly] public float maxJumpDistance = 5;

    Vector2 jumpPoint;
    float jumpTime;

    float waitTimer;

    bool threat;
    Vector2 moveDirection; // used for inside stuff
    public bool foodNeededOverWater = true;
    GameObject goalObject;
    public float sightDistance;


    private void Start()
    {
        c_mb = GetComponent<Platformer2DMovementBase>();
        c_rb = GetComponent<Rigidbody2D>();
        GetPeaks();
    }

    private void Update()
    {
        goalPosition = GOALPOINT.position;
        UpdateValues();
        GoalActionUpdate();
        WorkTowardGoalPoint();
    }

    private void GetPeaks()
    {
        // Vertical -------------------------------------------------------
        float initialForce = c_mb.m_jumpForce; // f = m*a --> a = f/m
        float initialVelocity = initialForce / c_rb.mass;
        float gravityScale = c_rb.gravityScale * Physics2D.gravity.magnitude;
        // ymax = intial y + (initial vel^2) / (2*g)
        float maxHeight = transform.position.y + (Mathf.Pow(initialVelocity,2)) / (2 * gravityScale);

        maxJumpHeight = maxHeight - transform.position.y;

        // Horizontal
    }

    private bool CheckIfJumpPhysicsWorks()
    {
        return false;
    }

    private void UpdateValues()
    {
        if (currentGoalAction == ActionForGoal.Rest)
        {
            if (energyVal < 100 && foodVal > 0 && waterVal > 0)
            {
                foodVal -= 0.5f * Time.deltaTime;
                waterVal -= 0.5f * Time.deltaTime;
                energyVal += 2 * Time.deltaTime;
            }
            else if (energyVal < 100 && foodVal < 0 && waterVal > 0)
            {
                waterVal -= 1 * Time.deltaTime;
                energyVal += 2 * Time.deltaTime;
            }
            else if (energyVal < 100 && foodVal > 0 && waterVal < 0)
            {
                foodVal -= 1 * Time.deltaTime;
                energyVal += 2* Time.deltaTime;
            }
        }
        else
        {
            if (energyVal < 100 && foodVal > 0 && waterVal > 0)
            {
                foodVal -= 1 * Time.deltaTime;
                waterVal -= 1 * Time.deltaTime;
                energyVal += 1 * Time.deltaTime;
            }
            else if (energyVal < 100 && foodVal < 0 && waterVal > 0)
            {
                waterVal -= 2 * Time.deltaTime;
                energyVal += 1 * Time.deltaTime;
            }
            else if (energyVal < 100 && foodVal > 0 && waterVal < 0)
            {
                foodVal -= 2 * Time.deltaTime;
                energyVal += 1 * Time.deltaTime;
            }
        }
    }

    private void WorkTowardGoalPoint()
    {
        switch(currentBaseAction)
        {
            case BaseActions.GoingToGoalPoint:
                energyVal -= Time.deltaTime * 2;
                if (Mathf.Abs(transform.position.x - goalPosition.x) < 0.1f)
                {
                    currentBaseAction = BaseActions.AtGoalPoint;
                    print("at Point");
                }
                else if (transform.position.y - 1 > goalPosition.y) // below
                {

                }
                else if (transform.position.y + 1 < goalPosition.y) // above
                {
                    jumpPoint = CheckIfCanJump();
                    if (jumpPoint != Vector2.zero && c_mb.ss_isGrounded)
                    {
                        JumpToPoint(jumpPoint);
                        energyVal -= 5;
                    }
                    else
                    {
                        c_mb.MoveInput(Vector2.right * -Mathf.Sign(transform.position.x - goalPosition.x)); // Move toward goal
                    }
                }
                else // about the same level
                {
                    c_mb.MoveInput(Vector2.right * -Mathf.Sign(transform.position.x - goalPosition.x)); // Move toward goal
                }
                break;

            case BaseActions.Jumping:
                CheckWhileJumping(jumpPoint);
                break;

            case BaseActions.AtGoalPoint:
                energyVal -= Time.deltaTime * 1f;
                //AtGoalPoint();
                c_mb.MoveInput(Vector2.zero);
                break;
        }
    }

    

    private void GoalActionUpdate()
    {
        switch (currentGoalAction)
        {
            case ActionForGoal.Thinking:
                if (threat)
                {

                }
                else
                {
                    if (foodVal > 70 && waterVal > 70)
                    {
                        currentGoals = Goals.Survive;
                        currentGoalAction = ActionForGoal.StartSearch;
                    }
                    else
                    {
                        currentGoals = Goals.Eat;
                        currentGoalAction = ActionForGoal.StartSearch;
                    }
                }
                break;

            case ActionForGoal.StartSearch:
                goalPosition = transform.position;
                if (moveDirection == Vector2.left)
                {
                    moveDirection = Vector2.right;
                }
                else if (moveDirection == Vector2.right)
                {
                    moveDirection = Vector2.left;
                }
                else
                {
                    moveDirection = Vector2.right;
                }

                for (int i = 0; true; i++)
                {
                    Vector2 temp = goalPosition + moveDirection * i;
                    print(temp);
                    if (Physics2D.Raycast(temp, moveDirection, 0.1f, c_mb.lm_ground))
                    {
                        GOALPOINT.position = goalPosition + moveDirection * (i - 1);
                        goalPosition = GOALPOINT.position;
                        print("Goal: " + goalPosition + "| iteraction: " + i);
                        break;
                    }
                }
                goalPosition = GOALPOINT.position;
                currentGoalAction = ActionForGoal.Search;
                currentBaseAction = BaseActions.GoingToGoalPoint;
                print("Move dir" + moveDirection);
                break;

            case ActionForGoal.Search:

                if (currentGoals == Goals.Survive)
                {
                    //difference between survive sleep and survive run
                }
                else if (currentGoals == Goals.Eat)
                {
                    if (foodNeededOverWater)
                    {
                        List<GameObject> possibleFood = FindObjectsOverlap("Food", sightDistance);
                        foreach (GameObject x in possibleFood)
                        {
                            if (!Physics2D.Raycast(transform.position, x.transform.position - transform.position, (x.transform.position - transform.position).magnitude, c_mb.lm_ground))
                            {
                                //the object is actually in sight and not blocked by ground
                                print("Saw " + x.name);
                                goalObject = x;
                                GOALPOINT.transform.position = x.transform.position;
                                currentGoalAction = ActionForGoal.WalkingForFood;
                                break;
                            }
                        }
                    }
                    else
                    {
                        List<GameObject> possibleFood = FindObjectsOverlap("Water", sightDistance);
                        foreach (GameObject x in possibleFood)
                        {
                            if (!Physics2D.Raycast(transform.position, x.transform.position - transform.position, (x.transform.position - transform.position).magnitude, c_mb.lm_ground))
                            {
                                //the object is actually in sight and not blocked by ground
                                print("Saw " + x.name);
                                goalObject = x;
                                GOALPOINT.transform.position = x.transform.position;
                                currentGoalAction = ActionForGoal.WalkingForFood;
                                break;
                            }
                        }
                    }
                }

                if (currentBaseAction == BaseActions.AtGoalPoint)
                {
                    currentGoalAction = ActionForGoal.StartSearch;
                    print("reached goal changing search path");
                }
                break;

            case ActionForGoal.Consume:

                GameObject obj = FindObjectOverlap("Food", 1f);
                FoodScript fs = obj.GetComponent<FoodScript>();
                fs.Consume(ref foodVal, ref waterVal);
                //waitTimer = fs.consumeTime;
                currentGoalAction = ActionForGoal.Consuming;
                break;
            case ActionForGoal.Consuming:

                waitTimer -= Time.deltaTime;
                if (waitTimer <= 0)
                {
                    GameObject newobj = FindObjectOverlap("Food", 1f);
                    FoodScript newfs = newobj.GetComponent<FoodScript>();
                    if (newfs.amountEatsStored > 0 && (foodVal < 80 || waterVal < 80))
                    {
                        currentGoalAction = ActionForGoal.Consume;
                    }
                    else
                    {
                        currentGoalAction = ActionForGoal.Thinking;
                    }
                }
                break;

            case ActionForGoal.WalkingForFood:
                if (currentBaseAction == BaseActions.AtGoalPoint)
                {
                    currentGoalAction = ActionForGoal.Consume;
                }
                break;
        }
    }

    private List<GameObject> FindObjectsOverlap(string tag , float radius)
    {
        Collider2D[] array = Physics2D.OverlapCircleAll(transform.position,radius);
        List<GameObject> list = new List<GameObject>();
        foreach (Collider2D x in array)
        {
            if(x.tag == tag)
            {
                list.Add(x.gameObject);
            }
        }
        return list;
    }
    private List<GameObject> FindObjectsOverlap(LayerMask layer , float radius)
    {
        Collider2D[] array = Physics2D.OverlapCircleAll(transform.position,radius,layer);
        List<GameObject> list = new List<GameObject>();
        foreach (Collider2D x in array)
        {
            list.Add(x.gameObject);
        }
        return list;
    }
    private GameObject FindObjectOverlap(string tag, float radius)
    {
        Collider2D[] array = Physics2D.OverlapCircleAll(transform.position, radius);
        foreach (Collider2D x in array)
        {
            if (x.tag == tag)
            {
                return x.gameObject;
            }
        }
        return null;
    }

    private void UpdateGoalPoint()
    {

    }

    private Vector2 CheckWallSurround()
    {
        Vector2 temp = Vector2.zero;
        if (Physics2D.Raycast(transform.position, Vector2.right, 1, c_mb.lm_ground))
            temp.y = 1;
        if (Physics2D.Raycast(transform.position, Vector2.left, 1, c_mb.lm_ground))
            temp.x = 1;
        return temp; // x is left | y is right
    }

    private LayerMask CheckGroundAhead() // check ground on floor ahead
    {
        return 0;
    }

    private Vector2 CheckIfCanJump() // returns the point it can jump to
    {
        Vector2 jumpToPoint = Vector2.zero;
        Vector2 raycastDirection = Vector2.right;
        for (int i = 0; i < 30; i++) // i is degrees
        {
            Quaternion rotation = Quaternion.AngleAxis(i * -Mathf.Sign(transform.position.x - goalPosition.x), Vector3.forward);
            Quaternion previousRotation = Quaternion.AngleAxis((i-1) * -Mathf.Sign(transform.position.x - goalPosition.x), Vector3.forward);

            Vector2 direction = rotation * (raycastDirection * -Mathf.Sign(transform.position.x - goalPosition.x));
            Vector2 previousDirection = previousRotation * (raycastDirection * -Mathf.Sign(transform.position.x - goalPosition.x));

            if (Physics2D.Raycast(transform.position, previousDirection, c_mb.m_movementSpeed, c_mb.lm_ground) && // if old cast hits ground
                Physics2D.Raycast(transform.position, direction, c_mb.m_movementSpeed, c_mb.lm_ground)) // if new cast doesn't hit ground
            {
                Vector2 hitPoint = Physics2D.Raycast(transform.position, direction, c_mb.m_movementSpeed, c_mb.lm_ground).point;
                for(float j = 0.1f; (j + hitPoint.y) - transform.position.y < maxJumpHeight; j += 0.1f) // move up from hit to see if it is a platform
                {
                    if (!Physics2D.OverlapPoint(hitPoint + Vector2.up * j, c_mb.lm_ground)) // move until not hitting ground (WE CAN JUMP THERE VERT)
                    {
                        jumpToPoint.y = j + hitPoint.y;

                        for(float k = 0f; k - transform.position.x < maxJumpDistance; k += -0.1f * -Mathf.Sign(transform.position.x - goalPosition.x))
                        {
                            if(!Physics2D.OverlapPoint(hitPoint + Vector2.right * k, c_mb.lm_ground)) // move until not hiting ground (find edge)
                            {
                                jumpToPoint.x = k + hitPoint.x;

                                // final clean up (we now have jumpToPoint as the edge of a platform)

                                jumpToPoint.x += transform.localScale.x / 2; // move the point so it centers the character to the platform
                                print(jumpToPoint);
                                return jumpToPoint;
                            }
                        }
                    }
                }
            }
        }
        return Vector2.zero;
    }

    private void JumpToPoint(Vector2 point)
    {
        currentBaseAction = BaseActions.Jumping;
        if (Mathf.Abs(point.x - transform.position.x) < maxJumpDistance / 2)
        {
            c_mb.JumpInput(1);
            StartCoroutine(MoveOnceAtGoalY(point));
        }
        else{
            c_mb.JumpInput(1);
            c_mb.MoveInput(Vector2.right * -Mathf.Sign(transform.position.x - point.x));
        }

    }

    private void CheckWhileJumping(Vector2 landPoint)
    {
        jumpTime += Time.deltaTime;
        if (c_mb.ss_isGrounded && jumpTime > 0.2f)
        {
            jumpTime = 0;
            currentBaseAction = BaseActions.GoingToGoalPoint;
        }
        else if(Mathf.Abs(transform.position.x - landPoint.x) < 0.5f)
        {
            print("above landingPoint: " + landPoint);
            c_mb.JumpInput(0);
            c_mb.MoveInput(Vector2.zero);
        }
    }

    IEnumerator MoveOnceAtGoalY(Vector2 point)
    {
        yield return new WaitUntil(() => transform.position.y > point.y);
        c_mb.MoveInput(Vector2.right * -Mathf.Sign(transform.position.x - goalPosition.x));
    }
}
