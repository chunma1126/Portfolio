using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class SlideButton : ButtonBase,IRectTransform,IVisible
{
    private Sequence moveSequence;
    private Sequence iconTween;
    private RectTransform rectTransform;
    
    private bool isShow = false;
    private float boxOriginX;
    private float buttonOriginX;
    private float moveAmount => microphoneBox.sizeDelta.x;
    
    [SerializeField] private RectTransform microphoneBox;
    [SerializeField] private float moveDuration;
    [SerializeField] private int direction = -1;

    [Space] 
    [SerializeField] private Image icon;
    [SerializeField] private Sprite defaultSprite;
    [SerializeField] private Sprite cancelSprite;
    
    public bool IsShow => isShow;
    public RectTransform RectTransform
    {
        get
        {
            rectTransform ??= transform as RectTransform;
            return rectTransform;
        }
    }

    protected override void Awake()
    {
        base.Awake();
        buttonOriginX = RectTransform.anchoredPosition.x;
        boxOriginX = microphoneBox.anchoredPosition.x;
    }

    private void Move(float buttonX, float boxX)
    {
        moveSequence?.Kill();
        moveSequence = DOTween.Sequence();
        moveSequence.Join(RectTransform.DOAnchorPosX(buttonX, moveDuration));
        moveSequence.Join(microphoneBox.DOAnchorPosX(boxX, moveDuration));
        moveSequence.SetLink(gameObject);
    }

    private void ChangeIcon(Sprite sprite)
    {
        iconTween?.Kill();
        iconTween = DOTween.Sequence();
        iconTween.Append(icon.rectTransform.DOLocalRotate(new Vector3(0, 90, 0), moveDuration / 2));
        iconTween.AppendCallback(() => icon.sprite = sprite);
        iconTween.Append(icon.rectTransform.DOLocalRotate(Vector3.zero, moveDuration / 2));
        iconTween.SetLink(gameObject);
    }
    
    public override void OnClick()
    {
        isShow = !isShow;
        if (isShow)
            Show();
        else
            Hide();
    }
    
    public virtual void Show()
    {
        ChangeIcon(cancelSprite);
        Move(buttonOriginX + moveAmount * direction, boxOriginX + moveAmount * direction);
    }

    public void Hide()
    {
        ChangeIcon(defaultSprite);
        Move(buttonOriginX, boxOriginX);
    }
}