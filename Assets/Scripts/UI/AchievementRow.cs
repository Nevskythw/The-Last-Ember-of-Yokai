using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AchievementRow : MonoBehaviour
{
    [SerializeField] private Button selectable;
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text description;

    private static readonly Color UnlockedColor = new Color32(0xCF, 0xC7, 0xB8, 255);
    private static readonly Color LockedColor = new Color32(0x6B, 0x65, 0x77, 255);
    private static readonly Color Bright = new Color32(0xF4, 0xED, 0xE0, 255);

    private AchievementData data;

    public Button Selectable => selectable;

    public void Init(AchievementData achievement)
    {
        data = achievement;
        Refresh();
    }

    public void Refresh()
    {
        bool unlocked = AchievementManager.IsUnlocked(data.id);
        bool secret = data.hidden && !unlocked;

        title.text = secret ? "???" : Localization.T(data.title);
        description.text = secret ? Localization.T("Hidden achievement") : Localization.T(data.description);
        description.color = unlocked ? UnlockedColor : LockedColor;

        icon.sprite = data.icon;
        icon.color = unlocked ? Color.white : new Color(.3f, .3f, .35f, 1f);

        var colors = selectable.colors;
        colors.normalColor = unlocked ? UnlockedColor : LockedColor;
        colors.highlightedColor = Bright;
        colors.selectedColor = Bright;
        selectable.colors = colors;
    }
}
