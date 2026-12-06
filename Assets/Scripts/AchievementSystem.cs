using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AchievementEntry
{
    public string id;
    public string title;

    public Sprite icon;               // спрайт из карты ачивок
    public string linkedItemId;       // ID предмета коллекции, за который выдаётся ачивка
    public bool allCollected;         // true: выдаётся, когда собраны все предметы
}

public class AchievementSystem : MonoBehaviour
{
    public static AchievementSystem Instance { get; private set; }

    public List<AchievementEntry> achievements = new();
    public float finalDelay = 0.5f;       // минимальная пауза после предыдущей речи, сек

    readonly HashSet<string> unlocked = new();
    bool finishedPlayed;

    public event Action<AchievementEntry> Unlocked;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (CollectionManager.Instance != null)
            CollectionManager.Instance.ItemAdded += OnItemAdded;
        else
            Debug.LogWarning("AchievementSystem: на сцене нет CollectionManager");
    }

    void OnDestroy()
    {
        if (CollectionManager.Instance != null)
            CollectionManager.Instance.ItemAdded -= OnItemAdded;
    }

    public bool IsUnlocked(string id) => unlocked.Contains(id);

    public int CountUnlocked()
    {
        int n = 0;
        foreach (var a in achievements)
            if (unlocked.Contains(a.id)) n++;
        return n;
    }

    public void Unlock(string id)
    {
        if (string.IsNullOrEmpty(id) || unlocked.Contains(id)) return;

        var entry = Find(id);
        if (entry == null)
        {
            Debug.LogWarning($"AchievementSystem: нет ачивки с id '{id}'");
            return;
        }

        unlocked.Add(id);
        Debug.Log($"[Achievement] получена: {entry.title}");

        Unlocked?.Invoke(entry);

        CheckAllUnlocked();
    }

    AchievementEntry Find(string id)
    {
        return achievements.Find(a => a.id == id);
    }

    void OnItemAdded(string itemId)
    {
        Debug.Log($"[Achievement] предмет добавлен: '{itemId}', ачивок: {achievements.Count}");

        foreach (var a in achievements)
        {
            if (!a.allCollected && a.linkedItemId == itemId)
                Unlock(a.id);
        }

        if (CollectionManager.Instance != null && CollectionManager.Instance.IsAllCollected)
        {
            foreach (var a in achievements)
                if (a.allCollected) Unlock(a.id);
        }
    }

    void CheckAllUnlocked()
    {
        if (finishedPlayed) return;
        if (achievements.Count == 0) return;
        if (CountUnlocked() < achievements.Count) return;

        finishedPlayed = true;
        Debug.Log("[Achievement] все ачивки получены, финал ждёт окончания речи");

        StartCoroutine(PlayFinalWhenQuiet());
    }

    // Ждём, пока закончится текущая реплика (например, финал экспоната), и только потом финал
    IEnumerator PlayFinalWhenQuiet()
    {
        yield return new WaitForSecondsRealtime(finalDelay);

        if (GuideRobot.Instance == null)
        {
            Debug.LogError("[Achievement] GuideRobot.Instance пустой, финал не звучит");
            yield break;
        }

        while (GuideRobot.Instance.IsSpeaking || PauseService.IsPaused)
            yield return null;

        GuideRobot.Instance.Say(GuideKeys.GameFinished);
    }
}