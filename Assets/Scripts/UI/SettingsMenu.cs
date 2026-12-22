using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle fullscreenToggle;

    private void Awake()
    {
        volumeSlider.onValueChanged.AddListener(GameSettings.SetVolume);
        fullscreenToggle.onValueChanged.AddListener(GameSettings.SetFullscreen);
    }

    private void OnEnable()
    {
        volumeSlider.SetValueWithoutNotify(GameSettings.Volume);
        fullscreenToggle.SetIsOnWithoutNotify(GameSettings.Fullscreen);
    }

    private void OnDisable()
    {
        PlayerPrefs.Save();
    }
}
