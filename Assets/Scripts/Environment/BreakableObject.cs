using UnityEngine;
using UnityEngine.Events;

public class BreakableObject : MonoBehaviour
{
    [Header("Break Conditions")]
    [SerializeField] private bool canBeKicked = true;
    [SerializeField] private bool canBeDashed = true;
    [SerializeField] private bool canBeHitWithObjects = true;

    [Header("Throwable")]
    [SerializeField] private LayerMask throwableLayers;
    [SerializeField] private float minThrowableSpeed = 0f;

    [Header("Feedback")]
    [SerializeField] private UnityEvent onBreak;

    private bool isBroken;

    private void OnCollisionEnter(Collision collision)
    {
        if (isBroken) return;

        if (canBeDashed && WasDashedInto(collision))
        {
            Break();
            return;
        }

        if (canBeHitWithObjects && WasHitByThrowable(collision))
        {
            Break();
        }
    }

    /// <summary>
    /// Called by PlayerKick, works that whenever the ontrigger is hit, it gets called here
    /// </summary>
    public bool Kick()
    {
        if (isBroken || !canBeKicked) return false;

        Break();
        return true;
    }

    private bool WasDashedInto(Collision collision)
    {
        
        if (!collision.gameObject.CompareTag("Player")) return false;

        PlayerMovement player = collision.gameObject.GetComponentInParent<PlayerMovement>();
        return player != null && player.dashing;
    }
    

    private bool WasHitByThrowable(Collision collision)
    {
        // if the throwable object doesnt move fast enough, it wont break. We can tune how fast we want it to move in playtesting
        bool onThrowableLayer = (throwableLayers.value & (1 << collision.gameObject.layer)) != 0;
        if (!onThrowableLayer) return false;

        return collision.relativeVelocity.magnitude >= minThrowableSpeed;
    }

    private void Break()
    {
        //added Invoke so we can call sound/other functions if needed
        isBroken = true;
        onBreak?.Invoke();
        Destroy(gameObject);
    }
}