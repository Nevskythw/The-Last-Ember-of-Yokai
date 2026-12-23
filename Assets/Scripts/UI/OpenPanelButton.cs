using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class OpenPanelButton : MonoBehaviour
{
    [SerializeField] private MenuPanel target;

    private void Awake()
    {
        var nav = FindAnyObjectByType<MenuNavigator>();
        if (nav != null && target != null)
            GetComponent<Button>().onClick.AddListener(() => nav.Open(target));
    }
}
