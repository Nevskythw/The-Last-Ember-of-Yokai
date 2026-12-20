public class AkariSpiritStepState : AkariState
{
    public AkariSpiritStepState(AkariController akari, AkariStateMachine stateMachine) : base(akari, stateMachine)
    {

    }

    public override void Update()
    {
        UpdateMovementTransition();
    }
}
