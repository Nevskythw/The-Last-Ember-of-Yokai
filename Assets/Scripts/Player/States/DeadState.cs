using UnityEngine;

public class DeadState : PlayerState
{
    private float timer;

    public DeadState(PlayerController player) : base(player) { }

    public override void Enter()
    {
        player.SprintMomentum = false;
        player.Motor.SetGravityScale(player.Config.gravityScale);
        timer = player.Config.respawnDelay;
    }

    public override void Tick()
    {
        player.Motor.MoveHorizontal(0f, 80f);

        timer -= Time.deltaTime;
        if (timer <= 0f)
            player.Respawn();
    }

    public override void FixedTick()
    {
        player.Motor.ClampFallSpeed(player.Config.maxFallSpeed);
    }
}
