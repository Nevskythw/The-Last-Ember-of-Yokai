using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettingsController : MonoBehaviour
{
    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Volume Sliders")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;

    [Header("Volume Labels")]
    [SerializeField] private TMP_Text masterVolumeValue;
    [SerializeField] private TMP_Text musicVolumeValue;
    [SerializeField] private TMP_Text sfxVolumeValue;

    private const string MasterKey = "Audio_MasterVolume";
    private const string MusicKey = "Audio_MusicVolume";
    private const string SFXKey = "Audio_SFXVolume";

    private void Awake()
    {
        LoadSettings();
    }

    private void OnEnable()
    {
        masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxVolumeSlider.onValueChanged.AddListener(SetSFXVolume);
    }

    private void OnDisable()
    {
        masterVolumeSlider.onValueChanged.RemoveListener(SetMasterVolume);
        musicVolumeSlider.onValueChanged.RemoveListener(SetMusicVolume);
        sfxVolumeSlider.onValueChanged.RemoveListener(SetSFXVolume);
    }

    private void LoadSettings()
    {
        float master = PlayerPrefs.GetFloat(MasterKey, 1f);
        float music = PlayerPrefs.GetFloat(MusicKey, 1f);
        float sfx = PlayerPrefs.GetFloat(SFXKey, 1f);

        masterVolumeSlider.SetValueWithoutNotify(master);
        musicVolumeSlider.SetValueWithoutNotify(music);
        sfxVolumeSlider.SetValueWithoutNotify(sfx);

        ApplyVolume("MasterVolume", master);
        ApplyVolume("MusicVolume", music);
        ApplyVolume("SFXVolume", sfx);

        UpdateLabel(masterVolumeValue, master);
        UpdateLabel(musicVolumeValue, music);
        UpdateLabel(sfxVolumeValue, sfx);
    }

    private void SetMasterVolume(float value)
    {
        ApplyVolume("MasterVolume", value);
        PlayerPrefs.SetFloat(MasterKey, value);
        UpdateLabel(masterVolumeValue, value);
        PlayerPrefs.Save();
    }

    private void SetMusicVolume(float value)
    {
        ApplyVolume("MusicVolume", value);
        PlayerPrefs.SetFloat(MusicKey, value);
        UpdateLabel(musicVolumeValue, value);
        PlayerPrefs.Save();
    }

    private void SetSFXVolume(float value)
    {
        ApplyVolume("SFXVolume", value);
        PlayerPrefs.SetFloat(SFXKey, value);
        UpdateLabel(sfxVolumeValue, value);
        PlayerPrefs.Save();
    }

    private void ApplyVolume(string parameter, float value)
    {
        float decibels = value <= 0f
            ? -80f
            : Mathf.Log10(value) * 20f;

        audioMixer.SetFloat(parameter, decibels);
    }

    private void UpdateLabel(TMP_Text label, float value)
    {
        label.text = Mathf.RoundToInt(value * 100f) + "%";
    }

    public void RestoreDefaults()
    {
        masterVolumeSlider.SetValueWithoutNotify(1f);
        musicVolumeSlider.SetValueWithoutNotify(1f);
        sfxVolumeSlider.SetValueWithoutNotify(1f);

        SetMasterVolume(1f);
        SetMusicVolume(1f);
        SetSFXVolume(1f);
    }
}
