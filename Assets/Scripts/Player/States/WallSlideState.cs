public class WallSlideState : PlayerState
{
    private int wallDir;

    public WallSlideState(PlayerController player) : base(player) { }

    public override void Enter()
    {
        wallDir = player.Collisions.WallDirection;
        player.LastWallDirection = wallDir;
        player.SprintMomentum = false;
        player.Motor.FaceDirection(wallDir);
        player.Motor.SetVelocityX(0f);
        player.DoubleJumpUsed = false;
        player.AirDashUsed = false;
    }

    public override void Tick()
    {
        var cfg = player.Config;
        var input = player.InputReader;
        var col = player.Collisions;

        if (input.HasBufferedJump)
        {
            player.StateMachine.ChangeState(player.WallJump);
            return;
        }

        if (col.IsGrounded)
        {
            player.StateMachine.ChangeState(player.Idle);
            return;
        }

        if (!col.TouchingWall || input.Move.x * wallDir < -cfg.inputDeadzone)
        {
            player.StateMachine.ChangeState(player.Fall);
            return;
        }

        if (input.Move.y > cfg.inputDeadzone)
        {
            player.StateMachine.ChangeState(player.WallClimb);
        }
    }

    public override void FixedTick()
    {
        var cfg = player.Config;
        bool fast = player.InputReader.Move.y < -cfg.inputDeadzone;
        float maxSpeed = fast ? cfg.wallSlideFastSpeed : cfg.wallSlideSpeed;

        if (player.Motor.Velocity.y < -maxSpeed)
            player.Motor.SetVelocityY(-maxSpeed);
    }
}
