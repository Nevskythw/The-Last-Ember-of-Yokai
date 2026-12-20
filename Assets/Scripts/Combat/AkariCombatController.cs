using System.Collections;
using UnityEngine;

public class AkariCombatController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AkariInputReader inputReader;
    [SerializeField] private AkariMovement movement;
    [SerializeField] private AkariAttackHitbox attackHitbox;
    [SerializeField] private AkariSpiritStep spiritStep;
    [SerializeField] private AkariAnimationController animationController;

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

    [Header("Passing Reaper")]
    [SerializeField] private int passingReaperDamage = 18;
    [SerializeField] private float passingReaperHitDuration = 0.18f;
    [SerializeField] private float passingReaperRecoveryDuration = 0.35f;
    [SerializeField] private Vector2 passingReaperHitboxOffset = new Vector2(1f, 0f);
    [SerializeField] private Vector2 passingReaperHitboxSize = new Vector2(1.5f, 1.2f);

    [Header("Combo Settings")]
    [SerializeField] private float comboInputWindow = 1f;

    private bool isAttacking;
    private bool lightInputBuffered;
    private bool heavyInputBuffered;
    private bool passingReaperInputPending;

    public bool IsAttacking => isAttacking;

    public AkariCombatAttackType CurrentAttack { get; private set; }

    private void Awake()
    {
        if (inputReader == null)
            inputReader = GetComponent<AkariInputReader>();

        if (movement == null)
            movement = GetComponent<AkariMovement>();

        if (attackHitbox == null)
            attackHitbox = GetComponentInChildren<AkariAttackHitbox>();

        if (spiritStep == null)
            spiritStep = GetComponent<AkariSpiritStep>();

        if (animationController == null)
            animationController = GetComponent<AkariAnimationController>();
    }

    private bool CanStartLightAttack()
    {
        return movement.CurrentState == AkariMovementState.Idle ||
               movement.CurrentState == AkariMovementState.Run;
    }

    private bool CanStartHeavyAttack()
    {
        return movement.CurrentState == AkariMovementState.Idle ||
               movement.CurrentState == AkariMovementState.Run ||
               movement.CurrentState == AkariMovementState.Fall;
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (inputReader.ConsumePassingReaperPressed())
        {
            passingReaperInputPending = true;
        }

        if (passingReaperInputPending)
        {
            if (spiritStep.IsDashing)
            {
                passingReaperInputPending = false;
                spiritStep.QueuePassingReaperAttack();

                if (spiritStep.IsPassingReaperQueued)
                    StartCoroutine(PerformPassingReaperAttack());

                return;
            }

            if (!spiritStep.CanStartDash)
                passingReaperInputPending = false;
        }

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
            if (CanStartHeavyAttack())
                StartCoroutine(PerformHeavyAttack());

            return;
        }

        if (inputReader.ConsumeLightAttackPressed())
        {
            if (CanStartLightAttack())
                StartCoroutine(PerformLightCombo());
        }
    }

    private IEnumerator PerformPassingReaperAttack()
    {
        isAttacking = true;

        CurrentAttack = AkariCombatAttackType.PassingReaper;

        movement.SetCombatLocked(true);

        // Allow Akari to finish the entire dash.
        while (spiritStep.IsDashing)
            yield return null;

        animationController.SetAttacking(true);

        attackHitbox.Activate(passingReaperDamage, passingReaperHitboxOffset, passingReaperHitboxSize);

        yield return new WaitForSeconds(passingReaperHitDuration);

        attackHitbox.Deactivate();

        yield return new WaitForSeconds(passingReaperRecoveryDuration);

        // Tell Spirit Step that the attack is finished.
        spiritStep.CompletePassingReaperAttack();

        // Wait for the separate exit/reformation phase.
        while (spiritStep.IsRecovering)
            yield return null;

        FinishAttack();

        spiritStep.EndPassingReaper();
    }

    private IEnumerator PerformLightCombo()
    {
        isAttacking = true;

        CurrentAttack = AkariCombatAttackType.CrescentDance;

        movement.SetCombatLocked(true);
        animationController.SetAttacking(true);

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

            while (remainingWindow > 0f && !lightInputBuffered && !heavyInputBuffered && !inputReader.LightAttackHeld)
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

            if (inputReader.LightAttackHeld)
                continue;

            break;
        }

        FinishAttack();
    }

    private IEnumerator PerformHeavyAttack()
    {
        isAttacking = true;

        CurrentAttack = movement.IsGrounded ? AkariCombatAttackType.FallingMoon : AkariCombatAttackType.Moonfall;

        movement.SetCombatLocked(true);
        animationController.SetAttacking(true);

        yield return PerformHeavyAttackSequence();

        FinishAttack();
    }

    private IEnumerator PerformHeavyAttackSequence()
    {
        CurrentAttack = movement.IsGrounded ? AkariCombatAttackType.FallingMoon : AkariCombatAttackType.Moonfall;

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

            attackHitbox.Activate(moonfallDamage, moonfallHitboxOffset, moonfallHitboxSize);

            yield return new WaitForSeconds(moonfallHitDuration);
            attackHitbox.Deactivate();

            yield return new WaitForSeconds(moonfallRecoveryDuration);
        }
    }

    private void FinishAttack()
    {
        attackHitbox.Deactivate();

        movement.SetCombatLocked(false);
        animationController.SetAttacking(false);

        lightInputBuffered = false;
        heavyInputBuffered = false;
        isAttacking = false;

        CurrentAttack = AkariCombatAttackType.None;
    }

    public void CancelCurrentAttack()
    {
        StopAllCoroutines();

        if (attackHitbox != null)
            attackHitbox.Deactivate();

        if (movement != null)
        {
            movement.SetCombatLocked(false);
            animationController.SetAttacking(false);
        }

        lightInputBuffered = false;
        heavyInputBuffered = false;
        passingReaperInputPending = false;
        isAttacking = false;

        CurrentAttack = AkariCombatAttackType.None;
    }
}
