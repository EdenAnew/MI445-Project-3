using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// Info container for ease of writing + modularity
[System.Serializable]
public struct CrimeInfo
{
    [Tooltip("Was this a main crime?")]
    public bool main;
    [Tooltip("What kind of crime was this?")]
    public CrimeType type;
}

public enum CrimeType
{
    DisturbingThePeace,
    Littering,
    PropertyDestruction,
    IllegalItem,
    Trespassing,
    Spraying,
    AttackingAnOfficer,
    Main,
    Other
}

public class Crime : MonoBehaviour
{
    [Tooltip("All the info that will be sent out when this crime is committed")]
    [SerializeField] CrimeInfo _crimeInfo;
    public CrimeInfo CrimeInfo { get { return _crimeInfo; } }

    [Tooltip("Popup particles that can spawn when this crime is committed. One is picked at random.")]
    [SerializeField] GameObject[] popupParticlePool;
    [Tooltip("Offset from this object's position where the popup spawns")]
    [SerializeField] Vector3 popupOffset = Vector3.up;

    // The event used to broadcast that our crime was committed
    [HideInInspector]
    public static event System.Action<CrimeInfo> OnCrimeCommitted;

    // This boolean disables the crime from being committed.
    // I chose to have this bool instead of calling Destroy() so that
    // future programmers don't have to worry about writing if getComponent<>() != null
    // every time they access the object. the performance increase should really be minimal
    // and it saves on development time!
    bool disabled = false;


    /// <summary>
    /// Broadcast that this crime has been committed 
    /// </summary>
    virtual public void CommitCrime()
    {
        if (disabled) return;

        OnCrimeCommitted?.Invoke(CrimeInfo);
        SpawnPopup();
        disabled = true;
    }

    /// <summary>
    /// Spawn a random popup particle from this crime's pool, destroying it once it finishes playing
    /// </summary>
    void SpawnPopup()
    {
        if (popupParticlePool == null || popupParticlePool.Length == 0) return;

        GameObject prefab = popupParticlePool[Random.Range(0, popupParticlePool.Length)];
        if (prefab == null) return;

        GameObject popup = Instantiate(prefab, transform.position + popupOffset, Quaternion.identity);

        ParticleSystem ps = popup.GetComponent<ParticleSystem>();
        float lifetime = ps != null ? ps.main.duration + ps.main.startLifetime.constantMax : 2f;
        Destroy(popup, lifetime);
    }
}
