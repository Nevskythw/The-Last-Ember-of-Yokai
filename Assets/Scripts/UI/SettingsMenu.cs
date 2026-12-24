using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [FormerlySerializedAs("volumeSlider")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider uiSlider;

    private float lastTickTime;

    private void Awake()
    {
        masterSlider.onValueChanged.AddListener(v => { GameSettings.SetMasterVolume(v); Tick(); });
        musicSlider.onValueChanged.AddListener(GameSettings.SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(GameSettings.SetSfxVolume);
        uiSlider.onValueChanged.AddListener(v => { GameSettings.SetUiVolume(v); Tick(); });
    }

    private void OnEnable()
    {
        masterSlider.SetValueWithoutNotify(GameSettings.MasterVolume);
        musicSlider.SetValueWithoutNotify(GameSettings.MusicVolume);
        sfxSlider.SetValueWithoutNotify(GameSettings.SfxVolume);
        uiSlider.SetValueWithoutNotify(GameSettings.UiVolume);
    }

    private void OnDisable()
    {
        PlayerPrefs.Save();
    }

    private void Tick()
    {
        if (Time.unscaledTime - lastTickTime < .08f)
            return;
        lastTickTime = Time.unscaledTime;
        MenuSounds.PlayMove();
    }
}
