using UnityEngine;

public class StepTrigger : MonoBehaviour
{
    public Exhibit exhibit;
    public string step;
    [Tooltip("Если не пусто, шаг засчитывается только после этого шага")]
    public string requiresStep;

    public void Trigger()
    {
        if (!string.IsNullOrEmpty(requiresStep) && !exhibit.IsStepDone(requiresStep))
        {
            GuideRobot.Instance?.Say("not_ready");   // «Сначала откройте клапаны»
            return;
        }
        exhibit.CompleteStep(step);
    }
}