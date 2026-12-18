using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class SaveManager : MonoBehaviour
{
    public static SaveManager instance = null;
    // The actual save data structure
    private GameSave gameSave;
    // The file path we're saving the save data
    private string savePath;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);

        transform.parent = null;
        savePath = Path.Combine(Application.persistentDataPath, "save.json");

        LoadGame();
    }

    /// <summary>
    /// Loads the game from the json file, if it exists
    /// </summary>
    void LoadGame()
    {
        if(File.Exists(savePath))
            gameSave = JsonUtility.FromJson<GameSave>(File.ReadAllText(savePath)); 
        else
            gameSave = new GameSave();

        Debug.Log("Game Data Loaded!");
    }

    /// <summary>
    /// Saves the game to the json file.
    /// </summary>
    void SaveGame()
    {
        File.WriteAllText(savePath, JsonUtility.ToJson(gameSave, true));

        Debug.Log("Game Data Saved!");
    }

    /// <summary>
    /// Creates new level save data for a level.
    /// </summary>
    /// <param name="newLevelBaseData">The base data for the new level save we'll create</param>
    /// <returns></returns>
    LevelSaveData CreateNewLevelSaveData(LevelBaseData newLevelBaseData)
    {
        LevelSaveData newLevel = new LevelSaveData(newLevelBaseData.LevelID);
        gameSave.levelData.Add(newLevel);
        SaveGame();
        return newLevel;
    }

    /// <summary>
    /// Get the level save data of some level.
    /// </summary>
    /// <param name="requestedLevel">The level that you'd like the save data for.</param>
    /// <returns></returns>
    public LevelSaveData GetLevelSaveData(LevelBaseData requestedLevel)
    { 
        foreach (LevelSaveData level in gameSave.levelData)
        {
            if (level.levelID == requestedLevel.LevelID)
                return level;
        }
        
        // If we get past the for loop without returning the level, it follows that
        // there must not exist any save data for the level with the passed id.
        // Therefore, we create it and return.
        return CreateNewLevelSaveData(requestedLevel);
    }

    /// <summary>
    /// The saved best time for a level, in seconds. Zero when that level has never been won.
    /// </summary>
    public float GetBestTimeInSeconds(LevelBaseData requestedLevel)
    {
        if (requestedLevel == null || gameSave == null)
            return 0f;

        foreach (LevelSaveData level in gameSave.levelData)
        {
            if (level.levelID == requestedLevel.LevelID)
                return level.HasBestTime ? level.bestTimeInSeconds : 0f;
        }

        return 0f;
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

    /// <summary>
    /// Saves the completed levels results by attempting to update any
    /// level save data.
    /// </summary>
    /// <param name="completedLevel">The level that was just completed</param>
    /// <param name="results">The results of the level that was just completed</param>
    public void SaveLevelResults(LevelBaseData completedLevel, LevelResults results)
    {
        LevelSaveData requestedSave = GetLevelSaveData(completedLevel);
        requestedSave.ApplyNewLevelData(completedLevel, results);
        SaveGame();
    }

    /// <summary>
    /// Saves a level's challenge results
    /// </summary>
    /// <param name="completedLevel">The level that was just completed</param>
    /// <param name="challengeCompletion">The challenge results of the level that was just completed</param>
    public void SaveChallengeResults(LevelBaseData completedLevel, Dictionary<Challenge, bool> challengeCompletion)
    {
        LevelSaveData requestedSave = GetLevelSaveData(completedLevel);
        requestedSave.ApplyNewCompletedChallenges(challengeCompletion);
        SaveGame();
    }


    /// <summary>
    /// Returns whether or not a challenge was completed
    /// </summary>
    /// <param name="level">The level the challenge belongs to</param>
    /// <param name="challenge">The challenge that we want to see the completion status of</param>
    /// <returns></returns>
    public bool WasChallengeCompleted(LevelBaseData level, Challenge challenge)
    {
        LevelSaveData requestedSave = GetLevelSaveData(level);
        return requestedSave.completedChallenges.Contains(challenge.ChallengeID);
    }
}

/// <summary>
/// The bundle of information that our game is saving.
/// Right now, this is just level save data.
/// </summary>
[System.Serializable]
class GameSave
{
    public List<LevelSaveData> levelData = new List<LevelSaveData>();
}

/// <summary>
/// A class outlining what each level should be saving after it is finished.
/// </summary>
[System.Serializable]
public class LevelSaveData
{
    public LevelSaveData(string id)
    {
        levelID = id;
    }

    // The ID of this level
    public string levelID;

    // The best time the player has gotten in this level, in seconds
    public float bestTimeInSeconds = int.MaxValue;

    /// <summary>
    /// False until the level has been won at least once; bestTimeInSeconds is a placeholder until then.
    /// </summary>
    public bool HasBestTime => bestTimeInSeconds > 0f && bestTimeInSeconds < int.MaxValue;

    // The best score the player has gotten in this level
    public int bestScore = 0;

    // Whether or not this level has been completed before
    public bool completed = false;

    // What challenges have been completed for this level
    public List<string> completedChallenges = new List<string>();

    /// <summary>
    /// Compares session level completed results to all-time best results.
    /// Saves whichever is best.
    /// </summary>
    /// <param name="level">The level base data.</param>
    /// <param name="results">This sessions level completion results.</param>
    public void ApplyNewLevelData(LevelBaseData level, LevelResults results)
    {
        if (results.Score > bestScore)
            bestScore = results.Score;

        if (results.TimeInSeconds < bestTimeInSeconds)
            bestTimeInSeconds = results.TimeInSeconds;

        if(level.MinimumScore <= bestScore)
            completed = true;
    }

    /// <summary>
    /// Applies any challenges not in this completed challenge list to it.
    /// </summary>
    /// <param name="challengeCompletion">The challenge completion dictionary</param>
    public void ApplyNewCompletedChallenges(Dictionary<Challenge, bool> challengeCompletion)
    {
        foreach (KeyValuePair<Challenge, bool> entry in challengeCompletion)
        {
            // If challenge was completed, and challenge has not been completed in the past
            if (entry.Value == true && !completedChallenges.Contains(entry.Key.ChallengeID))
            {
                completedChallenges.Add(entry.Key.ChallengeID);
            }
        }
    }
}
