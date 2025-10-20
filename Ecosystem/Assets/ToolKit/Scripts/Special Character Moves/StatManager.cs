using UnityEngine;

public class StatManager : MonoBehaviour
{
    // For Smash-like
    //[SerializeField] public float percentHealth;
    //[SerializeField] public float stocks = 3;

    //For basic game
    [SerializeField] public float health;
    [SerializeField] public float maxHealth;
    [SerializeField] public float money;

    ParticleManager c_particleM;
    TimeFreezer c_tf;
    DeathDrop c_death;

    private void Start()
    {
        c_death = GetComponent<DeathDrop>();
        c_tf = GetComponent<TimeFreezer>();
        c_particleM = GetComponent<ParticleManager>();
    }

    private void Update()
    {
        if(health <= 0)
        {
            c_death.Death();
        }
    }
}
