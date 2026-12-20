using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class AkariMovement : MonoBehaviour
{
    // ==================================================
    // CONFIGURATION
    // ==================================================

    [Header("Horizontal Movement")]
    [SerializeField] private float moveSpeed = 10f;

    [Header("Jump")]
    [SerializeField] private float fallGravityMultiplier = 1.67f;
    [SerializeField] private float maxFallSpeed = 25f;

    [Header("Wall Movement")]
    [SerializeField] private float wallSlideSpeed = 2.5f;

    [Header("Collider")]
    [SerializeField] private CapsuleCollider2D capsuleCollider;


    // ==================================================
    // COMPONENT REFERENCES
    // ==================================================

    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private AkariInputReader inputReader;
    [SerializeField] private AkariGroundCheck groundCheck;
    [SerializeField] private AkariWallCheck wallCheck;
    [SerializeField] private AkariSpiritStep spiritStep;
    [SerializeField] private AkariJumpController jumpController;
    [SerializeField] private AkariFacingController facingController;
    [SerializeField] private AkariAnimationController animationController;

    private AkariController akariController;


    // ==================================================
    // RUNTIME STATE
    // ==================================================

    private AkariMovementState currentState = AkariMovementState.Idle;
    private AkariMovementStateResolver stateResolver;

    private bool combatLocked;
    private bool movementFrozen;

    private float defaultGravityScale;

    private Vector3 initialGroundCheckLocalPosition;


    // ==================================================
    // PUBLIC PROPERTIES
    // ==================================================

    public AkariMovementState CurrentState => currentState;

    public int FacingDirection => facingController.FacingDirection;
    public bool IsGrounded => groundCheck != null && groundCheck.IsGrounded;
    public bool IsCombatLocked => combatLocked;

    public bool IsHorizontalMovementLocked =>
        jumpController.IsWallJumpMovementLocked ||
        jumpController.IsVerticalWallJumpLocked;

    public bool IsWallJumpOrientationLocked =>
        jumpController.IsWallJumpOrientationLocked;

    public bool IsVerticalWallJumpLocked =>
        jumpController.IsVerticalWallJumpLocked;

    public float MoveSpeed => moveSpeed;
    public float HorizontalInput => inputReader != null ? inputReader.MoveInput.x : 0f;
    public float WallSlideSpeed => wallSlideSpeed;
    public float DefaultGravityScale => defaultGravityScale;
    public float FallGravityMultiplier => fallGravityMultiplier;
    public float MaxFallSpeed => maxFallSpeed;


    // ==================================================
    // INITIALIZATION
    // ==================================================

    private void Awake()
    {
        stateResolver = new AkariMovementStateResolver();

        InitializeComponents();

        defaultGravityScale = rb.gravityScale;
    }

    private void InitializeComponents()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (capsuleCollider == null)
            capsuleCollider = GetComponent<CapsuleCollider2D>();

        if (facingController == null)
            facingController = GetComponent<AkariFacingController>();

        facingController.InitializeCollider(capsuleCollider);

        if (akariController == null)
            akariController = GetComponent<AkariController>();

        if (inputReader == null)
            inputReader = GetComponent<AkariInputReader>();

        if (spiritStep == null)
            spiritStep = GetComponent<AkariSpiritStep>();

        if (jumpController == null)
            jumpController = GetComponent<AkariJumpController>();

        if (animationController == null)
            animationController = GetComponent<AkariAnimationController>();

        initialGroundCheckLocalPosition = groundCheck.transform.localPosition;
    }


    // ==================================================
    // UPDATE
    // ==================================================

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        UpdateWallJumpOrientation();
        UpdateFacing();
        UpdateAnimation();
    }

    private void UpdateWallJumpOrientation()
    {
        jumpController.UpdateWallJumpOrientationLock(animationController.Animator);
    }

    private void UpdateFacing()
    {
        facingController.UpdateFacingDirection();

        if (facingController.UpdateColliderOffset())
            groundCheck.SkipNextGroundCheck();

        float direction = facingController.VisualDirection;

        groundCheck.transform.localPosition = new Vector3(Mathf.Abs(initialGroundCheckLocalPosition.x) * direction, initialGroundCheckLocalPosition.y, initialGroundCheckLocalPosition.z);
    }

    private void UpdateAnimation()
    {
        animationController.UpdateAnimationParameters();
    }


    // ==================================================
    // PHYSICS UPDATE
    // ==================================================

    private void FixedUpdate()
    {
        UpdateEnvironmentChecks();

        if (movementFrozen)
        {
            HandleFrozenMovement();
            return;
        }

        if (HandleDashMovement())
            return;

        UpdateJumpInput();

        Vector2 velocity = rb.linearVelocity;

        ApplyStateMovement(ref velocity);

        ApplyJumpMovement(ref velocity);

        UpdateMovementState(velocity);

        rb.linearVelocity = velocity;
    }

    private void UpdateEnvironmentChecks()
    {
        groundCheck.CheckGrounded();

        int visualDirection = facingController.VisualDirection;
        wallCheck.CheckWall(visualDirection);
    }

    private void HandleFrozenMovement()
    {
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;

        UpdateMovementState(Vector2.zero);
    }

    private bool HandleDashMovement()
    {
        if (spiritStep == null || !spiritStep.IsDashing)
            return false;

        UpdateMovementState(rb.linearVelocity);
        return true;
    }


    // ==================================================
    // JUMP HANDLING
    // ==================================================

    private void UpdateJumpInput()
    {
        jumpController.UpdateCoyoteTime(groundCheck.IsGrounded);

        if (combatLocked)
            jumpController.ClearJumpBuffer();
        else
            HandleJump();
    }

    private void HandleJump()
    {
        Vector2 velocity = rb.linearVelocity;

        if (akariController.JumpState.TryHandleJump(ref velocity))
            rb.linearVelocity = velocity;
    }

    private void ApplyJumpMovement(ref Vector2 velocity)
    {
        jumpController.ApplyJumpCut(ref velocity);
        jumpController.UpdateVerticalWallJumpLock(velocity.y);
    }


    // ==================================================
    // STATE-BASED MOVEMENT
    // ==================================================

    private void ApplyStateMovement(ref Vector2 velocity)
    {
        if (akariController != null &&
            akariController.StateMachine != null &&
            akariController.StateMachine.CurrentState != null)
        {
            akariController.StateMachine.CurrentState.ApplyHorizontalMovement(ref velocity);
        }

        bool useWallClingPath =
            akariController.WallClingState.ApplyWallClingMovement(ref velocity);

        if (useWallClingPath || akariController == null)
            return;

        bool verticalMovementHandled =
            akariController.WallSlideState.TryApplyVerticalMovement(ref velocity);

        if (!verticalMovementHandled)
        {
            verticalMovementHandled =
                akariController.FallState.TryApplyVerticalMovement(ref velocity);
        }

        if (!verticalMovementHandled &&
            akariController.StateMachine.CurrentState != null)
        {
            akariController.StateMachine.CurrentState.ApplyVerticalMovement(ref velocity);
        }
    }


    // ==================================================
    // COMBAT MOVEMENT
    // ==================================================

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


    // ==================================================
    // MOVEMENT STATE
    // ==================================================

    private void UpdateMovementState(Vector2 velocity)
    {
        currentState = stateResolver.Resolve(
            spiritStep != null && spiritStep.IsDashing,
            jumpController.IsVerticalWallJumpLocked,
            jumpController.IsWallJumpOrientationLocked,
            groundCheck.IsGrounded,
            wallCheck.IsTouchingWall,
            akariController.WallClingState.IsClinging,
            combatLocked,
            inputReader.MoveInput.x,
            velocity
        );
    }
}
