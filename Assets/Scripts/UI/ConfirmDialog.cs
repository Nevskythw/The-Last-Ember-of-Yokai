using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConfirmDialog : MonoBehaviour
{
    [SerializeField] private TMP_Text message;
    [SerializeField] private Button yes;
    [SerializeField] private Button no;

    private Action onYes;

    private void Awake()
    {
        var nav = FindAnyObjectByType<MenuNavigator>();

        yes.onClick.AddListener(() =>
        {
            var action = onYes;
            onYes = null;
            action?.Invoke();
            nav.Back();
        });

        no.onClick.AddListener(() =>
        {
            onYes = null;
            nav.Back();
        });
    }

    public void Show(string text, Action yesAction)
    {
        message.text = text;
        onYes = yesAction;
    }
}
