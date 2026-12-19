public class AkariVerticalWallJumpState : AkariState
{
    public AkariVerticalWallJumpState(AkariController akari, AkariStateMachine stateMachine)
        : base(akari, stateMachine)
    {
    }

    public override void Update()
    {
        UpdateMovementTransition();
    }
}
