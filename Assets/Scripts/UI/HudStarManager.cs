using UnityEngine;

/// <summary>
/// Enables filled stars on the HUD as the current level score reaches each star's threshold.
/// </summary>
public class HudStarManager : MonoBehaviour
{
    [Tooltip("The level whose star thresholds drive these stars. Uses the LevelManager's level if left empty.")]
    [SerializeField] LevelBaseData levelData;

    [Tooltip("Filled star objects, from 1 star through 5 stars.")]
    [SerializeField] GameObject[] stars = new GameObject[5];

    int currentScore = 0;
    int currentStarLevel = 0;
    bool synced = false;

    void OnEnable()
    {
        ScoreManager.OnScoreChanged += UpdateScore;

        if (ScoreManager.instance != null)
            currentScore = ScoreManager.instance.TotalScore;
        Refresh();
    }

    void OnDisable()
    {
        ScoreManager.OnScoreChanged -= UpdateScore;
    }

    void Start()
    {
        Refresh();
    }

    void UpdateScore(int score)
    {
        currentScore = score;
        Refresh();
    }

    /// <summary>
    /// Enables each star whose threshold the current score has reached.
    /// </summary>
    public void Refresh()
    {
        if (stars == null)
            return;

        if (levelData == null && LevelManager.instance != null)
            levelData = LevelManager.instance.levelInfo;

        int[] thresholds = levelData != null ? levelData.StarScoreThresholds : null;

        int earned = 0;
        for (int i = 0; i < stars.Length; i++)
        {
            if (stars[i] == null)
                continue;

            int threshold = thresholds != null && i < thresholds.Length ? thresholds[i] : int.MaxValue;
            bool unlocked = currentScore >= threshold;
            stars[i].SetActive(unlocked);
            if (unlocked) earned++;
        }

        if (synced && earned > currentStarLevel)
            PlayStarGained(earned);

        currentStarLevel = earned;
        synced = true;
    }

    void PlayStarGained(int starLevel)
    {
        AkUnitySoundEngine.SetRTPCValue("StarLevel", starLevel, gameObject);
        AkUnitySoundEngine.SetSwitch("MaxStars", starLevel >= 5 ? "Yes" : "No", gameObject);
        AkUnitySoundEngine.PostEvent("starSound", gameObject);
    }
}