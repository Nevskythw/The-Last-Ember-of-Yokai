using UnityEngine;

public class AkariWallSlideState : AkariMovementStateBase
{
    public AkariWallSlideState(AkariController akari, AkariStateMachine stateMachine) : base(akari, stateMachine)
    {

    }

    public override void ApplyVerticalMovement(ref Vector2 velocity)
    {
        base.ApplyVerticalMovement(ref velocity);

        bool canInteractWithWall = !akari.GroundCheck.IsGrounded && akari.WallCheck.IsTouchingWall && akari.Rigidbody.linearVelocity.y <= 0f;

        if (!canInteractWithWall)
            return;

        velocity.y = Mathf.Max(velocity.y, -akari.Movement.WallSlideSpeed);
    }
}
