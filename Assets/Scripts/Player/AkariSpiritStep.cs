using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class AkariSpiritStep : MonoBehaviour
{
    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 18f;
    [SerializeField] private float dashDuration = 0.16f;
    [SerializeField] private float reformationDuration = 0.12f;

    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private AkariInputReader inputReader;
    [SerializeField] private AkariGroundCheck groundCheck;
    [SerializeField] private AkariMovement movement;
    [SerializeField] private Transform visuals;
    [SerializeField] private ParticleSystem dashEffect;

    private float defaultGravityScale;

    private bool hasUsedAirDash;
    private bool isDashing;
    private bool isRecovering;

    private Coroutine dashCoroutine;

    public bool IsDashing => isDashing;
    public bool IsRecovering => isRecovering;

    // Future damage systems can check this property.
    public bool IsInvulnerable => isDashing;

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
        if (isDashing || isRecovering)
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

        dashCoroutine = StartCoroutine(DashRoutine(direction));
    }

    private Vector2 GetDashDirection()
    {
        Vector2 input = inputReader.MoveInput;

        // No directional input: dash in the facing direction.
        if (input.sqrMagnitude < 0.01f)
        {
            return new Vector2(
                movement.FacingDirection,
                0f
            );
        }

        // Snap the input to one of eight directions.
        float angle = Mathf.Atan2(input.y, input.x);

        float snappedAngle =
            Mathf.Round(angle / (Mathf.PI / 4f)) *
            (Mathf.PI / 4f);

        return new Vector2(
            Mathf.Cos(snappedAngle),
            Mathf.Sin(snappedAngle)
        ).normalized;
    }

    private IEnumerator DashRoutine(Vector2 direction)
    {
        isDashing = true;

        // Remove gravity during the dash.
        rb.gravityScale = 0f;

        // Akari disappears while travelling.
        if (visuals != null)
            visuals.gameObject.SetActive(false);

        if (dashEffect != null)
            dashEffect.Play();

        float elapsed = 0f;

        while (elapsed < dashDuration)
        {
            rb.linearVelocity = direction * dashSpeed;

            elapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        // End the dash.
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = defaultGravityScale;

        if (dashEffect != null)
        {
            dashEffect.Stop(
                true,
                ParticleSystemStopBehavior.StopEmitting
            );
        }

        // Akari reforms. She is vulnerable from this point onward.
        if (visuals != null)
            visuals.gameObject.SetActive(true);

        isDashing = false;
        isRecovering = true;

        yield return new WaitForSeconds(reformationDuration);

        isRecovering = false;
        dashCoroutine = null;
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
        }

        if (visuals != null)
            visuals.gameObject.SetActive(true);

        if (dashEffect != null)
        {
            dashEffect.Stop(
                true,
                ParticleSystemStopBehavior.StopEmitting
            );
        }

        isDashing = false;
        isRecovering = false;
    }
}
