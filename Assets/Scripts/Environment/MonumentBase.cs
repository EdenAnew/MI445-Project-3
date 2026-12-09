using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonumentBase : MonoBehaviour
{
    [SerializeField]
    private Health health;
    [SerializeField]
    [Tooltip("The amount of damage you want litter to cause.")]
    private int litterDamage;

    // Take 331 if you dont know what sets are!
    // Or Google it.
    private HashSet<int> throwableIdSet = new HashSet<int>();

    private void OnCollisionEnter(Collision collision)
    {
        Throwable throwableObj = collision.gameObject.GetComponentInParent<Throwable>();
        if (throwableObj != null && throwableIdSet.Add(throwableObj.GetInstanceID()))
        {
            Debug.Log("Yeah you littered");
            health.DamageNonFatal(litterDamage);
        }
    }
}
