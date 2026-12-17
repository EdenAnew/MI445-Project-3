using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrokenWindowCounter : MonoBehaviour
{
    [SerializeField] private Challenge windowChallenge;
    void Progress()
    {
        ChallengeManager.instance?.ProgressChallenge(windowChallenge);
    }

    private void OnEnable()
    {
        BreakableGlass.OnBreakWindow += Progress;
    }

    private void OnDisable()
    {
        BreakableGlass.OnBreakWindow -= Progress;
    }
}
