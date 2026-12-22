using UnityEngine;

public class FallState : PlayerState
{
    private float startY;

    public FallState(PlayerController player) : base(player) { }

    public override void Enter()
    {
        var cfg = player.Config;
        player.Motor.SetGravityScale(cfg.gravityScale * cfg.fallGravityMultiplier);
        startY = player.transform.position.y;
    }

    public override void Exit()
    {
        player.Motor.SetGravityScale(player.Config.gravityScale);
    }

    public override void Tick()
    {
        if (TryStartAttack())
            return;

        ApplyAirControl();

        if (player.InputReader.HasBufferedJump && player.CanCoyoteJump)
        {
            player.StateMachine.ChangeState(player.Jump);
            return;
        }

        if (TryStartAirDash())
            return;
        if (TryStartWallSlide())
            return;
        if (TryStartDoubleJump())
            return;
        if (TryStartGlide())
            return;

        if (player.Collisions.IsGrounded && player.Motor.Velocity.y <= .1f)
        {
            float fallen = startY - player.transform.position.y;
            if (fallen >= player.Config.hardLandDistance)
            {
                player.StateMachine.ChangeState(player.HardLand);
                return;
            }

            bool moving = Mathf.Abs(player.InputReader.Move.x) > player.Config.inputDeadzone;
            if (moving)
                player.StateMachine.ChangeState(player.Run);
            else
                player.StateMachine.ChangeState(player.Idle);
        }
    }

    public override void FixedTick()
    {
        player.Motor.ClampFallSpeed(player.Config.maxFallSpeed);
    }
}
