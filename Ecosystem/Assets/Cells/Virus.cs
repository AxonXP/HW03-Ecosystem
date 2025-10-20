using System.Collections;
using System.Threading;
using UnityEngine;

public class Virus : Cell
{
    public float transformTime;
    public float dupeAmount;
    public float dupeForce;
    public float birthTime;
    bool birthed;

    void Start()
    {
        S.health = M.startHealth;
        R.rb = GetComponent<Rigidbody2D>();
        S.state = State.Infant;
    }

    void Update()
    {
        birthTime -= Time.deltaTime;
        if (birthTime <= 0 && !birthed)
        {
            birthed = true;
            S.state = State.Eating;
        }
    }

    void FixedUpdate()
    {
        switch (S.state)
        {
            case State.Eating:
                ChangeFace(0);
                if (S.goal == null)
                {
                    S.goal = FindClosest(M.sightDistance, R.generatorTag);
                    if (S.goal == null)
                    {
                        S.goal = FindClosest(M.sightDistance, R.cellTag);
                    }
                    //wander
                    Vector2 randomVectorDirection = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)); // make random vector2
                    R.rb.AddForce(randomVectorDirection * M.moveSpeed, ForceMode2D.Force);
                }
                else
                {
                    MoveTowards(S.goal.transform.position);
                    S.searchResetTimer -= Time.deltaTime;
                    if(S.searchResetTimer < 0)
                    {
                        S.searchResetTimer = M.searchResetTimer;
                        S.goal = null;
                    }
                }
                GameObject closestProtector = FindClosest(M.sightDistance, R.protectorTag);
                if (closestProtector != null && Vector2.Distance(transform.position, closestProtector.transform.position) <= M.fearDistance)
                {
                    S.state = State.Special;
                }
                MetabolicUpdate();
                break;
            case State.Special: // fear
                ChangeFace(1);
                GameObject closesProtector = FindClosest(M.sightDistance, R.protectorTag);
                if (closesProtector == null)
                {
                    S.state = State.Eating;
                }
                else
                {
                    MoveAway(closesProtector.transform.position);
                }
                MetabolicUpdate();
                break;
            case State.Transforming: // attach to cell
                StartCoroutine(TransformCell());
                S.state = State.None;
                break;
            case State.None:
                break;
        }
        SizeUpdate(S.health / M.startHealth);
    }
    
    IEnumerator TransformCell()
    {
        yield return new WaitForSeconds(transformTime);
        R.rb.simulated = true;
        Burst(transform.parent.transform.position, R.virusGO, transform.GetComponent<Cell>().S.health /2, dupeForce);
        transform.parent.GetComponent<Cell>().Death();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        BasicCell bc = collision.gameObject.GetComponent<BasicCell>();
        GeneratorCell gc = collision.gameObject.GetComponent<GeneratorCell>();
        if (bc != null && S.state != State.None && S.state != State.Infant)
        {
            ChangeFace(2);
            bc.S.virusAttached = true;
            bc.S.merging = true;
            bc.S.state = State.None;
            bc.StopAllCoroutines();
            R.rb.simulated = false;
            transform.parent = collision.transform;
            S.state = State.Transforming;
        }
        else if (gc != null && S.state != State.None && S.state != State.Infant)
        {
            ChangeFace(2);
            gc.S.virusAttached = true;
            gc.S.merging = true;
            gc.S.state = State.None;
            gc.StopAllCoroutines();
            R.rb.simulated = false;
            transform.parent = collision.transform;
            S.state = State.Transforming;
        }
    }
}
