using Cysharp.Threading.Tasks;
using UnityEngine.UI;
using UnityEngine;
using DG.Tweening;
using System;

public class BodyInspectionWindowAnimator : MonoBehaviour
{
    [Serializable]
    private struct AnimationInfo 
    {
        public float circlePerDuration;
        public int circleCount;
        [Range(0,1)] public float fadeOnDuration;
    }
    
    private bool isPlaying = false;
    private Scrollbar scrollBar;
    private BodyScanAnimator[]  bodyScanAnimators;
        
    [SerializeField] private Vector2 positionRange;
    [SerializeField] private AnimationInfo openAnimationInfo;
    [SerializeField] private AnimationInfo realScanAnimationInfo;
    
    private void Awake()
    {
        scrollBar = GetComponentInChildren<Scrollbar>();
        bodyScanAnimators = GetComponentsInChildren<BodyScanAnimator>();
    }
    
    private void PlayScrollBarAnimation(int circle,float duration)
    {
        Sequence sequence = DOTween.Sequence();
        sequence.SetLink(gameObject);
        for (int i = 0; i < circle; i++)
        {
            sequence.Append(DOVirtual.Float(0,1,duration/2, x =>
            {
                scrollBar.value = x;
            }));
            sequence.Append(DOVirtual.Float(1,0,duration/2, x =>
            {
                scrollBar.value = x;
            }));
        }
    }
    
    public async UniTaskVoid PlayOpenAnimation()
    {
        if (isPlaying)
            return;
        isPlaying = true;
        
        //PlayScrollBarAnimation(openAnimationInfo.circleCount,openAnimationInfo.circlePerDuration);
        await UniTask.WhenAll(bodyScanAnimators.Select(animator => animator.PlayOpenAnimation(positionRange,
            openAnimationInfo.circlePerDuration,openAnimationInfo.circleCount,openAnimationInfo.fadeOnDuration)));
        
        isPlaying = false;
    }
    
    public async UniTaskVoid PlayRealScanAnimation(Action<bool> isPlayingCallback)
    {
        if (isPlaying)
            return;
        
        isPlaying = true;
        isPlayingCallback.Invoke(isPlaying);
        
        PlayScrollBarAnimation(realScanAnimationInfo.circleCount,realScanAnimationInfo.circlePerDuration);
        await UniTask.WhenAll(bodyScanAnimators.Select(animator => animator.PlayRealScanAnimation(positionRange,
            realScanAnimationInfo.circlePerDuration,realScanAnimationInfo.circleCount,realScanAnimationInfo.fadeOnDuration)));
        
        isPlaying = false;
        isPlayingCallback.Invoke(isPlaying);
    }
}