using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [FormerlySerializedAs("volumeSlider")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private float lastTickTime;

    private void Awake()
    {
        masterSlider.onValueChanged.AddListener(GameSettings.SetMasterVolume);
        musicSlider.onValueChanged.AddListener(GameSettings.SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(OnSfxChanged);
    }

    private void OnEnable()
    {
        masterSlider.SetValueWithoutNotify(GameSettings.MasterVolume);
        musicSlider.SetValueWithoutNotify(GameSettings.MusicVolume);
        sfxSlider.SetValueWithoutNotify(GameSettings.SfxVolume);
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
