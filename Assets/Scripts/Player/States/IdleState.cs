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

        if (Mathf.Abs(player.InputReader.Move.x) > player.Config.inputDeadzone)
            player.StateMachine.ChangeState(player.Run);
    }
}
