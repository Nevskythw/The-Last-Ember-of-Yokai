using System;
using TMPro;
using UnityEngine;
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
            if (entry.button != null)
                entry.button.onClick.AddListener(() => StartRebind(entry));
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
            if (entry.button != null)
                entry.button.onClick.RemoveAllListeners();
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

        rebindAction = new InputAction(
            "Key Rebind",
            InputActionType.PassThrough,
            "<Keyboard>/*"
        );

        rebindOperation = rebindAction.PerformInteractiveRebinding()
            .WithControlsHavingToMatchPath("<Keyboard>")
            .WithCancelingThrough("<Keyboard>/escape")
            .OnComplete(operation =>
            {
                string path = operation.selectedControl.path;
                string newKey = path.Substring(path.LastIndexOf('/') + 1);

                if (IsKeyAlreadyUsed(newKey, currentEntry))
                {
                    currentEntry.keyText.text = "IN USE";
                }
                else
                {
                    KeybindSettings.SetKey(currentEntry.actionName, newKey);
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

    private bool IsKeyAlreadyUsed(string key, KeybindEntry ignoredEntry)
    {
        foreach (KeybindEntry entry in keybinds)
        {
            if (entry == ignoredEntry)
                continue;

            if (GetKey(entry.actionName) == key)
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

    private void RestoreDefaults()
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

        string key = GetKey(entry.actionName);

        entry.keyText.text = InputControlPath.ToHumanReadableString(
            "<Keyboard>/" + key,
            InputControlPath.HumanReadableStringOptions.OmitDevice
        ).ToUpper();
    }

    private string GetKey(string action)
    {
        return action switch
        {
            "Up" => KeybindSettings.Up,
            "Down" => KeybindSettings.Down,
            "Left" => KeybindSettings.Left,
            "Right" => KeybindSettings.Right,
            "Jump" => KeybindSettings.Jump,
            "Dash" => KeybindSettings.Dash,
            _ => ""
        };
    }
}
