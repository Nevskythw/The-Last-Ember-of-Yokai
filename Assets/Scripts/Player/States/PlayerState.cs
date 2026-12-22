using UnityEngine;

public abstract class PlayerState
{
    protected readonly PlayerController player;

    protected PlayerState(PlayerController player)
    {
        this.player = player;
    }

    public virtual void Enter() { }
    public virtual void Tick() { }          // every frame: read input, decide transitions
    public virtual void FixedTick() { }     // every physics step
    public virtual void Exit() { }

    protected void ApplyAirControl()
    {
        var cfg = player.Config;
        float x = player.InputReader.Move.x;

        if (Mathf.Abs(x) > cfg.inputDeadzone)
        {
            int dir = x > 0f ? 1 : -1;
            player.Motor.FaceDirection(dir);

            float speed = player.SprintMomentum ? cfg.sprintSpeed : cfg.runSpeed;
            player.Motor.MoveHorizontal(dir * speed, cfg.airAcceleration);
        }
        else
        {
            player.Motor.MoveHorizontal(0f, cfg.airAcceleration);
        }
    }

    protected bool PressingTowardWall()
    {
        int wallDir = player.Collisions.WallDirection;
        float x = player.InputReader.Move.x;
        return wallDir != 0 && x * wallDir > player.Config.inputDeadzone;
    }

    protected bool TryStartWallSlide()
    {
        if (!player.Abilities.CanWallCling)
            return false;
        if (player.Collisions.IsGrounded)
            return false;
        if (player.Motor.Velocity.y > 0f)
            return false;
        if (!PressingTowardWall())
            return false;

        player.StateMachine.ChangeState(player.WallSlide);
        return true;
    }
}
