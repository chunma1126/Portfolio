using System;
using Cysharp.Threading.Tasks;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public struct NoticeData
{
    public Sprite noticeImage;
    public string noticeTitle;
    public string noticeDescription;
    public float hideDelay;
    
    public Action callback;
}

public class Notice : MonoBehaviour,IVisible,IPointerClickHandler
{
    private CanvasGroup canvasGroup;
    private Tween fadeTween;
    private NoticeData noticeData;
    
    [SerializeField] private Image noticeIcon;
    [SerializeField] private TextMeshProUGUI title;
    [SerializeField] private TextMeshProUGUI description;

    [SerializeField] [Range(0,0.5f)] private float fadeDuration;
    
    public bool IsShow { get; set; } = false;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    private void Start()
    {
        Show();
        HideAfterDelay().Forget();
    }

    private void OnDestroy()
    {
        noticeData.callback = null;
    }

    private async UniTaskVoid HideAfterDelay()
    {
        if (noticeData.hideDelay <= 0f)
            return;
        
        await UniTask.WaitForSeconds(noticeData.hideDelay, cancellationToken: destroyCancellationToken);
        Hide();
    }

    public void Init(NoticeData data)
    {
        noticeData = data;
        
        noticeIcon.sprite = noticeData.noticeImage;
        title.SetText(noticeData.noticeTitle);
        description.SetText(noticeData.noticeDescription);
    }

    public void Show()
    {
        IsShow = true;
        fadeTween?.Kill();
        canvasGroup.alpha = 0;
        fadeTween = canvasGroup.DOFade(1, fadeDuration).SetLink(gameObject);
    }

    public void Hide()
    {
        IsShow = false;
        fadeTween?.Kill();
        fadeTween = canvasGroup.DOFade(0, fadeDuration).SetLink(gameObject).OnComplete(()=>
        {
            Destroy(gameObject);
        });
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        noticeData.callback?.Invoke();
        Hide();
    }
}