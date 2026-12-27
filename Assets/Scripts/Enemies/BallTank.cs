using System.Collections;
using UnityEngine;

public class BallTank : Enemy
{
    [Header("Flight")]
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float chaseSpeed = 3.5f;
    [SerializeField] private float patrolRadius = 5f;
    [SerializeField] private float leashRadius = 10f; // furthest it follows from where it started
    [SerializeField] private float preferredDistance = 6f;
    [SerializeField] private float hoverHeight = 4f; // above the player's feet when attacking
    [SerializeField] private float bobAmplitude = .25f;
    [SerializeField] private float bobSpeed = 2.5f;
    [SerializeField] private float wallCheckDistance = .5f;

    [Header("Shield")]
    [SerializeField] private GameObject shieldVisual; // the "Shield Alone" sprite, shown while the shield is up
    [SerializeField] private bool startsShielded = true;
    [SerializeField] private int shieldHits = 3;
    [SerializeField] private float shieldRegenTime = 0f; // 0 = the shield never comes back
    [SerializeField] private float shieldUpFallback = .8f;
    [SerializeField] private float shieldBreakFallback = .7f;

    [Header("Shooting")]
    [SerializeField] private EnemyProjectile projectilePrefab;
    [SerializeField] private Vector2 muzzleOffset = Vector2.zero;
    [SerializeField] private float detectRange = 12f;
    [SerializeField] private float shotSpeed = 9f;
    [SerializeField] private int shotDamage = 1;
    [SerializeField] private float cooldown = 1.5f;
    [SerializeField, Range(0f, 1f)] private float fireAt = .6f;
    [SerializeField] private float shootFallback = 1.2f;

    private Vector2 home;
    private bool shielded;
    private int hitsLeft;
    private float nextShotTime;
    private float regenAt;

    protected override void Start()
    {
        base.Start();

        home = transform.position;
        SetShield(startsShielded);
        health.DamageBlocked += OnBlocked;
        SetLoop("Idle");
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (health != null)
            health.DamageBlocked -= OnBlocked;
    }

    protected override void Update()
    {
        base.Update();
        if (IsDead || Busy || IsStunned)
            return;

        if (!shielded && shieldRegenTime > 0f && regenAt > 0f && Time.time >= regenAt)
        {
            StartCoroutine(RaiseShield());
            return;
        }

        // it shoots whether or not the shield is up
        if (Time.time >= nextShotTime && CanSeePlayer(detectRange))
            StartCoroutine(ShootRoutine());
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (IsDead || IsStunned)
            return;

        if (Busy)
        {
            body.linearVelocity = Vector2.zero; // holds still while shooting
            return;
        }

        if (CanSeePlayer(detectRange))
            Engage();
        else
            Patrol();
    }

    private void Patrol()
    {
        bool beyond = (body.position.x - home.x) * Facing > patrolRadius;
        if (beyond || HitsWall())
            SetFacing(-Facing);

        float vertical = Mathf.Clamp((home.y + Bob() - body.position.y) * 2f, -patrolSpeed, patrolSpeed);
        body.linearVelocity = new Vector2(Facing * patrolSpeed, vertical);
    }

    private void Engage()
    {
        float side = body.position.x >= player.position.x ? 1f : -1f;
        Vector2 target = (Vector2)player.position + new Vector2(side * preferredDistance, hoverHeight + Bob());
        target.x = Mathf.Clamp(target.x, home.x - leashRadius, home.x + leashRadius);

        body.linearVelocity = Vector2.ClampMagnitude((target - body.position) * 2f, chaseSpeed);
        FacePlayer();
    }

    private float Bob()
    {
        return Mathf.Sin(Time.time * bobSpeed) * bobAmplitude * Scale;
    }

    private bool HitsWall()
    {
        Bounds b = bodyCollider.bounds;
        return Physics2D.Raycast(b.center, Vector2.right * Facing, b.extents.x + wallCheckDistance * Scale, groundLayer);
    }

    private void SetShield(bool on)
    {
        shielded = on;
        hitsLeft = shieldHits;
        health.BlockDamage = on;
        if (shieldVisual != null)
            shieldVisual.SetActive(on);
    }

    private IEnumerator ShootRoutine()
    {
        Busy = true;
        FacePlayer();
        yield return PlayAttack("Shoot", shootFallback, fireAt, Fire);
        nextShotTime = Time.time + cooldown;
        Busy = false;
        PlayLoop();
    }

    private void Fire()
    {
        if (player == null)
            return;

        Vector2 origin = (Vector2)bodyCollider.bounds.center + muzzleOffset * Scale;
        Vector2 target = (Vector2)player.position + Vector2.up * 1.2f;
        FireProjectile(projectilePrefab, origin, target - origin, shotSpeed, shotDamage);
    }

    private void OnBlocked(Vector2 source)
    {
        if (IsDead || !shielded)
            return;

        Flash(new Color(.6f, .9f, 1f));
        hitsLeft--;
        if (hitsLeft <= 0)
            StartCoroutine(BreakShield());
    }

    private IEnumerator BreakShield()
    {
        Busy = true;
        SetShield(false);

        yield return PlayAndWait("ShieldBreak", shieldBreakFallback); // this animation includes the shield shattering

        Busy = false;
        PlayLoop();
        if (shieldRegenTime > 0f)
            regenAt = Time.time + shieldRegenTime;
    }

    private IEnumerator RaiseShield()
    {
        Busy = true;
        regenAt = 0f;

        yield return PlayAndWait("ShieldUp", shieldUpFallback);

        SetShield(true);
        Busy = false;
        PlayLoop();
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 center = Application.isPlaying ? (Vector3)home : transform.position;

        Gizmos.color = Color.green;
        Gizmos.DrawLine(center + Vector3.left * patrolRadius, center + Vector3.right * patrolRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectRange);
    }
}
