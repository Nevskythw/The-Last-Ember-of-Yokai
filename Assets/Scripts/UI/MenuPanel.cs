using System.Collections;
using UnityEngine;

public class MenuPanel : MonoBehaviour
{
    [SerializeField] private GameObject firstSelected;
    [SerializeField] private float fadeInTime = .18f;

    public GameObject FirstSelected => firstSelected;

    private CanvasGroup group;

    public void SetFirstSelected(GameObject go) => firstSelected = go;

    private void OnEnable()
    {
        if (group == null && !TryGetComponent(out group))
            group = gameObject.AddComponent<CanvasGroup>();

        StartCoroutine(FadeIn());
    }

    private IEnumerator FadeIn()
    {
        group.alpha = 0f;
        float t = 0f;
        while (t < fadeInTime)
        {
            t += Time.unscaledDeltaTime;
            group.alpha = Mathf.Clamp01(t / fadeInTime);
            yield return null;
        }
        group.alpha = 1f;
    }
}
