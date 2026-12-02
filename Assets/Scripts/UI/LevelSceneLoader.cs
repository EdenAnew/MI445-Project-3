using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Loads the scene named on a level.
/// </summary>
public class LevelSceneLoader : MonoBehaviour
{
    [Tooltip("The level whose scene this loader starts.")]
    [SerializeField] LevelBaseData levelData;

    /// <summary>
    /// Points this loader at the level to start.
    /// </summary>
    public void SetLevel(LevelBaseData level)
    {
        levelData = level;
    }

    /// <summary>
    /// Loads the level's scene.
    /// </summary>
    public void Load()
    {
        if (levelData == null || string.IsNullOrEmpty(levelData.SceneName))
            return;

        SceneManager.LoadScene(levelData.SceneName);
    }
}
