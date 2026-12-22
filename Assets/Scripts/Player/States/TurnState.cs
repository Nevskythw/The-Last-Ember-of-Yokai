using UnityEngine;

public enum TurnKind
{
    Idle,
    Run,
    Sprint
}

public class TurnState : PlayerState
{
    private TurnKind kind;
    private int dir;
    private float timer;

    public TurnKind Kind => kind;

    public TurnState(PlayerController player) : base(player) { }

    // Call this just before ChangeState(player.Turn)
    public void Setup(TurnKind turnKind, int newDir)
    {
        kind = turnKind;
        dir = newDir;
    }

    public override void Enter()
    {
        var cfg = player.Config;
        player.Motor.FaceDirection(dir);

        if (kind == TurnKind.Idle)
            timer = cfg.idleTurnTime;
        else if (kind == TurnKind.Run)
            timer = cfg.runTurnTime;
        else
            timer = cfg.sprintTurnTime;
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

        bool moving = Mathf.Abs(input.Move.x) > cfg.inputDeadzone;

        if (kind == TurnKind.Idle || !moving)
            player.Motor.MoveHorizontal(0f, cfg.groundDeceleration);
        else if (kind == TurnKind.Run)
            player.Motor.MoveHorizontal(dir * cfg.runSpeed, cfg.pivotAcceleration);
        else
            player.Motor.MoveHorizontal(dir * cfg.sprintSpeed, cfg.pivotAcceleration);

        timer -= Time.deltaTime;
        if (timer > 0f)
            return;

        if (!moving)
            player.StateMachine.ChangeState(player.Idle);
        else if (kind == TurnKind.Sprint && input.SprintHeld && player.Abilities.CanSprint)
            player.StateMachine.ChangeState(player.Sprint);
        else
            player.StateMachine.ChangeState(player.Run);
    }
}
