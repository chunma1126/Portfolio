using Cysharp.Threading.Tasks;
using UnityEngine.UI;
using UnityEngine;
using DG.Tweening;
using Utils;

public class BodyScanAnimator : MonoBehaviour
{
    [SerializeField] private GameObject scanEffectParent;
    [SerializeField] private Image openingScanner;
    [SerializeField] private CanvasGroup bodySilhouetteCanvasGroup;
    [SerializeField] private Image realScanner;

    private void Awake()
    {
        realScanner.gameObject.SetActive(false);
    }

    private void SetActiveCanvasGroup(bool active)
    {
        bodySilhouetteCanvasGroup.alpha = active ? 1 : 0;
        bodySilhouetteCanvasGroup.interactable = active;
        bodySilhouetteCanvasGroup.blocksRaycasts = active;
    }
    
    private Sequence CreateScannerSequence(RectTransform scannerTrm,Vector2 positionRange,float circlePerDuration,int circleCount)
    {
        scannerTrm.anchoredPosition = new Vector2(scannerTrm.anchoredPosition.x, positionRange.x);
        
        Sequence sequence = DOTween.Sequence();
        sequence.SetLink(gameObject);
        float duration = circlePerDuration * 0.5f;
        for (int i = 0; i < circleCount; i++)
        {
            sequence.Append(scannerTrm.DOAnchorPosY(positionRange.y, duration));
            sequence.Append(scannerTrm.DOAnchorPosY(positionRange.x, duration));
        }

        return sequence;
    }
    
    //TODO : 나중에 진짜 필요없어지면 삭제.
    //TODO : 지금은 일단 필요 없는지는 확실하지는 않아서 주석처리만 함.
    public UniTask PlayOpenAnimation(Vector2 positionRange,float circlePerDuration,int circleCount,float fadeDuration)
    {
        /*scanEffectParent.SetActive(true);
        openingScanner.gameObject.SetActive(true);
        SetActiveCanvasGroup(false);
                        
        Sequence sequence = DOTween.Sequence();
        sequence.SetLink(gameObject);
        sequence.Join(CreateScannerSequence(openingScanner.rectTransform,positionRange,circlePerDuration,circleCount));
        sequence.Append(bodySilhouetteCanvasGroup.DOFade(1, fadeDuration));
        sequence.Join(openingScanner.DOFade(0, fadeDuration));
        sequence.OnComplete(() =>
        {
            scanEffectParent.SetActive(false);
            openingScanner.gameObject.SetActive(false);
            SetActiveCanvasGroup(true);
        });
                    
        return sequence.ToUniTask(cancellationToken:this.GetCancellationTokenOnDestroy());*/
                
        scanEffectParent.SetActive(false);
        openingScanner.gameObject.SetActive(false);
        SetActiveCanvasGroup(true);
        
        return UniTask.WaitForEndOfFrame();
    }
    
    public UniTask PlayRealScanAnimation(Vector2 positionRange,float circlePerDuration,int circleCount,float fadeDuration)
    {
        realScanner.gameObject.SetActive(true);
        realScanner.color = realScanner.color.CreateAlpha1Color();
        
        Sequence sequence = DOTween.Sequence();
        sequence.SetLink(gameObject);
        sequence.Join(CreateScannerSequence(realScanner.rectTransform,positionRange,circlePerDuration,circleCount));
        sequence.Append(realScanner.DOFade(0, fadeDuration));
        sequence.OnComplete(() =>
        {
            realScanner.gameObject.SetActive(false);
        });
        
        return sequence.ToUniTask(cancellationToken:this.GetCancellationTokenOnDestroy());
    }
}