using UnityEngine;

public class KnobThreshold : MonoBehaviour
{
    public Exhibit exhibit;
    public string step;                 // "fuel_open" или "oxidizer_open"
    public float threshold = 0.95f;

    bool fired;

    // Подключить к XRKnob.onValueChange (float)
    public void OnValueChanged(float value)
    {
        if (!fired && value >= threshold)
        {
            fired = true;
            exhibit.CompleteStep(step);
        }
    }
}