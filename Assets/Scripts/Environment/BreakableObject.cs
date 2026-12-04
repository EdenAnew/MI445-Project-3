using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BreakableObject : MonoBehaviour
{
    private PlayerMovement  playerMovement;
    [SerializeField] private bool canBeKicked;
    [SerializeField] private bool canBeDashed;
    [SerializeField] private bool canBeHitWithObjects;
    void Start()
    {
        playerMovement = FindObjectOfType<PlayerMovement>();
        if(playerMovement == null)
        {
            Debug.LogError("No PlayerMovement found");
            
        }
    }
    void OnCollisionEnter(Collision other)
    {
        Debug.Log(other.gameObject.name);
        if (other.gameObject.tag == "Player" && playerMovement.dashing)
        {
            Debug.Log("Dashed");
            Destroy(gameObject);
        }

        if (other.gameObject.layer == LayerMask.NameToLayer("Throwable"))
        {
            Destroy(gameObject);
        }
    }

    public void Kicked()
    {
        Destroy(gameObject);
    }
}

    

