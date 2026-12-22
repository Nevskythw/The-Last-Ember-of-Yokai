using UnityEngine;

public class GlideState : PlayerState
{
    public GlideState(PlayerController player) : base(player) { }

    public override void Enter()
    {
        player.InputReader.ConsumeJump();
        player.Motor.SetGravityScale(player.Config.gravityScale);
    }

    public override void Tick()
    {
        if (TryStartAttack())
            return;
        if (TryStartAirDash())
            return;

        if (!player.InputReader.JumpHeld || !player.Abilities.CanGlide)
        {
            player.StateMachine.ChangeState(player.Fall);
            return;
        }

        if (TryStartWallSlide())
            return;

        if (player.Collisions.IsGrounded && player.Motor.Velocity.y <= .1f)
        {
            bool moving = Mathf.Abs(player.InputReader.Move.x) > player.Config.inputDeadzone;
            if (moving)
                player.StateMachine.ChangeState(player.Run);
            else
                player.StateMachine.ChangeState(player.Idle);
            return;
        }

        ApplyAirControl(player.Config.glideSpeed);
    }

    public override void FixedTick()
    {
        var cfg = player.Config;
        float vy = player.Motor.Velocity.y;

        if (vy < -cfg.glideFallSpeed)
            player.Motor.SetVelocityY(Mathf.MoveTowards(vy, -cfg.glideFallSpeed, cfg.glideBrake * Time.fixedDeltaTime));
    }
}
