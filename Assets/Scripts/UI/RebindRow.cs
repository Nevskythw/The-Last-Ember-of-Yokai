using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class RebindRow : MonoBehaviour
{
    public static bool IsRebinding { get; private set; }
    public static event Action Changed;

    [SerializeField] private TMP_Text label;
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text valueText;

    public Button Button => button;

    private string part;
    private string group;
    private bool gamepad;
    private InputAction action;
    private int bindingIndex = -1;

    private InputActionRebindingExtensions.RebindingOperation operation;
    private InputActionMap rebindMap;
    private bool rebindMapWasEnabled;

    private static readonly Dictionary<string, string> GamepadNames = new Dictionary<string, string>
    {
        { "Button South", "A" },{ "Button East", "B" },{ "Button West", "X" },{ "Button North", "Y" },
        { "Left Shoulder", "LB" },{ "Right Shoulder", "RB" },
        { "Left Trigger", "LT" },{ "Right Trigger", "RT" },
        { "Left Stick Press", "L3" },{ "Right Stick Press", "R3" },
        { "Select", "Back" },{ "Back", "Back" }
    };

    public void Init(string labelText, string actionName, string partName, bool isGamepad)
    {
        part = partName;
        gamepad = isGamepad;
        group = isGamepad ? "Gamepad" : "Keyboard&Mouse";
        label.text = labelText;

        action = InputSystem.actions.FindAction("Player/" + actionName, false);
        bindingIndex = action != null ? FindBindingIndex() : -1;

        if (bindingIndex < 0)
        {
            gameObject.SetActive(false);
            return;
        }

        button.onClick.AddListener(StartRebind);
        Refresh();
    }

    private void OnEnable()
    {
        Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        Changed -= Refresh;

        // panel closed while waiting for a key: clean up
        if (operation != null)
        {
            operation.Dispose();
            operation = null;
            if (rebindMapWasEnabled)
                rebindMap.Enable();
            if (EventSystem.current != null)
                EventSystem.current.sendNavigationEvents = true;
            IsRebinding = false;
        }
    }

    private int FindBindingIndex()
    {
        for (int i = 0; i < action.bindings.Count; i++)
        {
            var b = action.bindings[i];
            if (b.isComposite)
                continue;
            if (!HasGroup(b.groups, group))
                continue;

            if (b.isPartOfComposite)
            {
                if (!string.Equals(b.name, part, StringComparison.OrdinalIgnoreCase))
                    continue;
            }
            else if (!string.IsNullOrEmpty(part))
            {
                continue;
            }
            return i;
        }
        return -1;
    }

    private void Refresh()
    {
        if (action == null || bindingIndex < 0)
            return;

        string path = action.bindings[bindingIndex].effectivePath;
        string text = InputControlPath.ToHumanReadableString(path, InputControlPath.HumanReadableStringOptions.OmitDevice);

        if (gamepad && GamepadNames.TryGetValue(text, out string nice))
            text = nice;
        valueText.text = text;
    }

    private void StartRebind()
    {
        if (IsRebinding)
            return;

        rebindMap = action.actionMap;
        rebindMapWasEnabled = rebindMap.enabled;
        rebindMap.Disable(); // an action must be disabled while rebinding

        IsRebinding = true;
        if (EventSystem.current != null)
            EventSystem.current.sendNavigationEvents = false;
        valueText.text = gamepad ? Localization.T("Press a button...") : Localization.T("Press a key...");

        string oldPath = action.bindings[bindingIndex].effectivePath;

        operation = action.PerformInteractiveRebinding(bindingIndex)
            .WithControlsHavingToMatchPath(gamepad ? "<Gamepad>" : "<Keyboard>")
            .WithControlsExcluding("<Keyboard>/anyKey")
            .WithExpectedControlType("Button")
            .WithCancelingThrough(gamepad ? "<Gamepad>/start" : "<Keyboard>/escape")
            .OnMatchWaitForAnother(.1f)
            .OnComplete(op => Finish(true, oldPath))
            .OnCancel(op => Finish(false, oldPath))
            .Start();
    }

    private void Finish(bool completed, string oldPath)
    {
        operation?.Dispose();
        operation = null;

        if (completed)
        {
            ResolveConflict(oldPath);
            SaveAndNotify();
        }

        if (rebindMapWasEnabled)
            rebindMap.Enable();
        Refresh();
        StartCoroutine(Release());
    }

    // If another action already uses this key, give it our old key (swap)
    private void ResolveConflict(string oldPath)
    {
        string newPath = action.bindings[bindingIndex].effectivePath;

        foreach (var other in action.actionMap.actions)
        {
            if (other.name == "Look") // shares the arrow keys with Move
                continue;

            for (int i = 0; i < other.bindings.Count; i++)
            {
                if (other == action && i == bindingIndex)
                    continue;

                var b = other.bindings[i];
                if (b.isComposite)
                    continue;
                if (!HasGroup(b.groups, group))
                    continue;
                if (b.effectivePath != newPath)
                    continue;

                other.ApplyBindingOverride(i, oldPath);
            }
        }
    }

    private IEnumerator Release()
    {
        // wait a moment so the key just pressed doesn't also click the button
        yield return new WaitForSecondsRealtime(.2f);
        if (EventSystem.current != null)
            EventSystem.current.sendNavigationEvents = true;
        IsRebinding = false;
    }

    public static void SaveAndNotify()
    {
        PlayerPrefs.SetString("Bindings", InputSystem.actions.SaveBindingOverridesAsJson());
        PlayerPrefs.Save();
        Changed?.Invoke();
    }

    public static bool HasGroup(string groups, string group)
    {
        foreach (string g in groups.Split(';'))
        {
            if (g == group)
                return true;
        }
        return false;
    }
}
