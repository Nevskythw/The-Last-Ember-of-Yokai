using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class AkariSpiritStep : MonoBehaviour
{
    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 18f;
    [SerializeField] private float dashDuration = 0.16f;
    [SerializeField] private float reformationDuration = 0.12f;

    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private AkariInputReader inputReader;
    [SerializeField] private AkariGroundCheck groundCheck;
    [SerializeField] private AkariMovement movement;
    [SerializeField] private Transform visuals;
    [SerializeField] private ParticleSystem dashEffect;

    private float defaultGravityScale;

    private bool hasUsedAirDash;
    private bool isDashing;
    private bool isRecovering;
    private bool isOffensiveDashing;

    private bool passingReaperQueued;
    private bool passingReaperAttackFinished;
    private bool isPassingReaperExiting;

    private Coroutine dashCoroutine;

    public bool IsDashing => isDashing;
    public bool IsRecovering => isRecovering;
    public bool IsPassingReaperQueued => passingReaperQueued;
    public bool IsPassingReaperExiting => isPassingReaperExiting;

    // Future damage systems can check this property.
    public bool IsInvulnerable => isDashing && !isOffensiveDashing;

    public bool CanStartDash => !isDashing && !isRecovering && !passingReaperQueued && (groundCheck.IsGrounded || !hasUsedAirDash);

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (inputReader == null)
            inputReader = GetComponent<AkariInputReader>();

        if (movement == null)
            movement = GetComponent<AkariMovement>();

        defaultGravityScale = rb.gravityScale;
    }

    private void Update()
    {
        // Landing refreshes Akari's air dash.
        if (groundCheck.IsGrounded)
        {
            hasUsedAirDash = false;
        }

        if (inputReader.ConsumeDashPressed())
        {
            TryDash();
        }
    }

    private void TryDash()
    {
        if (!CanStartDash)
            return;

        bool isGrounded = groundCheck.IsGrounded;

        // Akari can only use one dash before landing.
        if (!isGrounded && hasUsedAirDash)
            return;

        Vector2 direction = GetDashDirection();

        if (!isGrounded)
        {
            hasUsedAirDash = true;
        }

        dashCoroutine = StartCoroutine(DashRoutine(direction, false));
    }

    public IEnumerator PassingReaperDash()
    {
        if (!CanStartDash)
            yield break;

        bool isGrounded = groundCheck.IsGrounded;

        if (!isGrounded)
            hasUsedAirDash = true;

        Vector2 direction = new Vector2(movement.FacingDirection, 0f);

        yield return DashRoutine(direction, true);
    }

    private Vector2 GetDashDirection()
    {
        Vector2 input = inputReader.MoveInput;

        // No directional input: dash in the facing direction.
        if (input.sqrMagnitude < 0.01f)
        {
            return new Vector2(movement.FacingDirection, 0f);
        }

        // Choose only one axis. Horizontal wins ties.
        if (Mathf.Abs(input.x) >= Mathf.Abs(input.y))
        {
            return new Vector2(Mathf.Sign(input.x), 0f);
        }

        return new Vector2(0f, Mathf.Sign(input.y));
    }

    private IEnumerator DashRoutine(Vector2 direction, bool offensive)
    {
        isDashing = true;
        isOffensiveDashing = offensive;

        rb.gravityScale = 0f;

        if (!offensive && visuals != null)
            visuals.gameObject.SetActive(false);

        if (dashEffect != null)
            dashEffect.Play();

        float elapsed = 0f;

        while (elapsed < dashDuration)
        {
            rb.linearVelocity = direction * dashSpeed;

            elapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = defaultGravityScale;

        if (dashEffect != null)
        {
            dashEffect.Stop(
                true,
                ParticleSystemStopBehavior.StopEmitting
            );
        }

        if (!offensive && visuals != null)
            visuals.gameObject.SetActive(true);

        isDashing = false;
        isOffensiveDashing = false;

        isRecovering = true;

        if (passingReaperQueued)
        {
            yield return new WaitUntil(() => passingReaperAttackFinished);

            isPassingReaperExiting = true;
        }

        yield return new WaitForSeconds(reformationDuration);

        isPassingReaperExiting = false;
        passingReaperAttackFinished = false;

        isRecovering = false;
        dashCoroutine = null;
    }

    private void OnDisable()
    {
        if (dashCoroutine != null)
        {
            StopCoroutine(dashCoroutine);
            dashCoroutine = null;
        }

        if (rb != null)
        {
            if (isDashing)
                rb.linearVelocity = Vector2.zero;

            rb.gravityScale = defaultGravityScale;
        }

        if (visuals != null)
            visuals.gameObject.SetActive(true);

        if (dashEffect != null)
        {
            dashEffect.Stop(
                true,
                ParticleSystemStopBehavior.StopEmitting
            );
        }

        isDashing = false;
        isRecovering = false;
        passingReaperQueued = false;
        passingReaperAttackFinished = false;
        isPassingReaperExiting = false;
    }

    public void QueuePassingReaperAttack()
    {
        if (!isDashing || passingReaperQueued)
            return;

        passingReaperQueued = true;
        passingReaperAttackFinished = false;
    }

    public void CompletePassingReaperAttack()
    {
        passingReaperAttackFinished = true;
    }

    public void EndPassingReaper()
    {
        passingReaperQueued = false;
        passingReaperAttackFinished = false;
        isPassingReaperExiting = false;
    }
}
