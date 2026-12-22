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
        ApplyAirControl(player.SprintMomentum ? cfg.sprintSpeed : cfg.runSpeed);
    }

    protected void ApplyAirControl(float maxSpeed)
    {
        var cfg = player.Config;
        float x = player.InputReader.Move.x;

        if (Mathf.Abs(x) > cfg.inputDeadzone)
        {
            int dir = x > 0f ? 1 : -1;
            player.Motor.FaceDirection(dir);
            player.Motor.MoveHorizontal(dir * maxSpeed, cfg.airAcceleration);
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

    protected bool TryStartDoubleJump()
    {
        if (!player.Abilities.CanDoubleJump)
            return false;
        if (player.DoubleJumpUsed)
            return false;
        if (!player.InputReader.HasBufferedJump)
            return false;

        player.StateMachine.ChangeState(player.DoubleJump);
        return true;
    }

    protected bool TryStartGlide()
    {
        if (!player.Abilities.CanGlide)
            return false;
        if (!player.InputReader.HasBufferedJump)
            return false;
        if (!player.InputReader.JumpHeld)
            return false;

        player.StateMachine.ChangeState(player.Glide);
        return true;
    }

    protected bool TryStartAirDash()
    {
        if (!player.Abilities.CanAirDash)
            return false;
        if (player.AirDashUsed)
            return false;
        if (player.Collisions.IsGrounded)
            return false;
        if (!player.InputReader.HasBufferedDash)
            return false;

        player.StateMachine.ChangeState(player.AirDash);
        return true;
    }

    protected bool TryStartAttack()
    {
        if (!player.InputReader.HasBufferedAttack)
            return false;

        player.Attack.Setup(player.ChooseAttack());
        player.StateMachine.ChangeState(player.Attack);
        return true;
    }
}
