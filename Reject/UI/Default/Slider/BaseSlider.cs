using System;
using UnityEngine;
using UnityEngine.UI;

public class BaseSlider : MonoBehaviour
{
    protected SliderBox[] soundSliderBoxes;
    protected Slider slider;
    protected int step;

    protected virtual void Awake()
    {
        slider = GetComponentInChildren<Slider>();
        soundSliderBoxes = GetComponentsInChildren<SliderBox>();

        InitSlider();

        slider.onValueChanged.AddListener(OnChangeValue);
    }

    private void OnDestroy()
    {
        slider.onValueChanged.RemoveListener(OnChangeValue);
    }
    
    protected virtual void InitSlider()
    {
        slider.minValue = 0;
        slider.maxValue = soundSliderBoxes.Length;
        slider.wholeNumbers = true;
    }

    protected virtual int GetStep(float value)
    {
        return Mathf.RoundToInt(value);
    }
    
    
    protected virtual void OnChangeValue(float value)
    {
        step = GetStep(value);
        
        for (int i = 0; i < soundSliderBoxes.Length; i++)
            soundSliderBoxes[i].SetActive(i < step);
    }
}