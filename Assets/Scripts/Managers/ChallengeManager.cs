using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChallengeProgress
{
    // Whether or not this challenge has been completed
    public bool completed = false;
    // Whether or not this challenge has been failed
    public bool failed = false;

    // The number of times that this challenge has been called upon
    public int count = 0;
}

public class ChallengeManager : MonoBehaviour
{
    public static ChallengeManager instance = null;

    [Tooltip("The level base data associated with this level.")]
    [SerializeField] LevelBaseData levelData;

    // The dictionary connecting challenges to a progress state
    private Dictionary<Challenge, ChallengeProgress> challengeProgression = new Dictionary<Challenge, ChallengeProgress>();

    void Awake()
    {

        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Sets up dictionary
        foreach (Challenge challenge in levelData.Challenges)
        {
            challengeProgression[challenge] = new ChallengeProgress();
            if (challenge.StartsSucceeded)
                challengeProgression[challenge].completed = true;
        }
    }

    /// <summary>
    /// Fails a chellenge
    /// </summary>
    /// <param name="challenge">The challenge to fail</param>
    public void FailChallenge(Challenge challenge)
    {
        Debug.Log("I failed!");
        challengeProgression[challenge].failed = true;
    }

    /// <summary>
    /// Progresses a challenge by one count
    /// </summary>
    /// <param name="challenge">The challenge to progress</param>
    public void ProgressChallenge(Challenge challenge)
    {
        ChallengeProgress progression = challengeProgression[challenge];
        if (!progression.failed)
        {
            progression.count++;
            if (progression.count == challenge.RequiredSuccessCount)
                CompleteChallenge(challenge);
        }
    }

    /// <summary>
    /// Completes a challenge
    /// </summary>
    /// <param name="challenge">The challenge to complete</param>
    void CompleteChallenge(Challenge challenge)
    {
        if(!challengeProgression[challenge].failed)
            challengeProgression[challenge].completed = true;
    }

    /// <summary>
    /// Gets the challenge completion statuses
    /// </summary>
    /// <returns>Challenge and a completion boolean in a dictionary</returns>
    public Dictionary<Challenge, bool> GetChallengeCompletionStatuses()
    {
        Dictionary<Challenge, bool> challengeCompletion = new Dictionary<Challenge, bool>();
        foreach(KeyValuePair<Challenge, ChallengeProgress> entry in challengeProgression)
        {
            Challenge challenge = entry.Key;
            ChallengeProgress progress = entry.Value;

            if (progress.completed && !progress.failed)
                challengeCompletion[challenge] = true;
            else
                challengeCompletion[challenge] = false;
        }

        return challengeCompletion;
    }
}
