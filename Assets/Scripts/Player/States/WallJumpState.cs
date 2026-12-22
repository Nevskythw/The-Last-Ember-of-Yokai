using UnityEngine;

public class WallJumpState : PlayerState
{
    private float lockTimer;

    public WallJumpState(PlayerController player) : base(player) { }

    public override void Enter()
    {
        var cfg = player.Config;
        int away = -player.LastWallDirection;

        player.InputReader.ConsumeJump();
        player.LastGroundedTime = -10f;
        player.SprintMomentum = false;

        player.Motor.SetGravityScale(cfg.gravityScale);
        player.Motor.FaceDirection(away);
        player.Motor.SetVelocityX(away * cfg.wallJumpSpeedX);
        player.Motor.SetVelocityY(cfg.wallJumpSpeedY);
        lockTimer = cfg.wallJumpLocktime;
    }

    public override void Tick()
    {
        if (TryStartAttack())
            return;
        if (TryStartAirDash())
            return;
        if (TryStartDoubleJump())
            return;

        var motor = player.Motor;

        if (lockTimer > 0f)
            lockTimer -= Time.deltaTime;
        else
            ApplyAirControl();

        if (player.InputReader.JumpReleased && motor.Velocity.y > 0f)
            motor.SetVelocityY(motor.Velocity.y * player.Config.jumpCutFactor);

        if (player.Collisions.HitCeiling && motor.Velocity.y > 0f)
            motor.SetVelocityY(0f);

        if (motor.Velocity.y <= 0f)
            player.StateMachine.ChangeState(player.Fall);
    }
}
