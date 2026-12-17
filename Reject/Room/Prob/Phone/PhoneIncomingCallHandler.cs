using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using MessagePipe;
using UnityEngine;
using VContainer;
using System;

public class PhoneIncomingCallHandler : MonoBehaviour
{
    private readonly Queue<IDialogueContent> FORCED_CALLS = new Queue<IDialogueContent>();

    private bool hasIncomingCall;
    private bool isMuted;
    private bool isForcedCallRunning;

    private IDisposable subscriptions;
    private TitlePhase titlePhase;
    private Phone phone;
    private PhoneAnimator phoneAnimator;
    private IDialogueContent dialogueContent;

    [Inject] private PhaseManager phaseManager;
    [Inject] private PhoneCallWaiter phoneCallWaiter;
    [Inject] private ScreenWindowManager screenWindowManager;
    [Inject] private PlayerHandController playerHandController;
    [Inject] private PlayerAutoAnimator playerAutoAnimator;
    [Inject] private InGamePlayerDialogueController playerDialogueController;
    [Inject] private InGameNPCDialogueBox npcDialogueBox;

    [SerializeField] [Range(0, 5)] private float autoAnswerDelay = 1.5f;

    [Header("Kalex")]
    [SerializeField] [Range(0, 5)] private float knockDuration = 1f;
    [SerializeField] [Range(0, 5)] private float deathCardDuration = 2f;

    [Header("Sound")]
    [SerializeField] private SFXPlayer ringSound;
    [SerializeField] private SFXPlayer knockSound;
    
    public bool HasIncomingCall => hasIncomingCall;
    public bool IsForcedCallRunning => isForcedCallRunning;

    [Inject]
    private void Configure(ISubscriber<DialogueChannel, IDialogueContent> subscriber, ISubscriber<GameEventType> gameEventSubscriber, TitlePhase titlePhase)
    {
        this.titlePhase = titlePhase;
        titlePhase.OnStateChanged += HandleMuteChange;

        var bag = DisposableBag.CreateBuilder();
        subscriber.Subscribe(DialogueChannel.PhoneIncoming, HandlePhoneCall).AddTo(bag);
        subscriber.Subscribe(DialogueChannel.PhoneForcedIncoming, HandleForcedPhoneCall).AddTo(bag);
        subscriber.Subscribe(DialogueChannel.PhoneWaitIncoming, HandleWaitPhoneCall).AddTo(bag);
        gameEventSubscriber.Subscribe(GameEventType.PhoneDialogueEnd, HandlePhoneEnd).AddTo(bag);
        gameEventSubscriber.Subscribe(GameEventType.PhoneIncomingCancel, HandlePhoneCancel).AddTo(bag);
        subscriptions = bag.Build();
    }

    private void Awake()
    {
        phone = GetComponent<Phone>();
        phoneAnimator = GetComponent<PhoneAnimator>();
    }

    private void OnDestroy()
    {
        subscriptions?.Dispose();
        titlePhase.OnStateChanged -= HandleMuteChange;
    }

    private void HandleMuteChange(bool isTitle)
    {
        isMuted = isTitle;
    }

    private void HandlePhoneCall(IDialogueContent content)
    {
        dialogueContent = content;
        hasIncomingCall = true;
        StartRing();
    }

    private void HandleForcedPhoneCall(IDialogueContent content)
    {
        FORCED_CALLS.Enqueue(content);
        if (!isForcedCallRunning)
            RunForcedCallsAsync().Forget();
    }

    private void HandleWaitPhoneCall(IDialogueContent content)
    {
        RunWaitCallAsync(content).Forget();
    }

    private async UniTaskVoid RunWaitCallAsync(IDialogueContent content)
    {
        await WaitPhoneFreeAsync();
        HandlePhoneCall(content);
        await WaitPhoneFreeAsync();

        KalexDescriptionData kalexDescription = phoneCallWaiter.KalexDescription;
        if (kalexDescription != null)
        {
            phone.InputReader.SetDialogueLock(true);
            if (kalexDescription.isDeath)
            {
                await PlayKalexDeathAsync(kalexDescription);
                return;
            }

            await PlayKalexVisitAsync(kalexDescription);
            phone.InputReader.SetDialogueLock(false);
        }
        phoneCallWaiter.End();
    }

    private async UniTask PlayKalexVisitAsync(KalexDescriptionData kalexDescription)
    {
        knockSound.Play();
        await UniTask.WaitForSeconds(knockDuration, cancellationToken: destroyCancellationToken);

        WindowStoryImage card = ShowKalexCard(kalexDescription.imagePath);
        UniTask dialogueTask = npcDialogueBox.Play(kalexDescription, destroyCancellationToken);
        await npcDialogueBox.TypingTask.AttachExternalCancellation(destroyCancellationToken);
        screenWindowManager.Close(WindowType.StoryImage);
        await dialogueTask;
        await UniTask.WaitWhile(() => card != null, cancellationToken: destroyCancellationToken);

        await npcDialogueBox.Play(kalexDescription.warning, destroyCancellationToken);
        await playerDialogueController.PlayMonologueAsync(kalexDescription.playerReply, destroyCancellationToken);
    }

    private async UniTask PlayKalexDeathAsync(KalexDescriptionData kalexDescription)
    {
        await npcDialogueBox.Play(kalexDescription, destroyCancellationToken);

        ShowKalexCard(kalexDescription.imagePath);
        await UniTask.WaitForSeconds(deathCardDuration, cancellationToken: destroyCancellationToken);
        screenWindowManager.Open(WindowType.GameOver);
    }

    private WindowStoryImage ShowKalexCard(string imagePath)
    {
        WindowStoryImage window = screenWindowManager.Open<WindowStoryImage>(WindowType.StoryImage, WindowLayer.Bottom);
        window.SetData(Resources.Load<Sprite>(imagePath), true);
        return window;
    }

    private async UniTaskVoid RunForcedCallsAsync()
    {
        isForcedCallRunning = true;
        phone.InputReader.SetCancelLock(true);
        playerDialogueController.SetForcedCallHidden(true);
        while (FORCED_CALLS.Count > 0)
        {
            await WaitPhoneFreeAsync();
            HandlePhoneCall(FORCED_CALLS.Dequeue());
            await AutoAnswerAsync();
            await WaitPhoneFreeAsync();
        }
        playerDialogueController.SetForcedCallHidden(false);
        phone.InputReader.SetCancelLock(false);
        isForcedCallRunning = false;
    }

    private UniTask WaitPhoneFreeAsync()
    {
        return UniTask.WaitUntil(() => !hasIncomingCall && !phone.IsTransitioning && !ReferenceEquals(playerHandController.HeldItem, phone), cancellationToken: destroyCancellationToken);
    }

    private async UniTask AutoAnswerAsync()
    {
        await UniTask.WaitForSeconds(autoAnswerDelay, cancellationToken: destroyCancellationToken);
        await UniTask.WaitUntil(() => phone.CanGrab || !hasIncomingCall, cancellationToken: destroyCancellationToken);

        bool isAlreadyAnswered = ReferenceEquals(playerHandController.HeldItem, phone);
        if (!hasIncomingCall || isAlreadyAnswered)
            return;

        phone.InputReader.SetInput(false);
        try
        {
            await playerAutoAnimator.AnswerPhoneAsync(phone);
            await UniTask.WaitUntil(() => phone.CanUse, cancellationToken: destroyCancellationToken);
        }
        finally
        {
            phone.InputReader.SetInput(true);
        }
    }

    private void HandlePhoneEnd()
    {
        hasIncomingCall = false;
    }

    private void HandlePhoneCancel()
    {
        if (!hasIncomingCall)
            return;

        hasIncomingCall = false;
        dialogueContent = null;
        StopRing();
    }

    private void StartRing()
    {
        phoneAnimator.StartShake(() =>
        {
            if (isMuted == false)
                ringSound.Play();
        });
    }

    public void StopRing()
    {
        phoneAnimator.StopShake();
    }

    public void OnGrabCompleted()
    {
        var window = screenWindowManager.Open<WindowPhone>(WindowType.Phone);
        window.Play(dialogueContent);
    }

    public void OnUnGrabCompleted()
    {
        if (hasIncomingCall)
        {
            StartRing();
            return;
        }
        dialogueContent = null;
        if (phaseManager.IsPhaseActive(GamePhaseState.Briefing))
            phaseManager.ChangePhase(GamePhaseState.Inspection);
    }
}