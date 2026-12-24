using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class AchievementEntry
{
    public string id;
    public string unlockedAtUtc;
}
[Serializable]
public class AchievementFile
{
    public List<AchievementEntry> entries = new List<AchievementEntry>();
}

public static class AchievementManager
{
    public static event Action<AchievementData> Unlocked;

    private static AchievementDatabase database;
    private static AchievementFile file = new AchievementFile();
    private static readonly HashSet<string> unlockedIds = new HashSet<string>();

    private static string FilePath => Path.Combine(Application.persistentDataPath, "achievements.json");

    public static AchievementDatabase Database => database;
    public static int UnlockedCount => unlockedIds.Count;
    public static int TotalCount => database != null ? database.achievements.Count : 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        database = Resources.Load<AchievementDatabase>("Achievements");
        Load();
    }

    public static bool IsUnlocked(string id) => unlockedIds.Contains(id);

    public static void Unlock(string id)
    {
        if (database == null)
            return;

        var data = database.Find(id);
        if (data == null)
        {
            Debug.LogWarning("Unknown achievement id: " + id);
            return;
        }

        if (!unlockedIds.Add(id)) // already unlocked
            return;

        file.entries.Add(new AchievementEntry { id = id, unlockedAtUtc = DateTime.UtcNow.ToString("o") });
        Save();
        Unlocked?.Invoke(data);
    }

    public static void ResetAll()
    {
        unlockedIds.Clear();
        file.entries.Clear();
        Save();
    }

    // ---- Hooks for systems that don't exist yet ----

    public static void OnAbilityUnlocked(string ability)
    {
        if (ability == "doubleJump")
            Unlock("twice_as_high");
        if (ability == "airDash")
            Unlock("blink_and_gone");
    }

    public static void OnMapProgress(float percent)
    {
        if (percent >= 1f)
            Unlock("every_nook");
    }

    public static void OnJournalProgress(int recorded, int total)
    {
        if (total > 0 && recorded >= total)
            Unlock("field_researcher");
    }

    public static void OnBossDefeated(bool isFirstMajorBoss, int damageTaken, int healthLeft)
    {
        if (isFirstMajorBoss)
            Unlock("gatekeeper_falls");
        if (damageTaken == 0)
            Unlock("untouchable");
        if (healthLeft <= 10)
            Unlock("by_a_thread");
    }

    public static void OnGameCompleted(SaveData save)
    {
        if (save == null)
            return;
        if (save.playTime < 5f * 3600f)
            Unlock("swift_descent");
        if (save.deaths == 0)
            Unlock("no_second_chances");
    }

    // ---- Saving ----

    private static void Load()
    {
        unlockedIds.Clear();
        file = new AchievementFile();

        try
        {
            if (File.Exists(FilePath))
                file = JsonUtility.FromJson<AchievementFile>(File.ReadAllText(FilePath)) ?? new AchievementFile();
        }
        catch (Exception e)
        {
            Debug.LogWarning("Could not read achievements: " + e.Message);
        }

        foreach (var entry in file.entries)
            unlockedIds.Add(entry.id);
    }

    private static void Save()
    {
        try
        {
            File.WriteAllText(FilePath, JsonUtility.ToJson(file, true));
        }
        catch (Exception e)
        {
            Debug.LogWarning("Could not save achievements: " + e.Message);
        }
    }
}
