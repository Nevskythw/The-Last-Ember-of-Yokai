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

    [Header("Attack Timing")]
    [SerializeField] private float startupDuration = 0.12f;
    [SerializeField] private float hitDuration = 0.12f;
    [SerializeField] private float recoveryDuration = 0.18f;

    [Header("Combo Settings")]
    [SerializeField] private float comboInputWindow = 1f;

    private float comboInputBufferTimer;

    private bool isAttacking;
    private bool comboInputBuffered;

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
        if (!isAttacking)
        {
            if (inputReader.ConsumeLightAttackPressed())
                StartCoroutine(PerformLightCombo());

            return;
        }

        if (inputReader.ConsumeLightAttackPressed())
        {
            comboInputBuffered = true;
            comboInputBufferTimer = comboInputWindow;
        }

        if (comboInputBufferTimer > 0f)
            comboInputBufferTimer -= Time.deltaTime;

        if (comboInputBufferTimer <= 0f)
            comboInputBuffered = false;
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
            // Startup: Akari prepares the attack.
            yield return new WaitForSeconds(startupDuration);

            // Active: the hitbox can deal damage.
            attackHitbox.Activate(damages[i]);

            yield return new WaitForSeconds(hitDuration);

            attackHitbox.Deactivate();

            // Recovery: wait for the next combo input.
            yield return new WaitForSeconds(recoveryDuration);

            bool continueCombo = comboInputBuffered;

            comboInputBuffered = false;
            comboInputBufferTimer = 0f;

            if (!continueCombo)
                break;
        }

        attackHitbox.Deactivate();

        movement.SetCombatLocked(false);
        movement.SetAttackingAnimation(false);

        comboInputBuffered = false;
        isAttacking = false;
    }
}
