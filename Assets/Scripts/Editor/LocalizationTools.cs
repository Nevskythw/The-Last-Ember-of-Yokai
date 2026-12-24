#if UNITY_EDITOR
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class LocalizationTools
{
    [MenuItem("Tools/Localization/Add LocalizedText to matching texts")]
    private static void AddToMatchingTexts()
    {
        var table = Resources.Load<LocalizationTable>("Localization");
        if (table == null)
        {
            Debug.LogWarning("Create and import Resources/Localization first");
            return;
        }

        TMP_Text[] texts;
        var stage = PrefabStageUtility.GetCurrentPrefabStage();
        if (stage != null)
            texts = stage.prefabContentsRoot.GetComponentsInChildren<TMP_Text>(true);
        else
            texts = SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<TMP_Text>(true)).ToArray();

        int added = 0;
        foreach(var t in texts)
        {
            if (t.GetComponent<LocalizedText>() != null)
                continue;
            if (!table.Has(t.text))
                continue;
            Undo.AddComponent<LocalizedText>(t.gameObject);
            added++;
        }

        Debug.Log("Added LocalizedText to " + added + " text(s)");
    }
}
#endif
