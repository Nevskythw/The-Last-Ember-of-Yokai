using UnityEngine;

public class AkariJumpController : MonoBehaviour
{
    [Header("Jump Timing")]
    [SerializeField] private float coyoteTime = 0.12f;
    [SerializeField] private float jumpBufferTime = 0.12f;

    [Header("Jump Execution")]
    [SerializeField] private float jumpForce = 23f;
    [SerializeField] private float jumpCutMultiplier = 0.5f;
    [SerializeField] private Vector2 wallJumpForce = new Vector2(16f, 16f);
    [SerializeField] private float upwardWallJumpForce = 12f;

    private AkariInputReader inputReader;

    private float coyoteCounter;
    private float jumpBufferCounter;

    private bool jumpReleased;

    public bool HasBufferedJump => jumpBufferCounter > 0f;
    public bool CanUseCoyoteTime => coyoteCounter > 0f;

    private void Awake()
    {
        inputReader = GetComponent<AkariInputReader>();
    }

    public void UpdateJumpInput()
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

    public bool ConsumeJumpReleased()
    {
        bool released = jumpReleased;
        jumpReleased = false;
        return released;
    }

    public void ClearCoyoteTime()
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
        if (!ConsumeJumpReleased())
            return;

        if (velocity.y > 0f)
        {
            velocity.y *= jumpCutMultiplier;
        }
    }

    public void PerformWallJump(ref Vector2 velocity, int wallDirection, bool verticalWallJump)
    {
        if (verticalWallJump)
        {
            velocity.x = 0f;
            velocity.y = upwardWallJumpForce;
        }
        else
        {
            velocity.x = -wallDirection * wallJumpForce.x;
            velocity.y = wallJumpForce.y;
        }

        ClearJumpBuffer();
        ClearCoyoteTime();
    }
}
