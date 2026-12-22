using UnityEngine;

public class HardLandState : PlayerState
{
    private float timer;

    public HardLandState(PlayerController player) : base(player) { }

    public override void Enter()
    {
        timer = player.Config.hardLandTime;
        player.SprintMomentum = false;
    }

    public override void Tick()
    {
        player.Motor.MoveHorizontal(0f, player.Config.groundDeceleration);
        timer -= Time.deltaTime;
        if (timer > 0f)
            return;

        bool moving = Mathf.Abs(player.InputReader.Move.x) > player.Config.inputDeadzone;
        if (moving)
            player.StateMachine.ChangeState(player.Run);
        else
            player.StateMachine.ChangeState(player.Idle);
    }
}
