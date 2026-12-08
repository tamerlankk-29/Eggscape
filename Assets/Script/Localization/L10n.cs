using System;
using System.Collections.Generic;
using UnityEngine;

// Языки игры: kk / ru / en. Все тексты - в одной таблице Assets/Resources/Localization/strings.txt
// (через Tab: key, en, ru, kk, match). Выбранный язык хранится в save.json (settings.language).
// Своя маленькая система вместо пакета Localization: таблица видна целиком, работает без настройки в редакторе.
public static class L10n
{
    public static readonly string[] Codes = { "kk", "ru", "en" };
    const string DefaultCode = "kk";

    static Dictionary<string, string[]> table;   // key -> [en, ru, kk]
    static Dictionary<string, string> matchPrefix; // key -> начало старого текста (для инструмента редактора)

    public static event Action Changed;          // язык поменялся -> все LocalizedText обновляются

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        table = null;
        matchPrefix = null;
        Changed = null;
    }

    public static string Current
    {
        get
        {
            string c = SaveSystem.Data.settings.language;
            return IsValid(c) ? c : DefaultCode;
        }
    }

    public static bool IsValid(string code)
    {
        return Array.IndexOf(Codes, code) >= 0;
    }

    // Кнопки ҚАЗ / РУС / ENG в настройках
    public static void SetLanguage(string code)
    {
        if (!IsValid(code)) return;
        SaveSystem.Data.settings.language = code;
        SaveSystem.Save();                        // язык помнится после перезапуска
        Changed?.Invoke();
    }

    public static string Get(string key)
    {
        Load();
        if (!table.TryGetValue(key, out string[] v)) return key;   // забыли ключ - видно сразу
        string s = v[Column(Current)];
        return string.IsNullOrEmpty(s) ? v[0] : s;                 // нет перевода - английский
    }

    public static string Format(string key, params object[] args)
    {
        return string.Format(Get(key), args);
    }

    static int Column(string code)
    {
        if (code == "ru") return 1;
        if (code == "kk") return 2;
        return 0;
    }

    // Для инструмента редактора: какой ключ у уже написанного в сцене текста
    public static bool TryFindKey(string text, out string key)
    {
        Load();
        key = null;
        string n = Normalize(text);
        if (n.Length == 0) return false;
        foreach (var pair in table)
            foreach (string value in pair.Value)
                if (Normalize(value) == n) { key = pair.Key; return true; }
        foreach (var pair in matchPrefix)
            if (n.StartsWith(Normalize(pair.Value))) { key = pair.Key; return true; }
        return false;
    }

    static string Normalize(string s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        return string.Join(" ", s.Replace("\\n", " ").Split((char[])null, StringSplitOptions.RemoveEmptyEntries)).ToLowerInvariant();
    }

    static void Load()
    {
        if (table != null) return;
        table = new Dictionary<string, string[]>();
        matchPrefix = new Dictionary<string, string>();
        TextAsset file = Resources.Load<TextAsset>("Localization/strings");
        if (file == null) { Debug.LogError("No Assets/Resources/Localization/strings.txt"); return; }
        foreach (string raw in file.text.Split('\n'))
        {
            string line = raw.TrimEnd('\r');
            if (line.Length == 0 || line.StartsWith("#")) continue;
            string[] p = line.Split('\t');
            if (p.Length < 4) continue;
            table[p[0]] = new[] { Unescape(p[1]), Unescape(p[2]), Unescape(p[3]) };
            if (p.Length > 4 && p[4].Length > 0) matchPrefix[p[0]] = p[4];
        }
    }

    static string Unescape(string s)
    {
        return s.Replace("\\n", "\n");
    }
}
