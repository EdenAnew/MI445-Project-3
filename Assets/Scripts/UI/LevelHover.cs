using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Shows a level's name, splash, highscore, and saved best time while the pointer is over its pin.
/// </summary>
public class LevelHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Tooltip("The level this hover card describes.")]
    [SerializeField] LevelBaseData levelData;

    [Tooltip("Highlight shown over the pin.")]
    [SerializeField] GameObject hover;

    [Tooltip("Card shown beside the pin.")]
    [SerializeField] GameObject info;

    [Tooltip("Displays the level splash.")]
    [SerializeField] Image levelImage;

    [Tooltip("Displays the level name.")]
    [SerializeField] TMP_Text levelNameText;

    [Tooltip("Displays the saved highscore.")]
    [SerializeField] TMP_Text highscoreText;

    [Tooltip("Displays the saved best time.")]
    [SerializeField] TMP_Text bestTimeText;

    void Awake()
    {
        Refresh();
        SetVisible(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Refresh();
        SetVisible(true);
    }

    public void OnPointerExit(PointerEventData eventData) => SetVisible(false);

    void SetVisible(bool visible)
    {
        if (hover != null)
            hover.SetActive(visible);

        if (info != null)
            info.SetActive(visible);
    }

    /// <summary>
    /// Fills the card from the level data and the saved best time.
    /// </summary>
    public void Refresh()
    {
        if (levelData == null)
            return;

        if (levelImage != null)
            levelImage.sprite = levelData.LevelSplash;

        if (levelNameText != null)
            levelNameText.text = levelData.LevelName;

        if (highscoreText != null)
            highscoreText.text = SaveManager.instance != null ? SaveManager.instance.GetLevelSaveData(levelData).bestScore.ToString("N0") : 0.ToString("N0");

        if (bestTimeText != null)
            bestTimeText.text = "Best Time: " + FormatTime(GetBestTime());
    }

    float GetBestTime()
    {
        if (SaveManager.instance == null)
            return 0f;

        return SaveManager.instance.GetBestTimeInSeconds(levelData);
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
