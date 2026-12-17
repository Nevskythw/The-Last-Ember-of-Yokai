using UnityEngine;
using UnityEngine.InputSystem;

public class AkariInputReader : MonoBehaviour
{
    public Vector2 MoveInput { get; private set; }
    public bool JumpHeld { get; private set; }
    public bool LightAttackHeld => !IsGamePaused && !suppressLightAttackUntilRelease &&
                                   lightAttackAction != null && lightAttackAction.IsPressed();

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction dashAction;
    private InputAction lightAttackAction;
    private InputAction heavyAttackAction;
    private InputAction wispFlameAction;
    private InputAction soulRendAction;

    private AkariSpiritStep spiritStep;

    private bool jumpPressed;
    private bool jumpReleased;
    private bool dashPressed;
    private bool lightAttackPressed;
    private bool heavyAttackPressed;
    private bool wispFlamePressed;
    private bool soulRendPressed;
    private bool passingReaperPressed;
    private bool suppressLightAttackUntilRelease;

    private bool IsGamePaused => Time.timeScale == 0f;

    private void Awake()
    {
        if (spiritStep == null)
            spiritStep = GetComponent<AkariSpiritStep>();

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
        lightAttackAction.canceled += OnLightAttackCanceled;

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
        lightAttackAction.canceled -= OnLightAttackCanceled;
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
        if (IsGamePaused)
        {
            MoveInput = Vector2.zero;
            ClearBufferedInputs();
            return;
        }

        MoveInput = moveAction.ReadValue<Vector2>();
    }

    private void ClearBufferedInputs()
    {
        if (lightAttackAction != null && lightAttackAction.IsPressed())
            suppressLightAttackUntilRelease = true;

        JumpHeld = false;

        jumpPressed = false;
        jumpReleased = false;
        dashPressed = false;
        lightAttackPressed = false;
        heavyAttackPressed = false;
        wispFlamePressed = false;
        soulRendPressed = false;
        passingReaperPressed = false;
    }

    private void OnJumpStarted(InputAction.CallbackContext context)
    {
        if (IsGamePaused)
            return;

        JumpHeld = true;
        jumpPressed = true;
    }

    private void OnJumpCanceled(InputAction.CallbackContext context)
    {
        JumpHeld = false;

        if (IsGamePaused)
            return;

        jumpReleased = true;
    }

    private void OnDashStarted(InputAction.CallbackContext context)
    {
        if (IsGamePaused)
            return;

        dashPressed = true;
    }

    private void OnLightAttackStarted(InputAction.CallbackContext context)
    {
        if (IsGamePaused)
            return;

        if (dashPressed || (spiritStep != null && spiritStep.IsDashing))
        {
            passingReaperPressed = true;
            return;
        }

        lightAttackPressed = true;
    }

    private void OnLightAttackCanceled(InputAction.CallbackContext context)
    {
        suppressLightAttackUntilRelease = false;
    }

    private void OnHeavyAttackStarted(InputAction.CallbackContext context)
    {
        if (IsGamePaused)
            return;

        heavyAttackPressed = true;
    }

    private void OnWispFlameStarted(InputAction.CallbackContext context)
    {
        if (IsGamePaused)
            return;

        wispFlamePressed = true;
    }

    private void OnSoulRendStarted(InputAction.CallbackContext context)
    {
        if (IsGamePaused)
            return;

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
        bool pressed = dashPressed;
        dashPressed = false;
        return pressed;
    }

    public bool ConsumePassingReaperPressed()
    {
        bool pressed = passingReaperPressed;
        passingReaperPressed = false;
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
