using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class BigDamagable : MonoBehaviour, IKickable, IDashable
{
    [Tooltip("When colliding with this object, these are the different cases for how this thing can be damaged by different collisions." +
        "\nPlease note that this is subclass sensitive. Do not put \"IllegalThrowable\" here if you want all throwables.")]
    public DamageCase[] damageCases;

    private Health health;
    private Dictionary<Type, DamageCase> collisionDamage;
    // Start is called before the first frame update
    void Start()
    {
        health = GetComponent<Health>();
        CreateDict();
    }

    /// <summary>
    /// Creates the dictionary of type -> damagecase
    /// </summary>
    void CreateDict()
    {
        collisionDamage = new Dictionary<Type, DamageCase>();

        for (int i = 0; i < damageCases.Length; i++)
        {
            if (damageCases[i].script == null)
            {
                Debug.LogError("BigDamage.cs in" + nameof(CreateDict) +
                    ": You absolute IDIOT!!! You BUFFOON!!!! You forgot to assign a script for a damage type!" +
                    "\n The object you forgot to assign a damage type script on is called " + gameObject.name + ".");
            }
            else
            {
                collisionDamage[damageCases[i].script.GetType()] = damageCases[i];
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // damageCase will hold the damageCase yielding the highest amount of damage
        DamageCase damageCase = null;

        // For each type of script we have
        foreach (Type i in collisionDamage.Keys)
        {
            // These are handled elsewhere
            if (i == typeof(PlayerKick) || i == typeof(PlayerMovement))
                continue;

            // Checks for the script in this object or the parent, or any subclasses
            if (collision.gameObject.GetComponentInParent(i) == null)
            {
                continue;
            }

            if (damageCase == null || damageCase.damageAmount < collisionDamage[i].damageAmount)
            {
                damageCase = collisionDamage[i];
            }
        }

        ApplyDamage(damageCase);
    }

    /// <summary>
    /// The logic for actually applying damage
    /// </summary>
    /// <param name="damage">The DamageCase to examine</param>
    void ApplyDamage(DamageCase damage)
    {
        if (damage != null)
        {
            if (damage.fatal)
            {
                health.Damage(damage.damageAmount);
            }
            else
            {
                health.DamageNonFatal(damage.damageAmount);
            }
        }
    }

    /// <summary>
    /// The function to call when this is kicked
    /// </summary>
    public void Kicked()
    {
        if(collisionDamage.ContainsKey(typeof(PlayerKick)))
        {
            ApplyDamage(collisionDamage[typeof(PlayerKick)]);
        }
    }

    /// <summary>
    /// The function to call when this is dashed into
    /// </summary>
    public void Dashed()
    {
        if (collisionDamage.ContainsKey(typeof(PlayerMovement)))
        {
            ApplyDamage(collisionDamage[typeof(PlayerMovement)]);
        }
    }
}


/// <summary>
/// A class that describes a damage case.
/// A situation and the damage effects related.
/// </summary>

[System.Serializable]
public class DamageCase
{
    [Tooltip("The script that can trigger this damage case")]
    public MonoBehaviour script;
    [Tooltip("The damage amount")]
    public int damageAmount = 0;
    [Tooltip("Whether or not this damage can be fatal (destroy the component)")]
    public bool fatal = false;
}
