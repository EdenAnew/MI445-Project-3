using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonumentBase : MonoBehaviour
{
    [SerializeField]
    private BigDamagable damagable;

    // Take 331 if you dont know what sets are!
    // Or Google it.
    private HashSet<int> throwableIdSet = new HashSet<int>();

    private void OnCollisionEnter(Collision collision)
    {
        Throwable throwableObj = collision.gameObject.GetComponentInParent<Throwable>();
        if (throwableObj != null && throwableIdSet.Add(throwableObj.GetInstanceID()))
        {
            Debug.Log("Yeah you littered");
            damagable.ApplyConditionalDamage(typeof(Throwable));
        }
    }
}
