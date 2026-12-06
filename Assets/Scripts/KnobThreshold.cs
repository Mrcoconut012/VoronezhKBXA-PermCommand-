using UnityEngine;

public class KnobThreshold : MonoBehaviour
{
    public Exhibit exhibit;
    public string step;                       // fuel_open или oxidizer_open
    public float threshold = 0.95f;           // при каком значении клапан считается открытым
    public string successKey;                 // необязательно: реплика при открытии

    [Header("Подсветка труб")]
    public Renderer[] pipes;                  // трубы этого клапана
    public Color glowColor = Color.cyan;
    public float glowIntensity = 2f;

    bool fired;

    // Подключить к XR Knob → On Value Change (float): засчитывает шаг при достижении порога
    public void OnValueChanged(float value)
    {
        if (fired || PauseService.IsPaused || value < threshold) return;
        if (exhibit == null || !exhibit.CanTakeStep(step)) return;

        fired = true;

        if (!string.IsNullOrEmpty(successKey))
            GuideRobot.Instance?.Say(successKey);

        exhibit.CompleteStep(step);
    }

    // Подключить к XR Knob → On Value Change (float): подсвечивает трубы пропорционально открытию
    public void ShowProgress(float value)
    {
        if (pipes == null || PauseService.IsPaused) return;

        float k = Mathf.Clamp01(value);

        foreach (var r in pipes)
        {
            if (r == null) continue;

            var m = r.material;
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", glowColor * glowIntensity * k);
        }
    }
}