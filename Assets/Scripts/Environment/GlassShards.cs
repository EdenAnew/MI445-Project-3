using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(MeshCollider))]
public class GlassShards : MonoBehaviour
{
    [Header("Physics")]
     private float shardMass = 0.1f;
    private float maxDepenetrationVelocity = 3f;

    [Header("Hanging")]
    [Tooltip("Heavy damping while hanging so tiny contact jitter dies out instead of drifting.")]
    [SerializeField] private float hangingDamping = 10f;

    [Tooltip("If a hanging shard moves faster than this (m/s), it was actually pushed, so it falls.")]
    [SerializeField] private float releaseSpeed = 0.15f;

    [Header("Falling")]
    [SerializeField] private float fallingDamping = 0f;
    [SerializeField] private float fallingAngularDamping = 0.05f;

    private Rigidbody rb;
    private int throwableLayer;

    public bool Released { get; private set; }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        throwableLayer = LayerMask.NameToLayer("Throwable");

        MeshCollider col = GetComponent<MeshCollider>();
        col.convex = true;       // required for a non-kinematic rigidbody
        col.isTrigger = false;   // real collisions
        rb.isKinematic = false;
        rb.useGravity = false;
        rb.mass = shardMass;
        rb.maxDepenetrationVelocity = maxDepenetrationVelocity;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        //was having issues with just the kinematic, so added drag + angular as well as sleep()

        rb.drag = hangingDamping;
        rb.angularDrag = hangingDamping;

        rb.Sleep();
    }

    void FixedUpdate()
    {
        if (Released) return;
        
        if (rb.velocity.sqrMagnitude > releaseSpeed * releaseSpeed)
            Release();
    }

    void OnCollisionEnter(Collision collision)
    {
        //if its hit by the player, throwable or another shard, then itll break.
        if (Released) return;

        GameObject other = collision.gameObject;

        bool hitByPlayer = other.CompareTag("Player");
        bool hitByThrowable = other.layer == throwableLayer;
        bool hitByFallingShard = other.TryGetComponent(out GlassShards shard) && shard.Released;

        if (hitByPlayer || hitByThrowable || hitByFallingShard)
            Release();
    }

    public void Release()
    {
        if (Released) return;
        Released = true;

        rb.useGravity = true;

        // Drop the hanging damping so it flies and tumbles freely.
        rb.drag = fallingDamping;
        rb.angularDrag = fallingAngularDamping;

        rb.WakeUp();
    }
}