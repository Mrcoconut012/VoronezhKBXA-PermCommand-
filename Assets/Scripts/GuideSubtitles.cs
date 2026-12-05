using TMPro;
using UnityEngine;

public class GuideSubtitles : MonoBehaviour
{
    public GameObject root;
    public TMP_Text label;

    int totalChars;
    int lastVisible = -1;

    void Awake()
    {
        Hide();
    }

    public void Show(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            Hide();
            return;
        }

        label.text = text;
        label.ForceMeshUpdate();
        totalChars = label.text.Length;
        lastVisible = -1;
        label.maxVisibleCharacters = 0;
        SetVisible(true);
    }

    // progress от 0 до 1: сколько реплики уже прозвучало
    public void SetProgress(float progress)
    {
        if (totalChars == 0) return;

        progress = Mathf.Clamp01(progress);
        int target = Mathf.CeilToInt(progress * totalChars);

        // дотягиваем до конца слова, чтобы не показывать половину слова
        string t = label.text;
        while (target > 0 && target < totalChars
               && !char.IsWhiteSpace(t[target - 1])
               && !char.IsWhiteSpace(t[target]))
        {
            target++;
        }

        if (target != lastVisible)
        {
            label.maxVisibleCharacters = target;
            lastVisible = target;
        }
    }

    public void Hide()
    {
        totalChars = 0;
        lastVisible = -1;
        SetVisible(false);
    }

    void SetVisible(bool visible)
    {
        var go = root != null ? root : label.gameObject;
        if (go.activeSelf != visible) go.SetActive(visible);
    }
}