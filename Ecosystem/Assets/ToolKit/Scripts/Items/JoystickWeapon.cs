using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class JoystickWeapon : Item
{
    [Header("JOYSTICK WEAPON")]
    [Header("General")]
    public ItemPickUp itemScriptableObj;
    public float damage = 0;

    [Header("States")]
    public bool s_disabled = false;
    public bool s_visible = true;
    [ReadOnly] public bool ss_attacking;
    [ReadOnly] public Vector2 ss_lastDir;

    [Header("Charge")]
    public float m_startChargeTime;
    public float m_chargeTime;
    [ReadOnly] public float ss_holdTime;
    [ReadOnly] public float ss_centerHoldTime;
    [ReadOnly] public bool ss_charging;
    [ReadOnly] public bool ss_charged;

    [Header("Visuals")]
    public List<GameObject> gameObjectVisuals = new List<GameObject>();

    [HideInInspector] public DynamicJoystick joystick;
    [HideInInspector] public Overhead2DMovementBase c_mb;

    [HideInInspector] public ParticleManager c_pm;
    [HideInInspector] public Animator c_anim;
    [HideInInspector] public SoundEffectManager c_sfx;

    private void Start()
    {
        c_mb = GetComponentInParent<Overhead2DMovementBase>();
        c_anim = GetComponent<Animator>();
        TryGetComponent<ParticleManager>(out c_pm);
        TryGetComponent<SoundEffectManager>(out c_sfx);
    }


    public virtual void AttackProcessing(bool holding,Vector2 direction, ref JoyStickAttacking.state state)
    {
        if (holding)
        {
            ss_holdTime++;
            if (direction == Vector2.zero)
            {
                ss_centerHoldTime++;
                ss_charging = true;
                ChargeWind();
            }
            else
            {
                ss_charging = false;
                ss_charged = false;
                ss_centerHoldTime = 0;
                AttackWind();
            }
        }
        else
        {
            ss_holdTime = 0;
            if (direction != Vector2.zero)
            {
                AttackRelease();
            }
            else
            {
                if (ss_charged)
                {
                    ChargeRelease();
                }
            }
        }

        if (ss_centerHoldTime > m_chargeTime)
        {
            ss_charging = true;
        }
    }

    public virtual void PassiveProcessing()
    {
        // for stuff to happen even while the other weapon attacks
    }

    public virtual void AttackWind()
    {
        c_anim.SetBool("ChargeWind", false);
        c_anim.SetBool("AttackWind", true);
    }
    public virtual void AttackRelease()
    {
        c_anim.SetBool("AttackWind", false);
        c_anim.SetTrigger("AttackRelease");
    }
    public virtual void ChargeWind()
    {
        c_anim.SetBool("AttackWind", false);
        c_anim.SetBool("ChargeWind", true);
    }
    public virtual void ChargeRelease()
    {
        c_anim.SetBool("ChargeWind", false);
        c_anim.SetTrigger("ChargeRelease");
    }

    public void AttFalse()
    {
        ss_attacking = false;
    }
    public void AttTrue()
    {
        ss_attacking = true;
    }

    public void DisabledUpdate(bool change)
    {
        s_disabled = change;
        joystick.GetComponent<CanvasGroup>().interactable = !change;
    }

    public virtual void ChangeVisibility(bool change)
    {
        foreach(GameObject objs in gameObjectVisuals)
        {
            objs.SetActive(change); 
        }
    }
}
