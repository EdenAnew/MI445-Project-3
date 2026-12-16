using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class oilbarrel : MonoBehaviour
{
    [SerializeField] private float oilbombTime = 0.4f;
    
    [SerializeField] private float radius = 5f;
    [SerializeField] private float force = 700f;
    [SerializeField] private GameObject explosionPrefab;
    public bool startbombtimer;

    void Update()
    {
        if (startbombtimer)
        {
            StartCoroutine(StartBombTimer());
            startbombtimer = false;
        }
    }
    public  IEnumerator StartBombTimer()
    {
        yield return new WaitForSeconds(oilbombTime);
        Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        Explode();
        
    }

    void Explode()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, radius);

        foreach (Collider hit in hits)
        {
            Rigidbody rb = hit.attachedRigidbody;
       
            if (rb != null)
            {
                rb.AddExplosionForce(force, transform.position, radius);
            }
        }
        
        Destroy(gameObject);
    }

}
