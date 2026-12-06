using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class SatelliteOrbit : MonoBehaviour
{
    public Exhibit exhibit;
    public Transform ghost;                   // призрак места на орбите
    public Transform orbitCenter;             // центр Земли
    public Vector3 orbitAxis = Vector3.up;    // ось, вокруг которой летит спутник
    public float orbitRadius = 0.5f;          // радиус орбиты в метрах
    public bool radiusFromGhost = false;      // true: радиус берётся из расстояния до призрака
    public float orbitSpeed = 20f;            // градусов в секунду вокруг Земли, 0 = стоять на месте
    public float radiusEaseSpeed = 0.5f;      // м/с: плавный выход на нужный радиус после установки

    public Vector3 spinAxis = Vector3.up;     // ось собственного вращения спутника
    public float spinSpeed = 45f;             // градусов в секунду вокруг собственной оси

    public float snapDistance = 0.25f;        // радиус, при входе в который спутник притягивается
    public float followSpeed = 8f;            // плавность притягивания в руке
    public float snapTime = 0.3f;             // время доводки
    public string pickupStep = "pickup";
    public string placeStep = "place";

    XRGrabInteractable grab;
    bool picked;
    bool placed;
    bool orbiting;

    Vector3 startDir;
    float currentRadius;
    float targetRadius;
    float orbitAngle;
    float spinAngle;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        if (grab == null)
        {
            Debug.LogError("SatelliteOrbit: на объекте нет XR Grab Interactable");
            enabled = false;
            return;
        }

        var rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        grab.trackRotation = false;
        grab.throwOnDetach = false;
        grab.selectEntered.AddListener(_ => OnPicked());
        grab.selectExited.AddListener(_ => OnReleased());
    }

    void LateUpdate()
    {
        if (PauseService.IsPaused) return;

        if (orbiting)
        {
            UpdateOrbit();
            return;
        }

        // Рядом с призраком спутник плавно тянется к нему
        if (placed || ghost == null || grab == null || !grab.isSelected) return;
        if (Vector3.Distance(transform.position, ghost.position) > snapDistance) return;

        float k = 1f - Mathf.Exp(-followSpeed * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, ghost.position, k);
        transform.rotation = Quaternion.Slerp(transform.rotation, ghost.rotation, k);
    }

    void UpdateOrbit()
    {
        if (orbitCenter == null) return;

        currentRadius = Mathf.MoveTowards(currentRadius, targetRadius, radiusEaseSpeed * Time.deltaTime);
        orbitAngle += orbitSpeed * Time.deltaTime;
        spinAngle += spinSpeed * Time.deltaTime;

        Vector3 axis = orbitAxis.normalized;
        Vector3 dir = Quaternion.AngleAxis(orbitAngle, axis) * startDir;
        transform.position = orbitCenter.position + dir * currentRadius;

        // Спутник смотрит по направлению движения, поверх него собственное вращение
        Quaternion facing = Quaternion.LookRotation(dir, axis);
        transform.rotation = facing * Quaternion.AngleAxis(spinAngle, spinAxis.normalized);
    }

    void OnPicked()
    {
        if (placed || PauseService.IsPaused) return;

        picked = true;
        GuideRobot.Instance?.Say(GuideKeys.Sputnik1Pickup);
        exhibit?.CompleteStep(pickupStep);
    }

    void OnReleased()
    {
        if (placed || PauseService.IsPaused || ghost == null || !picked) return;

        if (Vector3.Distance(transform.position, ghost.position) <= snapDistance)
            StartCoroutine(SnapRoutine());
        else
            GuideRobot.Instance?.Say(GuideKeys.Sputnik1PartWrong);
    }

    IEnumerator SnapRoutine()
    {
        placed = true;
        grab.enabled = false;

        Vector3 startPos = transform.position;
        Quaternion startRot = transform.rotation;
        float elapsed = 0f;

        while (elapsed < snapTime)
        {
            if (!PauseService.IsPaused)
            {
                elapsed += Time.deltaTime;
                float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / snapTime));
                transform.SetPositionAndRotation(
                    Vector3.Lerp(startPos, ghost.position, k),
                    Quaternion.Slerp(startRot, ghost.rotation, k));
            }
            yield return null;
        }

        Vector3 placedPos = ghost.position;
        transform.SetPositionAndRotation(placedPos, ghost.rotation);
        ghost.gameObject.SetActive(false);

        StartOrbit(placedPos);

        GuideRobot.Instance?.Say(GuideKeys.Sputnik1Placed);
        exhibit?.CompleteStep(placeStep);
    }

    void StartOrbit(Vector3 placedPos)
    {
        if (orbitCenter == null)
        {
            Debug.LogWarning("SatelliteOrbit: не назначен Orbit Center, спутник останется на месте");
            return;
        }

        Vector3 axis = orbitAxis.normalized;
        Vector3 offset = Vector3.ProjectOnPlane(placedPos - orbitCenter.position, axis);

        // Если призрак стоит почти на оси, направление берём произвольное
        if (offset.sqrMagnitude < 0.0001f)
            offset = Vector3.Cross(axis, Vector3.forward).sqrMagnitude > 0.0001f
                ? Vector3.Cross(axis, Vector3.forward)
                : Vector3.Cross(axis, Vector3.right);

        startDir = offset.normalized;
        currentRadius = (placedPos - orbitCenter.position).magnitude;
        targetRadius = radiusFromGhost ? currentRadius : orbitRadius;
        orbitAngle = 0f;
        spinAngle = 0f;
        orbiting = true;

        Debug.Log($"[Orbit] старт: центр={orbitCenter.position}, радиус сейчас={currentRadius:F2}, цель={targetRadius:F2}");
    }
}