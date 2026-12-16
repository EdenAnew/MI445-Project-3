using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Crime))]
[RequireComponent(typeof(ScorableTimed))]
public class TrespassTrigger : MonoBehaviour
{
    private ScorableTimed scoringComponent;
    private Crime crimeComponent;

    [Tooltip("HUD trespassing icon. Shown while the player is inside this trigger.")]
    [SerializeField] private GameObject trespassIcon;

    private void Start()
    {
        crimeComponent = GetComponent<Crime>();
        scoringComponent = GetComponent<ScorableTimed>();
    }

    private void OnTriggerEnter(Collider other)
    {
        // If player is in our trigger
        if (other.tag == "Player")
        {
            crimeComponent.CommitCrime();
            scoringComponent.StartScoring();
            if (trespassIcon != null)
                trespassIcon.SetActive(true);
            else
                Debug.Log("You need a tresspass icon on gameobject: " + gameObject.name);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            scoringComponent.StopScoring();
            if (trespassIcon != null)
                trespassIcon.SetActive(false);
            else
                Debug.Log("You need a tresspass icon on gameobject: " + gameObject.name);
        }
    }

    
}
