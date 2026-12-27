using System.Collections;
using UnityEngine;

public class BallTank : PatrolEnemy
{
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

    private bool shielded;
    private int hitsLeft;
    private float nextShotTime;
    private float regenAt;

    // it rolls using its single Idle frame
    protected override string MoveAnim => "Idle";

    protected override void Start()
    {
        base.Start();

        SetShield(startsShielded);
        health.DamageBlocked += OnBlocked;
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

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectRange);
    }
}
