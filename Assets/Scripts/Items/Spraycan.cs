using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Pool;

public class Spraycan : Throwable
{
    [Header("Spray Stuff")]

    [SerializeField]
    [Tooltip("Where the actual spray will shoot from.")]
    private Transform sprayPoint;

    [SerializeField]
    [Tooltip("The range at which you can spray.")]
    private float range = 3.0f;

    [SerializeField]
    [Tooltip("The layers you can paint on.")]
    private LayerMask paintableLayers;



    [Header("Decal Settings")]

    [SerializeField]
    [Tooltip("The stupid quad prefab thing. Make sure its transform.forward is the direction you want it to spray from.")]
    private GameObject decalPrefab;

    [SerializeField]
    [Tooltip("The color you want the decal to be.")]
    private Color decalColor;

    [SerializeField]
    [Tooltip("The scale the decals will be painted at.")]
    private float decalScaler = 0.25f;

    [SerializeField]
    [Tooltip("The interval at which decals are spawned")]
    private float spawnInterval = 0.05f;

    [SerializeField]
    [Tooltip("The max number of spray decals that can exist in the scene.")]
    private int maxNumberOfDecals = 100;


    // Based upon spawn interval
    bool allowedToSpray = true;

    // Pools are basically performant ways to reduce overhead of
    // commonly spawned objects.
    private ObjectPool<GameObject> decalPool;

    // Queues are how I'm going to get this pool to work the way I want it to.
    // Keeps track of all spawned objects, and readily gives you the oldest/first referenced one.
    // (If you don't know what a queue is, take 331)
    private Queue<GameObject> decalQueue;

    // Input
    private InputMap inputMap;
    private InputAction sprayInput;

    // MEMORY LEAKS?? UNITY CREATES A COPY OF WHATEVER TEXTURE YOU MAKE
    // AND THEN DOESNT DELETE IT EVER WHEN YOU DELETE THE OBJECT
    // ALL THIS FOR SETTING THE TEXTURE
    // https://www.youtube.com/watch?v=qVk5Ct3rVGU
    private Material instanceMaterial;

    // Used so not every decal is fighting forever
    private float zOffset = 0.0001f;

    private void Awake()
    {
        inputMap = new InputMap();
        decalQueue = new Queue<GameObject>(maxNumberOfDecals);

        // From docs
        decalPool = new ObjectPool<GameObject>(
            createFunc: CreateSprayDecal,
            actionOnGet: OnGet,
            actionOnRelease: OnRelease,
            actionOnDestroy: OnDestroyItem,
            collectionCheck: true,   // helps catch double-release mistakes
            defaultCapacity: maxNumberOfDecals,
            maxSize: maxNumberOfDecals
        );
    }

    // Update is called once per frame
    void Update()
    {
        if(CurrentlyHeld && sprayInput.IsPressed() && allowedToSpray)
        {
            Debug.Log("You clicked spray and were allowed to spray!");
            Spray();
            AllowToSprayAgain();
        }
    }

    void Spray()
    {
        if(Physics.Raycast(sprayPoint.position, sprayPoint.forward, out RaycastHit hit, range, paintableLayers))
        {
            // When the decal queue hits the max number of decals,
            // we can release the oldest decal from the pool
            if (decalQueue.Count >= maxNumberOfDecals)
                decalPool.Release(decalQueue.Dequeue());

            GameObject decal = decalPool.Get();
            decalQueue.Enqueue(decal);

            // Stupid z-offsetting
            zOffset += 0.00001f;
            // The + hit.normal part moves it a little bit off the wall, but no z-fighting.
            decal.transform.position = hit.point + (hit.normal * zOffset);

            // Quaternion.LookRotation(hit.normal) makes the decal rotate towards
            // the normal direction of whatever surface this is on.
            // This is backwards! -hit.normal makes it face AWAY from the surface.
            decal.transform.rotation = Quaternion.LookRotation(-hit.normal);

            instanceMaterial = decal.GetComponent<Renderer>().material;

            instanceMaterial.color = decalColor;

            Debug.Log("Yeah idk the object should be created.");
        }
    }

    IEnumerator AllowToSprayAgain()
    {
        allowedToSpray = false;
        yield return new WaitForSeconds(spawnInterval);
        allowedToSpray = true;
    }

    GameObject CreateSprayDecal()
    {
        GameObject sprayDecal = Instantiate(decalPrefab);
        sprayDecal.SetActive(false);
        sprayDecal.transform.localScale *= decalScaler;
        return sprayDecal;
    }

    // Called when an item is taken from the pool.
    private void OnGet(GameObject pooledObject)
    {
        pooledObject.SetActive(true);
    }

    // Called when an item is returned to the pool.
    private void OnRelease(GameObject pooledObject)
    {
        pooledObject.SetActive(false);
    }

    // Called when the pool decides to destroy an item (e.g., above max size).
    private void OnDestroyItem(GameObject pooledObject)
    {
        Destroy(pooledObject);
        Destroy(instanceMaterial);
    }

    private void OnEnable()
    {
        sprayInput = inputMap.Player.SpecialInteract;
        sprayInput.Enable();
    }

    private void OnDisable()
    {
        sprayInput.Disable();
    }
}
