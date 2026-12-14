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
    [SerializeField] private float wallJumpGraceTime = 0.18f;

    private float wallJumpGraceCounter;

    [Header("Wall Movement")]
    [SerializeField] private float wallSlideSpeed = 2.5f;
    [SerializeField] private Vector2 wallJumpForce = new Vector2(10f, 12f);
    [SerializeField] private float upwardWallJumpForce = 18f;
    [SerializeField] private float wallJumpLockTime = 0.15f;
    [SerializeField] private float wallClingDuration = 0.25f;

    private float wallClingCounter;
    private bool isWallClinging;

    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private AkariInputReader inputReader;
    [SerializeField] private AkariGroundCheck groundCheck;
    [SerializeField] private AkariWallCheck wallCheck;
    [SerializeField] private Transform visuals;
    [SerializeField] private AkariSpiritStep spiritStep;

    private float coyoteCounter;
    private float jumpBufferCounter;
    private float wallJumpLockCounter;

    private int facingDirection = 1;

    private Vector3 initialVisualScale;

    private bool jumpCutQueued;

    private float defaultGravityScale;

    public int FacingDirection => facingDirection;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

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
        HandleFacingDirection();
        HandleJumpInput();

        if (wallJumpLockCounter > 0f)
        {
            wallJumpLockCounter -= Time.deltaTime;
        }
    }

    private void FixedUpdate()
    {
        groundCheck.CheckGrounded();
        wallCheck.CheckWall(facingDirection);

        if (groundCheck.IsGrounded || !wallCheck.IsTouchingWall)
        {
            wallClingCounter = wallClingDuration;
        }
        else if (wallClingCounter > 0f && !isWallClinging)
        {
            wallClingCounter -= Time.fixedDeltaTime;
        }

        if (spiritStep != null && spiritStep.IsDashing)
            return;

        UpdateCoyoteTime();
        HandleJump();

        if (wallJumpGraceCounter > 0f)
        {
            wallJumpGraceCounter -= Time.fixedDeltaTime;
        }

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

    private void HandleFacingDirection()
    {
        float horizontalInput = inputReader.MoveInput.x;

        if (horizontalInput > 0.01f)
            facingDirection = 1;
        else if (horizontalInput < -0.01f)
            facingDirection = -1;

        if (visuals != null)
        {
            visuals.localScale = new Vector3(initialVisualScale.x * facingDirection, initialVisualScale.y, initialVisualScale.z);
        }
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

        if (groundCheck.IsGrounded || coyoteCounter > 0f)
        {
            Vector2 velocity = rb.linearVelocity;
            velocity.y = jumpForce;
            rb.linearVelocity = velocity;

            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
            wallJumpGraceCounter = 0f;
        }
        else if (wallJumpGraceCounter <= 0f && !groundCheck.IsGrounded && wallCheck.IsTouchingWall && (isWallClinging || rb.linearVelocity.y <= 0f))
        {
            Vector2 velocity = rb.linearVelocity;

            bool pressingAwayFromWall = inputReader.MoveInput.x * wallCheck.WallDirection < -0.1f;

            if (pressingAwayFromWall)
            {
                // Wall kick: jump away from the wall.
                velocity.x = -wallCheck.WallDirection * wallJumpForce.x;
                velocity.y = wallJumpForce.y;

                facingDirection = -wallCheck.WallDirection;
            }
            else
            {
                // Upward wall jump: climb alongside the wall.
                velocity.x = 0f;
                velocity.y = upwardWallJumpForce;

                facingDirection = wallCheck.WallDirection;
            }

            rb.linearVelocity = velocity;

            jumpBufferCounter = 0f;
            wallJumpGraceCounter = wallJumpGraceTime;
            wallJumpLockCounter = wallJumpLockTime;
        }
    }

    private void HandleHorizontalMovement(ref Vector2 velocity)
    {
        if (wallJumpLockCounter > 0f)
            return;

        float targetSpeed = inputReader.MoveInput.x * moveSpeed;

        float speedChange = Mathf.Abs(targetSpeed) > 0.01f ? acceleration : deceleration;

        velocity.x = Mathf.MoveTowards(velocity.x, targetSpeed, speedChange * Time.fixedDeltaTime);
    }

    private void HandleWallSlide(ref Vector2 velocity)
    {
        bool canInteractWithWall = !groundCheck.IsGrounded && wallCheck.IsTouchingWall && rb.linearVelocity.y <= 0f && wallJumpGraceCounter <= 0f;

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
        bool canCling =
            !groundCheck.IsGrounded &&
            wallCheck.IsTouchingWall &&
            velocity.y <= 0f &&
            wallJumpGraceCounter <= 0f &&
            wallClingCounter > 0f;

        isWallClinging = canCling;

        if (isWallClinging)
        {
            velocity.y = 0f;
            rb.gravityScale = 0f;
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
        bool isWallSliding = !groundCheck.IsGrounded && wallCheck.IsTouchingWall && velocity.y <= 0f && wallJumpGraceCounter <= 0f;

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
}
