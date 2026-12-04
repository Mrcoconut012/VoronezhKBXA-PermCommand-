using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Exhibit : MonoBehaviour
{
    public string exhibitId;          // "sputnik1", "rd0109", ...
    public string collectionItemId;   // "antenna_sputnik", ...
    public List<string> requiredSteps = new();
    public UnityEvent onCompleted;
    public Transform guideStop;       // точка, куда подходит робот

    readonly HashSet<string> done = new();
    public bool IsCompleted { get; private set; }

    public bool IsStepDone(string step) => done.Contains(step);

    public void CompleteStep(string step)
    {
        if (IsCompleted || !requiredSteps.Contains(step)) return;
        if (!done.Add(step)) return;

        GuideRobot.Instance?.Say(exhibitId + "_step");   // короткая реакция на шаг

        if (done.Count == requiredSteps.Count)
        {
            IsCompleted = true;
            CollectionManager.Instance.Add(collectionItemId);
            GuideRobot.Instance?.Say(exhibitId + "_finish");
            onCompleted?.Invoke();                       // подсветка, анимация
        }
    }
}

public class CollectionManager : MonoBehaviour
{
    public static CollectionManager Instance { get; private set; }
    public int totalItems = 6;

    readonly HashSet<string> items = new();
    public System.Action<string> ItemAdded;

    void Awake() => Instance = this;

    public void Add(string id)
    {
        if (items.Add(id)) ItemAdded?.Invoke(id);
    }

    public bool IsAllCollected => items.Count >= totalItems;
    public int Count => items.Count;
}