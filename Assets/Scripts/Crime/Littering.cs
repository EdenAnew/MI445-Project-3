using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Scorable))]
[RequireComponent(typeof(Crime))]
[RequireComponent(typeof(AudioSource))]
public class Littering : MonoBehaviour
{
    Scorable scoringComponent;
    Crime crimeComponent;
    AudioSource audioComponent;

    [Tooltip("Any particles that you'd like to emit when this counts as littered.")]
    [SerializeField]
    private ParticleSystem particles;

    [SerializeField] private bool alreadyScored;

    string descriptionText = "Potentially unused for now.";

    public string DescriptionText
    {
        get { return descriptionText; }
    }

    // Start is called before the first frame update
    void Start()
    {
        scoringComponent = GetComponent<Scorable>();
        crimeComponent = GetComponent<Crime>();
        audioComponent = GetComponent<AudioSource>();
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Ground" && !alreadyScored)
        {
            scoringComponent.Score();
            crimeComponent.CommitCrime();
            alreadyScored = true;
            if (particles != null)
            {
                particles.Play();
                // Detaches particles from this prefab, but keeps its position.
                particles.transform.SetParent(this.transform.parent, true);
            }
                

            Debug.Log("you littered");
        }
    }

    public void BroadcastDescriptionText()
    {
        // Unused for now
    }
}