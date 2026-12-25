using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;

public static class GameSettings
{
    // Audio
    private const string MasterKey = "MasterVolume";
    private const string MusicKey = "MusicVolume";
    private const string SfxKey = "SFXVolume";
    private const string UiKey = "UIVolume";

    private static AudioMixer mixer;

    public static float MasterVolume { get; private set; } = 1f;
    public static float MusicVolume { get; private set; } = 1f;
    public static float SfxVolume { get; private set; } = 1f;
    public static float UiVolume { get; private set; } = 1f;

    // Video
    private const string DisplayKey = "DisplayMode";
    private const string ResXKey = "ResX";
    private const string ResYKey = "ResY";
    private const string VSyncKey = "VSync";
    private const string FrameCapKey = "FrameCap";

    public static FullScreenMode DisplayMode { get; private set; } = FullScreenMode.FullScreenWindow;
    public static Vector2Int Resolution { get; private set; }
    public static bool VSync { get; private set; }
    public static int FrameCap { get; private set; }

    // Game
    private const string LanguageKey = "Language";
    private const string ShakeKey = "CameraShake";
    private const string HudKey = "HudSize";
    private const string PopupKey = "ShowAchievements";

    public static int Language { get; private set; }
    public static bool CameraShake { get; private set; } = true;
    public static int HudSize { get; private set; } = 1; // 0 small, 1 normal, 2 large
    public static bool ShowAchievementPopups { get; private set; } = true;
    public static float HudScale => HudSize == 0 ? .8f : (HudSize == 2 ? 1.25f : 1f);

    // Menu Style
    private const string MenuStyleKey = "MenuStyle";

    public static int MenuStyle { get; private set; }

    public static event System.Action Changed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        mixer = Resources.Load<AudioMixer>("GameAudioMixer");

        MasterVolume = PlayerPrefs.GetFloat(MasterKey, 1f);
        MusicVolume = PlayerPrefs.GetFloat(MusicKey, 1f);
        SfxVolume = PlayerPrefs.GetFloat(SfxKey, 1f);
        UiVolume = PlayerPrefs.GetFloat(UiKey, 1f);
        ApplyAudio();

        DisplayMode = (FullScreenMode)PlayerPrefs.GetInt(DisplayKey, (int)Screen.fullScreenMode);
        Resolution = new Vector2Int(PlayerPrefs.GetInt(ResXKey, Screen.width), PlayerPrefs.GetInt(ResYKey, Screen.height));
        VSync = PlayerPrefs.GetInt(VSyncKey, QualitySettings.vSyncCount > 0 ? 1 : 0) == 1;
        FrameCap = PlayerPrefs.GetInt(FrameCapKey, -1);
        ApplyVideo();

        string bindings = PlayerPrefs.GetString("Bindings", "");
        if (!string.IsNullOrEmpty(bindings) && InputSystem.actions != null)
            InputSystem.actions.LoadBindingOverridesFromJson(bindings);

        Language = PlayerPrefs.GetInt(LanguageKey, 0);
        CameraShake = PlayerPrefs.GetInt(ShakeKey, 1) == 1;
        HudSize = PlayerPrefs.GetInt(HudKey, 1);
        ShowAchievementPopups = PlayerPrefs.GetInt(PopupKey, 1) == 1;
        Localization.SetLanguage(Language);
        Changed?.Invoke();

        MenuStyle = PlayerPrefs.GetInt(MenuStyleKey, 0);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void ApplyAudioAfterLoad()
    {
        var go = new GameObject("AudioSettingsApplier");
        go.AddComponent<AudioApplier>();
    }

    private class AudioApplier : MonoBehaviour
    {
        private void Start()
        {
            ApplyAudio();
            Destroy(gameObject);
        }
    }

    public static void SetMasterVolume(float value)
    {
        MasterVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MasterKey, MasterVolume);
        ApplyAudio();
    }

    public static void SetMusicVolume(float value)
    {
        MusicVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MusicKey, MusicVolume);
        ApplyAudio();
    }

    public static void SetSfxVolume(float value)
    {
        SfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(SfxKey, SfxVolume);
        ApplyAudio();
    }

    public static void SetUiVolume(float value)
    {
        UiVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(UiKey, UiVolume);
        ApplyAudio();
    }

    public static void SetDisplayMode(FullScreenMode mode)
    {
        DisplayMode = mode;
        PlayerPrefs.SetInt(DisplayKey, (int)mode);
        ApplyVideo();
    }

    public static void SetResolution(int width, int height)
    {
        Resolution = new Vector2Int(width, height);
        PlayerPrefs.SetInt(ResXKey, width);
        PlayerPrefs.SetInt(ResYKey, height);
        ApplyVideo();
    }

    public static void SetVSync(bool on)
    {
        VSync = on;
        PlayerPrefs.SetInt(VSyncKey, on ? 1 : 0);
        ApplyVideo();
    }

    public static void SetFrameCap(int cap)
    {
        FrameCap = cap;
        PlayerPrefs.SetInt(FrameCapKey, cap);
        ApplyVideo();
    }

    public static void SetLanguage(int index)
    {
        Language = index;
        PlayerPrefs.SetInt(LanguageKey, index);
        Localization.SetLanguage(index);
    }

    public static void SetCameraShake(bool on)
    {
        CameraShake = on;
        PlayerPrefs.SetInt(ShakeKey, on ? 1 : 0);
        Changed?.Invoke();
    }

    public static void SetHudSize(int size)
    {
        HudSize = size;
        PlayerPrefs.SetInt(HudKey, size);
        Changed?.Invoke();
    }

    public static void SetShowAchievementPopups(bool on)
    {
        ShowAchievementPopups = on;
        PlayerPrefs.SetInt(PopupKey, on ? 1 : 0);
        Changed?.Invoke();
    }

    public static void SetMenuStyle(int index)
    {
        MenuStyle = index;
        PlayerPrefs.SetInt(MenuStyleKey, index);
        Changed?.Invoke();
    }

    private static void ApplyAudio()
    {
        if (mixer == null)
            return;

        mixer.SetFloat("MasterVolume", ToDecibels(MasterVolume));
        mixer.SetFloat("MusicVolume", ToDecibels(MusicVolume));
        mixer.SetFloat("SFXVolume", ToDecibels(SfxVolume));
        mixer.SetFloat("UIVolume", ToDecibels(UiVolume));
    }

    private static void ApplyVideo()
    {
        Screen.SetResolution(Resolution.x, Resolution.y, DisplayMode);
        QualitySettings.vSyncCount = VSync ? 1 : 0;
        Application.targetFrameRate = FrameCap;
    }

    private static float ToDecibels(float value)
    {
        return value <= 0.0001f ? -80f : Mathf.Log10(value) * 20f;
    }
}
