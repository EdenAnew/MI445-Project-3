using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosionCounter : MonoBehaviour
{
    [SerializeField] Challenge explosionChallenge;
    void Progress()
    {
        ChallengeManager.instance?.ProgressChallenge(explosionChallenge);
    }

    private void OnEnable()
    {
        Bomb.OnExplode += Progress;
    }

    private void OnDisable()
    {
        Bomb.OnExplode -= Progress;
    }
}
