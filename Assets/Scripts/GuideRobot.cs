using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuideRobot : MonoBehaviour
{
    public static GuideRobot Instance { get; private set; }

    public AudioSource voice;
    public GuideSubtitles subtitles;
    public float moveSpeed = 1.2f;
    public float turnSpeed = 3f;
    public float arriveDistance = 0.05f;
    public float readingCharsPerSecond = 14f;
    public bool teleportInsteadOfWalk = true;

    readonly Dictionary<string, AudioClip> clips = new();

    bool speaking;
    bool fallbackActive;
    float fallbackStart;
    float fallbackDuration;

    // true, пока гид говорит (по аудио или по таймеру)
    public bool IsSpeaking => speaking || fallbackActive;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        ValidateContent();
    }

    void Update()
    {
        if (speaking)
        {
            if (voice == null || voice.clip == null || !voice.isPlaying)
            {
                EndSpeech();
                return;
            }
            SetProgress(voice.time / voice.clip.length);
        }
        else if (fallbackActive)
        {
            float t = (Time.unscaledTime - fallbackStart) / fallbackDuration;
            if (t >= 1f)
            {
                EndSpeech();
                return;
            }
            SetProgress(t);
        }
    }

    public void Say(string key)
    {
        if (string.IsNullOrEmpty(key)) return;

        var clip = GetClip(key);
        var text = TtsDatabase.GetText(key);

        Debug.Log($"[Guide] Say('{key}'), voice={(voice != null)}, clip={(clip != null)}, text={(text != null)}, paused={PauseService.IsPaused}");

        EndSpeech();

        if (clip != null && voice != null)
        {
            voice.clip = clip;
            voice.Play();
            speaking = true;
        }
        else
        {
            Debug.LogWarning($"Guide: нет аудио для '{key}', субтитры идут по таймеру");
            fallbackActive = true;
            fallbackStart = Time.unscaledTime;
            fallbackDuration = Mathf.Max(1f, (text?.Length ?? 0) / readingCharsPerSecond);
        }

        if (string.IsNullOrEmpty(text))
        {
            Debug.LogWarning($"Guide: нет текста для '{key}'");
            return;
        }

        if (subtitles != null) subtitles.Show(text);
    }

    public void Stop()
    {
        if (voice != null) voice.Stop();
        EndSpeech();
    }

    public void OnPauseChanged(bool paused)
    {
        if (paused) Stop();
    }

    // Переход к точке экспоната: телепорт или ходьба, в зависимости от флага
    public void GoTo(Transform point)
    {
        if (point == null || PauseService.IsPaused) return;

        if (teleportInsteadOfWalk)
        {
            TeleportTo(point);
            return;
        }

        StopAllCoroutines();
        StartCoroutine(MoveTo(point));
    }

    // Мгновенное перемещение к точке, без прохода через зал
    public void TeleportTo(Transform point)
    {
        if (point == null) return;

        StopAllCoroutines();
        transform.SetPositionAndRotation(point.position, point.rotation);
    }

    void SetProgress(float progress)
    {
        if (subtitles != null) subtitles.SetProgress(progress);
    }

    void EndSpeech()
    {
        speaking = false;
        fallbackActive = false;
        if (subtitles != null) subtitles.Hide();
    }

    AudioClip GetClip(string key)
    {
        if (!clips.TryGetValue(key, out var clip))
        {
            clip = Resources.Load<AudioClip>("Audio/Guide/" + key);
            clips[key] = clip;
        }
        return clip;
    }

    void ValidateContent()
    {
        foreach (var key in GuideKeys.All)
        {
            if (string.IsNullOrEmpty(TtsDatabase.GetText(key)))
                Debug.LogWarning($"Guide: нет текста '{key}' в базе");

            if (GetClip(key) == null)
                Debug.LogWarning($"Guide: нет аудио '{key}' в Resources/Audio/Guide");
        }
    }

    IEnumerator MoveTo(Transform target)
    {
        while (Vector3.Distance(transform.position, target.position) > arriveDistance)
        {
            if (!PauseService.IsPaused)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position, target.position, moveSpeed * Time.deltaTime);

                Vector3 dir = target.position - transform.position;
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.0001f)
                {
                    transform.rotation = Quaternion.Slerp(
                        transform.rotation,
                        Quaternion.LookRotation(dir),
                        Time.deltaTime * turnSpeed);
                }
            }
            yield return null;
        }
    }
}