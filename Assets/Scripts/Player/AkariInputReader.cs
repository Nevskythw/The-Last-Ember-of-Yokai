using UnityEngine;
using UnityEngine.InputSystem;

public class AkariInputReader : MonoBehaviour
{
    public Vector2 MoveInput { get; private set; }
    public bool JumpHeld { get; private set; }

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction dashAction;
    private InputAction lightAttackAction;
    private InputAction heavyAttackAction;

    private bool jumpPressed;
    private bool jumpReleased;
    private bool dashPressed;
    private bool lightAttackPressed;
    private bool heavyAttackPressed;

    private void Awake()
    {
        moveAction = new InputAction("Move", InputActionType.Value);

        moveAction.AddCompositeBinding("2DVector")
            .With("Up", $"<Keyboard>/{KeybindSettings.Up}")
            .With("Down", $"<Keyboard>/{KeybindSettings.Down}")
            .With("Left", $"<Keyboard>/{KeybindSettings.Left}")
            .With("Right", $"<Keyboard>/{KeybindSettings.Right}");

        moveAction.AddBinding("<Gamepad>/leftStick");
        moveAction.AddBinding("<Gamepad>/dpad");

        jumpAction = new InputAction("Jump", InputActionType.Button);
        jumpAction.AddBinding($"<Keyboard>/{KeybindSettings.Jump}");
        jumpAction.AddBinding("<Gamepad>/buttonSouth");

        jumpAction.started += OnJumpStarted;
        jumpAction.canceled += OnJumpCanceled;

        dashAction = new InputAction("Dash", InputActionType.Button);
        dashAction.AddBinding($"<Keyboard>/{KeybindSettings.Dash}");
        dashAction.AddBinding("<Gamepad>/rightShoulder");

        dashAction.started += OnDashStarted;

        lightAttackAction = new InputAction("LightAttack", InputActionType.Button);
        lightAttackAction.AddBinding("<Mouse>/leftButton");
        lightAttackAction.AddBinding("<Gamepad>/buttonWest");

        lightAttackAction.started += OnLightAttackStarted;

        heavyAttackAction = new InputAction("HeavyAttack", InputActionType.Button);
        heavyAttackAction.AddBinding("<Mouse>/rightButton");
        heavyAttackAction.AddBinding("<Gamepad>/buttonNorth");

        heavyAttackAction.started += OnHeavyAttackStarted;
    }

    private void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
        dashAction.Enable();
        lightAttackAction.Enable();
        heavyAttackAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
        dashAction.Disable();
        lightAttackAction.Disable();
        heavyAttackAction.Disable();

        JumpHeld = false;
    }

    private void OnDestroy()
    {
        jumpAction.started -= OnJumpStarted;
        jumpAction.canceled -= OnJumpCanceled;
        dashAction.started -= OnDashStarted;
        lightAttackAction.started -= OnLightAttackStarted;
        heavyAttackAction.started -= OnHeavyAttackStarted;

        moveAction.Dispose();
        jumpAction.Dispose();
        dashAction.Dispose();
        lightAttackAction.Dispose();
        heavyAttackAction.Dispose();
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

    private void OnDashStarted(InputAction.CallbackContext context)
    {
        dashPressed = true;
    }

    private void OnLightAttackStarted(InputAction.CallbackContext context)
    {
        lightAttackPressed = true;
    }

    private void OnHeavyAttackStarted(InputAction.CallbackContext context)
    {
        heavyAttackPressed = true;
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

    public bool ConsumeDashPressed()
    {
        bool pressed = dashPressed;
        dashPressed = false;
        return pressed;
    }

    public bool ConsumeLightAttackPressed()
    {
        bool pressed = lightAttackPressed;
        lightAttackPressed = false;
        return pressed;
    }

    public bool ConsumeHeavyAttackPressed()
    {
        bool pressed = heavyAttackPressed;
        heavyAttackPressed = false;
        return pressed;
    }
}
