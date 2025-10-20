using System.Collections;
using System.Collections.Generic;
using System.Security.Claims;
using UnityEngine;
/*
public class MovementVaulting : MonoBehaviour
{
    Platformer2DMovementBase mBase;
    
    #region Visible Variables
    [Header("Vaulting")]
    [Range(0.0f, 25.0f)][SerializeField] float vaultForce;
    [Range(0.0f, 90.0f)][SerializeField] float vaultAngle;
    [Header("Springboarding")]
    [SerializeField] bool canSpringBoard;
    [Range(0.0f, 25.0f)][SerializeField] float springBoardForce;
    #endregion

    #region Hidden Variables
    float f_vaultForce;
    Vector2 v2_vaultAngle;
    bool b_canSpringBoard;
    float f_springBoardForce;
    #endregion

    // Start is called before the first frame update
    void Start()
    {
        ResetModifiers();
    }

    //Finds the X and Y component of the given angle
    Vector2 CalculateAngleComponents(float angle)
    {
        float t_y = Mathf.Sin(Mathf.Deg2Rad * angle);
        float t_x = Mathf.Cos(Mathf.Deg2Rad * angle);
        print(new Vector2(t_x, t_y));
        return new Vector2(t_x, t_y);
    }

    void ResetModifiers() // converts the visible variable to the hidden variables
    {
        f_vaultForce = vaultForce;
        v2_vaultAngle = CalculateAngleComponents(vaultAngle);
        b_canSpringBoard = canSpringBoard;
        f_springBoardForce = springBoardForce;
    }

    void Vault(int direction)
    {
        c_ScreenShaker.BasicShake(1, 0.1f, 60);
        StartCoroutine("CoVault");
        Vector2 t_angle = new(m_vaultAngle.x * direction, m_vaultAngle.y);
        mBase.Launch(m_vaultForce, true, t_angle);
    }
    IEnumerator CoVault()
    {
        mBase.c_anim.SetTrigger("vault");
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
        mBase.c_anim.SetTrigger("vaultJump");
    }
}*/
