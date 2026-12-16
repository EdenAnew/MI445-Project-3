using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Scorable))]
[RequireComponent(typeof(Crime))]
[RequireComponent(typeof(AudioSource))]
public class PeaceDisturber : MonoBehaviour, I_Interactable
{
    [Tooltip("Any peace disturber can have multiple, randomized potential sound clips. If you only want one sound, leave one in array.")]
    public AudioClip[] potentialSoundClips;

    Scorable scoringComponent;
    Crime crimeComponent;
    AudioSource audioComponent;
    [Tooltip("The particle effect called when this is interacted with.")]
    [SerializeField]
    private ParticleSystem particles;

    string descriptionText = "Potentially unused for now.";
    public string DescriptionText {  get { return descriptionText; } }

    bool scored = false;

    // Start is called before the first frame update
    void Start()
    {
        scoringComponent = GetComponent<Scorable>();
        crimeComponent = GetComponent<Crime>();
        audioComponent = GetComponent<AudioSource>();
    }

    public void Interacted(GameObject caller = null)
    {
        if (!scored)
        {
            scoringComponent.Score();
            scored = true;
            // Play particles once?
            if (particles != null)
                particles.Play();
        }

        scoringComponent.Score();
        crimeComponent.CommitCrime();

        AkUnitySoundEngine.PostEvent("DisturbingThePeace", gameObject);
    }

    public void BroadcastUIInfo()
    {
        // Unused for now
    }

    public void BroadcastUIInfo()
    {
        throw new System.NotImplementedException();
    }
}
