using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Fills the level overview from whichever level pin was selected.
/// </summary>
public class LevelOverviewUI : MonoBehaviour
{
    [Tooltip("Level currently shown. Replaced when a level pin is selected.")]
    [SerializeField] LevelBaseData levelData;

    [Tooltip("Image that displays the level splash.")]
    [SerializeField] Image splashImage;

    [Tooltip("Displays the level name.")]
    [SerializeField] TMP_Text levelNameText;

    [Tooltip("Displays the saved highscore.")]
    [SerializeField] TMP_Text highscoreText;

    [Tooltip("Displays each star's minimum score, from 1 star through 5 stars.")]
    [SerializeField] TMP_Text[] starScoreLabels = new TMP_Text[5];

    [Tooltip("Earned-star row for the selected level.")]
    [SerializeField] StarManager starManager;

    [Tooltip("Closes this overview.")]
    [SerializeField] Button backButton;

    [Tooltip("Loads the scene for the level currently shown.")]
    [SerializeField] LevelSceneLoader sceneLoader;

    [Tooltip("Starts the level currently shown.")]
    [SerializeField] Button playButton;

    void OnEnable()
    {
        if (backButton != null)
        {
            backButton.onClick.RemoveListener(Hide);
            backButton.onClick.AddListener(Hide);
        }

        if (playButton != null)
        {
            playButton.onClick.RemoveListener(Play);
            playButton.onClick.AddListener(Play);
        }

        if (levelData != null)
            Apply(levelData);
    }

    void OnDisable()
    {
        if (backButton != null)
            backButton.onClick.RemoveListener(Hide);

        if (playButton != null)
            playButton.onClick.RemoveListener(Play);
    }

    /// <summary>
    /// Shows this screen and fills it from the selected level.
    /// </summary>
    public void Show(LevelBaseData data)
    {
        levelData = data;
        gameObject.SetActive(true);
        Apply(data);
    }

    /// <summary>
    /// Hides this screen.
    /// </summary>
    public void Hide()
    {
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Loads the scene for the level currently shown.
    /// </summary>
    public void Play()
    {
        if (sceneLoader == null)
            return;

        sceneLoader.SetLevel(levelData);
        sceneLoader.Load();
    }

    void Apply(LevelBaseData data)
    {
        if (data == null)
            return;

        if (splashImage != null)
            splashImage.sprite = data.LevelSplash;

        if (levelNameText != null)
            levelNameText.text = data.LevelName;

        if (highscoreText != null)
            highscoreText.text = data.Highscore.ToString("$0,000,000", CultureInfo.InvariantCulture);

        int[] thresholds = data.StarScoreThresholds;
        if (starScoreLabels != null)
        {
            for (int i = 0; i < starScoreLabels.Length; i++)
            {
                if (starScoreLabels[i] == null)
                    continue;

                int threshold = thresholds != null && i < thresholds.Length ? thresholds[i] : 0;
                starScoreLabels[i].text = threshold.ToString();
            }
        }

        if (starManager != null)
            starManager.Bind(data);
    }
}
