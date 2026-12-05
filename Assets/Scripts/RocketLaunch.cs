using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class RocketLaunch : MonoBehaviour
{
    public Exhibit exhibit;
    public RocketAssembly assembly;
    public Transform rocketBody;            // Model: то, что поднимается
    public ParticleSystem smoke;            // необязательно
    public XRSimpleInteractable lever;      // рычаг: подписка в коде, привязка в инспекторе не нужна
    public float countdownSeconds = 10f;
    public float liftHeight = 0.5f;         // метров
    public float liftTime = 3f;
    public string launchStep = "launch";

    bool launching;
    bool launched;

    void Awake()
    {
        if (lever != null)
            lever.selectEntered.AddListener(_ => StartLaunch());
        else
            Debug.LogWarning("RocketLaunch: не назначен Lever, запуск только через событие в инспекторе");
    }

    public void StartLaunch()
    {
        Debug.Log($"[Launch] нажат рычаг: launching={launching}, launched={launched}, paused={PauseService.IsPaused}");

        if (PauseService.IsPaused || launching || launched) return;

        if (assembly == null)
        {
            Debug.LogError("RocketLaunch: не назначен Assembly");
            return;
        }

        if (rocketBody == null)
        {
            Debug.LogError("RocketLaunch: не назначен Rocket Body");
            return;
        }

        if (!assembly.IsAssembled)
        {
            Debug.Log("[Launch] ракета ещё не собрана");
            GuideRobot.Instance?.Say(GuideKeys.VostokRocketNotReady);
            return;
        }

        launching = true;
        GuideRobot.Instance?.Say(GuideKeys.VostokRocketCountdown);
        StartCoroutine(LaunchSequence());
    }

    IEnumerator LaunchSequence()
    {
        Debug.Log("[Launch] отсчёт начат");
        yield return WaitUnpaused(countdownSeconds);

        Debug.Log("[Launch] старт");
        GuideRobot.Instance?.Say(GuideKeys.VostokRocketLaunch);
        if (smoke != null) smoke.Play();

        Vector3 startPos = rocketBody.position;
        Vector3 endPos = startPos + Vector3.up * liftHeight;
        float elapsed = 0f;

        while (elapsed < liftTime)
        {
            if (!PauseService.IsPaused)
            {
                elapsed += Time.deltaTime;
                float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / liftTime));
                rocketBody.position = Vector3.Lerp(startPos, endPos, k);
            }
            yield return null;
        }

        rocketBody.position = endPos;
        launched = true;
        launching = false;

        if (exhibit != null)
        {
            if (!exhibit.CanTakeStep(launchStep))
                Debug.LogWarning($"RocketLaunch: шаг '{launchStep}' не засчитан. Проверьте, что он есть в Required Steps у Exhibit");

            exhibit.CompleteStep(launchStep);
        }
    }

    IEnumerator WaitUnpaused(float seconds)
    {
        float elapsed = 0f;
        while (elapsed < seconds)
        {
            if (!PauseService.IsPaused) elapsed += Time.deltaTime;
            yield return null;
        }
    }
}