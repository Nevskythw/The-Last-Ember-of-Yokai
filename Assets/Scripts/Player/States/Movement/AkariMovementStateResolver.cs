using UnityEngine;

public class AkariMovementStateResolver
{
    public AkariMovementState Resolve(bool isDashing, bool verticalWallJumpLocked, bool wallJumpOrientationLocked, bool isGrounded, bool isTouchingWall, bool isWallClinging, bool combatLocked, float horizontalInput, Vector2 velocity)
    {
        if (isDashing)
            return AkariMovementState.SpiritStep;

        if (verticalWallJumpLocked)
            return AkariMovementState.VerticalWallJump;

        if (wallJumpOrientationLocked)
            return AkariMovementState.WallJump;

        if (isGrounded)
        {
            bool hasHorizontalInput = Mathf.Abs(horizontalInput) > 0.01f;
            bool hasHorizontalMomentum = Mathf.Abs(velocity.x) > 0.1f;

            return !combatLocked && (hasHorizontalInput || hasHorizontalMomentum) ? AkariMovementState.Run : AkariMovementState.Idle;
        }

        if (isTouchingWall && velocity.y <= 0f)
        {
            return isWallClinging ? AkariMovementState.WallCling : AkariMovementState.WallSlide;
        }

        return velocity.y > 0f ? AkariMovementState.Jump : AkariMovementState.Fall;
    }
}
