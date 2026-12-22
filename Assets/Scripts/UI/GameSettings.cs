using UnityEngine;

public static class GameSettings
{
    private const string VolumeKey = "MasterVolume";
    private const string FullscreenKey = "Fullscreen";

    public static float Volume { get; private set; } = 1f;
    public static bool Fullscreen { get; private set; } = true;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        Volume = PlayerPrefs.GetFloat(VolumeKey, 1f);
        Fullscreen = PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 1;
        Apply();
    }

    public static void SetVolume(float value)
    {
        Volume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(VolumeKey, Volume);
        Apply();
    }

    public static void SetFullscreen(bool value)
    {
        Fullscreen = value;
        PlayerPrefs.SetInt(FullscreenKey, value ? 1 : 0);
        Apply();
    }

    private static void Apply()
    {
        AudioListener.volume = Volume;
        Screen.fullScreen = Fullscreen;
    }
}
