using System.Collections;
using UnityEngine;

public class Shielder : PatrolEnemy
{
    [Header("Shield")]
    [SerializeField] private bool blocksFromFront = true;
    [SerializeField] private float turnDelay = .8f;

    private float behindSince = -1f;

    [Header("Sight")]
    [SerializeField] private float sightRange = 11f;
    [SerializeField] private float maxHeightDifference = 3f;

    [Header("Ranged attack")]
    [SerializeField] private EnemyProjectile projectilePrefab;
    [SerializeField] private Vector2 muzzleOffset = new Vector2(1.2f, 1.1f);
    [SerializeField] private float shotSpeed = 8f;
    [SerializeField] private int shotDamage = 1;
    [SerializeField] private float rangeCooldown = 2.5f;
    [SerializeField, Range(0f, 1f)] private float rangeFireAt = .6f;
    [SerializeField] private float rangeFallback = 1.4f;

    [Header("Melee attack")]
    [SerializeField] private float meleeRange = 2.5f;
    [SerializeField] private Vector2 meleeBoxSize = new Vector2(3.5f, 2.5f);
    [SerializeField] private Vector2 meleeBoxOffset = new Vector2(2f, 1.2f);
    [SerializeField] private int meleeDamage = 1;
    [SerializeField] private float meleeCooldown = 2f;
    [SerializeField, Range(0f, 1f)] private float meleeHitAt = .5f;
    [SerializeField] private float meleeFallback = 1.7f;

    private float nextRangeTime;
    private float nextMeleeTime;

    protected override void Start()
    {
        base.Start();
        health.BlockFilter = IsHitBlocked;
        health.DamageBlocked += OnBlocked;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (health != null)
            health.DamageBlocked -= OnBlocked;
    }

    private bool IsHitBlocked(Vector2 source)
    {
        if (!blocksFromFront || IsDead)
            return false;
        return (source.x - transform.position.x) * Facing > 0f; // the hit comes from the side it faces
    }

    private void OnBlocked(Vector2 source)
    {
        Flash(new Color(.6f, .9f, 1f));
    }

    protected override void Update()
    {
        base.Update();
        if (IsDead || Busy || IsStunned || player == null)
            return;

        bool inSight = CanSeePlayer(sightRange) && Mathf.Abs(player.position.y - transform.position.y) <= maxHeightDifference;

        if (!inSight)
        {
            behindSince = -1f;
            return;
        }

        // player is behind: hesitate before turning, leaving its back open
        if ((player.position.x - transform.position.x) * Facing < 0f)
        {
            if (behindSince < 0f)
            {
                behindSince = Time.time;
                PauseMovement(turnDelay);
            }

            if (Time.time - behindSince < turnDelay)
                return;

            FacePlayer();
        }

        behindSince = -1f;

        float dist = Mathf.Abs(player.position.x - transform.position.x);

        if (dist <= meleeRange * Scale && Time.time >= nextMeleeTime)
            StartCoroutine(MeleeRoutine());
        else if (dist > meleeRange * Scale && Time.time >= nextRangeTime)
            StartCoroutine(RangeRoutine());
    }

    private IEnumerator RangeRoutine()
    {
        Busy = true;
        FacePlayer();
        yield return PlayAttack("Range", rangeFallback, rangeFireAt, ShootAtPlayer);
        nextRangeTime = Time.time + rangeCooldown;
        Busy = false;
        PlayLoop();
    }

    private void ShootAtPlayer()
    {
        if (player == null)
            return;

        Vector2 origin = (Vector2)transform.position + new Vector2(muzzleOffset.x * Facing, muzzleOffset.y) * Scale;
        Vector2 target = (Vector2)player.position + Vector2.up * 1.2f;
        FireProjectile(projectilePrefab, origin, target - origin, shotSpeed, shotDamage);
    }

    private IEnumerator MeleeRoutine()
    {
        Busy = true;
        FacePlayer();
        yield return PlayAttack("Attack", meleeFallback, meleeHitAt, MeleeHit);
        nextMeleeTime = Time.time + meleeCooldown;
        Busy = false;
        PlayLoop();
    }

    private void MeleeHit()
    {
        Vector2 center = (Vector2)transform.position + new Vector2(meleeBoxOffset.x * Facing, meleeBoxOffset.y) * Scale;
        Collider2D hit = Physics2D.OverlapBox(center, meleeBoxSize * Scale, 0f, playerLayer);
        if (hit == null)
            return;

        var target = hit.GetComponentInParent<IDamageable>();
        if (target != null)
            target.TakeDamage(meleeDamage, transform.position);
    }

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        int d = Application.isPlaying ? Facing : 1;

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube((Vector2)transform.position + new Vector2(meleeBoxOffset.x * d, meleeBoxOffset.y) * Mathf.Abs(transform.lossyScale.y), meleeBoxSize);
        Gizmos.DrawWireSphere((Vector2)transform.position + new Vector2(muzzleOffset.x * d, muzzleOffset.y), .15f);
    }
}
