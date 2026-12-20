using UnityEngine;

public class AkariVerticalWallJumpState : AkariMovementStateBase
{
    public AkariVerticalWallJumpState(AkariController akari, AkariStateMachine stateMachine) : base(akari, stateMachine) { }

    public void StartVerticalWallJump(ref Vector2 velocity, int wallDirection)
    {
        akari.JumpController.PerformWallJump(ref velocity, wallDirection, true, 0f);

        akari.FacingController.SetVerticalWallJumpFacing(wallDirection);

        if (akari.AnimationController.Animator != null)
            akari.AnimationController.Animator.SetTrigger("VerticalWallJump");
    }
}
