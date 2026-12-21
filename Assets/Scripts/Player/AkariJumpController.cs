using UnityEngine;

public class AkariJumpController : MonoBehaviour
{
    [Header("Jump Timing")]
    [SerializeField] private float coyoteTime = 0.12f;
    [SerializeField] private float jumpBufferTime = 0.12f;
    [SerializeField] private float wallJumpMovementLockTime = 0.15f;
    [SerializeField] private float wallJumpReentryBufferTime = 0.4f;
    [SerializeField] private float verticalWallJumpReentryBufferTime = 0.8f;
    private float wallJumpReentryBufferCounter;
    private float wallJumpMovementLockCounter;

    [Header("Jump Execution")]
    [SerializeField] private float jumpForce = 23f;
    [SerializeField] private float jumpCutMultiplier = 0.5f;
    [SerializeField] private Vector2 wallJumpForce = new Vector2(16f, 16f);
    [SerializeField] private float upwardWallJumpForce = 12f;

    private AkariInputReader inputReader;

    private float coyoteCounter;
    private float jumpBufferCounter;

    private bool jumpReleased;

    private bool wallJumpOrientationLocked;
    private bool wallJumpAnimatorEntered;
    private int wallJumpAnimatorEntryDeadlineFrame;
    private float wallJumpLockedScaleX;
    private bool wallJumpCutLocked;

    private bool verticalWallJumpLocked;
    private int verticalWallJumpDirection;

    private const int WallJumpAnimatorEntryGraceFrames = 2;

    public bool IsWallJumpOrientationLocked => wallJumpOrientationLocked;
    public float WallJumpLockedScaleX => wallJumpLockedScaleX;
    public bool HasBufferedJump => jumpBufferCounter > 0f;
    public bool CanUseCoyoteTime => coyoteCounter > 0f;
    public bool IsVerticalWallJumpLocked => verticalWallJumpLocked;
    public int VerticalWallJumpDirection => verticalWallJumpDirection;
    public bool IsWallJumpMovementLocked => wallJumpMovementLockCounter > 0f;
    public bool IsWallJumpReentryBlocked => wallJumpReentryBufferCounter > 0f;

    private void Awake()
    {
        inputReader = GetComponent<AkariInputReader>();
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        UpdateJumpInput();
        UpdateWallJumpMovementLock(Time.deltaTime);
        UpdateWallJumpReentryBuffer(Time.deltaTime);
    }

    private void OnDisable()
    {
        // Clear temporary jump input.
        coyoteCounter = 0f;
        jumpBufferCounter = 0f;
        jumpReleased = false;

        // Clear normal wall-jump locks.
        wallJumpMovementLockCounter = 0f;
        ReleaseWallJumpOrientationLock();

        // Clear vertical wall-jump lock.
        verticalWallJumpLocked = false;
        verticalWallJumpDirection = 0;

        wallJumpReentryBufferCounter = 0f;

        wallJumpCutLocked = false;
    }

    private void UpdateWallJumpReentryBuffer(float deltaTime)
    {
        if (wallJumpReentryBufferCounter > 0f)
            wallJumpReentryBufferCounter -= deltaTime;
    }

    private void UpdateJumpInput()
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
            jumpReleased = true;
        }
    }

    public void UpdateCoyoteTime(bool isGrounded)
    {
        if (isGrounded)
        {
            coyoteCounter = coyoteTime;
        }
        else
        {
            coyoteCounter -= Time.fixedDeltaTime;
        }
    }

    public void ClearJumpBuffer()
    {
        jumpBufferCounter = 0f;
    }

    private bool ConsumeJumpReleased()
    {
        bool released = jumpReleased;
        jumpReleased = false;
        return released;
    }

    private void ClearCoyoteTime()
    {
        coyoteCounter = 0f;
    }

    public bool TryPerformNormalJump(ref Vector2 velocity, bool isGrounded)
    {
        if (!HasBufferedJump)
            return false;

        if (!isGrounded && !CanUseCoyoteTime)
            return false;

        velocity.y = jumpForce;

        ClearJumpBuffer();
        ClearCoyoteTime();

        return true;
    }

    public void ApplyJumpCut(ref Vector2 velocity)
    {
        if (wallJumpCutLocked)
        {
            jumpReleased = false;

            if (velocity.y <= 0f)
                wallJumpCutLocked = false;

            return;
        }

        if (!ConsumeJumpReleased())
            return;

        if (velocity.y > 0f)
        {
            velocity.y *= jumpCutMultiplier;
        }
    }

    public void PerformWallJump(ref Vector2 velocity, int wallDirection, bool verticalWallJump, float initialVisualScaleX)
    {
        wallJumpReentryBufferCounter = verticalWallJump ? verticalWallJumpReentryBufferTime : wallJumpReentryBufferTime;
        wallJumpCutLocked = true;
        jumpReleased = false;

        if (verticalWallJump)
        {
            velocity.x = 0f;
            velocity.y = upwardWallJumpForce;

            StartVerticalWallJump(wallDirection);
        }
        else
        {
            velocity.x = -wallDirection * wallJumpForce.x;
            velocity.y = wallJumpForce.y;

            StartWallJumpOrientationLock(wallDirection, initialVisualScaleX);
        }

        StartWallJumpMovementLock();

        ClearJumpBuffer();
        ClearCoyoteTime();
    }

    private void StartWallJumpOrientationLock(int wallDirection, float initialVisualScaleX)
    {
        wallJumpAnimatorEntered = false;
        wallJumpAnimatorEntryDeadlineFrame = Time.frameCount + WallJumpAnimatorEntryGraceFrames;

        wallJumpLockedScaleX = initialVisualScaleX * wallDirection;
        wallJumpOrientationLocked = true;
    }

    public void UpdateWallJumpOrientationLock(Animator animator)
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
        bool nextStateIsWallJump = isTransitioning &&
            animator.GetNextAnimatorStateInfo(0).IsName("Base Layer.WallJump");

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

        if (!wallJumpAnimatorEntered &&
            !isTransitioning &&
            Time.frameCount > wallJumpAnimatorEntryDeadlineFrame)
        {
            ReleaseWallJumpOrientationLock();
        }
    }

    private void ReleaseWallJumpOrientationLock()
    {
        wallJumpOrientationLocked = false;
        wallJumpAnimatorEntered = false;
    }

    private void StartVerticalWallJump(int wallDirection)
    {
        verticalWallJumpDirection = wallDirection;
        verticalWallJumpLocked = true;
    }

    public void UpdateVerticalWallJumpLock(float verticalVelocity)
    {
        if (verticalWallJumpLocked && verticalVelocity <= 0f)
        {
            verticalWallJumpLocked = false;
        }
    }

    private void StartWallJumpMovementLock()
    {
        wallJumpMovementLockCounter = wallJumpMovementLockTime;
    }

    private void UpdateWallJumpMovementLock(float deltaTime)
    {
        if (wallJumpMovementLockCounter > 0f)
        {
            wallJumpMovementLockCounter -= deltaTime;
        }
    }
}
