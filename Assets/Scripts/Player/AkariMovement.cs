using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class AkariMovement : MonoBehaviour
{
    private AkariMovementState currentState = AkariMovementState.Idle;
    public AkariMovementState CurrentState => currentState;

    [Header("Horizontal Movement")]
    [SerializeField] private float moveSpeed = 7.5f;
    [SerializeField] private float acceleration = 60f;
    [SerializeField] private float deceleration = 80f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 23f;
    [SerializeField] private float jumpCutMultiplier = 0.5f;
    [SerializeField] private float coyoteTime = 0.12f;
    [SerializeField] private float jumpBufferTime = 0.12f;
    [SerializeField] private float fallGravityMultiplier = 1.67f;
    [SerializeField] private float maxFallSpeed = 25f;

    [Header("Wall Movement")]
    [SerializeField] private float wallSlideSpeed = 2.5f;
    [SerializeField] private Vector2 wallJumpForce = new Vector2(10f, 12f);
    [SerializeField] private float upwardWallJumpForce = 18f;
    [SerializeField] private float wallJumpLockTime = 0.15f;

    private bool isWallClinging;
    private bool wallJumpOrientationLocked;

    private bool wallJumpAnimatorEntered;
    private int wallJumpAnimatorEntryDeadlineFrame;

    private const int WallJumpAnimatorEntryGraceFrames = 2;

    private bool verticalWallJumpLocked;
    private float wallJumpLockedScaleX;

    private bool combatLocked;
    private bool movementFrozen;
    private float gravityBeforeFreeze;

    private int verticalWallJumpDirection;

    [Header("Wall Visual Offset")]
    [SerializeField] private float wallVisualOffsetRight = 0.75f;
    [SerializeField] private float wallVisualOffsetLeft = 1.125f;
    [SerializeField] private float wallVisualSmoothTime = 0.08f;

    private float visualPositionVelocity;
    private float currentWallOffset;
    private float targetWallOffset;

    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private AkariInputReader inputReader;
    [SerializeField] private AkariGroundCheck groundCheck;
    [SerializeField] private AkariWallCheck wallCheck;
    [SerializeField] private Transform visuals;
    [SerializeField] private AkariSpiritStep spiritStep;
    [SerializeField] private Animator animator;

    private AkariController akariController;

    private float coyoteCounter;
    private float jumpBufferCounter;
    private float wallJumpLockCounter;

    private int facingDirection = 1;

    private Vector3 initialVisualScale;

    private bool jumpCutQueued;

    private float defaultGravityScale;

    public int FacingDirection => facingDirection;
    public bool IsGrounded => groundCheck != null && groundCheck.IsGrounded;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (animator == null && visuals != null)
            animator = visuals.GetComponent<Animator>();

        if (akariController == null)
            akariController = GetComponent<AkariController>();

        defaultGravityScale = rb.gravityScale;

        if (inputReader == null)
            inputReader = GetComponent<AkariInputReader>();

        if (visuals != null)
            initialVisualScale = visuals.localScale;

        if (spiritStep == null)
            spiritStep = GetComponent<AkariSpiritStep>();
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        UpdateWallJumpOrientationLock();
        HandleFacingDirection();
        HandleJumpInput();
        UpdateAnimationParameters();

        if (wallJumpLockCounter > 0f)
        {
            wallJumpLockCounter -= Time.deltaTime;
        }
    }

    private void OnDisable()
    {
        ReleaseWallJumpOrientationLock();
    }

    private void FixedUpdate()
    {
        groundCheck.CheckGrounded();
        wallCheck.CheckWall(facingDirection);

        if (movementFrozen)
        {
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 0f;
            UpdateMovementState(Vector2.zero);
            return;
        }

        if (spiritStep != null && spiritStep.IsDashing)
        {
            UpdateMovementState(rb.linearVelocity);
            return;
        }

        UpdateCoyoteTime();

        if (combatLocked)
            jumpBufferCounter = 0f;
        else
            HandleJump();

        Vector2 velocity = rb.linearVelocity;

        if (akariController != null && akariController.StateMachine != null && akariController.StateMachine.CurrentState != null)
        {
            akariController.StateMachine.CurrentState.ApplyHorizontalMovement(ref velocity);
        }
        else
        {
            ApplyDefaultHorizontalMovement(ref velocity);
        }

        HandleWallCling(ref velocity);

        bool useWallClingPath = currentState == AkariMovementState.WallCling && isWallClinging && !groundCheck.IsGrounded & wallCheck.IsTouchingWall & rb.linearVelocity.y <= 0f && !verticalWallJumpLocked && !wallJumpOrientationLocked;

        if (!useWallClingPath)
        {
            HandleWallSlide(ref velocity);
            HandleBetterGravity(ref velocity);
        }

        HandleJumpCut(ref velocity);

        if (verticalWallJumpLocked && velocity.y <= 0f)
        {
            verticalWallJumpLocked = false;
            wallJumpOrientationLocked = false;
        }

        UpdateMovementState(velocity);
        UpdateWallVisualOffset();

        rb.linearVelocity = velocity;
    }

    private void UpdateAnimationParameters()
    {
        if (animator == null)
            return;

        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        animator.SetBool("IsGrounded", groundCheck.IsGrounded);
        animator.SetFloat("VerticalSpeed", rb.linearVelocity.y);

        bool isWallSliding =
            !groundCheck.IsGrounded &&
            wallCheck.IsTouchingWall &&
            rb.linearVelocity.y <= 0f;

        animator.SetBool("IsWallSliding", isWallSliding);
    }

    private void HandleFacingDirection()
    {
        bool interactingWithWall = !groundCheck.IsGrounded && wallCheck.IsTouchingWall && rb.linearVelocity.y <= 0f;

        if (wallJumpOrientationLocked)
        {
            visuals.localScale = new Vector3(wallJumpLockedScaleX, initialVisualScale.y, initialVisualScale.z);

            return;
        }

        if (verticalWallJumpLocked)
        {
            facingDirection = -verticalWallJumpDirection;

            visuals.localScale = new Vector3(initialVisualScale.x * verticalWallJumpDirection, initialVisualScale.y, initialVisualScale.z);

            return;
        }

        if (combatLocked)
            return;

        if (interactingWithWall)
        {
            facingDirection = -wallCheck.WallDirection;

            // Wall animations are authored facing left.
            visuals.localScale = new Vector3(initialVisualScale.x * wallCheck.WallDirection, initialVisualScale.y, initialVisualScale.z);

            return;
        }

        float horizontalInput = inputReader.MoveInput.x;

        if (horizontalInput > 0.01f)
            facingDirection = 1;
        else if (horizontalInput < -0.01f)
            facingDirection = -1;

        visuals.localScale = new Vector3(initialVisualScale.x * facingDirection, initialVisualScale.y, initialVisualScale.z);
    }

    private void HandleJumpInput()
    {
        if (inputReader.ConsumeJumpPressed())
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        if (inputReader.ConsumeJumpReleased())
        {
            jumpCutQueued = true;
        }
    }

    private void UpdateCoyoteTime()
    {
        if (groundCheck.IsGrounded)
        {
            coyoteCounter = coyoteTime;
        }
        else
        {
            coyoteCounter -= Time.fixedDeltaTime;
        }
    }

    private void HandleJump()
    {
        if (jumpBufferCounter <= 0f)
            return;

        // Prevent another jump immediately after a wall jump.
        if (wallJumpLockCounter > 0f)
        {
            jumpBufferCounter = 0f;
            return;
        }

        Vector2 velocity = rb.linearVelocity;

        // Wall jump takes priority over coyote time.
        if (!groundCheck.IsGrounded && wallCheck.IsTouchingWall && velocity.y <= 0f)
        {
            bool verticalWallJump = isWallClinging && inputReader.MoveInput.y > 0.1f;

            if (verticalWallJump)
            {
                // Jump vertically while maintaining the orientation towards the wall.
                verticalWallJumpDirection = wallCheck.WallDirection;

                velocity.x = 0f;
                velocity.y = upwardWallJumpForce;

                verticalWallJumpLocked = true;
            }
            else
            {
                // Space alone: jump away from the wall.
                velocity.x = -wallCheck.WallDirection * wallJumpForce.x;
                velocity.y = wallJumpForce.y;
            }

            facingDirection = -wallCheck.WallDirection;

            if (!verticalWallJump)
            {
                wallJumpAnimatorEntered = false;
                wallJumpAnimatorEntryDeadlineFrame = Time.frameCount + WallJumpAnimatorEntryGraceFrames;

                wallJumpLockedScaleX = initialVisualScale.x * wallCheck.WallDirection;
                wallJumpOrientationLocked = true;

                visuals.localScale = new Vector3(wallJumpLockedScaleX, initialVisualScale.y, initialVisualScale.z);
            }

            if (animator != null)
            {
                if (verticalWallJump)
                {
                    animator.SetTrigger("VerticalWallJump");
                }
                else
                {
                    animator.SetTrigger("WallJump");
                }
            }

            rb.linearVelocity = velocity;

            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
            wallJumpLockCounter = wallJumpLockTime;

            return;
        }

        // Normal jump.
        if (groundCheck.IsGrounded || coyoteCounter > 0f)
        {
            velocity.y = jumpForce;
            rb.linearVelocity = velocity;

            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
        }
    }

    public void ApplyDefaultHorizontalMovement(ref Vector2 velocity)
    {
        if (combatLocked)
        {
            velocity.x = 0f;
            return;
        }

        if (wallJumpLockCounter > 0f || verticalWallJumpLocked)
            return;

        float horizontalInput = inputReader.MoveInput.x;
        float targetSpeed;

        if (groundCheck.IsGrounded)
        {
            bool hasHorizontalInput = Mathf.Abs(horizontalInput) > 0.01f;
            bool hasHorizontalMomentum = Mathf.Abs(velocity.x) > 0.1f;
            bool shouldRun = hasHorizontalInput || hasHorizontalMomentum;

            targetSpeed = shouldRun ? horizontalInput * moveSpeed : 0f;
        }
        else
        {
            // Preserve the existing input-based air control.
            targetSpeed = horizontalInput * moveSpeed;
        }

        float speedChange = Mathf.Abs(targetSpeed) > 0.01f ? acceleration : deceleration;

        velocity.x = Mathf.MoveTowards(velocity.x, targetSpeed, speedChange * Time.fixedDeltaTime);
    }

    private void HandleWallSlide(ref Vector2 velocity)
    {
        bool canInteractWithWall = !groundCheck.IsGrounded && wallCheck.IsTouchingWall && rb.linearVelocity.y <= 0f;

        if (!canInteractWithWall)
        {
            rb.gravityScale = defaultGravityScale;
            return;
        }

        rb.gravityScale = defaultGravityScale;

        velocity.y = Mathf.Max(velocity.y, -wallSlideSpeed);
    }

    private void HandleWallCling(ref Vector2 velocity)
    {
        bool pressingIntoWall = inputReader.MoveInput.x * wallCheck.WallDirection > 0.1f;

        bool canDescendAlongWall = !groundCheck.IsGrounded && wallCheck.IsTouchingWall && velocity.y <= 0f;

        bool canCling = canDescendAlongWall && pressingIntoWall;

        // Retain this flag during the first integration step.
        isWallClinging = canCling;

        bool useClingSpeed = canDescendAlongWall && isWallClinging && !verticalWallJumpLocked && !wallJumpOrientationLocked;

        if (useClingSpeed)
        {
            rb.gravityScale = defaultGravityScale;
            velocity.y = Mathf.Max(velocity.y, -wallSlideSpeed * 0.5f);
        }
    }

    private void HandleJumpCut(ref Vector2 velocity)
    {
        if (jumpCutQueued)
        {
            if (velocity.y > 0f)
            {
                velocity.y *= jumpCutMultiplier;
            }

            jumpCutQueued = false;
        }
    }

    private void HandleBetterGravity(ref Vector2 velocity)
    {
        bool isWallSliding = !groundCheck.IsGrounded && wallCheck.IsTouchingWall && velocity.y <= 0f;

        if (isWallSliding)
        {
            rb.gravityScale = defaultGravityScale;
            return;
        }

        if (velocity.y < 0f)
        {
            rb.gravityScale = defaultGravityScale * fallGravityMultiplier;

            velocity.y = Mathf.Max(velocity.y, -maxFallSpeed);
        }
        else
        {
            rb.gravityScale = defaultGravityScale;
        }
    }

    public void SetCombatLocked(bool locked)
    {
        combatLocked = locked;
    }

    public void ApplyMoonfallLaunch(float upwardForce)
    {
        Vector2 velocity = rb.linearVelocity;

        // Change vertical velocity without overwriting horizontal velocity.
        velocity.y = upwardForce;

        rb.linearVelocity = velocity;

        // Allow horizontal movement while Akari is launched upwards.
        combatLocked = false;
    }

    public void SetAttackingAnimation(bool attacking)
    {
        if (animator == null)
            return;

        animator.SetBool("IsAttacking", attacking);
    }

    private void UpdateWallJumpOrientationLock()
    {
        if (!wallJumpOrientationLocked)
            return;

        if (animator == null || !animator.isActiveAndEnabled || animator.runtimeAnimatorController == null)
        {
            ReleaseWallJumpOrientationLock();
            return;
        }

        AnimatorStateInfo currentStateInfo = animator.GetCurrentAnimatorStateInfo(0);

        bool currentStateIsWallJump = currentStateInfo.IsName("Base Layer.WallJump");

        bool isTransitioning = animator.IsInTransition(0);

        bool nextStateIsWallJump = isTransitioning && animator.GetNextAnimatorStateInfo(0).IsName("Base Layer.WallJump");

        if (currentStateIsWallJump || nextStateIsWallJump)
        {
            wallJumpAnimatorEntered = true;
            return;
        }

        if (wallJumpAnimatorEntered && !isTransitioning)
        {
            ReleaseWallJumpOrientationLock();
            return;
        }

        if (!wallJumpAnimatorEntered && !isTransitioning && Time.frameCount > wallJumpAnimatorEntryDeadlineFrame)
        {
            ReleaseWallJumpOrientationLock();
        }
    }

    private void ReleaseWallJumpOrientationLock()
    {
        wallJumpOrientationLocked = false;
        wallJumpAnimatorEntered = false;
    }

    private void UpdateMovementState(Vector2 velocity)
    {
        if (spiritStep != null && spiritStep.IsDashing)
        {
            ChangeState(AkariMovementState.SpiritStep);
            return;
        }

        if (verticalWallJumpLocked)
        {
            ChangeState(AkariMovementState.VerticalWallJump);
            return;
        }

        if (wallJumpOrientationLocked)
        {
            ChangeState(AkariMovementState.WallJump);
            return;
        }

        if (groundCheck.IsGrounded)
        {
            bool hasHorizontalInput = Mathf.Abs(inputReader.MoveInput.x) > 0.01f;

            bool hasHorizontalMomentum = Mathf.Abs(velocity.x) > 0.1f;

            ChangeState(!combatLocked && (hasHorizontalInput || hasHorizontalMomentum) ? AkariMovementState.Run : AkariMovementState.Idle);

            return;
        }

        if (wallCheck.IsTouchingWall && velocity.y <= 0f)
        {
            ChangeState(isWallClinging ? AkariMovementState.WallCling : AkariMovementState.WallSlide);
            return;
        }

        ChangeState(velocity.y > 0f ? AkariMovementState.Jump : AkariMovementState.Fall);
    }

    private void ChangeState(AkariMovementState newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;
    }

    private void UpdateWallVisualOffset()
    {
        bool shouldOffset = isWallClinging || (!groundCheck.IsGrounded && wallCheck.IsTouchingWall && rb.linearVelocity.y <= 0f) || verticalWallJumpLocked || (wallJumpOrientationLocked);

        if (shouldOffset)
        {
            int wallDirection;

            if (verticalWallJumpLocked)
            {
                wallDirection = verticalWallJumpDirection;
            }
            else if (wallJumpOrientationLocked)
            {
                wallDirection = Mathf.RoundToInt(wallJumpLockedScaleX / initialVisualScale.x);
            }
            else
            {
                wallDirection = wallCheck.WallDirection;
            }

            if (wallDirection != 0)
            {
                float offset = wallDirection == 1 ? wallVisualOffsetRight : wallVisualOffsetLeft;

                targetWallOffset = -wallDirection * offset;
            }
        }
        else
        {
            targetWallOffset = 0f;
        }

        currentWallOffset = Mathf.SmoothDamp(currentWallOffset, targetWallOffset, ref visualPositionVelocity, wallVisualSmoothTime);

        Vector3 position = visuals.localPosition;
        position.x = currentWallOffset;
        visuals.localPosition = position;
    }
}
