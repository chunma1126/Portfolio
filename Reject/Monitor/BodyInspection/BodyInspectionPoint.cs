using UnityEngine.UI;
using MessagePipe;
using UnityEngine;
using DG.Tweening;
using VContainer;
using System;
using Utils;

public class BodyInspectionPoint : MonitorButton,IRectTransform,IVisible
{
    private bool isScannerMove;
    
    private IDisposable disposable;
    
    private Sequence findEffectTween;
    private RectTransform scanner;
    private RectTransform rectTransform;
    private BodyInspectionTooltip tooltip;
    private NpcBodyInspectionItemSlot slot;
    
    protected override bool CanClick => canClick;
    private bool IsSubmitted => slot.item != null && itemInspectionList.Contains(slot.item);

    [Inject] private IPublisher<NpcBodyInspectionItemSlot> itemPublisher;
    [Inject] private ItemInspectionList itemInspectionList;
    
    [SerializeField] private NPCItemPosition position;
    [Header("FindEffect info")]
    [SerializeField] [Range(0,1)] private float findEffectScaleUpDuration;
    [SerializeField] [Range(0,1)] private float findEffectFadeOutDuration;
    [SerializeField] private float findEffectScale;
    [SerializeField] private float findEffectPointScale;
    [SerializeField] private Sprite findEffectSprite;
    
    [Header("Tooltip")] 
    [SerializeField] private BodyInspectionTooltip tooltipPrefab;
    [SerializeField] private Vector2 tooltipOffset;
    
    [Space]
    [SerializeField] private Image selectImage;
    [SerializeField] private SFXPlayer revealSound;

    public NPCItemPosition Position => position;
    public RectTransform RectTransform => rectTransform ??= transform as RectTransform;
    public bool IsShow { get; private set; }
    public event Action OnOtherPointHideEvent;
    
    [Inject]
    private void Configure(ISubscriber<NpcBodyInspectionItemSlot> subscriber)
    {
        disposable = subscriber.Subscribe(HandleNpcItemSlot);
    }
        
    private void Awake()
    {
        image = GetComponent<Image>();
    }

    protected override void OnDestroy()
    {
        disposable?.Dispose();
        OnOtherPointHideEvent = null;
        base.OnDestroy();
    }

    private void Update()
    {
        if (isScannerMove && IsVisible())
        {
            image.maskable = true;
            
            CreateEffect();
            CreateTooltip();
        }
    }

    private void HandleNpcItemSlot(NpcBodyInspectionItemSlot itemSlot)
    {
        if (itemSlot.position == position)
            Show();
    }
        
    private void CreateTooltip()
    {
        if (tooltip != null)
            return;
        
        tooltip = Instantiate(tooltipPrefab, RectTransform.parent, false);
        RectTransform tooltipRect = tooltip.transform as RectTransform;
        tooltipRect.pivot = new Vector2(tooltipOffset.x < 0 ? 1 : 0,tooltipRect.pivot.y);
        Vector2 edge = new Vector2(tooltipOffset.x < 0 ? RectTransform.rect.xMin : RectTransform.rect.xMax, RectTransform.rect.center.y);
        tooltipRect.localPosition = RectTransform.localPosition + (Vector3)(edge + tooltipOffset);
        tooltip.SetText(position);
        RefreshTooltipState();
    }

    private void CreateEffect()
    {
        if (findEffectTween != null)
            return;

        revealSound.Play();

        GameObject effect = new GameObject("FindEffect");
        Image effectImage = effect.AddComponent<Image>();
        effectImage.sprite = findEffectSprite;
        effectImage.raycastTarget = false;

        RectTransform effectRect = effectImage.rectTransform;
        effectRect.SetParent(RectTransform.parent, false);
        effectRect.SetSiblingIndex(RectTransform.GetSiblingIndex());
        effectRect.position = RectTransform.position;
        effectRect.sizeDelta = RectTransform.rect.size;

        findEffectTween = DOTween.Sequence();
        findEffectTween.SetLink(gameObject);
        findEffectTween.Append(effectRect.DOScale(findEffectScale, findEffectScaleUpDuration).SetEase(Ease.OutQuad));
        findEffectTween.Join(effectImage.DOFade(0, findEffectFadeOutDuration).SetEase(Ease.Linear));
        findEffectTween.Join(RectTransform.DOScale(findEffectPointScale, findEffectScaleUpDuration * 0.5f).SetEase(Ease.OutSine).SetLoops(2, LoopType.Yoyo));
        findEffectTween.OnComplete(() => Destroy(effect));
    }
    
    private bool IsVisible()
    {
        Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(scanner, transform);
        return scanner.rect.Overlaps(new Rect(bounds.min, bounds.size));
    }
    
    protected override void OnClick()
    {
        if (slot.item == null || tooltip == null)
            return;
        
        itemPublisher.Publish(slot);
        tooltip.SetText(slot.item);
        
        Show();
    }
    
    public void Show()
    {
        OnOtherPointHideEvent.Invoke();
        
        IsShow = true;
        selectImage.color = selectImage.color.CreateAlpha1Color();
        RefreshTooltipState();
    }

    public void Hide()
    {
        IsShow = false;
        selectImage.color = selectImage.color.CreateAlpha0Color();
        RefreshTooltipState();
    }

    public void RefreshTooltipState()
    {
        if (tooltip == null)
            return;

        tooltip.SetState(IsShow, IsSubmitted);
    }
    
    public void SetData(NpcBodyInspectionItemSlot slot)
    {
        this.slot = slot;
    }
    
    public void SetScanner(RectTransform scanner)
    {
        this.scanner = scanner;
    }
    
    public void SetScannerMove(bool isScannerMove)
    {
        this.isScannerMove = isScannerMove;
    }
}