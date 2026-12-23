using System;
using System.Collections.Generic;
using UnityEngine;

// PORT: PlayerPrefs became PortSaves here (see SaveManager)
public static class Localization
{
    public static bool localizationHasBeenSet = false;
    private static string[] mLanguages = null;
    private static Dictionary<string, string> mOldDictionary = new Dictionary<string, string>();
    private static Dictionary<string, string[]> mDictionary = new Dictionary<string, string[]>();
    private static int mLanguageIndex = -1;
    private static string mLanguage;

    // 0xcd6db0, 0xcd6f20
    public static Dictionary<string, string[]> dictionary
    {
        get
        {
            if (!localizationHasBeenSet)
            {
                language = PortSaves.GetString("Language", "English");
            }
            return mDictionary;
        }
        set
        {
            localizationHasBeenSet = value != null;
            mDictionary = value;
        }
    }

    // 0xcd6f8c
    public static string[] knownLanguages
    {
        get
        {
            if (!localizationHasBeenSet)
            {
                LoadDictionary(PortSaves.GetString("Language", "English"));
            }
            return mLanguages;
        }
    }

    // 0xcd72c4, 0xcd6e80
    public static string language
    {
        get
        {
            if (string.IsNullOrEmpty(mLanguage))
            {
                string[] known = knownLanguages;
                mLanguage = PortSaves.GetString("Language", known != null ? known[0] : "English");
                LoadAndSelect(mLanguage);
            }
            return mLanguage;
        }
        set
        {
            if (mLanguage != value)
            {
                mLanguage = value;
                LoadAndSelect(value);
            }
        }
    }

    // 0xcd705c
    private static bool LoadDictionary(string value)
    {
        TextAsset asset = localizationHasBeenSet ? null : Resources.Load("Localization", typeof(TextAsset)) as TextAsset;
        localizationHasBeenSet = true;
        if (asset != null && LoadCSV(asset))
        {
            return true;
        }
        if (string.IsNullOrEmpty(value))
        {
            return false;
        }
        asset = Resources.Load(value, typeof(TextAsset)) as TextAsset;
        if (asset != null)
        {
            Load(asset);
            return true;
        }
        return false;
    }

    // 0xcd73e8
    private static bool LoadAndSelect(string value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            if (mDictionary.Count == 0 && !LoadDictionary(value))
            {
                return false;
            }
            if (SelectLanguage(value))
            {
                return true;
            }
        }
        mOldDictionary.Clear();
        if (string.IsNullOrEmpty(value))
        {
            PortSaves.DeleteKey("Language");
        }
        return false;
    }

    // 0xcd7810
    public static void Load(TextAsset asset)
    {
        ByteReader reader = new ByteReader(asset);
        Set(asset.name, reader.ReadDictionary());
    }

    // 0xcd752c
    public static bool LoadCSV(TextAsset asset)
    {
        ByteReader reader = new ByteReader(asset);
        BetterList<string> values = reader.ReadCSV();
        if (values.size < 2)
        {
            return false;
        }
        values[0] = "KEY";
        if (!string.Equals(values[0], "KEY"))
        {
            Debug.LogError("Invalid localization CSV file. The first value is expected to be 'KEY', followed by language columns.\nInstead found '" + values[0] + "'", asset);
            return false;
        }
        mLanguages = new string[values.size - 1];
        for (int i = 0; i < mLanguages.Length; i++)
        {
            mLanguages[i] = values[i + 1];
        }
        mDictionary.Clear();
        while (values != null)
        {
            AddCSV(values);
            values = reader.ReadCSV();
        }
        return true;
    }

    // 0xcd78bc
    private static bool SelectLanguage(string language)
    {
        mLanguageIndex = -1;
        if (mDictionary.Count == 0)
        {
            return false;
        }
        if (mDictionary.TryGetValue("KEY", out string[] keys))
        {
            for (int i = 0; i < keys.Length; i++)
            {
                if (keys[i] == language)
                {
                    mOldDictionary.Clear();
                    mLanguageIndex = i;
                    mLanguage = language;
                    PortSaves.SetString("Language", mLanguage);
                    return true;
                }
            }
        }
        return false;
    }

    // 0xcd7ba0
    private static void AddCSV(BetterList<string> values)
    {
        if (values.size < 2)
        {
            return;
        }
        string[] texts = new string[values.size - 1];
        for (int i = 1; i < values.size; i++)
        {
            texts[i - 1] = values[i];
        }
        mDictionary.Add(values[0], texts);
    }

    // 0xcd7a84
    public static void Set(string languageName, Dictionary<string, string> dictionary)
    {
        mLanguage = languageName;
        PortSaves.SetString("Language", mLanguage);
        mOldDictionary = dictionary;
        localizationHasBeenSet = false;
        mLanguageIndex = -1;
        mLanguages = new string[] { languageName };
    }

    // 0xcd7d10: the text for phones (" Mobile") is asked for first, as in the Android build
    public static string Get(string key)
    {
        if (!localizationHasBeenSet)
        {
            language = PortSaves.GetString("Language", "English");
        }
        string mobileKey = key + " Mobile";
        if (mLanguageIndex != -1 && mDictionary.TryGetValue(mobileKey, out string[] texts))
        {
            if (mLanguageIndex < texts.Length)
            {
                return texts[mLanguageIndex];
            }
        }
        else if (mOldDictionary.TryGetValue(mobileKey, out string text))
        {
            return text;
        }
        if (mLanguageIndex != -1 && mDictionary.TryGetValue(key, out texts))
        {
            if (mLanguageIndex < texts.Length)
            {
                return texts[mLanguageIndex];
            }
        }
        else if (mOldDictionary.TryGetValue(key, out string text))
        {
            return text;
        }
        return key;
    }

    // 0xcd8008
    [Obsolete]
    public static string Localize(string key)
    {
        return Get(key);
    }

    // 0xcd805c
    public static bool Exists(string key)
    {
        if (mLanguageIndex != -1)
        {
            return mDictionary.ContainsKey(key);
        }
        return mOldDictionary.ContainsKey(key);
    }
}
