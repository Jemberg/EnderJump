using System;
using UnityEngine;

public class Colliding : MonoBehaviour
{
    public event Action<Collider> TriggerEnter;
    public event Action<Collider> TriggerExit;

    public void OnTriggerEnter(Collider other)
    {
        TriggerEnter?.Invoke(other);
    }

    public void OnTriggerExit(Collider other)
    {
        TriggerExit?.Invoke(other);
    }
}
