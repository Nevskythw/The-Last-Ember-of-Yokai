using System.Collections.Generic;
using UnityEngine;

public class AttackState : PlayerState
{
    private AttackKind kind;
    private AttackData data;
    private float t;
    private bool queuedNext;
    private bool lunged;
    private readonly HashSet<Collider2D> alreadyHit = new HashSet<Collider2D>();

    public AttackKind Kind => kind;
    public bool HitboxActive { get; private set; }
    public Vector2 HitboxCenter { get; private set; }
    public Vector2 HitboxSize => data != null ? data.hitboxSize : Vector2.zero;

    public AttackState(PlayerController player) : base(player) { }

    // Call this just before ChangeState(player.Attack)
    public void Setup(AttackKind newKind)
    {
        kind = newKind;
    }

    public override void Enter()
    {
        data = player.Scythe.Get(kind);
        t = 0f;
        queuedNext = false;
        lunged = false;
        HitboxActive = false;
        alreadyHit.Clear();

        player.InputReader.ConsumeAttack();
        player.ComboStep = kind <= AttackKind.Slash3 ? ((int)kind + 1) % 3 : 0;

        float x = player.InputReader.Move.x;
        if (Mathf.Abs(x) > player.Config.inputDeadzone)
            player.Motor.FaceDirection(x > 0f ? 1 : -1);
    }

    public override void Exit()
    {
        HitboxActive = false;
    }

    public override void Tick()
    {
        var cfg = player.Config;
        var input = player.InputReader;
        var motor = player.Motor;
        bool grounded = player.Collisions.IsGrounded;

        t += Time.deltaTime;

        // remember an attack press made after the windup, for chaining
        if (t >= data.windup && input.HasBufferedAttack)
        {
            queuedNext = true;
            input.ConsumeAttack();
        }

        // movement: rooted on the ground, normal control in the air
        if (grounded)
            motor.MoveHorizontal(0f, cfg.groundDeceleration);
        else
            ApplyAirControl();

        // little forward step when the swing starts
        if (!lunged && t >= data.windup)
        {
            lunged = true;
            if (grounded && data.lunge > 0f)
                motor.SetVelocityX(motor.Facing * data.lunge);
        }

        // hit detection during the active phase
        bool active = t >= data.windup && t < data.windup + data.active;
        HitboxActive = active;
        if (active && DoHit())
            return;

        // cancels during recovery
        if (t >= data.windup + data.active)
        {
            if (grounded && input.HasBufferedJump)
            {
                player.LastAttackEndTime = Time.time;
                player.StateMachine.ChangeState(player.Jump);
                return;
            }
            if (TryStartAirDash())
                return;
        }

        if (t < data.Total)
            return;

        // finished
        player.LastAttackEndTime = Time.time;

        if (queuedNext)
        {
            player.Attack.Setup(player.ChooseAttack());
            player.StateMachine.ChangeState(player.Attack, true);
            return;
        }

        if (grounded)
            player.StateMachine.ChangeState(player.Idle);
        else
            player.StateMachine.ChangeState(player.Fall);
    }

    public override void FixedTick()
    {
        player.Motor.ClampFallSpeed(player.Config.maxFallSpeed);
    }

    // returns true if the player pogoed (state already changed)
    private bool DoHit()
    {
        HitboxCenter = (Vector2)player.transform.position + new Vector2(data.hitboxOffset.x * player.Motor.Facing, data.hitboxOffset.y);

        var hits = Physics2D.OverlapBoxAll(HitboxCenter, data.hitboxSize, 0f, player.AttackMask);
        int hazardLayer = LayerMask.NameToLayer("Hazard");

        foreach (var col in hits)
        {
            if (!alreadyHit.Add(col))
                continue;

            var target = col.GetComponentInParent<IDamageable>();
            if (target != null)
                target.TakeDamage(data.damage, player.transform.position);

            bool pogoable = target != null || col.gameObject.layer == hazardLayer;
            if (kind == AttackKind.Down && pogoable)
            {
                player.DoubleJumpUsed = false;
                player.AirDashUsed = false;
                player.JumpVelocityOverride = player.Scythe.pogoSpeed;
                player.StateMachine.ChangeState(player.Jump);
                return true;
            }
        }
        return false;
    }
}
