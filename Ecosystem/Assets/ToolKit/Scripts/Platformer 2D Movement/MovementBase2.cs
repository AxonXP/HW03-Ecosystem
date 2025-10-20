using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.U2D.IK;
using UnityEngine.UIElements.Experimental;
using UnityEngine.Windows;
using static UnityEngine.Rendering.DebugUI;

/*
 * Variable Legend:
 * 
 * v_ = value
 * c_ = component
 * ch_ = checker
 * m_ = modifier
 * chm_ = checker modifier
 * s_ = state (completely defining of movement ex. vaulting)
 * ss_ = substate (helps to find what move but doesnt define ex. moving or grounded)
 * lm_ = layermask
 * 
 * ao_ = add on (usually script)
 * 
 */
/*
public class MovementBase2 : MonoBehaviour
{
    #region Movement Modifiers
    [Header("Basic Movement")]
    [Range(0.0f, 25.0f)] [SerializeField] float speed;
    [Range(0.0f, 25.0f)] [SerializeField] float parkourSpeed;
    [Range(0.0f, 25.0f)] [SerializeField] float acceleration;
    [Range(0.0f, 25.0f)] [SerializeField] float skidTraction;
    [Range(0.0f, 25.0f)] [SerializeField] float decceleration;
    [Header("Jump")]
    [Range(0.0f, 25.0f)] [SerializeField] float jumpForce;
    [Range(0.0f, 25.0f)] [SerializeField] float ledgeJumpForce;
    [Range(0.0f, 25.0f)] [SerializeField] float quickFallForce;
    [Range(0.0f, 25.0f)] [SerializeField] float peakJumpVelocity;
    [Header("Wall")]
    [Range(-25.0f, 5.0f)] [SerializeField] float wallSlidingSpeed;
    [Range(0.0f, 90.0f)] [SerializeField] float wallJumpAngle;
    [Range(0.0f, 25.0f)] [SerializeField] float wallJumpForce;
    [Range(-25.0f, 5.0f)] [SerializeField] float wallSlidingLedgeSpeed;
    [Range(0.0f, 25.0f)] [SerializeField] float wallRunSpeed;
    [Header("Spin")]
    [Range(0.0f, 25.0f)][SerializeField] float backFlipForce;
    [Range(0.0f, 90.0f)][SerializeField] float backFlipAngle;
    #endregion

    #region Hidden Modifiers
    //Movement Modifiers
    float m_speed;
    float m_parkourSpeed;
    [SerializeField] float m_acceleration;
    float m_skidTraction;
    float m_decceleration;

    float m_jumpForce;
    float m_ledgeJumpForce;
    float m_quickFallForce;
    float m_peakJumpVelocity;

    float m_wallSlidingSpeed;
    float m_wallSlidingLedgeSpeed;
    float m_wallRunSpeed;
    Vector2 m_wallJumpAngle;
    float m_wallJumpForce;

    float m_vaultForce;
    float m_springBoardForce;
    Vector2 m_vaultAngle;

    float m_backFlipForce;
    Vector2 m_backFlipAngle;
    #endregion

    #region Input
    Vector2 in_movementInput;
    #endregion

    #region States
    e_States s_state;
    enum e_States { Active, Vaulting, WallSliding, WallJumping}
    #endregion

    #region Sub States
    //Movement
    int ss_facing;
    bool ss_canTurn;
    bool ss_isMoving;
    bool ss_isGrounded;

    bool ss_aboutToSkid;
    bool ss_isSkiding;
    [SerializeField] bool ss_atParkourSpeed;
    //Jump
    bool ss_canQuickFall; //stores if the player can start a quickfall by letting go of the jump button
    bool ss_ledgeJumping;
    //Vaulting
    bool ss_canVaultLeft;
    bool ss_canVaultRight;
    bool ss_canSpringBoard;
    bool ss_canLedgeLeft;
    bool ss_canLedgeRight;
    //Walls
    public bool ss_touchingWallLeft;
    public bool ss_touchingWallRight;
    bool ss_canWallRun;
    //Values
    float v_lastXVel;
    #endregion

    #region Checks
    [Header("Check Components")]
    [SerializeField] Transform ch_groundCheck;
    [SerializeField] Transform ch_wallLeftCheck;
    [SerializeField] Transform ch_wallRightCheck;
    [Header("Vaulting Components")]
    [SerializeField] Transform ch_vaultFullCheckRight;
    [SerializeField] Transform ch_vaultEmptyCheckRight;
    [SerializeField] Transform ch_vaultFullCheckLeft;
    [SerializeField] Transform ch_vaultEmptyCheckLeft;
    [Header("Ledge Components")]
    [SerializeField] Transform ch_ledgeFullCheckLeft;
    [SerializeField] Transform ch_ledgeEmptyCheckLeft;
    [SerializeField] Transform ch_ledgeFullCheckRight;
    [SerializeField] Transform ch_ledgeEmptyCheckRight;
    [Header("LayerMasks")]
    [SerializeField] LayerMask lm_ground;
    #endregion

    #region Check Modifiers
    [Header("Check Modifiers")]
    [SerializeField] Vector2 chm_vaultCheckSize;
    [SerializeField] Vector2 chm_groundCheckSize;
    [SerializeField] Vector2 chm_wallCheckSize;
    [SerializeField] float chm_ledgeCheckSize;

    #endregion

    #region Components
    BoxCollider2D c_bc;
    public Animator c_anim;
    ScreenShaker c_ScreenShaker;
    Rigidbody2D c_rb;
    #endregion

    #region Add Ons
    MovementVaulting ao_vaulting;
    MovementWallSliding ao_wallSliding;
    #endregion

    // Start is called before the first frame update
    void Start()
    {
        FindMovementAddons();
        ResetStates();
        ResetModifiers();
        ComponentGrab();
    }

        void FindMovementAddons()
    {
        TryGetComponent<MovementVaulting>(out ao_vaulting);
        TryGetComponent<MovementWallSliding>(out ao_wallSliding);
    }
        void ResetStates()
    {
        ss_canTurn = true;
    }
        //Sets all modifiers on the player to the predetermined ones on the component
        void ResetModifiers()
    {
        m_speed = speed;
        m_parkourSpeed = parkourSpeed;
        m_acceleration = acceleration;
        m_skidTraction = skidTraction;
        m_decceleration = decceleration;

        m_jumpForce = jumpForce;
        m_ledgeJumpForce = ledgeJumpForce;
        m_quickFallForce = quickFallForce;
        m_peakJumpVelocity = peakJumpVelocity;
        
        m_wallSlidingSpeed = wallSlidingSpeed;
        m_wallJumpAngle = CalculateAngleComponents(wallJumpAngle);
        m_wallJumpForce = wallJumpForce;
        m_wallSlidingLedgeSpeed = wallSlidingLedgeSpeed;
        m_wallRunSpeed = wallRunSpeed;

        m_backFlipForce = backFlipForce;
        m_backFlipAngle = CalculateAngleComponents(backFlipAngle);
    }
            //Finds the X and Y component of the given angle
            Vector2 CalculateAngleComponents(float angle)
    {
        float t_y = Mathf.Sin(Mathf.Deg2Rad * angle);
        float t_x = Mathf.Cos(Mathf.Deg2Rad * angle);
        print(new Vector2(t_x, t_y));
        return new Vector2(t_x, t_y);
    }
        //Gets all the components for the gameobject to run
        void ComponentGrab()
    {
        c_rb = GetComponent<Rigidbody2D>();
        c_ScreenShaker = GetComponent<ScreenShaker>();
        c_anim = GetComponent<Animator>();
        c_bc = GetComponent<BoxCollider2D>();
    }


    // Update is called once per frame
    void Update()
    {
        UpdateStates("general");
        Animations();
    }

    void Animations()
    {
        if (ss_canTurn)
        {
            if (in_movementInput.x == 1)
            {
                ss_facing = 1;
            }
            else if (in_movementInput.x == -1)
            {
                ss_facing = -1;
            }
        }

        c_anim.SetInteger("xInput", (int)in_movementInput.x);
        c_anim.SetInteger("yInput", (int)in_movementInput.y);
        c_anim.SetFloat("yVel", c_rb.velocity.y);
        c_anim.SetFloat("xVel", c_rb.velocity.x);
        c_anim.SetFloat("xSpeed", Mathf.Abs(c_rb.velocity.x));
        c_anim.SetBool("grounded", ss_isGrounded);
        c_anim.SetBool("backflipping", s_backflipping);
        c_anim.SetBool("wallSliding", s_wallSliding);
        c_anim.SetBool("facingRight", ss_facing > 0);
        c_anim.SetBool("canLedge", ss_canLedgeLeft || ss_canLedgeRight);
        //c_anim.SetBool("isDashing", isDashing);
        c_anim.SetBool("moving", ss_isMoving);
    }

    //Called in Update -> goes through checks to update ss [groundcheck, wallcheck]
    void UpdateStates(string type)
    {
        switch (type)
        {
            //Called everyframe
            case "general":
                CanTurnChecker(); //changes if the player can turn or not
                GroundChecker();
                WallChecker();
                SpeedChecker(); //check for skid speeds
                break;
            //Called whenever the player jumps to limit the amount the states are updated
            case "jump":
                VaultChecker();
                LedgeChecker();
                break;
            //Called whenever the player is wallsliding
            case "wallsliding":
                LedgeChecker();
                break;
        }
    }

        void CanTurnChecker()
    {
        if(s_state != e_States.WallJumping && !ss_isSkiding && !ss_aboutToSkid)
            ss_canTurn = true;
        else
            ss_canTurn = false;
    }

        void SpeedChecker()
    {
        if(ss_isMoving && Mathf.Abs(c_rb.velocity.x) >= parkourSpeed && s_state != e_States.WallJumping && !ss_isSkiding)
        {
            ss_atParkourSpeed = true;
            if (ss_isGrounded)
            {
                StopCoroutine(Skid());
                StartCoroutine(Skid());
            }
            else
            {
                StopCoroutine(Skid());
                m_acceleration = acceleration;
                ss_aboutToSkid = false;
                ss_isSkiding = false;
            }
        }
        else
        {
            ss_atParkourSpeed = false;
        }
    }

            IEnumerator Skid()
    {
        ss_aboutToSkid = true;
        m_acceleration = m_skidTraction;
        yield return new WaitUntil(() => Mathf.Abs(c_rb.velocity.x) <= 5f);
        ss_isSkiding = true;
        ss_aboutToSkid = false;
        yield return new WaitUntil(() => Mathf.Abs(c_rb.velocity.x) <= 0.5f);
        m_acceleration = acceleration;
        yield return new WaitForSeconds(0.1f);
        ss_isSkiding = false;
    }
        void WallChecker()
    {
        //sets the substates
        ss_touchingWallLeft = Physics2D.OverlapBox(ch_wallLeftCheck.position, chm_wallCheckSize, 0, lm_ground);
        ss_touchingWallRight = Physics2D.OverlapBox(ch_wallRightCheck.position, chm_wallCheckSize, 0, lm_ground);
        //sets state for wallsliding
        if(ao_wallSliding != null)
        {
            if (ss_touchingWallLeft && in_movementInput.x < 0)
                s_state = e_States.WallSliding;
            else if (ss_touchingWallRight && in_movementInput.x > 0)
                s_state = e_States.WallSliding;
            else
                s_state = e_States.Active;
            //cannot quickfall while wallsliding
            if (s_state == e_States.WallSliding)
            {
                ss_canQuickFall = false;
            }
        }
        //changes the substate for if the player is moving (checks if they are running into wall or not)
        if (in_movementInput.x > 0 && !ss_touchingWallRight || in_movementInput.x < 0 && !ss_touchingWallLeft)
        { 
            ss_isMoving = true;
            if (ss_isGrounded)
            {
                v_lastXVel = c_rb.velocity.x;
            }
        }
        else
        {
            ss_isMoving = false;
        }

        if (s_state != e_States.WallJumping && c_rb.velocity.y > 0 && s_state == e_States.WallSliding && !ss_ledgeJumping)
        {
            WallRun();
        }
    }
            void WallRun()
    {
        print("Wallrun");
        GetComponent<ScreenShaker>().BasicShake(0.5f, 0.1f, 60);
        Vector2 t_power = Vector2.up * (c_rb.velocity.y/1.5f) * Mathf.Abs(v_lastXVel);
        c_rb.AddForce(t_power,ForceMode2D.Force);
        v_lastXVel /= 5f;
    }
        void GroundChecker()
    {
        ss_isGrounded = Physics2D.OverlapBox(ch_groundCheck.position, chm_groundCheckSize, 0, lm_ground);
        if (ss_isGrounded)
        {
            m_wallRunSpeed = wallRunSpeed;
            ss_ledgeJumping = false;
            s_backflipping = false;
        }
        /*
        if (ss_isGrounded)
        {
            if (lastGroundedTime > 2)
            {
                c_anim.SetTrigger("land");
                //Dust.Play();
            }
            lastGroundedTime = 0;
            wallJumping = false;
            if (candash != true && dashCDTime > dashCD)
                RefreshDash();
        }
        
        
    }
        void VaultChecker()
    {
        ss_canVaultLeft = in_movementInput.x < 0 &&ss_isMoving && !s_vaulting && ss_isGrounded && Physics2D.OverlapBox(ch_vaultFullCheckLeft.position, chm_vaultCheckSize, 0, lm_ground) && !Physics2D.OverlapBox(ch_vaultEmptyCheckLeft.position, chm_vaultCheckSize, 0, lm_ground);
        ss_canVaultRight = in_movementInput.x > 0 && ss_isMoving && !s_vaulting && ss_isGrounded && Physics2D.OverlapBox(ch_vaultFullCheckRight.position, chm_vaultCheckSize, 0, lm_ground) && !Physics2D.OverlapBox(ch_vaultEmptyCheckRight.position, chm_vaultCheckSize, 0, lm_ground);
    }
        void LedgeChecker()
    {
        ss_canLedgeRight = !Physics2D.OverlapCircle(ch_ledgeEmptyCheckRight.position, chm_ledgeCheckSize, lm_ground) && Physics2D.OverlapCircle(ch_ledgeFullCheckRight.position, chm_ledgeCheckSize, lm_ground) && in_movementInput.x > 0 && !ss_isGrounded && !s_vaulting;
        ss_canLedgeLeft = Physics2D.OverlapCircle(ch_ledgeFullCheckLeft.position, chm_ledgeCheckSize, lm_ground) && !Physics2D.OverlapCircle(ch_ledgeEmptyCheckLeft.position, chm_ledgeCheckSize, lm_ground) && in_movementInput.x < 0 && !ss_isGrounded && !s_vaulting;
    }

    private void OnMove(InputValue value)
    {
        in_movementInput = value.Get<Vector2>();
    }

    private void OnJump(InputValue value)
    {
        float t_jumpPressed = value.Get<float>();
        //print(t_jumpPressed);
        JumpProcessing(t_jumpPressed);
    }

    private void FixedUpdate()
    {
        //turns input into movement + forces quickfall at velocity
        UpdateMovement();
    }

        void UpdateMovement()
    {
        //Basic left and right movement
        float targetSpeed = in_movementInput.x * m_speed;
        float speedDif = targetSpeed - c_rb.velocity.x;
        float accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? m_acceleration : m_decceleration;
        if (s_wallJumping)
            accelRate *= 0.25f;
        float movement = speedDif * accelRate;
        c_rb.AddForce(movement * Vector2.right, ForceMode2D.Force);

        //Force quickfall
        if (!ss_isGrounded && c_rb.velocity.y < m_peakJumpVelocity)
            c_rb.velocity += Vector2.up * Physics2D.gravity.y * m_quickFallForce * Time.deltaTime;
        //Wall sliding clamp
        if (s_wallSliding)
        {
            UpdateStates("wallsliding");
            if (ss_canLedgeLeft && in_movementInput.x < 0 || ss_canLedgeRight && in_movementInput.x > 0)
            {
                Debug.Log("Ledging");
                c_rb.velocity = new Vector2(c_rb.velocity.x, Mathf.Clamp(c_rb.velocity.y, m_wallSlidingLedgeSpeed, float.MaxValue));
            }
            else
                c_rb.velocity = new Vector2(c_rb.velocity.x, Mathf.Clamp(c_rb.velocity.y, m_wallSlidingSpeed, float.MaxValue));
        }
        //Wall jump 
        if (c_rb.velocity.y < 0)
            s_wallJumping = false;
    }

    void JumpProcessing(float p_jumpPressed)
    {
        switch (p_jumpPressed)
        {
            //when the jump button is released [quickfall]
            case 0:
                if (ss_canQuickFall)
                {
                    c_rb.velocity += Vector2.down * m_quickFallForce;
                    ss_canQuickFall = false;
                }
                break;
            //when the jump button is pressed [everything that relates]
            case 1:
                UpdateStates("jump"); // Updates states to be able to determine what the player wants to do

                //Vaulting
                if (ss_canVaultRight)
                    Vault(1);
                else if (ss_canVaultLeft)
                    Vault(-1);

                //Ledge Jumping
                else if (ss_canLedgeRight)
                    LedgeJump(1);
                else if (ss_canLedgeLeft)
                    LedgeJump(-1);

                //Spring boarding
                else if (s_vaulting && ss_canSpringBoard)
                    SpringBoard();

                //Wall Jumping
                else if (ss_touchingWallRight && !ss_isGrounded)
                    WallJump(-1);
                else if (ss_touchingWallLeft && !ss_isGrounded)
                    WallJump(1);

                else if (ss_isSkiding)
                    BackFlip((int)in_movementInput.x);

                //Basic jump
                else if (ss_isGrounded)
                    BasicJump();

                break;
        }
    }
        void BasicJump()
    {
        Launch(m_jumpForce, true, Vector2.up);
        ss_canQuickFall = true;
    }
        void LedgeJump(int direction)
    {
        ss_ledgeJumping = true;
        GetComponent<ScreenShaker>().BasicShake(1, 0.1f, 60);
        //VaultLines.Play();
        Launch(m_ledgeJumpForce, true, Vector2.up);
        Debug.Log("LedgeJump");
        //ledgeJumping = true;
        c_anim.SetTrigger("vault");
    }
        void WallJump(int direction)
    {
        ss_canQuickFall = true;
        GetComponent<ScreenShaker>().BasicShake(1f, 0.1f, 60);
        //WallJumpDust.Play();
        c_anim.SetTrigger("wallJump");
        ss_facing = direction;
        Vector2 t_angle = new(m_wallJumpAngle.x * direction, m_wallJumpAngle.y);
        Launch(m_wallJumpForce,true, t_angle);
        s_wallJumping = true;
        ss_canTurn = false;
    }
        void BackFlip(int direction)
    {
        ss_aboutToSkid = false;
        ss_isSkiding = false;
        ss_canTurn = true;
        ss_canQuickFall = true;
        Debug.Log("Backglip");
        s_backflipping = true;
        c_anim.SetTrigger("backflip");
        Launch(m_backFlipForce,true, new Vector2(direction * m_backFlipAngle.x,m_backFlipAngle.y));
    }

        #region Vaulting Methods
        void Vault(int direction)
    {
        c_ScreenShaker.BasicShake(1, 0.1f, 60);
        StartCoroutine("CoVault");
        Vector2 t_angle = new(m_vaultAngle.x * direction, m_vaultAngle.y);
        Launch(m_vaultForce, true, t_angle);
    }
        IEnumerator CoVault()
    {
        c_anim.SetTrigger("vault");
        ss_canSpringBoard = true;
        Debug.Log("vaultstart");
        s_vaulting = true;
        c_bc.offset = new Vector2(0, 0.45f);
        c_bc.size = new Vector2(0.1f, 0.085f);
        yield return new WaitForSeconds(0.2f);
        Debug.Log("hitboxreset");
        ss_canSpringBoard = true;
        c_bc.offset = new Vector2(0, 0);
        c_bc.size = new Vector2(1, 1);
        yield return new WaitForSeconds(0.1f);
        Debug.Log("vaultend");
        s_vaulting = false;
    }
        void SpringBoard()
    {
        GetComponent<ScreenShaker>().BasicShake(1.5f, 0.1f, 60);
        ss_canQuickFall = true;
        Launch(m_springBoardForce, true, Vector2.up);
        StopCoroutine("Vault");
        c_bc.offset = new Vector2(0, 0);
        c_bc.size = new Vector2(1, 1);
        s_vaulting = false;
        Debug.Log("vaultJump");
        c_anim.SetTrigger("vaultJump");
    }
        #endregion

    public void Launch(float force, bool resetForce, Vector2 direction)
    {
        if (resetForce)
            c_rb.velocity = new Vector2(c_rb.velocity.x, 0);

        c_rb.AddForce(direction * force, ForceMode2D.Impulse);
    }

    private void OnDrawGizmos()
    {
        //Vault angle
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, new Vector2(transform.position.x + m_vaultAngle.x * in_movementInput.x, transform.position.y + m_vaultAngle.y));
        //groundcheck
        Gizmos.color = Color.black;
        Gizmos.DrawWireCube(ch_groundCheck.position, chm_groundCheckSize);
        //wallcheck
        Gizmos.color = Color.black;
        Gizmos.DrawWireCube(ch_wallRightCheck.position, chm_wallCheckSize);
        Gizmos.DrawWireCube(ch_wallLeftCheck.position, chm_wallCheckSize);
        //ledgejumpcheck
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(ch_ledgeFullCheckLeft.position, chm_ledgeCheckSize);
        Gizmos.DrawWireSphere(ch_ledgeFullCheckRight.position, chm_ledgeCheckSize);
        //ledgespacecheck
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(ch_ledgeEmptyCheckLeft.position, chm_ledgeCheckSize);
        Gizmos.DrawWireSphere(ch_ledgeEmptyCheckRight.position, chm_ledgeCheckSize);
        //vaultfullcheck
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(ch_vaultFullCheckLeft.position, chm_vaultCheckSize);
        Gizmos.DrawWireCube(ch_vaultFullCheckRight.position, chm_vaultCheckSize);
        //vaultemptycheck
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(ch_vaultEmptyCheckLeft.position, chm_vaultCheckSize);
        Gizmos.DrawWireCube(ch_vaultEmptyCheckRight.position, chm_vaultCheckSize);
    }

}
*/
