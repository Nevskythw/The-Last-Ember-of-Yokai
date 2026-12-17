using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class AkariAttackHitbox : MonoBehaviour
{
    private BoxCollider2D hitbox;
    private readonly HashSet<IDamageable> hitTargets = new();

    private int damage;
    private bool isActive;

    private Vector3 initialLocalPosition;

    private void Awake()
    {
        hitbox = GetComponent<BoxCollider2D>();

        initialLocalPosition = transform.localPosition;

        hitbox.isTrigger = true;
        hitbox.enabled = false;
    }

    public void SetFacingDirection(int direction)
    {
        Vector3 position = initialLocalPosition;

        position.x = Mathf.Abs(initialLocalPosition.x) * direction;

        transform.localPosition = position;
    }

    public void Activate(int attackDamage)
    {
        if (attackDamage <= 0)
            return;

        damage = attackDamage;
        hitTargets.Clear();

        isActive = true;
        hitbox.enabled = true;
    }

    public void Deactivate()
    {
        isActive = false;
        hitbox.enabled = false;
        hitTargets.Clear();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActive)
            return;

        IDamageable target = other.GetComponentInParent<IDamageable>();

        if (target == null || hitTargets.Contains(target))
            return;

        hitTargets.Add(target);
        target.TakeDamage(damage);
    }
}
