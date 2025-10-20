using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Overhead2DControllerBase : MonoBehaviour
{
    Overhead2DMovementBase c_base;

    private void Start()
    {
        c_base = GetComponent<Overhead2DMovementBase>();
    }

    #region Input Functions
    public void OnMove(InputAction.CallbackContext context)
    {
        //if(!PlayerAttack.isAttacking)
            c_base.MoveInput(context.ReadValue<Vector2>());
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        c_base.JumpInput(context.ReadValue<float>());
    }
    #endregion
}
