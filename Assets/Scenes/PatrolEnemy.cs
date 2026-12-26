using UnityEngine;

public class PatrolEnemy : Enemy
{
    [Header("Patrol")]
    [SerializeField] private float speed = 2.5f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform visual;
    [SerializeField] private float wallCheckDistance = .3f;
    [SerializeField] private float ledgeCheckDistance = .8f;
    [SerializeField] private float turnPause = .3f;

    private int dir = 1;
    private float pauseUntil;

    protected override void Awake()
    {
        base.Awake();
        ApplyFacing();
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (IsDead || IsStunned)
            return;

        if (Time.time < pauseUntil)
        {
            body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
            return;
        }

        if (HitsWall() || (IsGrounded() && !GroundAhead()))
        {
            dir = -dir;
            ApplyFacing();
            pauseUntil = Time.time + turnPause;
            return;
        }

        body.linearVelocity = new Vector2(dir * speed, body.linearVelocity.y);
    }

    private bool HitsWall()
    {
        Bounds b = bodyCollider.bounds;
        return Physics2D.Raycast(b.center, Vector2.right * dir, b.extents.x + wallCheckDistance, groundLayer);
    }

    private bool IsGrounded()
    {
        Bounds b = bodyCollider.bounds;
        return Physics2D.Raycast(new Vector2(b.center.x, b.min.y + .05f), Vector2.down, .2f, groundLayer);
    }

    private bool GroundAhead()
    {
        Bounds b = bodyCollider.bounds;
        Vector2 ahead = new Vector2(b.center.x + dir * (b.extents.x + .1f), b.min.y + .1f);
        return Physics2D.Raycast(ahead, Vector2.down, ledgeCheckDistance, groundLayer);
    }

    private void ApplyFacing()
    {
        if (visual != null)
            visual.localScale = new Vector3(dir, 1f, 1f);
    }

    private void OnDrawGizmosSelected()
    {
        var col = GetComponent<Collider2D>();
        if (col == null)
            return;

        Bounds b = col.bounds;
        int d = Application.isPlaying ? dir : 1;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(b.center, b.center + Vector3.right * d * (b.extents.x + wallCheckDistance));

        Vector2 ahead = new Vector2(b.center.x + d * (b.extents.x + .1f), b.min.y + .1f);
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(ahead, ahead + Vector2.down * ledgeCheckDistance);
    }
}
