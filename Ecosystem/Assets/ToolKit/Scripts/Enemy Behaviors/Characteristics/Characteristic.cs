using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BaseCharacteristic", menuName = "Scriptable Objects/Characteristics/BaseCharacteristic")]
public class Characteristic : ScriptableObject
{
    [Header("Base Modifiers")]
    [SerializeField] public float attackPatience;

    [SerializeField] public float emotionalVul;
    [SerializeField] public float fearVul;
    [SerializeField] public float angerVul;

    //ATTACKS FROM ENEMY
    public virtual void AttackSentHit(EnemyEmotionManager manager)
    {
        if (manager.currentEmotion > 0 && emotionalVul > Random.value) // when enemy doing well, anger reduces
        {
            manager.currentEmotion = (EnemyEmotionManager.emotions)Mathf.Clamp(((int)manager.currentEmotion - 1),-4,2);
        }
        else if(manager.currentEmotion < 0 && emotionalVul > Random.value) // when enemy doing well, fear reduces
        {
            manager.currentEmotion = (EnemyEmotionManager.emotions)Mathf.Clamp(((int)manager.currentEmotion + 1), -4, 2); ;
        }
    }

    public virtual void AttackSentMiss(EnemyEmotionManager manager)
    {
        
    }

    //ATTACKS FROM PLAYER
    public virtual void AttackRecivedHit(EnemyEmotionManager manager)
    {
        if (emotionalVul > Random.value && angerVul > Random.value) // when enemy doing bad, anger increases
        {
            manager.currentEmotion = (EnemyEmotionManager.emotions)Mathf.Clamp(((int)manager.currentEmotion + 1), -4, 2); ;
        }
        else if (emotionalVul > Random.value && fearVul > Random.value) // when enemy doing bad, fear increases
        {
            manager.currentEmotion = (EnemyEmotionManager.emotions)Mathf.Clamp(((int)manager.currentEmotion - 1), -4, 2); ;
        }
    }

    public virtual void AttackRecivedMiss(EnemyEmotionManager manager)
    {
        if (manager.currentEmotion > 0 && emotionalVul > Random.value) // when enemy doing well, anger reduces
        {
            manager.currentEmotion = (EnemyEmotionManager.emotions)Mathf.Clamp(((int)manager.currentEmotion - 1), -4, 2); ;
        }
        else if (manager.currentEmotion < 0 && emotionalVul > Random.value) // when enemy doing well, fear reduces
        {
            manager.currentEmotion = (EnemyEmotionManager.emotions)Mathf.Clamp(((int)manager.currentEmotion + 1), -4, 2); ;
        }
    }
}
