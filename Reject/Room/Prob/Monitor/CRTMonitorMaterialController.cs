using UnityEngine;

public class CRTMonitorMaterialController : ScreenMaterialController
{
    private static readonly int MAIN_COLOR_ID = Shader.PropertyToID("_MainColor");
    private static readonly int DISTORTION_ACTIVE_ID = Shader.PropertyToID("_DistortionActive");

    [SerializeField] [ColorUsage(true,true)] private Color greenFilterColor;
    [SerializeField] [ColorUsage(true,true)] private Color whiteColor;

    private void Start()
    {
        ApplySavedSettings();
    }

    private void ApplySavedSettings()
    {
        if (PlayerPrefs.HasKey(SettingDataKey.GREEN_FILTER_KEY))
            SetGreenFilter(PlayerPrefs.GetInt(SettingDataKey.GREEN_FILTER_KEY) == 1);

        if (PlayerPrefs.HasKey(SettingDataKey.NOISE_KEY))
            SetDistortionActive(PlayerPrefs.GetInt(SettingDataKey.NOISE_KEY) == 1);
    }

    public Color GetColor()
    {
        return screenMaterial.GetColor(MAIN_COLOR_ID);
    }

    public void SetColor(Color color)
    {
        screenMaterial.SetColor(MAIN_COLOR_ID, color);
    }

    public void SetDistortionActive(bool active)
    {
        screenMaterial.SetInt(DISTORTION_ACTIVE_ID, active ? 1 : 0);
    }

    public void SetGreenFilter(bool isOn)
    {
        SetColor(isOn ? greenFilterColor : whiteColor);
    }
}
