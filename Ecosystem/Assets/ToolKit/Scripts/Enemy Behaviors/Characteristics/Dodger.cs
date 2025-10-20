using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "Dodger", menuName = "Scriptable Objects/Characteristics/Dodger")]
public class Dodger : Characteristic
{
    [Header("Specific Action Modifiers")]
    [SerializeField] public bool BackUpFromPlayerWind;
    [SerializeField] public bool BackUpFromPlayerVelocity;

    [SerializeField] public bool SideDashFromPlayerWind; //use timers of seeing player wind to try and predict when the player is going to attack
    [SerializeField] public bool SideDashFromPlayerVelocity;

    [SerializeField] public bool StopFromPlayerRelease;
    [SerializeField] public bool ReverseCircleFromPlayerRelease;

    public void CircleUpdate()
    {

    }
}
