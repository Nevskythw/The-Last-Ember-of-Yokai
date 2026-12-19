public class AkariJumpState : AkariState
{
    public AkariJumpState(AkariController akari, AkariStateMachine stateMachine) : base(akari, stateMachine)
    {

    }

    public override void Update()
    {
        switch (akari.Movement.CurrentState)
        {
            case AkariMovementState.Fall:
                stateMachine.ChangeState(akari.FallState);
                break;

            case AkariMovementState.Idle:
                stateMachine.ChangeState(akari.IdleState);
                break;

            case AkariMovementState.Run:
                stateMachine.ChangeState(akari.RunState);
                break;
        }
    }
}
