using UnityEngine.Audio;
using UnityEngine;
using Utils;
using TMPro;

public class SoundSlider : BaseSlider
{
    private enum SliderType
    {
        BGM, SFX
    }

    public const int MAX_STEP = 10;

    private string volumeName;
    
    [SerializeField] private SliderType sliderType;
    [SerializeField] private AudioMixerGroup mixerGroup;
    [SerializeField] private TextMeshProUGUI text;
    
    protected override void Awake()
    {
        base.Awake();
        volumeName = $"{sliderType}_Volume";
    }

    private void Start()
    {
        OnChangeValue(slider.value);
    }
    
    private void OnValidate()
    {
        gameObject.name = $"{sliderType}Slider";
        text.SetText(EnumUtil<SliderType>.ToString(sliderType));

        volumeName = $"{sliderType}_Volume";
    }

    protected override void OnChangeValue(float value)
    {
        base.OnChangeValue(value);

        mixerGroup.audioMixer.SetFloat(volumeName, StepToDecibel(step, soundSliderBoxes.Length));
    }

    public static int StepToDecibel(float step, int maxStep)
    {
        float volume = step / maxStep;
        return Mathf.RoundToInt(Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f);
    }
}