using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BillboardSpraycanTracker : MonoBehaviour
{
    [SerializeField] private Challenge spraycanChallenge;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Spraycan") ChallengeManager.instance?.ProgressChallenge(spraycanChallenge);
    }
}
