public class AkariWallClingState : AkariState
{
    public AkariWallClingState(AkariController akari, AkariStateMachine stateMachine)
        : base(akari, stateMachine)
    {
    }

    public override void Update()
    {
        UpdateMovementTransition();
    }
}
