using UnityEngine;

public class IdleState : PlayerState
{
    public IdleState(PlayerController player) : base(player) { }

    public override void Tick()
    {
        player.Motor.MoveHorizontal(0f, player.Config.groundDeceleration);

        if (Mathf.Abs(player.InputReader.Move.x) > player.Config.inputDeadzone)
            player.StateMachine.ChangeState(player.Run);
    }
}
