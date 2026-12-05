using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

public class CabinEntrance : MonoBehaviour
{
    public TeleportationProvider teleportProvider;
    public Transform entranceSpot;   // снаружи, у входа
    public Transform seatSpot;       // внутри кабины, в кресле

    public void EnterCabin() => Teleport(seatSpot);
    public void ExitCabin() => Teleport(entranceSpot);

    void Teleport(Transform target)
    {
        if (PauseService.IsPaused) return;

        if (teleportProvider == null || target == null)
        {
            Debug.LogWarning("CabinEntrance: не назначен Teleport Provider или точка");
            return;
        }

        teleportProvider.QueueTeleportRequest(new TeleportRequest
        {
            destinationPosition = target.position,
            destinationRotation = target.rotation
        });
    }
}