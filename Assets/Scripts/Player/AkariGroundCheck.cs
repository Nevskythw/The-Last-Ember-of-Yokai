using UnityEngine;

public class AkariGroundCheck : MonoBehaviour
{
    [Header("Ground Detection")]
    [SerializeField] private Vector2 checkSize = new Vector2(0.75f, 0.12f);
    [SerializeField] private LayerMask groundLayer;

    public bool IsGrounded { get; private set; }

    private bool skipNextGroundCheck;

    public void SkipNextGroundCheck()
    {
        skipNextGroundCheck = true;
    }

    public void CheckGrounded()
    {
        if (skipNextGroundCheck)
        {
            IsGrounded = false;
            skipNextGroundCheck = false;
            return;
        }

        IsGrounded = Physics2D.OverlapBox(transform.position, checkSize, 0f, groundLayer);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawWireCube(transform.position, checkSize);
    }
}
