using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class RocketLaunch : MonoBehaviour
{
    public Exhibit exhibit;
    public RocketAssembly assembly;
    public Transform rocketBody;            // Model: то, что поднимается и опускается
    public ParticleSystem smoke;            // необязательно
    public XRSimpleInteractable lever;      // рычаг: подписка в коде
    public float countdownSeconds = 10f;
    public float liftHeight = 0.5f;         // метров
    public float liftTime = 3f;
    public float hoverTime = 4f;            // сколько ракета висит наверху
    public float descendTime = 4f;          // за сколько опускается обратно
    public string launchStep = "launch";

    bool launching;
    bool launched;
    Vector3 homePos;

    void Awake()
    {
        if (lever != null)
            lever.selectEntered.AddListener(_ => StartLaunch());
        else
            Debug.LogWarning("RocketLaunch: не назначен Lever");
    }

    void Start()
    {
        if (rocketBody != null)
            homePos = rocketBody.position;
    }

    public void StartLaunch()
    {
        if (PauseService.IsPaused || launching || launched) return;

        if (assembly == null || rocketBody == null)
        {
            Debug.LogError("RocketLaunch: не назначен Assembly или Rocket Body");
            return;
        }

        if (!assembly.IsAssembled)
        {
            GuideRobot.Instance?.Say(GuideKeys.VostokRocketNotReady);
            return;
        }

        launching = true;
        GuideRobot.Instance?.Say(GuideKeys.VostokRocketCountdown);
        StartCoroutine(LaunchSequence());
    }

    IEnumerator LaunchSequence()
    {
        yield return WaitUnpaused(countdownSeconds);

        GuideRobot.Instance?.Say(GuideKeys.VostokRocketLaunch);
        if (smoke != null) smoke.Play();

        // Подъём
        yield return MoveBody(homePos, homePos + Vector3.up * liftHeight, liftTime);

        // Засчитываем запуск сразу после подъёма, не дожидаясь возврата
        launched = true;
        launching = false;

        if (exhibit != null)
        {
            if (!exhibit.CanTakeStep(launchStep))
                Debug.LogWarning($"RocketLaunch: шаг '{launchStep}' не засчитан. Проверьте Required Steps");

            exhibit.CompleteStep(launchStep);
        }

        // Висит наверху
        yield return WaitUnpaused(hoverTime);

        // Возврат на землю
        if (smoke != null) smoke.Stop();
        yield return MoveBody(homePos + Vector3.up * liftHeight, homePos, descendTime);

        // Ракета снова стоит на месте, можно повторить запуск
        launched = false;
    }

    IEnumerator MoveBody(Vector3 from, Vector3 to, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (!PauseService.IsPaused)
            {
                elapsed += Time.deltaTime;
                float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
                rocketBody.position = Vector3.Lerp(from, to, k);
            }
            yield return null;
        }

        rocketBody.position = to;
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