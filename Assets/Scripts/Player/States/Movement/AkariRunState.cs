public class AkariRunState : AkariState
{
    public AkariRunState(AkariController akari, AkariStateMachine stateMachine) : base(akari, stateMachine)
    {

    }

    public override void Update()
    {
        if (akari.Movement.CurrentState == AkariMovementState.Idle)
        {
            stateMachine.ChangeState(akari.IdleState);
        }
    }
}
