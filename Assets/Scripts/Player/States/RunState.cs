using UnityEngine;

public class RunState : PlayerState
{
    public RunState(PlayerController player) : base(player) { }

    public override void Tick()
    {
        float x = player.InputReader.Move.x;

        if (Mathf.Abs(x) <= player.Config.inputDeadzone)
        {
            player.StateMachine.ChangeState(player.Idle);
            return;
        }

        int dir = x > 0f ? 1 : -1;
        player.Motor.FaceDirection(dir);
        player.Motor.MoveHorizontal(dir * player.Config.runSpeed, player.Config.groundAcceleration);
    }
}
