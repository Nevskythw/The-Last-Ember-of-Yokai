using UnityEngine;

public class AkariWallClingState : AkariMovementStateBase
{
    public bool IsClinging { get; private set; }

    public AkariWallClingState(AkariController akari, AkariStateMachine stateMachine) : base(akari, stateMachine)
    {

    }

    public bool ApplyWallClingMovement(ref Vector2 velocity)
    {
        bool canDescendAlongWall = !akari.GroundCheck.IsGrounded && akari.WallCheck.IsTouchingWall && velocity.y <= 0f;

        IsClinging = canDescendAlongWall && akari.InputReader.WallClingHeld;

        bool useClingSpeed = canDescendAlongWall && IsClinging && !akari.Movement.IsVerticalWallJumpLocked && !akari.Movement.IsWallJumpOrientationLocked;

        if (useClingSpeed)
        {
            akari.Rigidbody.gravityScale = akari.Movement.DefaultGravityScale;
            velocity.y = Mathf.Max(velocity.y, -akari.Movement.WallSlideSpeed * 0.5f);
        }

        return akari.Movement.CurrentState == AkariMovementState.WallCling && useClingSpeed;
    }
}