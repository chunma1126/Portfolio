using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine;
using Utils;

public class OutlineButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Tweener fadeTween;

    [SerializeField] private Image outlineImage;
    [SerializeField] [Range(0,1)] private float outlineTargetValue = 1;
    [SerializeField] private float outlineDuration = 0.2f;
    
    private void Start()
    {
        Cancel();
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        fadeTween?.Kill();
        fadeTween = outlineImage.DOFade(outlineTargetValue, outlineDuration).SetLink(gameObject);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        fadeTween?.Kill();
        fadeTween = outlineImage.DOFade(0f, outlineDuration).SetLink(gameObject);
    }
    
    public void Cancel()
    {
        fadeTween?.Kill();
        outlineImage.color = outlineImage.color.CreateAlpha0Color();
    }
}
