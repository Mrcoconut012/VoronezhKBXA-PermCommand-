using System;
using System.Collections;
using UnityEngine;

[Serializable]
public struct GuideLine
{
    public string key;
    public AudioClip clip;
}

public class GuideRobot : MonoBehaviour
{
    public static GuideRobot Instance { get; private set; }

    public AudioSource voice;
    public GuideLine[] lines;
    public float moveSpeed = 1.2f;

    void Awake() => Instance = this;

    public void Say(string key)
    {
        var line = Array.Find(lines, l => l.key == key);
        if (line.clip == null) return;

        voice.Stop();
        voice.clip = line.clip;
        voice.Play();
    }

    public void GoTo(Transform point)
    {
        StopAllCoroutines();
        StartCoroutine(MoveTo(point));
    }

    IEnumerator MoveTo(Transform target)
    {
        while (Vector3.Distance(transform.position, target.position) > 0.05f)
        {
            // Движение останавливается на паузе
            if (!PauseService.IsPaused)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position, target.position, moveSpeed * Time.deltaTime);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(target.position - transform.position),
                    Time.deltaTime * 3f);
            }
            yield return null;
        }
    }
}