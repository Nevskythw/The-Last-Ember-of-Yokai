using UnityEngine;
using UnityEngine.InputSystem;

public class RebindPanel : MonoBehaviour
{
    [SerializeField] private bool gamepad;
    [SerializeField] private RebindRow rowPrefab;
    [SerializeField] private Transform content;

    private static readonly (string label, string action, string part)[] KeyboardEntries =
    {
        ("Move Up", "Move", "Up"), ("Move Down", "Move", "Down"),
        ("Move Left", "Move", "Left"), ("Move Right", "Move", "Right"),
        ("Jump", "Jump", ""), ("Attack", "Attack", ""), ("Sprint / Dash", "Sprint", ""),
        ("Bind", "Bind", ""), ("Needolin", "Needolin", ""), ("Skill", "Skill", ""),
        ("Harpoon", "Harpoon", ""), ("Quick Map", "QuickMap", ""), ("Map", "Map", ""),
        ("Inventory", "Inventory", ""), ("Crest", "Crest", ""), ("Journal", "Journal", ""),
        ("Task", "Task", ""), ("Challenge", "Challenge", ""), ("Pause", "Pause", "")
    };

    private static readonly (string label, string action, string part)[] GamepadEntries =
    {
        ("Jump", "Jump", ""), ("Attack", "Attack", ""), ("Sprint / Dash", "Sprint", ""),
        ("Bind", "Bind", ""), ("Needolin", "Needolin", ""), ("Skill", "Skill", ""),
        ("Harpoon", "Harpoon", ""), ("Quick Map", "QuickMap", ""),
        ("Inventory", "Inventory", ""), ("Challenge", "Challenge", "")
    };

    private void Awake()
    {
        var entries = gamepad ? GamepadEntries : KeyboardEntries;
        GameObject first = null;

        foreach (var e in entries)
        {
            var row = Instantiate(rowPrefab, content);
            row.Init(Localization.T(e.label), e.action, e.part, gamepad);

            if (first == null && row.gameObject.activeSelf)
                first = row.Button.gameObject;
        }

        if (first != null && TryGetComponent(out MenuPanel panel))
            panel.SetFirstSelected(first);
    }

    // hook up to the "Reset to Default" button
    public void ResetToDefault()
    {
        string group = gamepad ? "Gamepad" : "Keyboard&Mouse";
        var map = InputSystem.actions.FindActionMap("Player");

        foreach (var action in map.actions)
        {
            for (int i = 0; i < action.bindings.Count; i++)
            {
                if (RebindRow.HasGroup(action.bindings[i].groups, group))
                    action.RemoveBindingOverride(i);
            }
        }

        RebindRow.SaveAndNotify();
    }
}
