using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Binds settings panel controls to GameSettings. Refreshes on open, saves on close.
/// </summary>
public class SettingsUI : MonoBehaviour
{
    [Header("Audio")]
    [Tooltip("Master volume slider. Range is forced to 0-100.")]
    [SerializeField] private Slider masterSlider;
    [Tooltip("Music volume slider. Range is forced to 0-100.")]
    [SerializeField] private Slider musicSlider;
    [Tooltip("SFX volume slider. Range is forced to 0-100.")]
    [SerializeField] private Slider sfxSlider;
    [Tooltip("Ambience volume slider. Range is forced to 0-100.")]
    [SerializeField] private Slider ambienceSlider;

    [Header("Gameplay")]
    [Tooltip("Camera sensitivity slider. Range is forced to 0-1 (0.1x-2x).")]
    [SerializeField] private Slider sensitivitySlider;

    [Header("Display")]
    [Tooltip("ToggleTick button for fullscreen.")]
    [SerializeField] private ToggleTick fullscreenToggle;
    [Tooltip("ToggleTick button for VSync.")]
    [SerializeField] private ToggleTick vsyncToggle;
    [Tooltip("Dropdown filled at runtime with the monitor's supported resolutions.")]
    [SerializeField] private TMP_Dropdown resolutionDropdown;

    private readonly List<Vector2Int> resolutions = new List<Vector2Int>();

    void Awake()
    {
        BindSlider(masterSlider, GameSettings.VolumeChannel.Master);
        BindSlider(musicSlider, GameSettings.VolumeChannel.Music);
        BindSlider(sfxSlider, GameSettings.VolumeChannel.SFX);
        BindSlider(ambienceSlider, GameSettings.VolumeChannel.Ambience);

        if (sensitivitySlider != null)
        {
            sensitivitySlider.minValue = 0f;
            sensitivitySlider.maxValue = 1f;
            sensitivitySlider.onValueChanged.AddListener(v => GameSettings.CameraSensitivity = v);
        }

        if (fullscreenToggle != null)
            fullscreenToggle.onValueChanged.AddListener(on => GameSettings.Fullscreen = on);
        if (vsyncToggle != null)
            vsyncToggle.onValueChanged.AddListener(on => GameSettings.VSync = on);

        if (resolutionDropdown != null)
        {
            BuildResolutionList();
            resolutionDropdown.onValueChanged.AddListener(i => GameSettings.Resolution = resolutions[i]);
        }
    }

    void OnEnable()
    {
        RefreshControls();
    }

    void OnDisable()
    {
        GameSettings.Save();
    }

    void BindSlider(Slider slider, GameSettings.VolumeChannel channel)
    {
        if (slider == null)
            return;

        slider.minValue = GameSettings.MinVolume;
        slider.maxValue = GameSettings.MaxVolume;
        slider.onValueChanged.AddListener(v => GameSettings.SetVolume(channel, v));
    }

    void RefreshControls()
    {
        RefreshSlider(masterSlider, GameSettings.VolumeChannel.Master);
        RefreshSlider(musicSlider, GameSettings.VolumeChannel.Music);
        RefreshSlider(sfxSlider, GameSettings.VolumeChannel.SFX);
        RefreshSlider(ambienceSlider, GameSettings.VolumeChannel.Ambience);

        if (sensitivitySlider != null)
            sensitivitySlider.SetValueWithoutNotify(GameSettings.CameraSensitivity);

        if (fullscreenToggle != null)
            fullscreenToggle.SetIsOn(GameSettings.Fullscreen, false);
        if (vsyncToggle != null)
            vsyncToggle.SetIsOn(GameSettings.VSync, false);

        if (resolutionDropdown != null && resolutions.Count > 0)
        {
            int index = resolutions.IndexOf(GameSettings.Resolution);
            if (index < 0)
                index = resolutions.Count - 1;
            resolutionDropdown.SetValueWithoutNotify(index);
            resolutionDropdown.RefreshShownValue();
        }
    }

    static void RefreshSlider(Slider slider, GameSettings.VolumeChannel channel)
    {
        if (slider != null)
            slider.SetValueWithoutNotify(GameSettings.GetVolume(channel));
    }

    // Screen.resolutions lists each size once per refresh rate; keep unique sizes only.
    void BuildResolutionList()
    {
        resolutions.Clear();
        List<string> options = new List<string>();

        foreach (Resolution r in Screen.resolutions)
        {
            Vector2Int size = new Vector2Int(r.width, r.height);
            if (resolutions.Contains(size))
                continue;

            resolutions.Add(size);
            options.Add(size.x + " x " + size.y);
        }

        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(options);
    }
}
