using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Loads the main menu scene by name.
/// </summary>
public class ExitToMainMenu : MonoBehaviour
{
    [SerializeField] Button exitButton;
    [SerializeField] string sceneName = "MainMenu";

    void Awake()
    {
        if (exitButton != null)
            exitButton.onClick.AddListener(Exit);
    }

    public void Exit()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
