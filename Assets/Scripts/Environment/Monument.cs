using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Scorable))]
[RequireComponent(typeof(Crime))]
[RequireComponent(typeof(BigDamagable))]
[RequireComponent(typeof(Health))]
public class Monument : MonoBehaviour, IKickable, IDashable, ISprayable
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

    private void Awake()
    {
        damagable = GetComponent<BigDamagable>();
        crime = GetComponent<Crime>();
        Debug.Log("Monument Crime Component:" + (crime == null ? " is null" : " is not null"), this);
    }


    /// <summary>
    /// Handles health changes in relation to the monument
    /// </summary>
    /// <param name="health">The current health</param>
    public void HandleHealth(int health)
    {
        Debug.Log("Monument Health: " + health);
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

        Debug.Log("Monument Destroyed");
        destroyed = true;

        // Double score for now. Could easily edit to have two scorables.
        destructionScoring.Score();
    }

    /// <summary>
    /// The logic for desecrating the monument
    /// </summary>
    void DesecrateMonument()
    {
        if (desecrated) return;

        Debug.Log("Monument Desecrated");
        desecrated = true;

        Debug.Log($"crime null: {crime == null}, scoring null: {desecrationScoring == null}, started: {damagable != null}", this);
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
