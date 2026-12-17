using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class KeybindUIController : MonoBehaviour
{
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

    private void StartRebind(KeybindEntry entry)
    {
        if (rebindOperation != null)
            CancelRebind();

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
                string newBinding = operation.selectedControl.path;

                if (IsBindingAlreadyUsed(newBinding, currentEntry))
                {
                    currentEntry.keyText.text = "IN USE";
                }
                else
                {
                    KeybindSettings.SetKey(currentEntry.actionName, newBinding);
                    RefreshLabel(currentEntry);
                }

                FinishRebind();
            })
            .OnCancel(operation =>
            {
                RefreshLabel(currentEntry);
                FinishRebind();
            });

        rebindOperation.Start();
    }

    private bool IsBindingAlreadyUsed(string bindingPath, KeybindEntry ignoredEntry)
    {
        foreach (KeybindEntry entry in keybinds)
        {
            if (entry == ignoredEntry)
                continue;

            if (GetBinding(entry.actionName) == bindingPath)
                return true;
        }

        return false;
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
        KeybindSettings.RestoreDefaults();
        RefreshAllLabels();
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
            _ => ""
        };
    }
}
