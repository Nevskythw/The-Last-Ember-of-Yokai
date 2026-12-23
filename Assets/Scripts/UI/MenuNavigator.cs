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
    [SerializeField] private UnityEvent onBackFromRoot;
    private MenuPanel[] allPanels;

    [Header("Fade")]
    [SerializeField] private CanvasGroup fade;
    [SerializeField] private float fadeTime = .4f;

    private readonly Stack<MenuPanel> stack = new Stack<MenuPanel>();
    private GameObject lastSelected;
    private bool busy;

    private InputAction cancelAction;
    private InputAction navigateAction;
    private InputAction submitAction;

    [SerializeField] private bool fadeInOnStart = true;
    public bool AtRoot => stack.Count <= 1;

    private void Awake()
    {
        allPanels = FindObjectsByType<MenuPanel>(FindObjectsInactive.Include);

        var actions = InputSystem.actions;
        cancelAction = actions.FindAction("UI/Cancel", true);
        navigateAction = actions.FindAction("UI/Navigate", true);
        submitAction = actions.FindAction("UI/Submit", true);
    }

    private void Start()
    {
        OpenRoot();
        if (fade != null)
        {
            if (fadeInOnStart)
                StartCoroutine(Fade(1f, 0f));
            else
                fade.alpha = 0f;
        }
    }

    private void Update()
    {
        if (busy || RebindRow.IsRebinding)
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
        MenuSounds.PlayConfirm();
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

        MenuSounds.PlayBack();
        stack.Pop();
        Refresh();
    }

    public void LoadScene(string sceneName)
    {
        if (!busy)
        {
            MenuSounds.PlayConfirm();
            StartCoroutine(LoadRoutine(sceneName));
        }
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

    private bool CancelPressed()
    {
        return cancelAction.WasPressedThisFrame();
    }

    private bool NavigationPressed()
    {
        return navigateAction.ReadValue<Vector2>().sqrMagnitude > .25f || submitAction.WasPressedThisFrame();
    }
}
