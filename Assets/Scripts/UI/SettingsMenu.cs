using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [FormerlySerializedAs("volumeSlider")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Toggle fullscreenToggle;

    private float lastTickTime;

    private void Awake()
    {
        masterSlider.onValueChanged.AddListener(GameSettings.SetMasterVolume);
        musicSlider.onValueChanged.AddListener(GameSettings.SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(OnSfxChanged);

        if (fullscreenToggle != null)
            fullscreenToggle.onValueChanged.AddListener(GameSettings.SetFullscreen);
    }

    private void OnEnable()
    {
        masterSlider.SetValueWithoutNotify(GameSettings.MasterVolume);
        musicSlider.SetValueWithoutNotify(GameSettings.MusicVolume);
        sfxSlider.SetValueWithoutNotify(GameSettings.SfxVolume);

        if (fullscreenToggle != null)
            fullscreenToggle.SetIsOnWithoutNotify(GameSettings.Fullscreen);
    }

    private void OnDisable()
    {
        PlayerPrefs.Save();
    }

    private void OnSfxChanged(float value)
    {
        GameSettings.SetSfxVolume(value);

        if (Time.unscaledTime - lastTickTime > .08f)
        {
            lastTickTime = Time.unscaledTime;
            MenuSounds.PlayMove();
        }
    }
}
