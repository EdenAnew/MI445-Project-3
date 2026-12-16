using System.Globalization;
using UnityEngine;
using TMPro;

/// <summary>
/// Counts the HUD score text up toward the latest total instead of jumping.
/// </summary>
[RequireComponent(typeof(TextMeshProUGUI))]
public class ScoreTicker : MonoBehaviour
{
    [Tooltip("Seconds it takes to tick from the displayed score up to a new total")]
    [SerializeField] float tickDuration = 0.5f;

    TextMeshProUGUI text;
    float displayedScore;
    int targetScore;
    float tickSpeed;

    private void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    private void Start()
    {
        targetScore = ScoreManager.instance != null ? ScoreManager.instance.TotalScore : 0;
        displayedScore = targetScore;
        WriteText((int)displayedScore);
    }

    private void OnEnable()
    {
        ScoreManager.OnScoreChanged += SetTarget;
    }

    private void OnDisable()
    {
        ScoreManager.OnScoreChanged -= SetTarget;
    }

    private void Update()
    {
        if (displayedScore >= targetScore) return;

        displayedScore = Mathf.Min(displayedScore + tickSpeed * Time.deltaTime, targetScore);
        WriteText((int)displayedScore);
    }

    void SetTarget(int score)
    {
        targetScore = Mathf.Clamp(score, 0, ScoreManager.MaxScore);
        tickSpeed = Mathf.Max(1f, (targetScore - displayedScore) / Mathf.Max(tickDuration, 0.01f));
    }

    void WriteText(int value)
    {
        text.text = "$" + value.ToString("N0", CultureInfo.InvariantCulture);
    }
}
