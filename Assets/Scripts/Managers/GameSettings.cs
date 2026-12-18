using UnityEngine;

/// <summary>
/// Player settings stored in PlayerPrefs. Setters apply immediately; call Save() to flush to disk.
/// Saved values are re-applied automatically when the game boots.
/// </summary>
public static class GameSettings
{
    public enum VolumeChannel { Master, Music, SFX, Ambience }

    public const float MinVolume = 0f;
    public const float MaxVolume = 100f;

    const string VolumeKeyPrefix = "set_vol_";
    const string FullscreenKey = "set_fullscreen";
    const string VSyncKey = "set_vsync";
    const string ResWidthKey = "set_resW";
    const string ResHeightKey = "set_resH";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void ApplyAll()
    {
        foreach (VolumeChannel channel in System.Enum.GetValues(typeof(VolumeChannel)))
            ApplyVolume(channel, GetVolume(channel));

        QualitySettings.vSyncCount = VSync ? 1 : 0;

        // Only override display if the player has changed it before, so first launch keeps Unity's defaults.
        if (PlayerPrefs.HasKey(ResWidthKey) || PlayerPrefs.HasKey(FullscreenKey))
        {
            Vector2Int res = Resolution;
            Screen.SetResolution(res.x, res.y, ToMode(Fullscreen));
        }
    }

    // ---------- Audio ----------

    public static float GetVolume(VolumeChannel channel)
    {
        return PlayerPrefs.GetFloat(VolumeKeyPrefix + channel, MaxVolume);
    }

    public static void SetVolume(VolumeChannel channel, float value)
    {
        value = Mathf.Clamp(value, MinVolume, MaxVolume);
        PlayerPrefs.SetFloat(VolumeKeyPrefix + channel, value);
        ApplyVolume(channel, value);
    }

    static void ApplyVolume(VolumeChannel channel, float value)
    {
        // TODO: hook up to Wwise, e.g. AkUnitySoundEngine.SetRTPCValue(channel + "Volume", value);
    }

    // ---------- Gameplay ----------

    const string SensitivityKey = "set_sensitivity";

    /// <summary>Raw slider value, 0-1. 0 = 0.1x, 0.5 = 1x (default), 1 = 2x.</summary>
    public static float CameraSensitivity
    {
        get { return PlayerPrefs.GetFloat(SensitivityKey, 0.5f); }
        set { PlayerPrefs.SetFloat(SensitivityKey, Mathf.Clamp01(value)); }
    }

    /// <summary>Multiplier applied to look input, 0.1x-2x. Piecewise so the slider's midpoint stays 1x.</summary>
    public static float SensitivityMultiplier
    {
        get
        {
            float v = CameraSensitivity;
            return v <= 0.5f
                ? Mathf.Lerp(0.1f, 1f, v * 2f)
                : Mathf.Lerp(1f, 2f, (v - 0.5f) * 2f);
        }
    }

    // ---------- Display ----------

    public static bool Fullscreen
    {
        get { return PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 1; }
        set
        {
            PlayerPrefs.SetInt(FullscreenKey, value ? 1 : 0);
            Screen.fullScreenMode = ToMode(value);
        }
    }

    public static bool VSync
    {
        get { return PlayerPrefs.GetInt(VSyncKey, QualitySettings.vSyncCount > 0 ? 1 : 0) == 1; }
        set
        {
            PlayerPrefs.SetInt(VSyncKey, value ? 1 : 0);
            QualitySettings.vSyncCount = value ? 1 : 0;
        }
    }

    public static Vector2Int Resolution
    {
        get
        {
            return new Vector2Int(
                PlayerPrefs.GetInt(ResWidthKey, Screen.width),
                PlayerPrefs.GetInt(ResHeightKey, Screen.height));
        }
        set
        {
            PlayerPrefs.SetInt(ResWidthKey, value.x);
            PlayerPrefs.SetInt(ResHeightKey, value.y);
            Screen.SetResolution(value.x, value.y, Screen.fullScreenMode);
        }
    }

    public static void Save()
    {
        PlayerPrefs.Save();
    }

    static FullScreenMode ToMode(bool fullscreen)
    {
        return fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
    }
}
