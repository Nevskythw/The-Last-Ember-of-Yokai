using UnityEngine;

public class AkariIdleState : AkariState
{
    public AkariIdleState(AkariController akari, AkariStateMachine stateMachine) : base(akari, stateMachine)
    {

    }

    public override void Update()
    {
        UpdateMovementTransition();
    }

    public override void ApplyHorizontalMovement(ref Vector2 velocity)
    {
        akari.Movement.ApplyDefaultHorizontalMovement(ref velocity);
    }
}
