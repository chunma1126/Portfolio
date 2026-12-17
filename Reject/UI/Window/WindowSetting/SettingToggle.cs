using UnityEngine.UI;
using UnityEngine;
using System;

public class SettingToggle : ButtonBase,IVisible
{
    private Image image;
        
    [SerializeField] private Sprite onSprite;
    [SerializeField] private Sprite offSprite;
    [SerializeField] private bool isShow;
    public bool IsShow => isShow; 
    
    public Action<bool> OnValueChanged;
    
    protected override void Awake()
    {
        base.Awake();
        image = GetComponent<Image>();
        image.sprite = isShow ? onSprite : offSprite;
        
        OnValueChanged += HandleChangeValue;
    }

    private void OnValidate()
    {
        if(image == null)
            image = GetComponent<Image>();
        if(onSprite != null && offSprite != null)
            image.sprite = isShow ? onSprite : offSprite;
    }

    protected override void OnDestroy()
    {
        OnValueChanged -= HandleChangeValue;
        base.OnDestroy();
    }
    
    private void HandleChangeValue(bool active)
    {
        if(active)
            Show();
        else
            Hide();
    }

    public override void OnClick()
    {
        isShow = !isShow;
        OnValueChanged?.Invoke(isShow);
    }

    public void Show()
    {
        image.sprite = onSprite;
    }

    public void Hide()
    {
        image.sprite = offSprite;
    }

    public void SetValue(bool value)
    {
        isShow = value;

        if (image == null)
            image = GetComponent<Image>();
        image.sprite = isShow ? onSprite : offSprite;
    }
}