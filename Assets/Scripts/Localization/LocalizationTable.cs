using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

[CreateAssetMenu(fileName = "Localization", menuName = "Game/Localization Table")]
public class LocalizationTable : ScriptableObject
{
    [Serializable]
    public class Row
    {
        public string key;
        public string[] texts;
    }

    public TextAsset csv;
    public string[] languages = { "English" };
    [SerializeField] private List<Row> rows = new List<Row>();

    private Dictionary<string, string[]> lookup;

    public bool Has(string key)
    {
        BuildLookup();
        return !string.IsNullOrEmpty(key) && lookup.ContainsKey(key);
    }

    public string Get(string key, int language)
    {
        BuildLookup();
        if (!lookup.TryGetValue(key, out var texts))
            return key;
        if (language >= 0 && language < texts.Length && !string.IsNullOrEmpty(texts[language]))
            return texts[language];
        return key; // fall back to English
    }

    private void BuildLookup()
    {
        if (lookup != null)
            return;
        lookup = new Dictionary<string, string[]>();
        foreach (var r in rows)
        {
            if (!string.IsNullOrEmpty(r.key))
                lookup[r.key] = r.texts;
        }
    }

    [ContextMenu("Import CSV")]
    private void ImportCsv()
    {
        if (csv == null)
        {
            Debug.LogWarning("Assign the CSV first.");
            return;
        }

        var lines = ParseCsv(csv.text);
        if (lines.Count == 0)
            return;

        languages = lines[0].ToArray();
        rows.Clear();

        for (int i = 1; i < lines.Count; i++)
        {
            var cells = lines[i];
            if (cells.Count == 0 || string.IsNullOrWhiteSpace(cells[0]))
                continue;

            var texts = new string[languages.Length];
            for (int c = 0; c < languages.Length; c++)
                texts[c] = c < cells.Count ? cells[c].Replace("\\n", "\n") : "";

            rows.Add(new Row { key = texts[0], texts = texts });
        }

        lookup = null;
        Debug.Log("Imported " + rows.Count + " texts, " + languages.Length + " language(s)");
#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }

    private static List<List<string>> ParseCsv(string text)
    {
        // Excel in some regions uses ';' instead of ','
        int firstEnd = text.IndexOf('\n');
        string header = firstEnd >= 0 ? text.Substring(0, firstEnd) : text;
        char delimiter = header.Contains(";") ? ';' : ',';

        var result = new List<List<string>>();
        var row = new List<string>();
        var cell = new StringBuilder();
        bool quoted = false;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (quoted)
            {
                if (c == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"')
                    {
                        cell.Append('"');
                        i++;
                    }
                    else
                    {
                        quoted = false;
                    }
                }
                else
                {
                    cell.Append(c);
                }
            }
            else if (c == '"')
            {
                quoted = true;
            }
            else if (c == delimiter)
            {
                row.Add(cell.ToString());
                cell.Clear();
            }
            else if (c == '\n' || c == '\r')
            {
                if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
                    i++;
                row.Add(cell.ToString());
                cell.Clear();
                result.Add(row);
                row = new List<string>();
            }
            else
            {
                cell.Append(c);
            }
        }

        if (cell.Length > 0 || row.Count > 0)
        {
            row.Add(cell.ToString());
            result.Add(row);
        }
        return result;
    }
}
