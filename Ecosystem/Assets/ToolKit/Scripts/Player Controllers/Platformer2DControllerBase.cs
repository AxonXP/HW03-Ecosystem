using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Platformer2DControllerBase : MonoBehaviour
{
    Platformer2DMovementBase c_base;
    Animator c_anim;

    Platformer2DDashAbility c_dash;
    AnimationBasedAttacking c_attack;
    SoundEffectManager c_sfxManager;

    private void Start()
    {
        c_sfxManager = GetComponent<SoundEffectManager>();
        c_anim = GetComponent<Animator>();
        c_base = GetComponent<Platformer2DMovementBase>();

        try
        {
            c_dash = GetComponent<Platformer2DDashAbility>();
        }
        catch { }
        try
        {
            c_attack = GetComponent<AnimationBasedAttacking>();
        }
        catch { }
    }

    #region Input Functions
    public void OnMove(InputAction.CallbackContext context)
    {
        c_anim.SetFloat("xInput", context.ReadValue<Vector2>().x);
        c_anim.SetFloat("yInput", context.ReadValue<Vector2>().y);
        c_base.MoveInput(context.ReadValue<Vector2>());
    }
    public void OnJump(InputAction.CallbackContext context)
    {
        c_base.JumpInput(context.ReadValue<float>());
    }
    public void OnAttack(InputAction.CallbackContext context)
    {
        if(c_base.s_playerState != Platformer2DMovementBase.state.Inactive)
            c_attack.AttackProcessing(context.ReadValue<float>());
    }
    public void OnStart(InputAction.CallbackContext context)
    {

    }
    public void OnDash(InputAction.CallbackContext context)
    {
        c_dash.DashInput(context.ReadValue<float>());
    }
    #endregion
}
