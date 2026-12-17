using UnityEngine;


[RequireComponent(typeof(Scorable))]
[RequireComponent(typeof(Crime))]
[RequireComponent(typeof(Collider))]
public class BreakableGlass : MonoBehaviour, IKickable, IExplodable
{
    [SerializeField] private GameObject glass;
    [SerializeField] private GameObject brokenGlass;

    Scorable scoringComponent;
    Crime crimeComponent;

    private Collider breakTrigger;
    private int throwableLayer;
    private bool broken;

    public static event System.Action OnBreakWindow;

    void Awake()
    {
        breakTrigger = GetComponent<Collider>();
        breakTrigger.isTrigger = true;
        throwableLayer = LayerMask.NameToLayer("Throwable");
    }

    void Start()
    {
        brokenGlass.SetActive(false);
        glass.SetActive(true);

        scoringComponent = GetComponent<Scorable>();
        crimeComponent = GetComponent<Crime>();
    }

    // Throwables: break the moment they enter.
    void OnTriggerEnter(Collider other)
    {
        if (broken) return;

        if (other.gameObject.layer == throwableLayer)
            Break();
    }

   
    void OnTriggerStay(Collider other)
    {
        if (broken) return;
        if (!other.CompareTag("Player")) return;

        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();
        if (player != null && player.dashing)
            Break();
    }

    void Break()
    {
        broken = true;
        scoringComponent.Score();
        crimeComponent.CommitCrime();
        OnBreakWindow?.Invoke();

        glass.SetActive(false);       // also removes the solid collider, so the player can pass
        brokenGlass.SetActive(true);
        breakTrigger.enabled = false;
        AkUnitySoundEngine.PostEvent("WindowShatter", gameObject);
    }

    public void Kicked()
    {
        Break();
    }

    public void Exploded()
    {
        Break();
    }
}