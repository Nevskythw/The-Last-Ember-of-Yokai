using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float radius = .25f;
    [SerializeField] private float lifetime = 4f;
    [SerializeField] private float hitDuration = .4f;
    [SerializeField] private EnemyAnimator anim;

    private Vector2 velocity;
    private int damage;
    private bool done;
    private float dieAt;
    private LayerMask playerLayer;
    private LayerMask groundLayer;

    private float Radius => radius * Mathf.Abs(transform.lossyScale.x);

    private void Awake()
    {
        playerLayer = LayerMask.GetMask("Player");
        groundLayer = LayerMask.GetMask("Ground");
    }

    public void Launch(Vector2 direction, float speed, int projectileDamage)
    {
        velocity = direction * speed;
        damage = projectileDamage;
        dieAt = Time.time + lifetime;
        if (anim != null)
            anim.Play("Travel");
    }

    private void FixedUpdate()
    {
        if (done)
            return;

        transform.position += (Vector3)(velocity * Time.fixedDeltaTime);

        if (Time.time > dieAt)
        {
            Destroy(gameObject);
            return;
        }

        Collider2D hit = Physics2D.OverlapCircle(transform.position, Radius, playerLayer);
        if (hit != null)
        {
            var target = hit.GetComponentInParent<IDamageable>();
            if (target != null)
                target.TakeDamage(damage, transform.position);
            Impact();
            return;
        }

        if (Physics2D.OverlapCircle(transform.position, Radius, groundLayer))
            Impact();
    }

    private void Impact()
    {
        done = true;
        if (anim != null)
            anim.Play("Hit");
        Destroy(gameObject, hitDuration);
    }
}
