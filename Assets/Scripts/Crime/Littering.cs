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
    [Tooltip(
        "Any peace disturber can have multiple, randomized potential sound clips. If you only want one sound, leave one in array.")]
    public AudioClip[] potentialSoundClips;

    Scorable scoringComponent;
    Crime crimeComponent;
    AudioSource audioComponent;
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
            Debug.Log("you littered");
        }
    }

    public void BroadcastDescriptionText()
    {
        // Unused for now
    }
}