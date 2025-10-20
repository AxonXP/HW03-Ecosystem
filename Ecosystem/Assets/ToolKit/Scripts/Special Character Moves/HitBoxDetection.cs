using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Rendering.DebugUI;
using System.Collections;

public class HitBoxDetection : MonoBehaviour
{
    ////Place this script on the hurtbox

    //[Header("Modifiers")]
    //[SerializeField] LayerMask lm_hitbox;
    //[SerializeField] LayerMask lm_hurtbox;

    //[SerializeField] float backShotMult = 2;
    //[SerializeField] bool invinsible = false;

    //[SerializeField] List<GameObject> personalHurtBoxes = new List<GameObject>();
    //[SerializeField] List<GameObject> personalHitBoxes = new List<GameObject>();

    //[Header("Components")]
    //Platformer2DMovementBase c_mb;
    //StatManager c_sm;
    //TimeFreezer c_tf;
    //SoundEffectManager c_sfxManager;

    //private void Start()
    //{
    //    c_sfxManager = GetComponentInParent<SoundEffectManager>();
    //    c_tf = GetComponent<TimeFreezer>();
    //    c_sm = GetComponentInParent<StatManager>();
    //    c_mb = GetComponentInParent<Platformer2DMovementBase>();
    //}

    //private void OnTriggerEnter2D(Collider2D collision)
    //{
    //    //if(collision.gameObject.layer == lm_hitbox && !personalHitBoxes.Contains(collision.gameObject))
    //    //{
    //    //    Debug.Log("Got hit");
    //    //    var hitBox = collision.gameObject.GetComponent<HitBox>();
    //    //    c_mb.Launch(hitBox.direction, hitBox.knockBackPower, true);
    //    //}



    //    if ((lm_hitbox & 1 << collision.gameObject.layer) == 1 << collision.gameObject.layer && !personalHitBoxes.Contains(collision.gameObject) && invinsible == false)
    //    {
    //        Debug.Log("Got hit");
    //        invinsible = true;
    //        StartCoroutine("InvisibilityTime");
    //        var hitBox = collision.gameObject.GetComponent<HitBox>();
    //        //float damageForce = (20*Mathf.Log((hitBox.knockBackPower/20) + (c_sm.percentHealth+2))) + (hitBox.knockBackPower * Mathf.Pow(c_sm.percentHealth,0.1f))/5;
    //        float damageForce = hitBox.knockBackPower/2+(Mathf.Pow(hitBox.knockBackPower,0.2f) * c_sm.percentHealth) / 2f;
    //        hitBox.direction = new Vector3(hitBox.direction.x * hitBox.c_mb.ss_visual_facing, hitBox.direction.y, hitBox.direction.z);
    //        Debug.Log(damageForce);
    //        //check facing back
    //        float attackAngle = Vector3.SignedAngle(hitBox.direction, Vector3.right, Vector3.back);
    //        float topAngle = c_mb.ss_visual_facing * Vector3.SignedAngle(VectorUtils.RotateVector(c_mb.ss_facing, 85), Vector3.right, Vector3.back);
    //        float bottomAngle = topAngle + c_mb.ss_visual_facing * -170;
    //        bool lessThanTop = (bool)(topAngle > attackAngle);
    //        bool moreThanTop = (bool)(topAngle < attackAngle);
    //        bool lessThanBottom = (bool)(bottomAngle > attackAngle);
    //        bool moreThanBottom = (bool)(bottomAngle < attackAngle);
    //        bool backShot = moreThanTop && lessThanBottom || lessThanTop && moreThanBottom;

    //        //print(backShot);

    //        if (backShot)
    //        {
    //            c_sfxManager.PlaySoundOneShot("backslap", 1, damageForce / 30);
    //            c_tf.FreezeTime(0.5f, 0);
    //            c_mb.Launch(hitBox.direction, damageForce* backShotMult, true);
    //            c_sm.percentHealth += hitBox.damage* backShotMult;
    //        }
    //        else {
    //            c_sfxManager.PlaySoundOneShot("hit",1,damageForce/30);
    //            c_tf.FreezeTime(0.2f, 0);
    //            c_mb.Launch(hitBox.direction, damageForce, true);
    //            c_sm.percentHealth += hitBox.damage;
    //        }
            
    //    }
    //}

    //IEnumerator InvisibilityTime()
    //{
    //    yield return new WaitForSeconds(0.1f);
    //    invinsible = false;
    //}
}


