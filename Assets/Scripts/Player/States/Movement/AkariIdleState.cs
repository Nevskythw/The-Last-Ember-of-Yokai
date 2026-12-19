public class AkariIdleState : AkariState
{
    public AkariIdleState(AkariController akari, AkariStateMachine stateMachine) : base(akari, stateMachine)
    {

    }

    public override void Update()
    {
        switch (akari.Movement.CurrentState)
        {
            case AkariMovementState.Run:
                stateMachine.ChangeState(akari.RunState);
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
