using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CreditsPanel : MonoBehaviour
{
    [SerializeField] private CreditsData data;
    [SerializeField] private RectTransform viewport;
    [SerializeField] private RectTransform content;
    [SerializeField] private TMP_Text headingPrefab;
    [SerializeField] private TMP_Text linePrefab;
    [SerializeField] private float scrollSpeed = 70f;
    [SerializeField] private float fastMultiplier = 5f;
    [SerializeField] private float sectionSpacing = 80f;

    private InputAction navigate;
    private float y;

    private void Awake()
    {
        navigate = InputSystem.actions.FindAction("UI/Navigate", true);
    }

    private void OnEnable()
    {
        Rebuild();
        y = -viewport.rect.height;
        Apply();
    }

    private void Update()
    {
        float speed = scrollSpeed;
        float input = navigate.ReadValue<Vector2>().y;

        if (input < -.5f)    // hold Down: faster
            y += speed * fastMultiplier * Time.unscaledDeltaTime;
        else if (input > .5f) // hold Up: rewind
            y -= speed * fastMultiplier * Time.unscaledDeltaTime;
        else
            y += speed * Time.unscaledDeltaTime;

        float min = -viewport.rect.height;
        float max = content.rect.height + 40f;

        if (y < min)
            y = min;
        if (y > max) // loop
            y = min;

        Apply();
    }

    private void Apply()
    {
        content.anchoredPosition = new Vector2(0f, Mathf.Round(y));
    }

    private void Rebuild()
    {
        for (int i = content.childCount - 1; i >= 0; i--)
        {
            var child = content.GetChild(i).gameObject;
            child.SetActive(false);
            Destroy(child);
        }

        AddText(headingPrefab, Localization.T(data.gameTitle));

        foreach (var section in data.sections)
        {
            AddSpacer();
            AddText(headingPrefab, Localization.T(section.heading));
            foreach (string line in section.lines)
                AddText(linePrefab, Localization.T(line));
        }

        AddSpacer();
        AddText(headingPrefab, Localization.T(data.closingLine));

        LayoutRebuilder.ForceRebuildLayoutImmediate(content);
    }

    private void AddText(TMP_Text prefab, string text)
    {
        var t = Instantiate(prefab, content);
        t.text = text;
    }

    private void AddSpacer()
    {
        var go = new GameObject("Spacer", typeof(RectTransform), typeof(LayoutElement));
        go.transform.SetParent(content, false);
        go.GetComponent<LayoutElement>().minHeight = sectionSpacing;
    }
}
