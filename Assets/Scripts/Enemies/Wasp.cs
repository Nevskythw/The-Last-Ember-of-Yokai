using System.Collections;
using UnityEngine;

public class Wasp : Enemy
{
    [Header("Flight")]
    [SerializeField] private float hoverSpeed = 2.5f;
    [SerializeField] private float chaseSpeed = 4.5f;
    [SerializeField] private float aggroRange = 10f;
    [SerializeField] private float hoverHeight = 2.2f;
    [SerializeField] private float bobAmplitude = .3f;
    [SerializeField] private float bobSpeed = 3f;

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

    protected override void Start()
    {
        base.Start();
        home = transform.position;
        seed = Random.value * 10f;
        SetLoop("Fly");
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (IsDead || IsStunned || Busy)
            return;

        if (player != null && DistanceToPlayer < aggroRange)
        {
            Vector2 target = (Vector2)player.position + new Vector2(0f, hoverHeight) + Bob();
            body.linearVelocity = Vector2.ClampMagnitude((target - body.position) * 3f, chaseSpeed);
            SetFacing(player.position.x >= body.position.x ? 1 : -1);

            if (Time.time >= nextAttackTime && DistanceToPlayer < attackRange)
                StartCoroutine(DiveRoutine());
        }
        else
        {
            Vector2 target = home + Bob();
            body.linearVelocity = Vector2.ClampMagnitude((target - body.position) * 2f, hoverSpeed);
        }
    }

    private Vector2 Bob()
    {
        return new Vector2(0f, Mathf.Sin(Time.time * bobSpeed + seed) * bobAmplitude);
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
