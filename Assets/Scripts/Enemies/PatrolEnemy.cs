using UnityEngine;

public class PatrolEnemy : Enemy
{
    [Header("Patrol")]
    [SerializeField] private float speed = 2.5f;
    [SerializeField] private float patrolRadius = 0f; // 0 = unlimited, otherwise stays this far from its start
    [SerializeField] private float wallCheckDistance = .3f;
    [SerializeField] private float ledgeCheckDistance = .8f;
    [SerializeField] private float turnPause = .3f;

    private float pauseUntil;
    private float startX;

    protected virtual string MoveAnim => "Walk";
    private string StillAnim => anim != null && anim.Has("Idle") ? "Idle" : MoveAnim;

    protected override void Start()
    {
        base.Start();
        startX = transform.position.x;
        SetLoop(MoveAnim);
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
            SetLoop(StillAnim);
            return;
        }

        bool beyondArea = patrolRadius > 0f && (transform.position.x - startX) * Facing > patrolRadius;

        if (HitsWall() || beyondArea || (IsGrounded() && !GroundAhead()))
        {
            SetFacing(-Facing);
            pauseUntil = Time.time + turnPause;
            return;
        }

        SetLoop(MoveAnim);
        body.linearVelocity = new Vector2(Facing * speed, body.linearVelocity.y);
    }

    protected void StopHorizontal()
    {
        body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
    }

    protected void PauseMovement(float duration)
    {
        pauseUntil = Time.time + duration;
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
        float s = Application.isPlaying ? Scale : Mathf.Abs(transform.lossyScale.y);
        int d = Application.isPlaying ? Facing : 1;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(b.center, b.center + Vector3.right * d * (b.extents.x + wallCheckDistance * s));

        Vector2 ahead = new Vector2(b.center.x + d * (b.extents.x + .1f), b.min.y + .1f * s);
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(ahead, ahead + Vector2.down * ledgeCheckDistance * s);

        if (patrolRadius > 0f)
        {
            float cx = Application.isPlaying ? startX : transform.position.x;
            Gizmos.color = Color.green;
            Gizmos.DrawLine(new Vector3(cx - patrolRadius, b.center.y), new Vector3(cx + patrolRadius, b.center.y));
        }
    }
}
