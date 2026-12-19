public class AkariRunState : AkariState
{
    public AkariRunState(AkariController akari, AkariStateMachine stateMachine) : base(akari, stateMachine)
    {

    }

    public override void Update()
    {
        switch (akari.Movement.CurrentState)
        {
            case AkariMovementState.Idle:
                stateMachine.ChangeState(akari.IdleState);
                break;

            case AkariMovementState.Jump:
                stateMachine.ChangeState(akari.JumpState);
                break;

            case AkariMovementState.Fall:
                stateMachine.ChangeState(akari.FallState);
                break;
        }
    }
}
