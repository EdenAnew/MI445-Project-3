using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Fills the level overview from whichever level pin was selected.
/// </summary>
public class LevelOverviewUI : MonoBehaviour
{
    /// <summary>
    /// A panel that is shown only while its trigger element is hovered or selected.
    /// </summary>
    [System.Serializable]
    public class HoverPanel
    {
        [Tooltip("Element that shows the panel while hovered. It needs a Graphic with Raycast Target on to receive the pointer.")]
        public GameObject trigger;

        [Tooltip("Panel shown while the trigger is hovered or selected.")]
        public GameObject panel;

        [System.NonSerialized] public HoverRelay relay;
        [System.NonSerialized] public System.Action<bool> handler;
    }
    [Tooltip("Put the leaderboard manager here")]
    [SerializeField] LeaderboardManager leaderboardManager;

    [Tooltip("Panels shown while their trigger elements are hovered or selected.")]
    [SerializeField] HoverPanel[] hoverPanels;

    [Tooltip("Level currently shown. Replaced when a level pin is selected.")]
    [SerializeField] LevelBaseData levelData;

    [Tooltip("Image that displays the level splash.")]
    [SerializeField] Image splashImage;

    [Tooltip("Displays the level name.")]
    [SerializeField] TMP_Text levelNameText;

    [Tooltip("Displays the level description.")]
    [SerializeField] TMP_Text levelDescriptionText;

    [Tooltip("Displays the saved highscore.")]
    [SerializeField] TMP_Text highscoreText;

    [Tooltip("Displays the saved best time.")]
    [SerializeField] TMP_Text bestTimeText;

    [Tooltip("Displays each star's minimum score, from 1 star through 5 stars.")]
    [SerializeField] TMP_Text[] starScoreLabels = new TMP_Text[5];

    [Tooltip("Earned-star row for the selected level.")]
    [SerializeField] StarManager starManager;

    [Tooltip("Row spawned for each challenge.")]
    [SerializeField] ChallengeRowUI challengeRowPrefab;

    [Tooltip("Parent the challenge rows spawn under, e.g. an object with a Vertical Layout Group.")]
    [SerializeField] Transform challengeRowParent;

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

        BindHoverPanels();

        if (levelData != null)
            Apply(levelData);
    }

    void OnDisable()
    {
        if (backButton != null)
            backButton.onClick.RemoveListener(Hide);

        if (playButton != null)
            playButton.onClick.RemoveListener(Play);

        UnbindHoverPanels();
    }

    void BindHoverPanels()
    {
        if (hoverPanels == null)
            return;

        foreach (HoverPanel entry in hoverPanels)
        {
            if (entry == null)
                continue;

            if (entry.panel != null)
                entry.panel.SetActive(false);

            if (entry.trigger == null || entry.panel == null)
                continue;

            if (!entry.trigger.TryGetComponent(out entry.relay))
                entry.relay = entry.trigger.AddComponent<HoverRelay>();

            GameObject panel = entry.panel;
            entry.handler = visible => panel.SetActive(visible);
            entry.relay.HoverChanged += entry.handler;
        }
    }

    void UnbindHoverPanels()
    {
        if (hoverPanels == null)
            return;

        foreach (HoverPanel entry in hoverPanels)
        {
            if (entry == null)
                continue;

            if (entry.relay != null && entry.handler != null)
                entry.relay.HoverChanged -= entry.handler;

            entry.handler = null;

            if (entry.panel != null)
                entry.panel.SetActive(false);
        }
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

        if (levelDescriptionText != null)
            levelDescriptionText.text = data.LevelDescription;

        if (highscoreText != null)
            highscoreText.text = SaveManager.instance != null ? SaveManager.instance.GetLevelSaveData(data).bestScore.ToString("$#,##0", CultureInfo.InvariantCulture) : 0.ToString("$#,##0", CultureInfo.InvariantCulture);

        if (bestTimeText != null)
        {
            float bestTime = SaveManager.instance != null ? SaveManager.instance.GetBestTimeInSeconds(data) : 0f;
            bestTimeText.text = FormatTime(bestTime);
        }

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

        leaderboardManager.level = levelData;
        leaderboardManager.HandleUpdateLeaderboard();

        ShowChallenges(data);
    }

    void ShowChallenges(LevelBaseData data)
    {
        // Clear rows from the previously shown level.
        foreach (Transform child in challengeRowParent)
            Destroy(child.gameObject);

        foreach (Challenge challenge in data.Challenges)
        {
            ChallengeRowUI row = Instantiate(challengeRowPrefab, challengeRowParent);

            if (SaveManager.instance.WasChallengeCompleted(data, challenge))
            {
                row.Set(challenge, true);
            }
            else
            {
                row.Set(challenge, false);
            }
        }
    }

    /// <summary>
    /// Formats a best time as minutes:seconds.hundredths, or "--:--" when there is no time yet.
    /// </summary>
    public static string FormatTime(float seconds)
    {
        if (seconds <= 0f)
            return "--:--";

        int totalHundredths = Mathf.FloorToInt(seconds * 100f);
        int minutes = totalHundredths / 6000;
        int secs = totalHundredths / 100 % 60;
        int hundredths = totalHundredths % 100;
        return $"{minutes:00}:{secs:00}.{hundredths:00}";
    }
}
