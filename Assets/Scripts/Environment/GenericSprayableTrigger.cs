using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GenericSprayableEventObject : MonoBehaviour, ISprayable
{
    public UnityEvent OnSprayedObject;
    public void Sprayed()
    {
        OnSprayedObject?.Invoke();
    }
}
