using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PauseService
{
    public static bool IsPaused { get; private set; }

    // Подписываются меню и другие системы, которые должны реагировать на паузу
    public static event Action<bool> PauseChanged;

    public static void SetPaused(bool paused)
    {
        if (IsPaused == paused) return;

        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
        AudioListener.pause = paused;

        foreach (var anim in UnityEngine.Object.FindObjectsByType<Animator>(FindObjectsSortMode.None))
            anim.speed = paused ? 0f : 1f;

        if (GuideRobot.Instance != null)
            GuideRobot.Instance.OnPauseChanged(paused);

        PauseChanged?.Invoke(paused);
    }

    public static void Restart()
    {
        SetPaused(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}