using System;
using System.IO;
using UnityEngine;

[Serializable]
public class SaveData
{
    public int version = 1;
    public float playTime;
    public string savedAtUtc;
    public string sceneName = "MovementTest";
    public bool hasRespawn;
    public float respawnX;
    public float respawnY;
    public int health = 5;
    public int maxHealth = 5;
    public int deaths;
}

public static class SaveManager
{
    public const int SlotCount = 4;
    private const int MaxBackups = 3;

    public static int ActiveSlot { get; private set; } = -1;
    public static SaveData Current { get; private set; }

    private static string Dir => Path.Combine(Application.persistentDataPath, "Saves");
    private static string SlotPath(int slot) => Path.Combine(Dir, "slot" + slot + ".json");
    private static string BackupPath(int slot, int n) => Path.Combine(Dir, "slot" + slot + "_backup" + n + ".json");

    public static bool Exists(int slot) => File.Exists(SlotPath(slot));
    public static bool HasBackup(int slot) => File.Exists(BackupPath(slot, 1));

    public static SaveData Load(int slot)
    {
        try
        {
            return JsonUtility.FromJson<SaveData>(File.ReadAllText(SlotPath(slot)));
        }
        catch (Exception e)
        {
            Debug.LogWarning("Could not read save slot " + slot + ": " + e.Message);
            return null;
        }
    }

    public static void Save(int slot, SaveData data)
    {
        Directory.CreateDirectory(Dir);
        data.savedAtUtc = DateTime.UtcNow.ToString("o");

        if (Exists(slot))
            RotateBackups(slot);

        string path = SlotPath(slot);
        string temp = path + ".tmp";
        File.WriteAllText(temp, JsonUtility.ToJson(data, true));
        if (File.Exists(path))
            File.Delete(path);
        File.Move(temp, path);
    }

    public static void Delete(int slot)
    {
        File.Delete(SlotPath(slot));
        for (int n = 1; n <= MaxBackups; n++)
            File.Delete(BackupPath(slot, n));
    }

    // Restore the most recent backup and shift the older ones up
    public static bool Revert(int slot)
    {
        if (!HasBackup(slot))
            return false;

        File.Copy(BackupPath(slot, 1), SlotPath(slot), true);
        for (int n = 1; n < MaxBackups; n++)
        {
            string next = BackupPath(slot, n + 1);
            if (File.Exists(next))
                File.Copy(next, BackupPath(slot, n), true);
            else
                File.Delete(BackupPath(slot, n));
        }
        File.Delete(BackupPath(slot, MaxBackups));
        return true;
    }

    // ---- Sessions: which slot the running game belongs to ----

    public static void StartNewGame(int slot, string firstScene)
    {
        var data = new SaveData { sceneName = firstScene };
        Save(slot, data);
        ActiveSlot = slot;
        Current = data;
    }

    public static bool ContinueGame(int slot)
    {
        var data = Load(slot);
        if (data == null)
            return false;
        ActiveSlot = slot;
        Current = data;
        return true;
    }

    public static void SaveActive()
    {
        if (ActiveSlot >= 0 && Current != null)
            Save(ActiveSlot, Current);
    }

    public static void ClearSession()
    {
        ActiveSlot = -1;
        Current = null;
    }

    private static void RotateBackups(int slot)
    {
        for (int n = MaxBackups; n >= 2; n--)
        {
            string from = BackupPath(slot, n - 1);
            if (File.Exists(from))
                File.Copy(from, BackupPath(slot, n), true);
        }
        File.Copy(SlotPath(slot), BackupPath(slot, 1), true);
    }
}
