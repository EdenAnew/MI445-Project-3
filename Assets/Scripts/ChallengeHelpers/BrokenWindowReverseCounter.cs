using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrokenWindowReverseCounter : MonoBehaviour
{
    [SerializeField] private Challenge windowChallenge;
    [SerializeField] private int windowLimit = 0;
    private int windowCount = 0;
    void Progress()
    {
        windowCount++;
        if (windowCount > windowLimit) ChallengeManager.instance?.FailChallenge(windowChallenge);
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
