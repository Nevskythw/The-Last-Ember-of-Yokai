using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class PlayerCollisionChecker : MonoBehaviour
{
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float checkDistance = .05f;
    [SerializeField] private float skin = .05f;

    private BoxCollider2D box;

    public bool IsGrounded { get; private set; }
    public bool HitCeiling { get; private set; }
    public bool TouchingLeftWall { get; private set; }
    public bool TouchingRightWall { get; private set; }

    public bool TouchingWall => TouchingLeftWall || TouchingRightWall;
    // -1 = wall on the left, 1 = wall on the right, 0 = none
    public int WallDirection => TouchingRightWall ? 1 : (TouchingLeftWall ? -1 : 0);

    private void Awake()
    {
        box = GetComponent<BoxCollider2D>();
    }

    private void FixedUpdate()
    {
        Bounds b = box.bounds;
        IsGrounded = Cast(b, Vector2.down);
        HitCeiling = Cast(b, Vector2.up);
        TouchingLeftWall = Cast(b, Vector2.left);
        TouchingRightWall = Cast(b, Vector2.right);
    }

    private Vector2 CheckSize(Bounds b)
    {
        return new Vector2(b.size.x - skin * 2f, b.size.y - skin * 2f);
    }

    private bool Cast(Bounds b, Vector2 dir)
    {
        return Physics2D.BoxCast(b.center, CheckSize(b), 0f, dir, checkDistance + skin, groundLayer);
    }

    private void OnDrawGizmosSelected()
    {
        if (box == null)
            box = GetComponent<BoxCollider2D>();
        Bounds b = box.bounds;
        DrawCheck(b, Vector2.down, IsGrounded);
        DrawCheck(b, Vector2.up, HitCeiling);
        DrawCheck(b, Vector2.left, TouchingLeftWall);
        DrawCheck(b, Vector2.right, TouchingRightWall);
    }

    private void DrawCheck(Bounds b, Vector2 dir, bool hit)
    {
        Gizmos.color = hit ? Color.green : Color.red;
        Gizmos.DrawWireCube((Vector2)b.center + dir * (checkDistance + skin), CheckSize(b));
    }
}
