using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine;
using System;
using Utils;

public class PlayerSelectBoxHover : ButtonHoverStyleSwitcher,IVisible
{
    [SerializeField] private Image arrow;
    
    public event Action<PlayerSelectBoxHover> OnShow;

    public bool IsShow { get; private set; } = false;

    protected override void Awake()
    {
        base.Awake();
        arrow.color = arrow.color.CreateAlpha0Color();
    }
        
    private void OnEnable()
    {
        Hide();
    }
    
    public override void OnPointerEnter(PointerEventData eventData)
    {
        if (IsShow)
            return;

        base.OnPointerEnter(eventData);
        
        IsShow = true;
        textTween.Join(arrow.DOFade(1, hoverDuration));
        OnShow?.Invoke(this);
    }
    
    public override void OnPointerExit(PointerEventData eventData)
    {
        base.OnPointerExit(eventData);
        
        IsShow = false;
        textTween.Join(arrow.DOFade(0, hoverDuration));
    }
    
    public void Show()
    {
        OnPointerEnter(null);
    }
    
    public void Hide()
    {
        OnPointerExit(null);
    }
}