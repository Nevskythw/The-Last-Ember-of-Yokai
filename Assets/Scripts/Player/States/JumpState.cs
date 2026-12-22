public class JumpState : PlayerState
{
    public JumpState(PlayerController player) : base(player) { }

    public override void Enter()
    {
        var cfg = player.Config;
        var input = player.InputReader;

        input.ConsumeJump();
        input.ConsumeDash();
        player.LastGroundedTime = -10f;
        player.Motor.SetGravityScale(cfg.gravityScale);

        bool custom = player.JumpVelocityOverride.HasValue;
        float v = custom ? player.JumpVelocityOverride.Value : cfg.JumpVelocity;
        player.JumpVelocityOverride = null;
        if (!custom && !input.JumpHeld)
            v *= cfg.jumpCutFactor; // released early: short hop
        player.Motor.SetVelocityY(v);
    }

    public override void Tick()
    {
        if (TryStartAttack())
            return;
        if (TryStartAirDash())
            return;
        if (TryStartDoubleJump())
            return;

        ApplyAirControl();
        var motor = player.Motor;

        if (player.InputReader.JumpReleased && motor.Velocity.y > 0f)
            motor.SetVelocityY(motor.Velocity.y * player.Config.jumpCutFactor);

        if (player.Collisions.HitCeiling && motor.Velocity.y > 0f)
            motor.SetVelocityY(0f);

        if (motor.Velocity.y <= 0f)
            player.StateMachine.ChangeState(player.Fall);
    }
}
