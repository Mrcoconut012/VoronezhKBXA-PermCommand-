using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class TtsItem
{
    public string key;
    public string filename;
    public string text;
}

[Serializable]
public class TtsGroup
{
    public string folder;
    public TtsItem[] items;
}

[Serializable]
public class TtsDatabaseFile
{
    public string project;
    public TtsGroup[] groups;
}

public static class TtsDatabase
{
    static readonly Dictionary<string, string> texts = new();
    static bool loaded;

    public static void EnsureLoaded()
    {
        if (loaded) return;
        loaded = true;

        var asset = Resources.Load<TextAsset>("Guide/spisok");
        if (asset == null)
        {
            Debug.LogError("TtsDatabase: не найден Resources/Guide/spisok.json");
            return;
        }

        var db = JsonUtility.FromJson<TtsDatabaseFile>(asset.text);
        if (db?.groups == null) return;

        foreach (var group in db.groups)
        {
            if (group.items == null) continue;
            foreach (var item in group.items)
            {
                if (!string.IsNullOrEmpty(item.key))
                    texts[item.key] = item.text;
            }
        }
    }

    public static string GetText(string key)
    {
        EnsureLoaded();
        return texts.TryGetValue(key, out var text) ? text : null;
    }
}