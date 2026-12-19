public class AkariRunState : AkariState
{
    public AkariRunState(AkariController akari, AkariStateMachine stateMachine) : base(akari, stateMachine)
    {

    }

    public override void Update()
    {
        UpdateMovementTransition();
    }
}
