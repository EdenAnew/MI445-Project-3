using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Leaderboards;
using Unity.Services.Leaderboards.Models;
using System.Threading.Tasks;
using TMPro;


// Partially adapted last minute, using this as a source: https://www.youtube.com/watch?v=hRHtt6rybm4
public class LeaderboardManager : MonoBehaviour
{
    [Tooltip("What level is this for?")]
    public LevelBaseData level;
    [Tooltip("The number of displayed entries for leaderboards")]
    public int numberOfLeaderboardEntries = 5;

    [Header("Score Leaderboard")]
    [SerializeField] private GameObject scoreLeaderboardParent;
    [SerializeField] private Transform highScorePrefab;

    [Header("Time Leaderboard")]
    [SerializeField] private GameObject timeLeaderboardParent;
    [SerializeField] private Transform bestTimePrefab;

    private string monumentScoreLeaderboardID = "Bountyfool_MonumentLevelScoreLeaderboard";
    private string monumentTimeLeaderboardID = "Bountyfool_LevelMonumentTimeLeaderboard";

    private string bankScoreLeaderboardID = "Bountyfool_LevelBankScoreLeaderboard";
    private string bankTimeLeaderboardID = "Bountyfool_LevelBankTimeLeaderboard";

    private string tutorialScoreLeaderboardID = "Bountyfool_TutorialScoreLeaderboard";
    private string tutorialTimeLeaderboardID = "Bountyfool_TutorialTimeLeaderboard";

    // Start is called before the first frame update
    async void Start()
    {
        // Apparently networking errors can crash the game entirely.
        // I have very little time. Sorry!
        try
        {
            if (SaveManager.instance == null)
            {
                Debug.LogError("What are we doing here man we forgot the save manager it's all ruined please add a save manager or leaderboards wont work");
                return;
            }

            await StartOnlineServices.StartSystems();
        }
        catch(System.Exception exception)
        {
            Debug.LogError("Leaderboard Error: " + exception);
        }
    }

    /// <summary>
    /// Handles the logic for updating the leaderboard
    /// </summary>
    public async void HandleUpdateLeaderboard()
    {
        // Apparently networking errors can crash the game entirely.
        // I have very little time. Sorry!
        try
        {
            await StartOnlineServices.StartSystems();

            // Update the leaderboard when loading the manager, selected by level
            switch (level.LevelID)
            {
                case "Tutorial":
                    await LeaderboardsService.Instance.AddPlayerScoreAsync(tutorialScoreLeaderboardID, SaveManager.instance.GetLevelSaveData(level).bestScore);
                    await LeaderboardsService.Instance.AddPlayerScoreAsync(tutorialTimeLeaderboardID, SaveManager.instance.GetLevelSaveData(level).bestTimeInSeconds);
                    UpdateLeaderboardEntries(scoreLeaderboardParent, highScorePrefab, tutorialScoreLeaderboardID);
                    UpdateLeaderboardEntries(timeLeaderboardParent, bestTimePrefab, tutorialTimeLeaderboardID);
                    break;

                case "Level2":
                    await LeaderboardsService.Instance.AddPlayerScoreAsync(monumentScoreLeaderboardID, SaveManager.instance.GetLevelSaveData(level).bestScore);
                    await LeaderboardsService.Instance.AddPlayerScoreAsync(monumentTimeLeaderboardID, SaveManager.instance.GetLevelSaveData(level).bestTimeInSeconds);
                    UpdateLeaderboardEntries(scoreLeaderboardParent, highScorePrefab, monumentScoreLeaderboardID);
                    UpdateLeaderboardEntries(timeLeaderboardParent, bestTimePrefab, monumentTimeLeaderboardID);
                    break;

                case "Level3":
                    await LeaderboardsService.Instance.AddPlayerScoreAsync(bankScoreLeaderboardID, SaveManager.instance.GetLevelSaveData(level).bestScore);
                    await LeaderboardsService.Instance.AddPlayerScoreAsync(bankTimeLeaderboardID, SaveManager.instance.GetLevelSaveData(level).bestTimeInSeconds);
                    UpdateLeaderboardEntries(scoreLeaderboardParent, highScorePrefab, bankScoreLeaderboardID);
                    UpdateLeaderboardEntries(timeLeaderboardParent, bestTimePrefab, bankTimeLeaderboardID);
                    break;

                default:
                    break;
            }
        }
        catch (System.Exception exception)
        {
            Debug.LogError("Leaderboard Error: " + exception);
        }
    }

    /// <summary>
    /// Updates the leaderboard that corresponds to a specific level's score/time leaderboard, using the parent of the content
    /// </summary>
    /// <param name="contentParent">The content parent that holds the entries for this id</param>
    /// <param name="entryPrefab">The entry prefab to use (ex. High Score, or Best Time)</param>
    /// <param name="id">The id of a level's score/leaderboard id</param>
    private async void UpdateLeaderboardEntries(GameObject contentParent, Transform entryPrefab, string id)
    {
        int entryCounter = numberOfLeaderboardEntries;
        LeaderboardScoresPage leaderboardScorePage = await LeaderboardsService.Instance.GetScoresAsync(id);

        foreach(Transform child in contentParent.transform)
        {
            Destroy(child.gameObject);
        }

        foreach(LeaderboardEntry entry in leaderboardScorePage.Results)
        {
            Transform t = contentParent.transform;
            Transform leaderboardItem = Instantiate(entryPrefab, t);

            leaderboardItem.GetChild(0).GetComponent<TextMeshProUGUI>().text = entry.PlayerName;
            leaderboardItem.GetChild(1).GetComponent<TextMeshProUGUI>().text = entry.Score.ToString();
            entryCounter--;
            if (entryCounter <= 0)
                break;
        }
    }

    private void OnEnable()
    {
        NameSetter.OnNameChange += HandleUpdateLeaderboard;
    }

    private void OnDisable()
    {
        NameSetter.OnNameChange -= HandleUpdateLeaderboard;
    }
}
