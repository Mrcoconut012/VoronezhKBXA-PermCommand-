using System.Collections.Generic;
using UnityEngine;

public class RocketAxisLines : MonoBehaviour
{
    public RocketAssembly assembly;
    public List<RocketPart> parts = new();
    public Material lineMaterial;
    public float lineWidth = 0.01f;
    public Color lineColor = new Color(0.3f, 0.9f, 1f, 1f);

    readonly Dictionary<RocketPart, LineRenderer> lines = new();

    void Start()
    {
        foreach (var part in parts)
        {
            if (part.fixedInPlace || part.explodeOffset.sqrMagnitude < 0.0001f) continue;

            var go = new GameObject("Axis_" + part.partId);
            go.transform.SetParent(transform, false);

            var lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = true;
            lr.positionCount = 2;
            lr.startWidth = lineWidth;
            lr.endWidth = lineWidth;
            lr.material = lineMaterial;
            lr.startColor = lineColor;
            lr.endColor = lineColor;
            lr.SetPosition(0, part.homeWorldPos);
            lr.SetPosition(1, part.homeWorldPos + part.explodeOffset);
            lr.enabled = false;

            lines[part] = lr;
        }
    }

    void Update()
    {
        if (assembly == null) return;

        foreach (var pair in lines)
            pair.Value.enabled = assembly.IsExploded && !pair.Key.placed;
    }
}