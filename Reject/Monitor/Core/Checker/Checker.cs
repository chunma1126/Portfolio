using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using DG.Tweening;
using MessagePipe;
using VContainer;
using System;

[Serializable]
public struct AnswerInfo
{
    public string answer;
    public Color answerColor;
}

[Serializable]
public class CheckAnswer
{
    [SerializeField] private AnswerInfo correctAnswer;
    [SerializeField] private AnswerInfo sameCategoryAnswer;
    [SerializeField] private AnswerInfo noCorrectAnswer; 
    
    public AnswerInfo GetAnswerInfo(CheckResult result)
    {
        return result switch
        {
            CheckResult.Correct => correctAnswer,
            CheckResult.SameCategory => sameCategoryAnswer,
            _ => noCorrectAnswer
        };
    }
}

[RequireComponent(typeof(CheckDrawer))]
public class Checker : MonoBehaviour,IVisible,IUseable
{
    private readonly List<ICheckTarget[]> CHECK_DATA_LIST = new();
    
    private bool isShow;
    
    private Tween backgroundTween;
    private NPCData currentNpcData;
    private CheckDrawer checkDrawer;
    private CheckReport currentReport;
    private IDisposable subscriptions;
    private CheckComparer checkComparer;
    private CancellationTokenSource autoOffCts;
    private IPublisher<BooleanEventType, bool> scanPublisher;
        
    [Inject] private IPublisher<CheckResult,CheckReport> checkPublisher;
    [Inject] private PlayerHandController playerHandController;

    [SerializeField] private CheckAnswer checkAnswer;
        
    [Header("Background info")]
    [SerializeField] private CanvasGroup background;
    [SerializeField] [Range(0, 1)] private float backgroundTargetAlpha;
    [SerializeField] [Range(0,1)] private float backgroundDuration;
    [SerializeField] [Range(0,2)] private float backgroundDelay;

    [Space] 
    [SerializeField] private float autoOffDelay;
    
    [Space]
    [SerializeField] private CheckerText checkerText;
    [SerializeField] private CheckHighlight checkHighlight1;
    [SerializeField] private CheckHighlight checkHighlight2;

    [Header("Sound")]
    [SerializeField] private SFXPlayer selectSound;
    [SerializeField] private SFXPlayer verifySound;
    [SerializeField] private SFXPlayer matchSound;
    [SerializeField] private SFXPlayer mismatchSound;

    public bool CanUse => true;

    public bool IsShow
    {
        get => isShow;
        set
        {
            scanPublisher.Publish(BooleanEventType.Scan,!value);
            isShow = value;

            if (isShow)
            {
                RestartAutoOff();
            }
            else
            {
                CancelAutoOff();
            }
        }
    }
    
    [Inject]
    private void Configure(ISubscriber<CheckData> checkSubscriber, ISubscriber<NPCData> npcDataSubscriber, IPublisher<BooleanEventType, bool> publisher)
    {
        var bag = DisposableBag.CreateBuilder();
        checkSubscriber.Subscribe(HandleCheckEvent).AddTo(bag);
        npcDataSubscriber.Subscribe(HandleNpcData).AddTo(bag);
        subscriptions = bag.Build();

        scanPublisher = publisher;
    }
    
    private void Awake()
    {
        checkDrawer = GetComponent<CheckDrawer>();
        checkComparer = new CheckComparer();
    }
    
    private void Start()
    {
        Init();
    }

    private void Init()
    {
        ResetState();

        background.alpha = 0;
        background.gameObject.SetActive(false);
        
        IsShow = false;
    }

    // 트윈 OnComplete에 두면 Show()의 Kill()에 같이 증발한다. 정리는 항상 즉시.
    private void ResetState()
    {
        checkerText.SetColor(Color.clear);
        checkerText.gameObject.SetActive(false);

        checkHighlight1.SetSize(Vector2.zero);
        checkHighlight2.SetSize(Vector2.zero);

        checkHighlight1.SetActive(false);
        checkHighlight2.SetActive(false);

        CHECK_DATA_LIST.Clear();
    }

    private void HideBackground() => background.gameObject.SetActive(false);
    
    private void OnDestroy()
    {
        CancelAutoOff();
        subscriptions?.Dispose();
    }

    // 이전 세션의 타이머가 살아 있으면 나중에 만료돼서 새 세션을 꺼버린다.
    private void RestartAutoOff()
    {
        CancelAutoOff();
        autoOffCts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
        CheckAutoOffAsync(autoOffCts.Token).Forget();
    }

    private void CancelAutoOff()
    {
        if (autoOffCts == null)
            return;

        autoOffCts.Cancel();
        autoOffCts.Dispose();
        autoOffCts = null;
    }

    private async UniTaskVoid CheckAutoOffAsync(CancellationToken cancellationToken)
    {
        await UniTask.WaitForSeconds(autoOffDelay, cancellationToken: cancellationToken);

        if (!checkHighlight1.IsActive() || !checkHighlight2.IsActive())
        {
            Close();
        }
    }

    private void Close()
    {
        playerHandController.CancelUseable(this);

        if (IsShow)
            Hide();
    }

    private void HandleNpcData(NPCData npcData)
    {
        currentNpcData = npcData;
    }
        
    private void HandleCheckEvent(CheckData data)
    {
        if (!IsShow)
            return;

        if (!checkHighlight1.IsActive())
        {
            AssignHighlight(checkHighlight1, data);
            return;
        }

        if (!checkHighlight2.IsActive())
        {
            AssignHighlight(checkHighlight2, data);
            Check();
        }
    }

    private void AssignHighlight(CheckHighlight highlight, CheckData data)
    {
        selectSound.Play();
        highlight.SetActive(true);
        ApplyWorldRect(data.rectTransform, highlight.RectTransform);
        CHECK_DATA_LIST.Add(data.dataList);
    }

    private void Check()
    {
        CheckResult checkResult = checkComparer.Compare(CHECK_DATA_LIST[0], CHECK_DATA_LIST[1], currentNpcData, out currentReport);
        AnswerInfo resultInfo = checkAnswer.GetAnswerInfo(checkResult);
        Vector3 midWorld = (checkHighlight1.transform.position + checkHighlight2.transform.position) * 0.5f;

        verifySound.Play();

        checkDrawer.Draw(checkHighlight1.RectTransform, checkHighlight2.RectTransform,
            () => OnDrawComplete(checkResult, resultInfo, midWorld));
    }

    private void OnDrawComplete(CheckResult result, AnswerInfo info, Vector3 position)
    {
        if (result == CheckResult.Correct)
            mismatchSound.Play();
        else
            matchSound.Play();

        checkerText.transform.position = position;
        checkerText.transform.SetAsLastSibling();
        checkerText.gameObject.SetActive(true);
        checkerText.SetText(info.answer);
        checkerText.SetColor(info.answerColor);
        checkerText.Blink(() => OnCheckerBlinkComplete(result));
    }

    private void OnCheckerBlinkComplete(CheckResult result)
    {
        Close();
        checkPublisher.Publish(result,currentReport);
    }
            
    private void ApplyWorldRect(RectTransform source, RectTransform target)
    {
        Vector3[] corners = new Vector3[4];
        source.GetWorldCorners(corners);

        Vector3 worldCenter = (corners[0] + corners[2]) * 0.5f;
        target.position = worldCenter;

        Vector2 worldSize = new Vector2(
            Vector3.Distance(corners[0], corners[3]),
            Vector3.Distance(corners[0], corners[1])
        );

        Vector3 lossyScale = target.lossyScale;
        target.sizeDelta = new Vector2(
            worldSize.x / lossyScale.x,
            worldSize.y / lossyScale.y
        );
    }
    
    public void Show()
    {
        if (IsShow)
            return;
        
        IsShow = true;
        background.gameObject.SetActive(true);

        backgroundTween?.Kill();
        backgroundTween = background.DOFade(backgroundTargetAlpha,backgroundDuration).SetDelay(backgroundDelay).SetLink(gameObject);
    }

    public void Hide()
    {
        IsShow = false;
        checkDrawer.Erase();
        ResetState();

        backgroundTween?.Kill();
        backgroundTween = background.DOFade(0,backgroundDuration).OnComplete(HideBackground).SetLink(gameObject);
    }

    public void Use()
    {
        Show();
    }

    public void Cancel()
    {
        Hide();
    }
}