using UnityEngine;

public class AkariFallState : AkariState
{
    public AkariFallState(AkariController akari, AkariStateMachine stateMachine) : base(akari, stateMachine)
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
