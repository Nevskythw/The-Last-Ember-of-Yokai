public class AkariFallState : AkariState
{
    public AkariFallState(AkariController akari, AkariStateMachine stateMachine) : base(akari, stateMachine)
    {

    }

    public override void Update()
    {
        switch (akari.Movement.CurrentState)
        {
            case AkariMovementState.Jump:
                stateMachine.ChangeState(akari.JumpState);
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
