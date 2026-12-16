using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Info container for ease of writing + modularity
[System.Serializable]
public struct ScoreInfo
{
    [Tooltip("How many points will this give?")]
    public int points;
    [Tooltip("What's the description text that you'd like associated with this event?")]
    public string description;
    [Tooltip("Is this a crime?")]
    public bool crime;
    [Tooltip("Results-screen category. Only used when there's no Crime component on this object; otherwise the Crime's type wins.")]
    public CrimeType type;
}


public class Scorable : MonoBehaviour
{
    [Tooltip("All the info that will be sent out when this is scored")]
    [SerializeField] ScoreInfo scoreInfo;
    public ScoreInfo ScoringInfo { get { return scoreInfo; } }

    // The event used to broadcast that our scorable scored
    [HideInInspector]
    public static event System.Action<ScoreInfo> OnScored;

    Crime crime;

    virtual protected void Awake()
    {
        crime = GetComponent<Crime>();
    }

    /// <summary>
    /// Broadcast that this object has scored, using info from ScoringInfo.
    /// The category comes from a Crime on this object if there is one,
    /// otherwise Other for non-crimes, otherwise the Inspector type.
    /// </summary>
    virtual public void Score()
    {
        ScoreInfo info = scoreInfo;
        if (crime != null)
            info.type = crime.CrimeInfo.main ? CrimeType.Main : crime.CrimeInfo.type;
        else if (!info.crime)
            info.type = CrimeType.Other;

        OnScored?.Invoke(info);
    }
}
