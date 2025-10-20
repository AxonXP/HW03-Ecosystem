using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Overhead2DMovementBase : BaseMovementParent
{
    #region States
    public enum state
    {
        Inactive,
        Active,
        Stun,
        Knockback,
        Dashing,
        WallSliding,
        WallJumping,
        Ledging
    }
    [Header("States + Sub-States")]
    [SerializeField] public state s_playerState = state.Inactive;

    [HideInInspector] public int ss_facing;
    [HideInInspector] public bool ss_canTurn;
    #endregion

    #region Modifiers
    [Header("Movement")]
    [Range(0.0f, 25.0f)][SerializeField] float m_movementSpeed;
    [Range(0.0f, 25.0f)][SerializeField] float m_acceleration;
    [Range(0.0f, 25.0f)][SerializeField] float m_decceleration;
    #endregion

    #region Inputs
    Vector2 in_movementInput;
    #endregion

    #region Layermasks
    [Header("Other")]
    [SerializeField] public LayerMask lm_ground;
    #endregion

    #region Components
    Rigidbody2D c_rb;
    Animator c_anim;
    #endregion

    // METHODS START!

    #region Basic Functions
    //Get all components 
    void ComponentGrab()
    {
        c_anim = GetComponent<Animator>();
        c_rb = GetComponent<Rigidbody2D>();
    }
    //Finds the X and Y component of the given angle
    Vector2 CalculateAngleComponents(float angle)
    {
        float t_y = Mathf.Sin(Mathf.Deg2Rad * angle);
        float t_x = Mathf.Cos(Mathf.Deg2Rad * angle);
        print(new Vector2(t_x, t_y));
        return new Vector2(t_x, t_y);
    }
    //Launch the object
    public override void Launch(Vector2 direction, float force, bool resetForce)
    {
        if (resetForce)
            c_rb.linearVelocity = new Vector2(c_rb.linearVelocity.x, 0);

        c_rb.AddForce(direction * force, ForceMode2D.Impulse);
    }
    #endregion

    #region Input Functions
    public void MoveInput(Vector2 value)
    {
        in_movementInput = value;
        if (in_movementInput != Vector2.zero)
        {
            c_anim.speed = in_movementInput.magnitude * 2;
            c_anim.SetBool("IsWalking", true);
        }
        else
        {
            c_anim.speed = 1;
            c_anim.SetBool("IsWalking", false);
        }
        if (ss_canTurn && in_movementInput.x != 0)
            ss_facing = (int)in_movementInput.x;
    }
    public void JumpInput(float value)
    {
        
    }
    #endregion

    #region Main Functions
    private void Start()
    {
        ComponentGrab();
    }
    private void Update()
    {
        UpdateStates("general");
    }
    private void FixedUpdate()
    {
        //turns input into movement
        UpdateMovement();
    }
    #endregion

    #region Movement Methods
    void UpdateMovement()
    {
        //Basic left and right movement
        float targetSpeed = in_movementInput.x * m_movementSpeed;
        float speedDif = targetSpeed - c_rb.linearVelocity.x;
        float accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? m_acceleration : m_decceleration;
        float movement = speedDif * accelRate;
        c_rb.AddForce(movement * Vector2.right, ForceMode2D.Force);

        //Basic up and down movement
        targetSpeed = in_movementInput.y * m_movementSpeed;
        speedDif = targetSpeed - c_rb.linearVelocity.y;
        accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? m_acceleration : m_decceleration;
        movement = speedDif * accelRate;
        c_rb.AddForce(movement * Vector2.up, ForceMode2D.Force);
    }
    #endregion

    #region Update States + Check Functions
    //Called in Update -> goes through checks to update ss [groundcheck, wallcheck]
    void UpdateStates(string type)
    {
        switch (type)
        {
            //Called everyframe
            case "general":
                CanTurnChecker(); //changes if the player can turn or not
                break;
            //Called whenever the player jumps to limit the amount the states are updated
            case "jump":

                break;
            //Called whenever the player is wallsliding
            case "wallsliding":

                break;
        }
    }
    void CanTurnChecker()
    {

    }
    #endregion
}
