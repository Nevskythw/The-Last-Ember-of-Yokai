using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class AkariSpiritStep : MonoBehaviour
{
    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 18f;
    [SerializeField] private float dashDuration = 0.16f;
    [SerializeField] private float reformationDuration = 0.12f;
    [SerializeField] private float horizontalDashAnimationDuration = 1f;
    [SerializeField] private float horizontalBallDuration = 0.8f;
    [SerializeField] private float horizontalReformAnimationDuration = 0.8f;

    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private AkariInputReader inputReader;
    [SerializeField] private AkariGroundCheck groundCheck;
    [SerializeField] private AkariMovement movement;

    private float defaultGravityScale;

    private bool hasUsedAirDash;
    private bool isDashing;
    private bool isRecovering;
    private bool isOffensiveDashing;
    private bool isHorizontalSpiritStep;
    private bool isInHorizontalBallPhase;

    private bool passingReaperQueued;
    private bool passingReaperAttackFinished;
    private bool isPassingReaperExiting;

    private Coroutine dashCoroutine;

    public bool IsDashing => isDashing;
    public bool IsRecovering => isRecovering;
    public bool IsPassingReaperQueued => passingReaperQueued;
    public bool IsPassingReaperExiting => isPassingReaperExiting;
    public bool IsHorizontalSpiritStepping => isHorizontalSpiritStep && isDashing;
    public bool IsHorizontalSpiritStepReforming => isHorizontalSpiritStep && isRecovering;

    // Future damage systems can check this property.
    public bool IsInvulnerable => isDashing && !isOffensiveDashing && (!isHorizontalSpiritStep || isInHorizontalBallPhase);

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
        if (Time.timeScale == 0f)
            return;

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

        if (movement.CurrentState == AkariMovementState.WallSlide || movement.CurrentState == AkariMovementState.WallCling)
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

        isHorizontalSpiritStep = !offensive && Mathf.Abs(direction.x) > 0.5f;

        if (isHorizontalSpiritStep)
        {
            yield return HorizontalSpiritStepRoutine(direction);
            yield break;
        }

        rb.gravityScale = 0f;

        float elapsed = 0f;

        while (elapsed < dashDuration)
        {
            rb.linearVelocity = direction * dashSpeed;

            elapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = defaultGravityScale;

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

        isHorizontalSpiritStep = false;

        isRecovering = false;
        dashCoroutine = null;
    }

    private IEnumerator HorizontalSpiritStepRoutine(Vector2 direction)
    {
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;

        // Dash animation: hold Akari's world position.
        yield return new WaitForSeconds(horizontalDashAnimationDuration);

        // Ball animation: actual horizontal movement.
        isInHorizontalBallPhase = true;
        rb.linearVelocity = direction * dashSpeed;

        yield return new WaitForSeconds(horizontalBallDuration);

        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = defaultGravityScale;
        isInHorizontalBallPhase = false;

        isDashing = false;
        isOffensiveDashing = false;
        isRecovering = true;

        // Reform animation.
        yield return new WaitForSeconds(horizontalReformAnimationDuration);

        isHorizontalSpiritStep = false;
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

        isDashing = false;
        isRecovering = false;
        passingReaperQueued = false;
        passingReaperAttackFinished = false;
        isPassingReaperExiting = false;
        isHorizontalSpiritStep = false;
        isInHorizontalBallPhase = false;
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
