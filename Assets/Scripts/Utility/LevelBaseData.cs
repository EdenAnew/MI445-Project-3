using UnityEngine;


/// <summary>
/// This creates scriptable objects outlining the basic data of levels that come bundled with the game.
/// Note that this is not the same as LevelSaveData.
/// </summary>
[CreateAssetMenu(fileName = "NewLevelData", menuName = "ScriptableObjects/LevelData", order = 0)]
public class LevelBaseData : ScriptableObject
{
    const string HighscoreKeyPrefix = "LevelHighscore_";

    [Tooltip("The actual ID of this level that we should use for identification (eg. \"Level1\")")]
    [SerializeField] string levelID;

    [Tooltip("The name of this level (eg. \"Monument Madness\" or \"Nuketown\"")]
    [SerializeField] string levelName;

    [Tooltip("Description of this level shown in the level overview.")]
    [TextArea(3, 10)]
    [SerializeField] string levelDescription;

    [Tooltip("Name of the scene to load for this level. The scene must be in Build Settings.")]
    [SerializeField] string sceneName;

    [Tooltip("The minimum score required to pass this level and move onto the next")]
    [SerializeField] int minimumScore;

    [Tooltip("The levels that need to be beaten with minimum score for this one to unlock.")]
    [SerializeField] LevelBaseData[] prerequisiteLevels;

    [Tooltip("Splash art shown for this level.")]
    [SerializeField] Sprite levelSplash;

    [Tooltip("Minimum score required to earn each star, from 1 star through 5 stars.")]
    [SerializeField] int[] starScoreThresholds = new int[5];

    [Tooltip("The challenges associated with this level.")]
    [SerializeField] Challenge[] challenges;


    /// <summary>
    /// The ID of the level. This is probably what you want for most code communication.
    /// </summary>
    public string LevelID { get { return levelID; } }
    /// <summary>
    /// The name of the level. This is some string that the user may see (eg. "Repossession")
    /// </summary>
    public string LevelName { get { return levelName; } }
    /// <summary>
    /// Description of the level shown in the level overview.
    /// </summary>
    public string LevelDescription { get { return levelDescription; } }
    /// <summary>
    /// Name of the scene to load for this level.
    /// </summary>
    public string SceneName { get { return sceneName; } }
    /// <summary>
    /// The minimum score required to pass this level and move onto the next.
    /// </summary>
    public int MinimumScore { get { return minimumScore; } }
    /// <summary>
    /// The levels that need to be beaten with minimum score for this one to unlock.
    /// </summary>
    public LevelBaseData[] Prerequsites { get { return prerequisiteLevels; } }
    /// <summary>
    /// Splash art shown for this level.
    /// </summary>
    public Sprite LevelSplash { get { return levelSplash; } }
    /// <summary>
    /// Minimum score required to earn each star, from 1 star through 5 stars.
    /// </summary>
    public int[] StarScoreThresholds { get { return starScoreThresholds; } }

    /// <summary>
    /// The challenges associated with this level
    /// </summary>
    public Challenge[] Challenges { get { return challenges; } }


    string HighscoreKey { get { return HighscoreKeyPrefix + levelID; } }

    /// <summary>
    /// The player's best score for this level, stored in PlayerPrefs.
    /// </summary>
    public int Highscore { get { return PlayerPrefs.GetInt(HighscoreKey, 0); } }

    /// <summary>
    /// Saves the score when it beats the stored highscore.
    /// </summary>
    public void SubmitHighscore(int score)
    {
        if (score <= Highscore)
            return;

        PlayerPrefs.SetInt(HighscoreKey, score);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// True when every prerequisite has a saved highscore at least as high as its minimum score.
    /// A level with no prerequisites is unlocked.
    /// </summary>
    public bool IsUnlocked()
    {
        if (prerequisiteLevels == null)
            return true;

        foreach (LevelBaseData prerequisite in prerequisiteLevels)
        {
            if (prerequisite == null)
                continue;

            if (prerequisite.Highscore < prerequisite.MinimumScore)
                return false;
        }

        return true;
    }
}
