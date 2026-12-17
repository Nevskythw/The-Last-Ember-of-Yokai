using UnityEngine;
using UnityEngine.InputSystem;

public class AkariInputReader : MonoBehaviour
{
    public Vector2 MoveInput { get; private set; }
    public bool JumpHeld { get; private set; }
    public bool LightAttackHeld => lightAttackAction != null && lightAttackAction.IsPressed();

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction dashAction;
    private InputAction lightAttackAction;
    private InputAction heavyAttackAction;
    private InputAction wispFlameAction;
    private InputAction soulRendAction;

    private bool jumpPressed;
    private bool jumpReleased;
    private bool dashPressed;
    private bool lightAttackPressed;
    private bool heavyAttackPressed;
    private bool wispFlamePressed;
    private bool soulRendPressed;
    private bool passingReaperPressed;
    private bool suppressDashPress;

    private void Awake()
    {
        moveAction = new InputAction("Move", InputActionType.Value);

        moveAction.AddCompositeBinding("2DVector")
            .With("Up", KeybindSettings.Up)
            .With("Down", KeybindSettings.Down)
            .With("Left", KeybindSettings.Left)
            .With("Right", KeybindSettings.Right);

        moveAction.AddBinding("<Gamepad>/leftStick");
        moveAction.AddBinding("<Gamepad>/dpad");

        jumpAction = new InputAction("Jump", InputActionType.Button);
        jumpAction.AddBinding(KeybindSettings.Jump);
        jumpAction.AddBinding("<Gamepad>/buttonSouth");

        jumpAction.started += OnJumpStarted;
        jumpAction.canceled += OnJumpCanceled;

        dashAction = new InputAction("Dash", InputActionType.Button);
        dashAction.AddBinding(KeybindSettings.Dash);
        dashAction.AddBinding("<Gamepad>/rightShoulder");

        dashAction.started += OnDashStarted;

        lightAttackAction = new InputAction("LightAttack", InputActionType.Button);
        lightAttackAction.AddBinding(KeybindSettings.LightAttack);
        lightAttackAction.AddBinding("<Gamepad>/buttonWest");

        lightAttackAction.started += OnLightAttackStarted;

        heavyAttackAction = new InputAction("HeavyAttack", InputActionType.Button);
        heavyAttackAction.AddBinding(KeybindSettings.HeavyAttack);
        heavyAttackAction.AddBinding("<Gamepad>/buttonNorth");

        heavyAttackAction.started += OnHeavyAttackStarted;

        wispFlameAction = new InputAction("WispFlame", InputActionType.Button);
        wispFlameAction.AddBinding(KeybindSettings.WispFlame);

        wispFlameAction.started += OnWispFlameStarted;

        soulRendAction = new InputAction("SoulRend", InputActionType.Button);
        soulRendAction.AddBinding(KeybindSettings.SoulRend);

        soulRendAction.started += OnSoulRendStarted;
    }

    private void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
        dashAction.Enable();
        lightAttackAction.Enable();
        heavyAttackAction.Enable();
        wispFlameAction.Enable();
        soulRendAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
        dashAction.Disable();
        lightAttackAction.Disable();
        heavyAttackAction.Disable();
        wispFlameAction.Disable();
        soulRendAction.Disable();

        JumpHeld = false;
    }

    private void OnDestroy()
    {
        jumpAction.started -= OnJumpStarted;
        jumpAction.canceled -= OnJumpCanceled;
        dashAction.started -= OnDashStarted;
        lightAttackAction.started -= OnLightAttackStarted;
        heavyAttackAction.started -= OnHeavyAttackStarted;
        wispFlameAction.started -= OnWispFlameStarted;
        soulRendAction.started -= OnSoulRendStarted;

        moveAction.Dispose();
        jumpAction.Dispose();
        dashAction.Dispose();
        lightAttackAction.Dispose();
        heavyAttackAction.Dispose();
        wispFlameAction.Dispose();
        soulRendAction.Dispose();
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

        if (lightAttackAction.IsPressed())
            passingReaperPressed = true;
    }

    private void OnLightAttackStarted(InputAction.CallbackContext context)
    {
        lightAttackPressed = true;

        if (dashAction.IsPressed())
            passingReaperPressed = true;
    }

    private void OnHeavyAttackStarted(InputAction.CallbackContext context)
    {
        heavyAttackPressed = true;
    }

    private void OnWispFlameStarted(InputAction.CallbackContext context)
    {
        wispFlamePressed = true;
    }

    private void OnSoulRendStarted(InputAction.CallbackContext context)
    {
        soulRendPressed = true;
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
        if (passingReaperPressed || suppressDashPress)
        {
            dashPressed = false;
            suppressDashPress = false;
            return false;
        }

        bool pressed = dashPressed;
        dashPressed = false;
        return pressed;
    }

    public bool ConsumePassingReaperPressed()
    {
        bool pressed = passingReaperPressed;
        passingReaperPressed = false;

        if (pressed)
        {
            dashPressed = false;
            lightAttackPressed = false;
            suppressDashPress = true;
        }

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

    public bool ConsumeWispFlamePressed()
    {
        bool pressed = wispFlamePressed;
        wispFlamePressed = false;
        return pressed;
    }

    public bool ConsumeSoulRendPressed()
    {
        bool pressed = soulRendPressed;
        soulRendPressed = false;
        return pressed;
    }
}
