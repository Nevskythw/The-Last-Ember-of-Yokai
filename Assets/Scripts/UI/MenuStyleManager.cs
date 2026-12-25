using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuStyleManager : MonoBehaviour
{
    public static MenuStyleManager Instance { get; private set; }

    [SerializeField] private MenuStyleData data;
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text title;
    [SerializeField] private Image[] accentImages;
    [SerializeField] private AudioSource music;

    public MenuStyleData Data => data;

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        GameSettings.Changed += OnChanged;
    }

    private void OnDisable()
    {
        GameSettings.Changed -= OnChanged;
    }

    private void Start()
    {
        Apply(GameSettings.MenuStyle);
    }

    private void OnChanged()
    {
        Apply(GameSettings.MenuStyle);
    }

    public static bool IsUnlocked(MenuStyle style)
    {
        return string.IsNullOrEmpty(style.unlockAchievementId) || AchievementManager.IsUnlocked(style.unlockAchievementId);
    }

    public void Apply(int index)
    {
        if (data == null || data.styles.Count == 0)
            return;

        index = Mathf.Clamp(index, 0, data.styles.Count - 1);
        var style = data.styles[index];
        if (!IsUnlocked(style)) // a saved style that is locked falls back to the default
            style = data.styles[0];

        background.sprite = style.background;
        background.color = style.background != null ? new Color32(0xFF, 0xFF, 0xFF, 180) : style.backgroundColor;
        title.color = style.titleColor;
        foreach (var image in accentImages)
            image.color = style.accentColor;

        PlayMusic(style.music);
    }

    private void PlayMusic(AudioClip clip)
    {
        if (music == null)
            return;
        if (music.clip == clip && (clip == null || music.isPlaying))
            return;

        music.clip = clip;
        if (clip != null)
            music.Play();
        else
            music.Stop();
    }
}
