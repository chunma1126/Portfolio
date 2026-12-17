using UnityEngine;
using DG.Tweening;
using System;

[RequireComponent(typeof(DragHandler))]
[RequireComponent(typeof(CanvasGroup))]
public class WindowMonitorBase : MonoBehaviour, IMonitorWindow
{
    private bool isShow;
    
    private Tween tween;
    private DragHandler dragHandler;
    private RectTransform rectTransform;
    private Vector2 basePosition;
    private CanvasGroup canvasGroup;
    private MonitorWindowTitleBar titleBar;
    
    [SerializeField] [Range(0, 1)] protected float showDuration;
    [SerializeField] [Range(0, 1)] protected float hideDuration;

    [SerializeField] protected string windowTitleName;
    [SerializeField] protected Color windowTitleColor = Color.gray;

    [SerializeField] private SFXPlayer toggleSound;
    [SerializeField] private SFXPlayer minimizeSound;

    public RectTransform RectTransform
    {
        get
        {
            rectTransform ??= transform as RectTransform;
            return rectTransform;
        }
    }
    public bool IsShow => isShow;
    public bool IsMinimized { get; private set; }
    public string WindowName => windowTitleName;
    public virtual bool CanClose => true;
    public virtual float HideDuration => hideDuration;
    public virtual float ShowDuration => showDuration;
    public event Action<bool> OnMinimizedChanged;
    public event Action OnFocused;
        
    protected virtual void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        dragHandler = GetComponent<DragHandler>();
        titleBar = GetComponentInChildren<MonitorWindowTitleBar>();
    }
    
    private void OnValidate()
    {
        if (titleBar == null)
        {
            if (TryGetComponent(out titleBar))
            {
                titleBar.Init(windowTitleName,windowTitleColor);
            }
        }
    }
    
    protected virtual void OnDestroy()
    {
        if (tween != null)
        {
            tween.Kill();
            tween = null;
        }
    }
    
    private void SetMinimized(bool minimized)
    {
        IsMinimized = minimized;
        OnMinimizedChanged?.Invoke(minimized);
        minimizeSound.Play();
        
        bool isAnimating = tween != null && tween.IsActive();
        tween?.Kill();
        if (!isAnimating)
        {
            basePosition = RectTransform.anchoredPosition;
        }
        RectTransform.anchoredPosition = basePosition;

        if (minimized)
        {
            tween = BuildHideSequence().OnComplete(() =>
            {
                RectTransform.anchoredPosition = basePosition;
                gameObject.SetActive(false);
            });
        }
        else
        {
            gameObject.SetActive(true);
            canvasGroup.alpha = 0f;
            tween = BuildShowSequence();
        }
    }
            
    protected virtual Sequence BuildShowSequence()
    {
        Sequence sequence = DOTween.Sequence().SetLink(gameObject);
        sequence.Append(canvasGroup.DOFade(1f, showDuration));
        return sequence;
    }
        
    protected virtual Sequence BuildHideSequence()
    {
        Sequence sequence = DOTween.Sequence().SetLink(gameObject);
        sequence.Append(canvasGroup.DOFade(0f, hideDuration));
        return sequence;
    }
    
    public virtual void Init(RectTransform parent,MonitorWindowShortcutButton shortcutButton)
    {
        dragHandler.Init(parent);
        
        //메서드 그룹(shortcutButton.Hide)으로 넘기면 UnityEvent가 Target 파괴 여부를 검사해서 호출을 건너뛴다.
        //람다로 감싸면 Target이 클로저 객체가 되어 shortcutButton이 파괴돼도 Hide가 실행된다.
        if (shortcutButton != null)
        {
            titleBar.Init(() => shortcutButton.Hide(this),()=> Minimize());
            shortcutButton.Init(this);
        }
        else
        {
            if(titleBar != null)
                titleBar.Init(null,()=> Minimize());
        }
    }
    
    public void Focus()
    {
        transform.SetAsLastSibling();
        OnFocused?.Invoke();
    }

    public void Minimize()
    {
        SetMinimized(true);
    }

    public void Restore()
    {
        SetMinimized(false);
    }
    
    public virtual void Show()
    {
        if (isShow)
            return;
        isShow = true;
        toggleSound.Play();
        tween?.Kill();
        canvasGroup.alpha = 0f;
        basePosition = RectTransform.anchoredPosition;
        tween = BuildShowSequence();
    }
    
    public virtual void Hide()
    {
        if (!isShow)
            return;
        isShow = false;
        toggleSound.Play();
        tween?.Kill();
        tween = BuildHideSequence();
        tween.OnComplete(() =>
        {
            Destroy(gameObject);
        });
    }
    
    public void SetPosition(Vector2 newPosition)
    {
        RectTransform.anchoredPosition = newPosition;
    }
}