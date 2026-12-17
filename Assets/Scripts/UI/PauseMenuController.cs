using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseMenuController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private AkariCombatController combatController;

    private InputAction pauseAction;
    private bool isPaused;
    private float previousTimeScale = 1f;

    private void Awake()
    {
        pauseAction = new InputAction(
            "Pause",
            InputActionType.Button,
            "<Keyboard>/escape"
        );

        pauseAction.AddBinding("<Gamepad>/start");
        pauseAction.performed += OnPausePressed;
    }

    private void OnEnable()
    {
        pauseAction.Enable();
        resumeButton.onClick.AddListener(ResumeGame);
    }

    private void OnDisable()
    {
        pauseAction.Disable();
        resumeButton.onClick.RemoveListener(ResumeGame);

        if (isPaused)
            ResumeGame();
    }

    private void OnDestroy()
    {
        pauseAction.performed -= OnPausePressed;
        pauseAction.Dispose();
    }

    private void Start()
    {
        pauseMenuPanel.SetActive(false);
    }

    private void OnPausePressed(InputAction.CallbackContext context)
    {
        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    private void PauseGame()
    {
        previousTimeScale = Time.timeScale;
        combatController.CancelCurrentAttack();
        Time.timeScale = 0f;

        isPaused = true;
        pauseMenuPanel.SetActive(true);
    }

    public void ResumeGame()
    {
        if (!isPaused)
            return;

        isPaused = false;
        pauseMenuPanel.SetActive(false);

        Time.timeScale = previousTimeScale;
    }
}
