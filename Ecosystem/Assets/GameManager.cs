using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject virusPrefab;
    public float radius = 5f;
    public LayerMask virusLayer;
    public float secondsWithoutVirusToSpawn = 10f;
    public bool spawnRandomlyInsideCircle = true;

    float timer;

    void Update()
    {
        bool any = Physics2D.OverlapCircle(transform.position, radius, virusLayer) != null;
        if (any) timer = 0f;
        else
        {
            timer += Time.deltaTime;
            if (timer >= secondsWithoutVirusToSpawn)
            {
                SpawnVirus();
                timer = 0f;
            }
        }
    }

    void SpawnVirus()
    {
        Vector2 pos = transform.position;
        if (spawnRandomlyInsideCircle)
            pos = (Vector2)transform.position + Random.insideUnitCircle * radius;
        Instantiate(virusPrefab, pos, Quaternion.identity);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, radius);
    }

}
