using UnityEngine;

public static class KeybindSettings
{
    private const string UpKey = "Keybind_Up";
    private const string DownKey = "Keybind_Down";
    private const string LeftKey = "Keybind_Left";
    private const string RightKey = "Keybind_Right";
    private const string JumpKey = "Keybind_Jump";
    private const string DashKey = "Keybind_Dash";

    public static string Up => PlayerPrefs.GetString(UpKey, "w");
    public static string Down => PlayerPrefs.GetString(DownKey, "s");
    public static string Left => PlayerPrefs.GetString(LeftKey, "a");
    public static string Right => PlayerPrefs.GetString(RightKey, "d");
    public static string Jump => PlayerPrefs.GetString(JumpKey, "space");
    public static string Dash => PlayerPrefs.GetString(DashKey, "leftShift");

    public static void SetKey(string action, string key)
    {
        string preference = action switch
        {
            "Up" => UpKey,
            "Down" => DownKey,
            "Left" => LeftKey,
            "Right" => RightKey,
            "Jump" => JumpKey,
            "Dash" => DashKey,
            _ => null
        };

        if (preference == null)
            return;

        PlayerPrefs.SetString(preference, key);
        PlayerPrefs.Save();
    }

    public static void RestoreDefaults()
    {
        PlayerPrefs.DeleteKey(UpKey);
        PlayerPrefs.DeleteKey(DownKey);
        PlayerPrefs.DeleteKey(LeftKey);
        PlayerPrefs.DeleteKey(RightKey);
        PlayerPrefs.DeleteKey(JumpKey);
        PlayerPrefs.DeleteKey(DashKey);

        PlayerPrefs.Save();
    }
}
