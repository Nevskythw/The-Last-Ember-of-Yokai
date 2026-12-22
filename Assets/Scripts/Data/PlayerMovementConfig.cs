using UnityEngine;

[CreateAssetMenu(fileName = "PlayerMovementConfig", menuName = "Player/Movement Config")]
public class PlayerMovementConfig : ScriptableObject
{
    [Header("Input")]
    public float inputDeadzone = .2f;

    [Header("Ground Movement")]
    public float runSpeed = 10f;
    public float groundAcceleration = 90f;
    public float groundDeceleration = 110f;

    [Header("Air")]
    public float gravityScale = 5f;
    public float fallGravityMultiplier = 1.3f;
    public float maxFallSpeed = 30f;
    public float airAcceleration = 70f;
    public float airDeceleration = 50f;

    [Header("Jump")]
    public float jumpHeight = 7f;
    public float jumpCutFactor = .4f;
    public float coyoteTime = .1f;

    [Header("Sprint")]
    public float sprintSpeed = 16f;
    public float sprintAcceleration = 70f;

    [Header("Landing")]
    public float hardLandDistance = 12f;
    public float hardLandTime = .3f;

    [Header("Wall")]
    public float wallSlideSpeed = 5f;
    public float wallSlideFastSpeed = 14f;
    public float wallClimbSpeed = 7f;
    public float wallJumpSpeedX = 12f;
    public float wallJumpSpeedY = 22f;
    public float wallJumpLocktime = .15f;
    public float ledgeHopSpeedX = 9f;
    public float ledgeHopSpeedY = 8f;

    [Header("Double jump")]
    public float doubleJumpHeight = 5f;

    [Header("Glide")]
    public float glideFallSpeed = 4f;
    public float glideBrake = 80f;
    public float glideSpeed = 9f;

    [Header("Air dash")]
    public float airDashSpeed = 30f;
    public float airDashTime = .2f;
    public float airDashEndSpeed = 10f;

    [Header("Turning and stopping")]
    public float turnMinSpeed = 3f;
    public float idleTurnTime = .08f;
    public float runTurnTime = .12f;
    public float sprintTurnTime = .2f;
    public float pivotAcceleration = 150f;
    public float sprintStopTime = .2f;
    public float sprintStopDeceleration = 50f;

    [Header("Hurt and death")]
    public float hurtTime = .35f;
    public float knockbackX = 8f;
    public float knockbackY = 10f;
    public float hurtDeceleration = 30f;
    public float respawnDelay = 2f;

    [Header("Swimming")]
    public float swimSpeed = 8f;
    public float swimFastSpeed = 14f;
    public float swimAcceleration = 50f;
    public float swimSinkSpeed = 1.5f;
    public float swimBodyOffset = 1.6725f;

    public float JumpVelocity => Mathf.Sqrt(2f * Mathf.Abs(Physics2D.gravity.y) * gravityScale * jumpHeight);
    public float DoubleJumpVelocity => Mathf.Sqrt(2f * Mathf.Abs(Physics2D.gravity.y) * gravityScale * doubleJumpHeight);
}
