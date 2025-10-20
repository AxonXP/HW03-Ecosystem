using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Rendering.DebugUI;
using System.Collections;

public class OverHead2DHitBoxDetection : MonoBehaviour
{
    //Place this script on the hurtbox

    [Header("Modifiers")]
    [SerializeField] LayerMask lm_hitbox;
    [SerializeField] LayerMask lm_hurtbox;

    [SerializeField] bool invinsible = false;

    [SerializeField] List<GameObject> personalHurtBoxes = new List<GameObject>();
    [SerializeField] List<GameObject> personalHitBoxes = new List<GameObject>();

    [Header("Components")]
    Overhead2DMovementBase c_mb;
    ParticleManager c_particleManager;
    StatManager c_statM;
    TimeFreezer c_tf;
    SoundEffectManager c_sfxManager;
    EnemyEmotionManager c_emotionM;

    private void Start()
    {
        personalHitBoxes = FindChildOfLayer(lm_hitbox);
        c_emotionM = GetComponentInParent<EnemyEmotionManager>();
        c_sfxManager = GetComponentInParent<SoundEffectManager>();
        c_particleManager = GetComponentInParent<ParticleManager>();
        c_tf = GetComponent<TimeFreezer>();
        c_statM = GetComponentInParent<StatManager>();
        c_mb = GetComponentInParent<Overhead2DMovementBase>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((lm_hitbox & 1 << collision.gameObject.layer) == 1 << collision.gameObject.layer && !personalHitBoxes.Contains(collision.gameObject) && invinsible == false)
        {
            // Identify Hitbox
            var hitBox = collision.gameObject.GetComponent<HitBox>();
            Vector2 direction = hitBox.FindGlobalDirection();

            if(hitBox.originObject != transform.root.gameObject)
            {
                // Visuals + Sound + Basic
                c_sfxManager.PlayRandShot("Hit");
                c_particleManager.PlayPopParticle("RegularHit", transform.position);
                invinsible = true;
                StartCoroutine("InvisibilityTime");
                c_tf.FreezeTime(0.1f, 0);

                // Use Hitbox info to affect me
                c_mb.Launch(direction, hitBox.knockBackPower, true);
                c_statM.health -= hitBox.damage;

                // Send information to hitbox
                hitBox.SomethingHit(transform.parent.gameObject);

                // If enemy, then modify emotions
                if (c_emotionM != null)
                {
                    c_emotionM.RecievedHit();
                }
            }
        }
    }

    public List<GameObject> FindChildOfLayer(LayerMask layer)
    {
        // Get all child transforms, including inactive ones
        Transform[] allChildren = transform.parent.GetComponentsInChildren<Transform>(true);

        List<GameObject> matchingChildren = new List<GameObject>();

        foreach (Transform child in allChildren)
        {
            if (child == transform)
                continue; // skip the parent object itself

            if (((1 << child.gameObject.layer) & layer.value) != 0)
            {
                matchingChildren.Add(child.gameObject);
            }
        }

        return matchingChildren;
    }

    IEnumerator InvisibilityTime()
    {
        yield return new WaitForSeconds(0.1f);
        invinsible = false;
    }
}


