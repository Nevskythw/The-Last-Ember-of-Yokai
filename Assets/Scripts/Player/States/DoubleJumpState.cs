public class DoubleJumpState : PlayerState
{
    public DoubleJumpState(PlayerController player) : base(player) { }

    public override void Enter()
    {
        var cfg = player.Config;
        var input = player.InputReader;

        input.ConsumeJump();
        player.DoubleJumpUsed = true;
        player.LastGroundedTime = -10f;
        player.Motor.SetGravityScale(cfg.gravityScale);

        float v = cfg.DoubleJumpVelocity;
        if (!input.JumpHeld)
            v *= cfg.jumpCutFactor;

        player.Motor.SetVelocityY(v);
    }

    public override void Tick()
    {
        if (TryStartAttack())
            return;
        if (TryStartAirDash())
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
