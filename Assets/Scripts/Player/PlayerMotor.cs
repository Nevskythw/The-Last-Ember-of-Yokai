using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMotor : MonoBehaviour
{
    [SerializeField] private Transform visual;
    [SerializeField] private float visualOffsetX = -.3f;

    private Rigidbody2D rb;
    private float visualY;

    public int Facing { get; private set; } = 1;
    public Vector2 Velocity => rb.linearVelocity;

    [SerializeField] private float leftWallNudge = .375f;
    private bool onWall;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        visualY = visual.localPosition.y;
        ApplyFacing();
    }

    public void SetVelocityX(float x) => rb.linearVelocity = new Vector2(x, rb.linearVelocity.y);
    public void SetVelocityY(float y) => rb.linearVelocity = new Vector2(rb.linearVelocity.x, y);
    public void SetVelocity(Vector2 v) => rb.linearVelocity = v;

    public void SetGravityScale(float scale) => rb.gravityScale = scale;

    public void ClampFallSpeed(float maxSpeed)
    {
        if (rb.linearVelocity.y < -maxSpeed) SetVelocityY(-maxSpeed);
    }

    public void MoveHorizontal(float targetSpeed, float acceleration)
    {
        float x = Mathf.MoveTowards(rb.linearVelocity.x, targetSpeed, acceleration * Time.deltaTime);
        SetVelocityX(x);
    }

    public void FaceDirection(int dir)
    {
        if (dir == 0 || dir == Facing) return;

        Facing = dir;
        ApplyFacing();
    }

    public void SetOnWall(bool value)
    {
        onWall = value;
        ApplyFacing();
    }

    private void ApplyFacing()
    {
        float x = visualOffsetX * Facing;
        if (onWall && Facing == -1)
            x += leftWallNudge;

        visual.localScale = new Vector3(Facing, 1f, 1f);
        visual.localPosition = new Vector3(x, visualY, 0f);
    }
}
