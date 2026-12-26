using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 5;
    [SerializeField] private float invulnerabilityTime = 1f;

    private float invulnerableUntil;

    public int Current { get; private set; }
    public int Max => maxHealth;
    public bool IsDead { get; private set; }
    public bool IsInvulnerable => Time.time < invulnerableUntil;

    public event Action<Vector2> Damaged;
    public event Action Died;

    public bool BlockDamage { get; set; }
    public Func<Vector2, bool> BlockFilter { get; set; }
    public event Action<Vector2> DamageBlocked;

    private void Awake()
    {
        Current = maxHealth;
    }

    public void SetHealth(int current, int max)
    {
        maxHealth = max;
        Current = Mathf.Clamp(current, 1, max);
    }

    public void TakeDamage(int amount, Vector2 hitSource)
    {
        if (IsDead)
            return;

        if (BlockDamage || (BlockFilter != null && BlockFilter(hitSource)))
        {
            DamageBlocked?.Invoke(hitSource);
            return;
        }

        if (IsInvulnerable)
            return;

        Current = Mathf.Max(0, Current - amount);
        invulnerableUntil = Time.time + invulnerabilityTime;

        if (Current == 0)
        {
            IsDead = true;
            Died?.Invoke();
        }
        else
        {
            Damaged?.Invoke(hitSource);
        }
    }

    public void ResetHealth()
    {
        Current = maxHealth;
        IsDead = false;
        invulnerableUntil = 0f;
    }
}
