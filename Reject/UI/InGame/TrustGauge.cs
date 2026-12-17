using System;
using DG.Tweening;
using MessagePipe;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class TrustGauge : MonoBehaviour
{
    private IDisposable trustSubscription;
    private Sequence faceSequence;
    private RectTransform faceRectTransform;
    private Vector2 faceOriginPosition;

    [Inject] private ToDayScoreCounter toDayScoreCounter;
    [Inject] private TitlePhase titlePhase;

    [SerializeField] private RectTransform ruler;
    [SerializeField] private RectTransform pointer;
    [SerializeField] [Range(0, 3)] private float pointerMoveDuration;

    [Header("Face")]
    [SerializeField] private CanvasGroup faceGroup;
    [SerializeField] private Image faceImage;
    [SerializeField] private Sprite positiveSprite;
    [SerializeField] private Sprite negativeSprite;
    [SerializeField] [Range(0, 3)] private float faceShowDuration;
    [SerializeField] [Range(0, 5)] private float faceHideDelay;
    [SerializeField] [Range(0, 3)] private float faceHideDuration;
    [SerializeField] private float facePositionYOffset;

    [Inject]
    private void Configure(ISubscriber<TrustEvent> subscriber)
    {
        trustSubscription = subscriber.Subscribe(HandleTrust);
    }

    private void Awake()
    {
        faceRectTransform = faceGroup.transform as RectTransform;
        faceOriginPosition = faceRectTransform.anchoredPosition;
        titlePhase.OnStateChanged += HandleTitleStateChanged;
    }

    private void Start()
    {
        faceGroup.alpha = 0;
        pointer.anchoredPosition = new Vector2(GetPointerX(), pointer.anchoredPosition.y);
    }

    private void OnDestroy()
    {
        trustSubscription?.Dispose();
        titlePhase.OnStateChanged -= HandleTitleStateChanged;
    }

    private void HandleTitleStateChanged(bool isTitle)
    {
        gameObject.SetActive(!isTitle);
    }

    private void HandleTrust(TrustEvent trustEvent)
    {
        pointer.DOKill();
        pointer.DOAnchorPosX(GetPointerX(), pointerMoveDuration).SetLink(gameObject);
        ShowFace(trustEvent.isPositive);
    }

    private float GetPointerX()
    {
        float ratio = Mathf.Clamp01((float)toDayScoreCounter.TrustScore / ToDayScoreCounter.MAX_TRUST_SCORE);
        return ruler.rect.width * ratio;
    }

    private void ShowFace(bool isPositive)
    {
        faceImage.sprite = isPositive ? positiveSprite : negativeSprite;

        float hidePositionY = faceOriginPosition.y + facePositionYOffset;

        faceSequence?.Kill();
        faceGroup.alpha = 0;
        faceRectTransform.anchoredPosition = new Vector2(faceOriginPosition.x, hidePositionY);

        faceSequence = DOTween.Sequence().SetLink(gameObject);
        faceSequence.Append(faceGroup.DOFade(1, faceShowDuration));
        faceSequence.Join(faceRectTransform.DOAnchorPosY(faceOriginPosition.y, faceShowDuration));
        faceSequence.AppendInterval(faceHideDelay);
        faceSequence.Append(faceGroup.DOFade(0, faceHideDuration));
        faceSequence.Join(faceRectTransform.DOAnchorPosY(hidePositionY, faceHideDuration));
    }
}
