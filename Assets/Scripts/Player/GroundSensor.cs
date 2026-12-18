using UnityEngine;

public class GroundSensor : MonoBehaviour
{
    public bool isGrounded { get; private set; }

    private bool touchingThisStep;

    void FixedUpdate()
    {
        isGrounded = touchingThisStep;
        touchingThisStep = false;
    }

    void OnTriggerStay(Collider other)
    {
        if (!other.isTrigger) touchingThisStep = true;
    }
}