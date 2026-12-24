using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VideoMenu : MonoBehaviour
{
    [System.Serializable]
    private class Row
    {
        public Slider slider;
        public TMP_Text valueText;
    }

    [SerializeField] private Row displayRow;
    [SerializeField] private Row resolutionRow;
    [SerializeField] private Row vsyncRow;
    [SerializeField] private Row frameRow;

    [SerializeField] private Color disabledColor = new Color32(0x4A, 0x45, 0x58, 255);

    private static readonly string[] DisplayNames = { "Fullscreen", "Borderless", "Windowed" };
    private static readonly FullScreenMode[] DisplayModes = { FullScreenMode.ExclusiveFullScreen, FullScreenMode.FullScreenWindow, FullScreenMode.Windowed };
    private static readonly string[] OnOff = { "On", "Off" };
    private static readonly int[] FrameCaps = { 30, 60, 120, 144, 240, -1 };

    private List<Vector2Int> resolutions;

    private void Awake()
    {
        resolutions = Screen.resolutions
            .Select(r => new Vector2Int(r.width, r.height))
            .Distinct()
            .OrderBy(v => v.x).ThenBy(v => v.y)
            .ToList();
        if (resolutions.Count == 0)
            resolutions.Add(new Vector2Int(Screen.width, Screen.height));

        Setup(displayRow, DisplayNames.Length, i => GameSettings.SetDisplayMode(DisplayModes[i]));
        Setup(resolutionRow, resolutions.Count, i => GameSettings.SetResolution(resolutions[i].x, resolutions[i].y));
        Setup(vsyncRow, OnOff.Length, i => GameSettings.SetVSync(i == 0));
        Setup(frameRow, FrameCaps.Length, i => GameSettings.SetFrameCap(FrameCaps[i]));
    }

    private void OnEnable()
    {
        Localization.Changed += RefreshAll;
        displayRow.slider.SetValueWithoutNotify(System.Array.IndexOf(DisplayModes, GameSettings.DisplayMode));
        resolutionRow.slider.SetValueWithoutNotify(ClosestResolutionIndex());
        vsyncRow.slider.SetValueWithoutNotify(GameSettings.VSync ? 0 : 1);
        frameRow.slider.SetValueWithoutNotify(Mathf.Max(0, System.Array.IndexOf(FrameCaps, GameSettings.FrameCap)));
        RefreshAll();
    }

    private void OnDisable()
    {
        Localization.Changed -= RefreshAll;
        PlayerPrefs.Save();
    }

    private void Setup(Row row, int count, System.Action<int> apply)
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
        SetText(displayRow, Localization.T(DisplayNames[Index(displayRow)]));

        Vector2Int res = resolutions[Index(resolutionRow)];
        SetText(resolutionRow, res.x + " x " + res.y);

        SetText(vsyncRow, Localization.T(OnOff[Index(vsyncRow)]));

        int cap = FrameCaps[Index(frameRow)];
        SetText(frameRow, cap < 0 ? Localization.T("Unlimited") : string.Format(Localization.T("{0} FPS"), cap));

        // the frame cap only matters when VSync is off
        bool capUsable = !GameSettings.VSync;
        frameRow.slider.interactable = capUsable;
        frameRow.valueText.color = capUsable ? Color.white : disabledColor;
    }

    private static int Index(Row row) => Mathf.RoundToInt(row.slider.value);

    private static void SetText(Row row, string value)
    {
        row.valueText.text = "< " + value + " >";
    }

    private int ClosestResolutionIndex()
    {
        int best = 0;
        long bestDiff = long.MaxValue;
        for (int i = 0; i < resolutions.Count; i++)
        {
            long diff = Mathf.Abs(resolutions[i].x - GameSettings.Resolution.x) + (long)Mathf.Abs(resolutions[i].y - GameSettings.Resolution.y);
            if (diff < bestDiff)
            {
                bestDiff = diff;
                best = 1;
            }
        }
        return best;
    }
}
