using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class LevelManager: MonoBehaviour
{
    public static LevelManager instance = null;

    [Tooltip("The scriptable object that corresponds to this level.")]
    public LevelBaseData levelInfo;

    [Tooltip("References to playerBlockers (usually used to block certain exits) that will be disabled when the main crime is complete.")]
    public GameObject[] playerBlockers;

    [Tooltip("HUD object that is turned on when the main crime is committed.")]
    [SerializeField] GameObject mainCrimeHUD;


    [Tooltip("Starts the game timer")]
    public bool startGame;

    [Header("Game Time")]
    [Tooltip("Enter the total game time in minutes here here. Enter '5.5' for 5:30 seconds")]
    public float gameTimeMinutes;
    private float gameTimeSeconds;
    public TextMeshProUGUI gameTimeText;

    /// <summary>
    /// Seconds played since the countdown ended.
    /// </summary>
    public float ElapsedSeconds => gameTimeMinutes * 60f - Mathf.Max(gameTimeSeconds, 0f);

    [Header("Start Countdown")]
    [Tooltip("Seconds counted down before the level begins (3 = '3, 2, 1, GO!')")]
    [SerializeField] int countdownSeconds = 3;
    [Tooltip("Text shown when the countdown finishes")]
    [SerializeField] string countdownGoText = "GO!";
    [Tooltip("How long the GO text stays on screen after the level begins")]
    [SerializeField] float countdownGoDisplayTime = 0.75f;
    [SerializeField] TextMeshProUGUI countdownText;

    [Header("Game Over")]
    [Tooltip("Found in the scene automatically if left empty")]
    [SerializeField] GameOverScreen gameOverScreen;

    private bool countdownFinished = false;
    private bool levelEnded = false;

    /// <summary>
    /// True between the end of the start countdown and the level being won or lost.
    /// Defaults to true in scenes without a LevelManager so test scenes stay playable.
    /// </summary>
    public static bool GameActive => instance == null || (instance.countdownFinished && !instance.levelEnded);


    // Has the main crime been committed?
    private bool mainCrimeCommitted = false;


    // TESTING CODE 1 - PLEASE REMOVE IF NOT COMMENTED
    //[SerializeField] LevelPrerequsiteScoreTest testPrerequsites;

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

    void Start()
    {
        gameTimeSeconds = gameTimeMinutes * 60;

        if (gameOverScreen == null)
            gameOverScreen = FindObjectOfType<GameOverScreen>(true);
        if (gameOverScreen != null)
            gameOverScreen.Hide();
        else
            Debug.LogWarning("LevelManager: No GameOverScreen in the scene, so no victory/defeat screen will show.");

        StartCoroutine(StartCountdown());
        AkUnitySoundEngine.PostEvent("ambiencePlay", gameObject);
    }

    /// <summary>
    /// Counts down before the level begins, then starts the game timer
    /// and allows player input. Uses scaled time so pausing also pauses the countdown.
    /// </summary>
    IEnumerator StartCountdown()
    {
        startGame = false;
        countdownFinished = false;
        AkUnitySoundEngine.PostEvent("countDown", gameObject);

        if (countdownText != null)
            countdownText.gameObject.SetActive(true);

        for (int i = countdownSeconds; i > 0; i--)
        {
            if (countdownText != null)
                countdownText.text = i.ToString();
            yield return new WaitForSeconds(1f);
        }

        countdownFinished = true;
        startGame = true;

        if (countdownText != null)
        {
            countdownText.text = countdownGoText;
            yield return new WaitForSeconds(countdownGoDisplayTime);
            countdownText.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        HandleTimer();
    }

    /// <summary>
    /// Handles converting the level timer to text,
    /// as well as ending the game when timer ends.
    /// 
    /// Not a coroutine for easier text handling(?)
    /// </summary>
    void HandleTimer()
    {
        if (gameTimeText != null)
            TimerToText();
        if (startGame)
        {
            gameTimeSeconds -= Time.deltaTime;
            if (gameTimeSeconds <= 0)
            {
                LevelLost();
            }
        }
    }

    /// <summary>
    /// Called when the level is lost (timer ran out or the player was caught).
    /// </summary>
    public void LevelLost()
    {
        if (levelEnded)
            return;

        Debug.Log("You just lost.");
        Time.timeScale = 0;
        EndLevel(false);
    }

    /// <summary>
    /// Called when the level is won.
    /// </summary>
    void LevelWon()
    {
        if (levelEnded)
            return;

        Debug.Log("You just won.");
        EndLevel(true);

        int totalScore = 0;
        if (ScoreManager.instance != null)
            totalScore = ScoreManager.instance.TotalScore;

        LevelResults results = new LevelResults(totalScore, (gameTimeMinutes * 60) - gameTimeSeconds);
        SaveManager.instance?.SaveLevelResults(levelInfo, results);

        if (ChallengeManager.instance != null)
            SaveManager.instance?.SaveChallengeResults(levelInfo, ChallengeManager.instance.GetChallengeCompletionStatuses());

        levelInfo?.SubmitHighscore(totalScore);

        Time.timeScale = 0;

        // TESTING CODE 1 - PLEASE REMOVE IF NOT COMMENTED
        //testPrerequsites.AttemptUpdateText();
    }

    /// <summary>
    /// Stops the level, freezes gameplay, and shows the results screen.
    /// </summary>
    void EndLevel(bool won)
    {
        levelEnded = true;
        startGame = false;
        StopAllCoroutines();
        if (countdownText != null)
            countdownText.gameObject.SetActive(false);

        Main.END_GAME();
        if (gameOverScreen != null)
        {
            AkUnitySoundEngine.PostEvent("ambienceStop", gameObject);
            AkUnitySoundEngine.StopPlayingID(LoadBank.instance.levelMus);
            AkUnitySoundEngine.PostEvent(won ? "victory" : "defeat", gameObject);
            gameOverScreen.Show(won);
        }
            
    }

    /// <summary>
    /// When a crime is committed, we check if it was the main crime,
    /// and set our main crime flag to true if it was.
    /// </summary>
    void CheckForMainCrime(CrimeInfo crime)
    {
        Debug.Log("LevelManager got it");
        if (crime.main)
        {
            mainCrimeCommitted = true;
            foreach(GameObject blocker in playerBlockers) blocker.SetActive(false);
            if (mainCrimeHUD != null)
                mainCrimeHUD.SetActive(true);
            Debug.Log("GameManager: The main crime was committed!");
        }
        else
        {
            Debug.Log($"You just committed a minor crime: {crime.type}");
        }
    }

    /// <summary>
    /// The logic the GameManager undergoes when attempting to go through
    /// a level exit.
    /// </summary>
    public void AttemptExit()
    {
        if(mainCrimeCommitted)
        {
            LevelWon();
        }
        else
        {
            Debug.Log("You tried to leave, but you haven't committed the main crime yet.");
        }
    }

    /// <summary>
    /// Converts the level timer to text
    /// </summary>
    public void TimerToText()
    {
        //translates in game time to text mesh pro to be displayed
        int minutes = Mathf.FloorToInt(gameTimeSeconds / 60f);
        int seconds = Mathf.FloorToInt(gameTimeSeconds % 60f);
        gameTimeText.text = $"{minutes:00}:{seconds:00}";
    }

    private void OnEnable()
    {
        Crime.OnCrimeCommitted += CheckForMainCrime;
        Enemy.onPlayerEnemyCollision += LevelLost;
    }

    private void OnDisable()
    {
        Crime.OnCrimeCommitted -= CheckForMainCrime;
        Enemy.onPlayerEnemyCollision -= LevelLost;
    }
}

/// <summary>
/// The results of the level.
/// Mostly for later developmental ease.
/// </summary>
public class LevelResults
{
    public int Score { get; }
    public float TimeInSeconds { get; }

    public LevelResults(int score, float timeInSeconds)
    {
        Score = score;
        TimeInSeconds = timeInSeconds;
    }
}