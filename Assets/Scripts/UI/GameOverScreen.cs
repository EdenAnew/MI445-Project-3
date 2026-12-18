using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// End-of-level results panel. Shared by victory and defeat; only the
/// matching title and swoosh are shown. Plays its reveal on unscaled time
/// since the game is frozen. Any button press skips to the end.
/// this script is a fucking disaster proceed with caution
/// </summary>
public class GameOverScreen : MonoBehaviour
{
    [Serializable]
    class CrimeCategory
    {
        [Tooltip("Category this row shows.")]
        public CrimeType type;
        [Tooltip("Name shown on the row.")]
        public string label;

        public CrimeCategory(CrimeType type, string label)
        {
            this.type = type;
            this.label = label;
        }
    }

    // A row spawned from the prefab for one category.
    class CrimeRow
    {
        public CrimeType type;
        public GameObject root;
        public TMP_Text valueText;
        public string inlineLabel; // Set when the prefab has one text, which then shows "Label  $X".
    }

    [Header("Victory")]
    [SerializeField] GameObject victoryTitle;
    [SerializeField] GameObject victorySwoosh;

    [Header("Defeat")]
    [SerializeField] GameObject defeatTitle;
    [SerializeField] GameObject defeatSwoosh;

    [Header("Results")]
    [Tooltip("Wanted text/graphic. Pops in right after the title.")]
    [SerializeField] GameObject wantedText;
    [Tooltip("Bounty total. Pops in after the last crime row, then ticks up from $0.")]
    [SerializeField] TMP_Text bountyText;
    [Tooltip("Time played, shown as mm:ss.")]
    [SerializeField] TMP_Text timerText;

    [Header("Stars")]
    [Tooltip("Image behind the stars. Pops in with the star slots.")]
    [SerializeField] GameObject starBackground;
    [Tooltip("Parent of the empty star slots. Pops in at the stars step.")]
    [SerializeField] GameObject starSlotsRoot;
    [Tooltip("Filled stars, from 1 through 5. Each pops in when the bounty passes its threshold.")]
    [SerializeField] GameObject[] filledStars = new GameObject[5];

    [Header("Rank")]
    [Tooltip("Rank title. Pops in after the bounty finishes ticking.")]
    [SerializeField] TMP_Text rankText;
    [Tooltip("Rank per star count, from 0 stars through 5 stars.")]
    [SerializeField] string[] rankTitles =
    {
        "Public Laughingstock",
        "Sloppy Culprit",
        "Average Perp",
        "Notable Convict",
        "Seasoned Professional",
        "Master Criminal"
    };

    [Header("Crime Breakdown")]
    [Tooltip("Crime score row prefab. Its first TMP text (in hierarchy order) gets the label, the second gets the value. With only one text, it shows both.")]
    [SerializeField] GameObject crimeRowPrefab;
    [Tooltip("Parent the rows spawn under, e.g. an object with a Vertical Layout Group.")]
    [SerializeField] Transform crimeRowParent;
    [Tooltip("Categories in the order they bump in.")]
    [SerializeField] CrimeCategory[] crimeCategories =
    {
        new CrimeCategory(CrimeType.DisturbingThePeace, "Disturbing the Peace"),
        new CrimeCategory(CrimeType.Littering, "Littering"),
        new CrimeCategory(CrimeType.PropertyDestruction, "Property Destruction"),
        new CrimeCategory(CrimeType.IllegalItem, "Illegal Items"),
        new CrimeCategory(CrimeType.Trespassing, "Trespassing"),
        new CrimeCategory(CrimeType.Main, "Main Crime"),
        new CrimeCategory(CrimeType.Other, "Other")
    };

    [Header("Challenges")]
    [Tooltip("Row spawned for each challenge.")]
    [SerializeField] ChallengeRowUI challengeRowPrefab;
    [Tooltip("Parent the challenge rows spawn under, e.g. an object with a Vertical Layout Group.")]
    [SerializeField] Transform challengeRowParent;

    [Header("Buttons")]
    [SerializeField] Button replayButton;
    [SerializeField] Button continueButton;
    [Tooltip("CanvasGroup on the parent of both buttons. Clickable as soon as it starts fading in.")]
    [SerializeField] CanvasGroup buttonsGroup;
    [SerializeField] string continueSceneName = "MainMenu";

    [Header("HUD")]
    [Tooltip("Root of the gameplay HUD. Fades out when this screen opens. A CanvasGroup is added if it has none.")]
    [SerializeField] GameObject hudRoot;
    [Tooltip("How long the HUD takes to fade out.")]
    [SerializeField] float hudFadeDuration = 0.4f;

    [Header("Timing (unscaled seconds)")]
    [Tooltip("Gap between steps: swoosh, title, wanted, timer, stars, buttons, crime rows, bounty.")]
    [SerializeField] float stepDelay = 0.4f;
    [Tooltip("How long each pop takes.")]
    [SerializeField] float popDuration = 0.25f;
    [Tooltip("Peak scale of a pop before it settles at 1.")]
    [SerializeField] float popOvershoot = 1.15f;
    [Tooltip("How long the buttons take to fade in.")]
    [SerializeField] float buttonFadeDuration = 0.3f;
    [Tooltip("How long each crime row's number takes to tick up.")]
    [SerializeField] float rowTickDuration = 0.6f;
    [Tooltip("Gap between crime rows.")]
    [SerializeField] float rowGap = 0.25f;
    [Tooltip("How long the bounty takes to tick up to the total.")]
    [SerializeField] float bountyTickDuration = 1.2f;
    [Tooltip("Presses are ignored this long after opening, so mashing during gameplay doesn't skip the reveal.")]
    [SerializeField] float skipGracePeriod = 0.5f;

    Coroutine sequence;
    IDisposable skipListener;
    bool skipping;
    float openedAt;
    int shownStars;
    int[] starThresholds;
    readonly List<CrimeRow> crimeRows = new List<CrimeRow>();
    readonly List<GameObject> challengeRows = new List<GameObject>();

    void Awake()
    {
        if (replayButton != null)
            replayButton.onClick.AddListener(Main.RESTART_GAME);
        if (continueButton != null)
            continueButton.onClick.AddListener(Continue);
    }

    void OnEnable()
    {
        skipListener = InputSystem.onAnyButtonPress.Call(_ => TrySkip());
    }

    void OnDisable()
    {
        skipListener?.Dispose();
        skipListener = null;
    }

    /// <summary>
    /// Opens the panel with the victory or defeat variant and plays the reveal.
    /// </summary>
    public void Show(bool won)
    {
        ResetElements();
        SpawnChallengeRows(won);
        transform.SetAsLastSibling();
        gameObject.SetActive(true);

        if (sequence != null)
            StopCoroutine(sequence);
        sequence = StartCoroutine(PlaySequence(won));
        StartCoroutine(FadeOutHud());
    }

    public void Hide()
    {
        StopAllCoroutines();
        sequence = null;
        CanvasGroup hud = GetHudGroup();
        if (hud != null)
        {
            hud.alpha = 1f;
            hud.interactable = true;
            hud.blocksRaycasts = true;
        }
        gameObject.SetActive(false);
    }

    CanvasGroup GetHudGroup()
    {
        if (hudRoot == null)
            return null;
        CanvasGroup group = hudRoot.GetComponent<CanvasGroup>();
        return group != null ? group : hudRoot.AddComponent<CanvasGroup>();
    }

    /// <summary>
    /// Fades the gameplay HUD out on unscaled time, since the game is frozen.
    /// </summary>
    IEnumerator FadeOutHud()
    {
        CanvasGroup hud = GetHudGroup();
        if (hud == null)
            yield break;

        hud.interactable = false;
        hud.blocksRaycasts = false;
        float start = hud.alpha;
        for (float time = 0f; time < hudFadeDuration; time += Time.unscaledDeltaTime)
        {
            hud.alpha = Mathf.Lerp(start, 0f, time / hudFadeDuration);
            yield return null;
        }
        hud.alpha = 0f;
    }

    IEnumerator PlaySequence(bool won)
    {
        int total = ScoreManager.instance != null ? ScoreManager.instance.TotalScore : 0;

        WriteBounty(0);
        if (timerText != null && LevelManager.instance != null)
            timerText.text = FormatTime(LevelManager.instance.ElapsedSeconds);

        SetActive(won ? victorySwoosh : defeatSwoosh, true);
        yield return Wait(stepDelay);
        yield return Pop(won ? victoryTitle : defeatTitle);
        yield return Wait(stepDelay);
        yield return Pop(wantedText);
        yield return Wait(stepDelay);
        yield return Pop(timerText != null ? timerText.gameObject : null);
        yield return Wait(stepDelay);
        StartCoroutine(Pop(starBackground));
        yield return Pop(starSlotsRoot);
        yield return Wait(stepDelay);
        yield return FadeInButtons();
        yield return Wait(stepDelay);

        foreach (CrimeRow row in crimeRows)
        {
            int points = ScoreManager.instance != null ? ScoreManager.instance.GetCategoryScore(row.type) : 0;
            StartCoroutine(Pop(row.root));
            yield return Tick(rowTickDuration, points, value => WriteRow(row, value));
            yield return Wait(rowGap);
        }

        foreach (GameObject challengeRow in challengeRows)
        {
            yield return Pop(challengeRow);
            yield return Wait(rowGap);
        }

        yield return Wait(stepDelay);
        yield return Pop(bountyText != null ? bountyText.gameObject : null);
        yield return Tick(bountyTickDuration, total, value =>
        {
            WriteBounty(value);
            if (!skipping)
                UpdateStars(value);
        });

        // Plays one star sound for everything earned if the reveal was skipped.
        UpdateStars(total);

        yield return Wait(stepDelay);
        if (rankText != null && rankTitles != null && rankTitles.Length > 0)
            rankText.text = rankTitles[Mathf.Clamp(CountStars(total), 0, rankTitles.Length - 1)];
        yield return Pop(rankText != null ? rankText.gameObject : null);
        sequence = null;
    }

    void ResetElements()
    {
        skipping = false;
        openedAt = Time.unscaledTime;
        shownStars = 0;
        starThresholds = null;
        if (LevelManager.instance != null && LevelManager.instance.levelInfo != null)
            starThresholds = LevelManager.instance.levelInfo.StarScoreThresholds;

        SetActive(victoryTitle, false);
        SetActive(victorySwoosh, false);
        SetActive(defeatTitle, false);
        SetActive(defeatSwoosh, false);
        SetActive(wantedText, false);
        SetActive(bountyText != null ? bountyText.gameObject : null, false);
        SetActive(timerText != null ? timerText.gameObject : null, false);
        SetActive(starBackground, false);
        SetActive(starSlotsRoot, false);
        SetActive(rankText != null ? rankText.gameObject : null, false);

        if (filledStars != null)
            foreach (GameObject star in filledStars)
                SetActive(star, false);

        SpawnCrimeRows();

        if (buttonsGroup != null)
        {
            buttonsGroup.alpha = 0f;
            buttonsGroup.interactable = false;
            buttonsGroup.blocksRaycasts = false;
        }
    }

    /// <summary>
    /// Replaces any old rows with one fresh row per category. Rows start at
    /// scale 0 but active, so a layout group reserves their space up front.
    /// </summary>
    void SpawnCrimeRows()
    {
        foreach (CrimeRow row in crimeRows)
            if (row.root != null)
                Destroy(row.root);
        crimeRows.Clear();

        if (crimeRowPrefab == null || crimeRowParent == null || crimeCategories == null)
            return;

        foreach (CrimeCategory category in crimeCategories)
        {
            if (category == null)
                continue;

            GameObject root = Instantiate(crimeRowPrefab, crimeRowParent);
            root.transform.localScale = Vector3.zero;

            CrimeRow row = new CrimeRow { type = category.type, root = root };
            TMP_Text[] texts = root.GetComponentsInChildren<TMP_Text>(true);
            if (texts.Length >= 2)
            {
                texts[0].text = category.label;
                row.valueText = texts[1];
            }
            else if (texts.Length == 1)
            {
                row.valueText = texts[0];
                row.inlineLabel = category.label;
            }

            crimeRows.Add(row);
            WriteRow(row, 0);
        }
    }

    void SpawnChallengeRows(bool won)
    {
        foreach (GameObject old in challengeRows)
            if (old != null)
                Destroy(old);
        challengeRows.Clear();

        if (challengeRowPrefab == null || challengeRowParent == null)
            return;

        LevelBaseData data = LevelManager.instance != null ? LevelManager.instance.levelInfo : null;
        if (data == null || data.Challenges == null)
            return;

        // Without a ChallengeManager the rows still show, just all incomplete.
        Dictionary<Challenge, bool> results = null;
        if (ChallengeManager.instance != null)
            results = ChallengeManager.instance.GetChallengeCompletionStatuses();
        else
            Debug.LogWarning("GameOverScreen: No ChallengeManager in the scene, so every challenge shows as incomplete.");

        foreach (Challenge challenge in data.Challenges)
        {
            if (challenge == null)
                continue;

            ChallengeRowUI row = Instantiate(challengeRowPrefab, challengeRowParent);
            row.transform.localScale = Vector3.zero;
            challengeRows.Add(row.gameObject);

            bool completed = won && results != null && results.TryGetValue(challenge, out bool done) && done;
            row.Set(challenge, completed);
        }
    }

    static void WriteRow(CrimeRow row, int value)
    {
        if (row.valueText == null)
            return;

        row.valueText.text = row.inlineLabel != null
            ? row.inlineLabel + "  " + FormatMoney(value)
            : FormatMoney(value);
    }

    void TrySkip()
    {
        if (sequence != null && Time.unscaledTime - openedAt >= skipGracePeriod)
            skipping = true;
    }

    IEnumerator Wait(float seconds)
    {
        float end = Time.unscaledTime + seconds;
        while (!skipping && Time.unscaledTime < end)
            yield return null;
    }

    /// <summary>
    /// Shows the target and punches its scale 0 -> overshoot -> 1.
    /// </summary>
    IEnumerator Pop(GameObject target)
    {
        if (target == null)
            yield break;

        Transform t = target.transform;
        target.SetActive(true);

        for (float time = 0f; time < popDuration && !skipping; time += Time.unscaledDeltaTime)
        {
            float p = time / popDuration;
            float scale = p < 0.6f
                ? Mathf.Lerp(0f, popOvershoot, 1f - Mathf.Pow(1f - p / 0.6f, 2f))
                : Mathf.Lerp(popOvershoot, 1f, (p - 0.6f) / 0.4f);
            t.localScale = Vector3.one * scale;
            yield return null;
        }
        t.localScale = Vector3.one;
    }

    IEnumerator FadeInButtons()
    {
        if (buttonsGroup == null)
            yield break;

        buttonsGroup.interactable = true;
        buttonsGroup.blocksRaycasts = true;
        for (float time = 0f; time < buttonFadeDuration && !skipping; time += Time.unscaledDeltaTime)
        {
            buttonsGroup.alpha = time / buttonFadeDuration;
            yield return null;
        }
        buttonsGroup.alpha = 1f;
    }

    /// <summary>
    /// Counts from 0 up to target over the duration, passing each value to write.
    /// </summary>
    IEnumerator Tick(float duration, int target, Action<int> write)
    {
        for (float time = 0f; time < duration && !skipping; time += Time.unscaledDeltaTime)
        {
            write(Mathf.RoundToInt(target * (time / duration)));
            yield return null;
        }
        write(target);
    }

    /// <summary>
    /// Pops in each filled star the bounty has reached and plays the star sound once.
    /// </summary>
    void UpdateStars(int bounty)
    {
        if (filledStars == null)
            return;

        int earned = CountStars(bounty);
        if (earned <= shownStars)
            return;

        for (int i = shownStars; i < earned && i < filledStars.Length; i++)
            StartCoroutine(Pop(filledStars[i]));
        shownStars = earned;

        AkUnitySoundEngine.SetRTPCValue("StarLevel", earned, gameObject);
        AkUnitySoundEngine.SetSwitch("MaxStars", earned >= 5 ? "Yes" : "No", gameObject);
        AkUnitySoundEngine.PostEvent("starSound", gameObject);
    }

    /// <summary>
    /// How many stars (0-5) the bounty has earned on this level.
    /// </summary>
    int CountStars(int bounty)
    {
        if (starThresholds == null)
            return 0;

        int earned = 0;
        for (int i = 0; i < starThresholds.Length && i < 5; i++)
        {
            if (bounty >= starThresholds[i])
                earned = i + 1;
        }
        return earned;
    }

    void WriteBounty(int value)
    {
        if (bountyText != null)
            bountyText.text = "BOUNTY: " + FormatMoney(value);
    }

    static string FormatMoney(int value)
    {
        value = Mathf.Clamp(value, 0, ScoreManager.MaxScore);
        return "$" + value.ToString("N0", CultureInfo.InvariantCulture);
    }

    static string FormatTime(float seconds)
    {
        int minutes = Mathf.FloorToInt(seconds / 60f);
        int secs = Mathf.FloorToInt(seconds % 60f);
        return $"{minutes:00}:{secs:00}";
    }

    void Continue()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(continueSceneName);
    }

    static void SetActive(GameObject target, bool active)
    {
        if (target != null)
            target.SetActive(active);
    }
}
