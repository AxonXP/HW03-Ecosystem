using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementWallSliding : MonoBehaviour
{
    #region Visible Variables
    [Header("Sliding")]
    [Range(-25.0f, 5.0f)][SerializeField] float wallSlidingSpeed;
    [Range(0.0f, 90.0f)][SerializeField] float wallJumpAngle;
    [Range(0.0f, 25.0f)][SerializeField] float wallJumpForce;
    [Header("Ledging")]
    [SerializeField] bool canLedge;
    [Range(-25.0f, 5.0f)][SerializeField] float wallSlidingLedgeSpeed;
    [Header("Wall Running")]
    [SerializeField] bool canWallRun;
    [Range(0.0f, 25.0f)][SerializeField] float wallRunSpeed;
    #endregion

    #region Hidden Variables
    float f_wallSlidingSpeed;
    float f_wallJumpAngle;
    float f_wallJumpForce;
    bool b_canLedgeGEN;
    float f_wallSlidingLedgeSpeed;
    bool b_canWallRun;
    float f_wallRunSpeed;
    #endregion

    // Start is called before the first frame update
    void Start()
    {
        ResetModifiers();
    }

    void ResetModifiers()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void WallSlideStateUpdate() { 
    }
}
