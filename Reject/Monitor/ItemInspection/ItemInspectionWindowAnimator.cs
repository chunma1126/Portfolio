using UnityEngine.UI;
using DG.Tweening;
using UnityEngine;

public class ItemInspectionWindowAnimator : MonoBehaviour
{
    private const int START = 0;
    private const int LEFT = -2988;
    private const int RIGHT = 1450;
    
    private Sequence sequence;
    
    [SerializeField] private HorizontalLayoutGroup horizontalLayoutGroup;
    [Header("Bucket Image")]
    [SerializeField] private Image bucketImage;
    [SerializeField] private Sprite bucketLockSprite;
    [SerializeField] private Sprite bucketUnLockSprite;
        
    [Header("Scroll Info")] 
    [SerializeField] private float scrollDuration;
    

    private void Start()
    {
        bucketImage.sprite = bucketUnLockSprite;
    }

    private void HandlePaddingLeft(int x)
    {
        horizontalLayoutGroup.padding.left = x;
        LayoutRebuilder.MarkLayoutForRebuild((RectTransform)horizontalLayoutGroup.transform);
    }

    public void LockBucket()
    {
        bucketImage.sprite = bucketLockSprite;
    }
    
    public void PlayScroll(TweenCallback onClearItemCallback,TweenCallback onMakeItemCallback,TweenCallback onComplete)
    {
        float halfDuration = scrollDuration / 2;
        
        sequence?.Kill();
        sequence = DOTween.Sequence();
        sequence.SetLink(gameObject);
        sequence.OnStart(()=> HandlePaddingLeft(START));
        sequence.Append(DOVirtual.Int(START,RIGHT,halfDuration,HandlePaddingLeft));
        sequence.AppendCallback(onClearItemCallback);
        
        if(onMakeItemCallback != null) 
            sequence.AppendCallback(onMakeItemCallback);
        
        sequence.AppendCallback(()=> HandlePaddingLeft(LEFT));
        sequence.Append(DOVirtual.Int(LEFT, 0, halfDuration, HandlePaddingLeft));
        sequence.OnComplete(onComplete);
        sequence.Play();
    }
}