using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class AkariMovement : MonoBehaviour
{
    [Header("Horizontal Movement")]
    [SerializeField] private float moveSpeed = 7.5f;
    [SerializeField] private float acceleration = 60f;
    [SerializeField] private float deceleration = 80f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float jumpCutMultiplier = 0.5f;
    [SerializeField] private float coyoteTime = 0.12f;
    [SerializeField] private float jumpBufferTime = 0.12f;

    [Header("Wall Movement")]
    [SerializeField] private float wallSlideSpeed = 2.5f;
    [SerializeField] private Vector2 wallJumpForce = new Vector2(10f, 12f);
    [SerializeField] private float wallJumpLockTime = 0.15f;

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
        defaultGravityScale = rb.gravityScale;

        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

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

        if (spiritStep != null && spiritStep.IsDashing)
            return;

        UpdateCoyoteTime();
        HandleJump();

        Vector2 velocity = rb.linearVelocity;

        HandleHorizontalMovement(ref velocity);
        HandleWallSlide(ref velocity);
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
            visuals.localScale = new Vector3(
                initialVisualScale.x * facingDirection,
                initialVisualScale.y,
                initialVisualScale.z
            );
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
        }
        else if (!groundCheck.IsGrounded && wallCheck.IsTouchingWall)
        {
            Vector2 velocity = rb.linearVelocity;

            velocity.x = -facingDirection * wallJumpForce.x;
            velocity.y = wallJumpForce.y;

            rb.linearVelocity = velocity;

            facingDirection *= -1;
            jumpBufferCounter = 0f;
            wallJumpLockCounter = wallJumpLockTime;
        }
    }

    private void HandleHorizontalMovement(ref Vector2 velocity)
    {
        if (wallJumpLockCounter > 0f)
            return;

        float targetSpeed = inputReader.MoveInput.x * moveSpeed;

        float speedChange = Mathf.Abs(targetSpeed) > 0.01f
            ? acceleration
            : deceleration;

        velocity.x = Mathf.MoveTowards(
            velocity.x,
            targetSpeed,
            speedChange * Time.fixedDeltaTime
        );
    }

    private void HandleWallSlide(ref Vector2 velocity)
    {
        bool pressingTowardWall =
            inputReader.MoveInput.x * facingDirection > 0.1f;

        bool canInteractWithWall =
            !groundCheck.IsGrounded &&
            wallCheck.IsTouchingWall &&
            rb.linearVelocity.y <= 0f;

        if (!canInteractWithWall)
        {
            rb.gravityScale = defaultGravityScale;
            return;
        }

        if (pressingTowardWall)
        {
            // Completely disable gravity while clinging.
            rb.gravityScale = 0f;
            velocity.y = 0f;
        }
        else
        {
            // Restore gravity while sliding.
            rb.gravityScale = defaultGravityScale;

            velocity.y = Mathf.Max(
                velocity.y,
                -wallSlideSpeed
            );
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
}
