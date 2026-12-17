using System.Collections.Generic;
using UnityEngine;

public static class SettingInitializer
{
    public const int UNLIMITED_FRAME = -1;

    public static readonly int[] FRAME_VALUES = { 30, 60, 120, 144, UNLIMITED_FRAME };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void ApplySavedSettings()
    {
        ApplyScreenMode();
        ApplyResolution();
        ApplyFrame();
        ApplyVSync();
    }

    private static void ApplyScreenMode()
    {
        if (PlayerPrefs.HasKey(SettingDataKey.SCREEN_MODE_KEY) == false)
            return;

        UnityEngine.Screen.fullScreenMode = IndexToScreenMode(PlayerPrefs.GetInt(SettingDataKey.SCREEN_MODE_KEY));
    }

    private static void ApplyResolution()
    {
        if (PlayerPrefs.HasKey(SettingDataKey.RESOLUTION_KEY) == false)
            return;

        int index = PlayerPrefs.GetInt(SettingDataKey.RESOLUTION_KEY);
        List<Resolution> resolutions = GetUniqueResolutions();

        bool isInvalidIndex = index < 0 || index >= resolutions.Count;
        if (isInvalidIndex)
            return;

        Resolution resolution = resolutions[index];
        UnityEngine.Screen.SetResolution(resolution.width, resolution.height, UnityEngine.Screen.fullScreenMode);
    }

    private static void ApplyFrame()
    {
        if (PlayerPrefs.HasKey(SettingDataKey.FRAME_KEY) == false)
            return;

        int index = PlayerPrefs.GetInt(SettingDataKey.FRAME_KEY);

        bool isInvalidIndex = index < 0 || index >= FRAME_VALUES.Length;
        if (isInvalidIndex)
            return;

        Application.targetFrameRate = FRAME_VALUES[index];
    }

    private static void ApplyVSync()
    {
        if (PlayerPrefs.HasKey(SettingDataKey.VSYNC_KEY) == false)
            return;

        QualitySettings.vSyncCount = PlayerPrefs.GetInt(SettingDataKey.VSYNC_KEY) == 1 ? 1 : 0;
    }

    public static List<Resolution> GetUniqueResolutions()
    {
        var resolutions = new List<Resolution>();
        var addedOptions = new HashSet<string>();

        foreach (Resolution resolution in UnityEngine.Screen.resolutions)
        {
            string option = $"{resolution.width} x {resolution.height}";
            if (addedOptions.Add(option) == false)
                continue;

            resolutions.Add(resolution);
        }

        return resolutions;
    }

    public static FullScreenMode IndexToScreenMode(int index)
    {
        return index switch
        {
            0 => FullScreenMode.ExclusiveFullScreen,
            1 => FullScreenMode.FullScreenWindow,
            _ => FullScreenMode.Windowed,
        };
    }
}
