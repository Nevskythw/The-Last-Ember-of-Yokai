using UnityEngine;
using UnityEngine.UI;

public class PerformanceSettingsController : MonoBehaviour
{
    [SerializeField] private Toggle showFPSToggle;

    private const string ShowFPSKey = "ShowFPS";

    private void Awake()
    {
        bool showFPS = PlayerPrefs.GetInt(ShowFPSKey, 1) == 1;
        showFPSToggle.SetIsOnWithoutNotify(showFPS);
    }

    private void OnEnable()
    {
        showFPSToggle.onValueChanged.AddListener(OnShowFPSChanged);
    }

    private void OnDisable()
    {
        showFPSToggle.onValueChanged.RemoveListener(OnShowFPSChanged);
    }

    private void OnShowFPSChanged(bool isEnabled)
    {
        PlayerPrefs.SetInt(ShowFPSKey, isEnabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void RestoreDefaults()
    {
        showFPSToggle.SetIsOnWithoutNotify(true);

        PlayerPrefs.SetInt(ShowFPSKey, 1);
        PlayerPrefs.Save();
    }
}
