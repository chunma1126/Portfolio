using Cysharp.Threading.Tasks;
using VContainer.Unity;
using Cysharp.Text;
using MessagePipe;
using UnityEngine;
using VContainer;
using System;

public class NPCFlow : IStartable, IDisposable
{
    private const string JUDGMENT_IMAGE_PATH = "StoryImage/Judgment/NPC_{0:D4}_{1}_{2}";
    private const string APPROVE_IMAGE_NAME = "APPROVE";
    private const string DENY_IMAGE_NAME = "DENY";
    private const string KILL_IMAGE_NAME = "DETAIN";
    private const int JUDGMENT_IMAGE_COUNT = 3;

    private int currentDay;
    private bool isJudgmentNodePlaying;

    private NPCData currentNpcData;
    private UniTaskCompletionSource dialogueEndSource;
    private IDisposable subscriptions;
        
    [Inject] private Day day;
    [Inject] private NPC npc;
    [Inject] private CCTVMonitor cctvMonitor;
    [Inject] private PhaseManager phaseManager;
    [Inject] private NPCGroupTable npcTable;
    [Inject] private NPCRandomConfig npcRandomConfig;
    [Inject] private ToDayNPCCounter toDayNpcCounter;
    [Inject] private ScreenWindowManager windowManager;
    
    [Inject] private PostInspectionPhase postInspectionPhase;
    
    [Inject]
    public NPCFlow(ISubscriber<JudgmentType> judgmentSubscriber, ISubscriber<GameEventType> gameEventSubscriber,IPublisher<NoticeData> noticePublisher)
    {
        var bag = DisposableBag.CreateBuilder();
        judgmentSubscriber.Subscribe(HandleJudgment).AddTo(bag);
        gameEventSubscriber.Subscribe(GameEventType.InspectionStart, HandleStartInspection).AddTo(bag);
        gameEventSubscriber.Subscribe(GameEventType.NpcDialogueEnd, HandleDialogueEnd).AddTo(bag);
        gameEventSubscriber.Subscribe(GameEventType.JudgmentDialogueEnd, HandleJudgmentDialogueEnd).AddTo(bag);
        gameEventSubscriber.Subscribe(GameEventType.NpcClear, HandleClearNpc).AddTo(bag);
        subscriptions = bag.Build();
    }

    private void HandleStartInspection()
    {
        SyncDay();

        if (toDayNpcCounter.IsToDayNpcEnd)
        {
            EndToDay();
            return;
        }

        EnterNextNpcAsync().Forget();
    }

    private void HandleJudgment(JudgmentType judgment)
    {
        if (!npc.HasNpc)
            return;

        dialogueEndSource = new UniTaskCompletionSource();
        isJudgmentNodePlaying = npc.HasJudgmentNode(judgment);
        if (!isJudgmentNodePlaying && !npc.HasJudgmentDialogue(judgment))
            dialogueEndSource.TrySetResult();

        ProceedAfterJudgmentAsync(judgment).Forget();
    }

    private void HandleDialogueEnd()
    {
        if (isJudgmentNodePlaying)
            return;

        dialogueEndSource?.TrySetResult();
    }

    private void HandleJudgmentDialogueEnd()
    {
        isJudgmentNodePlaying = false;
        dialogueEndSource?.TrySetResult();
    }

    private void HandleClearNpc()
    {
        npc.ClearNpc();
        currentDay = day.CurrentDay;
        
        if (currentDay < 0)
            return;

        toDayNpcCounter.Init(npcTable[currentDay].npcGroup.Length);
    }

    private async UniTask ProceedAfterJudgmentAsync(JudgmentType judgment)
    {
        bool hasNextNpc = !toDayNpcCounter.IsToDayNpcEnd;

        await dialogueEndSource.Task;
        // await ShowJudgmentImageAsync(judgment);

        UniTask cctvTask = PlayJudgedAsync(judgment, hasNextNpc);
        await npc.Exit();
        await cctvTask;

        if (hasNextNpc)
            ShowNextNpc();
        else
            EndToDay();
    }

    private async UniTask ShowJudgmentImageAsync(JudgmentType judgment)
    {
        Sprite[] images = LoadJudgmentImages(judgment);
        if (images == null)
            return;

        WindowStoryImage window = windowManager.Open<WindowStoryImage>(WindowType.StoryImage);
        window.SetData(images);
        await window.WaitForClose;
        windowManager.Close(WindowType.StoryImage);
    }

    private Sprite[] LoadJudgmentImages(JudgmentType judgment)
    {
        string judgmentName = judgment switch
        {
            JudgmentType.Approve => APPROVE_IMAGE_NAME,
            JudgmentType.Deny => DENY_IMAGE_NAME,
            _ => KILL_IMAGE_NAME
        };

        Sprite[] images = new Sprite[JUDGMENT_IMAGE_COUNT];
        for (int i = 0; i < images.Length; i++)
        {
            images[i] = Resources.Load<Sprite>(ZString.Format(JUDGMENT_IMAGE_PATH, currentNpcData.npcID, judgmentName, i + 1));
            if (images[i] == null)
                return null;
        }

        return images;
    }

    private async UniTask PlayJudgedAsync(JudgmentType judgment, bool hasNextNpc)
    {
        if (judgment == JudgmentType.Approve)
        {
            UniTask passTask = cctvMonitor.PlayPassAsync();

            if (hasNextNpc)
                await cctvMonitor.PlayEnterAsync();
            else
                await passTask;

            return;
        }

        if (judgment == JudgmentType.Deny)
            await cctvMonitor.PlayEnterBackAsync();
        if (judgment == JudgmentType.Kill)
            await cctvMonitor.PlayKillAsync();
        
        if (hasNextNpc)
            await cctvMonitor.PlayEnterAsync();
    }

    private async UniTask EnterNextNpcAsync()
    {
        await cctvMonitor.PlayEnterAsync();
        ShowNextNpc();
    }
    
    private void ShowNextNpc()
    {
        currentNpcData = npcTable[currentDay][toDayNpcCounter.Count];
        toDayNpcCounter.Increase();
        npc.Enter(currentNpcData);
    }
    
    private void EndToDay()
    {
        npc.ClearNpc();
        phaseManager.ChangePhase(GamePhaseState.PostInspection);
        
        if (windowManager.IsAlreadyOpenWindow(WindowType.Monitor))
            windowManager.Open<WindowMonitor>(WindowType.Monitor,WindowLayer.Bottom).ClickUpButton();            
    }

    private void SyncDay()
    {
        if (currentDay == day.CurrentDay)
            return;

        HandleClearNpc();
    }

    // NPCGroupTable의 null 슬롯을 플레이마다 새로 뽑은 NPC로 채운다 (테이블은 GameLifetimeScope에서 복제본 등록)
    private void FillEmptySlots()
    {
        if (npcRandomConfig == null)
        {
            Debug.LogWarning("[NPCFlow] NPCRandomConfig 미지정 - 빈 슬롯 자동 생성 건너뜀");
            return;
        }

        int today = day.DateField.Value;
        foreach (NPCGroup group in npcTable.npcTable)
        {
            if (group.npcGroup == null)
                continue;

            for (int i = 0; i < group.npcGroup.Length; i++)
            {
                if (group.npcGroup[i] != null)
                    continue;

                NPCRandomGenerator.Options options = NPCRandomGenerator.RandomOptions(npcRandomConfig);
                group.npcGroup[i] = NPCRandomGenerator.Build(NPCRandomGenerator.Generate(npcRandomConfig, today, options));
            }
        }
    }

    public void Start()
    {
        FillEmptySlots();
        HandleClearNpc();
        
        postInspectionPhase.npcClearCallback += HandleClearNpc;
    }

    public void Dispose()
    {
        subscriptions?.Dispose();
        postInspectionPhase.npcClearCallback -= HandleClearNpc;
    }
}