using System.Collections.Generic;
using UnityEngine;
using static SoundEffectManager;

[CreateAssetMenu(fileName = "EnemyEmotionList", menuName = "Scriptable Objects/EnemyEmotionList")]
public class CharacteristicsSO : ScriptableObject
{
    public enum characteristics
    {
        //SIMPLES
        Tempermental, // easily angered - anger
        Coward, //gets scared easily - fear
        Stoic, // doesn't change emotion easily - random
        Normal, // Normal - random
        //SPECIALS
        Trickster, // base is confident - goes to far circle from attacking - and chains attacks - fear
        Speedy, // goes from close to far circle depending on if player is approaching or not
        Dodger, // close to far when the player charges
        CounterPlayer, // goes from close to far when the player charges, if the player misses, then they attack right after - anger
    }

    [System.Serializable]
    public class Characteristic
    {
        [HideInInspector] public string name;

        [HideInInspector] public float emotionalVulnerability;
        [HideInInspector] public float angerVulnerability;
        [HideInInspector] public float fearVulnerability;

        [HideInInspector] EnemyEmotionManager.emotions baseEmotion;

        
    }

    //public List<Characteristic> characteristics = new List<Characteristic>();
}
