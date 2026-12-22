using UnityEngine;

public class AirDashState : PlayerState
{
    private float timer;
    private Vector2 dir;
    private int dirX;

    public bool IsDown { get; private set; }

    public AirDashState(PlayerController player) : base(player) { }

    public override void Enter()
    {
        var cfg = player.Config;
        var input = player.InputReader;

        input.ConsumeDash();
        player.AirDashUsed = true;
        player.SprintMomentum = false;

        float x = input.Move.x;
        dirX = Mathf.Abs(x) > cfg.inputDeadzone ? (x > 0f ? 1 : -1) : player.Motor.Facing;
        player.Motor.FaceDirection(dirX);

        bool down = input.Move.y < -cfg.inputDeadzone;
        IsDown = down;
        dir = down ? new Vector2(dirX, -1f).normalized : new Vector2(dirX, 0f);

        player.Motor.SetGravityScale(0f);
        player.Motor.SetVelocity(dir * cfg.airDashSpeed);
        timer = cfg.airDashTime;
    }

    public override void Exit()
    {
        player.Motor.SetGravityScale(player.Config.gravityScale);
    }

    public override void Tick()
    {
        var cfg = player.Config;
        var col = player.Collisions;

        timer -= Time.deltaTime;

        bool hitWall = (dirX > 0 && col.TouchingRightWall) || (dirX < 0 && col.TouchingLeftWall);

        if (col.IsGrounded)
        {
            bool moving = Mathf.Abs(player.InputReader.Move.x) > cfg.inputDeadzone;
            if (moving)
                player.StateMachine.ChangeState(player.Run);
            else
                player.StateMachine.ChangeState(player.Idle);
            return;
        }

        if (timer <= 0f || hitWall)
        {
            player.Motor.SetVelocity(hitWall ? Vector2.zero : dir * cfg.airDashEndSpeed);
            player.StateMachine.ChangeState(player.Fall);
        }
    }

    public override void FixedTick()
    {
        player.Motor.SetVelocity(dir * player.Config.airDashSpeed);
    }
}
