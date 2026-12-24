using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOptionsMenu : MonoBehaviour
{
    [Serializable]
    private class Row
    {
        public Slider slider;
        public TMP_Text valueText;
    }

    [SerializeField] private Row languageRow;
    [SerializeField] private Row shakeRow;
    [SerializeField] private Row hudRow;
    [SerializeField] private Row achievementsRow;

    private static readonly string[] OnOff = { "On", "Off" };
    private static readonly string[] HudNames = { "Small", "Normal", "Large" };

    private void Awake()
    {
        Setup(languageRow, Mathf.Max(1, Localization.Languages.Length), GameSettings.SetLanguage);
        Setup(shakeRow, 2, i => GameSettings.SetCameraShake(i == 0));
        Setup(hudRow, 3, GameSettings.SetHudSize);
        Setup(achievementsRow, 2, i => GameSettings.SetShowAchievementPopups(i == 0));
    }

    private void OnEnable()
    {
        Localization.Changed += RefreshAll;

        languageRow.slider.SetValueWithoutNotify(GameSettings.Language);
        shakeRow.slider.SetValueWithoutNotify(GameSettings.CameraShake ? 0 : 1);
        hudRow.slider.SetValueWithoutNotify(GameSettings.HudSize);
        achievementsRow.slider.SetValueWithoutNotify(GameSettings.ShowAchievementPopups ? 0 : 1);
        RefreshAll();
    }

    private void OnDisable()
    {
        Localization.Changed -= RefreshAll;
        PlayerPrefs.Save();
    }

    private void Setup(Row row, int count, Action<int> apply)
    {
        row.slider.wholeNumbers = true;
        row.slider.minValue = 0;
        row.slider.maxValue = count - 1;
        row.slider.onValueChanged.AddListener(v =>
        {
            apply(Mathf.RoundToInt(v));
            RefreshAll();
            MenuSounds.PlayMove();
        });
    }

    private void RefreshAll()
    {
        SetText(languageRow, Localization.Languages[Mathf.Clamp(Index(languageRow), 0, Localization.Languages.Length - 1)]);
        SetText(shakeRow, Localization.T(OnOff[Index(shakeRow)]));
        SetText(hudRow, Localization.T(HudNames[Index(hudRow)]));
        SetText(achievementsRow, Localization.T(OnOff[Index(achievementsRow)]));
    }

    private static int Index(Row row) => Mathf.RoundToInt(row.slider.value);

    private static void SetText(Row row, string value)
    {
        row.valueText.text = "<  " + value + "  >";
    }
}
