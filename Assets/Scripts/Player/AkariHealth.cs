using System;
using UnityEngine;

public class AkariHealth : MonoBehaviour, IDamageable
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 100;

    private int currentHealth;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    public event Action<int, int> HealthChanged;

    public event Action Defeated;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || currentHealth <= 0)
            return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        HealthChanged?.Invoke(currentHealth, maxHealth);

        Debug.Log($"Akari took {damage} damage. Health: {currentHealth}/{maxHealth}");

        if (currentHealth == 0)
        {
            Debug.Log("Akari has been defeated.");
            Defeated?.Invoke();
        }
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || currentHealth <= 0)
            return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);

        HealthChanged?.Invoke(currentHealth, maxHealth);

        Debug.Log($"Akari healed. Health: {currentHealth}/{maxHealth}");
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        HealthChanged?.Invoke(currentHealth, maxHealth);
    }
}
