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
            highscoreText.text = "Highscore: " + levelData.Highscore.ToString("N0");

        if (bestTimeText != null)
            bestTimeText.text = "Best Time: " + FormatTime(GetBestTime());
    }

    float GetBestTime()
    {
        if (SaveManager.instance == null)
            return 0f;

        return SaveManager.instance.GetBestTimeInSeconds(levelData);
    }

    static string FormatTime(float seconds)
    {
        int minutes = Mathf.FloorToInt(seconds / 60f);
        int secs = Mathf.FloorToInt(seconds % 60f);
        return $"{minutes:00}:{secs:00}";
    }
}
