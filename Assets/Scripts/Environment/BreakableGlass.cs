using UnityEngine;

[RequireComponent(typeof(Collider))]
public class BreakableGlass : MonoBehaviour, IKickable
{
    [SerializeField] private GameObject glass;
    [SerializeField] private GameObject brokenGlass;

    private Collider breakTrigger;
    private int throwableLayer;
    private bool broken;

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

        glass.SetActive(false);       // also removes the solid collider, so the player can pass
        brokenGlass.SetActive(true);
        breakTrigger.enabled = false; 
    }

    public void Kicked()
    {
        Break();
    }
}