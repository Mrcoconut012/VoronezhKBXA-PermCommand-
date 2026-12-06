using UnityEngine;

public class LeverValve : MonoBehaviour
{
    public Exhibit exhibit;
    public string step;                                     // fuel_open или oxidizer_open
    public string requiresStep;
    public string successKey;                               // реплика при открытии
    public string notReadyKey = GuideKeys.Rd0109NotReady;    // реплика, если предыдущий шаг не выполнен

    public Transform pivot;                                 // основание рычага, вокруг которого он качается
    public Vector3 axis = Vector3.right;                  // ось качания в локальных координатах pivot
    public float closedAngle = 0f;                        // угол закрытого положения
    public float openAngle = 60f;                         // угол открытого положения

    [Header("Подсветка труб")]
    public Renderer[] pipes;
    public Color glowColor = Color.cyan;
    public float glowIntensity = 2f;

    Quaternion pivotBase;
    bool fired;

    void Awake()
    {
        if (pivot == null) pivot = transform;
        pivotBase = pivot.localRotation;

        ApplyAngle(closedAngle);
        ApplyGlow(0f);
    }

    void OnMouseDown()
    {
        Trigger();
    }

    public void Trigger()
    {
        if (PauseService.IsPaused || fired) return;
        if (exhibit == null) return;

        if (!string.IsNullOrEmpty(requiresStep) && !exhibit.IsStepDone(requiresStep))
        {
            GuideRobot.Instance?.Say(notReadyKey);
            return;
        }

        if (!exhibit.CanTakeStep(step)) return;

        fired = true;
        ApplyAngle(openAngle);
        ApplyGlow(1f);

        if (!string.IsNullOrEmpty(successKey))
            GuideRobot.Instance?.Say(successKey);

        Debug.Log($"[LeverValve] сработал {step}, exhibit={(exhibit != null)}");
        exhibit.CompleteStep(step);
    }

    void ApplyAngle(float angle)
    {
        pivot.localRotation = pivotBase * Quaternion.AngleAxis(angle, axis.normalized);
    }

    void ApplyGlow(float k)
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