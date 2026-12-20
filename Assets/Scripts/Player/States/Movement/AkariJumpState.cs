using UnityEngine;

public class AkariJumpState : AkariMovementStateBase
{
    public AkariJumpState(AkariController akari, AkariStateMachine stateMachine) : base(akari, stateMachine) { }

    public bool TryHandleJump(ref Vector2 velocity)
    {
        if (!akari.JumpController.HasBufferedJump)
            return false;

        // Wall jump takes priority over normal jump.
        if (!akari.GroundCheck.IsGrounded && akari.WallCheck.IsTouchingWall && velocity.y <= 0f && !akari.JumpController.IsWallJumpReentryBlocked)
        {
            bool verticalWallJump = akari.WallClingState.IsClinging && akari.InputReader.MoveInput.y > 0.1f;

            if (verticalWallJump)
            {
                akari.VerticalWallJumpState.StartVerticalWallJump(ref velocity, akari.WallCheck.WallDirection);
            }
            else
            {
                akari.WallJumpState.StartWallJump(ref velocity, akari.WallCheck.WallDirection, akari.FacingController.InitialVisualScaleX);
            }

            return true;
        }

        return akari.JumpController.TryPerformNormalJump(ref velocity, akari.GroundCheck.IsGrounded);
    }
}
