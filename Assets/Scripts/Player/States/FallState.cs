using UnityEngine;

public class FallState : PlayerState
{
    public FallState(PlayerController player) : base(player) { }

    public override void Enter()
    {
        var cfg = player.Config;
        player.Motor.SetGravityScale(cfg.gravityScale * cfg.fallGravityMultiplier);
    }

    public override void Exit()
    {
        player.Motor.SetGravityScale(player.Config.gravityScale);
    }

    public override void Tick()
    {
        ApplyAirControl();

        if (player.InputReader.HasBufferedJump && player.CanCoyoteJump)
        {
            player.StateMachine.ChangeState(player.Jump);
            return;
        }

        if (player.Collisions.IsGrounded && player.Motor.Velocity.y <= .1f)
        {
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
