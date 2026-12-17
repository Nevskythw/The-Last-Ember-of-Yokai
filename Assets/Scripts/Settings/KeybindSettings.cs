using UnityEngine;

public static class KeybindSettings
{
    private const string UpKey = "Keybind_Up";
    private const string DownKey = "Keybind_Down";
    private const string LeftKey = "Keybind_Left";
    private const string RightKey = "Keybind_Right";
    private const string JumpKey = "Keybind_Jump";
    private const string DashKey = "Keybind_Dash";
    private const string LightAttackKey = "Keybind_LightAttack";
    private const string HeavyAttackKey = "Keybind_HeavyAttack";
    private const string WispFlameKey = "Keybind_WispFlame";
    private const string SoulRendKey = "Keybind_SoulRend";

    public static string Up => PlayerPrefs.GetString(UpKey, "<Keyboard>/w");
    public static string Down => PlayerPrefs.GetString(DownKey, "<Keyboard>/s");
    public static string Left => PlayerPrefs.GetString(LeftKey, "<Keyboard>/a");
    public static string Right => PlayerPrefs.GetString(RightKey, "<Keyboard>/d");
    public static string Jump => PlayerPrefs.GetString(JumpKey, "<Keyboard>/space");
    public static string Dash => PlayerPrefs.GetString(DashKey, "<Keyboard>/leftShift");

    public static string LightAttack => PlayerPrefs.GetString(LightAttackKey, "<Mouse>/leftButton");
    public static string HeavyAttack => PlayerPrefs.GetString(HeavyAttackKey, "<Mouse>/rightButton");
    public static string WispFlame => PlayerPrefs.GetString(WispFlameKey, "<Keyboard>/q");
    public static string SoulRend => PlayerPrefs.GetString(SoulRendKey, "<Keyboard>/e");

    public static void SetKey(string action, string bindingPath)
    {
        string preference = action switch
        {
            "Up" => UpKey,
            "Down" => DownKey,
            "Left" => LeftKey,
            "Right" => RightKey,
            "Jump" => JumpKey,
            "Dash" => DashKey,
            "LightAttack" => LightAttackKey,
            "HeavyAttack" => HeavyAttackKey,
            "WispFlame" => WispFlameKey,
            "SoulRend" => SoulRendKey,
            _ => null
        };

        if (preference == null)
            return;

        PlayerPrefs.SetString(preference, bindingPath);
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
        PlayerPrefs.DeleteKey(LightAttackKey);
        PlayerPrefs.DeleteKey(HeavyAttackKey);
        PlayerPrefs.DeleteKey(WispFlameKey);
        PlayerPrefs.DeleteKey(SoulRendKey);

        PlayerPrefs.Save();
    }
}
