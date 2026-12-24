using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AchievementsPanel : MonoBehaviour
{
    [SerializeField] private AchievementRow rowPrefab;
    [SerializeField] private Transform content;
    [SerializeField] private TMP_Text countText;

    private readonly List<AchievementRow> rows = new List<AchievementRow>();

    private void Awake()
    {
        var db = AchievementManager.Database;
        if (db == null)
        {
            Debug.LogWarning("Achievement database not found. Is Resources/Achievements.asset created?");
            return;
        }

        GameObject first = null;
        foreach (var a in db.achievements)
        {
            var row = Instantiate(rowPrefab, content);
            row.Init(a);
            rows.Add(row);
            if (first == null)
                first = row.Selectable.gameObject;
        }

        if (first != null && TryGetComponent(out MenuPanel panel))
            panel.SetFirstSelected(first);
    }

    private void OnEnable()
    {
        foreach (var row in rows)
            row.Refresh();
        countText.text = AchievementManager.UnlockedCount + " / " + AchievementManager.TotalCount;
    }
}
