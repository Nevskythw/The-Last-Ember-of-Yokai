using UnityEngine;

public class PatrolEnemy : Enemy
{
    [Header("Patrol")]
    [SerializeField] private float speed = 2.5f;
    [SerializeField] private float wallCheckDistance = .3f;
    [SerializeField] private float ledgeCheckDistance = .8f;
    [SerializeField] private float turnPause = .3f;

    private float pauseUntil;

    protected override void Start()
    {
        base.Start();
        SetLoop("Walk");
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (IsDead || IsStunned)
            return;

        if (Busy)
        {
            StopHorizontal();
            return;
        }

        if (Time.time < pauseUntil)
        {
            StopHorizontal();
            SetLoop(anim != null && anim.Has("Idle") ? "Idle" : "Walk");
            return;
        }

        if (HitsWall() || (IsGrounded() && !GroundAhead()))
        {
            SetFacing(-Facing);
            pauseUntil = Time.time + turnPause;
            return;
        }

        SetLoop("Walk");
        body.linearVelocity = new Vector2(Facing * speed, body.linearVelocity.y);
    }

    protected void StopHorizontal()
    {
        body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
    }

    private bool HitsWall()
    {
        Bounds b = bodyCollider.bounds;
        return Physics2D.Raycast(b.center, Vector2.right * Facing, b.extents.x + wallCheckDistance, groundLayer);
    }

    private bool IsGrounded()
    {
        Bounds b = bodyCollider.bounds;
        return Physics2D.Raycast(new Vector2(b.center.x, b.min.y + .05f), Vector2.down, .2f, groundLayer);
    }

    private bool GroundAhead()
    {
        Bounds b = bodyCollider.bounds;
        Vector2 ahead = new Vector2(b.center.x + Facing * (b.extents.x + .1f), b.min.y + .1f);
        return Physics2D.Raycast(ahead, Vector2.down, ledgeCheckDistance, groundLayer);
    }

    protected virtual void OnDrawGizmosSelected()
    {
        var col = GetComponent<Collider2D>();
        if (col == null)
            return;

        Bounds b = col.bounds;
        int d = Application.isPlaying ? Facing : 1;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(b.center, b.center + Vector3.right * d * (b.extents.x + wallCheckDistance));

        Vector2 ahead = new Vector2(b.center.x + d * (b.extents.x + .1f), b.min.y + .1f);
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(ahead, ahead + Vector2.down * ledgeCheckDistance);
    }
}
