using UnityEngine;

public class IdleState : PlayerState
{
    public IdleState(PlayerController player) : base(player) { }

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

        player.Motor.MoveHorizontal(0f, player.Config.groundDeceleration);

        float x = player.InputReader.Move.x;
        if (Mathf.Abs(x) > player.Config.inputDeadzone)
        {
            int dir = x > 0f ? 1 : -1;
            if (dir != player.Motor.Facing)
            {
                player.Turn.Setup(TurnKind.Idle, dir);
                player.StateMachine.ChangeState(player.Turn);
            }
            else
            {
                player.StateMachine.ChangeState(player.Run);
            }
        }
    }
}
