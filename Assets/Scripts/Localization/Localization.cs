using System;
using UnityEngine;

public class Localization : MonoBehaviour
{
    public static event Action Changed;

    private static LocalizationTable table;
    private static int language;
    private static LanguageFonts languageFonts;

    public static int Language => language;
    public static string[] Languages => table != null ? table.languages : new[] { "English" };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        table = Resources.Load<LocalizationTable>("Localization");
        languageFonts = Resources.Load<LanguageFonts>("LanguageFonts");
    }

    public static void SetLanguage(int index)
    {
        language = Mathf.Clamp(index, 0, Mathf.Max(0, Languages.Length - 1));
        if (languageFonts != null)
            languageFonts.Apply(Languages[language]);
        Changed?.Invoke();
    }

    public static string T(string key)
    {
        if (table == null || string.IsNullOrEmpty(key))
            return key;
        return table.Get(key, language);
    }
}
