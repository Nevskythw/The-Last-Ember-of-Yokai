using UnityEngine;

public class AkariFacingController : MonoBehaviour
{
    private AkariController akari;
    private int facingDirection = 1;
    private Vector3 initialVisualScale;

    public int FacingDirection => facingDirection;
    public float InitialVisualScaleX => initialVisualScale.x;

    public int VisualDirection =>
        akari.Visuals.localScale.x / initialVisualScale.x >= 0f ? 1 : -1;

    private void Awake()
    {
        akari = GetComponent<AkariController>();
        initialVisualScale = akari.Visuals.localScale;
    }

    public void UpdateFacingDirection()
    {
        bool interactingWithWall =
            !akari.GroundCheck.IsGrounded &&
            akari.WallCheck.IsTouchingWall &&
            akari.Rigidbody.linearVelocity.y <= 0f;

        if (akari.JumpController.IsWallJumpOrientationLocked)
        {
            akari.Visuals.localScale = new Vector3(
                akari.JumpController.WallJumpLockedScaleX,
                initialVisualScale.y,
                initialVisualScale.z
            );
            return;
        }

        if (akari.JumpController.IsVerticalWallJumpLocked)
        {
            facingDirection = -akari.JumpController.VerticalWallJumpDirection;

            akari.Visuals.localScale = new Vector3(
                initialVisualScale.x * akari.JumpController.VerticalWallJumpDirection,
                initialVisualScale.y,
                initialVisualScale.z
            );
            return;
        }

        if (akari.Movement.IsCombatLocked)
            return;

        if (interactingWithWall)
        {
            facingDirection = -akari.WallCheck.WallDirection;

            // Wall animations are authored facing left.
            akari.Visuals.localScale = new Vector3(
                initialVisualScale.x * akari.WallCheck.WallDirection,
                initialVisualScale.y,
                initialVisualScale.z
            );
            return;
        }

        float horizontalInput = akari.InputReader.MoveInput.x;

        if (horizontalInput > 0.01f)
            facingDirection = 1;
        else if (horizontalInput < -0.01f)
            facingDirection = -1;

        akari.Visuals.localScale = new Vector3(
            initialVisualScale.x * facingDirection,
            initialVisualScale.y,
            initialVisualScale.z
        );
    }

    public void SetWallJumpFacing(int wallDirection)
    {
        facingDirection = -wallDirection;

        akari.Visuals.localScale = new Vector3(
            akari.JumpController.WallJumpLockedScaleX,
            initialVisualScale.y,
            initialVisualScale.z
        );
    }

    public void SetVerticalWallJumpFacing(int wallDirection)
    {
        facingDirection = -wallDirection;

        akari.Visuals.localScale = new Vector3(
            initialVisualScale.x * wallDirection,
            initialVisualScale.y,
            initialVisualScale.z
        );
    }
}
