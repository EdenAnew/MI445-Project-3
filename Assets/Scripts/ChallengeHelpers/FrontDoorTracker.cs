using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrontDoorTracker : MonoBehaviour
{
    [SerializeField] private Challenge doorChallenge;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player") ChallengeManager.instance?.FailChallenge(doorChallenge);
    }
}
