using Random = UnityEngine.Random;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine.UI;
using UnityEngine;
using MessagePipe;
using DG.Tweening;
using VContainer;
using System;
using Utils;

public class InGamePlayerDialogueController : MonoBehaviour
{
    private readonly List<(IDialogueContent[] contents, UniTaskCompletionSource<int> source)> SELECT_REQUESTS = new();

    private bool isVisible = true;
    private bool isMonitorFocused = true;
    private bool isForcedCallHiding;

    private CanvasGroup canvasGroup;
    private InGamePlayerDialogueBox inGamePlayerDialogueBox;
    private InGamePlayerDialogueSelectBox[] dialogueBoxList;
    private PlayerIntroDescriptionData[] introSelectList;
    private Tween backgroundTween;
    private Tween visibleTween;

    private Dictionary<string, List<DescriptionData>> playerQuestionDictionary;
    private IDisposable subscriptions;

    [Inject] private InGameNPCDialogueBox npcDialogueBox;
    [Inject] private ScreenWindowManager screenWindowManager;
    [Inject] private IPublisher<DialogueChannel, ScreenDialogueMessage> screenDialoguePublisher;
    [Inject] private IPublisher<CheckReport> inquiryPublisher;
    [Inject] private IPublisher<StringEventType, string> storyEventPublisher;
    
    [SerializeField] private InputReader inputReader;
    [SerializeField] [Range(0,2)] private float visibleFadeDuration;
    [SerializeField] private SFXPlayer selectSound;
    [SerializeField] private SFXPlayer showSelectSound;

    [Header("Background info")]
    [SerializeField] private Image background;
    [SerializeField] [Range(0,1)] private float backgroundTargetTransparent;
    [SerializeField] [Range(0,2)] private float backgroundShowDuration;
    [SerializeField] [Range(0,2)] private float backgroundHideDelay;
    [SerializeField] [Range(0,2)] private float backgroundHideDuration;
    
    [Inject]
    private void Configure(ISubscriber<CheckResult, CheckReport> checkSubscriber, ISubscriber<BooleanEventType, bool> monitorFocusSubscriber)
    {
        subscriptions?.Dispose();

        var bag = DisposableBag.CreateBuilder();
        checkSubscriber.Subscribe(CheckResult.Correct,HandleCorrect).AddTo(bag);
        monitorFocusSubscriber.Subscribe(BooleanEventType.MonitorFocus,HandleMonitorFocus).AddTo(bag);
        subscriptions = bag.Build();
    }

    private void Awake()
    {
        if (!TryGetComponent(out canvasGroup))
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        inGamePlayerDialogueBox = GetComponentInChildren<InGamePlayerDialogueBox>(true);
        dialogueBoxList = GetComponentsInChildren<InGamePlayerDialogueSelectBox>(true);
        
        foreach (var box in dialogueBoxList)
        {
            box.OnSelected += HandleBoxSelected;
        }
        
        background.raycastTarget = false;
        background.color = background.color.CreateAlpha0Color();
        
        CreateIntroSelect();
    }
    
    private void Start()
    {
        Init().Forget();
    }

    private void OnDestroy()
    {
        foreach (var box in dialogueBoxList)
        {
            box.OnSelected -= HandleBoxSelected;
        }
        subscriptions?.Dispose();
    }

    private void SetVisible(bool value)
    {
        isVisible = value;
        canvasGroup.interactable = value;
        canvasGroup.blocksRaycasts = value;

        visibleTween?.Kill();
        visibleTween = canvasGroup.DOFade(value ? 1f : 0f, visibleFadeDuration).SetLink(gameObject);
    }

    private void HandleMonitorFocus(bool isFocused)
    {
        isMonitorFocused = isFocused;
        RefreshVisible();
    }

    private void RefreshVisible()
    {
        SetVisible(isMonitorFocused && !isForcedCallHiding);
    }
    
    private async UniTaskVoid Init()
    {
        playerQuestionDictionary = new Dictionary<string, List<DescriptionData>>();

        foreach (var (inquiry, keys) in await DataManager.GetAllPlayerDescriptionKeys())
        {
            playerQuestionDictionary.Add(inquiry, CreateDescriptions(keys));
        }
    }
    
    private void CreateIntroSelect()
    {
        var firstSelect = ScriptableObject.CreateInstance<PlayerIntroDescriptionData>();
        
        firstSelect.SetKey("PLAYER_REQUIRE_DOCUMENT_LABEL",Local.PLAYER_DESCRIPTION_TABLE);
        firstSelect.Init(new CheckReport()
        {
            inquiry = DescriptionKey.REQUIRE_DOCUMENT
        });
        
        /*//TODO : 바꿔야함.
        var secondSelect = ScriptableObject.CreateInstance<PlayerIntroDescriptionData>();
        secondSelect.SetKey("test",Local.PLAYER_DESCRIPTION_TABLE);
        secondSelect.Init(new CheckReport()
        {
            inquiry = "test"
        });
        
        //TODO : 바꿔야함.
        var thirdSelect = ScriptableObject.CreateInstance<PlayerIntroDescriptionData>();
        thirdSelect.SetKey("test",Local.PLAYER_DESCRIPTION_TABLE);
        thirdSelect.Init(new CheckReport()
        {
            inquiry = "test"
        });*/
        
        introSelectList = new PlayerIntroDescriptionData[]
        {
            firstSelect,
            //secondSelect,
            //thirdSelect,
        };
    }
    
    private void HandleBoxSelected(InGamePlayerDialogueSelectBox box)
    {
        if (SELECT_REQUESTS.Count == 0)
            return;

        selectSound.Play();
        SELECT_REQUESTS[^1].source.TrySetResult(Array.IndexOf(dialogueBoxList, box));
    }
    
    private void HandleScrollSelect(int direction)
    {
        if (!isVisible)
            return;

        int index = 0;
        for (; index < dialogueBoxList.Length; index++)
        {
            if (!dialogueBoxList[index].PlayerSelectBoxHover.IsShow)
                continue;
            
            var next = (index + direction + dialogueBoxList.Length) % dialogueBoxList.Length;
            dialogueBoxList[index].PlayerSelectBoxHover.Hide();
            dialogueBoxList[next].PlayerSelectBoxHover.Show();
            break;
        }
        
        if(index >= dialogueBoxList.Length)
            dialogueBoxList[0].PlayerSelectBoxHover.Show();
    }
    
    private void HandleHoverShow(PlayerSelectBoxHover shown)
    {
        foreach (var box in dialogueBoxList)
        {
            if (box.PlayerSelectBoxHover != shown && box.PlayerSelectBoxHover.IsShow)
                box.PlayerSelectBoxHover.Hide();
        }
    }

    private void HandleSelect()
    {
        if (!isVisible)
            return;

        int index = 0;
        for (; index < dialogueBoxList.Length; index++)
        {
            var selectBox = dialogueBoxList[index];
            if (selectBox.PlayerSelectBoxHover.IsShow)
            {
                selectBox.OnPointerClick(null);
                break;
            }
        }
        
        if (index >= dialogueBoxList.Length)
        {
            var windowPopup = screenWindowManager.Open<WindowPopup>(WindowType.Popup);
            windowPopup.Play("선택된 항목이 없습니다.");
        }
    }
    
    private void HandleCorrect(CheckReport report)
    {
        inquiryPublisher.Publish(report);
    }
        
    private async UniTask<int> SelectAsync(ScreenDialogueMessage message, CancellationToken token)
    {
        var request = (contents: message.Contents, source: new UniTaskCompletionSource<int>());
        SELECT_REQUESTS.Add(request);

        try
        {
            await ShowSelectBoxesAsync(request.contents, token);
            return await request.source.Task.AttachExternalCancellation(token);
        }
        finally
        {
            SELECT_REQUESTS.Remove(request);
            HideSelectBoxes();

            if (SELECT_REQUESTS.Count > 0)
                ShowSelectBoxesAsync(SELECT_REQUESTS[^1].contents, destroyCancellationToken).Forget();
            else
                PlayBackgroundFade(0,backgroundHideDuration,destroyCancellationToken).Forget();
        }
    }

    private async UniTask ShowSelectBoxesAsync(IDialogueContent[] contents, CancellationToken token)
    {
        int count = Mathf.Min(contents.Length, dialogueBoxList.Length);
        showSelectSound.Play();

        List<UniTask> showTasks = new List<UniTask>(count);
        for (int i = 0; i < count; i++)
        {
            showTasks.Add(dialogueBoxList[i].Play(new ScreenDialogueMessage(contents[i]), token));
        }
        await UniTask.WhenAll(showTasks);

        for (int i = 0; i < count; i++)
        {
            dialogueBoxList[i].SetSelectable(true);
            dialogueBoxList[i].PlayerSelectBoxHover.OnShow -= HandleHoverShow;
            dialogueBoxList[i].PlayerSelectBoxHover.OnShow += HandleHoverShow;
        }
        dialogueBoxList[0].PlayerSelectBoxHover.Show();
    }

    private void HideSelectBoxes()
    {
        foreach (var box in dialogueBoxList)
        {
            box.PlayerSelectBoxHover.OnShow -= HandleHoverShow;
            box.SetSelectable(false);
            box.Hide();
        }
    }

    private async UniTask<int> GetSelect(IDialogueContent[] contents, CancellationToken token)
    {
        bool isFirstSelect = SELECT_REQUESTS.Count == 0;
        if (isFirstSelect)
        {
            inputReader.OnEnterEvent += HandleSelect;
            inputReader.OnArrowEvent += HandleScrollSelect;
        }
        else
        {
            foreach (var box in dialogueBoxList)
            {
                box.PlayerSelectBoxHover.OnShow -= HandleHoverShow;
                box.SetSelectable(false);
                box.HideImmediate();
            }
        }

        try
        {
            await PlayBackgroundFade(backgroundTargetTransparent, backgroundShowDuration,token);
            return await Play(new ScreenDialogueMessage(contents), token,true);
        }
        finally
        {
            if (SELECT_REQUESTS.Count == 0)
            {
                inputReader.OnEnterEvent -= HandleSelect;
                inputReader.OnArrowEvent -= HandleScrollSelect;
            }
        }
    }

    private IDialogueContent[] CreateContents<T>(T[] selectDataList, Func<T, IDialogueContent> selector)
    {
        IDialogueContent[] contents = new IDialogueContent[selectDataList.Length];
        for (int i = 0; i < contents.Length; i++)
        {
            contents[i] = selector(selectDataList[i]);
        }
        return contents;
    }
    
    private List<DescriptionData> CreateDescriptions(List<string> keys)
    {
        List<DescriptionData> descriptions = new List<DescriptionData>(keys.Count);
        foreach (string key in keys)
        {
            DescriptionData description = ScriptableObject.CreateInstance<DescriptionData>();
            description.SetKey(key, Local.PLAYER_DESCRIPTION_TABLE);
            descriptions.Add(description);
        }
        return descriptions;
    }

    private DescriptionData GetRandomDescription(List<DescriptionData> descriptions)
    {
        return descriptions[Random.Range(0, descriptions.Count)];
    }
    
    private async UniTask PlayBackgroundFade(float targetTransparent, float duration, CancellationToken token)
    {
        backgroundTween?.Kill();
        backgroundTween = background.DOFade(targetTransparent, duration).OnComplete(() =>
        {
            background.raycastTarget = targetTransparent > 0;
        }).SetLink(gameObject);
        await backgroundTween.ToUniTask(cancellationToken: token);
    }
    
    private async UniTask<int> Play(ScreenDialogueMessage message, CancellationToken token,bool isSelectButton)
    {
        screenDialoguePublisher.Publish(DialogueChannel.PlayerScreen, message);

        if (isSelectButton)
            return await SelectAsync(message, token);

        await PlayDialogueBoxAsync(message, token);
        return 0;
    }

    private async UniTask PlayDialogueBoxAsync(ScreenDialogueMessage message, CancellationToken token)
    {
        inputReader.SetScreenLock(true);
        try
        {
            await inGamePlayerDialogueBox.Play(message, token);
        }
        finally
        {
            inputReader.SetScreenLock(false);
        }
    }
        
    public async UniTask Play(IDialogueContent content, CancellationToken token)
    {
        try
        {
            await PlayBackgroundFade(backgroundTargetTransparent, backgroundShowDuration,token);
            await Play(new ScreenDialogueMessage(content), token,false);

            await UniTask.WaitForSeconds(backgroundHideDelay,cancellationToken: token);

            inGamePlayerDialogueBox.Hide();
            await PlayBackgroundFade(0,backgroundHideDuration,token);
        }
        catch (OperationCanceledException)
        {
            inGamePlayerDialogueBox.Hide();
            PlayBackgroundFade(0,backgroundHideDuration,destroyCancellationToken).Forget();
            throw;
        }
    }
    
    public async UniTask<SpecialNPCDescriptionData> SelectAsync(SpecialNPCSelectData[] selectDataList, CancellationToken token)
    {
        bool isAutoNext = selectDataList.Length == 1 && selectDataList[0].playerContent == null;
        int selectedIndex = isAutoNext ? 0 : await GetSelect(CreateContents(selectDataList, x => x.playerContent), token);
        SpecialNPCSelectData selected = selectDataList[selectedIndex];

        if (!string.IsNullOrEmpty(selected.eventId))
            storyEventPublisher.Publish(StringEventType.StoryEvent, selected.eventId);

        return selected.next;
    }

    public async UniTask<PlayerPhoneSelectData> SelectAsync(PlayerPhoneSelectData[] selectDataList, CancellationToken token)
    {
        bool wasVisible = isVisible;
        SetVisible(true);
        try
        {
            int selectedIndex = await GetSelect(CreateContents(selectDataList, x => x.playerContent), token);
            return selectDataList[selectedIndex];
        }
        finally
        {
            SetVisible(wasVisible);
        }
    }

    public async UniTask PlayMonologueAsync(IDialogueContent content, CancellationToken token)
    {
        bool wasVisible = isVisible;
        SetVisible(true);
        try
        {
            await PlayBackgroundFade(backgroundTargetTransparent, backgroundShowDuration, token);
            await PlayDialogueBoxAsync(new ScreenDialogueMessage(content), token);
            await UniTask.WaitForSeconds(backgroundHideDelay, cancellationToken: token);
        }
        finally
        {
            inGamePlayerDialogueBox.Hide();
            PlayBackgroundFade(0, backgroundHideDuration, destroyCancellationToken).Forget();
            SetVisible(wasVisible);
        }
    }

    public async UniTaskVoid SelectIntroAsync(CancellationToken token)
    {
        int selectedIndex = await GetSelect(introSelectList, token);
        inquiryPublisher.Publish(introSelectList[selectedIndex].checkReport);
    }
    
    public void SetForcedCallHidden(bool isHidden)
    {
        isForcedCallHiding = isHidden;
        RefreshVisible();
    }

    public DescriptionData GetDescription(string inquiry)
    {
        if (!playerQuestionDictionary.TryGetValue(inquiry, out List<DescriptionData> questionDescriptions))
            return null;
        
        return GetRandomDescription(questionDescriptions);
    }
}