using UnityEngine;
using SaintsField;
using SaintsField.Playa;
using System.Collections;

public class BasicCell : Cell
{
    public float transformThreshhold;
    public float transformTime;

    void Update()
    {
        if(S.health > transformThreshhold && S.state != State.Transforming && S.state != State.None)
        {
            S.state = State.Transforming;
        }
    }
    void FixedUpdate()
    {
        
        switch (S.state)
        {
            case State.Eating:
                ChangeFace(0);
                if (S.goal == null || S.goal.tag != R.foodTag)
                {
                    S.goal = FindClosest(M.sightDistance, R.foodTag);
                    //wander
                    Vector2 randomVectorDirection = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)); // make random vector2
                    R.rb.AddForce(randomVectorDirection * M.moveSpeed, ForceMode2D.Force);
                }
                else
                {
                    MoveTowards(S.goal.transform.position);
                    S.searchResetTimer -= Time.deltaTime;
                    if (S.searchResetTimer < 0)
                    {
                        S.searchResetTimer = M.searchResetTimer;
                        S.goal = null;
                    }
                }
                GameObject closestVirus = FindClosest(M.sightDistance, R.virusTag);
                if (closestVirus != null && Vector2.Distance(transform.position, closestVirus.transform.position) <= M.fearDistance)
                {
                    S.state = State.Special;
                }
                MetabolicUpdate();
                break;
            case State.Special: // fear state
                ChangeFace(1);
                GameObject closesVirus = FindClosest(M.sightDistance, R.virusTag);
                if (closesVirus == null)
                {
                    S.state = State.Eating;
                }
                else
                {
                    MoveAway(closesVirus.transform.position);
                }
                MetabolicUpdate();
                break;
            case State.Transforming:
                Collider2D[] objectsAround = Physics2D.OverlapCircleAll(transform.position, M.sightDistance);
                int numVirus = 0;
                int numCell = 0;
                int numFood = 0;
                foreach (Collider2D obj in objectsAround) // find out how many things are near
                {
                    if (obj.gameObject.GetComponent<BasicCell>() != null)
                    {
                        numCell++;
                    }
                    else if (obj.gameObject.GetComponent<Virus>() != null)
                    {
                        numVirus++;
                    }
                    else if (obj.gameObject.tag == R.foodTag)
                    {
                        numFood++;
                    }
                }
                // evolve depending on cells near
                if (numVirus > numCell)
                {
                    StartCoroutine(TransformCell("protector"));
                }
                else if (numFood < numCell)
                {
                    StartCoroutine(TransformCell("generator"));
                }
                else
                {
                    if (numVirus > 0)
                    {
                        StartCoroutine(TransformCell("protector"));
                    }
                    else
                    {
                        StartCoroutine(TransformCell("basic"));
                    }
                }
                S.state = State.None;
                break;
        }
        SizeUpdate(S.health / 15);
    }
    
    IEnumerator TransformCell(string cellType)
    {
        ChangeFace(2);
        yield return new WaitForSeconds(transformTime);
        if (S.virusAttached) yield break;
        switch (cellType)
        {
            case ("generator"):
                Burst(transform.position, R.generatorGO, 1, 10);
                break;
            case ("protector"):
                Burst(transform.position, R.protectorGO, S.health / (transformThreshhold / 3), 10);
                break;
            case ("basic"):
                Burst(transform.position, R.basicGO, S.health / (transformThreshhold / 2), 10);
                break;
        }
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == R.foodTag)
        {
            Destroy(collision.gameObject);
            S.health++;
            S.goal = null;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        BasicCell bc = collision.gameObject.GetComponent<BasicCell>();
        if (bc != null && !S.merging && S.health < transformThreshhold /2 && bc.S.health < bc.transformThreshhold /2 && S.state != State.None)
        {
            bc.S.merging = true;
            bc.Merge(S.health);
            StopAllCoroutines();
            Destroy(gameObject);
        }
    }

    public void Merge(float addition)
    {
        ps.Play();
        S.health += addition;
        S.merging = false;
    }
}
