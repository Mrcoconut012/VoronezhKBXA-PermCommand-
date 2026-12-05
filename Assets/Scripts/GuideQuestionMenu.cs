using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GuideQuestionMenu : MonoBehaviour
{
    public static GuideQuestionMenu Instance { get; private set; }

    public GameObject panel;
    public TMP_Text title;
    public RectTransform buttonContainer;
    public Button buttonTemplate;
    public int maxLabelChars = 60;

    readonly List<Button> pool = new();

    void Awake()
    {
        Instance = this;
        buttonTemplate.gameObject.SetActive(false);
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

    // Открывается кнопкой вызова гида
    public void OpenFor(Exhibit exhibit)
    {
        if (exhibit == null || PauseService.IsPaused) return;

        title.text = "Задайте вопрос";

        int index = 0;
        for (int i = 0; i < exhibit.questionKeys.Count; i++)
        {
            string key = exhibit.questionKeys[i];
            string label = GetLabel(exhibit, i, key);
            SetButton(index, label, () => Ask(key));
            index++;
        }

        SetButton(index, "Продолжить", Close);
        index++;

        for (int i = index; i < pool.Count; i++)
            pool[i].gameObject.SetActive(false);

        panel.SetActive(true);
    }

    public void Close()
    {
        panel.SetActive(false);
    }

    void Ask(string key)
    {
        if (PauseService.IsPaused) return;
        GuideRobot.Instance?.Say(key);
    }

    void OnPauseChanged(bool paused)
    {
        if (paused) Close();
    }

    void SetButton(int index, string label, UnityAction action)
    {
        var button = GetButton(index);
        button.gameObject.SetActive(true);
        button.GetComponentInChildren<TMP_Text>().text = label;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(action);
    }

    Button GetButton(int index)
    {
        if (index < pool.Count) return pool[index];

        var button = Instantiate(buttonTemplate, buttonContainer);
        pool.Add(button);
        return button;
    }

    string GetLabel(Exhibit exhibit, int index, string key)
    {
        if (index < exhibit.questionLabels.Count && !string.IsNullOrEmpty(exhibit.questionLabels[index]))
            return Trim(exhibit.questionLabels[index]);

        string text = TtsDatabase.GetText(key) ?? key;
        int q = text.IndexOf('?');
        int dot = text.IndexOf('.');
        int end = q >= 0 ? q + 1 : (dot >= 0 ? dot + 1 : text.Length);

        return Trim(text.Substring(0, end));
    }

    string Trim(string label)
    {
        if (label.Length <= maxLabelChars) return label;
        return label.Substring(0, maxLabelChars - 1) + "…";
    }
}