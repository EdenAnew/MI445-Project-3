using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    private IllegalThrowable illegalThrowable;
    [SerializeField] private float bombTime = 3f;
    
    [SerializeField] private float radius = 5f;
    [SerializeField] private float force = 700f;
    [SerializeField] private GameObject explosionPrefab;

    public static event System.Action OnExplode;

    private void Start()
    {
        illegalThrowable = GetComponent<IllegalThrowable>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Ground" && illegalThrowable.thrown)
        {
            StartCoroutine(StartBombTimer());
            illegalThrowable.thrown = false;
        }
    }

    private IEnumerator StartBombTimer()
    {
        yield return new WaitForSeconds(bombTime);
        Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        Explode();
        
    }

    void Explode()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, radius);

        foreach (Collider hit in hits)
        {
            if (hit.gameObject.TryGetComponent<IExplodable>(out IExplodable explodable)) 
            {
                explodable.Exploded();
            }

            Rigidbody rb = hit.attachedRigidbody;
            if (rb != null)
            {

                //if (rb.gameObject.tag == "oilbarrel")
                //{
                //    oilbarrel o = hit.GetComponent<oilbarrel>();
                //    if (o != null) o.startbombtimer = true;
                //}

                rb.AddExplosionForce(force, transform.position, radius);
            }

        }
        AkUnitySoundEngine.PostEvent("Explosion", gameObject);

        OnExplode?.Invoke();

        Destroy(gameObject);
    }

}
