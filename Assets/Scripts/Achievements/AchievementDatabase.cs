using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AchievementData
{
    public string id;
    public string title;
    [TextArea] public string description;
    public Sprite icon;
    public bool hidden;
}

[CreateAssetMenu(fileName = "Achievements", menuName = "Game/Achievement Database")]
public class AchievementDatabase : ScriptableObject
{
    public List<AchievementData> achievements = new List<AchievementData>();

    public AchievementData Find(string id)
    {
        return achievements.Find(a => a.id == id);
    }

    [ContextMenu("Fill with default achievements")]
    private void FillDefaults()
    {
        var defaults = new[]
        {
            ("first_steps", "First Steps Into the Dark", "Leave the starting area and enter the world below."),
            ("twice_as_high", "Twice as High", "Obtain the double jump."),
            ("blink_and_gone", "Blink and Gone", "Acquire the air dash."),
            ("every_nook", "Every Nook and Cranny", "Reveal the entire map."),
            ("behind_the_curtain", "Behind the Curtain", "Discover a secret room hidden behind a false wall."),
            ("gatekeeper_falls", "The Gatekeeper Falls", "Defeat your first major boss."),
            ("untouchable", "Untouchable", "Defeat any boss without taking damage."),
            ("by_a_thread", "By a Thread", "Win a boss fight with only one point of health left."),
            ("field_researcher", "Field Researcher", "Record every creature in your journal."),
            ("swift_descent", "Swift Descent", "Finish the game in under five hours."),
            ("no_second_chances", "No Second Chances", "Complete the game without dying once.")
        };

        foreach (var d in defaults)
        {
            if (Find(d.Item1) != null) // keep icons already assigned
                continue;
            achievements.Add(new AchievementData { id = d.Item1, title = d.Item2, description = d.Item3 });
        }

#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }
}
