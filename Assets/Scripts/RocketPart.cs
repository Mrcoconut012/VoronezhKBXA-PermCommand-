using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class RocketPart : MonoBehaviour
{
    public string partId;
    public Vector3 explodeOffset;          // направление и длина линии разборки, в метрах мировых осей
    public bool fixedInPlace;              // деталь не разбирается и остаётся на месте
    public List<string> requiresPlaced = new();
    public string infoKey;
    public float snapDistance = 0.2f;      // радиус, с которого деталь притягивается и ставится
    public float followSpeed = 8f;         // скорость плавного притягивания в руке
    public float snapTime = 0.25f;         // время доводки после отпускания

    [HideInInspector] public RocketAssembly assembly;
    [HideInInspector] public XRGrabInteractable grab;
    [HideInInspector] public Transform ghost;
    [HideInInspector] public Vector3 homeWorldPos;
    [HideInInspector] public Quaternion homeWorldRot;
    [HideInInspector] public bool placed;

    int lastReleaseFrame = -1;

    void Awake()
    {
        homeWorldPos = transform.position;
        homeWorldRot = transform.rotation;
        grab = GetComponent<XRGrabInteractable>();

        if (grab != null)
        {
            grab.trackRotation = false;
            grab.trackScale = false;
            grab.throwOnDetach = false;

            // Подписка в коде: не зависит от настроек события в инспекторе
            grab.selectExited.AddListener(args => OnReleased());
        }
        else
        {
            Debug.LogWarning($"RocketPart '{name}': нет XR Grab Interactable");
        }
    }

    void OnEnable()
    {
        Application.onBeforeRender += ApplyConstraint;
    }

    void OnDisable()
    {
        Application.onBeforeRender -= ApplyConstraint;
    }

    void LateUpdate()
    {
        ApplyConstraint();
    }

    void ApplyConstraint()
    {
        if (assembly == null || !assembly.IsExploded || placed) return;
        if (grab == null || !grab.isSelected) return;
        if (explodeOffset.sqrMagnitude < 0.0001f) return;

        // Рядом с призраком: плавно тянем деталь к нему, поворот фиксирован
        if (ghost != null && ghost.gameObject.activeSelf &&
            Vector3.Distance(transform.position, ghost.position) <= snapDistance)
        {
            float k = 1f - Mathf.Exp(-followSpeed * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, ghost.position, k);
            transform.rotation = homeWorldRot;
            return;
        }

        // Далеко от призрака: движение только вдоль линии разборки
        Vector3 dir = explodeOffset.normalized;
        float length = explodeOffset.magnitude;
        float t = Mathf.Clamp(Vector3.Dot(transform.position - homeWorldPos, dir), 0f, length);
        transform.position = homeWorldPos + dir * t;
        transform.rotation = homeWorldRot;
    }

    public void OnReleased()
    {
        // Защита от двойного вызова (подписка в коде + событие в инспекторе)
        if (lastReleaseFrame == Time.frameCount) return;
        lastReleaseFrame = Time.frameCount;

        if (assembly != null) assembly.OnPartReleased(this);
    }
}