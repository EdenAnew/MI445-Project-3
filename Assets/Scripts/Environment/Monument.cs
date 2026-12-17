using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Scorable))]
[RequireComponent(typeof(Crime))]
[RequireComponent(typeof(BigDamagable))]
[RequireComponent(typeof(Health))]
public class Monument : MonoBehaviour, IKickable, IDashable, ISprayable, IExplodable
{
    [Header("General")]
    [SerializeField]
    [Tooltip("The amount of health that health must be less than or equal to for the monument to count as desecrated")]
    private int desecrationHealth = 200;

    [SerializeField]
    [Tooltip("Scoring for when the monument is desecrated.")]
    Scorable desecrationScoring;

    [SerializeField]
    [Tooltip("Scoring for when the monument is destroyed.")]
    Scorable destructionScoring;

    [SerializeField]
    [Tooltip("The particles gameobject to display when this monument is destroyed.")]
    private GameObject particles;

    [Header("Spraycan Specific Events")]
    [SerializeField]
    [Tooltip("The number of spray decals that need to be applied to this before it takes damage.")]
    private int sprayDecalCount = 80;
    // Counter
    private int currentSprayDecalCount = 0;

    BigDamagable damagable;
    Crime crime;
    bool destroyed = false;
    bool desecrated = false;
    [SerializeField] private GameObject particlesObject;

    private void Awake()
    {
        damagable = GetComponent<BigDamagable>();
        crime = GetComponent<Crime>();
    }


    /// <summary>
    /// Handles health changes in relation to the monument
    /// </summary>
    /// <param name="health">The current health</param>
    public void HandleHealth(int health)
    {
        if (destroyed) return;

        
        // Right now when you destroy the monument
        // you both destroy and desecrate it.
        //
        // This is easy to change, if needed.
        if (health <= 0)
        {
            DesecrateMonument();
            DestroyMonument();
        }
        else if (health <= desecrationHealth)
            DesecrateMonument();
    }

    /// <summary>
    /// The logic for destroying the monument
    /// </summary>
    void DestroyMonument()
    {
        if (destroyed) return;

        AkUnitySoundEngine.PostEvent("MonumentDestroyed", gameObject);
        Debug.Log("Monument Destroyed");
        destroyed = true;

        destructionScoring.Score();

        GameObject particlesGameobjectInstance = null;
        Instantiate(particlesObject, transform.position - new Vector3(0, 7, 0), Quaternion.identity);
        if (particles != null)
        {
            particlesGameobjectInstance = Instantiate(particles, transform.position, Quaternion.identity);
            ParticleSystem particlesParticleSystem = particlesGameobjectInstance.GetComponent<ParticleSystem>();
            
            if (particlesParticleSystem != null)
            {
                particlesParticleSystem.Play();
            }
            else
            {
                Debug.LogWarning("YOU IDIOT!!!!!!!!!!!!!!!!!!! YOU ATTACHED A GAME OBJECT WITHOUT A PARTICLE SYSTEM TO MONUMENT!!!!!!");
            }

            // This really is an arbitrary number. Just making sure it gets deleted.
            Destroy(particlesGameobjectInstance, 10f);
        }


        Destroy(gameObject);
    }

    /// <summary>
    /// The logic for desecrating the monument
    /// </summary>
    void DesecrateMonument()
    {
        if (desecrated) return;

        Debug.Log("Monument Desecrated");
        desecrated = true;

        desecrationScoring.Score();
        crime.CommitCrime();
    }

    public void Kicked()
    {
        damagable.ApplyConditionalDamage(typeof(PlayerKick));
    }

    public void Dashed()
    {
        damagable.ApplyConditionalDamage(typeof(PlayerMovement));
    }

    public void Exploded()
    {
        damagable.ApplyConditionalDamage(typeof(Bomb));
    }

    public void Sprayed()
    {
        currentSprayDecalCount++;
        if (currentSprayDecalCount >= sprayDecalCount)
        {
            currentSprayDecalCount = 0;
            damagable.ApplyConditionalDamage(typeof(Spraycan));
        }
    }
}
