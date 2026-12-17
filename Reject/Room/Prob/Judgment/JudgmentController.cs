using MessagePipe;
using System;

public class JudgmentController : IDisposable
{
    private bool canJudge;
    private bool canReject;
    private bool isStoryLocked;
    private bool hasIllegalItem;
    private NPCData currentNpc;
    private IDisposable subscriptions;

    public bool HasIllegalItem => hasIllegalItem;

    public event Action OnLockChanged;

    public JudgmentController(ISubscriber<NPCData> npcDataSubscriber, ISubscriber<GameEventType> gameEventSubscriber, ISubscriber<CheckResult, CheckReport> checkSubscriber)
    {
        var bag = DisposableBag.CreateBuilder();
        npcDataSubscriber.Subscribe(HandleNpcData).AddTo(bag);
        gameEventSubscriber.Subscribe(GameEventType.JudgmentUnlock, HandleJudgmentUnlock).AddTo(bag);
        checkSubscriber.Subscribe(CheckResult.Correct, _ => UnlockReject()).AddTo(bag);
        subscriptions = bag.Build();
    }

    private void HandleNpcData(NPCData npcData)
    {
        currentNpc = npcData;
        canJudge = false;
        canReject = false;
        hasIllegalItem = false;
        isStoryLocked = npcData != null && npcData.npcID == StoryManager.VERA_NPC_ID;
        OnLockChanged?.Invoke();
    }

    private void HandleJudgmentUnlock()
    {
        canJudge = true;
        OnLockChanged?.Invoke();
    }

    private void UnlockReject()
    {
        canReject = true;
        OnLockChanged?.Invoke();
    }

    public void ReportIllegalItem()
    {
        hasIllegalItem = true;
        UnlockReject();
    }

    public void ReportInvalidStatus(NPCData npcData)
    {
        if (currentNpc == null || currentNpc != npcData)
            return;

        UnlockReject();
    }

    public bool IsLocked(JudgmentType judgmentType)
    {
        if (!canJudge)
            return true;

        if (judgmentType == JudgmentType.Approve)
            return false;

        return isStoryLocked || !canReject;
    }

    public void Dispose()
    {
        subscriptions?.Dispose();
    }
}