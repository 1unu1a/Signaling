using UnityEngine;
using System;

[RequireComponent(typeof(Collider))]
public class HouseTrigger : MonoBehaviour
{
    public event Action OnThiefEntered;
    public event Action OnThiefExited;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Thief>(out _))
            OnThiefEntered?.Invoke();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<Thief>(out _))
            OnThiefExited?.Invoke();
    }
}