using UnityEngine;

public class StageBlock : MonoBehaviour
{
    public Exhibit exhibit;
    public string step = "block1";     // уникальный ключ для каждого блока
    public float detachDistance = 0.25f;
    public float snapDistance = 0.05f;

    Vector3 homeLocalPos;
    Quaternion homeLocalRot;
    bool detached;

    void Awake()
    {
        homeLocalPos = transform.localPosition;
        homeLocalRot = transform.localRotation;
    }

    // Подключить к XRGrabInteractable.selectExited
    public void OnReleased()
    {
        float dist = Vector3.Distance(transform.localPosition, homeLocalPos);

        if (!detached && dist > detachDistance)
        {
            detached = true;
            exhibit.CompleteStep(step);
            GuideRobot.Instance?.Say("block_detached");
        }
        else if (detached && dist < snapDistance)
        {
            // вернули на место: щелчок и возврат состояния
            transform.localPosition = homeLocalPos;
            transform.localRotation = homeLocalRot;
            detached = false;
        }
    }
}