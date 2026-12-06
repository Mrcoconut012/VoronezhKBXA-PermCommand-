using UnityEngine;

public class AssemblyPart : MonoBehaviour
{
    public Exhibit exhibit;
    public string partId;               // "flange", "valve", "nozzle", "casing"
    public Transform correctSlot;
    public float snapDistance = 0.05f;

    Vector3 homePos;
    Quaternion homeRot;
    bool placed;

    void Awake()
    {
        homePos = transform.position;
        homeRot = transform.rotation;
    }

    // Подключить к XRGrabInteractable.selectExited
    public void OnReleased()
    {
        if (placed) return;

        if (Vector3.Distance(transform.position, correctSlot.position) < snapDistance)
        {
            placed = true;
            transform.SetPositionAndRotation(correctSlot.position, correctSlot.rotation);
            exhibit.CompleteStep(partId);
            GuideRobot.Instance?.Say(GuideKeys.KoshelkovPartOk);      // деталь на месте
            
        }
        else
        {
            transform.SetPositionAndRotation(homePos, homeRot);
            GuideRobot.Instance?.Say(GuideKeys.KoshelkovPartWrong);   // деталь мимо
        }
    }
}