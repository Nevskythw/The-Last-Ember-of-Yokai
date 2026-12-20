using UnityEngine;

public class AkariWallJumpState : AkariMovementStateBase
{
    public AkariWallJumpState(AkariController akari, AkariStateMachine stateMachine) : base(akari, stateMachine) { }

    public void StartWallJump(ref Vector2 velocity, int wallDirection, float initialVisualScaleX)
    {
        akari.JumpController.PerformWallJump(ref velocity, wallDirection, false, initialVisualScaleX);

        akari.FacingController.SetWallJumpFacing(wallDirection);

        if (akari.AnimationController.Animator != null)
            akari.AnimationController.Animator.SetTrigger("WallJump");
    }
}
