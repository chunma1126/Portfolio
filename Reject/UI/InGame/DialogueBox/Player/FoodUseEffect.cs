using DG.Tweening;
using UnityEngine;

public class FoodUseEffect : MonoBehaviour
{
    private float showPositionY;
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Sequence effectSequence;

    [SerializeField] private float moveDistance = 10f;
    [SerializeField] [Range(0,2)] private float showDelay = 0.3f;
    [SerializeField] [Range(0,2)] private float showDuration = 0.15f;
    [SerializeField] [Range(0,2)] private float holdDuration = 1.1f;
    [SerializeField] [Range(0,2)] private float hideDuration = 0.3f;

    private void Awake()
    {
        rectTransform = transform as RectTransform;
        canvasGroup = GetComponent<CanvasGroup>();
        showPositionY = rectTransform.anchoredPosition.y;
        canvasGroup.alpha = 0;
    }

    public void Play()
    {
        float hidePositionY = showPositionY - moveDistance;

        effectSequence?.Kill();
        canvasGroup.alpha = 0;
        rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, hidePositionY);

        effectSequence = DOTween.Sequence();
        effectSequence.AppendInterval(showDelay);
        effectSequence.Append(canvasGroup.DOFade(1, showDuration));
        effectSequence.Join(rectTransform.DOAnchorPosY(showPositionY, showDuration));
        effectSequence.AppendInterval(holdDuration);
        effectSequence.Append(canvasGroup.DOFade(0, hideDuration));
        effectSequence.Join(rectTransform.DOAnchorPosY(hidePositionY, hideDuration));
        effectSequence.SetLink(gameObject);
    }
}
