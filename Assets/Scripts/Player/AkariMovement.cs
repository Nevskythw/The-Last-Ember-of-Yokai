
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class AkariMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 7.5f;
    [SerializeField] private float jumpForce = 12f;

    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private AkariInputReader inputReader;
    [SerializeField] private AkariGroundCheck groundCheck;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (inputReader == null)
            inputReader = GetComponent<AkariInputReader>();
    }

    private void FixedUpdate()
    {
        groundCheck.CheckGrounded();

        Vector2 velocity = rb.linearVelocity;

        velocity.x = inputReader.MoveInput.x * moveSpeed;

        if (inputReader.ConsumeJumpPressed() && groundCheck.IsGrounded)
        {
            velocity.y = jumpForce;
        }

        rb.linearVelocity = velocity;
    }
}
