using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class BigDamagable : MonoBehaviour
{
    [Tooltip("When colliding with this object, these are the different cases for how this thing can be damaged by different collisions." +
        "\nPlease note that this is subclass sensitive. Do not put \"IllegalThrowable\" here if you want all throwables.")]
    public DamageCase[] collisionDamageCases;

    [Tooltip("The different cases for how this thing can be damaged under certain pretenses. Only one script each can exist here. Kicking," +
        "dashing, and spraying are all examples of conditions.")]
    public DamageCase[] conditionalDamageCases;

    private Health health;
    private Dictionary<Type, DamageCase> collisionDamage;
    private Dictionary<Type, DamageCase> conditionalDamage;

    // Start is called before the first frame update
    void Start()
    {
        health = GetComponent<Health>();

        // Passing by address!
        // Mostly something we do in C++, but it works here too.
        CreateDict(ref collisionDamage, collisionDamageCases);
        CreateDict(ref conditionalDamage, conditionalDamageCases);
    }

    /// <summary>
    /// Creates the dictionary of type -> damagecase
    /// </summary>
    void CreateDict(ref Dictionary<Type, DamageCase>  dict, DamageCase[] cases)
    {
        dict = new Dictionary<Type, DamageCase>();

        for (int i = 0; i < cases.Length; i++)
        {
            if (cases[i].script == null)
            {
                Debug.LogError("BigDamage.cs in" + nameof(CreateDict) +
                    ": You absolute IDIOT!!! You BUFFOON!!!! You forgot to assign a script for a damage type!" +
                    "\n The object you forgot to assign a damage type script on is called " + gameObject.name + ".");
            }
            else
            {
                dict[cases[i].script.GetType()] = cases[i];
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
            AkUnitySoundEngine.PostEvent("MonumentDamaged", gameObject);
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

    public void ApplyConditionalDamage(Type type)
    {
        if(conditionalDamage.ContainsKey(type))
        {
            ApplyDamage(conditionalDamage[type]);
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
