using UnityEngine;

public class AkariAnimationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private AkariGroundCheck groundCheck;
    [SerializeField] private AkariWallCheck wallCheck;
    [SerializeField] private Animator animator;
    [SerializeField] private AkariSpiritStep spiritStep;

    public Animator Animator => animator;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (groundCheck == null)
            groundCheck = GetComponent<AkariGroundCheck>();

        if (wallCheck == null)
            wallCheck = GetComponent<AkariWallCheck>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (spiritStep == null)
            spiritStep = GetComponent<AkariSpiritStep>();
    }

    public void UpdateAnimationParameters()
    {
        if (animator == null)
            return;

        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        animator.SetBool("IsGrounded", groundCheck.IsGrounded);
        animator.SetFloat("VerticalSpeed", rb.linearVelocity.y);

        bool isWallSliding = !groundCheck.IsGrounded && wallCheck.IsTouchingWall && rb.linearVelocity.y <= 0f;

        animator.SetBool("IsWallSliding", isWallSliding);

        if (spiritStep != null)
        {
            animator.SetBool("IsSpiritStepping", spiritStep.IsHorizontalSpiritStepping);
            animator.SetBool("IsSpiritStepReforming", spiritStep.IsHorizontalSpiritStepReforming);
        }
    }

    public void SetAttacking(bool attacking)
    {
        if (animator == null)
            return;

        animator.SetBool("IsAttacking", attacking);
    }
}
