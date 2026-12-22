using UnityEngine;

public class SwimState : PlayerState
{
    public SwimState(PlayerController player) : base(player) { }

    public override void Enter()
    {
        player.SprintMomentum = false;
        player.DoubleJumpUsed = false;
        player.AirDashUsed = false;
        player.Motor.SetGravityScale(0f);
    }

    public override void Exit()
    {
        player.Motor.SetGravityScale(player.Config.gravityScale);
    }

    public override void Tick()
    {
        var cfg = player.Config;
        var input = player.InputReader;
        var motor = player.Motor;

        if (!player.InWater || !player.Abilities.CanSwim)
        {
            player.StateMachine.ChangeState(player.Fall);
            return;
        }

        float surfaceY = player.WaterTop - cfg.swimBodyOffset;
        float y = player.transform.position.y;
        bool atSurface = y >= surfaceY - .1f;

        if (input.HasBufferedJump && atSurface)
        {
            player.SwimBlockedUntil = Time.time + .3f;
            player.StateMachine.ChangeState(player.Jump);
            return;
        }

        Vector2 move = input.Move;
        bool hasInput = move.magnitude > cfg.inputDeadzone;
        float speed = input.SprintHeld ? cfg.swimFastSpeed : cfg.swimSpeed;

        Vector2 target = hasInput ? Vector2.ClampMagnitude(move, 1f) * speed : new Vector2(0f, -cfg.swimSinkSpeed);

        if (atSurface && target.y > 0f)
            target.y = 0f;
        if (y > surfaceY + 0.05f)
            target.y = -3f;

        if (Mathf.Abs(move.x) > cfg.inputDeadzone)
            motor.FaceDirection(move.x > 0f ? 1 : -1);

        motor.SetVelocity(Vector2.MoveTowards(motor.Velocity, target, cfg.swimAcceleration * Time.deltaTime));
    }
}
