using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GenericEventTrigger : MonoBehaviour
{
    [Tooltip("The layers that will trigger this trigger.")]
    [SerializeField] private LayerMask triggerActivationLayers;

    public UnityEvent OnEnter;

    private void OnTriggerEnter(Collider other)
    {
        // If player is in our trigger
        if (other.tag == "Player")
        {
            OnEnter?.Invoke();
        }
    }
}
