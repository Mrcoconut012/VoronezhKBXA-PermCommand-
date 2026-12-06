using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Exhibit : MonoBehaviour
{
    public string exhibitId;
    public string collectionItemId;
    public string finishKey;                 // например GuideKeys.Sputnik1Finish
    public List<string> requiredSteps = new();
    public UnityEvent onCompleted;
    public Transform guideStop;
    public List<string> questionKeys = new();
    public List<string> questionLabels = new();   // необязательные подписи, по порядку вопросов

    readonly HashSet<string> done = new();

    public bool IsCompleted { get; private set; }

    public bool IsStepDone(string step) => done.Contains(step);

    public bool CanTakeStep(string step) =>
        !IsCompleted && requiredSteps.Contains(step) && !done.Contains(step);

    public void CompleteStep(string step)
    {
        if (!CanTakeStep(step)) return;
        done.Add(step);

        if (done.Count < requiredSteps.Count) return;

        IsCompleted = true;
        CollectionManager.Instance?.Add(collectionItemId);
        GuideRobot.Instance?.Say(finishKey);
        onCompleted?.Invoke();
    }
}