using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Enables filled stars on the HUD as the current level score reaches each star's threshold,
/// and swaps the player portrait to match the number of stars earned.
/// </summary>
public class HudStarManager : MonoBehaviour
{
    [Tooltip("The level whose star thresholds drive these stars. Uses the LevelManager's level if left empty.")]
    [SerializeField] LevelBaseData levelData;

    [Tooltip("Filled star objects, from 1 star through 5 stars.")]
    [SerializeField] GameObject[] stars = new GameObject[5];

    [Tooltip("Player portrait image on the HUD.")]
    [SerializeField] Image portraitImage;

    [Tooltip("Portrait sprites, from 0 stars through 5 stars.")]
    [SerializeField] Sprite[] portraits = new Sprite[6];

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

        UpdatePortrait(earned);

        currentStarLevel = earned;
        synced = true;
    }

    void UpdatePortrait(int starLevel)
    {
        if (portraitImage == null || portraits == null || portraits.Length == 0)
            return;

        Sprite portrait = portraits[Mathf.Clamp(starLevel, 0, portraits.Length - 1)];
        if (portrait != null)
            portraitImage.sprite = portrait;
    }

    void PlayStarGained(int starLevel)
    {
        AkUnitySoundEngine.SetRTPCValue("StarLevel", starLevel, gameObject);
        AkUnitySoundEngine.SetSwitch("MaxStars", starLevel >= 5 ? "Yes" : "No", gameObject);
        AkUnitySoundEngine.PostEvent("starSound", gameObject);
    }
}