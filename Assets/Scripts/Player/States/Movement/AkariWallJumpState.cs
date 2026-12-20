using UnityEngine;

public class AkariWallJumpState : AkariMovementStateBase
{
    public AkariWallJumpState(AkariController akari, AkariStateMachine stateMachine) : base(akari, stateMachine)
    {

    }

    public bool TryStartJump(ref Vector2 velocity, bool isGrounded)
    {
        return akari.JumpController.TryPerformNormalJump(ref velocity, isGrounded);
    }
}
