using UnityEngine;

public class StepTrigger : MonoBehaviour
{
    public Exhibit exhibit;
    public string step;
    public string requiresStep;
    public string successKey;                              // реплика при успешном шаге
    public string notReadyKey = GuideKeys.Rd0109NotReady;  // реплика, если предыдущий шаг не выполнен

    public void Trigger()
    {
        Debug.Log($"[Signal] нажата, exhibit={(exhibit != null)}, step={step}, requires={requiresStep}");
        if (PauseService.IsPaused) return;
        if (exhibit == null) return;

        if (!string.IsNullOrEmpty(requiresStep) && !exhibit.IsStepDone(requiresStep))
        {
            GuideRobot.Instance?.Say(notReadyKey);
            return;
        }

        if (!exhibit.CanTakeStep(step)) return;

        // реплика идёт до CompleteStep, чтобы финальная фраза экспоната её перекрыла
        if (!string.IsNullOrEmpty(successKey))
            GuideRobot.Instance?.Say(successKey);
        Debug.Log($"[Timeline] нажат {step}, exhibit={(exhibit != null)}");
        exhibit.CompleteStep(step);
    }
}