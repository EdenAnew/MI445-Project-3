using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// End-of-level results panel. Shared by victory and defeat; only the
/// matching title and swoosh are shown.
/// </summary>
public class GameOverScreen : MonoBehaviour
{
    [Header("Victory")]
    [SerializeField] GameObject victoryTitle;
    [SerializeField] GameObject victorySwoosh;

    [Header("Defeat")]
    [SerializeField] GameObject defeatTitle;
    [SerializeField] GameObject defeatSwoosh;

    [Header("Results")]
    [SerializeField] TMP_Text bountyText;

    [Header("Buttons")]
    [SerializeField] Button replayButton;
    [SerializeField] Button continueButton;
    [SerializeField] string continueSceneName = "MainMenu";

    void Awake()
    {
        if (replayButton != null)
            replayButton.onClick.AddListener(Main.RESTART_GAME);
        if (continueButton != null)
            continueButton.onClick.AddListener(Continue);
    }

    /// <summary>
    /// Opens the panel with the victory or defeat variant.
    /// </summary>
    public void Show(bool won)
    {
        SetActive(victoryTitle, won);
        SetActive(victorySwoosh, won);
        SetActive(defeatTitle, !won);
        SetActive(defeatSwoosh, !won);

        if (bountyText != null && ScoreManager.instance != null)
            bountyText.text = "BOUNTY: $" + ScoreManager.instance.TotalScore.ToString("N0");

        transform.SetAsLastSibling();
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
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
