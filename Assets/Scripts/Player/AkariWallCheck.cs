
using UnityEngine;

public class AkariWallCheck : MonoBehaviour
{
    [Header("Wall Detection")]
    [SerializeField] private Vector2 checkOffset = new Vector2(0.45f, 0.8f);
    [SerializeField] private Vector2 checkSize = new Vector2(0.15f, 1.2f);
    [SerializeField] private LayerMask wallLayer;

    public bool IsTouchingWall { get; private set; }

    public void CheckWall(int facingDirection)
    {
        Vector2 direction = new Vector2(facingDirection, 0f);

        Vector2 checkPosition =
            (Vector2)transform.position +
            new Vector2(checkOffset.x * facingDirection, checkOffset.y);

        IsTouchingWall = Physics2D.OverlapBox(
            checkPosition,
            checkSize,
            0f,
            wallLayer
        );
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
