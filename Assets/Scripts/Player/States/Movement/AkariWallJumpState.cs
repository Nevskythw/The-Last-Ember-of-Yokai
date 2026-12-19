public class AkariWallJumpState : AkariState
{
    public AkariWallJumpState(AkariController akari, AkariStateMachine stateMachine)
        : base(akari, stateMachine)
    {
    }

    public override void Update()
    {
        UpdateMovementTransition();
    }
}
