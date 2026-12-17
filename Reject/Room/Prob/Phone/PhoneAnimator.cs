using System;
using DG.Tweening;
using MessagePipe;
using UnityEngine;
using VContainer;

public class PhoneAnimator : MonoBehaviour
{
    private const string VIEW_MODEL_LAYER_NAME = "ViewModel";

    private int originalLayer;
    private int viewModelLayer;
    private Sequence shakeSequence;
    private Sequence transitionSequence;
    private Transform originalParent;
    private Renderer[] phoneRenderers;
    private IDisposable phoneHiddenSubscription;

    private Vector3 originalPosition;
    private Vector3 originalScale;
    private Quaternion originalRotation;

    [Header("Calling Shake info")] [SerializeField]
    private Transform phoneHand;

    [SerializeField] private float shakeAngle = 15f;
    [SerializeField] private float shakeSpeed = 0.1f;
    [SerializeField] private int shakeCountPerCycle = 3;
    [SerializeField] private float pauseDuration = 1f;

    [Header("Hold info")] [SerializeField] private Vector3 holdPosition;
    [SerializeField] private Vector3 monitorHoldPosition;
    [SerializeField] private Vector3 holdRotation;
    [SerializeField] private Vector3 holdScale = Vector3.one;
    [Space]
    [SerializeField] private float grabDuration = 0.5f;
    [SerializeField] private Ease grabEase = Ease.OutCubic;
    [SerializeField] private float unGrabDuration = 0.3f;
    [SerializeField] private Ease unGrabEase = Ease.InCubic;

    [Inject]
    private void Configure(ISubscriber<BooleanEventType, bool> subscriber)
    {
        phoneHiddenSubscription = subscriber.Subscribe(BooleanEventType.PhoneHidden, HandlePhoneHidden);
    }

    private void Awake()
    {
        viewModelLayer = LayerMask.NameToLayer(VIEW_MODEL_LAYER_NAME);
        phoneRenderers = phoneHand.GetComponentsInChildren<Renderer>(true);
        SaveOriginal();
    }

    private void OnDestroy()
    {
        phoneHiddenSubscription?.Dispose();
    }

    private void HandlePhoneHidden(bool isHidden)
    {
        foreach (Renderer phoneRenderer in phoneRenderers)
            phoneRenderer.enabled = !isHidden;
    }

    private void SaveOriginal()
    {
        originalLayer = phoneHand.gameObject.layer;
        originalParent = phoneHand.parent;
        originalPosition = phoneHand.localPosition;
        originalRotation = phoneHand.localRotation;
        originalScale = phoneHand.localScale;
    }
    
    private void PlayTransitionSequence(Vector3 pos, Quaternion rot, Vector3 scale, float duration, Ease ease, Action onComplete)
    {
        transitionSequence?.Kill();
        transitionSequence = DOTween.Sequence();
        transitionSequence.SetLink(phoneHand.gameObject);
        transitionSequence.Append(phoneHand.DOLocalMove(pos, duration).SetEase(ease));
        transitionSequence.Join(phoneHand.DOLocalRotateQuaternion(rot, duration).SetEase(ease));
        transitionSequence.Join(phoneHand.DOScale(scale, duration).SetEase(ease));
        transitionSequence.OnComplete(onComplete.Invoke);
    }
    
    public void StartShake(Action onCycle)
    {
        Vector3 originRot = phoneHand.localEulerAngles;
        Vector3 plusAngle = new Vector3(originRot.x, originRot.y, shakeAngle);
        Vector3 minusAngle = new Vector3(originRot.x, originRot.y, -shakeAngle);
        int yoyoLoops = shakeCountPerCycle * 2 - 1;

        shakeSequence?.Kill();
        shakeSequence = DOTween.Sequence();
        shakeSequence.SetLink(phoneHand.gameObject);

        shakeSequence.Append(phoneHand.DOLocalRotate(plusAngle, shakeSpeed).SetEase(Ease.InOutSine));
        shakeSequence.AppendCallback(onCycle.Invoke);
        shakeSequence.Append(phoneHand.DOLocalRotate(minusAngle, shakeSpeed).SetEase(Ease.InOutSine).SetLoops(yoyoLoops, LoopType.Yoyo));
        shakeSequence.Append(phoneHand.DOLocalRotate(originRot, shakeSpeed).SetEase(Ease.InOutSine));
        shakeSequence.AppendInterval(pauseDuration);
        shakeSequence.SetLoops(-1);
    }

    public void StopShake()
    {
        if (shakeSequence == null)
            return;

        shakeSequence.Kill();
        shakeSequence = null;
    }

    public void SetPhoneHeadParent(Transform parent)
    {
        phoneHand.SetParent(parent);
    }

    public void SetPhoneHeadOriginalParent()
    {
        SetPhoneHeadParent(originalParent);
    }
    
    public void PlayGrabAnimation(bool isMonitorHold, Action onComplete)
    {
        phoneHand.gameObject.layer = viewModelLayer;
        PlayTransitionSequence(isMonitorHold ? monitorHoldPosition : holdPosition,Quaternion.Euler(holdRotation), holdScale, grabDuration, grabEase, onComplete);
    }

    public void PlayUnGrabAnimation(Action onComplete)
    {
        PlayTransitionSequence(originalPosition, originalRotation, originalScale, unGrabDuration, unGrabEase, () =>
        {
            phoneHand.gameObject.layer = originalLayer;
            onComplete.Invoke();
        });
    }
}