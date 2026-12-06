using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    public CanvasGroup panel;               // CanvasGroup на панели меню
    public TMP_Text progressLabel;
    public RectTransform slotsContainer;    // объект с GridLayoutGroup
    public Image slotTemplate;              // выключенный образец слота
    public Color lockedColor = new Color(0.12f, 0.12f, 0.12f, 0.75f);
    public Color unlockedColor = Color.white;

    [Header("Положение перед игроком")]
    public Transform playerCamera;          // Main Camera внутри XR Origin
    public float distance = 1.2f;           // расстояние до меню, метров
    public float heightOffset = -0.05f;     // небольшой сдвиг вниз от уровня глаз

    readonly List<Image> slots = new();

    void Awake()
    {
        slotTemplate.gameObject.SetActive(false);
        SetOpen(false);
    }

    void OnEnable()
    {
        PauseService.PauseChanged += OnPauseChanged;
    }

    void OnDisable()
    {
        PauseService.PauseChanged -= OnPauseChanged;
    }

    void Start()
    {
        BuildSlots();

        if (AchievementSystem.Instance != null)
            AchievementSystem.Instance.Unlocked += OnAchievementUnlocked;

        Refresh();
    }

    void OnDestroy()
    {
        if (AchievementSystem.Instance != null)
            AchievementSystem.Instance.Unlocked -= OnAchievementUnlocked;
    }

    // Кнопка вызова меню (кнопка на контроллере или куб)
    public void Toggle()
    {
        PauseService.SetPaused(!PauseService.IsPaused);
    }

    // Кнопка «Продолжить»
    public void Resume()
    {
        PauseService.SetPaused(false);
    }

    // Кнопка «Перезапуск»
    public void Restart()
    {
        PauseService.Restart();
    }

    // Кнопка «Выход»
    public void Quit()
    {
        Debug.Log("[Menu] выход из приложения");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void OnPauseChanged(bool paused)
    {
        if (paused)
        {
            PlaceInFront();
            Refresh();
        }

        SetOpen(paused);
    }

    void OnAchievementUnlocked(AchievementEntry _)
    {
        Refresh();
    }

    // Ставит меню перед игроком по направлению взгляда, без наклона по вертикали
    void PlaceInFront()
    {
        if (playerCamera == null)
        {
            Debug.LogWarning("MenuController: не назначен Player Camera, меню останется на месте");
            return;
        }

        Vector3 forward = Vector3.ProjectOnPlane(playerCamera.forward, Vector3.up).normalized;
        if (forward.sqrMagnitude < 0.0001f) forward = Vector3.forward;

        transform.position = playerCamera.position + forward * distance + Vector3.up * heightOffset;
        transform.rotation = Quaternion.LookRotation(forward);
    }

    void SetOpen(bool open)
    {
        panel.alpha = open ? 1f : 0f;
        panel.interactable = open;
        panel.blocksRaycasts = open;
    }

    void BuildSlots()
    {
        var sys = AchievementSystem.Instance;
        if (sys == null) return;

        foreach (var entry in sys.achievements)
        {
            var img = Instantiate(slotTemplate, slotsContainer);
            img.gameObject.SetActive(true);
            img.name = "Slot_" + entry.id;
            img.sprite = entry.icon;
            img.preserveAspect = true;
            slots.Add(img);
        }
    }

    void Refresh()
    {
        var sys = AchievementSystem.Instance;
        if (sys == null) return;

        for (int i = 0; i < slots.Count && i < sys.achievements.Count; i++)
        {
            bool got = sys.IsUnlocked(sys.achievements[i].id);
            slots[i].color = got ? unlockedColor : lockedColor;
        }

        if (progressLabel != null)
            progressLabel.text = $"Достижения: {sys.CountUnlocked()} из {sys.achievements.Count}";
    }
}