using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BankRoofTracker : MonoBehaviour
{
    [SerializeField] private Challenge roofChallenge;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player") ChallengeManager.instance?.ProgressChallenge(roofChallenge);
    }
}
