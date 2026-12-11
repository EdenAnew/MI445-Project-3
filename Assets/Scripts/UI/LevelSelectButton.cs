using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Level pin on the select screen. Locked levels are faded and hide their stars.
/// An unlocked pin opens the level overview.
/// </summary>
public class LevelSelectButton : MonoBehaviour, IPointerClickHandler
{
    [Tooltip("The level this pin represents.")]
    [SerializeField] LevelBaseData levelData;

    [Tooltip("Fades the whole pin when the level is locked.")]
    [SerializeField] CanvasGroup canvasGroup;

    [Tooltip("Star row hidden until this level's prerequisites are met.")]
    [SerializeField] GameObject starsRoot;

    [Tooltip("Shows how many stars the saved highscore has earned.")]
    [SerializeField] StarManager starManager;

    [Tooltip("Overview screen opened when this unlocked pin is selected.")]
    [SerializeField] LevelOverviewUI overview;

    [Tooltip("Canvas group alpha used while the level is locked.")]
    [SerializeField] float lockedAlpha = 0.45f;

    [Tooltip("Deep click played when this unlocked pin opens the overview.")]
    [SerializeField] PlayUISFX clickSound;

    void OnEnable()
    {
        ApplyLockState();
    }

    /// <summary>
    /// Fades the pin and hides its stars when prerequisites are not met.
    /// </summary>
    public void ApplyLockState()
    {
        bool unlocked = levelData != null && levelData.IsUnlocked();

        if (canvasGroup != null)
            canvasGroup.alpha = unlocked ? 1f : lockedAlpha;

        if (starsRoot != null)
            starsRoot.SetActive(unlocked);

        if (unlocked && starManager != null)
            starManager.Bind(levelData);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (levelData == null || overview == null)
            return;

        if (!levelData.IsUnlocked())
            return;

        if (clickSound != null)
            clickSound.PlaySFX();

        overview.Show(levelData);
    }
}
