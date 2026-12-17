using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class WispFlameProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 12f;
    [SerializeField] private float lifetime = 3f;

    private Rigidbody2D rb;
    private int damage;
    private Vector2 direction;
    private bool hasHit;
    private Transform owner;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize(Vector2 travelDirection, int projectileDamage, Transform projectileOwner)
    {
        direction = travelDirection.normalized;
        damage = projectileDamage;
        owner = projectileOwner;

        rb.gravityScale = 0f;
        rb.linearVelocity = direction * speed;

        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit)
            return;

        if (owner != null && other.transform.root == owner)
            return;

        IDamageable target = other.GetComponentInParent<IDamageable>();

        if (target != null)
        {
            hasHit = true;
            target.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        // Ignore other trigger zones, but stop at solid obstacles.
        if (!other.isTrigger)
        {
            hasHit = true;
            Destroy(gameObject);
        }
    }
}
