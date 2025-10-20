using UnityEngine;

public class HitBox : MonoBehaviour
{
    [Header("Modifiers")]
    [SerializeField] public Gradient damageColor;
    [SerializeField] public float damage;
    [SerializeField] public float knockBackPower;
    [SerializeField] public Vector3 direction;
    [ReadOnly][SerializeField] public Vector3 PostAnimDirection;

    public GameObject originObject;
    CircleCollider2D c_cc;
    [HideInInspector] public Platformer2DMovementBase c_mb;

    private void Start()
    {
        c_mb = GetComponentInParent<Platformer2DMovementBase>();
        c_cc = GetComponent<CircleCollider2D>();
    }

   public Vector3 FindGlobalDirection()
    {
        PostAnimDirection = transform.TransformDirection(direction);
        return PostAnimDirection.normalized;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + direction);
    }

    public void SomethingHit(GameObject thingHit)
    {
        // If enemy
        EnemyEmotionManager emotionManager;
        if (transform.parent.gameObject.TryGetComponent<EnemyEmotionManager>(out emotionManager) == true)
        {
            emotionManager.SentHit();
        }
    }
}
