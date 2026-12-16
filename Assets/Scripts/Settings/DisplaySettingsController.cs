using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DisplaySettingsController : MonoBehaviour
{
    [Header("Display UI")]
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private Toggle fullscreenToggle;

    private const string WidthKey = "Display_Width";
    private const string HeightKey = "Display_Height";
    private const string FullscreenKey = "Display_Fullscreen";

    private readonly List<Resolution> availableResolutions = new();

    private void Awake()
    {
        PopulateResolutions();
        LoadDisplaySettings();
    }

    private void OnEnable()
    {
        resolutionDropdown.onValueChanged.AddListener(OnResolutionChanged);
        fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);
    }

    private void OnDisable()
    {
        resolutionDropdown.onValueChanged.RemoveListener(OnResolutionChanged);
        fullscreenToggle.onValueChanged.RemoveListener(OnFullscreenChanged);
    }

    private void PopulateResolutions()
    {
        resolutionDropdown.ClearOptions();
        availableResolutions.Clear();

        Resolution[] resolutions = Screen.resolutions;

        foreach (Resolution resolution in resolutions)
        {
            bool alreadyAdded = false;

            foreach (Resolution existing in availableResolutions)
            {
                if (existing.width == resolution.width &&
                    existing.height == resolution.height)
                {
                    alreadyAdded = true;
                    break;
                }
            }

            if (!alreadyAdded)
                availableResolutions.Add(resolution);
        }

        if (availableResolutions.Count == 0)
        {
            availableResolutions.Add(Screen.currentResolution);
        }

        availableResolutions.Sort((a, b) =>
        {
            int widthComparison = a.width.CompareTo(b.width);

            return widthComparison != 0
                ? widthComparison
                : a.height.CompareTo(b.height);
        });

        List<string> options = new();

        foreach (Resolution resolution in availableResolutions)
        {
            options.Add($"{resolution.width} x {resolution.height}");
        }

        resolutionDropdown.AddOptions(options);
    }

    private void LoadDisplaySettings()
    {
        int savedWidth = PlayerPrefs.GetInt(WidthKey, Screen.width);
        int savedHeight = PlayerPrefs.GetInt(HeightKey, Screen.height);

        bool fullscreen = PlayerPrefs.GetInt(
            FullscreenKey,
            Screen.fullScreen ? 1 : 0
        ) == 1;

        int selectedIndex = 0;

        for (int i = 0; i < availableResolutions.Count; i++)
        {
            if (availableResolutions[i].width == savedWidth &&
                availableResolutions[i].height == savedHeight)
            {
                selectedIndex = i;
                break;
            }
        }

        resolutionDropdown.SetValueWithoutNotify(selectedIndex);
        resolutionDropdown.RefreshShownValue();

        fullscreenToggle.SetIsOnWithoutNotify(fullscreen);

        ApplyDisplaySettings(selectedIndex, fullscreen);
    }

    private void OnResolutionChanged(int index)
    {
        ApplyDisplaySettings(index, fullscreenToggle.isOn);
    }

    private void OnFullscreenChanged(bool isFullscreen)
    {
        ApplyDisplaySettings(resolutionDropdown.value, isFullscreen);
    }

    private void ApplyDisplaySettings(int resolutionIndex, bool fullscreen)
    {
        if (resolutionIndex < 0 ||
            resolutionIndex >= availableResolutions.Count)
            return;

        Resolution resolution = availableResolutions[resolutionIndex];

        FullScreenMode mode = fullscreen
            ? FullScreenMode.ExclusiveFullScreen
            : FullScreenMode.Windowed;

        Screen.SetResolution(
            resolution.width,
            resolution.height,
            mode
        );

        PlayerPrefs.SetInt(WidthKey, resolution.width);
        PlayerPrefs.SetInt(HeightKey, resolution.height);
        PlayerPrefs.SetInt(FullscreenKey, fullscreen ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void RestoreDefaults()
    {
        Resolution nativeResolution = Screen.currentResolution;
        int selectedIndex = 0;

        for (int i = 0; i < availableResolutions.Count; i++)
        {
            if (availableResolutions[i].width == nativeResolution.width &&
                availableResolutions[i].height == nativeResolution.height)
            {
                selectedIndex = i;
                break;
            }
        }

        resolutionDropdown.SetValueWithoutNotify(selectedIndex);
        resolutionDropdown.RefreshShownValue();

        fullscreenToggle.SetIsOnWithoutNotify(true);

        ApplyDisplaySettings(selectedIndex, true);
    }
}
