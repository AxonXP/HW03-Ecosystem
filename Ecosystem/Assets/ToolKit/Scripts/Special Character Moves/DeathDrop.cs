using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class DeathDrop : MonoBehaviour
{
    [SerializeField] GameObject moneyPrefab;
    [SerializeField] float burstPower = 15;

    StatManager c_statM;
    ParticleManager c_particleM;
    TimeFreezer c_tf;

    [SerializeField] List<GameObject> dropItems = new List<GameObject>();

    private void Start()
    {
        c_statM = GetComponent<StatManager>();
        c_tf = GetComponent<TimeFreezer>();
        c_particleM = GetComponent<ParticleManager>();
        for (int i = 0; i < c_statM.money; i++)
        {
            dropItems.Add(moneyPrefab);
        }
    }

    public void Death()
    {
        c_tf.StopTimeFreeze();
        c_particleM.PlayPopParticle("Death", transform.position);
        DropBurst();
        Destroy(this.gameObject);
    }

    public void DropBurst()
    {
        foreach(GameObject item in dropItems)
        {
            var rewardItem = Instantiate(item, transform.position, Random.rotation);
            rewardItem.transform.eulerAngles = new Vector3(0,0, rewardItem.transform.eulerAngles.z);
            rewardItem.GetComponent<Rigidbody2D>().AddForce(Random.insideUnitCircle * burstPower, ForceMode2D.Impulse);
        }
    }
}
