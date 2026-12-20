using UnityEngine;

public class AkariWallCheck : MonoBehaviour
{
    [Header("Wall Detection")]
    [SerializeField] private CapsuleCollider2D capsuleCollider;
    [SerializeField] private Vector2 checkSize = new Vector2(0.15f, 1.2f);
    [SerializeField] private float checkOverlap = 0.02f;
    [SerializeField] private float verticalOffset;

    [SerializeField] private LayerMask wallLayer;

    public bool IsTouchingWall { get; private set; }
    public bool IsTouchingLeftWall { get; private set; }
    public bool IsTouchingRightWall { get; private set; }
    public int WallDirection { get; private set; }

    private void Awake()
    {
        if (capsuleCollider == null)
            capsuleCollider = GetComponent<CapsuleCollider2D>();
    }

    private Vector2 GetCheckPosition(int direction)
    {
        Bounds bounds = capsuleCollider.bounds;

        float x = bounds.center.x + direction * (bounds.extents.x + checkSize.x * 0.5f - checkOverlap);

        return new Vector2(x, bounds.center.y + verticalOffset);
    }

    public void CheckWall(int visualDirection)
    {
        if (capsuleCollider == null)
        {
            IsTouchingWall = false;
            IsTouchingLeftWall = false;
            IsTouchingRightWall = false;
            WallDirection = 0;
            return;
        }

        IsTouchingRightWall = Physics2D.OverlapBox(GetCheckPosition(1), checkSize, 0f, wallLayer);

        IsTouchingLeftWall = Physics2D.OverlapBox(GetCheckPosition(-1), checkSize, 0f, wallLayer);

        IsTouchingWall = IsTouchingLeftWall || IsTouchingRightWall;

        // Prefer the wall Akari is facing, otherwise use the other side.
        if (visualDirection > 0)
            WallDirection = IsTouchingRightWall ? 1 : IsTouchingLeftWall ? -1 : 0;
        else
            WallDirection = IsTouchingLeftWall ? -1 : IsTouchingRightWall ? 1 : 0;
    }

    private void OnDrawGizmosSelected()
    {
        if (capsuleCollider == null)
            capsuleCollider = GetComponent<CapsuleCollider2D>();

        if (capsuleCollider == null)
            return;

        Gizmos.color = Color.cyan;

        Gizmos.DrawWireCube(GetCheckPosition(1), checkSize);
        Gizmos.DrawWireCube(GetCheckPosition(-1), checkSize);
    }
}
