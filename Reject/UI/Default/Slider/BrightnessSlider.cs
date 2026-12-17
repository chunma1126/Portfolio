using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;
using UnityEngine;

public class BrightnessSlider : BaseSlider
{
    private ColorAdjustments colorAdjustments;

    [SerializeField] private VolumeProfile profile;

    protected override void Awake()
    {
        base.Awake();
        profile.TryGet(out colorAdjustments);
    }

    private void Start()
    {
        OnChangeValue(slider.value);
    }

    protected override void InitSlider()
    {
        slider.minValue = -1;
        slider.maxValue = 1; 
        slider.wholeNumbers = false;
    }
    
    protected override int GetStep(float value)
    {
        return Mathf.RoundToInt(Mathf.InverseLerp(slider.minValue, slider.maxValue, value) * soundSliderBoxes.Length);
    }
    
    protected override void OnChangeValue(float value)
    {
        base.OnChangeValue(value);
        colorAdjustments.postExposure.value = value;
    }
}