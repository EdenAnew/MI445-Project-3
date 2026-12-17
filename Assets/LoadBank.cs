using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadBank : MonoBehaviour
{
    public static LoadBank instance = null;

    uint menuMus;
    public uint levelMus;
    bool menuMusPlaying;
    bool levelMusPlaying;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += ChangeMus;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= ChangeMus;
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        AkUnitySoundEngine.LoadBank("SoundBank", out uint bankID);
        AkUnitySoundEngine.LoadBank("Ambience", out uint ambienceID);
        AkUnitySoundEngine.LoadBank("Props", out uint propID);
        AkUnitySoundEngine.LoadBank("Mus", out uint musID);
    }

    private void Start()
    {
        if (SceneManager.GetActiveScene().name == "MainMenu") StartMenuMus();
    }

    void ChangeMus(Scene newScene, LoadSceneMode loadMode)
    {
        if (newScene.name == "MainMenu")
        {
            StopLevelMus();
            StartMenuMus();
        }
        else
        {
            StopMenuMus();
            StopLevelMus(); 
            StartLevelMus();
        }
    }

    void StartMenuMus()
    {
        if (menuMusPlaying) return;
        menuMus = AkUnitySoundEngine.PostEvent("MainMenuMus", gameObject);
        menuMusPlaying = true;
    }

    void StopMenuMus()
    {
        if (!menuMusPlaying) return;
        AkUnitySoundEngine.StopPlayingID(menuMus, 500, AkCurveInterpolation.AkCurveInterpolation_Linear);
        menuMusPlaying = false;
    }

    void StartLevelMus()
    {
        levelMus = AkUnitySoundEngine.PostEvent("LevelMus", gameObject);
        levelMusPlaying = true;
    }

    void StopLevelMus()
    {
        if (!levelMusPlaying) return;
        AkUnitySoundEngine.StopPlayingID(levelMus, 0, AkCurveInterpolation.AkCurveInterpolation_Linear);
        levelMusPlaying = false;
    }
}