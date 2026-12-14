
using UnityEngine;

public class AkariGroundCheck : MonoBehaviour
{
    [Header("Ground Detection")]
    [SerializeField] private Vector2 checkSize = new Vector2(0.75f, 0.12f);
    [SerializeField] private LayerMask groundLayer;

    public bool IsGrounded { get; private set; }

    public void CheckGrounded()
    {
        IsGrounded = Physics2D.OverlapBox(
            transform.position,
            checkSize,
            0f,
            groundLayer
        );
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawWireCube(
            transform.position,
            checkSize
        );
    }
}
