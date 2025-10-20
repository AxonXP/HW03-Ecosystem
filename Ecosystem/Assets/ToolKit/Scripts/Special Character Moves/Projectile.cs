using System.Collections;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Main")]
    [SerializeField] private float m_force;           // Default force applied
    [HideInInspector] public string origin;           // Identifier for projectile origin
    [HideInInspector] public Vector2 m_direction;     // Direction vector

    [Header("Other")]
    [SerializeField] private bool DELAYEDFORCE;       // Flag for delayed force application
    [SerializeField] private bool CUSTOMFORCE;        // Flag for custom application
    [SerializeField] private float m_forceDelay;      // Delay time for applying force
    [SerializeField] private LayerMask lm_destructionLayer;

    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (!CUSTOMFORCE)
        {
            if (DELAYEDFORCE)
                StartCoroutine(ApplyDelayedForce());
            else
                ApplyForce();
        }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private IEnumerator ApplyDelayedForce()
    {
        yield return new WaitForSeconds(m_forceDelay);
        ApplyForce();
    }

    /// <summary>
    /// Apply the default force along m_direction with the serialized m_force.
    /// </summary>
    public void ApplyForce()
    {
        ApplyForce(m_direction, m_force);
    }

    /// <summary>
    /// Apply default force magnitude along the given direction.
    /// </summary>
    public void ApplyForce(Vector2 direction)
    {
        ApplyForce(direction, m_force);
    }

    /// <summary>
    /// Apply the given force along the given direction.
    /// </summary>
    public void ApplyForce(Vector2 direction, float force)
    {
        rb = GetComponent<Rigidbody2D>();
        Vector2 dir = direction.normalized;
        rb.AddForce(dir * force, ForceMode2D.Impulse);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (((1 << collision.gameObject.layer) & lm_destructionLayer) != 0)
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (((1 << collision.gameObject.layer) & lm_destructionLayer) != 0)
            Destroy(gameObject);
    }
}
