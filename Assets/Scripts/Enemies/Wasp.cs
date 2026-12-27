using System.Collections;
using UnityEngine;

public class Wasp : Enemy
{
    [Header("Flight")]
    [SerializeField] private float hoverSpeed = 2.5f;
    [SerializeField] private float chaseSpeed = 4.5f;
    [SerializeField] private float aggroRange = 10f;
    [SerializeField] private float hoverHeight = 2.2f;
    [SerializeField] private float hoverSpread = 3f;
    [SerializeField] private float bobAmplitude = .3f;
    [SerializeField] private float bobSpeed = 3f;

    [Header("Spacing")]
    [SerializeField] private float separationRadius = 1.5f;
    [SerializeField] private float separationForce = 3f;

    [Header("Dive attack")]
    [SerializeField] private float attackRange = 5f;
    [SerializeField] private float windup = .25f;
    [SerializeField] private float diveSpeed = 12f;
    [SerializeField] private float diveTime = .4f;
    [SerializeField] private float recover = .5f;
    [SerializeField] private float attackCooldown = 2f;

    private float nextAttackTime;
    private Vector2 home;
    private float seed;
    private Vector2 hoverOffset;
    private float nextRepick;
    private LayerMask enemyMask;

    protected override void Start()
    {
        base.Start();
        home = transform.position;
        seed = Random.value * 10f;
        enemyMask = LayerMask.GetMask("Enemy");
        PickHoverOffset();
        SetLoop("Fly");
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (IsDead || IsStunned || Busy)
            return;

        if (player != null && DistanceToPlayer < aggroRange)
        {
            if (Time.time >= nextRepick)
                PickHoverOffset();

            Vector2 target = (Vector2)player.position + hoverOffset * Scale + Bob();
            Vector2 desired = (target - body.position) * 3f + Separation();
            body.linearVelocity = Vector2.ClampMagnitude(desired, chaseSpeed);
            SetFacing(player.position.x >= body.position.x ? 1 : -1);

            if (Time.time >= nextAttackTime && DistanceToPlayer < attackRange * Scale)
                StartCoroutine(DiveRoutine());
        }
        else
        {
            Vector2 target = home + Bob();
            Vector2 desired = (target - body.position) * 2f + Separation();
            body.linearVelocity = Vector2.ClampMagnitude(desired, hoverSpeed);
        }
    }

    private void PickHoverOffset()
    {
        float x = Random.Range(-hoverSpread, hoverSpread);
        if (Mathf.Abs(x) < .8f) x = x < 0f ? -.8f : .8f;

        hoverOffset = new Vector2(x, hoverHeight + Random.Range(-.4f, .8f));
        nextRepick = Time.time + Random.Range(2f, 4f);
    }

    private Vector2 Bob()
    {
        return new Vector2(0f, Mathf.Sin(Time.time * bobSpeed + seed) * bobAmplitude * Scale);
    }

    private Vector2 Separation()
    {
        Vector2 push = Vector2.zero;
        Collider2D[] hits = Physics2D.OverlapCircleAll(body.position, separationRadius * Scale, enemyMask);

        foreach (var other in hits)
        {
            if (other.attachedRigidbody == body)
                continue;
            if (other.GetComponentInParent<Wasp>() == null)
                continue;

            Vector2 away = body.position - (Vector2)other.transform.position;
            if (away.sqrMagnitude < .0001f) away = Random.insideUnitCircle;
            push += away.normalized / Mathf.Max(.3f, away.magnitude);
        }

        return push * separationForce;
    }

    private IEnumerator DiveRoutine()
    {
        Busy = true;
        body.linearVelocity = Vector2.zero;
        if (anim != null)
            anim.Play("Attack");

        yield return new WaitForSeconds(windup);

        Vector2 aim = ((Vector2)player.position + Vector2.up * 1f - body.position).normalized;
        SetFacing(aim.x >= 0f ? 1 : -1);
        body.linearVelocity = aim * diveSpeed;
        yield return new WaitForSeconds(diveTime);

        body.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(recover);

        nextAttackTime = Time.time + attackCooldown;
        Busy = false;
        PlayLoop();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, aggroRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
