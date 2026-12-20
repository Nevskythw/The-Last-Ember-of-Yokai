using UnityEngine;

public class AkariJumpState : AkariMovementStateBase
{
    public AkariJumpState(AkariController akari, AkariStateMachine stateMachine) : base(akari, stateMachine) { }

    public bool TryHandleJump(ref Vector2 velocity)
    {
        if (!akari.JumpController.HasBufferedJump)
            return false;

        bool isGrounded = akari.GroundCheck.IsGrounded;
        bool isTouchingWall = akari.WallCheck.IsTouchingWall;

        // While airborne against a wall, never fall back to a normal jump.
        if (!isGrounded && isTouchingWall)
        {
            if (velocity.y > 0f || akari.JumpController.IsWallJumpReentryBlocked)
                return false;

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

        return akari.JumpController.TryPerformNormalJump(ref velocity, isGrounded);
    }
}
