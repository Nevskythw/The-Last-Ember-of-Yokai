using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AchievementToast : MonoBehaviour
{
    [SerializeField] private CanvasGroup group;
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private float showTime = 3.5f;
    [SerializeField] private float fadeTime = .3f;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip unlockSound;

    private readonly Queue<AchievementData> queue = new Queue<AchievementData>();
    private bool showing;

    private void Awake()
    {
        group.alpha = 0f;
    }

    private void OnEnable()
    {
        AchievementManager.Unlocked += Enqueue;
    }

    private void OnDisable()
    {
        AchievementManager.Unlocked -= Enqueue;
    }

    private void Enqueue(AchievementData data)
    {
        if (!GameSettings.ShowAchievementPopups)
            return;

        queue.Enqueue(data);
        if (!showing)
            StartCoroutine(Run());
    }

    private IEnumerator Run()
    {
        showing = true;
        while (queue.Count > 0)
        {
            var data = queue.Dequeue();
            icon.sprite = data.icon;
            icon.enabled = data.icon != null;
            titleText.text = Localization.T(data.title);

            if (audioSource != null && unlockSound != null)
                audioSource.PlayOneShot(unlockSound);

            yield return Fade(0f, 1f);
            yield return new WaitForSecondsRealtime(showTime);
            yield return Fade(1f, 0f);
        }
        showing = false;
    }

    private IEnumerator Fade(float from, float to)
    {
        float t = 0f;
        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;
            group.alpha = Mathf.Lerp(from, to, t / fadeTime);
            yield return null;
        }
        group.alpha = to;
    }
}
