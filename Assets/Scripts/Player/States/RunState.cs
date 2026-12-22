using UnityEngine;

public class RunState : PlayerState
{
    public RunState(PlayerController player) : base(player) { }

    public override void Enter()
    {
        player.SprintMomentum = false;
    }

    public override void Tick()
    {
        if (TryStartAttack())
            return;

        if (player.InputReader.HasBufferedJump && player.Collisions.IsGrounded)
        {
            player.StateMachine.ChangeState(player.Jump);
            return;
        }

        if (!player.Collisions.IsGrounded)
        {
            player.StateMachine.ChangeState(player.Fall);
            return;
        }

        float x = player.InputReader.Move.x;

        if (Mathf.Abs(x) <= player.Config.inputDeadzone)
        {
            player.StateMachine.ChangeState(player.Idle);
            return;
        }

        if (player.Abilities.CanSprint && player.InputReader.SprintHeld)
        {
            player.StateMachine.ChangeState(player.Sprint);
            return;
        }

        int dir = x > 0f ? 1 : -1;
        if (dir != player.Motor.Facing && Mathf.Abs(player.Motor.Velocity.x) > player.Config.turnMinSpeed)
        {
            player.Turn.Setup(TurnKind.Run, dir);
            player.StateMachine.ChangeState(player.Turn);
            return;
        }

        player.Motor.FaceDirection(dir);
        player.Motor.MoveHorizontal(dir * player.Config.runSpeed, player.Config.groundAcceleration);
    }
}
