public class WallClimbState : PlayerState
{
    private int wallDir;

    public WallClimbState(PlayerController player) : base(player) { }

    public override void Enter()
    {
        wallDir = player.Collisions.WallDirection;
        player.LastWallDirection = wallDir;
        player.Motor.SetGravityScale(0f);
        player.Motor.SetVelocityX(0f);
        player.DoubleJumpUsed = false;
        player.AirDashUsed = false;
    }

    public override void Exit()
    {
        player.Motor.SetGravityScale(player.Config.gravityScale);
    }

    public override void Tick()
    {
        var cfg = player.Config;
        var input = player.InputReader;

        if (input.HasBufferedJump)
        {
            player.StateMachine.ChangeState(player.WallJump);
            return;
        }

        if (!player.Collisions.TouchingWall)
        {
            // reached the top of the wall: hop onto the ledge
            player.Motor.SetVelocityX(wallDir * cfg.ledgeHopSpeedX);
            player.Motor.SetVelocityY(cfg.ledgeHopSpeedY);
            player.StateMachine.ChangeState(player.Fall);
            return;
        }

        if (input.Move.y <= cfg.inputDeadzone)
        {
            player.StateMachine.ChangeState(player.WallSlide);
            return;
        }

        player.Motor.SetVelocityY(cfg.wallClimbSpeed);
    }
}
