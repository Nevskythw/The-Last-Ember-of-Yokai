using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class KeybindUIController : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionAsset inputActionsAsset;

    private InputActionMap playerMap;

    [Serializable]
    public class KeybindEntry
    {
        public string actionName;
        public Button button;
        public TMP_Text keyText;

        [NonSerialized] public UnityAction clickListener;
    }

    [Header("Keybind Buttons")]
    [SerializeField] private KeybindEntry[] keybinds;

    [Header("Restore Defaults")]
    [SerializeField] private Button restoreDefaultsButton;

    private InputAction rebindAction;
    private InputActionRebindingExtensions.RebindingOperation rebindOperation;
    private KeybindEntry currentEntry;

    private void Awake()
    {
        if (inputActionsAsset == null)
        {
            Debug.LogError("KeybindUIController requires an InputActionAsset.", this);
            enabled = false;
            return;
        }

        playerMap = inputActionsAsset.FindActionMap("Player", throwIfNotFound: true);

        if (!playerMap.enabled)
        {
            KeybindSettings.LoadAndApplyOverrides(inputActionsAsset);
        }
    }

    private void OnEnable()
    {
        foreach (KeybindEntry entry in keybinds)
        {
            if (entry.button == null)
                continue;

            entry.clickListener = () => StartRebind(entry);
            entry.button.onClick.AddListener(entry.clickListener);
        }

        if (restoreDefaultsButton != null)
            restoreDefaultsButton.onClick.AddListener(RestoreDefaults);

        RefreshAllLabels();
    }

    private void OnDisable()
    {
        CancelRebind();

        foreach (KeybindEntry entry in keybinds)
        {
            if (entry.button != null && entry.clickListener != null)
                entry.button.onClick.RemoveListener(entry.clickListener);
        }

        if (restoreDefaultsButton != null)
            restoreDefaultsButton.onClick.RemoveListener(RestoreDefaults);
    }

    private string GetBindingId(string action)
    {
        return action switch
        {
            "Up" => "e2062cb9-1b15-46a2-838c-2f8d72a0bdd9",
            "Down" => "6add727b-3bbd-4477-9071-a1bcb46dbaf6",
            "Left" => "5f1d6316-91fe-4378-bb95-d8db09e922cf",
            "Right" => "3147a127-a55e-46a3-9a4f-1e40b4396de1",
            "Jump" => "eb40bb66-4559-4dfa-9a2f-820438abb426",
            "Dash" => "f2e9ba44-c423-42a7-ad56-f20975884794",
            "LightAttack" => "05f6913d-c316-48b2-a6bb-e225f14c7960",
            "HeavyAttack" => "36e52cba-0905-478e-a818-f4bfcb9f3b9a",
            "WispFlame" => "1534dc16-a6aa-499d-9c3a-22b47347b52a",
            "SoulRend" => "cbac6039-9c09-46a1-b5f2-4e5124ccb5ed",
            "WallCling" => "19e06cf9-a717-4db1-9fbf-f987236b29f5",
            _ => null
        };
    }

    private void StartRebind(KeybindEntry entry)
    {
        if (entry == null || entry.keyText == null || playerMap == null)
            return;

        if (rebindOperation != null)
            CancelRebind();

        if (GetBindingId(entry.actionName) == null)
        {
            Debug.LogWarning(
                $"No Player binding is configured for '{entry.actionName}'.",
                this
            );
            RefreshLabel(entry);
            return;
        }

        currentEntry = entry;
        entry.keyText.text = "PRESS A KEY";

        rebindAction = new InputAction("Key Rebind", InputActionType.PassThrough);
        rebindAction.AddBinding("<Keyboard>/*");

        if (entry.actionName == "LightAttack" ||
            entry.actionName == "HeavyAttack")
        {
            rebindAction.AddBinding("<Mouse>/leftButton");
            rebindAction.AddBinding("<Mouse>/rightButton");
        }

        rebindOperation = rebindAction.PerformInteractiveRebinding()
            .WithCancelingThrough("<Keyboard>/escape")
            .OnComplete(operation =>
            {
                KeybindEntry completedEntry = currentEntry;
                InputControl selectedControl = operation.selectedControl;
                string newBinding = null;

                if (selectedControl != null && selectedControl.device != null)
                {
                    string deviceLayout = selectedControl.device.layout;
                    string devicePath = selectedControl.device.path;
                    string controlPath = selectedControl.path;

                    if (!string.IsNullOrEmpty(deviceLayout) &&
                        !string.IsNullOrEmpty(devicePath) &&
                        !string.IsNullOrEmpty(controlPath) &&
                        controlPath.StartsWith(
                            devicePath + "/",
                            StringComparison.OrdinalIgnoreCase))
                    {
                        // Convert "/Keyboard/p" to "<Keyboard>/p".
                        newBinding =
                            $"<{deviceLayout}>{controlPath.Substring(devicePath.Length)}";
                    }
                }

                if (completedEntry == null)
                {
                    FinishRebind();
                    return;
                }

                if (string.IsNullOrEmpty(newBinding) ||
                    !IsKeyboardMousePath(newBinding) ||
                    IsBindingAlreadyUsed(newBinding, completedEntry))
                {
                    completedEntry.keyText.text = "IN USE";
                    FinishRebind();
                    return;
                }

                string bindingId = GetBindingId(completedEntry.actionName);

                bool saved = bindingId != null &&
                    KeybindSettings.SaveBindingOverride(
                        playerMap,
                        bindingId,
                        KeybindSettings.KeyboardMouseCategory,
                        newBinding
                    );

                if (!saved)
                {
                    RefreshLabel(completedEntry);
                    FinishRebind();
                    return;
                }

                // Keep the existing UI label source and legacy callers synchronized.
                KeybindSettings.SetKey(completedEntry.actionName, newBinding);
                RefreshLabel(completedEntry);
                FinishRebind();
            })
            .OnCancel(operation =>
            {
                if (currentEntry != null)
                    RefreshLabel(currentEntry);

                FinishRebind();
            });

        rebindOperation.Start();
    }

    private bool IsBindingAlreadyUsed(
    string bindingPath,
    KeybindEntry ignoredEntry)
    {
        if (playerMap == null ||
            ignoredEntry == null ||
            !Guid.TryParse(
                GetBindingId(ignoredEntry.actionName),
                out Guid ignoredBindingId) ||
            !IsKeyboardMousePath(bindingPath))
        {
            // Treat an unresolvable target or non-Keyboard/Mouse path as invalid.
            return true;
        }

        var bindings = playerMap.bindings;

        for (int i = 0; i < bindings.Count; i++)
        {
            InputBinding binding = bindings[i];

            if (binding.id == ignoredBindingId || binding.isComposite)
                continue;

            string effectivePath = binding.effectivePath;

            if (string.IsNullOrEmpty(effectivePath) ||
                !IsKeyboardMousePath(effectivePath))
            {
                continue;
            }

            if (string.Equals(
                    effectivePath,
                    bindingPath,
                    StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsKeyboardMousePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return false;

        try
        {
            string layout = InputControlPath.TryGetDeviceLayout(path);

            return !string.IsNullOrEmpty(layout) &&
                (InputSystem.IsFirstLayoutBasedOnSecond(layout, "Keyboard") ||
                 InputSystem.IsFirstLayoutBasedOnSecond(layout, "Mouse"));
        }
        catch
        {
            return false;
        }
    }

    private void FinishRebind()
    {
        rebindOperation?.Dispose();
        rebindOperation = null;

        rebindAction?.Dispose();
        rebindAction = null;

        currentEntry = null;
    }

    private void CancelRebind()
    {
        if (rebindOperation != null)
            rebindOperation.Cancel();
    }

    public void RestoreDefaults()
    {
        CancelRebind();

        if (playerMap == null)
            return;

        bool restored = KeybindSettings.RestoreKeyboardMouseDefaults(playerMap);

        if (!restored)
        {
            Debug.LogWarning(
                "Could not restore Keyboard/Mouse binding defaults.",
                this
            );
            return;
        }

        KeybindSettings.RestoreDefaults();

        foreach (KeybindEntry entry in keybinds)
        {
            if (entry != null)
                RefreshLabel(entry);
        }
    }

    private void RefreshAllLabels()
    {
        foreach (KeybindEntry entry in keybinds)
            RefreshLabel(entry);
    }

    private void RefreshLabel(KeybindEntry entry)
    {
        if (entry.keyText == null)
            return;

        entry.keyText.text = InputControlPath.ToHumanReadableString(
            GetBinding(entry.actionName),
            InputControlPath.HumanReadableStringOptions.OmitDevice
        ).ToUpper();
    }

    private string GetBinding(string action)
    {
        return action switch
        {
            "Up" => KeybindSettings.Up,
            "Down" => KeybindSettings.Down,
            "Left" => KeybindSettings.Left,
            "Right" => KeybindSettings.Right,
            "Jump" => KeybindSettings.Jump,
            "Dash" => KeybindSettings.Dash,
            "LightAttack" => KeybindSettings.LightAttack,
            "HeavyAttack" => KeybindSettings.HeavyAttack,
            "WispFlame" => KeybindSettings.WispFlame,
            "SoulRend" => KeybindSettings.SoulRend,
            "WallCling" => KeybindSettings.WallCling,
            _ => ""
        };
    }
}
