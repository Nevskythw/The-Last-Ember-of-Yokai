using System;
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
    [SerializeField] private float despawnDelay = .4f;

    [Header("Visuals")]
    [SerializeField] protected Transform visual;
    [SerializeField] protected SpriteRenderer sprite;
    [SerializeField] protected EnemyAnimator anim;
    [SerializeField] protected bool spriteFacesRight = true;

    [Header("Senses")]
    [SerializeField] protected LayerMask groundLayer;

    protected Rigidbody2D body;
    protected Collider2D bodyCollider;
    protected Health health;
    protected Transform player;
    protected LayerMask playerLayer;


    private float stunUntil;
    private Vector3 visualBaseScale = Vector3.one;
    private string loopAnim;
    private bool hitShow;

    public int Facing { get; private set; } = 1;
    public bool IsDead { get; private set; }
    public bool IsStunned => Time.time < stunUntil;

    // true while an attack is playing: the enemy can't be staggered
    protected bool Busy { get; set; }

    protected float DistanceToPlayer => player != null ? Vector2.Distance(transform.position, player.position) : float.MaxValue;
    protected float Scale => Mathf.Abs(transform.lossyScale.y);

    protected virtual void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        health = GetComponent<Health>();
        playerLayer = LayerMask.GetMask("Player");

        if (visual != null)
            visualBaseScale = visual.localScale; // keeps the scale you set in the editor
        SetFacing(1);

        health.Damaged += HandleDamaged;
        health.Died += HandleDied;
    }

    protected virtual void Start()
    {
        var pc = FindAnyObjectByType<PlayerController>();
        if (pc != null)
            player = pc.transform;
    }

    protected virtual void OnDestroy()
    {
        if (health == null)
            return;
        health.Damaged -= HandleDamaged;
        health.Died -= HandleDied;
    }

    protected virtual void Update()
    {
        // back to the normal animation once the hit reaction is over
        if (hitShow && !IsStunned && !IsDead)
        {
            hitShow = false;
            PlayLoop();
        }
    }

    protected virtual void FixedUpdate()
    {
        if (IsDead)
            return;
        TryContactDamage();
    }

    // ---------- Facing ----------

    protected void SetFacing(int dir)
    {
        if (dir == 0)
            return;
        Facing = dir;
        if (visual == null)
            return;

        float sign = spriteFacesRight ? dir : -dir;
        visual.localScale = new Vector3(Mathf.Abs(visualBaseScale.x) * sign, visualBaseScale.y, visualBaseScale.z);
    }

    protected void FacePlayer()
    {
        if (player != null)
            SetFacing(player.position.x >= transform.position.x ? 1 : -1);
    }

    // ---------- Animation ----------

    // The animation that loops while nothing else is happening
    protected void SetLoop(string state)
    {
        if (loopAnim == state)
            return;
        loopAnim = state;
        if (!Busy && !hitShow && !IsDead && anim != null)
            anim.Play(loopAnim);
    }

    protected void PlayLoop()
    {
        if (loopAnim != null && anim != null)
            anim.Play(loopAnim);
    }

    // Plays a state, waits for it to finish, and calls onFire at 'fireAt' (0..1) of its length.
    // Without the animation it uses fallbackLength, so enemies work before the art is in.
    protected IEnumerator PlayAttack(string state, float fallbackLength, float fireAt, Action onFire)
    {
        float length = fallbackLength;
        if (anim != null && anim.Play(state))
        {
            yield return null;
            length = anim.CurrentLength;
        }

        float wait = Mathf.Clamp01(fireAt) * length;
        if (wait > 0f)
            yield return new WaitForSeconds(wait);

        onFire?.Invoke();
        yield return new WaitForSeconds(Mathf.Max(0f, length - wait));
    }

    protected IEnumerator PlayAndWait(string state, float fallbackLength)
    {
        return PlayAttack(state, fallbackLength, 0f, null);
    }

    // ---------- Senses and shooting ----------

    protected bool CanSeePlayer(float range)
    {
        if (player == null || DistanceToPlayer > range)
            return false;

        Vector2 eye = bodyCollider.bounds.center;
        Vector2 target = (Vector2)player.position + Vector2.up * 1.2f;
        return !Physics2D.Linecast(eye, target, groundLayer);
    }

    protected void FireProjectile(EnemyProjectile prefab, Vector2 origin, Vector2 direction, float speed, int damage)
    {
        if (prefab == null)
            return;
        var p = Instantiate(prefab, origin, Quaternion.identity);
        p.Launch(direction.normalized, speed, damage);
    }

    // ---------- Damage ----------

    private void TryContactDamage()
    {
        if (contactDamage <= 0)
            return;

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

        Flash(Color.red);
        if (Busy)
            return; // attacks can't be interrupted

        float dir = transform.position.x >= source.x ? 1f : -1f;
        body.linearVelocity = new Vector2(dir * knockback.x, knockback.y);
        stunUntil = Time.time + stunTime;

        if (anim != null && anim.Play("Hit"))
            hitShow = true;
        OnDamaged(source);
    }

    private void HandleDied()
    {
        IsDead = true;
        StopAllCoroutines();
        if (sprite != null)
            sprite.color = Color.white;

        body.linearVelocity = Vector2.zero;
        body.simulated = false; // freeze in place while the death animation plays
        bodyCollider.enabled = false;

        OnDied();
        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        float wait = despawnDelay;
        if (anim != null && anim.Play("Death"))
        {
            yield return null;
            wait = anim.CurrentLength;
        }

        yield return new WaitForSeconds(wait);
        gameObject.SetActive(false); // not destroyed, so checkpoints can bring it back later
    }

    protected void Flash(Color color)
    {
        if (sprite != null && gameObject.activeInHierarchy)
            StartCoroutine(FlashRoutine(color));
    }

    private IEnumerator FlashRoutine(Color color)
    {
        sprite.color = color;
        yield return new WaitForSeconds(.08f);
        sprite.color = Color.white;
    }

    // For subclasses to react (play sounds, change behavior...)
    protected virtual void OnDamaged(Vector2 source) { }
    protected virtual void OnDied() { }
}
