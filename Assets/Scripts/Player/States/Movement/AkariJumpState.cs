using UnityEngine;

public class AkariJumpState : AkariMovementStateBase
{
    public AkariJumpState(AkariController akari, AkariStateMachine stateMachine) : base(akari, stateMachine)
    {

    }

    public bool TryStartJump(ref Vector2 velocity, bool isGrounded)
    {
        return akari.JumpController.TryPerformNormalJump(ref velocity, isGrounded);
    }
}
