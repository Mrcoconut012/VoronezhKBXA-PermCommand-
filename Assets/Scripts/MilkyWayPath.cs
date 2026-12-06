using UnityEngine;

public class MilkyWayPath : MonoBehaviour
{
    public Transform[] points;          // опорные точки маршрута по порядку
    public ParticleSystem particlePrefab;
    public int segments = 12;           // сколько частиц-групп на один участок
    public float lift = 0.03f;          // высота над полом

    void Start()
    {
        if (points == null || points.Length < 2 || particlePrefab == null) return;

        for (int i = 0; i < points.Length - 1; i++)
        {   
            for (int s = 0; s < segments; s++)
            {
                float t = (float)s / segments;
                Vector3 p = Vector3.Lerp(points[i].position, points[i + 1].position, t);
                p.y = lift;

                var ps = Instantiate(particlePrefab, p, Quaternion.identity, transform);
                ps.Play();
            }
        }
    }
}