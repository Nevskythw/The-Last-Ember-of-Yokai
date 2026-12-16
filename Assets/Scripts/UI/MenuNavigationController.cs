using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuNavigationController : MonoBehaviour
{
    [Header("Main Menu")]
    [SerializeField] private GameObject mainMenuButtons;
    [SerializeField] private GameObject settingsPanel;

    [Header("Settings Pages")]
    [SerializeField] private GameObject displayPage;
    [SerializeField] private GameObject audioPage;
    [SerializeField] private GameObject controlsPage;

    [Header("Buttons")]
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button displayTabButton;
    [SerializeField] private Button audioTabButton;
    [SerializeField] private Button controlsTabButton;

    private void OnEnable()
    {
        newGameButton.onClick.AddListener(StartGame);
        settingsButton.onClick.AddListener(OpenSettings);
        quitButton.onClick.AddListener(QuitGame);
        backButton.onClick.AddListener(CloseSettings);

        displayTabButton.onClick.AddListener(ShowDisplay);
        audioTabButton.onClick.AddListener(ShowAudio);
        controlsTabButton.onClick.AddListener(ShowControls);
    }

    private void OnDisable()
    {
        newGameButton.onClick.RemoveListener(StartGame);
        settingsButton.onClick.RemoveListener(OpenSettings);
        quitButton.onClick.RemoveListener(QuitGame);
        backButton.onClick.RemoveListener(CloseSettings);

        displayTabButton.onClick.RemoveListener(ShowDisplay);
        audioTabButton.onClick.RemoveListener(ShowAudio);
        controlsTabButton.onClick.RemoveListener(ShowControls);
    }

    private void StartGame()
    {
        SceneManager.LoadScene("MovementTest");
    }

    private void OpenSettings()
    {
        mainMenuButtons.SetActive(false);
        settingsPanel.SetActive(true);
        ShowDisplay();
    }

    private void CloseSettings()
    {
        settingsPanel.SetActive(false);
        mainMenuButtons.SetActive(true);
    }

    private void ShowDisplay()
    {
        displayPage.SetActive(true);
        audioPage.SetActive(false);
        controlsPage.SetActive(false);
    }

    private void ShowAudio()
    {
        displayPage.SetActive(false);
        audioPage.SetActive(true);
        controlsPage.SetActive(false);
    }

    private void ShowControls()
    {
        displayPage.SetActive(false);
        audioPage.SetActive(false);
        controlsPage.SetActive(true);
    }

    private void QuitGame()
    {
        Application.Quit();
    }
}
