public class AkariStateResolver
{
    public AkariState Resolve(AkariController akari)
    {
        AkariCombatController combatController = akari.CombatController;

        if (combatController != null && combatController.IsAttacking)
        {
            switch (combatController.CurrentAttack)
            {
                case AkariCombatAttackType.CrescentDance:
                    return akari.CrescentDanceState;

                case AkariCombatAttackType.FallingMoon:
                    return akari.FallingMoonState;

                case AkariCombatAttackType.Moonfall:
                    return akari.MoonfallState;

                case AkariCombatAttackType.PassingReaper:
                    return akari.PassingReaperState;

                default:
                    return null;
            }
        }

        switch (akari.Movement.CurrentState)
        {
            case AkariMovementState.Idle:
                return akari.IdleState;

            case AkariMovementState.Run:
                return akari.RunState;

            case AkariMovementState.Jump:
                return akari.JumpState;

            case AkariMovementState.Fall:
                return akari.FallState;

            case AkariMovementState.WallSlide:
                return akari.WallSlideState;

            case AkariMovementState.WallCling:
                return akari.WallClingState;

            case AkariMovementState.WallJump:
                return akari.WallJumpState;

            case AkariMovementState.VerticalWallJump:
                return akari.VerticalWallJumpState;

            case AkariMovementState.SpiritStep:
                return akari.SpiritStepState;

            default:
                return null;
        }
    }
}