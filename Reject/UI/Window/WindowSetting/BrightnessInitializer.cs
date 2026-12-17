using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;
using UnityEngine;

public class BrightnessInitializer : MonoBehaviour
{
    private const float DEFAULT_BRIGHTNESS = 0f;

    private ColorAdjustments colorAdjustments;

    private void Awake()
    {
        GetComponent<Volume>().sharedProfile.TryGet(out colorAdjustments);
    }

    private void Start()
    {
        colorAdjustments.postExposure.value = PlayerPrefs.GetFloat(SettingDataKey.BRIGHTNESS_KEY, DEFAULT_BRIGHTNESS);
    }
}
