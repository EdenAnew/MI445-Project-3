using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Main : MonoBehaviour
{
    static private Main S;
    [Header("References")]
    [SerializeField] private GameObject pauseUI;

    [Header("Dynamic")]
    [SerializeField]
    static private bool _Paused = false;
    static public bool Paused
    {
        get {return _Paused;}
        set
        {
            _Paused = value;
            Time.timeScale = (_Paused) ? 0 : 1;
            S.pauseUI.SetActive(_Paused);
            AkUnitySoundEngine.PostEvent(_Paused ? "ambiencePause" : "ambienceResume", S.gameObject);
        }
    }

    [SerializeField]
    static private bool _CursorCaptured = false;
    static public bool CursorCaptured
    {
        get {return _CursorCaptured;}
        set
        {
            _CursorCaptured = value;
            Cursor.lockState = (_CursorCaptured) ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !_CursorCaptured;

        }
    }

    static private bool _GameEnded = false;
    static public bool GameEnded { get { return _GameEnded; } }

    private InputMap inputMap;
    private InputAction pauseInput;
    private InputAction returnInput;

    void Awake() 
    {
        S = this;
        inputMap = new InputMap();

        // Static pause state and timeScale survive LoadScene; clear them on boot.
        _Paused = false;
        _GameEnded = false;
        Time.timeScale = 1f;
        if (pauseUI != null)
            pauseUI.SetActive(false);
    }

    void Start()
    {
        // capture, hide cursor when game starts
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnEnable()
    {
        returnInput = inputMap.Menu.Return;
        pauseInput = inputMap.Player.Pause;
        returnInput.Enable();
        pauseInput.Enable();
    }

    private void OnDisable()
    {
        returnInput.Disable();
        pauseInput.Disable();
    }

    private void OnDestroy()
    {
        inputMap.Menu.Disable();
        inputMap.Player.Disable();
    }

    void Update()
    {
        if (_GameEnded) return;
        if (Paused && returnInput.WasPressedThisFrame()) RESUME_GAME();
        else if (!Paused && pauseInput.WasPressedThisFrame()) PAUSE_GAME();
    }

    // if the application is not focused, pause the game
    void OnApplicationFocus(bool focused)
    {
        if (!focused && !Paused && !_GameEnded) PAUSE_GAME();
    }

    // on win/loss, freeze gameplay and free the cursor; pausing is disabled until the scene reloads
    static public void END_GAME()
    {
        _GameEnded = true;
        CursorCaptured = false;
        Time.timeScale = 0f;
    }

    // on pause, show and free the cursor
    static public void PAUSE_GAME() 
    {
        CursorCaptured = false;
        Paused = true;
    }

    // on resume, hide and capture the cursor
    static public void RESUME_GAME() 
    {
        CursorCaptured = true;
        Paused = false;
    }

    // reload the active scene after clearing pause so timeScale is not left at 0
    static public void RESTART_GAME()
    {
        _Paused = false;
        _GameEnded = false;
        Time.timeScale = 1f;
        if (S != null && S.pauseUI != null)
            S.pauseUI.SetActive(false);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}