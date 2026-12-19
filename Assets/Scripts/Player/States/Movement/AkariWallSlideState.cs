public class AkariWallSlideState : AkariState
{
    public AkariWallSlideState(AkariController akari, AkariStateMachine stateMachine)
        : base(akari, stateMachine)
    {
    }

    public override void Update()
    {
        UpdateMovementTransition();
    }
}
