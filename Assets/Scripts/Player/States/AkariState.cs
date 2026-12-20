using UnityEngine;

public abstract class AkariState
{
    protected AkariController akari;
    protected AkariStateMachine stateMachine;

    protected AkariState(AkariController akari, AkariStateMachine stateMachine)
    {
        this.akari = akari;
        this.stateMachine = stateMachine;
    }

    public virtual void Enter() { }

    public virtual void Update() { }

    public virtual void FixedUpdate() { }

    public virtual void Exit() { }

    public virtual void ApplyHorizontalMovement(ref Vector2 velocity)
    {
        AkariMovement movement = akari.Movement;

        if (movement.IsCombatLocked)
        {
            velocity.x = 0f;
            return;
        }

        if (movement.IsHorizontalMovementLocked)
            return;

        velocity.x = movement.HorizontalInput * movement.MoveSpeed;
    }
}
