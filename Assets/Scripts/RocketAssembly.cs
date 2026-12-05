using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RocketAssembly : MonoBehaviour
{
    public bool IsAssembled => placedCount >= parts.Count;
    public Exhibit exhibit;
    public List<RocketPart> parts = new();
    public Material ghostMaterial;
    public float moveTime = 1.2f;
    public float wrongPartDistance = 0.3f;

    bool exploded;
    int placedCount;

    public bool IsExploded => exploded;

    void Awake()
    {
        foreach (var rb in GetComponentsInChildren<Rigidbody>(true))
        {
            rb.useGravity = false;
            rb.isKinematic = true;
        }

        foreach (var joint in GetComponentsInChildren<Joint>(true))
            Destroy(joint);
    }

    void Start()
    {
        foreach (var part in parts)
        {
            part.assembly = this;
            if (part.grab != null) part.grab.enabled = false;

            if (part.fixedInPlace)
            {
                part.placed = true;
                placedCount++;
                continue;
            }

            part.ghost = CreateGhost(part);
            part.ghost.gameObject.SetActive(false);
        }
    }

    // Кнопка «Разобрать»
    public void Explode()
    {
        if (PauseService.IsPaused || exploded) return;
        exploded = true;

        GuideRobot.Instance?.Say(GuideKeys.VostokRocketExplode);
        exhibit?.CompleteStep("explode");

        foreach (var part in parts)
        {
            if (part.placed || part.fixedInPlace) continue;

            if (part.explodeOffset.sqrMagnitude < 0.0001f)
                Debug.LogWarning($"RocketAssembly: у '{part.partId}' Explode Offset = (0,0,0), деталь не сдвинется");

            part.ghost.gameObject.SetActive(true);
            if (part.grab != null) part.grab.enabled = true;

            StartCoroutine(MoveWorld(part.transform,
                part.homeWorldPos + part.explodeOffset,
                part.homeWorldRot));
        }
    }

    // Вызывается из RocketPart при отпускании детали
    public void OnPartReleased(RocketPart part)
    {
        if (PauseService.IsPaused || !exploded || part.placed || part.ghost == null) return;

        float dist = Vector3.Distance(part.transform.position, part.ghost.position);
        Debug.Log($"[Rocket] отпущена {part.partId}: до места {dist:F2} м, порог {part.snapDistance:F2} м");

        if (dist <= part.snapDistance)
        {
            TryPlace(part);
            return;
        }

        if (IsNearOtherGhost(part))
            GuideRobot.Instance?.Say(GuideKeys.VostokRocketPartWrong);
    }

    void TryPlace(RocketPart part)
    {
        foreach (var req in part.requiresPlaced)
        {
            if (!IsPlaced(req))
            {
                Debug.Log($"[Rocket] {part.partId}: сначала нужно установить {req}");
                GuideRobot.Instance?.Say(GuideKeys.VostokRocketNotReady);
                return;
            }
        }

        // Деталь считается установленной сразу, чтобы повторное отпускание ничего не запускало
        part.placed = true;

        // Выключаем коллайдеры: деталь нельзя схватить во время доводки и после неё
        foreach (var col in part.GetComponentsInChildren<Collider>(true))
            col.enabled = false;

        StartCoroutine(SnapRoutine(part));
    }

    IEnumerator SnapRoutine(RocketPart part)
    {
        Transform t = part.transform;
        Vector3 startPos = t.position;
        Quaternion startRot = t.rotation;
        float elapsed = 0f;

        while (elapsed < part.snapTime)
        {
            if (!PauseService.IsPaused)
            {
                elapsed += Time.deltaTime;
                float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / part.snapTime));
                t.SetPositionAndRotation(
                    Vector3.Lerp(startPos, part.homeWorldPos, k),
                    Quaternion.Slerp(startRot, part.homeWorldRot, k));
            }
            yield return null;
        }

        // Фиксация детали на месте
        t.SetPositionAndRotation(part.homeWorldPos, part.homeWorldRot);
        if (part.grab != null) part.grab.enabled = false;

        // Призрак больше не нужен
        RemoveGhost(part);

        placedCount++;
        Debug.Log($"[Rocket] {part.partId} установлена ({placedCount}/{parts.Count})");

        GuideRobot.Instance?.Say(part.infoKey);
        exhibit?.CompleteStep("place_" + part.partId);

        if (placedCount == parts.Count)
        {
            exhibit?.CompleteStep("assembled");
            GuideRobot.Instance?.Say(GuideKeys.VostokRocketAssembled);
        }
    }

    void RemoveGhost(RocketPart part)
    {
        if (part.ghost == null) return;

        Destroy(part.ghost.gameObject);
        part.ghost = null;
    }

    bool IsNearOtherGhost(RocketPart part)
    {
        foreach (var other in parts)
        {
            if (other == part || other.placed || other.ghost == null) continue;
            if (Vector3.Distance(part.transform.position, other.ghost.position) <= wrongPartDistance)
                return true;
        }
        return false;
    }

    bool IsPlaced(string partId)
    {
        foreach (var p in parts)
            if (p.partId == partId) return p.placed;
        return false;
    }

    // Призрак собирается только из мешей: никаких копий компонентов, физики и интерактивов
    Transform CreateGhost(RocketPart part)
    {
        if (ghostMaterial == null)
            Debug.LogWarning("RocketAssembly: не назначен Ghost Material");

        var root = new GameObject("Ghost_" + part.partId).transform;
        root.SetParent(part.transform.parent, false);
        root.SetPositionAndRotation(part.homeWorldPos, part.homeWorldRot);
        root.localScale = part.transform.localScale;

        Vector3 partScale = part.transform.lossyScale;

        foreach (var mf in part.GetComponentsInChildren<MeshFilter>(true))
        {
            if (mf.sharedMesh == null) continue;

            var src = mf.GetComponent<MeshRenderer>();
            if (src == null) continue;

            var child = new GameObject(mf.gameObject.name).transform;
            child.SetParent(root, false);
            child.localPosition = part.transform.InverseTransformPoint(mf.transform.position);
            child.localRotation = Quaternion.Inverse(part.transform.rotation) * mf.transform.rotation;

            Vector3 s = mf.transform.lossyScale;
            child.localScale = new Vector3(
                partScale.x != 0f ? s.x / partScale.x : 1f,
                partScale.y != 0f ? s.y / partScale.y : 1f,
                partScale.z != 0f ? s.z / partScale.z : 1f);

            child.gameObject.AddComponent<MeshFilter>().sharedMesh = mf.sharedMesh;

            var mr = child.gameObject.AddComponent<MeshRenderer>();
            var mats = new Material[src.sharedMaterials.Length];
            for (int i = 0; i < mats.Length; i++) mats[i] = ghostMaterial;
            mr.sharedMaterials = mats;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        return root;
    }

    IEnumerator MoveWorld(Transform t, Vector3 targetPos, Quaternion targetRot)
    {
        Vector3 startPos = t.position;
        Quaternion startRot = t.rotation;
        float elapsed = 0f;

        while (elapsed < moveTime)
        {
            if (!PauseService.IsPaused)
            {
                elapsed += Time.deltaTime;
                float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / moveTime));
                t.SetPositionAndRotation(
                    Vector3.Lerp(startPos, targetPos, k),
                    Quaternion.Slerp(startRot, targetRot, k));
            }
            yield return null;
        }

        t.SetPositionAndRotation(targetPos, targetRot);
    }
}