using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Health))]
public abstract class Enemy : MonoBehaviour
{
    [Header("Contact damage")]
    [SerializeField] private int contactDamage = 1;

    [Header("Hit reaction")]
    [SerializeField] private Vector2 knockback = new Vector2(6f, 4f);
    [SerializeField] private float stunTime = .25f;
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private float despawnDelay = .4f;

    protected Rigidbody2D body;
    protected Collider2D bodyCollider;
    protected Health health;

    private LayerMask playerLayer;
    private float stunUntil;

    public bool IsStunned => Time.time < stunUntil;
    public bool IsDead { get; private set; }

    protected virtual void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        health = GetComponent<Health>();
        playerLayer = LayerMask.GetMask("Player");

        health.Damaged += HandleDamaged;
        health.Died += HandleDied;
    }

    protected virtual void OnDestroy()
    {
        if (health == null)
            return;
        health.Damaged -= HandleDamaged;
        health.Died -= HandleDied;
    }

    protected virtual void FixedUpdate()
    {
        if (IsDead)
            return;
        TryContactDamage();
    }

    private void TryContactDamage()
    {
        Bounds b = bodyCollider.bounds;
        Collider2D hit = Physics2D.OverlapBox(b.center, b.size, 0f, playerLayer);
        if (hit == null)
            return;

        IDamageable target = hit.GetComponentInParent<IDamageable>();
        if (target != null)
            target.TakeDamage(contactDamage, transform.position);
    }

    private void HandleDamaged(Vector2 source)
    {
        if (IsDead)
            return;


        float dir = transform.position.x >= source.x ? 1f : -1f;
        body.linearVelocity = new Vector2(dir * knockback.x, knockback.y);
        stunUntil = Time.time + stunTime;

        if (sprite != null)
            StartCoroutine(Flash());
        OnDamaged(source);
    }

    private void HandleDied()
    {
        IsDead = true;
        body.linearVelocity = Vector2.zero;
        body.simulated = false;
        bodyCollider.enabled = false;

        OnDied();
        StartCoroutine(Despawn());
    }

    private IEnumerator Flash()
    {
        sprite.color = Color.red;
        yield return new WaitForSeconds(.08f);
        sprite.color = Color.white;
    }

    private IEnumerator Despawn()
    {
        yield return new WaitForSeconds(despawnDelay);
        gameObject.SetActive(false); // not destroyed, so checkpoints can bring it back later
    }

    // For subclasses to react (play sounds, change behavior...)
    protected virtual void OnDamaged(Vector2 source) { }
    protected virtual void OnDied() { }
}
