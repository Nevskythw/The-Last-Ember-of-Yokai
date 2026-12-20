using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class AkariSpiritStep : MonoBehaviour
{
    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 18f;
    [SerializeField] private float dashDuration = 0.16f;
    [SerializeField] private float reformationDuration = 0.12f;
    [SerializeField] private float horizontalReformAnimationDuration = 0.8f;

    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private AkariInputReader inputReader;
    [SerializeField] private AkariGroundCheck groundCheck;
    [SerializeField] private AkariMovement movement;

    [Header("Spirit Ball")]
    [SerializeField] private SpiritBall ballPrefab;
    [SerializeField] private Collider2D bodyCollider;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private float ballDistance = 14f;
    [SerializeField] private float ballSpeed = 18f;
    [SerializeField] private float maxHorizontalStepTime = 4f; // safety net if an event is missing
    [SerializeField] private Vector2 reformOffset = new Vector2(1, 0);
    [SerializeField] private float ballSpawnForwardOffset = 1f;

    public int SpiritStepPhase { get; private set; } // 0 none, 1 dash, 2 ball (hidden), 3 reform
    public Transform ActiveBallTransform => activeBall != null ? activeBall.transform : null;

    private SpiritBall activeBall;
    private Vector2 stepDirection;
    private Vector2 ballTarget;
    private bool ballLaunched, ballArrived, dashClipFinished;
    private readonly List<SpriteRenderer> hiddenRenderers = new List<SpriteRenderer>();

    private float reformForward;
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
    private bool ballHitWall;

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
        ballLaunched = ballArrived = dashClipFinished = ballHitWall = false;
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;

        stepDirection = direction;
        ballLaunched = ballArrived = dashClipFinished = false;

        SpiritStepPhase = 1; // Animator plays SpiritStep_Dash, whose events drive the next steps

        float timer = 0f;
        while (!(dashClipFinished && ballArrived) && timer < maxHorizontalStepTime)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        // Akari reappears where the ball ended.
        if (ballLaunched && activeBall != null)
        {
            Vector2 offset = ballHitWall ? Vector2.zero : new Vector2(reformForward * Mathf.Sign(stepDirection.x), reformOffset.y);
            Vector2 reformPosition = ballTarget + offset;

            transform.position = new Vector3(reformPosition.x, reformPosition.y, transform.position.z);
            Physics2D.SyncTransforms();
            rb.position = reformPosition;
        }

        if (activeBall != null)
            Destroy(activeBall.gameObject);

        rb.simulated = true;
        SetVisualVisible(true);

        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = defaultGravityScale;
        isInHorizontalBallPhase = false;
        isDashing = false;
        isOffensiveDashing = false;
        isRecovering = true;

        SpiritStepPhase = 3;
        yield return new WaitForSeconds(horizontalReformAnimationDuration);

        SpiritStepPhase = 0;
        isHorizontalSpiritStep = false;
        isRecovering = false;
        dashCoroutine = null;
    }

    // Animation event on Akari-dash_4
    public void LaunchBall()
    {
        if (SpiritStepPhase != 1 || ballLaunched)
            return;

        ballLaunched = true;
        ballHitWall = false;

        float travel = ballDistance;
        reformForward = Mathf.Max(0f, reformOffset.x);

        var filter = new ContactFilter2D { useLayerMask = true, layerMask = obstacleMask, useTriggers = false };
        var hits = new RaycastHit2D[8];

        int count = bodyCollider.Cast(stepDirection, filter, hits, ballDistance + reformForward);
        for (int i = 0; i < count; i++)
        {
            // Only walls count; skip floor/ceiling contacts.
            if (Mathf.Abs(hits[i].normal.x) < 0.5f)
                continue;

            if (hits[i].distance < ballDistance)
            {
                // Wall stops the ball: no reform offset at all.
                ballHitWall = true;
                travel = Mathf.Min(travel, Mathf.Max(0f, hits[i].distance - 0.02f));
            }
            else
            {
                // Wall sits inside the offset zone: shorten the offset to fit.
                reformForward = Mathf.Min(reformForward, Mathf.Max(0f, hits[i].distance - ballDistance - 0.02f));
            }
        }

        ballTarget = rb.position + stepDirection * travel;

        // Spawn ahead of Akari, but never past the wall stop.
        float spawnForward = Mathf.Min(ballSpawnForwardOffset, travel);
        Vector3 spawnPosition = transform.position + (Vector3)(stepDirection * spawnForward);

        activeBall = Instantiate(ballPrefab, spawnPosition, Quaternion.identity);
        activeBall.Launch(ballTarget, ballSpeed, stepDirection.x, () => ballArrived = true);
    }

    // Animation event on the last Dash frame
    public void OnDashClipFinished()
    {
        if (SpiritStepPhase != 1)
            return;

        dashClipFinished = true;
        SetVisualVisible(false);
        rb.simulated = false;          // also makes her untouchable while she's the ball
        isInHorizontalBallPhase = true;
        SpiritStepPhase = 2;
    }

    private void SetVisualVisible(bool visible)
    {
        if (!visible)
        {
            foreach (var r in GetComponentsInChildren<SpriteRenderer>())
            {
                if (!r.enabled) continue;
                r.enabled = false;
                hiddenRenderers.Add(r);
            }
            return;
        }

        foreach (var r in hiddenRenderers)
            if (r != null) r.enabled = true;

        hiddenRenderers.Clear();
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
            rb.simulated = true;
            SetVisualVisible(true);
        }

        SpiritStepPhase = 0;
        if (activeBall != null)
            Destroy(activeBall.gameObject);

        isDashing = false;
        isRecovering = false;
        passingReaperQueued = false;
        passingReaperAttackFinished = false;
        isPassingReaperExiting = false;
        isHorizontalSpiritStep = false;
        isInHorizontalBallPhase = false;
        SpiritStepPhase = 0;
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
