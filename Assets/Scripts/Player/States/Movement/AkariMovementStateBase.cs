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

        velocity.x = movement.HorizontalInput * movement.MoveSpeed;
    }
}