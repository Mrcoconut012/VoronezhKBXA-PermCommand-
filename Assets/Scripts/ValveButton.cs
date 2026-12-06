using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRSimpleInteractable))]
public class ValveButton : MonoBehaviour
{
    public Exhibit exhibit;
    public string step;                       // fuel_open или oxidizer_open
    public string successKey;                 // необязательно: реплика при открытии
    public string notReadyKey;                // необязательно: реплика, если нельзя открыть

    public Transform button;                  // сама кнопка, которая утапливается
    public Vector3 pressOffset = new Vector3(0f, -0.01f, 0f);  // на сколько утапливается
    public float pressTime = 0.1f;

    [Header("Подсветка труб")]
    public Renderer[] pipes;
    public Color glowColor = Color.cyan;
    public float glowIntensity = 2f;

    bool isOpen;
    Vector3 buttonRestPos;

    void Awake()
    {
        GetComponent<XRSimpleInteractable>().selectEntered.AddListener(_ => Press());

        if (button != null) buttonRestPos = button.localPosition;
        SetGlow(0f);
    }

    public void Press()
    {
        if (PauseService.IsPaused || isOpen) return;
        if (exhibit == null) return;

        if (!exhibit.CanTakeStep(step))
        {
            if (!string.IsNullOrEmpty(notReadyKey))
                GuideRobot.Instance?.Say(notReadyKey);
            return;
        }

        isOpen = true;
        StartCoroutine(PressAnimation());
        SetGlow(1f);

        if (!string.IsNullOrEmpty(successKey))
            GuideRobot.Instance?.Say(successKey);

        exhibit.CompleteStep(step);
    }

    System.Collections.IEnumerator PressAnimation()
    {
        if (button == null) yield break;

        Vector3 start = buttonRestPos;
        Vector3 end = buttonRestPos + pressOffset;
        float elapsed = 0f;

        while (elapsed < pressTime)
        {
            elapsed += Time.deltaTime;
            button.localPosition = Vector3.Lerp(start, end, Mathf.Clamp01(elapsed / pressTime));
            yield return null;
        }

        button.localPosition = end;
    }

    void SetGlow(float k)
    {
        if (pipes == null) return;

        foreach (var r in pipes)
        {
            if (r == null) continue;

            var m = r.material;
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", glowColor * glowIntensity * k);
        }
    }
}