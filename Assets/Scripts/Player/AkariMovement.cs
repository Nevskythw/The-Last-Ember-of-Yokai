using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class AkariMovement : MonoBehaviour
{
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
    private float wallJumpLockedScaleX;

    private bool combatLocked;

    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private AkariInputReader inputReader;
    [SerializeField] private AkariGroundCheck groundCheck;
    [SerializeField] private AkariWallCheck wallCheck;
    [SerializeField] private Transform visuals;
    [SerializeField] private AkariSpiritStep spiritStep;
    [SerializeField] private Animator animator;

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

        HandleFacingDirection();
        HandleJumpInput();
        UpdateAnimationParameters();

        if (wallJumpLockCounter > 0f)
        {
            wallJumpLockCounter -= Time.deltaTime;
        }
    }

    private void FixedUpdate()
    {
        groundCheck.CheckGrounded();
        wallCheck.CheckWall(facingDirection);

        if (spiritStep != null && spiritStep.IsDashing)
            return;

        UpdateCoyoteTime();

        if (combatLocked)
            jumpBufferCounter = 0f;
        else
            HandleJump();

        Vector2 velocity = rb.linearVelocity;

        HandleHorizontalMovement(ref velocity);
        HandleWallCling(ref velocity);

        if (!isWallClinging)
        {
            HandleWallSlide(ref velocity);
            HandleBetterGravity(ref velocity);
        }

        HandleJumpCut(ref velocity);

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
            bool pressingUp = inputReader.MoveInput.y > 0.5f;

            if (pressingUp)
            {
                // Space + W: jump upwards.
                velocity.x = 0f;
                velocity.y = upwardWallJumpForce;
            }
            else
            {
                // Space alone: jump away from the wall.
                velocity.x = -wallCheck.WallDirection * wallJumpForce.x;
                velocity.y = wallJumpForce.y;
            }

            facingDirection = -wallCheck.WallDirection;
            wallJumpLockedScaleX = initialVisualScale.x * wallCheck.WallDirection;
            wallJumpOrientationLocked = true;

            if (animator != null)
            {
                animator.SetTrigger("WallJump");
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

    private void HandleHorizontalMovement(ref Vector2 velocity)
    {
        if (combatLocked)
        {
            velocity.x = 0f;
            return;
        }

        if (wallJumpLockCounter > 0f)
            return;

        float targetSpeed = inputReader.MoveInput.x * moveSpeed;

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

        bool canCling = !groundCheck.IsGrounded && wallCheck.IsTouchingWall && velocity.y <= 0f && pressingIntoWall;

        isWallClinging = canCling;

        if (isWallClinging)
        {
            // Clinging slows the fall instead of stopping it.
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

    public void UnlockWallJumpOrientation()
    {
        wallJumpOrientationLocked = false;
        visuals.localScale = new Vector3(initialVisualScale.x * facingDirection, initialVisualScale.y, initialVisualScale.z);
    }
}
