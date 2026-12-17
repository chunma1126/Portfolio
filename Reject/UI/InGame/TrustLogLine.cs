using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Components;

public class TrustLogLine : MonoBehaviour, IVisible
{
    private RectTransform contentRectTransform;
    private Sequence sequence;
    private Vector2 originPosition;

    [SerializeField] private CanvasGroup content;
    [SerializeField] private LocalizeStringEvent logText;
    [SerializeField] private TextMeshProUGUI text;
    
    [Space]
    [SerializeField] [Range(0, 3)] private float showDuration;
    [SerializeField] [Range(0, 5)] private float hideDelay;
    [SerializeField] [Range(0, 3)] private float hideDuration;
    [SerializeField] private float positionYOffset;

    [Header("Color")] 
    [SerializeField] private Color positiveColor;
    [SerializeField] private Color negativeColor;
    
    public bool IsShow { get; set; } = false;

    private void Awake()
    {
        contentRectTransform = content.transform as RectTransform;
        originPosition = contentRectTransform.anchoredPosition;
    }

    public void Init(TrustEvent evt)
    {
        logText.StringReference.SetReference(Local.UI_DEFAULT_TABLE, evt.type.ToString());
        text.color = evt.isPositive ? positiveColor : negativeColor;
        Show();
    }
    
    public void Show()
    {
        IsShow = true;
        content.alpha = 0;
        contentRectTransform.anchoredPosition = originPosition - new Vector2(0, positionYOffset);

        sequence = DOTween.Sequence().SetLink(gameObject);
        sequence.Append(content.DOFade(1, showDuration));
        sequence.Join(contentRectTransform.DOAnchorPosY(originPosition.y, showDuration));
        sequence.AppendInterval(hideDelay);
        sequence.AppendCallback(Hide);
    }

    public void Hide()
    {
        if (!IsShow)
            return;

        IsShow = false;
        sequence?.Kill();

        sequence = DOTween.Sequence().SetLink(gameObject);
        sequence.Append(content.DOFade(0, hideDuration));
        sequence.Join(contentRectTransform.DOAnchorPosY(positionYOffset, hideDuration).SetRelative());
        sequence.OnComplete(() => Destroy(gameObject));
    }
}