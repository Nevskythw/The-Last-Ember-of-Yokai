public class AkariIdleState : AkariState
{
    public AkariIdleState(AkariController akari, AkariStateMachine stateMachine) : base(akari, stateMachine)
    {

    }

    public override void Update()
    {
        if (akari.Movement.CurrentState == AkariMovementState.Run)
        {
            stateMachine.ChangeState(akari.RunState);
        }
    }
}
