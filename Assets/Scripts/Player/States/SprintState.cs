using UnityEngine;

public class SprintState : PlayerState
{
    public SprintState(PlayerController player) : base(player) { }

    public override void Enter()
    {
        player.SprintMomentum = true;
    }

    public override void Tick()
    {
        if (TryStartAttack())
            return;

        var cfg = player.Config;
        var input = player.InputReader;

        if (input.HasBufferedJump && player.Collisions.IsGrounded)
        {
            player.StateMachine.ChangeState(player.Jump);
            return;
        }

        if (!player.Collisions.IsGrounded)
        {
            player.StateMachine.ChangeState(player.Fall);
            return;
        }

        float x = input.Move.x;

        if (Mathf.Abs(x) <= cfg.inputDeadzone)
        {
            player.StateMachine.ChangeState(player.SprintStop);
            return;
        }

        if (!input.SprintHeld || !player.Abilities.CanSprint)
        {
            player.StateMachine.ChangeState(player.Run);
            return;
        }

        int dir = x > 0f ? 1 : -1;
        if (dir != player.Motor.Facing && Mathf.Abs(player.Motor.Velocity.x) > cfg.turnMinSpeed)
        {
            player.Turn.Setup(TurnKind.Sprint, dir);
            player.StateMachine.ChangeState(player.Turn);
            return;
        }

        player.Motor.FaceDirection(dir);
        player.Motor.MoveHorizontal(dir * cfg.sprintSpeed, cfg.sprintAcceleration);
    }
}
