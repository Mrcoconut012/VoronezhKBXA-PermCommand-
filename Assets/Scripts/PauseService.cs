using UnityEngine;
using UnityEngine.SceneManagement;

public static class PauseService
{
    public static bool IsPaused { get; private set; }

    public static void SetPaused(bool paused)
    {
        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;     // таймеры на WaitForSeconds и анимации останавливаются
        AudioListener.pause = paused;           // звук, включая реплики гида

        foreach (var anim in Object.FindObjectsByType<Animator>(FindObjectsSortMode.None))
            anim.speed = paused ? 0f : 1f;
    }

    public static void Restart()
    {
        SetPaused(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}