using System.Collections.Generic;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization;
using UnityEngine.UI;
using UnityEngine;
using VContainer;
using TMPro;

public class WindowSetting : WindowBase
{
    private const string SCREEN_MODE_EXCLUSIVE_KEY = "Setting_ScreenMode_Exclusive";
    private const string SCREEN_MODE_BORDERLESS_KEY = "Setting_ScreenMode_Borderless";
    private const string SCREEN_MODE_WINDOWED_KEY = "Setting_ScreenMode_Windowed";
    private const string FRAME_UNLIMITED_KEY = "Setting_Frame_Unlimited";

    private List<Resolution> resolutions;
    
    [Header("General")]
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;
    [Header("Graphic")]
    [SerializeField] private TMP_Dropdown screenModeDropdown;
    [SerializeField] private TMP_Dropdown frameDropdown;
    [SerializeField] private SettingToggle vsyncToggle;
    [SerializeField] private SettingToggle greenFilterToggle;
    [SerializeField] private SettingToggle noiseToggle;
    [SerializeField] private Slider brightnessSlider;

    [Space]
    [Inject] private CRTMonitorMaterialController crtMonitorMaterialController;
        
    protected override void Awake()
    {
        base.Awake();
        resolutionDropdown.onValueChanged.AddListener(HandleChangeResolution);
        screenModeDropdown.onValueChanged.AddListener(HandleChangeScreenMode);
        frameDropdown.onValueChanged.AddListener(HandleChangeMaxFrame);
        vsyncToggle.OnValueChanged += HandleChangeVSync;
        greenFilterToggle.OnValueChanged += HandleChangeGreenFilter;
        noiseToggle.OnValueChanged += HandleChangeScreenMonitorDistortion;
        LocalizationSettings.SelectedLocaleChanged += HandleLocaleChanged;
        InitResolutionDropdown();
        InitScreenModeDropdown();
        InitFrameDropdown();
        vsyncToggle.SetValue(QualitySettings.vSyncCount > 0);
    }
    
    private void OnDestroy()
    {
        resolutionDropdown.onValueChanged.RemoveListener(HandleChangeResolution);
        screenModeDropdown.onValueChanged.RemoveListener(HandleChangeScreenMode);
        frameDropdown.onValueChanged.RemoveListener(HandleChangeMaxFrame);
        vsyncToggle.OnValueChanged -= HandleChangeVSync;
        greenFilterToggle.OnValueChanged -= HandleChangeGreenFilter;
        noiseToggle.OnValueChanged -= HandleChangeScreenMonitorDistortion;
        LocalizationSettings.SelectedLocaleChanged -= HandleLocaleChanged;
    }

    private void HandleLocaleChanged(Locale locale)
    {
        InitScreenModeDropdown();
        InitFrameDropdown();
    }

    private void OnApplicationQuit()
    {
        SaveSettings();
    }
    
    private void InitResolutionDropdown()
    {
        resolutions = SettingInitializer.GetUniqueResolutions();
        List<string> options = new List<string>();

        foreach (Resolution resolution in resolutions)
            options.Add($"{resolution.width} x {resolution.height}");

        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(options);
        resolutionDropdown.SetValueWithoutNotify(GetCurrentResolutionIndex());
        resolutionDropdown.RefreshShownValue();
    }

    private int GetCurrentResolutionIndex()
    {
        for (int i = 0; i < resolutions.Count; i++)
        {
            bool isCurrent = resolutions[i].width == UnityEngine.Screen.width
                             && resolutions[i].height == UnityEngine.Screen.height;
            if (isCurrent)
                return i;
        }

        return resolutions.Count - 1;
    }

    private void InitScreenModeDropdown()
    {
        screenModeDropdown.ClearOptions();
        List<string> options = new List<string>
        {
            GetLocalizedText(SCREEN_MODE_EXCLUSIVE_KEY),
            GetLocalizedText(SCREEN_MODE_BORDERLESS_KEY),
            GetLocalizedText(SCREEN_MODE_WINDOWED_KEY)
        };
        screenModeDropdown.AddOptions(options);
        screenModeDropdown.SetValueWithoutNotify(GetCurrentScreenModeIndex());
        screenModeDropdown.RefreshShownValue();
    }

    private int GetCurrentScreenModeIndex()
    {
        return UnityEngine.Screen.fullScreenMode switch
        {
            FullScreenMode.ExclusiveFullScreen => 0,
            FullScreenMode.FullScreenWindow => 1,
            _ => 2,
        };
    }

    private void InitFrameDropdown()
    {
        frameDropdown.ClearOptions();
        List<string> options = new List<string>();
        string unlimitedText = GetLocalizedText(FRAME_UNLIMITED_KEY);

        foreach (int frame in SettingInitializer.FRAME_VALUES)
        {
            string option = frame == SettingInitializer.UNLIMITED_FRAME ? unlimitedText : frame.ToString();
            options.Add(option);
        }

        frameDropdown.AddOptions(options);
        frameDropdown.SetValueWithoutNotify(GetCurrentFrameIndex());
        frameDropdown.RefreshShownValue();
    }

    private int GetCurrentFrameIndex()
    {
        int index = System.Array.IndexOf(SettingInitializer.FRAME_VALUES, Application.targetFrameRate);
        if (index < 0)
            return SettingInitializer.FRAME_VALUES.Length - 1;

        return index;
    }

    private string GetLocalizedText(string key)
    {
        return LocalizationSettings.StringDatabase.GetLocalizedString(Local.UI_DEFAULT_TABLE, key);
    }

    private void HandleChangeScreenMonitorDistortion(bool obj)
    {
        crtMonitorMaterialController.SetDistortionActive(obj);
    }
    
    private void HandleChangeGreenFilter(bool obj)
    {
        crtMonitorMaterialController.SetGreenFilter(obj);
    }
    
    private void HandleChangeResolution(int index)
    {
        Resolution resolution = resolutions[index];
        UnityEngine.Screen.SetResolution(resolution.width, resolution.height, UnityEngine.Screen.fullScreenMode);
    }

    private void HandleChangeScreenMode(int index)
    {
        UnityEngine.Screen.fullScreenMode = SettingInitializer.IndexToScreenMode(index);
    }

    private void HandleChangeMaxFrame(int index)
    {
        Application.targetFrameRate = SettingInitializer.FRAME_VALUES[index];
    }

    private void HandleChangeVSync(bool isOn)
    {
        QualitySettings.vSyncCount = isOn ? 1 : 0;
    }
        
    private void LoadDropdown(TMP_Dropdown dropdown, string key)
    {
        if (PlayerPrefs.HasKey(key) == false)
            return;

        dropdown.SetValueWithoutNotify(PlayerPrefs.GetInt(key));
        dropdown.RefreshShownValue();
    }

    private void LoadSlider(Slider slider, string key)
    {
        if (PlayerPrefs.HasKey(key) == false)
            return;

        slider.value = PlayerPrefs.GetFloat(key);
    }

    private void LoadToggle(SettingToggle toggle, string key)
    {
        if (PlayerPrefs.HasKey(key) == false)
            return;

        toggle.SetValue(PlayerPrefs.GetInt(key) == 1);
    }

    private void LoadSettings()
    {
        LoadDropdown(resolutionDropdown, SettingDataKey.RESOLUTION_KEY);
        LoadSlider(bgmSlider,SettingDataKey.BGM_VOLUME_KEY);
        LoadSlider(sfxSlider, SettingDataKey.SFX_VOLUME_KEY);

        LoadDropdown(screenModeDropdown, SettingDataKey.SCREEN_MODE_KEY);
        LoadDropdown(frameDropdown, SettingDataKey. FRAME_KEY);
        LoadToggle(vsyncToggle, SettingDataKey.VSYNC_KEY);
        LoadToggle(greenFilterToggle, SettingDataKey.GREEN_FILTER_KEY);
        LoadToggle(noiseToggle, SettingDataKey.NOISE_KEY);
        LoadSlider(brightnessSlider, SettingDataKey.BRIGHTNESS_KEY);

        ApplyLoadedSettings();
    }

    private void ApplyLoadedSettings()
    {
        HandleChangeScreenMode(screenModeDropdown.value);
        HandleChangeResolution(resolutionDropdown.value);
        HandleChangeMaxFrame(frameDropdown.value);
        HandleChangeVSync(vsyncToggle.IsShow);
        HandleChangeGreenFilter(greenFilterToggle.IsShow);
        HandleChangeScreenMonitorDistortion(noiseToggle.IsShow);
    }

    private void SaveSettings()
    {
        PlayerPrefs.SetInt(SettingDataKey.RESOLUTION_KEY, resolutionDropdown.value);
        PlayerPrefs.SetFloat(SettingDataKey.BGM_VOLUME_KEY, bgmSlider.value);
        PlayerPrefs.SetFloat(SettingDataKey.SFX_VOLUME_KEY, sfxSlider.value);

        PlayerPrefs.SetInt(SettingDataKey.SCREEN_MODE_KEY, screenModeDropdown.value);
        PlayerPrefs.SetInt(SettingDataKey.FRAME_KEY, frameDropdown.value);
        PlayerPrefs.SetInt(SettingDataKey.VSYNC_KEY, vsyncToggle.IsShow ? 1 : 0);
        PlayerPrefs.SetInt(SettingDataKey.GREEN_FILTER_KEY, greenFilterToggle.IsShow ? 1 : 0);
        PlayerPrefs.SetInt(SettingDataKey.NOISE_KEY, noiseToggle.IsShow ? 1 : 0);
        PlayerPrefs.SetFloat(SettingDataKey.BRIGHTNESS_KEY, brightnessSlider.value);
        PlayerPrefs.Save();
    }

    public override void Show()
    {
        base.Show();
        LoadSettings();
    }

    public override void Hide()
    {
        SaveSettings();
        base.Hide();
    }
}
