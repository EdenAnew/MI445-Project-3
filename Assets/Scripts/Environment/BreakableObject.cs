using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Scorable))]
[RequireComponent(typeof(Crime))]
public class BreakableObject : MonoBehaviour, IKickable, IExplodable
{
    [Header("Break Conditions")]
    [SerializeField] private bool canBeKicked = true;
    [SerializeField] private bool canBeDashed = true;
    [SerializeField] private bool canBeHitWithObjects = true;
    [SerializeField] private bool canBeExploded = true;

    [Header("Throwable")]
    [SerializeField] private LayerMask throwableLayers;
    [SerializeField] private float minThrowableSpeed = 0f;

    [Header("Feedback")]
    [SerializeField] private UnityEvent onBreak;
    [Header("Particles")]
    [SerializeField] private GameObject breakParticles;

    // Private stuff
    Crime crimeComponent;
    Scorable scoringComponent;
    private bool isBroken;

    [SerializeField] string wwiseEventName;

    void Start()
    {
        scoringComponent = GetComponent<Scorable>();
        crimeComponent = GetComponent<Crime>();
    }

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
        scoringComponent.Score();
        crimeComponent.CommitCrime();
        if(wwiseEventName != null) AkUnitySoundEngine.PostEvent(wwiseEventName, gameObject);
        if (breakParticles != null) Instantiate(breakParticles, transform.position, Quaternion.identity);
      
        

        //added Invoke so we can call sound/other functions if needed
        isBroken = true;
        onBreak?.Invoke();
        Destroy(gameObject);
    }

    public void Kicked()
    {
        if (isBroken || !canBeKicked) return;
        Break();
    }

    public void Exploded()
    {
        if (isBroken || !canBeExploded) return;
        Break();
    }
}