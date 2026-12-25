using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuStylePanel : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text valueText;
    [SerializeField] private TMP_Text hintText;

    private MenuStyleData data;

    private void Awake()
    {
        data = MenuStyleManager.Instance != null ? MenuStyleManager.Instance.Data : null;
        if (data == null || data.styles.Count == 0)
            return;

        slider.wholeNumbers = true;
        slider.minValue = 0;
        slider.maxValue = data.styles.Count - 1;
        slider.onValueChanged.AddListener(OnChanged);
    }

    private void OnEnable()
    {
        if (data == null)
            return;
        slider.SetValueWithoutNotify(GameSettings.MenuStyle);
        Refresh();
    }

    private void OnDisable()
    {
        PlayerPrefs.Save();
    }

    private void OnChanged(float value)
    {
        int index = Mathf.RoundToInt(value);

        if (MenuStyleManager.IsUnlocked(data.styles[index]))
            GameSettings.SetMenuStyle(index); // applies live through the manager

        Refresh();
        MenuSounds.PlayMove();
    }

    private void Refresh()
    {
        var style = data.styles[Mathf.RoundToInt(slider.value)];
        bool unlocked = MenuStyleManager.IsUnlocked(style);

        valueText.text = "<  " + Localization.T(unlocked ? style.name : "Locked") + "  >";

        if (unlocked)
        {
            hintText.text = "";
        }
        else
        {
            var ach = AchievementManager.Database != null ? AchievementManager.Database.Find(style.unlockAchievementId) : null;
            string what = ach != null ? Localization.T(ach.title) : style.unlockAchievementId;
            hintText.text = string.Format(Localization.T("Unlock by: {0}"), what);
        }
    }
}
