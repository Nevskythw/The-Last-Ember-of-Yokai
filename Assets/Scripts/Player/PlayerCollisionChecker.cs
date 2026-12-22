using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class PlayerCollisionChecker : MonoBehaviour
{
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float checkDistance = .05f;
    [SerializeField] private float skin = .05f;
    [SerializeField] private float groundSideSkin = .02f;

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
        IsGrounded = Cast(b, Vector2.down, groundSideSkin, skin);
        HitCeiling = Cast(b, Vector2.up, skin, skin);
        TouchingLeftWall = Cast(b, Vector2.left, skin, skin);
        TouchingRightWall = Cast(b, Vector2.right, skin, skin);
    }

    private Vector2 CheckSize(Bounds b, float skinX, float skinY)
    {
        return new Vector2(b.size.x - skinX * 2f, b.size.y - skinY * 2f);
    }

    private float Travel(Vector2 dir, float skinX, float skinY)
    {
        return checkDistance + (dir.y != 0f ? skinY : skinX);
    }

    private bool Cast(Bounds b, Vector2 dir, float skinX, float skinY)
    {
        return Physics2D.BoxCast(b.center, CheckSize(b, skinX, skinY), 0f, dir, Travel(dir, skinX, skinY), groundLayer);
    }

    private void OnDrawGizmosSelected()
    {
        if (box == null)
            box = GetComponent<BoxCollider2D>();
        Bounds b = box.bounds;
        DrawCheck(b, Vector2.down, IsGrounded, groundSideSkin, skin);
        DrawCheck(b, Vector2.up, HitCeiling, skin, skin);
        DrawCheck(b, Vector2.left, TouchingLeftWall, skin, skin);
        DrawCheck(b, Vector2.right, TouchingRightWall, skin, skin);
    }

    private void DrawCheck(Bounds b, Vector2 dir, bool hit, float skinX, float skinY)
    {
        Gizmos.color = hit ? Color.green : Color.red;
        Gizmos.DrawWireCube((Vector2)b.center + dir * Travel(dir, skinX, skinY), CheckSize(b, skinX, skinY));
    }
}
