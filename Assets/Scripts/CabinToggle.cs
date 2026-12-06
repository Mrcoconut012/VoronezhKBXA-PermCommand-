using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRSimpleInteractable))]
public class CabinToggle : MonoBehaviour
{
    public Exhibit exhibit;
    public string step;                       // cabin_power или cabin_orient
    public string requiresStep;               // пусто для первого тумблера
    public string successKey;                 // vostok_ship_power_on / vostok_ship_orient_on
    public string notReadyKey = GuideKeys.VostokShipNotReady;

    public Transform lever;                   // рычаг тумблера, pivot у основания
    public Vector3 offEuler = new Vector3(-25f, 0f, 0f);
    public Vector3 onEuler = new Vector3(25f, 0f, 0f);
    public float flipTime = 0.15f;

    public Renderer[] lamps;                  // лампы, которые загораются
    public Color lampColor = new Color(0.2f, 1f, 0.3f);
    public float lampIntensity = 2f;
    public GameObject[] enableOnActivate;     // что включить (например, индикатор)

    bool isOn;
    Quaternion leverBase = Quaternion.identity;

    void Awake()
    {
        GetComponent<XRSimpleInteractable>().selectEntered.AddListener(_ => Press());

        if (lever != null)
        {
            leverBase = lever.localRotation;
            lever.localRotation = leverBase * Quaternion.Euler(offEuler);
        }

        SetLamps(false);
        foreach (var go in enableOnActivate)
            if (go != null) go.SetActive(false);
    }

    public void Press()
    {
        if (PauseService.IsPaused || isOn) return;

        if (exhibit != null && !string.IsNullOrEmpty(requiresStep) && !exhibit.IsStepDone(requiresStep))
        {
            Debug.Log($"[Cabin] {step}: сначала нужен шаг {requiresStep}");
            GuideRobot.Instance?.Say(notReadyKey);
            return;
        }

        isOn = true;
        Debug.Log($"[Cabin] {step}: включено");

        StartCoroutine(Flip());
        SetLamps(true);

        foreach (var go in enableOnActivate)
            if (go != null) go.SetActive(true);

        // Реплика идёт до шага: если это последний шаг, финальная фраза экспоната её перекроет
        if (!string.IsNullOrEmpty(successKey))
            GuideRobot.Instance?.Say(successKey);

        exhibit?.CompleteStep(step);
    }

    IEnumerator Flip()
    {
        if (lever == null) yield break;

        Quaternion from = leverBase * Quaternion.Euler(offEuler);
        Quaternion to = leverBase * Quaternion.Euler(onEuler);
        float elapsed = 0f;

        while (elapsed < flipTime)
        {
            elapsed += Time.deltaTime;
            lever.localRotation = Quaternion.Slerp(from, to, Mathf.Clamp01(elapsed / flipTime));
            yield return null;
        }

        lever.localRotation = to;
    }

    void SetLamps(bool on)
    {
        foreach (var r in lamps)
        {
            if (r == null) continue;

            var m = r.material;   // отдельный экземпляр материала, чужие лампы не затрагивает
            if (on)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", lampColor * lampIntensity);
            }
            else
            {
                m.SetColor("_EmissionColor", Color.black);
            }
        }
    }
}