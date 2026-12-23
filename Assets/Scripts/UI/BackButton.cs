using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class BackButton : MonoBehaviour
{
    private void Awake()
    {
        var nav = FindAnyObjectByType<MenuNavigator>();
        if (nav != null)
            GetComponent<Button>().onClick.AddListener(nav.Back);
    }
}
