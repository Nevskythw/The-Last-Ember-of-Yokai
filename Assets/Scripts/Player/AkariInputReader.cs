using UnityEngine;
using UnityEngine.InputSystem;

public class AkariInputReader : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionAsset inputActionsAsset;

    public Vector2 MoveInput { get; private set; }
    public bool JumpHeld { get; private set; }

    public bool LightAttackHeld => !IsGamePaused && !suppressLightAttackUntilRelease && lightAttackAction != null && lightAttackAction.IsPressed();

    private InputActionMap playerMap;

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction dashAction;
    private InputAction lightAttackAction;
    private InputAction heavyAttackAction;
    private InputAction wispFlameAction;
    private InputAction soulRendAction;
    private InputAction wallClingAction;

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
    public bool WallClingHeld => !IsGamePaused && wallClingAction != null && wallClingAction.IsPressed();

    private void Awake()
    {
        if (inputActionsAsset == null)
        {
            Debug.LogError("AkariInputReader requires an InputActionAsset reference.", this);

            enabled = false;
            return;
        }

        playerMap = inputActionsAsset.FindActionMap("Player", throwIfNotFound: true);

        if (!KeybindSettings.LoadAndApplyOverrides(inputActionsAsset))
        {
            Debug.LogWarning("Player overrides could not be fully loaded; check the KeybindSettings logs.", this);
        }

        moveAction = playerMap.FindAction("Move", throwIfNotFound: true);
        jumpAction = playerMap.FindAction("Jump", throwIfNotFound: true);
        dashAction = playerMap.FindAction("Dash", throwIfNotFound: true);
        lightAttackAction = playerMap.FindAction("LightAttack", throwIfNotFound: true);
        heavyAttackAction = playerMap.FindAction("HeavyAttack", throwIfNotFound: true);
        wispFlameAction = playerMap.FindAction("WispFlame", throwIfNotFound: true);
        soulRendAction = playerMap.FindAction("SoulRend", throwIfNotFound: true);
        wallClingAction = playerMap.FindAction("WallCling", throwIfNotFound: true);

        spiritStep = GetComponent<AkariSpiritStep>();

        jumpAction.started += OnJumpStarted;
        jumpAction.canceled += OnJumpCanceled;

        dashAction.started += OnDashStarted;

        lightAttackAction.started += OnLightAttackStarted;
        lightAttackAction.canceled += OnLightAttackCanceled;

        heavyAttackAction.started += OnHeavyAttackStarted;
        wispFlameAction.started += OnWispFlameStarted;
        soulRendAction.started += OnSoulRendStarted;
    }

    private void OnEnable()
    {
        if (playerMap != null)
            playerMap.Enable();
    }

    private void OnDisable()
    {
        if (playerMap != null)
            playerMap.Disable();

        MoveInput = Vector2.zero;
        JumpHeld = false;

        ClearBufferedFlags();
        suppressLightAttackUntilRelease = false;
    }

    private void OnDestroy()
    {
        if (jumpAction != null)
        {
            jumpAction.started -= OnJumpStarted;
            jumpAction.canceled -= OnJumpCanceled;
        }

        if (dashAction != null)
            dashAction.started -= OnDashStarted;

        if (lightAttackAction != null)
        {
            lightAttackAction.started -= OnLightAttackStarted;
            lightAttackAction.canceled -= OnLightAttackCanceled;
        }

        if (heavyAttackAction != null)
            heavyAttackAction.started -= OnHeavyAttackStarted;

        if (wispFlameAction != null)
            wispFlameAction.started -= OnWispFlameStarted;

        if (soulRendAction != null)
            soulRendAction.started -= OnSoulRendStarted;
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
        ClearBufferedFlags();
    }

    private void ClearBufferedFlags()
    {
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