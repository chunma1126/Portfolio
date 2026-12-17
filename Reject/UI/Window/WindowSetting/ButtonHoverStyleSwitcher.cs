using UnityEngine.EventSystems;
using UnityEngine;
using DG.Tweening;
using TMPro;

public class ButtonHoverStyleSwitcher : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
{
    private TextMeshProUGUI text;
    private float originFontSize;
    private Color originColor;
    
    protected Sequence textTween;
    
    [SerializeField] private Color hoverColor;
    [SerializeField] private float hoverFontSize;
    [SerializeField] protected float hoverDuration;
        
    protected virtual void Awake()
    {
        text = GetComponentInChildren<TextMeshProUGUI>();
        originFontSize = text.fontSize;
        originColor = text.color;
    }
        
    public virtual void OnPointerEnter(PointerEventData eventData)
    {
        textTween?.Kill();
        textTween = DOTween.Sequence();
        textTween.SetLink(gameObject);
        textTween.Append(DOVirtual.Float(originFontSize, hoverFontSize, hoverDuration, x =>
        {
            text.fontSize = x;
        }));
        textTween.Join(text.DOColor(hoverColor, hoverDuration));
    }
    
    public virtual void OnPointerExit(PointerEventData eventData)
    {
        textTween?.Kill();
        textTween = DOTween.Sequence();
        textTween.SetLink(gameObject);
        textTween.Append(DOVirtual.Float(hoverFontSize,originFontSize, hoverDuration, x =>
        {
            text.fontSize = x;
        }));
        textTween.Join(text.DOColor(originColor, hoverDuration));
    }
}