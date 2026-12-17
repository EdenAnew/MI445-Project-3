using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisposalLocationsCounter : MonoBehaviour
{
    [SerializeField] private Challenge challenge;
    private List<Vector3> disposedLocations = new List<Vector3>();

    void Progress(Vector3 location)
    {
        if (!disposedLocations.Contains(location))
        {
            disposedLocations.Add(location);
            ChallengeManager.instance?.ProgressChallenge(challenge);
        }
    }

    private void OnEnable()
    {
        //PropDestroyer.OnDestroyProp += Progress;
    }

    private void OnDisable()
    {
        //PropDestroyer.OnDestroyProp -= Progress;
    }
}
