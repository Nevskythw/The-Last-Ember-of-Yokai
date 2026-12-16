using UnityEngine;
using UnityEngine.UI;

public class SettingsDefaultsController : MonoBehaviour
{
    [Header("Restore Defaults Button")]
    [SerializeField] private Button restoreDefaultsButton;

    [Header("Settings Controllers")]
    [SerializeField] private KeybindUIController keybindController;
    [SerializeField] private DisplaySettingsController displayController;
    [SerializeField] private AudioSettingsController audioController;
    [SerializeField] private PerformanceSettingsController performanceController;

    private void OnEnable()
    {
        restoreDefaultsButton.onClick.AddListener(RestoreAllDefaults);
    }

    private void OnDisable()
    {
        restoreDefaultsButton.onClick.RemoveListener(RestoreAllDefaults);
    }

    private void RestoreAllDefaults()
    {
        keybindController.RestoreDefaults();
        displayController.RestoreDefaults();
        audioController.RestoreDefaults();
        performanceController.RestoreDefaults();
    }
}
