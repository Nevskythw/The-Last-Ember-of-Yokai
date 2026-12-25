using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[CreateAssetMenu(fileName = "LanguageFonts", menuName = "Game/Language Fonts")]
public class LanguageFonts : ScriptableObject
{
    [Serializable]
    public class Entry
    {
        public string languageName;      // exactly as written in the CSV header
        public TMP_FontAsset fallback;   // the font that has this language's character
    }

    public List<TMP_FontAsset> baseFonts = new List<TMP_FontAsset>();
    public List<Entry> entries = new List<Entry>();

    public void Apply(string languageName)
    {
        TMP_FontAsset fallback = null;
        foreach (var e in entries)
        {
            if (e.languageName == languageName)
            {
                fallback = e.fallback;
                break;
            }
        }

        foreach (var font in baseFonts)
        {
            if (font == null)
                return;
            font.fallbackFontAssetTable = new List<TMP_FontAsset>();
            if (fallback != null)
                font.fallbackFontAssetTable.Add(fallback);
        }

        foreach (var text in FindObjectsByType<TMP_Text>(FindObjectsInactive.Include))
            text.SetAllDirty();
    }
}
