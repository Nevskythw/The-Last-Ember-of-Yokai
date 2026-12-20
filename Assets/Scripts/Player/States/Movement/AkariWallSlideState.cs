using UnityEngine;

public class AkariWallSlideState : AkariMovementStateBase
{
    public AkariWallSlideState(AkariController akari, AkariStateMachine stateMachine) : base(akari, stateMachine)
    {

    }

    public override void ApplyVerticalMovement(ref Vector2 velocity)
    {
        base.ApplyVerticalMovement(ref velocity);

        bool canInteractWithWall = !akari.GroundCheck.IsGrounded && akari.WallCheck.IsTouchingWall && velocity.y <= 0f;

        if (!canInteractWithWall)
            return;

        velocity.y = Mathf.Max(velocity.y, -akari.Movement.WallSlideSpeed);
    }

    public bool TryApplyVerticalMovement(ref Vector2 velocity)
    {
        bool canSlide = !akari.GroundCheck.IsGrounded && akari.WallCheck.IsTouchingWall && velocity.y <= 0f;

        if (!canSlide)
            return false;

        ApplyVerticalMovement(ref velocity);
        return true;
    }
}
