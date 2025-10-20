using System.Collections;
using UnityEngine;

public class CombustAfterTime : MonoBehaviour
{
    [SerializeField] float secondsTillCombustion;
    private void Awake()
    {
        StartCoroutine("Combust");
    }

    IEnumerator Combust()
    {
        yield return new WaitForSeconds(secondsTillCombustion);
        Destroy(gameObject);
    }
}
