using System.Collections;
using UnityEngine;

public class AkariCombatController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AkariInputReader inputReader;
    [SerializeField] private AkariMovement movement;
    [SerializeField] private AkariAttackHitbox attackHitbox;

    [Header("Light Attack Test")]
    [SerializeField] private int lightAttackDamage = 10;
    [SerializeField] private float startupDuration = 0.12f;
    [SerializeField] private float hitDuration = 0.12f;
    [SerializeField] private float recoveryDuration = 0.18f;

    private bool isAttacking;

    private void Awake()
    {
        if (inputReader == null)
            inputReader = GetComponent<AkariInputReader>();

        if (movement == null)
            movement = GetComponent<AkariMovement>();

        if (attackHitbox == null)
            attackHitbox = GetComponentInChildren<AkariAttackHitbox>();
    }

    private void Update()
    {
        if (isAttacking)
            return;

        if (inputReader.ConsumeLightAttackPressed())
        {
            StartCoroutine(PerformLightAttack());
        }
    }

    private IEnumerator PerformLightAttack()
    {
        isAttacking = true;
        movement.SetCombatLocked(true);
        movement.SetAttackingAnimation(true);

        // Startup: the attack is preparing.
        yield return new WaitForSeconds(startupDuration);

        // Active: the hitbox can deal damage.
        attackHitbox.Activate(lightAttackDamage);

        yield return new WaitForSeconds(hitDuration);

        attackHitbox.Deactivate();

        // Recovery: Akari cannot move yet.
        yield return new WaitForSeconds(recoveryDuration);

        movement.SetCombatLocked(false);
        movement.SetAttackingAnimation(false);
        isAttacking = false;
    }
}
