using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class Throwable : MonoBehaviour, I_Interactable
{
    [SerializeField]
    [Tooltip("The description text/name for this throwable.")]
    private string localDescriptionText;
    public string DescriptionText { get { return localDescriptionText; } }
    public bool RotateTowardsCamera { get { return rotateTowardsCamera; } private set { rotateTowardsCamera = value; } }
    public bool thrown;

    [HideInInspector]
    public Rigidbody rb;

    [SerializeField]
    [Tooltip("The amount of forward force you'd like for this to have when thrown")]
    float throwMultiplier;
    [SerializeField]
    [Tooltip("The amount of upward force you'd like for this to have when thrown")]
    float upForceMultiplier;
    [Tooltip("Whether or not this throwable should be rotated towards the camera.")]
    [SerializeField]
    bool rotateTowardsCamera;

    const float VelocityNearZeroCheck = 0.05f;

    private bool held;
    protected virtual bool CurrentlyHeld
    {
        get { return held; }
        set { held = value; }
    }
    

    virtual protected void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Interacted(GameObject caller)
    {
        PlayerThrow throwScript = caller.GetComponent<PlayerThrow>();
        if (throwScript != null)
        {
            rb.isKinematic = true;
            throwScript.AttachObject(this);
            CurrentlyHeld = true;
        }
    }

    /// <summary>
    /// Movement properties when this object is dropped
    /// </summary>
    public void Drop()
    {
        rb.isKinematic = false;
        CurrentlyHeld = false;
    }

    /// <summary>
    /// Movement properties when this object is thrown
    /// </summary>
    public void Throw(Vector3 throwDirection)
    {
        rb.isKinematic = false;
        rb.AddForce(throwDirection * throwMultiplier + Vector3.up * upForceMultiplier, ForceMode.Impulse);
        CurrentlyHeld = false;
        thrown = true;
        StartCoroutine(nameof(StopThrowingCheck));
    }

    public bool IsHeld() {return CurrentlyHeld;}
    
    public void BroadcastUIInfo()
    {
        // If you want anything special to be broadcasted by throwable type, put it here.
    }

    /// <summary>
    /// Checks if the velocity of the rigidbody is near zero.
    /// If it is, thrown is set to false.
    /// 
    /// Only called after something is thrown.
    /// </summary>
    /// <returns></returns>
    IEnumerator StopThrowingCheck()
    {
        // Used because physics wont update its values until a fixed update anyways
        WaitForFixedUpdate waitForFixedUpdate = new WaitForFixedUpdate();

        do
        {
            yield return waitForFixedUpdate;
        }
        while(rb.velocity.magnitude >= VelocityNearZeroCheck);

        Debug.Log("THE VELOCITY IS LOW!");
        thrown = false;
    }
}
