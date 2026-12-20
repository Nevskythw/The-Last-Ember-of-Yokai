public abstract class AkariCombatState : AkariState
{
    protected AkariCombatState(AkariController akari, AkariStateMachine stateMachine)
        : base(akari, stateMachine)
    {
    }

    public override void Update()
    {
        if (akari.CombatController.IsAttacking)
        {
            UpdateCombatTransition();
        }
        else
        {
            UpdateMovementTransition();
        }
    }
}
