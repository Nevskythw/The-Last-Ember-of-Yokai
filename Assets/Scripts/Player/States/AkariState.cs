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
        if (akari.Movement.IsCombatLocked)
            velocity.x = 0f;
    }

    public virtual void ApplyVerticalMovement(ref Vector2 velocity)
    {
        akari.Rigidbody.gravityScale = akari.Movement.DefaultGravityScale;
    }
}
