using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

public class CabinEntrance : MonoBehaviour
{
    public Exhibit exhibit;
    public TeleportationProvider teleportProvider;

    public Transform entranceSpot;        // снаружи, у входа
    public Transform seatSpot;            // внутри, в кресле, на уровне пола
    public Transform guideInsideSpot;     // куда ставим робота внутри кабины
    public Transform guideOutsideSpot;    // куда возвращаем робота при выходе

    public XRSimpleInteractable enterButton;
    public XRSimpleInteractable exitButton;

    public string enterStep = "cabin_enter";

    bool inside;

    void Awake()
    {
        if (enterButton != null) enterButton.selectEntered.AddListener(_ => EnterCabin());
        else Debug.LogWarning("CabinEntrance: не назначен Enter Button");

        if (exitButton != null) exitButton.selectEntered.AddListener(_ => ExitCabin());
        else Debug.LogWarning("CabinEntrance: не назначен Exit Button");
    }

    public void EnterCabin()
    {
        if (PauseService.IsPaused || inside) return;
        if (!Teleport(seatSpot)) return;

        inside = true;
        MoveGuide(guideInsideSpot);

        Debug.Log("[Cabin] вход в кабину");
        GuideRobot.Instance?.Say(GuideKeys.VostokShipEnter);
        exhibit?.CompleteStep(enterStep);
    }

    public void ExitCabin()
    {
        if (PauseService.IsPaused || !inside) return;
        if (!Teleport(entranceSpot)) return;

        inside = false;
        MoveGuide(guideOutsideSpot);
        Debug.Log("[Cabin] выход из кабины");
    }

    bool Teleport(Transform target)
    {
        if (teleportProvider == null || target == null)
        {
            Debug.LogWarning("CabinEntrance: не назначен Teleport Provider или точка телепорта");
            return false;
        }

        teleportProvider.QueueTeleportRequest(new TeleportRequest
        {
            destinationPosition = target.position,
            destinationRotation = target.rotation
        });
        return true;
    }

    void MoveGuide(Transform spot)
    {
        if (GuideRobot.Instance != null && spot != null)
            GuideRobot.Instance.TeleportTo(spot);
    }
}