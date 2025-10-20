using UnityEngine;
using SaintsField;
using SaintsField.Playa;
using System.Collections.Generic;

public class Cell : MonoBehaviour
{
    public enum State
    {
        None,
        Eating,
        Transforming,
        Special,
        Infant,
    }

    [System.Serializable]
    public struct States
    {
        [ReadOnly] public float health;
        public State state;
        [ReadOnly] public GameObject goal;
        [ReadOnly] public float searchResetTimer;
        [ReadOnly] public bool virusAttached;
        public bool merging;
    }
    [System.Serializable]
    public struct Modifiers
    {
        public float startHealth;
        public float healthDecayRate;
        public float moveSpeed;
        public float sightDistance;
        public float fearDistance;
        public float searchResetTimer;
    }
    [System.Serializable]
    public struct References
    {
        [LayoutStart("Components", ELayout.FoldoutBox)]
        [ReadOnly] public Rigidbody2D rb;
        [LayoutEnd]
        [LayoutStart("Tags", ELayout.FoldoutBox)]
        [Tag] public string foodTag;
        [Tag] public string virusTag;
        [Tag] public string cellTag;
        [Tag] public string protectorTag;
        [Tag] public string generatorTag;
        [LayoutEnd]
        [LayoutStart("Prefabs", ELayout.FoldoutBox)]
        public GameObject foodGO;
        public GameObject virusGO;
        public GameObject basicGO;
        public GameObject protectorGO;
        public GameObject generatorGO;
    }

    [SerializeField][SaintsRow][RichLabel("States")] public States S;
    [SerializeField][SaintsRow][RichLabel("Modifiers")] public Modifiers M;
    [SerializeField][SaintsRow][RichLabel("References")] public References R;

    public ParticleSystem ps;
    public SpriteRenderer face;

    public List<Sprite> sprites;

    public void ChangeFace(int num)
    {
        face.sprite = sprites[num];
        // 0 is norm
        // 1 is fear
        // 2 is happy
    }

    void Awake()
    {
        ps = GetComponentInChildren<ParticleSystem>();
    }

    void Start()
    {
        S.health = M.startHealth;
        R.rb = GetComponent<Rigidbody2D>();
        S.state = State.Eating;
    }

    public void MoveTowards(Vector2 position)
    {
        R.rb.AddForce((position - (Vector2)transform.position) * M.moveSpeed, ForceMode2D.Force);
    }

    public void MoveAway(Vector2 position)
    {
        R.rb.AddForce(((Vector2)transform.position - position) * M.moveSpeed, ForceMode2D.Force);
    }

    public GameObject FindClosest(float range, string tag)
    {
      Collider2D[] foundItems = Physics2D.OverlapCircleAll(transform.position, range);
        foreach (Collider2D item in foundItems) // go through objects in radius
        {
            if (item.gameObject.tag == tag) // if the object in list had the proper tag
            {
                return item.gameObject;
            }
        }
        return null;
    }
    /*
    public GameObject FindClosest(float range, string tag)
    {
        Collider2D[] foundItems = Physics2D.OverlapCircleAll(transform.position, range);
        foreach (Collider2D item in foundItems) // go through objects in radius
        {
            if (item.gameObject.tag == tag) // if the object in list had the proper tag
            {
                //raycast set up
                Vector2 directionToItem = transform.position - item.transform.position;
                float distanceToItem = Vector2.Distance(transform.position, item.transform.position);

                //raycast
                RaycastHit2D[] hits2D = Physics2D.RaycastAll((Vector2)transform.position + directionToItem.normalized, directionToItem, distanceToItem);
                GameObject hitOther = null;
                foreach (RaycastHit2D hit in hits2D)
                {
                    if (hit.collider.tag != tag)
                    {
                        hitOther = hit.collider.gameObject;
                    }
                }
                //if raycast hits the object (so the cell does not try and go through another or something)
                if (hitOther == null)
                {
                    return item.gameObject;
                }
            }
        }
        return null;
    }
    */
    public void Burst(Vector2 pos, GameObject burstObj,float burstAmount, float burstForce)
    {
        for(int i = 0; i < burstAmount; i++)
        {
            GameObject newFood = Instantiate(burstObj, transform.position, Quaternion.identity); // instantiate
            Vector2 randomVectorDirection = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)); // make random vector2
            newFood.GetComponent<Rigidbody2D>().AddForce(burstForce * randomVectorDirection, ForceMode2D.Impulse); // shoot the food in rand dir
        }
    }
    
    virtual public void Death()
    {
        Burst(transform.position, R.foodGO, S.health / 2, S.health + 3);
        Destroy(gameObject);
    }
    public void SizeUpdate(float size)
    {
        transform.localScale = Vector3.one * size;
    }

    public void MetabolicUpdate()
    {
        S.health -= M.healthDecayRate * Time.deltaTime;
        if (S.health <= 4)
        {
            Death();
        }
    }
}
