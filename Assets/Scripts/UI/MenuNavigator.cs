using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuNavigator : MonoBehaviour
{
    [SerializeField] private MenuPanel rootPanel;
    [SerializeField] private MenuPanel[] allPanels;
    [SerializeField] private UnityEvent onBackFromRoot;

    [Header("Fade")]
    [SerializeField] private CanvasGroup fade;
    [SerializeField] private float fadeTime = .4f;

    private readonly Stack<MenuPanel> stack = new Stack<MenuPanel>();
    private GameObject lastSelected;
    private bool busy;

    private void Start()
    {
        OpenRoot();
        if (fade != null)
            StartCoroutine(Fade(1f, 0f));
    }

    private void Update()
    {
        if (busy)
            return;

        if (CancelPressed())
            Back();

        var es = EventSystem.current;
        if (es == null)
            return;

        if (es.currentSelectedGameObject != null)
            lastSelected = es.currentSelectedGameObject;
        else if (lastSelected != null && lastSelected.activeInHierarchy && NavigationPressed())
            es.SetSelectedGameObject(lastSelected);
    }

    // ---- Functions for the buttons' OnClick ----

    public void Open(MenuPanel panel)
    {
        stack.Push(panel);
        Refresh();
    }

    public void Back()
    {
        if (stack.Count <= 1)
        {
            onBackFromRoot?.Invoke();
            return;
        }
        stack.Pop();
        Refresh();
    }

    public void LoadScene(string sceneName)
    {
        if (!busy)
            StartCoroutine(LoadRoutine(sceneName));
    }

    public void OnQuit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ---- Internals ----

    public void OpenRoot()
    {
        stack.Clear();
        stack.Push(rootPanel);
        Refresh();
    }

    private void Refresh()
    {
        MenuPanel current = stack.Peek();

        foreach (var p in allPanels)
            p.gameObject.SetActive(p == current);

        var es = EventSystem.current;
        if (es != null && current.FirstSelected != null)
        {
            es.SetSelectedGameObject(null);
            es.SetSelectedGameObject(current.FirstSelected);
            lastSelected = current.FirstSelected;
        }
    }

    private IEnumerator LoadRoutine(string sceneName)
    {
        busy = true;
        if (fade != null)
            yield return Fade(0f, 1f);
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator Fade(float from, float to)
    {
        float t = 0f;
        fade.alpha = from;
        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;
            fade.alpha = Mathf.Lerp(from, to, t / fadeTime);
            yield return null;
        }
        fade.alpha = to;
    }

    private static bool CancelPressed()
    {
        return (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            || (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame);
    }

    private static bool NavigationPressed()
    {
        var kb = Keyboard.current;
        if (kb != null && (kb.upArrowKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame
                           || kb.wKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame
                           || kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame))
            return true;

        var pad = Gamepad.current;
        return pad != null && (pad.dpad.ReadValue().sqrMagnitude > 0.25f || pad.leftStick.ReadValue().sqrMagnitude > 0.25f);
    }
}
