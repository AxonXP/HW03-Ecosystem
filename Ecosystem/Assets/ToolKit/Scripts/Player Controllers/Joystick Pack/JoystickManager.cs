using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JoystickManager : MonoBehaviour
{
    [SerializeField] public bool primaryHeld;
    [SerializeField] public Vector2 primaryVector;

    [SerializeField] public bool secondaryHeld;
    [SerializeField] public Vector2 secondaryVector;

    [SerializeField] public Vector2 moveVector;

    [SerializeField] DynamicJoystick js_move;
    [SerializeField] DynamicJoystick js_primary;
    [SerializeField] DynamicJoystick js_secondary;

    //[SerializeField] Player player;

    private void Start()
    {
        //player = FindAnyObjectByType<Player>();
    }

    private void Update()
    {
       //player.b_primaryheld = js_primary.held;
       //player.b_secondaryheld = js_secondary.held;
       //
       //player.v2_primaryDir = new Vector2(js_primary.Horizontal, js_primary.Vertical);
       //player.v2_secondaryDir = new Vector2(js_secondary.Horizontal, js_secondary.Vertical);
       //player.v2_moveDir = new Vector2(js_move.Horizontal, js_move.Vertical);
    }
}
