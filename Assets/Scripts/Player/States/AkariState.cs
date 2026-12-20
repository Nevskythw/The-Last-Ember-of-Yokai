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

    protected void UpdateMovementTransition()
    {
        switch (akari.Movement.CurrentState)
        {
            case AkariMovementState.Idle:
                stateMachine.ChangeState(akari.IdleState);
                break;

            case AkariMovementState.Run:
                stateMachine.ChangeState(akari.RunState);
                break;

            case AkariMovementState.Jump:
                stateMachine.ChangeState(akari.JumpState);
                break;

            case AkariMovementState.Fall:
                stateMachine.ChangeState(akari.FallState);
                break;

            case AkariMovementState.WallSlide:
                stateMachine.ChangeState(akari.WallSlideState);
                break;

            case AkariMovementState.WallCling:
                stateMachine.ChangeState(akari.WallClingState);
                break;

            case AkariMovementState.WallJump:
                stateMachine.ChangeState(akari.WallJumpState);
                break;

            case AkariMovementState.VerticalWallJump:
                stateMachine.ChangeState(akari.VerticalWallJumpState);
                break;

            case AkariMovementState.SpiritStep:
                stateMachine.ChangeState(akari.SpiritStepState);
                break;
        }
    }
}
