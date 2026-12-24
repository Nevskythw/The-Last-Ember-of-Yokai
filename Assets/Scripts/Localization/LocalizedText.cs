using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    private TMP_Text label;
    private string key;

    private void Awake()
    {
        label = GetComponent<TMP_Text>();
        key = label.text; // the English text is the key
    }

    private void OnEnable()
    {
        Localization.Changed += Apply;
        Apply();
    }

    private void OnDisable()
    {
        Localization.Changed -= Apply;
    }

    private void Apply()
    {
        label.text = Localization.T(key);
    }
}
