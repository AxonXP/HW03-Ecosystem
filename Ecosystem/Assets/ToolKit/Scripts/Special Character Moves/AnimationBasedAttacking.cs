using System.Collections.Generic;
using UnityEngine;
using static ParticleManager;

public class AnimationBasedAttacking : MonoBehaviour
{
    public class WeaponSelection
    {
        public string name;
        public JoystickWeapon weaponOBJ;
    }

    [Tooltip("")]
    public List<WeaponSelection> particleSystems = new List<WeaponSelection>();

    public WeaponSelection currentWeapon;

    [SerializeField] bool ON_BUTTON_RELEASE;
    
    [SerializeField] bool attacking;
    [SerializeField] bool canAttack;

    Animator c_anim;
    Platformer2DMovementBase c_mb;
    SoundEffectManager c_sfxManager;

    private void Start()
    {
        c_sfxManager = GetComponent<SoundEffectManager>();
        c_anim = GetComponent<Animator>();
        c_mb = GetComponent<Platformer2DMovementBase>();
    }

    public void AttackProcessing(float value)
    {
        if(value == (ON_BUTTON_RELEASE ? 0 : 1) && canAttack)
        {
            c_anim.SetTrigger("Attack");
        }
    }

    public void PlayAttackSound(string name)
    {
        c_sfxManager.PlaySoundOneShot(name,1,Random.Range(0.5f,1.5f));
    }
}
