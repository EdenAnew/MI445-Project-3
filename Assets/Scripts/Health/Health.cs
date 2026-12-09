using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [Tooltip("The health that this component starts at.")]
    public int startingHealth = 500;

    // The hit points of the object.
    public int HP { get { return _health; } private set { HP = _health;  } }
    private int _health;

    [Tooltip("Whenever damaged, this event is called and shares the health with subscribers.")]
    public UnityEvent<int> OnDamaged;

    // Start is called before the first frame update
    void Start()
    {
        _health = startingHealth;
    }

    /// <summary>
    /// Damages the component. Health will not go below 0.
    /// </summary>
    /// <param name="damage">The amount to damage</param>
    public void Damage(int damage)
    {
        _health -= damage;
        if(_health < 0)
        {
            _health = 0;
        }

        OnDamaged?.Invoke(HP);
    }

    /// <summary>
    /// Damages the component, but locks its health to a max of 1.
    /// </summary>
    /// <param name="damage">The amount to damage</param>
    public void DamageNonFatal(int damage)
    {
        _health -= damage;
        if(_health <= 0)
        {
            _health = 1;
        }

        OnDamaged?.Invoke(HP);
    }

    /// <summary>
    /// Heals the component. Probably unused but I figured why not. It's good to have.
    /// </summary>
    /// <param name="heal">The amount to heal</param>
    public void Heal(int heal)
    {
        _health += heal;
        if(_health > startingHealth)
        {
            _health = startingHealth;
        }
    }

    public int GetStartingHealth()
    {
        return startingHealth;
    }
}
