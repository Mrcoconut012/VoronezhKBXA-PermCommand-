using UnityEngine;

public class CabinPhysicsLock : MonoBehaviour
{
    void Awake()
    {
        foreach (var rb in GetComponentsInChildren<Rigidbody>(true))
        {
            rb.useGravity = false;
            rb.isKinematic = true;
        }
    }
}