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

    [Header("Moonfall Damage")]
    [SerializeField] private int moonfallDamage = 22;

    [Header("Moonfall Movement")]
    [SerializeField] private float moonfallLaunchForce = 18f;

    [Header("Light Attack Timing")]
    [SerializeField] private float startupDuration = 0.12f;
    [SerializeField] private float hitDuration = 0.12f;
    [SerializeField] private float recoveryDuration = 0.18f;

    [Header("Falling Moon Timing")]
    [SerializeField] private float heavyStartupDuration = 0.3f;
    [SerializeField] private float heavyHitDuration = 0.16f;
    [SerializeField] private float heavyRecoveryDuration = 0.4f;

    [Header("Moonfall Timing")]
    [SerializeField] private float moonfallStartupDuration = 0.2f;
    [SerializeField] private float moonfallHitDuration = 0.2f;
    [SerializeField] private float moonfallRecoveryDuration = 0.35f;

    [Header("Moonfall Hitbox")]
    [SerializeField] private Vector2 moonfallHitboxOffset = new Vector2(0f, -1f);
    [SerializeField] private Vector2 moonfallHitboxSize = new Vector2(1.2f, 1.5f);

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
            yield return new WaitForSeconds(startupDuration);

            attackHitbox.Activate(damages[i]);
            yield return new WaitForSeconds(hitDuration);
            attackHitbox.Deactivate();

            yield return new WaitForSeconds(recoveryDuration);

            if (i >= damages.Length - 1)
                break;

            float remainingWindow = comboInputWindow;

            while (remainingWindow > 0f &&
                   !lightInputBuffered &&
                   !heavyInputBuffered)
            {
                remainingWindow -= Time.deltaTime;
                yield return null;
            }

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
        if (movement.IsGrounded)
        {
            // Falling Moon
            yield return new WaitForSeconds(heavyStartupDuration);

            attackHitbox.Activate(heavyAttackDamage);
            yield return new WaitForSeconds(heavyHitDuration);
            attackHitbox.Deactivate();

            yield return new WaitForSeconds(heavyRecoveryDuration);
        }
        else
        {
            // Moonfall
            yield return new WaitForSeconds(moonfallStartupDuration);

            // Launch Akari upwards while preserving horizontal velocity.
            movement.ApplyMoonfallLaunch(moonfallLaunchForce);

            attackHitbox.Activate(
                moonfallDamage,
                moonfallHitboxOffset,
                moonfallHitboxSize
            );

            yield return new WaitForSeconds(moonfallHitDuration);
            attackHitbox.Deactivate();

            yield return new WaitForSeconds(moonfallRecoveryDuration);
        }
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
