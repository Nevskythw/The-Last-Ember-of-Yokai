public class AkariFallState : AkariState
{
    public AkariFallState(AkariController akari, AkariStateMachine stateMachine) : base(akari, stateMachine)
    {

    }

    public override void Update()
    {
        UpdateMovementTransition();
    }
}
