using UnityEngine;

public abstract class AkariMovementStateBase : AkariState
{
    protected AkariMovementStateBase(AkariController akari, AkariStateMachine stateMachine) : base(akari, stateMachine)
    {

    }

    public override void ApplyHorizontalMovement(ref Vector2 velocity)
    {
        base.ApplyHorizontalMovement(ref velocity);

        AkariMovement movement = akari.Movement;

        if (movement.IsCombatLocked)
            return;

        if (movement.IsHorizontalMovementLocked)
            return;

        float horizontalInput = movement.HorizontalInput;

        // Prevent reversing direction while the wall-jump animation locks facing.
        if (movement.IsWallJumpOrientationLocked &&
            horizontalInput * movement.FacingDirection < -0.01f)
        {
            return;
        }

        velocity.x = horizontalInput * movement.MoveSpeed;
    }
}