using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pauseRoot;
    [SerializeField] private MenuNavigator navigator;
    [SerializeField] private PlayerController player;
    [SerializeField] private string mainMenuScene = "MainMenu";

    private InputAction pauseAction;
    private bool paused;
    private int toggleFrame = -1;

    private void Awake()
    {
        pauseAction = InputSystem.actions.FindAction("Player/Pause", true);
        pauseRoot.SetActive(false);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (!pauseAction.WasPressedThisFrame())
            return;

        if (!paused)
            Pause();
        else if (navigator.AtRoot)
            Resume();
    }

    public void Pause()
    {
        if (paused || Time.frameCount == toggleFrame)
            return;

        paused = true;
        toggleFrame = Time.frameCount;
        Time.timeScale = 0f;
        player.enabled = false;
        pauseRoot.SetActive(true);
        navigator.OpenRoot();
    }

    public void Resume()
    {
        if (!paused || Time.frameCount == toggleFrame)
            return;

        paused = false;
        toggleFrame = Time.frameCount;
        pauseRoot.SetActive(false);
        Time.timeScale = 1f;
        player.enabled = true;

        // presses used to navigate the menu must not trigger actions in game
        player.InputReader.ConsumeJump();
        player.InputReader.ConsumeAttack();
        player.InputReader.ConsumeDash();
    }

    public void QuitToMenu()
    {
        SaveManager.ClearSession();
        navigator.LoadScene(mainMenuScene);
    }
}
