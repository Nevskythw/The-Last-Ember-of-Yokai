using UnityEngine;

public class SprintStopState : PlayerState
{
    private float timer;

    public SprintStopState(PlayerController player) : base(player) { }

    public override void Enter()
    {
        timer = player.Config.sprintStopTime;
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

        if (Mathf.Abs(input.Move.x) > cfg.inputDeadzone)
        {
            if (input.SprintHeld && player.Abilities.CanSprint)
                player.StateMachine.ChangeState(player.Sprint);
            else
                player.StateMachine.ChangeState(player.Run);
            return;
        }

        player.Motor.MoveHorizontal(0f, cfg.sprintStopDeceleration);
        timer -= Time.deltaTime;

        if (timer <= 0f || Mathf.Abs(player.Motor.Velocity.x) < .5f)
            player.StateMachine.ChangeState(player.Idle);
    }
}
