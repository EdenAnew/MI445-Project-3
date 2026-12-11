using UnityEngine;

/// <summary>
/// Enables filled stars when the level highscore reaches each star's threshold.
/// </summary>
public class StarManager : MonoBehaviour
{
    [Tooltip("The level whose star thresholds and saved highscore drive these stars.")]
    [SerializeField] LevelBaseData levelData;

    [Tooltip("Filled star objects, from 1 star through 5 stars.")]
    [SerializeField] GameObject[] stars = new GameObject[5];

    int currentStarLevel = 0;
    bool synched = false;


    public LevelBaseData LevelData { get { return levelData; } }

    void OnEnable()
    {
        Refresh();
    }

    /// <summary>
    /// Points this row at a level and shows the stars that highscore has earned.
    /// </summary>
    public void Bind(LevelBaseData data)
    {
        levelData = data;
        Refresh();
    }

    /// <summary>
    /// Enables each star whose threshold the saved highscore has reached.
    /// </summary>
    public void Refresh()
    {
        if (stars == null)
            return;

        int score = levelData != null ? levelData.Highscore : 0;
        int[] thresholds = levelData != null ? levelData.StarScoreThresholds : null;

        int earned = 0;
        for (int i = 0; i < stars.Length; i++)
        {
            if (stars[i] == null)
                continue;

            int threshold = thresholds != null && i < thresholds.Length ? thresholds[i] : int.MaxValue;
            stars[i].SetActive(score >= threshold);
            if( score >= threshold) earned++;

            currentStarLevel++;
            if (currentStarLevel >= 5) AkUnitySoundEngine.SetSwitch("MaxStars", "Yes", gameObject);
            AkUnitySoundEngine.SetRTPCValue("StarLevel", currentStarLevel);
        }

        if (synched && earned > currentStarLevel) PlayerStarGained(earned);
        currentStarLevel = earned;
        synched = true;
    }

    void PlayerStarGained(int starLevel)
    {
        AkUnitySoundEngine.SetRTPCValue("StarLevel", starLevel, gameObject);
        AkUnitySoundEngine.SetSwitch("MaxStars", starLevel >= 5 ? "Yes" : "No", gameObject);
        AkUnitySoundEngine.PostEvent("starSound", gameObject);
    }
}
