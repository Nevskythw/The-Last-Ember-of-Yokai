using UnityEngine;

public class AkariWallCheck : MonoBehaviour
{
    [Header("Wall Detection")]
    [SerializeField] private Vector2 checkOffset = new Vector2(0.45f, 0.8f);
    [SerializeField] private Vector2 checkSize = new Vector2(0.15f, 1.2f);
    [SerializeField] private LayerMask wallLayer;

    public bool IsTouchingWall { get; private set; }
    public int WallDirection { get; private set; }

    [Header("Debug")]
    [SerializeField] private bool touchingRightDebug;
    [SerializeField] private bool touchingLeftDebug;
    [SerializeField] private int wallDirectionDebug;

    public void CheckWall(int facingDirection)
    {
        Vector2 rightPosition =
            (Vector2)transform.position + checkOffset;

        Vector2 leftPosition =
            (Vector2)transform.position +
            new Vector2(-checkOffset.x, checkOffset.y);

        bool touchingRight = Physics2D.OverlapBox(
            rightPosition, checkSize, 0f, wallLayer
        );

        bool touchingLeft = Physics2D.OverlapBox(
            leftPosition, checkSize, 0f, wallLayer
        );

        touchingRightDebug = touchingRight;
        touchingLeftDebug = touchingLeft;

        IsTouchingWall = touchingRight || touchingLeft;

        if (touchingRight && touchingLeft)
            WallDirection = -facingDirection;
        else if (touchingRight)
            WallDirection = 1;
        else if (touchingLeft)
            WallDirection = -1;
        else
            WallDirection = 0;

        wallDirectionDebug = WallDirection;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;

        Vector2 rightPosition =
            (Vector2)transform.position + checkOffset;

        Vector2 leftPosition =
            (Vector2)transform.position +
            new Vector2(-checkOffset.x, checkOffset.y);

        Gizmos.DrawWireCube(rightPosition, checkSize);
        Gizmos.DrawWireCube(leftPosition, checkSize);
    }
}
