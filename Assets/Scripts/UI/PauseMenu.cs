using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Wires pause panel buttons to resume, restart, and open settings.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    [SerializeField] Button resumeButton;
    [SerializeField] Button restartButton;
    [SerializeField] Button settingsButton;
    [SerializeField] GameObject settingsPanel;
    [SerializeField] Button settingsBackButton;

    void Awake()
    {
        if (resumeButton != null)
            resumeButton.onClick.AddListener(Main.RESUME_GAME);
        if (restartButton != null)
            restartButton.onClick.AddListener(Main.RESTART_GAME);
        if (settingsButton != null)
            settingsButton.onClick.AddListener(OpenSettings);
        if (settingsBackButton != null)
            settingsBackButton.onClick.AddListener(CloseSettings);
    }

    void OnDisable()
    {
        CloseSettings();
    }

    void OpenSettings()
    {
        if (settingsPanel == null)
            return;

        settingsPanel.SetActive(true);
        settingsPanel.transform.SetAsLastSibling();
    }

    void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }
}
