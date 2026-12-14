
using UnityEngine;
using UnityEngine.InputSystem;

public class AkariInputReader : MonoBehaviour
{
    public Vector2 MoveInput { get; private set; }
    public bool JumpHeld { get; private set; }

    private InputAction moveAction;
    private InputAction jumpAction;

    private bool jumpPressed;
    private bool jumpReleased;

    private void Awake()
    {
        moveAction = new InputAction(
            "Move",
            InputActionType.Value
        );

        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");

        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");

        moveAction.AddBinding("<Gamepad>/leftStick");
        moveAction.AddBinding("<Gamepad>/dpad");

        jumpAction = new InputAction(
            "Jump",
            InputActionType.Button
        );

        jumpAction.AddBinding("<Keyboard>/space");
        jumpAction.AddBinding("<Gamepad>/buttonSouth");

        jumpAction.started += OnJumpStarted;
        jumpAction.canceled += OnJumpCanceled;
    }

    private void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();

        JumpHeld = false;
    }

    private void OnDestroy()
    {
        jumpAction.started -= OnJumpStarted;
        jumpAction.canceled -= OnJumpCanceled;

        moveAction.Dispose();
        jumpAction.Dispose();
    }

    private void Update()
    {
        MoveInput = moveAction.ReadValue<Vector2>();
    }

    private void OnJumpStarted(InputAction.CallbackContext context)
    {
        JumpHeld = true;
        jumpPressed = true;
    }

    private void OnJumpCanceled(InputAction.CallbackContext context)
    {
        JumpHeld = false;
        jumpReleased = true;
    }

    public bool ConsumeJumpPressed()
    {
        bool pressed = jumpPressed;
        jumpPressed = false;
        return pressed;
    }

    public bool ConsumeJumpReleased()
    {
        bool released = jumpReleased;
        jumpReleased = false;
        return released;
    }
}
