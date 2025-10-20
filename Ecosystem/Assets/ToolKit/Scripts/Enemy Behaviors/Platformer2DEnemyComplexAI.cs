using System;
using System.Collections;
using System.Collections.Generic;
using SaintsField;
using SaintsField.Playa;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Assertions.Must;

public class Platformer2DEnemyComplexAI : MonoBehaviour
{
    public enum Goal
    {
        Eat,
        Drink,
        Rest,
        Fight,
        Flee,
    }

    public enum Plan
    {
        Think, // base plan - distributes and affects goals and plan
        Search, // makes the character wander and collects objects of interest

        Pursue, // go to goal quickly
        Meander, // go to goal normally
        Interacting,
        None,
    }

    public enum Action
    {
        GoingToGoal,
        AtGoal,
        Jumping,
        Resting,
        GoHigherGround,
        GetToLowerGround,
    }

    [System.Serializable]
    public struct States
    {
        [LayoutStart("States", ELayout.FoldoutBox)]
        public Goal goal;
        public Plan plan;
        public Action action;
        [LayoutEnd]
        [LayoutStart("Core", ELayout.FoldoutBox)]
        [SaintsField.ReadOnly][RichLabel("Health")] public float healthVal;
        [ReadOnly] public float energyVal;
        [LayoutEnd]
        [LayoutStart("Food", ELayout.FoldoutBox)]
        [ReadOnly] public float foodVal;
        [ReadOnly] public float waterVal;
        [LayoutEnd]
        [LayoutStart("Trackers", ELayout.FoldoutBox)]
        [ReadOnly] public Vector2 goalPoint; // having 
        [ReadOnly] public Vector2 searchDirection;
        [ReadOnly] public GameObject objectOfInterest;
        public List<GameObject> objectMemory;
        public List<Vector2> visitMemory;
        [ReadOnly] public float searchTime;
        [ReadOnly] public float searchHits;
        [ReadOnly] public Vector2 pathFindingDirection;
        [ReadOnly] public float pathFindingAttempts;
        [ReadOnly] public Vector2 pathFindingPoint;
        [ReadOnly] public float pathFindingTime;
        [ReadOnly] public float walkTooTime;
        [ReadOnly] public float walkTooFailureTime;
        [LayoutEnd]
        [LayoutStart("Jumping", ELayout.FoldoutBox)]
        [ReadOnly] public float maxJumpHeight;
        [ReadOnly] public float maxJumpDistance;
        [ReadOnly] public float jumpTime;
        [ReadOnly] public Vector2 jumpToPoint;
        [ReadOnly] public float interactionTime;
    }

    
    
    [System.Serializable]
    public struct Modifiers
    {
        [LayoutStart("Core", ELayout.FoldoutBox)]
        public float maxHealthVal;
        public float maxEnergyVal;
        [LayoutEnd]
        [LayoutStart("Consumables", ELayout.FoldoutBox)]
        public float maxFoodVal;
        public float maxWaterVal;
        [LayoutEnd]
        [LayoutStart("Energy", ELayout.FoldoutBox)]
        public float energyUsedWhenIdle;
        public float energyUsedWhenMoving;
        public float energyUsedWhenJumping;
        public float energyUsedWhenResting;
        [LayoutStart("./EnergyGain", ELayout.FoldoutBox)]
        [RichLabel("Energy Gain")] public float energyGainBase;
        [RichLabel("Food Loss")]public float foodConsumptionBase;
        [LayoutStart("./Resting", ELayout.FoldoutBox)]
        [RichLabel("Energy Gain")]public float energyGainedWhileResting;
        [RichLabel("Food Loss")]public float foodConsumptionWhileResting;
        [LayoutEnd]
        [LayoutEnd]
        [LayoutEnd]
        [LayoutStart("Searching", ELayout.FoldoutBox)]
        public LayerMask interactableLayer;
        public float sightDistance;
        public float maxFallDistance;
        public float pathFindingTime;
        [LayoutEnd]

        [LayoutStart("Tags", ELayout.FoldoutBox)]
        [Tag][RichLabel("Food")] public string foodTag;
        [Tag][RichLabel("Water")] public string waterTag;
        [Tag][RichLabel("Den")] public string denTag;
    }

    [System.Serializable]
    public struct Components
    {
        [Header("Base Components")]
        [ReadOnly] public Platformer2DMovementBase mb;
        [ReadOnly] public Rigidbody2D rb; 
        public GameObject goalPointTest; 
    }

    //VARIABLES STRUCT CREATION
    [SerializeField][SaintsRow][RichLabel("States")] public States S;
    [SerializeField][SaintsRow][RichLabel("Modifiers")] public Modifiers M;
    [SerializeField][SaintsRow][RichLabel("Components")] public Components C;

    #region START
    void Start()
    {
        ComponentGrab();
        VariableSet();
        GetPeaks();
    }

    void ComponentGrab()
    {
        C.mb = GetComponent<Platformer2DMovementBase>();
        C.rb = GetComponent<Rigidbody2D>();
    }

    void VariableSet()
    {
        S.healthVal = M.maxHealthVal;
        S.energyVal = M.maxEnergyVal;
        S.foodVal = M.maxFoodVal;
        S.waterVal = M.maxWaterVal;
    }
    #endregion

    #region TOOLS
    // Uses overlap circle to find one object
    private GameObject FindObjectOverlap(LayerMask layer, string tag, float radius)
    {
        Collider2D[] array = Physics2D.OverlapCircleAll(transform.position, radius, layer);
        foreach (Collider2D x in array)
        {
            if (x.tag == tag)
            {
                return x.gameObject;
            }
        }
        return null;
    }
    // Uses overlap circle to find one all objects of layer
    private List<GameObject> FindObjectsOverlap(LayerMask layer, float radius)
    {
        Collider2D[] array = Physics2D.OverlapCircleAll(transform.position, radius, layer);
        List<GameObject> list = new List<GameObject>();
        foreach (Collider2D x in array)
        {
            if(!SomethingInDir(transform.position,C.mb.lm_ground,x.transform.position - transform.position,Vector2.Distance(transform.position,x.transform.position)))
                list.Add(x.gameObject);
        }
        return list;
    }
    // Uses overlap circle to find one all objects of layer AND tag (overload)
    private List<GameObject> FindObjectsOverlap(LayerMask layer, string tag, float radius)
    {
        Collider2D[] array = Physics2D.OverlapCircleAll(transform.position, radius, layer);
        List<GameObject> list = new List<GameObject>();
        foreach (Collider2D x in array)
        {
            if (x.tag == tag)
            {
                list.Add(x.gameObject);
            }
        }
        return list;
    }
    // Checks for something in direction given
    private bool SomethingInDir(Vector2 position, LayerMask layer, Vector2 direction, float distance)
    {
        if (Physics2D.Raycast(position, direction, distance, layer))
            return true;
        else
            return false;
    }
    // Checks for something in direction given (overload to return GameObject as well)
    private bool SomethingInDir(Vector2 position, LayerMask layer, Vector2 direction, float distance, out GameObject something)
    {
        RaycastHit2D hit = Physics2D.Raycast(position, direction, distance, layer);
        something = null;
        if (hit)
        {
            something = hit.collider.gameObject;
            return true;
        }
        else
            return false;
    }
    #endregion

    #region PHYSICS
    private void GetPeaks()
    {
        // Vertical -------------------------------------------------------
        float initialForce = C.mb.m_jumpForce; // f = m*a --> a = f/m
        float initialVelocity = initialForce / C.rb.mass; // vertical velocity
        float gravityScale = C.rb.gravityScale * Physics2D.gravity.magnitude;

        // ymax = initial y + (v^2)/(2*g)
        float maxHeight = transform.position.y + (Mathf.Pow(initialVelocity, 2)) / (2 * gravityScale);
        S.maxJumpHeight = maxHeight - transform.position.y;

        // Horizontal -----------------------------------------------------
        // total air time = (2 * v_y) / g
        float totalAirTime = (2 * initialVelocity) / gravityScale * Physics2D.gravity.magnitude;

        float horizontalSpeed = C.mb.m_movementSpeed;

        // distance = horizontal speed * air time
        float maxDistance = horizontalSpeed;

        S.maxJumpDistance = maxDistance; // store it if you have a variable for it
    }
    #endregion

    void Update()
    {
        PlanThinkOverride();
        EnergyUpdate(); // lose energy (depending on action state)
        MovementUpdate(); // updates action state (path finding)
        PlanUpdate(); // updates plan & goal & action states (the juice)
        MetabolismUpdate(); // gain energy (converts food to energy) (depending on action state)
    }

    void PlanUpdate()
    {
        print(S.plan);
        switch (S.plan)
        {
            case Plan.Think:
                PlanThink();
                break;
            case Plan.Search:
                PlanSearch();
                break;
            case Plan.Meander:
                S.walkTooTime -= Time.deltaTime;
                if(S.action == Action.AtGoal)
                {
                    Entity entity = S.objectOfInterest.GetComponent<Entity>();
                    S.plan = Plan.Interacting;
                    S.interactionTime = entity.timeToInteract;
                    entity.Interact(this);
                }
                break;
            case Plan.Pursue:

                break;
            case Plan.Interacting:
                S.interactionTime -= Time.deltaTime;
                if(S.interactionTime < 0)
                {
                    if(S.objectOfInterest == null)
                    {
                        S.plan = Plan.Think;
                        return;
                    }
                    FoodScript entity = S.objectOfInterest.GetComponent<FoodScript>();
                    if (entity != null && entity.gameObject.tag == M.waterTag && entity.amountEatsStored > 0 && S.waterVal < M.maxWaterVal)
                    {
                        S.plan = Plan.Meander;
                        return;
                    }
                    else if(entity != null && entity.gameObject.tag == M.foodTag && entity.amountEatsStored > 0 && S.foodVal < M.maxFoodVal)
                    {
                        S.plan = Plan.Meander;
                        return;
                    }
                    S.plan = Plan.Think;
                }
                break;

            case Plan.None:

                break;
        }
    }

    #region  PLANS
    void PlanThink()
    {
        Goal previousGoal = S.goal;
        if (false)
        {

        }
        else
        {
            if (S.foodVal > M.maxFoodVal * 3 / 4 && S.waterVal > M.maxWaterVal * 3 / 4 // has sufficient food and water
                || S.energyVal < 2 / 4 * M.maxEnergyVal // low on energy
                || S.healthVal < 2 / 4 * M.maxHealthVal) // low on health 
            {
                S.goal = Goal.Rest;
            }
            else if (S.foodVal < S.waterVal) // needs food
            {
                S.goal = Goal.Eat;
            }
            else // needs water
            {
                S.goal = Goal.Drink;
            }
        }

        if (previousGoal != S.goal)
        {
            //look through memory to see if there is one close
            switch (S.goal)
            {
                case Goal.Drink:
                    foreach (GameObject x in S.objectMemory)
                    {
                        if (x.tag == M.waterTag && Vector2.Distance(transform.position, x.transform.position) < M.sightDistance)
                        {
                            S.goalPoint = x.transform.position;
                            S.objectOfInterest = x;
                            S.action = Action.GoingToGoal;
                            S.plan = Plan.Meander;
                            return;
                        }
                    }
                    break;
                case Goal.Eat:
                    foreach (GameObject x in S.objectMemory)
                    {
                        if (x.tag == M.foodTag && Vector2.Distance(transform.position, x.transform.position) < M.sightDistance)
                        {
                            S.goalPoint = x.transform.position;
                            S.objectOfInterest = x;
                            S.action = Action.GoingToGoal;
                            S.plan = Plan.Meander;
                            return;
                        }
                    }
                    break;
                case Goal.Rest:
                    foreach (GameObject x in S.objectMemory)
                    {
                        if (x.tag == M.denTag && Vector2.Distance(transform.position, x.transform.position) < M.sightDistance)
                        {
                            S.goalPoint = x.transform.position;
                            S.objectOfInterest = x;
                            S.action = Action.GoingToGoal;
                            S.plan = Plan.Meander;
                            return;
                        }
                    }
                    break;
            }
            // if not start searching
            StartSearch();
        }
    }
    
    void PlanThinkOverride()
    {
        Goal previousGoal = S.goal;
        if (false)
        {

        }
        else
        {
            if (S.energyVal < 1 / 4 * M.maxEnergyVal // low on energy
                || S.healthVal < 1 / 4 * M.maxHealthVal) // low on health 
            {
                S.goal = Goal.Rest;
            }
            else if (S.foodVal < M.maxFoodVal * 1/4) // needs food
            {
                S.goal = Goal.Eat;
            }
            else if(S.waterVal < M.maxWaterVal * 1/4) // needs water
            {
                S.goal = Goal.Drink;
            }
        }
        if (previousGoal != S.goal)
        {
            StartSearch();
        }
    }
    void StartSearch() //preamble before plan state is search (needs to set up stuff for it)
    {
        Vector2 tempGoalPoint = transform.position;

        // CHOOSE A DIRECTION
        if (S.searchDirection == Vector2.left)
        {
            S.searchDirection = Vector2.right;
        }
        else if (S.searchDirection == Vector2.right)
        {
            S.searchDirection = Vector2.left;
        }
        else
        {
            S.searchDirection = Vector2.right;
        }

        //
        float jumpDistance = 0;
        Vector2 startJumpPos = Vector2.zero;
        for (int i = 0; i < M.sightDistance * 3; i++)
        {
            Vector2 temp = tempGoalPoint + S.searchDirection * i;
            print(temp);
            if (!SomethingInDir(temp, C.mb.lm_ground, Vector2.down, 1f)) // if no ground underneath
            {
                Vector2 previousPoint = tempGoalPoint + S.searchDirection * (i - 1);
                if (S.visitMemory.Contains(previousPoint.Round(0))) //visited before (go beyond)
                {
                    print("startJump at: " + temp);
                    jumpDistance++;
                    startJumpPos = temp;
                }
                else if (!SomethingInDir(previousPoint, C.mb.lm_ground, Vector2.down, 1f)) //jumping, keep going
                {
                    //lets go beyond
                    print("continue jump at: " + temp);
                    jumpDistance++;
                }
                else //not visited, lets go
                {
                    print("go to new point: " + previousPoint);
                    tempGoalPoint = previousPoint;
                    break;
                }

                if (jumpDistance > S.maxJumpDistance) // cannot jump that distance, lets try the other way
                {
                    //try drop down
                    jumpDistance = 0;
                    Vector2 tempTemp = startJumpPos + S.searchDirection; // the temp of temp, resets it to the startjumppos (last time ground was contacted) + 1 so first section off ground
                    for (int j = 0; j < M.maxFallDistance; j++)
                    {
                        print("checking for fall from no ground");
                        if (SomethingInDir(tempTemp + Vector2.down * j, C.mb.lm_ground, Vector2.down, 1f))
                        {
                            tempGoalPoint = tempTemp + Vector2.down * j;
                            break;
                        }
                    }
                    print(tempGoalPoint);
                    break;
                }
            }
            else if (SomethingInDir(temp, C.mb.lm_ground, S.searchDirection, 0.1f)) //ground in the way
            {
                Vector2 previousPoint = tempGoalPoint + S.searchDirection * (i - 1);
                if (jumpDistance > 0) // has to jump to get to location
                {
                    Vector2 tempTemp = temp;
                    for (int j = 0; j < S.maxJumpHeight; j++)
                    {
                        print("going to top of wall");
                        tempTemp += Vector2.up;
                        if (!SomethingInDir(tempTemp, C.mb.lm_ground, S.searchDirection, 0.1f))
                        {
                            Vector2 jumpToPoint = CheckIfCanJumpUp(tempTemp);
                            if (jumpToPoint != Vector2.zero && CanJumpToBeyond(startJumpPos, jumpToPoint))
                            {
                                tempGoalPoint = jumpToPoint;
                                break;
                            }
                        }
                    }
                    if (tempGoalPoint != (Vector2)transform.position)
                    {
                        print("jumping onto wall" + tempGoalPoint);
                        break;
                    }
                    // couldn't jump to wall so try something else
                    jumpDistance = 0;
                    tempTemp = startJumpPos + S.searchDirection; // the temp of temp, resets it to the startjumppos (last time ground was contacted) + 1 so first section off ground
                    for (int j = 0; j < M.maxFallDistance; j++)
                    {
                        print("checking for fall from ground in way");
                        if (SomethingInDir(tempTemp + Vector2.down * j, C.mb.lm_ground, Vector2.down, 1f))
                        {
                            tempGoalPoint = tempTemp + Vector2.down * j;
                            break;
                        }
                    }
                    if (tempGoalPoint != (Vector2)transform.position)
                    {
                        print(tempGoalPoint);
                        break;
                    }
                    print("end break");
                    break;
                }
                else // doesn't have to jump
                {
                    print("doesn't have to jump");
                    if (S.visitMemory.Contains(previousPoint.Round(0))) // go beyond
                    {
                        Vector2 tempTemp = temp;
                        for (int j = 0; j < S.maxJumpHeight; j++)
                        {
                            print("going to top of wall");
                            tempTemp += Vector2.up;
                            print("testJumpPoint" + tempTemp);
                            if (!SomethingInDir(tempTemp, C.mb.lm_ground, S.searchDirection, 0.1f))
                            {
                                print("made it inner");
                                Vector2 jumpToPoint = CheckIfCanJumpUp(tempTemp - Vector2.up);
                                startJumpPos = previousPoint;
                                print(jumpToPoint);
                                print(CanJumpToBeyond(startJumpPos, jumpToPoint));
                                print("made it to last check");
                                tempGoalPoint = tempTemp;
                                break;
                            }
                        }

                        if (tempGoalPoint != (Vector2)transform.position)
                        {
                            print("jumping onto wall" + tempGoalPoint);
                            break;
                        }
                        else
                        {
                            print("cant jump to top of wall :(");
                            tempGoalPoint = previousPoint;
                            break;
                        }
                    }
                    else
                    {
                        print("not visited lets go");
                        tempGoalPoint = previousPoint;
                        break;
                    }
                }
            }
            else if (SomethingInDir(temp, C.mb.lm_ground, Vector2.down, 1f) && jumpDistance > 0) // jumping and there is ground ahead
            {
                print("jumping and ground ahead go to: " + temp);
                
                tempGoalPoint = temp;
                break;
            }
        }
        S.goalPoint = tempGoalPoint;
        S.searchTime = 0;
        S.searchHits = 0;
        S.action = Action.GoingToGoal;
        S.plan = Plan.Search;
    }
    void PlanSearch()
    {
        if (Mathf.Floor(S.searchTime) == S.searchHits)
        {
            S.searchHits++;
            foreach (GameObject x in FindObjectsOverlap(M.interactableLayer, M.sightDistance))
            {
                if (!S.objectMemory.Contains(x)) // if not in memory
                    S.objectMemory.Add(x); // add it to memory

                if (x.tag == M.denTag && S.goal == Goal.Rest) // wants rest and find den
                {
                    S.objectOfInterest = x;
                    S.goalPoint = S.objectOfInterest.transform.position;
                    S.plan = Plan.Meander;
                    return;
                }
                else if (x.tag == M.waterTag && S.goal == Goal.Drink) // wants water and find water
                {
                    S.objectOfInterest = x;
                    S.goalPoint = S.objectOfInterest.transform.position;
                    S.plan = Plan.Meander;
                    return;
                }
                else if (x.tag == M.foodTag && S.goal == Goal.Eat) // wants food and finds water
                {
                    S.objectOfInterest = x;
                    S.goalPoint = S.objectOfInterest.transform.position;
                    S.plan = Plan.Meander;
                    return;
                }
            }
        }
        if (S.action == Action.AtGoal)
        {
            if(!S.visitMemory.Contains(S.goalPoint.Round(0)))
                S.visitMemory.Add(S.goalPoint.Round(0));
            StartSearch();
        }
        S.searchTime += Time.deltaTime;
    }
    #endregion

    void MovementUpdate() // add below pathfinding
    {
        switch(S.action)
        {
            case Action.GoingToGoal:
                if (Mathf.Abs(transform.position.x - S.goalPoint.x) < 1f && Mathf.Abs(transform.position.y - S.goalPoint.y) < 1f)
                {
                    S.action = Action.AtGoal;
                    print("at Point");
                }
                else if (transform.position.y - 1 > S.goalPoint.y) // below
                {
                    if (Mathf.Abs(S.goalPoint.x - transform.position.x) < 0.1 && C.rb.linearVelocityY > -1)
                    {
                        S.pathFindingPoint = transform.position;
                        S.pathFindingDirection = Vector2.zero;
                        S.pathFindingTime = M.pathFindingTime;
                        S.action = Action.GetToLowerGround;
                    }
                    else
                    {
                        C.mb.MoveInput(Vector2.right * -Mathf.Sign(transform.position.x - S.goalPoint.x));
                    }
                }
                else if (transform.position.y + 1 < S.goalPoint.y) // above
                {
                    if (Mathf.Abs(transform.position.y - S.goalPoint.y) <= S.maxJumpHeight) // can jump to that height
                    {
                        S.jumpToPoint = CheckIfCanJumpUp();
                        if (S.jumpToPoint != Vector2.zero && C.mb.ss_isGrounded)
                        {
                            JumpToPoint(S.jumpToPoint);
                        }
                        else
                        {
                            C.mb.MoveInput(Vector2.right * -Mathf.Sign(transform.position.x - S.goalPoint.x)); // Move toward goal
                        }
                    }
                    else // cannot jump to that height, gotta go higher ground
                    {
                        S.pathFindingPoint = transform.position;
                        S.pathFindingDirection = Vector2.zero;
                        S.pathFindingTime = M.pathFindingTime;
                        S.action = Action.GoHigherGround;
                    }
                }
                else // about the same level
                {
                    C.mb.MoveInput(Vector2.right * -Mathf.Sign(transform.position.x - S.goalPoint.x)); // Move toward goal
                    if(!SomethingInDir((Vector2)transform.position + Vector2.right * -Mathf.Sign(transform.position.x - S.goalPoint.x), C.mb.lm_ground, Vector2.down, 1f)
                        && Mathf.Abs(transform.position.x - S.goalPoint.x) > 1)
                    {
                        Vector2 jumpToPoint = Vector2.zero;
                        for (int i = 1; i < S.maxJumpDistance; i++)
                        {
                            if (SomethingInDir((Vector2)transform.position + Vector2.right * i * -Mathf.Sign(transform.position.x - S.goalPoint.x), C.mb.lm_ground, Vector2.down, 1f))
                            {
                                jumpToPoint = (Vector2)transform.position + (Vector2.right * i * -Mathf.Sign(transform.position.x - S.goalPoint.x));
                                break;
                            }
                        }
                        S.jumpToPoint = jumpToPoint;
                        JumpToPoint(jumpToPoint);
                    }
                }
                break;

            case Action.Jumping:
                CheckWhileJumping(S.jumpToPoint);
                break;

            case Action.AtGoal:
                C.mb.MoveInput(Vector2.zero);
                break;
            case Action.Resting:
                C.mb.MoveInput(Vector2.zero);
                break;
            case Action.GoHigherGround:
                if (Mathf.Abs(transform.position.y - S.goalPoint.y) <= S.maxJumpHeight && transform.position.y + 1 < S.goalPoint.y) // can jump to that height
                {
                    S.action = Action.GoingToGoal;
                }
                else // cannot jump to that height, gotta go higher ground
                {
                    if (S.pathFindingDirection == Vector2.zero)
                    {
                        S.pathFindingDirection = Vector2.right * -Mathf.Sign(transform.position.x - S.goalPoint.x);
                        S.pathFindingAttempts++;
                    }
                    else if (S.pathFindingTime <= 0 && S.pathFindingDirection == Vector2.right * -Mathf.Sign(transform.position.x - S.goalPoint.x))
                    {
                        S.pathFindingTime = M.pathFindingTime;
                        S.pathFindingDirection *= -1;
                    }
                    else if(S.pathFindingTime <= 0)
                    {
                        //give up ToT
                        print("give up");
                    }

                    S.jumpToPoint = CheckIfCanJumpDirection(S.pathFindingDirection);
                    if (S.jumpToPoint != Vector2.zero && C.mb.ss_isGrounded)
                    {
                        S.jumpToPoint += S.pathFindingDirection;
                        JumpToPoint(S.jumpToPoint + S.pathFindingDirection);
                    }
                    S.jumpToPoint = CheckIfCanJumpUpNoH((Vector2)transform.position + S.pathFindingDirection);
                    if (S.jumpToPoint != Vector2.zero && C.mb.ss_isGrounded && SomethingInDir((Vector2)transform.position + S.pathFindingDirection, C.mb.lm_ground, S.pathFindingDirection, 0.1f))
                    {
                        S.jumpToPoint += S.pathFindingDirection;
                        JumpToPoint(S.jumpToPoint);
                    }
                    else
                    {
                        C.mb.MoveInput(S.pathFindingDirection); // Move toward goal
                    }
                    if(!SomethingInDir((Vector2)transform.position + Vector2.right * -Mathf.Sign(transform.position.x - S.goalPoint.x), C.mb.lm_ground, Vector2.down, 1f)
                        && Mathf.Abs(transform.position.x - S.goalPoint.x) > 1)
                    {
                        Vector2 jumpToPoint = Vector2.zero;
                        for (int i = 1; i < S.maxJumpDistance; i++)
                        {
                            if (SomethingInDir((Vector2)transform.position + Vector2.right * i * -Mathf.Sign(transform.position.x - S.goalPoint.x), C.mb.lm_ground, Vector2.down, 1f))
                            {
                                jumpToPoint = (Vector2)transform.position + (Vector2.right * i * -Mathf.Sign(transform.position.x - S.goalPoint.x));
                                break;
                            }
                        }
                        S.jumpToPoint = jumpToPoint;
                        JumpToPoint(jumpToPoint);
                    }

                    if (Mathf.Abs(S.goalPoint.y - transform.position.y) < S.maxJumpHeight && C.rb.linearVelocityY < 1)
                    {
                        S.action = Action.GoingToGoal;
                    }

                    if(transform.position.y > S.pathFindingPoint.y)
                    {
                        S.pathFindingPoint = transform.position;
                    }
                    S.pathFindingTime -= Time.deltaTime;
                }
                break;
            case Action.GetToLowerGround:
                if (Mathf.Abs(S.goalPoint.x - transform.position.x) < 0.1 && C.rb.linearVelocityY > -1)
                {
                    if (S.pathFindingDirection == Vector2.zero)
                    {
                        S.pathFindingDirection = Vector2.right * -Mathf.Sign(transform.position.x - S.goalPoint.x);
                        S.pathFindingAttempts++;
                    }
                    else if (S.pathFindingTime <= 0 && S.pathFindingDirection == Vector2.right * -Mathf.Sign(transform.position.x - S.goalPoint.x))
                    {
                        S.pathFindingTime = M.pathFindingTime;
                        S.pathFindingDirection *= -1;
                    }
                    else if(S.pathFindingTime <= 0)
                    {
                        //give up ToT
                        print("give up");
                    }

                    S.jumpToPoint = CheckIfCanJumpDirection(S.pathFindingDirection);
                    if (S.jumpToPoint != Vector2.zero && C.mb.ss_isGrounded)
                    {
                        S.jumpToPoint += S.pathFindingDirection;
                        JumpToPoint(S.jumpToPoint + S.pathFindingDirection);
                    }
                    S.jumpToPoint = CheckIfCanJumpUpNoH((Vector2)transform.position + S.pathFindingDirection);
                    if(S.jumpToPoint != Vector2.zero && C.mb.ss_isGrounded && SomethingInDir((Vector2)transform.position + S.pathFindingDirection,C.mb.lm_ground,S.pathFindingDirection,0.1f))
                    {
                        S.jumpToPoint += S.pathFindingDirection;
                        JumpToPoint(S.jumpToPoint);
                    }
                    else
                    {
                        C.mb.MoveInput(S.pathFindingDirection); // Move toward goal
                    }

                    if (Mathf.Abs(S.goalPoint.y - transform.position.y) < S.maxJumpHeight && C.rb.linearVelocityY < 1)
                    {
                        S.action = Action.GoingToGoal;
                    }
                    S.pathFindingTime -= Time.deltaTime;
                }
                else
                {
                    S.action = Action.GoingToGoal;
                }
                break;
        }
    }

    #region JUMP
    private Vector2 CheckIfCanJumpUp() // returns the point it can jump to
    {
        Vector2 jumpToPoint = Vector2.zero;
        Vector2 raycastDirection = Vector2.right;
        for (int i = 0; i < 80; i++) // i is degrees
        {
            Quaternion rotation = Quaternion.AngleAxis(i * -Mathf.Sign(transform.position.x - S.goalPoint.x), Vector3.forward);
            Quaternion previousRotation = Quaternion.AngleAxis((i-1) * -Mathf.Sign(transform.position.x - S.goalPoint.x), Vector3.forward);

            Vector2 direction = rotation * (raycastDirection * -Mathf.Sign(transform.position.x - S.goalPoint.x));
            Vector2 previousDirection = previousRotation * (raycastDirection * -Mathf.Sign(transform.position.x - S.goalPoint.x));

            if (Physics2D.Raycast(transform.position, previousDirection, S.maxJumpHeight * 1.5f, C.mb.lm_ground) && // if old cast hits ground
                Physics2D.Raycast(transform.position, direction, S.maxJumpHeight * 1.5f, C.mb.lm_ground)) // if new cast doesn't hit ground
            {
                Vector2 hitPoint = Physics2D.Raycast(transform.position, direction, S.maxJumpHeight * 1.5f, C.mb.lm_ground).point;
                for(float j = 0.1f; (j + hitPoint.y) - transform.position.y < S.maxJumpHeight; j += 0.1f) // move up from hit to see if it is a platform
                {
                    if (!Physics2D.OverlapPoint(hitPoint + Vector2.up * j, C.mb.lm_ground)) // move until not hitting ground (WE CAN JUMP THERE VERT)
                    {
                        jumpToPoint.y = j + hitPoint.y;
                        print(hitPoint);
                        for(float k = 0f; Mathf.Abs((transform.position.x + k) - transform.position.x) < S.maxJumpDistance * 3; k += 0.1f * Mathf.Sign(transform.position.x - S.goalPoint.x))
                        {
                            print(hitPoint + Vector2.right * k);
                            if(!Physics2D.OverlapPoint(hitPoint + Vector2.right * k, C.mb.lm_ground)) // move until not hiting ground (find edge)
                            {
                                print("bascilly done");
                                jumpToPoint.x = k + hitPoint.x;

                                // final clean up (we now have jumpToPoint as the edge of a platform)

                                jumpToPoint.x += -Mathf.Sign(transform.position.x - S.goalPoint.x) * 2;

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

    private Vector2 CheckIfCanJumpUp(Vector2 position) // gets the vertical jump point from a position (goes up) gets horizontal too
    {
        Vector2 jumpToPoint = Vector2.zero;
        Vector2 hitPoint = position;
        for (float j = 0.1f; (j + hitPoint.y) - transform.position.y < S.maxJumpHeight; j += 0.1f) // move up from hit to see if it is a platform
        {
            if (!Physics2D.OverlapPoint(hitPoint + Vector2.up * j, C.mb.lm_ground)) // move until not hitting ground (WE CAN JUMP THERE VERT)
            {
                jumpToPoint.y = j + hitPoint.y;
                for (float k = 0f; k - transform.position.x < S.maxJumpDistance; k += -0.1f * -Mathf.Sign(transform.position.x - S.goalPoint.x))
                {
                    if (!Physics2D.OverlapPoint(hitPoint + Vector2.right * k, C.mb.lm_ground)) // move until not hiting ground (find edge)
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
        return Vector2.zero;
    }

    private Vector2 CheckIfCanJumpUpNoH(Vector2 position) // gets the vertical jump point from a position (goes up) gets horizontal too
    {
        Vector2 jumpToPoint = Vector2.zero;
        Vector2 hitPoint = position;
        for(float j = 0.1f; (j + hitPoint.y) - transform.position.y < S.maxJumpHeight; j += 0.1f) // move up from hit to see if it is a platform
        {
            if (!Physics2D.OverlapPoint(hitPoint + Vector2.up * j, C.mb.lm_ground)) // move until not hitting ground (WE CAN JUMP THERE VERT)
            {
                jumpToPoint.y = j + hitPoint.y;
                jumpToPoint.x = hitPoint.x;
                return jumpToPoint;
            }
        }
        return Vector2.zero;
    }

    private Vector2 CheckIfCanJumpDirection(Vector2 dir) // returns the point it can jump to
    {
        Vector2 jumpToPoint = Vector2.zero;
        Vector2 raycastDirection = Vector2.right;
        for (int i = 0; i < 30; i++) // i is degrees
        {
            Quaternion rotation = Quaternion.AngleAxis(i * dir.x, Vector3.forward);
            Quaternion previousRotation = Quaternion.AngleAxis((i - 1) * dir.x, Vector3.forward);

            Vector2 direction = rotation * (raycastDirection * dir.x);
            Vector2 previousDirection = previousRotation * (raycastDirection * dir.x);

            if (Physics2D.Raycast(transform.position, previousDirection, C.mb.m_movementSpeed, C.mb.lm_ground) && // if old cast hits ground
                Physics2D.Raycast(transform.position, direction, C.mb.m_movementSpeed, C.mb.lm_ground)) // if new cast doesn't hit ground
            {
                Vector2 hitPoint = Physics2D.Raycast(transform.position, direction, C.mb.m_movementSpeed, C.mb.lm_ground).point;
                for (float j = 0.1f; (j + hitPoint.y) - transform.position.y < S.maxJumpHeight; j += 0.1f) // move up from hit to see if it is a platform
                {
                    if (!Physics2D.OverlapPoint(hitPoint + Vector2.up * j, C.mb.lm_ground)) // move until not hitting ground (WE CAN JUMP THERE VERT)
                    {
                        jumpToPoint.y = j + hitPoint.y;

                        for (float k = 0f; k - transform.position.x < S.maxJumpDistance; k += -0.1f * dir.x)
                        {
                            if (!Physics2D.OverlapPoint(hitPoint + Vector2.right * k, C.mb.lm_ground)) // move until not hiting ground (find edge)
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
    public bool CanJumpToBeyond(Vector2 startPos, Vector2 targetPos)
    {
        float dx = targetPos.x - startPos.x;
        float dy = targetPos.y - startPos.y;

        if (Mathf.Abs(dx) > S.maxJumpDistance) return false;
        if (dy > S.maxJumpHeight) return false;

        float t = Mathf.Abs(dx) / (C.mb.m_jumpForce * Mathf.Cos(Mathf.Deg2Rad * 45f));

        float predictedY = C.mb.m_jumpForce * Mathf.Sin(Mathf.Deg2Rad * 45f) * t - 0.5f * C.rb.gravityScale * Physics2D.gravity.magnitude * t * t;

        bool canReach = (predictedY >= dy - 0.1f); // small margin for rounding

        return canReach;
    }

    private void JumpToPoint(Vector2 point) // actual action (CONTAINS THE ENERGY USAGE)
    {
        S.energyVal -= M.energyUsedWhenJumping;
        S.action = Action.Jumping;
        if (Mathf.Abs(point.x - transform.position.x) < S.maxJumpDistance / 2)
        {
            C.mb.JumpInput(1);
            StartCoroutine(MoveOnceAtGoalY(point));
        }
        else
        {
            C.mb.JumpInput(1);
            C.mb.MoveInput(Vector2.right * -Mathf.Sign(transform.position.x - point.x));
        }
    }

    private void CheckWhileJumping(Vector2 landPoint)
    {
        S.jumpTime += Time.deltaTime;
        if (C.mb.ss_isGrounded && S.jumpTime > 0.2f)
        {
            S.jumpTime = 0;
            S.action = Action.GoingToGoal;
        }
        else if(Mathf.Abs(transform.position.x - landPoint.x) < 0.5f)
        {
            print("above landingPoint: " + landPoint);
            C.mb.JumpInput(0);
            C.mb.MoveInput(Vector2.zero);
        }
    }

    IEnumerator MoveOnceAtGoalY(Vector2 point)
    {
        yield return new WaitUntil(() => transform.position.y > point.y);
        C.mb.MoveInput(Vector2.right * -Mathf.Sign(transform.position.x - point.x));
    }
    #endregion

    void EnergyUpdate() // losing energy
    {
        switch (S.action)
        {
            case Action.AtGoal:
                S.energyVal -= M.energyUsedWhenIdle * Time.deltaTime;
                break;
            case Action.GoingToGoal:
                S.energyVal -= M.energyUsedWhenMoving * Time.deltaTime;
                break;
            case Action.Resting:
                S.energyVal -= M.energyGainedWhileResting * Time.deltaTime;
                break;
        }
    }

    void MetabolismUpdate() // converts food and water to energy GAINING ENERGY
    {
        if (S.action == Action.Resting)
        {
            if (S.energyVal < M.maxEnergyVal) // if can gain energy
            {
                if (S.foodVal > 0 && S.waterVal > 0) // has both food and water efficient
                { 
                    S.foodVal -= M.foodConsumptionWhileResting * Time.deltaTime;
                    S.waterVal -= M.foodConsumptionWhileResting * Time.deltaTime;
                }
                else if (S.foodVal <= 0 && S.waterVal > 0) // unefficient if it doesn't have both
                {
                    S.waterVal -= M.foodConsumptionWhileResting * 3 * Time.deltaTime;
                }
                else if (S.foodVal > 0 && S.waterVal <= 0) // unefficient if it doesn't have both
                {
                    S.foodVal -= M.foodConsumptionWhileResting * 3 * Time.deltaTime;
                }
                S.energyVal += M.energyGainedWhileResting * Time.deltaTime;
            }
        }
        else
        {
            if (S.energyVal < M.maxEnergyVal) // if can gain energy
            {
                if (S.foodVal > 0 && S.waterVal > 0) // has both food and water efficient
                { 
                    S.foodVal -= M.foodConsumptionBase * Time.deltaTime;
                    S.waterVal -= M.foodConsumptionBase * Time.deltaTime;
                }
                else if (S.foodVal <= 0 && S.waterVal > 0) // unefficient if it doesn't have both
                {
                    S.waterVal -= M.foodConsumptionBase * 3 * Time.deltaTime;
                }
                else if (S.foodVal > 0 && S.waterVal <= 0) // unefficient if it doesn't have both
                {
                    S.foodVal -= M.foodConsumptionBase * 3 * Time.deltaTime;
                }
                S.energyVal += M.energyGainBase * Time.deltaTime;
            }
        }
    }

    void OnDrawGizmos() // shows goal and jump to points
    {
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(S.goalPoint, 0.1f);
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(S.jumpToPoint, 0.1f);
    }
}
