using UnityEngine;

public class HurtState : PlayerState
{
    private float timer;

    public HurtState(PlayerController player) : base(player) { }

    public override void Enter()
    {
        var cfg = player.Config;

        float dx = player.transform.position.x - player.LastHitSource.x;
        int away = dx > .01f ? 1 : (dx < -.01f ? -1 : -player.Motor.Facing);

        player.SprintMomentum = false;
        player.Motor.SetGravityScale(cfg.gravityScale);
        player.Motor.SetVelocity(new Vector2(away * cfg.knockbackX, cfg.knockbackY));
        timer = cfg.hurtTime;
    }

    public override void Tick()
    {
        player.Motor.MoveHorizontal(0f, player.Config.hurtDeceleration);

        timer -= Time.deltaTime;
        if (timer > 0f)
            return;

        if (player.Collisions.IsGrounded)
            player.StateMachine.ChangeState(player.Idle);
        else
            player.StateMachine.ChangeState(player.Fall);
    }

    public override void FixedTick()
    {
        player.Motor.ClampFallSpeed(player.Config.maxFallSpeed);
    }
}
