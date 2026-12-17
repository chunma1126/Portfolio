using Spine.Unity;
using DG.Tweening;
using Spine;
using UnityEngine;

public class WindowEnding : WindowBase
{
    private ExposedList<Spine.Animation> animations;
    private int currentIndex;
    private bool isWaitingClick;

    [SerializeField] private SkeletonGraphic skeletonGraphic;
    [SerializeField] private SkeletonAnimation skeletonAnimation;

    private void PlayScene()
    {
        isWaitingClick = false;
        TrackEntry entry = skeletonAnimation.AnimationState.SetAnimation(0, animations.Items[currentIndex], false);
        entry.Complete += HandleOnComplete;
    }

    private void HandleOnComplete(TrackEntry entry)
    {
        isWaitingClick = true;
    }

    public void Play(EndingData endingData)
    {
        skeletonGraphic.skeletonDataAsset = endingData.skeletonDataAsset;
        skeletonGraphic.Initialize(true);
        skeletonAnimation.Initialize(true);

        animations = endingData.skeletonDataAsset.GetSkeletonData(false).Animations;
        currentIndex = 0;
        PlayScene();

        if (!fadeTween.IsActive())
            return;

        TrackEntry entry = skeletonAnimation.AnimationState.GetTrack(0);
        entry.TimeScale = 0f;
        fadeTween.OnComplete(() => entry.TimeScale = 1f);
    }

    public void Next()
    {
        if (!isWaitingClick)
            return;

        currentIndex++;
        if (currentIndex >= animations.Count)
        {
            ReturnToTitle();
            return;
        }

        PlayScene();
    }
}