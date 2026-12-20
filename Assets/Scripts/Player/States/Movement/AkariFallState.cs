using UnityEngine;

public class AkariFallState : AkariMovementStateBase
{
    public AkariFallState(AkariController akari, AkariStateMachine stateMachine) : base(akari, stateMachine)
    {

    }

    public override void ApplyVerticalMovement(ref Vector2 velocity)
    {
        base.ApplyVerticalMovement(ref velocity);

        akari.Rigidbody.gravityScale = akari.Movement.DefaultGravityScale * akari.Movement.FallGravityMultiplier;

        velocity.y = Mathf.Max(velocity.y, -akari.Movement.MaxFallSpeed);
    }

    public bool TryApplyVerticalMovement(ref Vector2 velocity)
    {
        bool isFalling = !akari.GroundCheck.IsGrounded && velocity.y < 0f;

        if (!isFalling)
            return false;

        ApplyVerticalMovement(ref velocity);
        return true;
    }
}
