using TMPro;
using UnityEngine;
public class PauseMenu : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text progressLabel;

    void Awake()
    {
        panel.SetActive(false);
    }

    void OnEnable()
    {
        PauseService.PauseChanged += OnPauseChanged;
    }

    void OnDisable()
    {
        PauseService.PauseChanged -= OnPauseChanged;
    }

    // Кнопка открытия/закрытия паузы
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

    void OnPauseChanged(bool paused)
    {
        panel.SetActive(paused);
        if (paused) RefreshProgress();
    }

    void RefreshProgress()
    {
        if (progressLabel == null) return;

        var cm = CollectionManager.Instance;
        int count = cm != null ? cm.Count : 0;
        int total = cm != null ? cm.totalItems : 6;

        progressLabel.text = $"Собрано предметов: {count} из {total}";
    }
}