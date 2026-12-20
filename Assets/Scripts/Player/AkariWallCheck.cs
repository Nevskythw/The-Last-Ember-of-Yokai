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
    public int WallDirection { get; private set; }

    private void Awake()
    {
        if (capsuleCollider == null)
            capsuleCollider = GetComponent<CapsuleCollider2D>();
    }

    private Vector2 GetCheckPosition(int direction)
    {
        Bounds bounds = capsuleCollider.bounds;

        float x = bounds.center.x +
            direction * (bounds.extents.x + checkSize.x * 0.5f - checkOverlap);

        return new Vector2(x, bounds.center.y + verticalOffset);
    }

    public void CheckWall(int visualDirection)
    {
        if (capsuleCollider == null)
        {
            IsTouchingWall = false;
            WallDirection = 0;
            return;
        }

        Vector2 position = GetCheckPosition(visualDirection);

        IsTouchingWall = Physics2D.OverlapBox(
            position,
            checkSize,
            0f,
            wallLayer
        );

        WallDirection = IsTouchingWall ? visualDirection : 0;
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
