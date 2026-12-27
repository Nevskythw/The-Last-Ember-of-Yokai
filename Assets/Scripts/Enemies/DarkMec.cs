using System.Collections;
using UnityEngine;

public class DarkMec : PatrolEnemy
{
    [Header("Attack")]
    [SerializeField] private EnemyProjectile projectilePrefab;
    [SerializeField] private Vector2 highMuzzleOffset = new Vector2(1.5f, 2.1f);
    [SerializeField] private Vector2 lowMuzzleOffset = new Vector2(1.5f, .45f);
    [SerializeField] private float attackRange = 11f;
    [SerializeField] private float shotSpeed = 9f;
    [SerializeField] private int shotDamage = 1;
    [SerializeField] private float cooldown = 2.2f;
    [SerializeField, Range(0f, 1f)] private float lowAttackChance = .5f;
    [SerializeField, Range(0f, 1f)] private float fireAt = .6f;
    [SerializeField] private float fallbackLength = .6f;

    private float nextAttackTime;

    protected override void Update()
    {
        base.Update();
        if (IsDead || Busy || IsStunned || Time.time < nextAttackTime)
            return;
        if (!CanSeePlayer(attackRange))
            return;

        StartCoroutine(AttackRoutine(Random.value < lowAttackChance));
    }

    private IEnumerator AttackRoutine(bool low)
    {
        Busy = true;
        FacePlayer();

        if (low)
        {
            yield return PlayAndWait("Down", fallbackLength);
            yield return PlayAttack("AttackLow", fallbackLength, fireAt, () => Shoot(lowMuzzleOffset));
            yield return PlayAndWait("Up", fallbackLength);
        }
        else
        {
            yield return PlayAttack("AttackHigh", fallbackLength, fireAt, () => Shoot(highMuzzleOffset));
        }

        nextAttackTime = Time.time + cooldown;
        Busy = false;
        PlayLoop();
    }

    private void Shoot(Vector2 offset)
    {
        Vector2 origin = (Vector2)transform.position + new Vector2(offset.x * Facing, offset.y) * Scale;
        FireProjectile(projectilePrefab, origin, new Vector2(Facing, 0f), shotSpeed, shotDamage);
    }

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        int d = Application.isPlaying ? Facing : 1;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere((Vector2)transform.position + new Vector2(highMuzzleOffset.x * d, highMuzzleOffset.y), .15f);
        Gizmos.DrawWireSphere((Vector2)transform.position + new Vector2(lowMuzzleOffset.x * d, lowMuzzleOffset.y), .15f);
    }
}
