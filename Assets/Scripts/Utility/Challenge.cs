using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This creates scriptable objects outlining a single challenge for a level.
/// </summary>
[CreateAssetMenu(fileName = "Challenge_New", menuName = "ScriptableObjects/Challenge", order = 0)]
public class Challenge : ScriptableObject
{
    [Tooltip("The actual ID of this challenge that we should use for identification (eg. \"Challenge_NoThrowing\")")]
    [SerializeField] string challengeID;

    [Tooltip("The description text to be used in UI (eg. \"Go a whole level without throwing anything.\")")]
    [SerializeField] string descriptionText;

    [Tooltip("The number of times that this needs to be called before completed.")]
    [SerializeField] int requiredSuccessCount;

    [Tooltip("Whether the challenge is passed initially. Challenges where you aren't allowed to do something should tick this to true.")]
    [SerializeField] bool startSucceeded;


    /// <summary>
    /// The ID of the level. This is probably what you want for most code communication.
    /// </summary>
    public string ChallengeID { get { return challengeID; } }

    /// <summary>
    /// The ID of the level. This is probably what you want for most code communication.
    /// </summary>
    public string DescriptionText { get { return descriptionText; } }

    /// <summary>
    /// Whether this challenge starts the level succeeded.
    /// </summary>
    public bool StartsSucceeded { get { return startSucceeded; } }

    /// <summary>
    /// How many times this needs to be called before successful
    /// </summary>
    public int RequiredSuccessCount { get { return requiredSuccessCount; } }
}
