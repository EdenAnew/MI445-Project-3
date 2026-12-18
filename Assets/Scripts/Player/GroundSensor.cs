using UnityEngine;

public class GroundSensor : MonoBehaviour
{
    public bool isGrounded { get; private set; }

    private bool touchingGround;

    void FixedUpdate()
    {
        isGrounded = touchingGround;
        touchingGround = false;
    }

    void OnTriggerStay(Collider other)
    {
        if (!other.isTrigger) touchingGround = true;
    }
}