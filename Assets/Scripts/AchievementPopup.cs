using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AchievementPopup : MonoBehaviour
{
    public CanvasGroup group;      // CanvasGroup на Panel всплывающего окна
    public Image icon;
    public TMP_Text title;
    public float showTime = 3f;
    public float fadeTime = 0.5f;

    Coroutine running;

    void Awake()
    {
        group.alpha = 0f;
        group.blocksRaycasts = false;
        group.interactable = false;
    }

    public void Show(AchievementEntry entry)
    {
        if (entry == null) return;

        icon.sprite = entry.icon;
        icon.enabled = entry.icon != null;
        title.text = "Достижение: " + entry.title;

        if (running != null) StopCoroutine(running);
        running = StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        group.alpha = 1f;

        float t = 0f;
        while (t < showTime)
        {
            if (!PauseService.IsPaused) t += Time.unscaledDeltaTime;
            yield return null;
        }

        t = 0f;
        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;
            group.alpha = 1f - Mathf.Clamp01(t / fadeTime);
            yield return null;
        }

        group.alpha = 0f;
        running = null;
    }
}