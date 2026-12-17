using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class AkariAttackHitbox : MonoBehaviour
{
    private BoxCollider2D hitbox;
    private readonly HashSet<IDamageable> hitTargets = new();

    private int damage;
    private bool isActive;

    private Vector2 defaultOffset;
    private Vector2 defaultSize;

    private void Awake()
    {
        hitbox = GetComponent<BoxCollider2D>();

        hitbox.isTrigger = true;

        defaultOffset = hitbox.offset;
        defaultSize = hitbox.size;

        hitbox.enabled = false;
    }

    public void Activate(int attackDamage)
    {
        ActivateInternal(attackDamage, defaultOffset, defaultSize);
    }

    public void Activate(int attackDamage, Vector2 offset, Vector2 size)
    {
        ActivateInternal(attackDamage, offset, size);
    }

    private void ActivateInternal(int attackDamage, Vector2 offset, Vector2 size)
    {
        if (attackDamage <= 0)
            return;

        damage = attackDamage;
        hitTargets.Clear();

        hitbox.offset = offset;
        hitbox.size = size;

        isActive = true;
        hitbox.enabled = true;
    }

    public void Deactivate()
    {
        isActive = false;
        hitbox.enabled = false;
        hitTargets.Clear();

        hitbox.offset = defaultOffset;
        hitbox.size = defaultSize;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActive)
            return;

        if (other.transform.root == transform.root)
            return;

        IDamageable target = other.GetComponentInParent<IDamageable>();

        if (target == null || hitTargets.Contains(target))
            return;

        hitTargets.Add(target);
        target.TakeDamage(damage);
    }
}
