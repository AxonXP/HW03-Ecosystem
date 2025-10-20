using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class Protector : Cell
{
    public bool active;
    public float kills;
    public float killsToTransform;
    public float restTime;
    public float transformTime;

    void Update()
    {
        
    }

    void FixedUpdate()
    {
        switch (S.state)
        {
            case State.Eating:
                if (S.goal == null)
                {
                    ChangeFace(0);
                    S.goal = FindClosest(M.sightDistance, R.virusTag);
                    Vector2 randomVectorDirection = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)); // make random vector2
                    R.rb.AddForce(randomVectorDirection * M.moveSpeed, ForceMode2D.Force);
                }
                else
                {
                    ChangeFace(1);
                    MoveTowards(S.goal.transform.position);
                    S.searchResetTimer -= Time.deltaTime;
                    if (S.searchResetTimer < 0)
                    {
                        S.searchResetTimer = M.searchResetTimer;
                        S.goal = null;
                    }
                }
                if(kills >= killsToTransform)
                {
                    S.state = State.Transforming;
                }
                MetabolicUpdate();
                break;
            case State.Special: // resting
                MetabolicUpdate();
                if(kills >= killsToTransform)
                {
                    S.state = State.Transforming;
                }
                break;
            case State.Transforming:
                ChangeFace(2);
                float i = Random.Range(-1.0f, 1.0f);
                if (i < 0)
                {
                    StartCoroutine(TransformCell("virus"));
                }
                else
                {
                    StartCoroutine(TransformCell("basic"));
                }
                S.state = State.None;
                break;
        }
        SizeUpdate(S.health / M.startHealth);
    }

    IEnumerator TransformCell(string cellType)
    {
        yield return new WaitForSeconds(transformTime);
        switch (cellType)
        {
            case ("virus"):
                Instantiate(R.virusGO, transform.position, Quaternion.identity);
                break;
            case ("basic"):
                Instantiate(R.basicGO, transform.position, Quaternion.identity);
                break;
        }
        Destroy(gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Virus virus = collision.gameObject.GetComponent<Virus>();
        if (virus != null && S.state != State.None && virus.S.state != State.None && S.state != State.Special)
        {
            S.health = M.startHealth;
            kills++;
            virus.Death();
            StartCoroutine(RestAfterConsumption());
        }
    }

    public override void Death()
    {
        float rand = Random.Range(-1f, 1f);
        if (rand > 0.5f)
        {
            Instantiate(R.virusGO, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
        else
        {
            base.Death();
        }
    }
    
    IEnumerator RestAfterConsumption()
    {
        ChangeFace(2);
        S.state = State.Special;
        yield return new WaitForSeconds(restTime);
        S.state = State.Eating;
    }
}
