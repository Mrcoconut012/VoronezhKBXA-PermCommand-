using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FinalScreen : MonoBehaviour
{
    public CanvasGroup group;             // CanvasGroup на Panel финального окна
    public TMP_Text title;                // «Поздравляем!»
    public TMP_Text message;              // текст поздравления
    public RectTransform listContainer;   // объект с GridLayoutGroup или VerticalLayoutGroup
    public Image itemTemplate;            // выключенный образец строки
    public float fadeTime = 1f;
    public string finalKey = GuideKeys.GameFinished;

    bool shown;

    void Awake()
    {
        itemTemplate.gameObject.SetActive(false);
        Hide();
    }

    void OnEnable()
    {
        if (AchievementSystem.Instance != null)
            AchievementSystem.Instance.Unlocked += OnUnlocked;
    }

    void OnDisable()
    {
        if (AchievementSystem.Instance != null)
            AchievementSystem.Instance.Unlocked -= OnUnlocked;
    }

    void Start()
    {
        BuildList();
    }

    void OnUnlocked(AchievementEntry _)
    {
        if (shown) return;

        var sys = AchievementSystem.Instance;
        if (sys == null) return;

        if (sys.CountUnlocked() >= sys.achievements.Count)
        {
            shown = true;
            StartCoroutine(FadeIn());
        }
    }

    void BuildList()
    {
        var sys = AchievementSystem.Instance;
        if (sys == null || listContainer == null) return;

        foreach (var entry in sys.achievements)
        {
            var img = Instantiate(itemTemplate, listContainer);
            img.gameObject.SetActive(true);
            img.sprite = entry.icon;
            img.preserveAspect = true;
        }
    }

    System.Collections.IEnumerator FadeIn()
    {
        if (title != null) title.text = "Поздравляем!";
        if (message != null) message.text = "Вы прошли всю экскурсию и получили все достижения.";

        GuideRobot.Instance?.Say(finalKey);

        float t = 0f;
        group.blocksRaycasts = true;
        group.interactable = true;

        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;
            group.alpha = Mathf.Clamp01(t / fadeTime);
            yield return null;
        }

        group.alpha = 1f;
    }

    void Hide()
    {
        group.alpha = 0f;
        group.blocksRaycasts = false;
        group.interactable = false;
    }
}