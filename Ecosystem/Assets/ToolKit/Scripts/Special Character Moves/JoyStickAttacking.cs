using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class JoyStickAttacking : MonoBehaviour
{
    public enum state // this is for rotate state, what causes the player to turn
    {
        Movement,
        Primary,
        Secondary,
        PrimaryAttacking,
        SecondaryAttacking,
    }
    public state s_playerState = state.Movement;

    public bool ss_attacking;

    public float m_rotationLerp = 15f;

    [SerializeField] DynamicJoystick js_move;
    [SerializeField] DynamicJoystick js_primary;
    [SerializeField] DynamicJoystick js_secondary;

    Rigidbody2D c_rb;
    Overhead2DMovementBase c_mb;
    ScriptBasedAttacking c_attack;

    private void Awake()
    {
        c_attack = GetComponent<ScriptBasedAttacking>();
        c_attack.JoystickRef(js_move, js_primary, js_secondary);
    }

    private void Start()
    {
        c_rb = GetComponent<Rigidbody2D>();
        c_mb = GetComponent<Overhead2DMovementBase>();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        //c_base.MoveInput(context.ReadValue<Vector2>());
    }

    // Update is called once per frame
    void Update()
    {
        InputForMovement();
        switch (s_playerState)
        {
            case state.Movement:
                // joystick visibility
                js_primary.GetComponent<CanvasGroup>().interactable = true;
                js_secondary.GetComponent<CanvasGroup>().interactable = true;
                //weapon visibility
                c_attack.WeaponVisibility("primary", true);
                c_attack.WeaponVisibility("secondary", false);
                //Meat
                RotatePlayer(js_move.Direction);
                break;
            case state.Primary:
                // joystick visibility
                js_primary.GetComponent<CanvasGroup>().interactable = true;
                js_secondary.GetComponent<CanvasGroup>().interactable = false;
                //weapon visibility
                c_attack.WeaponVisibility("primary", true);
                c_attack.WeaponVisibility("secondary", false);
                //Meat
                RotatePlayer(js_primary.Direction);
                c_attack.WeaponProcessing(js_primary.held, js_primary.Direction, "primary", ref s_playerState);
                break;
            case state.Secondary:
                // joystick visibility
                js_secondary.GetComponent<CanvasGroup>().interactable = true;
                js_primary.GetComponent<CanvasGroup>().interactable = false;
                //weapon visibility
                c_attack.WeaponVisibility("primary", false);
                c_attack.WeaponVisibility("secondary", true);
                //Meat
                RotatePlayer(js_secondary.Direction);
                c_attack.WeaponProcessing(js_secondary.held, js_secondary.Direction, "secondary", ref s_playerState);
                break;
            case state.PrimaryAttacking:
                // joystick visibility
                js_primary.GetComponent<CanvasGroup>().interactable = true;
                js_secondary.GetComponent<CanvasGroup>().interactable = true;
                //weapon visibility
                c_attack.WeaponVisibility("primary", true);
                c_attack.WeaponVisibility("secondary", false);
                //Meat
                c_attack.WeaponProcessing(js_primary.held, js_primary.Direction, "primary", ref s_playerState);
                break;
            case state.SecondaryAttacking:
                // joystick visibility
                js_primary.GetComponent<CanvasGroup>().interactable = true;
                js_secondary.GetComponent<CanvasGroup>().interactable = true;
                //weapon visibiltiy
                c_attack.WeaponVisibility("primary", false);
                c_attack.WeaponVisibility("secondary", true);
                //Meat
                c_attack.WeaponProcessing(js_secondary.held, js_secondary.Direction, "secondary", ref s_playerState);
                c_attack.WeaponProcessing(js_secondary.held, js_secondary.Direction, "secondary", ref s_playerState);
                break;

        }
        CheckState();
        c_attack.WeaponPassiveProcessing();
    }

    void InputForMovement()
    {
        c_mb.MoveInput(js_move.Direction * 2f);
    }

    void CheckState()
    {
        if (s_playerState != state.PrimaryAttacking && s_playerState != state.SecondaryAttacking)
        {
            if (js_primary.held)
            {
                s_playerState = state.Primary;
            }
            else if (js_secondary.held)
            {
                s_playerState = state.Secondary;
            }
            else if (js_move.held)
            {
                s_playerState = state.Movement;
            }
        }
    }

    void RotatePlayer(Vector2 direction)
    {
        Quaternion targetRotation = Quaternion.FromToRotation(transform.up, direction) * transform.rotation;
        float zAngle = Mathf.LerpAngle(
            c_rb.rotation,
            targetRotation.eulerAngles.z,
            m_rotationLerp * Time.fixedDeltaTime
        );
        c_rb.MoveRotation(zAngle);
    }
}
