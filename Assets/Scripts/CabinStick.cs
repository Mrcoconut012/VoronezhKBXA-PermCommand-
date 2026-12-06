using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class CabinStick : MonoBehaviour
{
    public Exhibit exhibit;
    public string step = "cabin_turn";
    public string requiresStep = "cabin_orient";
    public string successKey = GuideKeys.VostokShipTurn;
    public string notReadyKey = GuideKeys.VostokShipNotReady;

    public Transform pivot;                  // основание ручки (StickBase)
    public float maxAngle = 30f;
    public float returnSpeed = 6f;
    public float completeThreshold = 0.8f;   // 0..1: насколько нужно отклонить ручку

    XRGrabInteractable grab;
    Quaternion pivotBase;
    float pitchN;
    float rollN;
    bool done;
    bool warned;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        grab.trackPosition = false;
        grab.trackRotation = false;
        grab.throwOnDetach = false;

        var rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        if (pivot == null)
        {
            Debug.LogError("CabinStick: не назначен Pivot");
            enabled = false;
            return;
        }

        pivotBase = pivot.localRotation;
    }

    void Update()
    {
        if (PauseService.IsPaused) return;

        bool active = exhibit == null
                      || string.IsNullOrEmpty(requiresStep)
                      || exhibit.IsStepDone(requiresStep);

        if (grab.isSelected)
        {
            if (!active)
            {
                if (!warned)
                {
                    warned = true;
                    GuideRobot.Instance?.Say(notReadyKey);
                }
            }
            else
            {
                FollowHand();
            }
        }
        else
        {
            warned = false;
            float k = 1f - Mathf.Exp(-returnSpeed * Time.deltaTime);
            pitchN = Mathf.Lerp(pitchN, 0f, k);
            rollN = Mathf.Lerp(rollN, 0f, k);
        }

        pivot.localRotation = pivotBase * Quaternion.Euler(pitchN * maxAngle, 0f, rollN * maxAngle);

        if (!done && active && grab.isSelected &&
            Mathf.Max(Mathf.Abs(pitchN), Mathf.Abs(rollN)) >= completeThreshold)
        {
            done = true;
            Debug.Log("[Cabin] ручка управления: шаг выполнен");

            if (!string.IsNullOrEmpty(successKey))
                GuideRobot.Instance?.Say(successKey);

            exhibit?.CompleteStep(step);
        }
    }

    void FollowHand()
    {
        if (grab.interactorsSelecting.Count == 0) return;

        var interactor = grab.interactorsSelecting[0];
        Transform attach = interactor.GetAttachTransform(grab);

        Quaternion restWorld = (pivot.parent != null ? pivot.parent.rotation : Quaternion.identity) * pivotBase;
        Vector3 local = Quaternion.Inverse(restWorld) * (attach.position - pivot.position);

        float pitch = Mathf.Clamp(Mathf.Atan2(local.z, local.y) * Mathf.Rad2Deg, -maxAngle, maxAngle);
        float roll = Mathf.Clamp(Mathf.Atan2(-local.x, local.y) * Mathf.Rad2Deg, -maxAngle, maxAngle);

        pitchN = pitch / maxAngle;
        rollN = roll / maxAngle;
    }
}