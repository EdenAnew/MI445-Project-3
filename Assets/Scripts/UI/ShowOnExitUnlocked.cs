using UnityEngine;

/// <summary>
/// Hides this GameObject until the main crime is committed (the level exit is unlocked).
/// Leave the object ACTIVE in the scene; it hides itself in Awake.
/// </summary>
public class ShowOnExitUnlocked : MonoBehaviour
{
    void Awake()
    {
        Crime.OnCrimeCommitted += OnCrime;
        gameObject.SetActive(false);
    }

    void OnDestroy() => Crime.OnCrimeCommitted -= OnCrime;

    void OnCrime(CrimeInfo crime)
    {
        if (crime.main)
            gameObject.SetActive(true);
    }
}
