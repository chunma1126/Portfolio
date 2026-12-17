using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine;
using DG.Tweening;
using TMPro;
using Utils;

[RequireComponent(typeof(SFXPlayer))]
public class WindowPhoneChoiceHoverHandler : ButtonBase,IRectTransform,IPointerEnterHandler,IPointerExitHandler
{
    private RectTransform rectTransform;
    private TextMeshProUGUI[] text;
    private float originBackgroundTransparent;
    private Sprite originBackgroundSprite;
    private bool canSelect;

    private SFXPlayer sfxPlayer;
    private CanvasGroup canvasGroup;
    private Sequence hoverSequence;
    private Sequence visualSequence;
    
    [SerializeField] private float showDuration;
    [SerializeField] private float hideDuration;
    
    [Header("Hover")]
    [SerializeField] [Range(0,2)] private float hoverDuration;
    [SerializeField] private Image background;
    [SerializeField] private Sprite hoverBackground;
    [SerializeField] private Image arrow;
    [SerializeField] private Color hoverTextColor;
    [SerializeField] private Color disabledTextColor = Color.gray;
    
    public RectTransform RectTransform
    {
        get
        {
            return rectTransform ??= transform as RectTransform;
        }
    }
    
    public Sequence Init(Vector2 position, bool canSelect = true)
    {
        this.canSelect = canSelect;
        button.interactable = canSelect;
        canvasGroup = GetComponent<CanvasGroup>();
        text = GetComponentsInChildren<TextMeshProUGUI>();
        sfxPlayer = GetComponent<SFXPlayer>();
        
        canvasGroup.alpha = 0;
        arrow.color = arrow.color.CreateAlpha0Color();
        originBackgroundTransparent = background.color.a;
        originBackgroundSprite = background.sprite;

        if (!canSelect)
        {
            foreach (var item in text)
                item.color = disabledTextColor;
        }

        visualSequence?.Kill();
        visualSequence = DOTween.Sequence();
        visualSequence.SetLink(gameObject);
        visualSequence.Append(canvasGroup.DOFade(1, showDuration));
        visualSequence.Join(RectTransform.DOAnchorPos(position,showDuration).SetEase(Ease.OutCubic));
        return visualSequence;
    }

    public void Hide(Vector2 position)
    {
        canvasGroup.alpha = 1;
        arrow.color = Color.clear;
        
        visualSequence?.Kill();
        visualSequence = DOTween.Sequence();
        visualSequence.SetLink(gameObject);
        visualSequence.Append(canvasGroup.DOFade(0, hideDuration));
        visualSequence.Join(RectTransform.DOAnchorPos(position, hideDuration).SetEase(Ease.OutCubic)).OnComplete(()=>Destroy(gameObject));
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!canSelect)
            return;

        hoverSequence?.Kill();
        hoverSequence = DOTween.Sequence();
        hoverSequence.SetLink(gameObject);
        background.sprite = hoverBackground;

        hoverSequence.Append(arrow.DOFade(1,hoverDuration));
        foreach (var item in text)
        {
            hoverSequence.Join(item.DOColor(hoverTextColor,hoverDuration));
        }
        hoverSequence.Join(background.DOFade(1,hoverDuration));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!canSelect)
            return;

        hoverSequence?.Kill();
        hoverSequence = DOTween.Sequence();
        hoverSequence.SetLink(gameObject);
        background.sprite = originBackgroundSprite;

        hoverSequence.Append(arrow.DOFade(0,hoverDuration));
        foreach (var item in text)
        {
            hoverSequence.Join(item.DOColor(Color.white,hoverDuration));
        }
        hoverSequence.Join(background.DOFade(originBackgroundTransparent,hoverDuration));
    }
    
    public override void OnClick()
    {
        sfxPlayer.Play();
    }
}