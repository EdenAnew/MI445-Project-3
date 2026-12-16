using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField]
    [Tooltip("The prefab for the enemies.")]
    private GameObject enemy;

    [Header("UI")]
    [SerializeField]
    [Tooltip("The distance enemies must be from the player before a vignette will appear.")]
    private float vignetteDistance = 1f;

    [Header("Enemy Player Awareness")]

    [SerializeField]
    [Tooltip("Once this many seconds progress into the game, enemies will become permanently aware of the player's location permanently.")]
    private float enemyAwareOfPlayerTime = 40;

    // The event used to broadcast that we hit the enemy time
    public static event System.Action OnEnemyAwarenessTimer;

    // The event call is for enemies that have already spawned, this variable is nice for enemies that havent spawned yet.
    // The event is also nice if we want a UI event.
    bool enemiesKnow = false;

    [Header("Enemy Spawning")]

    [SerializeField]
    [Tooltip("The amount of time that enemies do not collide with certain layers upon first spawning")]
    private float noCollideTime = 1f;

    [SerializeField]
    [Tooltip("The layers to temporarily exclude from enemy collisions when they are first spawned.")]
    private LayerMask temporaryExcludedLayers;

    [SerializeField]
    [Tooltip("The list of spawners for timed enemies. Spawners include a location, and a time for when the spawning occurs.")]
    private Spawners[] spawners;

    [SerializeField]
    [Tooltip("The list of spawners for dynamically-spawned enemies. Spawners include a location, a time for when the spawning occurs, and the score needed before the enemy spawns.")]
    // These are a list instead of an array because I want to remove spawners after they spawn for performance
    private List<DynamicSpawners> scoreBasedSpawners;
    private List<DynamicSpawners> spawnersToRemove = new List<DynamicSpawners>();


    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine("EnemyAwarenessTimer");
        for (int i = 0; i < spawners.Length; i++)
        {
            StartCoroutine(nameof(SpawnTimedEnemy), i);
        }

    }

    IEnumerator EnemyAwarenessTimer()
    {
        yield return new WaitForSeconds(enemyAwareOfPlayerTime);
        Debug.Log("Enemies know where you are!");
        OnEnemyAwarenessTimer?.Invoke();
        enemiesKnow = true;
    }

    IEnumerator SpawnTimedEnemy(int index)
    {
        yield return new WaitForSeconds(spawners[index].spawnTime);
        SpawnEnemy(spawners[index].spawnTransform.position);
    }

    /// <summary>
    /// Spawns an enemy at the specified position
    /// </summary>
    /// <param name="position">The position to spawn an enemy at</param>
    void SpawnEnemy(Vector3 position)
    {
        GameObject enemyInstance = Instantiate(enemy, position, Quaternion.identity);
        Enemy enemyScript = enemyInstance.GetComponentInChildren<Enemy>();

        if (enemyScript == null)
        {
            Debug.LogWarning("The thing you're trying to spawn in EnemyManager doesn't have an enemy script?");
        }
        else
        {
            enemyScript.VignetteDistance = vignetteDistance;
            enemyScript.StartCoroutine(enemyScript.TemporaryNoCollide(temporaryExcludedLayers, noCollideTime));
            if (enemiesKnow)
            {
                enemyScript.GainPlayerAwareness();
            }
        }
    }

    void HandleDynamicSpawning(int score)
    {
        foreach (DynamicSpawners spawner in scoreBasedSpawners)
        {
            if (spawner.scoreThreshold <= score)
            {
                SpawnEnemy(spawner.spawnTransform.position);
                spawnersToRemove.Add(spawner);
            }
        }

        foreach (DynamicSpawners spawner in spawnersToRemove)
            scoreBasedSpawners.Remove(spawner);

        spawnersToRemove.Clear();
    }

    private void OnEnable()
    {
        ScoreManager.OnScoreChanged += HandleDynamicSpawning;
    }

    private void OnDisable()
    {
        ScoreManager.OnScoreChanged -= HandleDynamicSpawning;
    }
}




/*
 * YES!!!!!!!!!!!
 * I KNOW THAT THESE SHOULD BE SUPER CLASSED AND SUBCLASSED
 * BUT THE DESIGNERS HAVE ALREADY WORKED VERY HARD ON THEIR SPAWNERS
 * AND CHANGING THE CLASS STRUCTURE DELETES THOSE VALUES
 * DO YOU REALLY WANT TO TAKE THAT AWAY FROM THEM???
 */


[System.Serializable]
class Spawners
{
    [Tooltip("The location you'd like to spawn an enemy.")]
    public Transform spawnTransform;
    [Tooltip("The time at which you'd like an enemy to spawn, at the location specified.")]
    public float spawnTime = 0f;
}

[System.Serializable]
class DynamicSpawners
{
    [Tooltip("The location you'd like to spawn an enemy.")]
    public Transform spawnTransform;
    [Tooltip("The score needed before this spawner will spawn.")]
    public int scoreThreshold = 0;
}
