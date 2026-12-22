using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputReader : MonoBehaviour
{
    [SerializeField] private InputActionAsset actions;

    [Header("Input buffer (seconds)")]
    [SerializeField] private float jumpBufferTime = 0.12f;
    [SerializeField] private float attackBufferTime = 0.12f;
    [SerializeField] private float dashBufferTime = 0.12f;

    private InputActionMap playerMap;
    private InputAction moveAction, jumpAction, attackAction, dashAction;

    private float jumpPressedAt = -10f;
    private float attackPressedAt = -10f;
    private float dashPressedAt = -10f;

    public Vector2 Move { get; private set; }
    public bool JumpHeld => jumpAction.IsPressed();
    public bool SprintHeld => dashAction.IsPressed();
    public bool JumpReleased { get; private set; }

    public bool HasBufferedJump => Time.time - jumpPressedAt <= jumpBufferTime;
    public bool HasBufferedAttack => Time.time - attackPressedAt <= attackBufferTime;
    public bool HasBufferedDash => Time.time - dashPressedAt <= dashBufferTime;

    public void ConsumeJump() => jumpPressedAt = -10f;
    public void ConsumeAttack() => attackPressedAt = -10f;
    public void ConsumeDash() => dashPressedAt = -10f;

    private void OnEnable()
    {
        playerMap = actions.FindActionMap("Player", true);
        moveAction = playerMap.FindAction("Move", true);
        jumpAction = playerMap.FindAction("Jump", true);
        attackAction = playerMap.FindAction("Attack", true);
        dashAction = playerMap.FindAction("Sprint", true);
        playerMap.Enable();
    }

    private void OnDisable()
    {
        playerMap.Disable();
    }

    private void Update()
    {
        Move = moveAction.ReadValue<Vector2>();
        JumpReleased = jumpAction.WasReleasedThisFrame();

        if (jumpAction.WasPressedThisFrame()) jumpPressedAt = Time.time;
        if (attackAction.WasPressedThisFrame()) attackPressedAt = Time.time;
        if (dashAction.WasPressedThisFrame()) dashPressedAt = Time.time;
    }
}
