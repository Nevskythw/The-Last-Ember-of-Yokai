using System.Collections;
using UnityEngine;

public class AkariCombatController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AkariInputReader inputReader;
    [SerializeField] private AkariMovement movement;
    [SerializeField] private AkariAttackHitbox attackHitbox;

    [Header("Crescent Dance Damage")]
    [SerializeField] private int lightAttackDamage = 10;
    [SerializeField] private int secondAttackDamage = 12;
    [SerializeField] private int thirdAttackDamage = 16;

    [Header("Falling Moon Damage")]
    [SerializeField] private int heavyAttackDamage = 25;

    [Header("Light Attack Timing")]
    [SerializeField] private float startupDuration = 0.12f;
    [SerializeField] private float hitDuration = 0.12f;
    [SerializeField] private float recoveryDuration = 0.18f;

    [Header("Heavy Attack Timing")]
    [SerializeField] private float heavyStartupDuration = 0.3f;
    [SerializeField] private float heavyHitDuration = 0.16f;
    [SerializeField] private float heavyRecoveryDuration = 0.4f;

    [Header("Combo Settings")]
    [SerializeField] private float comboInputWindow = 1f;

    private bool isAttacking;
    private bool lightInputBuffered;
    private bool heavyInputBuffered;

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
        {
            if (inputReader.ConsumeLightAttackPressed())
                lightInputBuffered = true;

            if (inputReader.ConsumeHeavyAttackPressed())
                heavyInputBuffered = true;

            return;
        }

        if (inputReader.ConsumeHeavyAttackPressed())
        {
            StartCoroutine(PerformHeavyAttack());
            return;
        }

        if (inputReader.ConsumeLightAttackPressed())
            StartCoroutine(PerformLightCombo());
    }

    private IEnumerator PerformLightCombo()
    {
        isAttacking = true;
        movement.SetCombatLocked(true);
        movement.SetAttackingAnimation(true);

        int[] damages =
        {
            lightAttackDamage,
            secondAttackDamage,
            thirdAttackDamage
        };

        for (int i = 0; i < damages.Length; i++)
        {
            // Startup
            yield return new WaitForSeconds(startupDuration);

            // Active
            attackHitbox.Activate(damages[i]);
            yield return new WaitForSeconds(hitDuration);
            attackHitbox.Deactivate();

            // Recovery
            yield return new WaitForSeconds(recoveryDuration);

            // No branching after the final light hit.
            if (i >= damages.Length - 1)
                break;

            // Wait for either a light or heavy attack input.
            float remainingWindow = comboInputWindow;

            while (remainingWindow > 0f &&
                   !lightInputBuffered &&
                   !heavyInputBuffered)
            {
                remainingWindow -= Time.deltaTime;
                yield return null;
            }

            // Heavy attack takes priority over the next light hit.
            if (heavyInputBuffered)
            {
                lightInputBuffered = false;
                heavyInputBuffered = false;

                yield return PerformHeavyAttackSequence();
                break;
            }

            if (lightInputBuffered)
            {
                lightInputBuffered = false;
                continue;
            }

            break;
        }

        FinishAttack();
    }

    private IEnumerator PerformHeavyAttack()
    {
        isAttacking = true;
        movement.SetCombatLocked(true);
        movement.SetAttackingAnimation(true);

        yield return PerformHeavyAttackSequence();

        FinishAttack();
    }

    private IEnumerator PerformHeavyAttackSequence()
    {
        // Startup
        yield return new WaitForSeconds(heavyStartupDuration);

        // Active
        attackHitbox.Activate(heavyAttackDamage);
        yield return new WaitForSeconds(heavyHitDuration);
        attackHitbox.Deactivate();

        // Recovery
        yield return new WaitForSeconds(heavyRecoveryDuration);
    }

    private void FinishAttack()
    {
        attackHitbox.Deactivate();

        movement.SetCombatLocked(false);
        movement.SetAttackingAnimation(false);

        lightInputBuffered = false;
        heavyInputBuffered = false;
        isAttacking = false;
    }
}
