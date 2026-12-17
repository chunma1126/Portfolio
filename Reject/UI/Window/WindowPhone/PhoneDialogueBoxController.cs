using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization;
using System.Threading;
using UnityEngine.UI;
using MessagePipe;
using UnityEngine;
using VContainer;
using System;
using TMPro;

public class PhoneDialogueBoxController : MonoBehaviour
{
    [Serializable]
    public struct CallerProfile
    {
        public PhoneCaller caller;
        public Sprite portrait;
        public LocalizedString name;
    }

    private const string TUTORIAL_IMAGE_PATH_FORMAT = "Tutorial/{0}/{1}_{0}";
    private const string KOREAN_LOCALE_CODE = "ko";
    private const string KOREAN = "KO";
    private const string ENGLISH = "EN";

    private IPublisher<GameEventType> gameEventPublisher;
    private IPublisher<BooleanEventType, bool> phoneHiddenPublisher;
    private IDisposable phoneSkipSubscription;
    
    private CancellationTokenSource sequenceCts;
    private IDialogueContent currentDescription;
    private PhoneDialogueBox box;
    private RectTransform rectTransform;
    private Vector2 originalPosition;

    private int currentSentenceIndex;
    private int dayAnimationLine;
    private bool isWaitingForClick;
        
    private event Action onCreateSelectButtonEvent;

    [Inject] private BriefingPhase briefingPhase;
    [Inject] private ScreenWindowManager screenWindowManager;

    [Header("Position")]
    [SerializeField] private Vector2 monitorHoldPosition;

    [Header("Timing")]
    [SerializeField] private float endDismissDelay = 1.0f;

    [Header("Caller")]
    [SerializeField] private GameObject callerRoot;
    [SerializeField] private Image portraitImage;
    [SerializeField] private TextMeshProUGUI callerNameText;
    [SerializeField] private CallerProfile[] callerProfiles;

    [Header("Tutorial")]
    [SerializeField] private Image tutorialImage;
    [SerializeField] private SFXPlayer tutorialSound;

    [Header("Next")]
    [SerializeField] private GameObject nextArrow;

    private bool IsWaitingForSelection { get; set; }
    
    [Inject]
    private void Configure(ISubscriber<GameEventType> subscriber, IPublisher<GameEventType> publisher, IPublisher<BooleanEventType, bool> booleanPublisher)
    {
        phoneSkipSubscription = subscriber.Subscribe(GameEventType.PhoneSkip, HandleSkip);
        gameEventPublisher = publisher;
        phoneHiddenPublisher = booleanPublisher;
    }

    private void Awake()
    {
        box = GetComponentInChildren<PhoneDialogueBox>();
        rectTransform = transform as RectTransform;
        originalPosition = rectTransform.anchoredPosition;
    }
    
    private void OnDestroy()
    {
        onCreateSelectButtonEvent = null;
        phoneSkipSubscription?.Dispose();
        CancelSequence();
    }
    
    private void HandleSkip()
    {
        if (IsWaitingForSelection || currentDescription == null)
            return;

        if (isWaitingForClick)
        {
            isWaitingForClick = false;
            return;
        }

        box.Complete();
    }

    private void StartDialogue(IDialogueContent data)
    {
        Debug.Assert(data != null, "Dialogue data is null");
        currentDescription = data;
        DialogueSequenceAsync(RenewSequenceToken()).Forget();
    }

    private void StopDialogue()
    {
        CancelSequence();
        box.Hide();
        callerRoot.SetActive(false);
        tutorialImage.gameObject.SetActive(false);
    }

    private Sprite LoadTutorialImage(string key)
    {
        bool isKorean = LocalizationSettings.SelectedLocale.Identifier.Code == KOREAN_LOCALE_CODE;
        string path = string.Format(TUTORIAL_IMAGE_PATH_FORMAT, isKorean ? KOREAN : ENGLISH, key);

        Sprite sprite = Resources.Load<Sprite>(path);
        if (sprite == null)
            Debug.LogWarning($"[{nameof(PhoneDialogueBoxController)}] 튜토리얼 이미지 없음 : [{path}]");

        return sprite;
    }

    private async UniTask ShowTutorialImagesAsync(List<string> keys, CancellationToken token)
    {
        bool wasCallerActive = callerRoot.activeSelf;
        callerRoot.SetActive(false);
        phoneHiddenPublisher.Publish(BooleanEventType.PhoneHidden, true);
        try
        {
            foreach (string key in keys)
            {
                Sprite sprite = LoadTutorialImage(key);
                if (sprite == null)
                    continue;

                tutorialImage.sprite = sprite;
                tutorialImage.gameObject.SetActive(true);
                tutorialSound.Play();
                await WaitForClickAsync(token);
            }
            tutorialImage.gameObject.SetActive(false);
            callerRoot.SetActive(wasCallerActive);
        }
        finally
        {
            phoneHiddenPublisher.Publish(BooleanEventType.PhoneHidden, false);
        }
    }

    private CancellationToken RenewSequenceToken()
    {
        CancelSequence();
        sequenceCts = new CancellationTokenSource();
        return sequenceCts.Token;
    }

    private void CancelSequence()
    {
        isWaitingForClick = false;
        if (nextArrow != null)
            nextArrow.SetActive(false);

        if (sequenceCts == null)
            return;

        sequenceCts.Cancel();
        sequenceCts.Dispose();
        sequenceCts = null;
    }

    private async UniTaskVoid DialogueSequenceAsync(CancellationToken token)
    {
        for (currentSentenceIndex = 0; currentSentenceIndex < currentDescription.Length; currentSentenceIndex++)
        {
            await box.PlayAsync(currentDescription[currentSentenceIndex], token);
            if (currentSentenceIndex + 1 == dayAnimationLine)
            {
                await UniTask.WaitForSeconds(1, cancellationToken: token);
                
                float hideDuration = screenWindowManager.Open<WindowDay>(WindowType.Day).HideDuration;
                await briefingPhase.PlayDayAnimation().AttachExternalCancellation(token);
                box.ResetBox();
                await UniTask.WaitForSeconds(hideDuration, cancellationToken: token);
                await UniTask.WaitForSeconds(1, cancellationToken: token);
                
                continue;
            }

            await WaitForClickAsync(token);
        }

        PhoneDescriptionData phoneDescription = currentDescription as PhoneDescriptionData;
        if (phoneDescription != null && phoneDescription.tutorialImageKeys.Count > 0)
        {
            await box.HideAsync(token);
            await ShowTutorialImagesAsync(phoneDescription.tutorialImageKeys, token);
        }

        if (phoneDescription != null && phoneDescription.image != null)
            await ShowImageAsync(phoneDescription.image, token);

        IsWaitingForSelection = true;
        onCreateSelectButtonEvent?.Invoke();
    }
        
    private async UniTask ShowImageAsync(Sprite image, CancellationToken token)
    {
        WindowStoryImage window = screenWindowManager.Open<WindowStoryImage>(WindowType.StoryImage);
        window.SetData(image);
        try
        {
            await window.WaitForClose.AttachExternalCancellation(token);
        }
        finally
        {
            screenWindowManager.Close(WindowType.StoryImage);
        }
    }

    private async UniTask WaitForClickAsync(CancellationToken token)
    {
        isWaitingForClick = true;
        nextArrow.SetActive(true);
        await UniTask.WaitUntil(() => !isWaitingForClick, cancellationToken: token);
        nextArrow.SetActive(false);
    }

    private async UniTask EndDismissAsync(CancellationToken token)
    {
        await UniTask.WaitForSeconds(endDismissDelay, cancellationToken: token);
        await box.HideAsync(token);
        callerRoot.SetActive(false);
        tutorialImage.gameObject.SetActive(false);
    }

    public void Play(Action createSelectButtonCallback,IDialogueContent data,int dayAnimationLine = 0)
    {
        onCreateSelectButtonEvent = createSelectButtonCallback;
        this.dayAnimationLine = dayAnimationLine;
        StartDialogue(data);
    }

    public void PlayResponse(PlayerPhoneSelectData data)
    {
        IsWaitingForSelection = false;
        dayAnimationLine = 0;
        StartDialogue(data.response);
    }

    public async UniTask EndDialogue()
    {
        IsWaitingForSelection = false;
        await EndDismissAsync(RenewSequenceToken());
    }
    
    public void EndConversation()
    {
        EndDialogue().Forget();
        gameEventPublisher.Publish(GameEventType.PhoneDialogueEnd);
        gameEventPublisher.Publish(GameEventType.ItemUnGrab);
    }

    public void Pause()
    {
        if (!IsWaitingForSelection)
            StopDialogue();
    }

    public void ResetState()
    {
        IsWaitingForSelection = false;
        StopDialogue();
    }

    public void SetMonitorHold(bool isMonitorHold)
    {
        rectTransform.anchoredPosition = isMonitorHold ? monitorHoldPosition : originalPosition;
    }

    public void SetCaller(PhoneCaller caller)
    {
        foreach (CallerProfile profile in callerProfiles)
        {
            if (profile.caller != caller)
                continue;

            portraitImage.sprite = profile.portrait;
            callerNameText.SetText(profile.name.GetLocalizedString());
            callerRoot.SetActive(true);
            return;
        }

        callerRoot.SetActive(false);
    }
}