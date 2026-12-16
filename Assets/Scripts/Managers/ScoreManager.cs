using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public const int MaxScore = 9999999;

    public static ScoreManager instance = null;
    public static event System.Action<int> OnScoreChanged;

    int totalScore = 0;
    public int TotalScore { get { return totalScore; } }

    readonly Dictionary<CrimeType, int> categoryScores = new Dictionary<CrimeType, int>();

    /// <summary>
    /// Points earned this level in one crime category.
    /// </summary>
    public int GetCategoryScore(CrimeType type)
    {
        return categoryScores.TryGetValue(type, out int points) ? points : 0;
    }

    // Basic singleton stuff
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        Scorable.OnScored += AddScore;
    }

    private void OnDisable()
    {
        Scorable.OnScored -= AddScore;
    }

    /// <summary>
    /// Adds score to the total.
    /// Broadcasts local score event and total score to UI.
    /// </summary>
    /// <param name="score">The information associated with the recent scoring object</param>
    private void AddScore(ScoreInfo score)
    {
        string crimeText = score.crime ? " a crime " : " not a crime, but it was ";
        Debug.Log("SCORED! " + score.description + " was" + crimeText + "worth " + score.points + " points!");

        categoryScores[score.type] = GetCategoryScore(score.type) + score.points;

        totalScore = Mathf.Min(totalScore + score.points, MaxScore);
        OnScoreChanged?.Invoke(totalScore);

        Debug.Log("Current total score: " + totalScore);
    }
}
