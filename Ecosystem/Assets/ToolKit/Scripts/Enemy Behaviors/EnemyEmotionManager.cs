using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using static CirclingOverhead2DPathfinding;

public class EnemyEmotionManager : MonoBehaviour
{
    [ReadOnly] public float personalattackCombo = 0;
    [ReadOnly] public float playerattackCombo = 0;
    [ReadOnly] public float TimeSinceHitRecieved = 0;
    [ReadOnly] public float TimeSinceHitSent = 0;

    [ReadOnly] float emotionalVulnerability;
    [ReadOnly] float angerVulnerability;
    [ReadOnly] float fearVulnerability;

    StatManager stats;
    CirclingOverhead2DPathfinding ai;

    public Characteristic characteristic;

    [SerializeField] public emotions currentEmotion;    

    public enum emotions
    {
        Enraged = 2, // bigger increase
        Angry = 1, // increased attacks while circling
        Ready = 0, //normal attacks and circling ----------------
        Comfortable = -1, // less attacking
        Cautious = -2, // far circle
        Fearing = -3, // far circle plus less attack
        Scared = -4, // runs away, does not approach
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stats = GetComponent<StatManager>();
        ai = GetComponent<CirclingOverhead2DPathfinding>();
    }

    // EVENTS

    public void SentHit()
    {
        personalattackCombo += 1;
        playerattackCombo = 0;
        characteristic.AttackSentHit(this);
    }
    public void SentHitMissed()
    {
        personalattackCombo = 0;
        characteristic.AttackSentHit(this);
    }

    public void RecievedHitMissed()
    {
        playerattackCombo = 0;
        characteristic.AttackSentHit(this);
    }

    public void RecievedHit()
    {
        playerattackCombo += 1;
        personalattackCombo = 0;
        characteristic.AttackRecivedHit(this);
    }


    public void UpdateState(CirclingOverhead2DPathfinding.AIState changeTo)
    {
        switch (changeTo)
        {
            case AIState.Wandering:
                ToWander();
                break;
            case AIState.Pursuing:
                ToPursue();
                break;
            case AIState.Circling:
                ToCircle();
                break;
            case AIState.Attacking:
                ToAttacking();
                break;
        }
    }

    void ToWander()
    {

    }

    void ToPursue()
    {

    }

    void ToCircle()
    {
        ai.rangeCircleMod = ai.rangeCircleBase;
        ai.attackIntervalChanceMod = ai.attackIntervalChanceBase;

        // EMOTION EFFECTS
        if ((int)currentEmotion > 0) // Angry or higher
        {
            ai.attackIntervalChanceMod += ai.attackChanceChangeAmount;
            if ((int)currentEmotion > 1) // Enraged or higher
            {
                ai.attackIntervalChanceMod += ai.attackChanceChangeAmount;
                ai.rangeCircleMod -= ai.circleDistanceInterval;
            }
        }
        else if ((int)currentEmotion < 0) //Comfertable or lower
        {
            ai.attackIntervalChanceMod -= ai.attackChanceChangeAmount;
            if ((int)currentEmotion < -1) // Cautious or lower
            {
                ai.rangeCircleMod += ai.circleDistanceInterval;
                if ((int)currentEmotion < -2) // Fearing or lower
                {
                    ai.rangeCircleMod += ai.circleDistanceInterval;
                    ai.attackIntervalChanceMod -= ai.attackChanceChangeAmount;
                    if ((int)currentEmotion < -3) // Scared or lower
                    {
                        ai.rangeCircleMod += ai.circleDistanceInterval;
                        ai.attackIntervalChanceMod = 0;
                    }
                }
            }
        }

        // CHARACTERISTICS
    }

    void ToAttacking()
    {

    }

}
