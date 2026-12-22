using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

// Only LocalizedString is part of the public localization API.
internal static class LocalizedStringCache
{
    private static readonly Dictionary<string, Dictionary<string, string>> Tables =
        new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);
    private static readonly HashSet<string> MissingKeys = new HashSet<string>(StringComparer.Ordinal);

    private static string _language;
    private static int _version;

    internal static int Version
    {
        get
        {
            // Match TextLoader, including changes made by LocalizationToggler.
            string language = PlayerPrefs.GetString("Language", "RU");
            if (_language != language)
            {
                Clear();
                _language = language;
            }

            return _version;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay()
    {
        Clear();
    }

    internal static void Clear()
    {
        Tables.Clear();
        MissingKeys.Clear();
        _language = null;
        // Do not reset to zero: instances can survive when domain reload is disabled.
        unchecked { _version++; }
    }

    // Called after Version has synchronized the current language.
    internal static string Resolve(string key)
    {
        int separator = key.LastIndexOf('/');
        if (separator <= 0 || separator == key.Length - 1 || key.IndexOf('\\') >= 0)
        {
            WarnMissing(key, "Expected a localization key in the form 'path/to/table/CODE': " + key);
            return key;
        }

        string tablePath = key.Substring(0, separator);
        Dictionary<string, string> table;
        if (!Tables.TryGetValue(tablePath, out table))
        {
            table = LoadTable("Localization/" + _language + "/" + tablePath);
            // Cache missing files too, so another access does not repeat Resources.Load.
            Tables.Add(tablePath, table);
        }

        if (table == null)
            return key;

        string code = key.Substring(separator + 1);
        string value;
        if (table.TryGetValue(code, out value))
            return value;

        WarnMissing(key, "Missing localization key '" + key + "' for language " + _language + ".");
        return key;
    }

    private static Dictionary<string, string> LoadTable(string resourcePath)
    {
        TextAsset asset = Resources.Load<TextAsset>(resourcePath);
        if (asset == null)
        {
            Debug.LogWarning("Missing localization table: Resources/" + resourcePath + ".txt");
            return null;
        }

        try
        {
            return ParseTable(asset.text, resourcePath);
        }
        finally
        {
            // Keep only parsed strings, not the native TextAsset and its source text.
            Resources.UnloadAsset(asset);
        }
    }

    private static Dictionary<string, string> ParseTable(string text, string resourcePath)
    {
        var table = new Dictionary<string, string>(StringComparer.Ordinal);
        using (var reader = new StringReader(text))
        {
            string line;
            int lineNumber = 0;
            while ((line = reader.ReadLine()) != null)
            {
                lineNumber++;
                if (lineNumber == 1 && line.Length > 0 && line[0] == '\uFEFF')
                    line = line.Substring(1);

                int first = 0;
                while (first < line.Length && char.IsWhiteSpace(line[first]))
                    first++;

                if (first == line.Length || line[first] == '#')
                    continue;

                int separator = line.IndexOf('=');
                if (separator < 0)
                {
                    WarnLine(resourcePath, lineNumber, "Expected CODE=value.");
                    continue;
                }

                string code = line.Substring(0, separator).Trim();
                if (code.Length == 0)
                {
                    WarnLine(resourcePath, lineNumber, "Empty localization code.");
                    continue;
                }

                if (table.ContainsKey(code))
                    WarnLine(resourcePath, lineNumber, "Duplicate code '" + code + "'; the last value is used.");

                // Split only at the first '=' and preserve whitespace in the value.
                table[code] = DecodeEscapes(line.Substring(separator + 1));
            }
        }

        return table;
    }

    private static string DecodeEscapes(string value)
    {
        if (value.IndexOf('\\') < 0)
            return value;

        var result = new StringBuilder(value.Length);
        for (int i = 0; i < value.Length; i++)
        {
            char character = value[i];
            if (character != '\\' || i + 1 == value.Length)
            {
                result.Append(character);
                continue;
            }

            char escaped = value[++i];
            switch (escaped)
            {
                case 'n': result.Append('\n'); break;
                case 'r': result.Append('\r'); break;
                case 't': result.Append('\t'); break;
                case '\\': result.Append('\\'); break;
                case '"': result.Append('"'); break;
                default: result.Append('\\').Append(escaped); break;
            }
        }

        return result.ToString();
    }

    private static void WarnMissing(string key, string message)
    {
        if (MissingKeys.Add(key))
            Debug.LogWarning(message);
    }

    private static void WarnLine(string resourcePath, int lineNumber, string message)
    {
        Debug.LogWarning("Localization: " + resourcePath + ".txt:" + lineNumber + ": " + message);
    }
}
